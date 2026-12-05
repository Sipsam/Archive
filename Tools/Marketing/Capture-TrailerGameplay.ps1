[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('List','ListVerified','UseTake','Short','Gdi','Encode','TagGdi')][string]$Mode,
    [ValidatePattern('^SH[0-9]{2}$')][string]$Shot,
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$')][string]$TakeId,
    [string]$Take,
    [int]$PlayerId,
    [ValidateRange(5,30)][int]$Seconds = 15,
    [ValidateSet(30,60)][int]$MaxFps = 60,
    [ValidateRange(0,8)][int]$WarmupSeconds = 8,
    [string]$RecordingSignal,
    [string]$EditInputs = 'Docs/Development/Trailer/V3/AdaptiveEditInputs.json',
    [string]$NativeTools,
    [string]$Ffmpeg = 'ffmpeg'
)

$ErrorActionPreference = 'Stop'
$project = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$plan = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'TrailerManifest.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$live = @($plan.shots | Where-Object captureClass -in 'LIVE_GAMEPLAY','COMPOSITE')
if ($Mode -eq 'List') {
    $live | Select-Object id,sequenceId,captureClass,@{n='sourceKeys';e={$_.edit.sourceSegments.sourceKey -join ', '}}
    return
}
if ($Mode -eq 'ListVerified') {
    if ($Shot -and $Shot -notin $live.id) { throw 'Use a live Shot ID.' }
    foreach ($item in ($live | Where-Object { !$Shot -or $_.id -eq $Shot })) {
        $folder = Join-Path $project "Marketing/Footage/$($item.id)"
        if (!(Test-Path -LiteralPath $folder)) { continue }
        foreach ($manifest in (Get-ChildItem -LiteralPath $folder -Recurse -Filter 'CaptureManifest.json' -File)) {
            $record = Get-Content -LiteralPath $manifest.FullName -Encoding UTF8 -Raw | ConvertFrom-Json
            if ($record.status -eq 'VERIFIED' -and $record.sourceKey -in $item.edit.sourceSegments.sourceKey) {
                $record | Select-Object shotId,sourceKey,takeId,approval,path,pcmPath,sha256,audioSha256
            }
        }
    }
    return
}

if ($Mode -eq 'UseTake') {
    if (!$TakeId -or $Shot -notin $live.id) { throw 'UseTake requires a live Shot ID and a TakeId.' }
    $item = $live | Where-Object id -eq $Shot
    $editPath = (Resolve-Path -LiteralPath $EditInputs).Path
    $inventory = Get-Content -LiteralPath $editPath -Encoding UTF8 -Raw | ConvertFrom-Json
    $selection = @($inventory | Where-Object shotId -eq $Shot)
    if ($selection.Count -ne 1 -or $selection[0].startFrame -ne $item.startFrame -or
        $selection[0].endFrameExclusive -ne $item.endFrameExclusive -or $selection[0].captureClass -ne $item.captureClass) {
        throw 'The edit inventory does not match the planned shot.'
    }
    $row = $selection[0]
    $takeRoot = "Marketing/Footage/$Shot/$TakeId"
    $segments = @($item.edit.sourceSegments.sourceKey)
    $bindings = @()
    $records = @()
    for ($index = 0; $index -lt $segments.Count; $index++) {
        $sourceDir = if ($item.captureClass -eq 'COMPOSITE') { "$takeRoot/$($segments[$index].Split('_')[-1])" } else { $takeRoot }
        $receipt = Get-Content -LiteralPath (Join-Path $project "$sourceDir/CaptureManifest.json") -Encoding UTF8 -Raw | ConvertFrom-Json
        $binding = Get-Content -LiteralPath (Join-Path $project "$sourceDir/EditBinding.json") -Encoding UTF8 -Raw | ConvertFrom-Json
        if ($receipt.status -ne 'VERIFIED' -or $receipt.approval.status -ne 'TECHNICALLY_ACCEPTED' -or
            $receipt.shotId -ne $Shot -or $receipt.takeId -ne $TakeId -or $receipt.sourceKey -ne $segments[$index] -or
            $binding.trimStatus -ne 'VERIFIED' -or $binding.takeId -ne $TakeId -or $binding.sourceKey -ne $receipt.sourceKey -or
            $binding.inFrame -lt 0 -or $binding.outFrameExclusive -le $binding.inFrame -or
            $binding.outPtsUsExclusive -le $binding.inPtsUs -or $binding.wavOutSampleExclusive -le $binding.wavInSample) {
            throw "Invalid technical approval or edit range for $($segments[$index])."
        }
        foreach ($medium in @(@('path','sha256'), @('pcmPath','audioSha256'))) {
            $pathKey, $hashKey = $medium
            if (!$binding.$pathKey -or $binding.$pathKey -ne $receipt.$pathKey -or $binding.$hashKey -ne $receipt.$hashKey -or
                (Get-FileHash -LiteralPath (Join-Path $project $binding.$pathKey)).Hash -ne $binding.$hashKey) {
                throw "Media checksum or path differs for $($segments[$index])."
            }
        }
        $bindings += $binding
        $records += $receipt
    }

    if ($item.captureClass -eq 'COMPOSITE') {
        $compositePath = "$takeRoot/CompositeBinding.json"
        $composite = Get-Content -LiteralPath (Join-Path $project $compositePath) -Encoding UTF8 -Raw | ConvertFrom-Json
        $first, $second = $records.localEventFrames
        if ($composite.shotId -ne $Shot -or $composite.takeId -ne $TakeId -or
            $composite.masterInFrame -ne $row.startFrame -or $composite.masterOutFrameExclusive -ne $row.endFrameExclusive -or
            !$first.matchAlias -or $first.matchAlias -ne $second.matchAlias -or $first.puzzleStage -ne $second.puzzleStage -or
            $null -eq $first.senderRevision -or $first.senderRevision -ne $second.senderRevision) {
            throw 'The composition needs matching event receipts and full master coverage.'
        }
        $row | Add-Member -Name binding -MemberType NoteProperty -Value $compositePath -Force
    } else {
        $binding = $bindings[0]
        if (($binding.outFrameExclusive - $binding.inFrame) -ne $item.durationFrames -or
            ($null -ne $item.capture.eventTargetFrame -and $binding.eventAlignment.masterFrame -ne $item.capture.eventTargetFrame)) {
            throw 'The replacement does not meet the planned duration or event alignment.'
        }
    }
    $row.inputs = $bindings
    $temporary = Join-Path (Split-Path -Parent $editPath) ([IO.Path]::GetRandomFileName())
    $backup = "$temporary.previous"
    try {
        ConvertTo-Json -InputObject @($inventory | ForEach-Object { $_ }) -Depth 40 |
            Set-Content -LiteralPath $temporary -Encoding UTF8
        [IO.File]::Replace($temporary, $editPath, $backup)
    } finally {
        foreach ($path in @($temporary, $backup)) {
            if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path }
        }
    }
    $bindings | Select-Object sourceKey,takeId,path,sha256
    return
}

if ($Mode -in 'Short','Gdi') {
    if (!$TakeId -or !$PlayerId -or !$NativeTools -or $Shot -notin $live.id) {
        throw 'Live capture requires a live Shot, TakeId, PlayerId and NativeTools directory.'
    }
    $player = Get-Process -Id $PlayerId -ErrorAction Stop
    if ($player.ProcessName -ne 'V3Gameplay' -or !$player.MainWindowHandle) { throw 'Use a visible V3Gameplay window.' }
    $exe = $player.Path
    $build = Split-Path -Parent $exe
    $assembly = Join-Path $build 'V3Gameplay_Data/Managed/Assembly-CSharp.dll'
    $sourceFile = Join-Path $build 'ReleaseSource.txt'
    if (!(Test-Path -LiteralPath $sourceFile)) { $sourceFile = Join-Path $build 'DeveloperBuildSource.txt' }
    $source = Select-String -LiteralPath $sourceFile -Pattern '^source=([0-9a-f]{40})$'
    if (@($source).Count -ne 1) { throw 'The Player does not have a unique release source label.' }
    $native = (Resolve-Path -LiteralPath $NativeTools).Path
    $loopback = (Resolve-Path -LiteralPath (Join-Path $native 'TrailerProcessLoopback.exe')).Path
    $work = Join-Path $project "Marketing/Working/Gameplay/$Shot/$TakeId"
    $space = ([System.IO.DriveInfo]::new([System.IO.Path]::GetPathRoot($project))).AvailableFreeSpace
    $requiredSpace = if ($Mode -eq 'Short') { 2560L * 1440L * 4 * $MaxFps * $Seconds + 1GB } else { 1GB }
    if ($space -lt $requiredSpace) {
        throw 'Insufficient free disk space for a bounded raw take and encoded output.'
    }
    New-Item -ItemType Directory -Path $work -ErrorAction Stop | Out-Null
    $receipt = [ordered]@{
        status = 'DIAGNOSTIC'
        shotId = $Shot
        takeId = $TakeId
        sourceCommit = $source.Matches[0].Groups[1].Value
        sourceLabel = Split-Path -Leaf $sourceFile
        exeHash = (Get-FileHash -LiteralPath $exe).Hash
        assemblyHash = (Get-FileHash -LiteralPath $assembly).Hash
        captureClass = ($live | Where-Object id -eq $Shot).captureClass
        captureApi = if ($Mode -eq 'Gdi') { 'gdigrab HWND / NV12 / AMD AMF' } else { 'Windows.Graphics.Capture' }
        audioApi = 'WASAPI_PROCESS_LOOPBACK'
        playerId = $PlayerId
        hwnd = $player.MainWindowHandle.ToInt64()
        requestedSeconds = $Seconds
        maxCaptureFps = if ($Mode -eq 'Gdi') { 30 } else { $MaxFps }
        privacyReview = 'PENDING'
        approval = 'DIAGNOSTIC_ONLY'
    }
    $receipt | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $work 'probe.json') -Encoding UTF8
    Start-Sleep -Seconds $WarmupSeconds
    $player.Refresh()
    if ($player.HasExited -or $player.MainWindowHandle.ToInt64() -ne $receipt.hwnd) {
        throw 'Player window changed during warmup.'
    }
    if ($Mode -eq 'Gdi') {
        . (Join-Path $PSScriptRoot 'Record-TrailerGdi.ps1')
        Start-TrailerGdi -Window $player.MainWindowHandle -PlayerId $PlayerId -Seconds $Seconds -Work $work `
            -Ffmpeg $Ffmpeg -Loopback $loopback -RecordingSignal $RecordingSignal
        Get-Item -LiteralPath $work
        return
    }
    $recorder = (Resolve-Path -LiteralPath (Join-Path $native 'TrailerWindowCapture.exe')).Path
    $audio = Start-Process -FilePath $loopback -ArgumentList @($PlayerId, ($Seconds + 8), ('"' + $work + '"')) -PassThru -WindowStyle Hidden
    [void]$audio.Handle
    try {
        Start-Sleep -Seconds 1
        & $recorder $receipt.hwnd $PlayerId $Seconds $MaxFps $work
        if ($LASTEXITCODE -ne 0) { throw ("WGC capture failed with exit code {0}." -f $LASTEXITCODE) }
        if (!$audio.WaitForExit(11000) -or $audio.ExitCode -ne 0) { throw 'WASAPI capture failed.' }
    }
    finally {
        if (!$audio.HasExited) { Stop-Process -Id $audio.Id }
        $audio.Dispose()
    }
    Get-Item -LiteralPath $work
    return
}

if (!$Take) { throw 'Postprocessing requires a take directory.' }
$root = (Resolve-Path -LiteralPath $Take).Path
if ($Mode -eq 'TagGdi') {
    $tagged = Join-Path $root 'source-tagged.mkv'
    & $Ffmpeg -hide_banner -loglevel error -nostdin -n -i (Join-Path $root 'sample.mkv') -map 0:v:0 -c:v copy -bsf:v 'h264_metadata=video_full_range_flag=0:colour_primaries=1:transfer_characteristics=13:matrix_coefficients=1' $tagged
    if ($LASTEXITCODE -ne 0) { throw 'GDI color tagging failed. The original video is preserved.' }
    Get-Item -LiteralPath $tagged
    return
}
$window = Import-Csv -LiteralPath (Join-Path $root 'window.csv')
$clock = @(Import-Csv -LiteralPath (Join-Path $root 'video-clock.csv'))
$raw = Get-Item -LiteralPath (Join-Path $root 'frames.bgra')
$width = [int]$window.width
$height = [int]$window.height
if ($width -lt 320 -or $height -lt 180 -or $width -gt 2560 -or $height -gt 1440 -or
    $clock.Count -lt 2 -or $raw.Length -ne 4L * $width * $height * $clock.Count) {
    throw 'Incomplete or invalid raw WGC take.'
}
$timestamps = [long[]]::new($clock.Count)
$first = [long]$clock[0].qpc100ns
for ($i = 0; $i -lt $clock.Count; $i++) {
    $timestamps[$i] = [long]$clock[$i].qpc100ns - $first
    if ($clock[$i].frame -ne $i -or ($i -gt 0 -and $timestamps[$i] -le $timestamps[$i - 1])) {
        throw 'Invalid WGC frame sequence.'
    }
}

# A balanced expression maps each sequential raw frame back to its original WGC PTS.
function Get-PtsExpression([int]$First, [int]$Last) {
    if ($First -eq $Last) { return $timestamps[$First].ToString([cultureinfo]::InvariantCulture) }
    $middle = ($First + $Last) -shr 1
    $left = Get-PtsExpression $First $middle
    $right = Get-PtsExpression ($middle + 1) $Last
    "if(lt(N,$($middle + 1)),$left,$right)"
}
$pts = Get-PtsExpression 0 ($timestamps.Count - 1)
$filter = Join-Path $root 'encode-filter.txt'
# zscale consumes planar sRGB RGB and converts transfer, matrix and range to SDR BT.709.
"settb=1/10000000,setpts='$pts',format=gbrp,zscale=matrixin=gbr:transferin=iec61966-2-1:primariesin=709:rangein=full:matrix=709:transfer=709:primaries=709:range=limited,format=yuv420p" |
    Set-Content -LiteralPath $filter -Encoding ASCII
$video = Join-Path $root 'source.mp4'
& $Ffmpeg -hide_banner -loglevel error -nostdin -n -f rawvideo -pixel_format bgra -video_size "${width}x${height}" -framerate 30 -i $raw.FullName '-/vf' $filter -c:v libx264 -preset fast -threads 2 -bf 0 -crf 16 -fps_mode passthrough -enc_time_base '1:10000000' -video_track_timescale 10000000 -color_range tv -colorspace bt709 -color_trc bt709 -color_primaries bt709 $video
if ($LASTEXITCODE -ne 0) { throw 'Offline encode failed. The raw take is preserved.' }
Get-Item -LiteralPath $video
