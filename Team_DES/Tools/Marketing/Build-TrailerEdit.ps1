[CmdletBinding()]
param(
    [string]$Ffprobe = 'ffprobe',
    [string]$Evidence = 'Docs/Development/Trailer/V3',
    [string]$Working = 'Marketing/Working/Trailer04',
    [switch]$ListVerified
)

. "$PSScriptRoot/TrailerEdit.Common.ps1"

$manifest = Read-EditJson "$PSScriptRoot/TrailerManifest.json"
$settings = Read-EditJson "$PSScriptRoot/TrailerEditSettings.json"
$inputs = Read-EditJson "$Evidence/AdaptiveEditInputs.json"
$accepted = Read-EditJson "$Evidence/adaptive-accepted-hashes.json"
$cinematics = Read-EditJson "$Evidence/adaptive-cinematic-revalidation.json"
if ($inputs.Count -ne 41 -or $accepted.Count -ne 37 -or $cinematics.Count -ne 4) {
    throw 'Accepted source inventory differs.'
}
$hashes = @{}
$media = @{}
$audio = @{}
$used = @{}
$cursor = 0
$bindings = foreach ($slot in $inputs) {
    $id = $slot.shotId
    $planned = $manifest.shots | Where-Object id -eq $id
    $length = $slot.endFrameExclusive - $slot.startFrame
    if ($planned.startFrame -ne $cursor -or $planned.startFrame -ne $slot.startFrame -or
        $planned.endFrameExclusive -ne $slot.endFrameExclusive -or $planned.durationFrames -ne $length -or $length -le 0) {
        throw "Master boundary differs for $id."
    }
    $cursor = $slot.endFrameExclusive
    $composite = $null
    if ($id -eq 'SH14') {
        $composite = Read-EditJson $slot.binding
        if ($composite.masterStrategy -ne 'SEQUENTIAL_SAME_EVENT' -or
            $composite.event.puzzleStage -ne 0 -or $composite.event.senderRevision -ne 2 -or
            $composite.masterInFrame -ne $slot.startFrame -or $composite.masterOutFrameExclusive -ne $cursor -or
            $composite.sourceEventMasterFrame -ne $slot.eventTargetFrame -or
            ($slot.inputs.sourceKey -join ',') -ne 'SH14_A,SH14_B' -or
            $composite.event.aInputQpc100ns -ge $composite.event.bReplicationObservationQpc100ns -or
            $slot.inputs[0].pcmPath -ne $slot.inputs[1].pcmPath) { throw 'SH14 composite differs.' }
    }
    $segmentCursor = $slot.startFrame
    $segments = foreach ($s in $slot.inputs) {
        $cinematic = $s.state -eq 'VERIFIED_CINEMATIC'
        $receiptPath = $s.captureManifest
        if ($cinematic) { $receiptPath = Join-Path (Split-Path $s.path) 'CaptureManifest.json' }
        $receipt = Read-EditJson $receiptPath
        if ($receipt.path -ne $s.path -or $receipt.sha256 -ne $s.sha256 -or $receipt.sourceKey -ne $s.sourceKey -or
            $receipt.takeId -ne $s.takeId -or $receipt.status -ne 'VERIFIED' -or
            $receipt.approval.status -ne 'TECHNICALLY_ACCEPTED') { throw "Receipt differs for $($s.sourceKey)." }
        if (-not $hashes.ContainsKey($s.path)) { $hashes[$s.path] = Get-EditHash $s.path }
        if ($hashes[$s.path] -ne $s.sha256) { throw "Video hash mismatch for $($s.path)" }
        if (-not $media.ContainsKey($s.path)) {
            $probe = Get-EditProbe @('-select_streams','v:0','-show_streams','-show_packets',
                '-show_entries','packet=pts_time',$s.path)
            $pts = @($probe.packets | ForEach-Object {
                [long]([double]::Parse($_.pts_time, [Globalization.CultureInfo]::InvariantCulture) * 1000000)
            } | Sort-Object)
            $media[$s.path] = @{ stream = $probe.streams[0]; pts = $pts }
        }
        $item = $media[$s.path]
        $v = $item.stream
        if ($v.width * 9 -ne $v.height * 16 -or $v.color_range -ne 'tv' -or $v.color_space -ne 'bt709' -or
            $v.color_primaries -ne 'bt709' -or $v.pix_fmt -ne 'yuv420p' -or
            $v.color_transfer -notin 'bt709','iec61966-2-1') { throw "Unbound color or geometry for $($s.path)." }
        $start = $segmentCursor
        $end = $cursor
        $pin = $null
        $offset = $null
        $masks = @()
        $pcm = $null
        if ($cinematic) {
            $reference = $cinematics | Where-Object path -eq $s.path
            if ($reference.result -ne 'PASS' -or $reference.sha256 -ne $s.sha256 -or
                $reference.count -ne $item.pts.Count -or $reference.fps -ne $receipt.fpsAndTiming.fps -or
                $receipt.audioStatus -ne 'SILENT') { throw "Cinematic verification differs for $id." }
            $first = $s.verifiedTrim.inFrame
            $out = $s.verifiedTrim.outFrameExclusive
            if ($first -ne $receipt.fpsAndTiming.plannedTrim.inFrame -or
                $out -ne $receipt.fpsAndTiming.plannedTrim.outFrameExclusive -or $out - $first -ne $length) {
                throw "Cinematic samples differ for $id."
            }
            $inUs = $item.pts[$first]
            $outUs = $item.pts[$out]
        } else {
            $reference = $accepted | Where-Object sourceKey -eq $s.sourceKey
            if ($reference.shot -ne $id -or $reference.takeId -ne $s.takeId -or
                $reference.video -ne $s.path -or $reference.videoSha256 -ne $s.sha256 -or
                $reference.pcm -ne $s.pcmPath -or $reference.pcmSha256 -ne $s.audioSha256 -or
                $reference.captureManifest -ne $receiptPath -or $receipt.audioSha256 -ne $s.audioSha256 -or
                $receipt.pcmPath -ne $s.pcmPath -or $s.inputState -ne 'TECHNICALLY_ACCEPTED_INTERNAL') {
                throw "Accepted input index differs for $($s.sourceKey)."
            }
            $used[$s.sourceKey] = $true
            $sourceBinding = Read-EditJson (Join-Path (Split-Path $receiptPath) 'EditBinding.json')
            if ($composite) {
                $sourceBinding = $composite.sources | Where-Object sourceKey -eq $s.sourceKey
                if ($receipt.matchAlias -ne $composite.event.matchAlias -or $receipt.localEventFrames.senderRevision -ne 2 -or
                    $s.masterInFrame -ne $start -or $sourceBinding.masterOutFrameExclusive -ne $s.masterOutFrameExclusive) {
                    throw 'SH14 source sequence differs.'
                }
                $end = $s.masterOutFrameExclusive
                $offset = [long]$s.wavInSample - [long][Math]::Round($s.inPtsUs * .048)
            } else {
                $offset = $receipt.eventClockMap.audioAdvanceSamples
                if ($null -eq $offset -or $offset -ne $s.audioAdvanceSamples) { throw "Alignment differs for $id." }
            }
            foreach ($key in 'sourceKey','inFrame','outFrameExclusive','inPtsUs','outPtsUsExclusive','wavInSample','wavOutSampleExclusive') {
                if ($sourceBinding.$key -ne $s.$key) { throw "$key differs in $id take binding." }
            }
            $first = $s.inFrame
            $out = $s.outFrameExclusive
            $inUs = $s.inPtsUs
            $outUs = $s.outPtsUsExclusive
            if (($reference.trimFrames -join ',') -ne "$first,$out" -or
                ($reference.trimPtsUs -join ',') -ne "$inUs,$outUs" -or
                $v.width -ne $s.width -or $v.height -ne $s.height -or
                [Math]::Abs($item.pts[$first] - $inUs) -gt 1000 -or
                $outUs -le $item.pts[$out-1] -or $outUs -gt ($item.pts[$out] + 1000)) {
                throw "Source PTS or geometry differs for $($s.sourceKey)."
            }
            if (-not $hashes.ContainsKey($s.pcmPath)) {
                $hashes[$s.pcmPath] = Get-EditHash $s.pcmPath
                $audio[$s.pcmPath] = (Get-EditProbe @('-select_streams','a:0','-show_streams',$s.pcmPath)).streams[0]
            }
            $pcm = $audio[$s.pcmPath]
            if ($hashes[$s.pcmPath] -ne $s.audioSha256 -or $pcm.sample_rate -ne 48000 -or
                $pcm.channels -ne 2 -or $pcm.codec_name -notlike 'pcm_*' -or
                $s.wavInSample -lt 0 -or $s.wavOutSampleExclusive -gt $pcm.duration_ts) {
                throw "Invalid source PCM for $($s.sourceKey)."
            }
            foreach ($rect in $s.requiredMaskRectsPx) {
                $masks += @{ rect = @($rect); reason = 'Castle peripheral glyphs' }
            }
            foreach ($rect in $s.requiredMasks) {
                $masks += @{ rect = @($rect); sourceFramesInclusive = @($s.maskSourceFrames); reason = 'Private keypad and prompt' }
            }
            $extensions = $settings.sourceMaskExtensions.PSObject.Properties[$s.sourceKey]
            if ($extensions) { $masks += @($extensions.Value) }
            if ($v.width -eq 640) {
                $masks += @{ rect = @(523,338,117,16); reason = 'Development Build footer' }
            } else {
                $masks += @{ rect = @(1482,880,118,14); reason = 'Development Build footer' }
            }
            foreach ($mask in $masks) {
                $x,$y,$w,$h = $mask.rect
                if ($x -lt 0 -or $y -lt 0 -or $w -le 0 -or $h -le 0 -or
                    $x+$w -gt $v.width -or $y+$h -gt $v.height) { throw "Mask exceeds source bounds for $($s.sourceKey)." }
            }
            if ($id -eq 'SH22') {
                $event = $receipt.localEventFrames | Where-Object cue -eq 'GemPickup'
                if ($event.frame -ne 177 -or $s.eventAlignment.firstPickupFrame -ne $event.frame -or
                    $s.eventAlignment.masterFrame -ne 2016 -or $slot.eventTargetFrame -ne 2016 -or
                    [Math]::Abs($item.pts[$event.frame] - $s.eventAlignment.originalPtsUs) -gt 1000) {
                    throw 'First acquisition binding differs.'
                }
                $pin = @{ sourceFrame = $event.frame; masterFrame = 2016; audioEvent = $event }
            }
            if ($s.sourceKey -eq 'SH14_A') {
                $pin = @{ sourceFrame = $composite.event.aInputFrame; masterFrame = $slot.eventTargetFrame }
            }
        }
        if ($pin) { $pin.sourcePtsUs = $item.pts[$pin.sourceFrame] }
        $segmentCursor = $end
        [pscustomobject]@{
            sourceKey = $s.sourceKey; takeId = $s.takeId; path = $s.path; sha256 = $s.sha256
            pcmPath = $s.pcmPath; audioSha256 = $s.audioSha256; captureManifest = $receiptPath
            sourceWidth = $v.width; sourceHeight = $v.height; sourceFps = $v.avg_frame_rate; sourceTimeBase = $v.time_base
            sourceTransfer = $v.color_transfer; sourceRange = $v.color_range; sourceMatrix = $v.color_space
            sourcePrimaries = $v.color_primaries; sourcePixelFormat = $v.pix_fmt
            sourceInFrame = $first; sourceOutFrameExclusive = $out; inPtsUs = $inUs; outPtsUsExclusive = $outUs
            decodedGridStartUs = $item.pts[$first]; decodedGridEndUs = $item.pts[$out]
            boundPtsUs = @($item.pts[$first..($out-1)]); masterStart = $start; masterEndExclusive = $end
            playbackSpeed = $(if ($id -eq 'SH02') { 0.5 } else { 1 })
            crop = 'Full 16:9 client'; sourcePixelMasks = $masks; eventPin = $pin
            audioInSample = $s.wavInSample; audioOutSampleExclusive = $s.wavOutSampleExclusive; audioOffsetSamples = $offset
            sourcePcmSamples = $pcm.duration_ts; rightIds = @($receipt.rightIds); approval = $receipt.approval
        }
    }
    if (($id -ne 'SH41' -and $segmentCursor -ne $cursor) -or ($id -eq 'SH41' -and @($segments).Count)) {
        throw "Shot coverage failed for $id."
    }
    [pscustomobject]@{
        shotId = $id; startFrame = $slot.startFrame; endFrameExclusive = $cursor
        durationFrames = $length; seconds = $length / 30; transition = $planned.edit.transition
        eventTargetFrame = $slot.eventTargetFrame; captureClass = $slot.captureClass; inputs = @($segments)
        choice = $(switch ($id) {
            'SH14' { 'SEQUENTIAL_SAME_EVENT' }
            'SH28' { 'SHOCK_RING_AND_KNOCKBACK_ONLY_60F' }
            'SH41' { 'GENERATED_CARD' }
        })
        compositeEvent = $composite.event
    }
}
if ($cursor -ne 3300 -or $used.Count -ne $accepted.Count) { throw 'Incomplete accepted inventory or master.' }
if ($ListVerified) { $bindings.inputs | Select-Object sourceKey,takeId,path,sha256; return }
New-Item -ItemType Directory -Force $Working | Out-Null
Write-EditJson "$Working/EditBindings.json" @($bindings)
"Verified $($bindings.Count) slots, $($used.Count) live keys and $($cinematics.Count) cinematic takes."
