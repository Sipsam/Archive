[CmdletBinding(DefaultParameterSetName='Take')]
param(
    [Parameter(Mandatory,ParameterSetName='Take')][string]$Take,
    [Parameter(Mandatory,ParameterSetName='Manifest')][string]$CaptureManifest,
    [string]$Ffprobe = $(if ($env:TWIN_EDGE_FFPROBE) { $env:TWIN_EDGE_FFPROBE } else { 'ffprobe' })
)
$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$plan = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'TrailerManifest.json') -Encoding UTF8 -Raw | ConvertFrom-Json

function Assert-Timing($item, $timing) {
    $trim = $item.edit.sourceSegments[0]
    if ($timing.fps -ne $item.capture.sourceFps -or $timing.fullCount -ne $item.capture.minSourceFrames -or
        $timing.plannedTrim.sourceKey -ne $trim.sourceKey -or $timing.plannedTrim.inFrame -ne $trim.inFrame -or
        $timing.plannedTrim.outFrameExclusive -ne $trim.outFrameExclusive -or
        $timing.preHandleFrames -ne $item.capture.preHandleFrames -or $timing.postHandleFrames -ne $item.capture.postHandleFrames -or
        $timing.playbackSpeed.numerator -ne $item.edit.playbackSpeed.numerator -or
        $timing.playbackSpeed.denominator -ne $item.edit.playbackSpeed.denominator) { throw 'Source timing differs from plan.' }
    if (!$timing.shortTake -and ($timing.count -lt $timing.fullCount -or $timing.firstSample -ne 0)) {
        throw 'Full take does not cover the planned source range.'
    }
    if ($timing.shortTake -and ($timing.count -lt 2 -or $timing.firstSample -ne $trim.inFrame -or
        $timing.firstSample + $timing.count -gt $trim.outFrameExclusive)) { throw 'Invalid short-take frame range.' }
}

if ($PSCmdlet.ParameterSetName -eq 'Take') {
    $root = (Resolve-Path -LiteralPath $Take).Path
    $receipt = Get-Content -LiteralPath (Join-Path $root 'capture-receipt.json') -Encoding UTF8 -Raw | ConvertFrom-Json
    $item = $plan.shots | Where-Object id -eq $receipt.shotId
    if (!$item -or $receipt.status -ne 'CAPTURED' -or $receipt.sourceKey -ne $item.edit.sourceSegments[0].sourceKey) {
        throw 'Invalid capture receipt.'
    }
    $timing = $receipt.fpsAndTiming
    Assert-Timing $item $timing
    $frames = @(Get-Content -LiteralPath (Join-Path $root 'frames.jsonl') -Encoding UTF8 | ForEach-Object { ConvertFrom-Json $_ })
    $pngs = @(Get-ChildItem -LiteralPath $root -Filter 'frame_*.png' -File)
    if ($frames.Count -ne $timing.count -or $pngs.Count -ne $timing.count) { throw 'Unexpected frame count.' }
    $duplicates = 0
    $previousHash = ''
    $previousWall = -1
    for ($i = 0; $i -lt $frames.Count; $i++) {
        $frame = $frames[$i]
        $name = 'frame_{0:D6}.png' -f $i
        $index = $i + $timing.firstSample
        if ($frame.frameId -ne $i -or $frame.frameIndex -ne $index -or
            [math]::Abs($frame.plannedSampleTime - $index / $timing.fps) -gt 0.000001 -or
            $frame.wallSeconds -le $previousWall -or $frame.sourceFps -ne $timing.fps -or
            $frame.path -ne $name -or $frame.saveResult -ne 'SAVED' -or
            $frame.width -ne $plan.width -or $frame.height -ne $plan.height -or $frame.pose.cameraCollision -ne 'CLEAR') {
            throw "Invalid frame receipt $i."
        }
        $hash = (Get-FileHash -LiteralPath (Join-Path $root $name)).Hash
        if ($hash -eq $previousHash) { $duplicates++ }
        $previousHash = $hash
        $previousWall = $frame.wallSeconds
    }
    $speeds = $frames | Measure-Object -Property captureSaveSeconds -Average -Maximum
    [pscustomobject]@{ result = 'PASS'; count = $frames.Count; adjacentDuplicatePngs = $duplicates
        averageCaptureSaveSeconds = $speeds.Average; maximumCaptureSaveSeconds = $speeds.Maximum }
    return
}

$record = Get-Content -LiteralPath $CaptureManifest -Encoding UTF8 -Raw | ConvertFrom-Json
foreach ($field in 'sourceKey','takeId','status','path','pcmPath','sha256','audioSha256','sourceCommit','captureClass',
    'scenePaths','resolvedAnchorIds','cameraPoses','actorSlotAndAlias','costumeId','deviceAndGraphics','fpsAndTiming',
    'mediaProbe','rightIds','privacyReview','approval','exeHash','assemblyHash') {
    if (!$record.PSObject.Properties[$field]) { throw "Missing manifest field $field." }
}
$item = $plan.shots | Where-Object { $_.edit.sourceSegments.sourceKey -contains $record.sourceKey }
if (!$item -or $item.captureClass -ne $record.captureClass -or $record.resolvedAnchorIds -notcontains $item.anchorId) {
    throw 'Capture manifest does not match the planned source.'
}
Assert-Timing $item $record.fpsAndTiming
if ($record.sourceCommit -notmatch '^[0-9a-f]{40}$' -or $record.path -notmatch '^Marketing/(Footage|Working)/[A-Za-z0-9_./-]+\.mp4$' -or
    ($record.path -split '/') -contains '..' -or $record.pcmPath -or $record.audioSha256 -or
    $record.exeHash -or $record.assemblyHash -or $record.audioStatus -ne 'SILENT') { throw 'Invalid offline source or audio metadata.' }
$media = Join-Path $project $record.path
if ((Get-FileHash -LiteralPath $media).Hash -ne $record.sha256) { throw 'Media SHA-256 differs.' }
$takeDirectory = Split-Path -Parent $media
foreach ($binding in @{ 'capture-receipt.json' = $record.captureReceiptSha256; 'frames.jsonl' = $record.framesReceiptSha256 }.GetEnumerator()) {
    if (!$binding.Value -or (Get-FileHash -LiteralPath (Join-Path $takeDirectory $binding.Key)).Hash -ne $binding.Value) {
        throw "Receipt SHA-256 differs for $($binding.Key)."
    }
}
$probeRaw = & $Ffprobe -v error -show_streams -show_frames -show_entries 'stream=codec_name,codec_type,width,height,pix_fmt,color_range,color_space,color_transfer,color_primaries,r_frame_rate,avg_frame_rate,time_base,duration_ts,nb_frames:frame=best_effort_timestamp,pkt_duration' -of json $media
if ($LASTEXITCODE -ne 0) { throw "ffprobe could not read $media." }
$probe = ($probeRaw -join [Environment]::NewLine) | ConvertFrom-Json
$stream = $probe.streams[0]
$timing = $record.fpsAndTiming
if ($probe.streams.Count -ne 1 -or $stream.codec_name -ne 'h264' -or $stream.codec_type -ne 'video' -or
    $stream.width -ne $plan.width -or $stream.height -ne $plan.height -or $stream.pix_fmt -ne 'yuv420p' -or
    $stream.color_range -ne 'tv' -or $stream.color_space -ne 'bt709' -or $stream.color_transfer -ne 'bt709' -or
    $stream.color_primaries -ne 'bt709' -or $stream.time_base -ne '1/60000' -or
    $stream.r_frame_rate -ne "$($timing.fps)/1" -or $stream.avg_frame_rate -ne "$($timing.fps)/1" -or
    $probe.frames.Count -ne $timing.count -or [int]$stream.nb_frames -ne $timing.count) {
    throw 'Media stream differs from the planned SDR source grid.'
}
$step = 60000 / $timing.fps
if ($stream.duration_ts -ne $step * $timing.count) { throw 'Wrong media duration.' }
for ($i = 0; $i -lt $probe.frames.Count; $i++) {
    if ($probe.frames[$i].best_effort_timestamp -ne $i * $step) { throw "Non-CFR presentation time at frame $i." }
}
foreach ($field in 'codec_name','codec_type','width','height','pix_fmt','color_range','color_space','color_transfer',
    'color_primaries','r_frame_rate','avg_frame_rate','time_base','duration_ts','nb_frames') {
    if ($stream.$field -ne $record.mediaProbe.$field) { throw "Stored media probe differs for $field." }
}
[pscustomobject]@{ result = 'PASS'; count = $timing.count; fps = $timing.fps
    durationSeconds = $timing.count / $timing.fps; sha256 = $record.sha256; path = $record.path }
