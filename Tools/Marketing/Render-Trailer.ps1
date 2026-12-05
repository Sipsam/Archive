[CmdletBinding()]
param(
    [ValidatePattern('^SH(0[1-9]|[1-3][0-9]|4[0-3])$')][string]$Shot,
    [ValidateSet('Both','Review','Clean')][string]$Variant = 'Both',
    [switch]$R1,
    [string]$Working,
    [string]$Output = 'Marketing/Output',
    [string]$Ffmpeg = 'ffmpeg',
    [string]$Ffprobe = 'ffprobe',
    [switch]$VideoOnly
)

. "$PSScriptRoot/TrailerEdit.Common.ps1"

if (-not $Working) {
    $Working = if ($R1) { 'Marketing/Working/Trailer04R1' } else { 'Marketing/Working/Trailer04' }
}
$manifestPath = if ($R1) { "$Working/RenderManifest.json" } else { "$PSScriptRoot/TrailerManifest.json" }
$settingsPath = if ($R1) { "$Working/EditSettings.json" } else { "$PSScriptRoot/TrailerEditSettings.json" }

$manifest = Read-EditJson $manifestPath
$bindings = Read-EditJson "$Working/EditBindings.json"
$font = $manifest.textStyle.fontAsset
$fontHash = Get-EditHash $font
if (-not (Test-Path -LiteralPath (Join-Path (Split-Path $font) 'OFL.txt'))) { throw 'Font license missing.' }
$ffVersion = Invoke-EditTool $Ffmpeg @('-version') | Select-Object -First 1
$config = Read-EditJson $settingsPath
$color = @('-pix_fmt','yuv420p','-color_range','tv','-colorspace','bt709','-color_trc','bt709','-color_primaries','bt709')

function Get-VideoSegment($Source) {
    $duration = $Source.masterEndExclusive - $Source.masterStart
    $start = $Source.decodedGridStartUs
    $end = $Source.outPtsUsExclusive
    $chain = @("trim=start_frame=$($Source.sourceInFrame):end_frame=$($Source.sourceOutFrameExclusive)")
    foreach ($mask in $Source.sourcePixelMasks) {
        $x,$y,$w,$h = $mask.rect
        $enable = ''
        if ($mask.sourceFramesInclusive) {
            $first = $mask.sourceFramesInclusive[0] - $Source.sourceInFrame
            $last = $mask.sourceFramesInclusive[1] - $Source.sourceInFrame
            $enable = ":enable='between(n,$first,$last)'"
        }
        $chain += "drawbox=x=${x}:y=${y}:w=${w}:h=${h}:color=0x171614:t=fill$enable"
    }
    if ($Source.playbackSpeed -eq 0.5) {
        # One sample per output frame. Converting 60 to 30 before stretching would drop half the samples.
        $chain += 'settb=1/30','setpts=N'
    } else {
        $chain += 'settb=1/1000000'
        $scaled = "(PTS-$start)*$duration*1000000/30/($end-$start)"
        if ($Source.eventPin) {
            $sourcePin = $Source.eventPin.sourcePtsUs
            $targetPin = $Source.eventPin.masterFrame - $Source.masterStart
            $scaled = "if(lt(PTS,$sourcePin),(PTS-$start)*$targetPin*1000000/30/($sourcePin-$start),($targetPin+(PTS-$sourcePin)*($duration-$targetPin)/($end-$sourcePin))*1000000/30)"
        }
        # A tiny negative bias keeps exact frame boundaries from rounding forward after rational rescaling.
        $chain += "setpts='max(0,$scaled-2)'"
    }
    $chain += 'fps=fps=30:start_time=0:round=up:eof_action=pass',
        "tpad=stop_mode=clone:stop=$duration","trim=end_frame=$duration",'settb=1/30','setpts=N'
    if ($Source.sourceTransfer -eq 'iec61966-2-1') {
        # Signal is already limited-range BT.709 YCbCr. Transform the declared sRGB transfer only.
        $chain += 'zscale=transferin=iec61966-2-1:transfer=bt709:matrixin=bt709:matrix=bt709:primariesin=bt709:primaries=bt709:rangein=limited:range=limited'
    }
    if ($Source.cropPx) {
        $width,$height,$x,$y = $Source.cropPx
        $chain += "crop=${width}:${height}:${x}:${y}"
    }
    if ($Source.grade) {
        $grade = foreach ($property in $Source.grade.PSObject.Properties) {
            "$($property.Name)=$(Format-EditNumber $property.Value)"
        }
        if ($grade) { $chain += "eq=$($grade -join ':')" }
    }
    $chain += 'scale=1920:1080:flags=lanczos:in_range=tv:out_range=tv','setsar=1','format=yuv420p'
    $chain -join ','
}

function Get-TextFilters($Binding, $Cues) {
    foreach ($cue in $Cues) {
        $id = $cue.id
        $textFile = "$Working/text-$id.txt"
        Write-EditText $textFile $cue.text
        $start = $cue.startFrame - $Binding.startFrame
        $end = $cue.endFrameExclusive - $Binding.startFrame
        $center = $cue.centerPx
        $position = $config.textPositions.PSObject.Properties["$($Binding.shotId).$id"]
        if ($position) { $center = $position.Value }
        $alpha = '1'
        if ($cue.fadeInFrames) { $alpha = "min($alpha,(n-($start))/$($cue.fadeInFrames))" }
        if ($cue.fadeOutFrames) { $alpha = "min($alpha,(($end)-n)/$($cue.fadeOutFrames))" }
        $fill = $manifest.textStyle.fill.Replace('#','0x')
        if ($cue.fill) { $fill = $cue.fill.Replace('#','0x') }
        $shadow = $manifest.textStyle.shadow.Replace('#','0x')
        $edge = if ($R1) { ':borderw=1.4:bordercolor=0x141311@0.82' } else { '' }
        "drawtext=fontfile='$font':textfile='$textFile':expansion=none:fontsize=$($cue.fontSizePx):fontcolor=${fill}:shadowcolor=${shadow}:shadowx=2:shadowy=3${edge}:x=$($center[0])-tw/2:y=$($center[1])-th/2:alpha='max(0,$alpha)':enable='gte(n,$start)*lt(n,$end)'"
    }
}

function Render-EditShot($Binding, $Review) {
    $cues = @($manifest.textCues | Where-Object {
        $_.startFrame -lt $Binding.endFrameExclusive -and $_.endFrameExclusive -gt $Binding.startFrame -and
        ($Review -or $_.variant -eq 'both')
    })
    $name = $Binding.shotId
    if ($cues | Where-Object variant -eq 'copy') { $name += '-Review' }
    $mp4 = "$Working/$name.mp4"
    $graphFile = "$Working/$name.video.ffgraph"
    $argsIn = @()
    $graph = @()
    if ($Binding.inputs.Count -eq 0) {
        $fill = $manifest.textStyle.cardFill.Replace('#','0x')
        # Interpret the card picker as RGB and encode the pixels into limited-range 709 YCbCr.
        $argsIn = @('-f','lavfi','-i',"color=c=${fill}:s=1920x1080:r=30,format=rgb24")
        $graph += '[0:v]scale=out_color_matrix=bt709:out_range=tv,format=yuv420p,setsar=1[base]'
    } else {
        for ($i = 0; $i -lt $Binding.inputs.Count; $i++) {
            $source = $Binding.inputs[$i]
            $argsIn += @('-threads','2','-i',$source.path)
            $graph += "[${i}:v]$(Get-VideoSegment $source)[s$i]"
        }
        if ($Binding.inputs.Count -eq 1) { $graph += '[s0]null[base]' }
        else { $graph += '[s0][s1]concat=n=2:v=1:a=0[base]' }
    }
    $filters = @()
    if ($Binding.transition.kind -eq 'fadeFromBlack') {
        $filters += "fade=t=in:s=0:n=$($Binding.transition.durationFrames)"
    }
    if ($Binding.endCard) {
        $filters += 'vignette=angle=PI/4',
            'drawbox=x=0:y=0:w=iw:h=ih:color=0x171614@0.52:t=fill',
            'drawbox=x=780:y=581:w=360:h=2:color=0xE4C386@0.82:t=fill'
    }
    $filters += @(Get-TextFilters $Binding $cues)
    $filters += 'setparams=range=limited:color_primaries=bt709:color_trc=bt709:colorspace=bt709','settb=1/30','setpts=N'
    $graph += "[base]$($filters -join ',')[v]"
    $graphText = $graph -join ";`n"
    $encode = @('-map','[v]','-an','-frames:v',"$($Binding.durationFrames)",'-fps_mode','cfr','-r','30',
        '-c:v','libx264','-profile:v','high','-preset','fast','-crf','19','-g','60','-threads','4',
        '-video_track_timescale','30000') + $color
    $signature = [ordered]@{
        ffmpeg = $ffVersion; inputHashes = @($Binding.inputs.sha256); graph = $graphText; encode = $encode
        cues = $cues; fontHash = $fontHash
    } | ConvertTo-Json -Depth 12 -Compress
    $receiptPath = "$Working/$name.render.json"
    $cacheRoots = @($Working)
    if ($R1) { $cacheRoots += 'Marketing/Working/Trailer04' }
    foreach ($cacheRoot in $cacheRoots) {
        $cachedVideo = "$cacheRoot/$name.mp4"
        $cachedReceipt = "$cacheRoot/$name.render.json"
        if ((Test-Path -LiteralPath $cachedReceipt) -and (Test-Path -LiteralPath $cachedVideo)) {
            $old = Read-EditJson $cachedReceipt
            if ($old.signature -ceq $signature -and $old.sha256 -eq (Get-EditHash $cachedVideo)) { return $cachedVideo }
        }
    }
    Write-Host "Rendering $name"
    Write-EditText $graphFile $graphText
    $temporary = "$Working/$name.pending.mp4"
    Invoke-EditTool $Ffmpeg (@('-nostdin','-v','error','-xerror','-y','-filter_complex_threads','2') +
        $argsIn + @('-/filter_complex',$graphFile) + $encode + @($temporary))
    $verified = Confirm-EditVideo $temporary $Binding.durationFrames
    Move-Item -LiteralPath $temporary -Destination $mp4 -Force
    Write-EditJson $receiptPath @{ signature = $signature; sha256 = Get-EditHash $mp4; decodedFrames = $verified.nb_read_frames }
    $mp4
}

$variants = if ($Variant -eq 'Both') { 'Review','Clean' } else { $Variant }
if ($Shot) {
    foreach ($name in $variants) { Render-EditShot ($bindings | Where-Object shotId -eq $Shot) ($name -eq 'Review') }
    return
}
if (-not $VideoOnly) {
    & "$PSScriptRoot/Build-TrailerAudio.ps1" -R1:$R1 -Working $Working -Ffmpeg $Ffmpeg -Ffprobe $Ffprobe
}
foreach ($name in $variants) {
    $files = foreach ($binding in $bindings) { Render-EditShot $binding ($name -eq 'Review') }
    $list = "$Working/$name.concat.txt"
    Join-EditMedia $files $list
    if ($VideoOnly) { continue }
    $prefix = if ($name -eq 'Clean') { 'Clean-Review' } else { 'Review' }
    $revision = if ($R1) { '-R1' } else { '' }
    $filename = "TwinEdge-Trailer-$prefix$revision-1080p.mp4"
    $pending = "$Working/$filename"
    Invoke-EditTool $Ffmpeg @('-nostdin','-v','error','-xerror','-y','-f','concat','-safe','0','-i',$list,
        '-i',"$Working/Trailer-Mix-AAC.m4a",'-map','0:v:0','-map','1:a:0','-map_metadata','-1',
        '-c','copy','-video_track_timescale','30000','-movflags','+faststart',$pending)
    $null = Confirm-EditVideo $pending $manifest.durationFrames
    New-Item -ItemType Directory -Force $Output | Out-Null
    Move-Item -LiteralPath $pending -Destination "$Output/$filename" -Force
    Write-Host "$Output/$filename"
}
