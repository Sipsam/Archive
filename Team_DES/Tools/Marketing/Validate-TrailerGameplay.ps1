[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Take,
    [switch]$Gdi,
    [switch]$TaggedGdiVideo,
    [ValidateRange(0,2147483647)][int]$TrimFirstFrame = 0,
    [ValidateRange(0,2147483647)][int]$TrimEndFrameExclusive = 0,
    [string]$Ffmpeg = 'ffmpeg',
    [string]$Ffprobe = 'ffprobe'
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath $Take).Path
$audioClock = @(Import-Csv -LiteralPath (Join-Path $root 'audio-clock.csv'))
$rejectedPath = Join-Path $root 'wgc-rejected.csv'
$rejected = @(if (Test-Path -LiteralPath $rejectedPath) { Import-Csv -LiteralPath $rejectedPath })
if ($TaggedGdiVideo -and !$Gdi) { throw 'TaggedGdiVideo requires Gdi timing evidence.' }
$video = Join-Path $root $(if ($TaggedGdiVideo) { 'source-tagged.mkv' } elseif ($Gdi) { 'sample.mkv' } else { 'source.mp4' })
$audio = Join-Path $root 'field.wav'

function Read-Probe([string[]]$Arguments) {
    $json = & $Ffprobe -v error @Arguments -of json
    if ($LASTEXITCODE -ne 0) { throw 'ffprobe failed.' }
    ($json -join [Environment]::NewLine) | ConvertFrom-Json
}

$videoProbe = Read-Probe @('-show_streams','-show_frames','-show_entries',
    'stream=width,height,pix_fmt,time_base,avg_frame_rate,r_frame_rate,color_range,color_space,color_transfer,color_primaries:frame=best_effort_timestamp',
    '-select_streams','v:0',$video)
$audioProbe = Read-Probe @('-show_streams','-select_streams','a:0',$audio)
$v = $videoProbe.streams[0]
$a = $audioProbe.streams[0]
$gdiClockOffsetRangeMs = $null
$maximumPtsResidualMs = 0.0
if ($Gdi) {
    $plan = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'TrailerManifest.json') -Raw -Encoding UTF8 | ConvertFrom-Json
    $geometry = Get-Content -LiteralPath (Join-Path $root 'capture-window.json') -Raw | ConvertFrom-Json
    $window = @{
        width = $geometry.bounds[2] - $geometry.bounds[0]
        height = $geometry.bounds[3] - $geometry.bounds[1]
        hwnd = $geometry.hwnd
    }
    if (!($plan.liveSourcePolicy.dimensions | Where-Object { $_[0] -eq $window.width -and $_[1] -eq $window.height })) {
        throw 'GDI capture is outside the allowed source resolutions.'
    }
    $bridge = @(Import-Csv -LiteralPath (Join-Path $root 'wall-qpc.csv'))
    if ($bridge.Count -lt 2) { throw 'GDI requires wall clock to QPC observations.' }
    $offsets = @(foreach ($row in $bridge) {
        if ([long]$row.frequency -le 0 -or [long]$row.afterQpc -lt [long]$row.beforeQpc) {
            throw 'Invalid wall clock calibration bracket.'
        }
        $midpoint = ([decimal]$row.beforeQpc + [decimal]$row.afterQpc) / 2
        [decimal]$row.filetime100ns - 116444736000000000L - $midpoint * 10000000 / [long]$row.frequency
    })
    $offsets = @($offsets | Sort-Object)
    $offset = $offsets[$offsets.Count -shr 1]
    $gdiClockOffsetRangeMs = ($offsets[-1] - $offsets[0]) / 10000
    $log = Get-Content -LiteralPath (Join-Path $root 'capture.log') -Raw
    $epoch = [regex]::Match($log, 'demuxer -> .*?pkt_pts:(\d+) ')
    $filterPts = [regex]::Matches($log, 'filter_raw -> pts:(\d+) .*?time_base:1/1000000\b')
    if (!$epoch.Success -or $filterPts.Count -lt $videoProbe.frames.Count) {
        throw 'GDI capture log does not map every decoded frame to a source PTS.'
    }
    $videoClock = @(for ($i = 0; $i -lt $videoProbe.frames.Count; $i++) {
        $ptsUs = [long]$filterPts[$i].Groups[1].Value
        $utc = [long]$epoch.Groups[1].Value + $ptsUs
        [pscustomobject]@{ frame = $i; qpc100ns = [long]([decimal]$utc * 10 - $offset); relativeUs = $ptsUs }
    })
    $foregroundMisses = @($bridge | Where-Object foregroundHwnd -ne $window.hwnd).Count
}
else {
    $window = Import-Csv -LiteralPath (Join-Path $root 'window.csv')
    $videoClock = @(Import-Csv -LiteralPath (Join-Path $root 'video-clock.csv'))
    $foregroundMisses = @($videoClock | Where-Object foregroundHwnd -ne $window.hwnd).Count
}
if ($videoClock.Count -lt 2 -or !$audioClock.Count) { throw 'Capture clocks are empty.' }
$expectedTimeBase = if ($Gdi) { '1/1000' } else { '1/10000000' }
if ($v.width -ne [int]$window.width -or $v.height -ne [int]$window.height -or $v.time_base -ne $expectedTimeBase -or
    $videoProbe.frames.Count -ne $videoClock.Count -or $a.codec_name -ne 'pcm_s16le' -or
    $a.channels -ne 2 -or $a.sample_rate -ne '48000' -or $a.time_base -ne '1/48000' -or $v.pix_fmt -ne 'yuv420p') {
    throw 'Unexpected video or PCM stream.'
}
$validTransfer = $v.color_transfer -eq 'bt709' -or ($Gdi -and $v.color_transfer -eq 'iec61966-2-1')
$colorVerified = $v.color_space -eq 'bt709' -and $validTransfer -and
    $v.color_primaries -eq 'bt709' -and $v.color_range -eq 'tv'
if (!$Gdi -and !$colorVerified) { throw 'Unexpected WGC encoded color metadata.' }
if (!$TrimEndFrameExclusive) { $TrimEndFrameExclusive = $videoClock.Count }
if ($TrimEndFrameExclusive -gt $videoClock.Count -or $TrimEndFrameExclusive - $TrimFirstFrame -lt 2) {
    throw 'The edit range must contain at least two decoded frames.'
}

$first = [long]$videoClock[0].qpc100ns
$last = [long]$videoClock[-1].qpc100ns
$span = ($last - $first) / 10000000.0
$previous = $first
$minimumGap = [long]::MaxValue
$maximumGap = 0L
$previousPts = -1L
$gaps = @(
    for ($i = 0; $i -lt $videoClock.Count; $i++) {
        $frame = $videoClock[$i]
        $now = [long]$frame.qpc100ns
        $pts = [long]$videoProbe.frames[$i].best_effort_timestamp
        if ($frame.frame -ne $i -or ($i -gt 0 -and ($now -le $previous -or $pts -le $previousPts))) {
            throw "PTS reversal or duplicate timestamp at frame $i."
        }
        if ($Gdi) {
            $residual = [math]::Abs($pts - $frame.relativeUs / 1000.0)
            if ($residual -gt 1.01) { throw "GDI output PTS is not a millisecond mapping at frame $i." }
            $maximumPtsResidualMs = [math]::Max($maximumPtsResidualMs, $residual)
        }
        elseif ($pts -ne ($now - $first)) {
            throw "PTS differs from WGC frame clock at frame $i."
        }
        if ($i -gt 0) {
            $gap = $now - $previous
            $minimumGap = [math]::Min($minimumGap, $gap)
            $maximumGap = [math]::Max($maximumGap, $gap)
            if ($gap -ge 667000) { $i }
        }
        $previous = $now
        $previousPts = $pts
    }
)
if ($Gdi) {
    $videoClock | Export-Csv -LiteralPath (Join-Path $root 'validated-video-clock.csv') -NoTypeInformation -Encoding UTF8
}

$samples = 0L
$clockErrorMs = 0.0
$previousAudioQpc = 0L
$flaggedPackets = 0
$audioBase = [long]$audioClock[0].qpc100ns
foreach ($packet in $audioClock) {
    $qpc = [long]$packet.qpc100ns
    if ($samples -ne [long]$packet.wavSample -or $qpc -le $previousAudioQpc -or [long]$packet.frames -le 0) {
        throw 'Discontinuous PCM packet numbering or QPC.'
    }
    $clockErrorMs = [math]::Max($clockErrorMs, [math]::Abs(($qpc - $audioBase) / 10000.0 - $samples / 48.0))
    if (([int]$packet.flags -band 5) -ne 0) { $flaggedPackets++ }
    $previousAudioQpc = $qpc
    $samples += [long]$packet.frames
}
if ($samples -ne [long]$a.duration_ts) { throw 'WAV length differs from the packet clock.' }

$frameHashes = Join-Path $root 'decoded-framehash.txt'
$decodeTimeBase = $expectedTimeBase.Replace('/', ':')
& $Ffmpeg -nostdin -y -v error -xerror -i $video -map 0:v:0 -fps_mode passthrough -enc_time_base $decodeTimeBase -f framehash $frameHashes
if ($LASTEXITCODE -ne 0) { throw 'Video decode failed.' }
$hashes = @(Get-Content -LiteralPath $frameHashes | Where-Object { $_ -match '^\s*0,' })
if ($hashes.Count -ne $videoClock.Count) { throw 'Wrong decoded frame count.' }
$duplicates = @(
    for ($i = 1; $i -lt $hashes.Count; $i++) {
        if (($hashes[$i] -split ',')[-1] -eq ($hashes[$i - 1] -split ',')[-1]) { $i }
    }
)
$decode = Join-Path $root 'decoded-media.log'
$oldPreference = $ErrorActionPreference
try {
    $ErrorActionPreference = 'Continue'
    & $Ffmpeg -nostdin -hide_banner -xerror -i $video -i $audio -map 0:v:0 -map 1:a:0 -vf 'blackdetect=d=0.002:pix_th=0.10,freezedetect=n=-50dB:d=0.3' -fps_mode passthrough -enc_time_base:v $decodeTimeBase -af volumedetect -f null NUL 2> $decode
    if ($LASTEXITCODE -ne 0) { throw 'Black-frame or PCM decode failed.' }
}
finally { $ErrorActionPreference = $oldPreference }
$black = @(Select-String -LiteralPath $decode -Pattern 'black_start:')
$freezes = @(Select-String -LiteralPath $decode -Pattern 'lavfi.freezedetect.freeze_start:')
$peak = Select-String -LiteralPath $decode -Pattern 'max_volume:\s+(-?\d+(?:\.\d+)?) dB'
$peakDb = if ($peak) { [double]::Parse($peak.Matches[0].Groups[1].Value, [cultureinfo]::InvariantCulture) } else { $null }

$audioEnd = [long]$audioClock[-1].qpc100ns + [long]$audioClock[-1].frames * 10000000 / 48000
$startSkewMs = [math]::Max(0, ($audioBase - $first) / 10000.0)
$endSkewMs = [math]::Max(0, ($last - $audioEnd) / 10000.0)
$trimGaps = @($gaps | Where-Object { $_ -gt $TrimFirstFrame -and $_ -lt $TrimEndFrameExclusive })
$trimDuplicates = @($duplicates | Where-Object { $_ -gt $TrimFirstFrame -and $_ -lt $TrimEndFrameExclusive })
$probeFile = Join-Path $root 'probe.json'
$request = if (Test-Path -LiteralPath $probeFile) { Get-Content -LiteralPath $probeFile -Raw | ConvertFrom-Json }
$issues = @(
    if ($trimGaps.Count) { 'LONG_VIDEO_GAP_IN_EDIT_RANGE' }
    if (@($rejected | Where-Object reason -eq 'REVERSED_TIMESTAMP').Count) { 'WGC_CLOCK_REVERSAL' }
    if ($request -and $span -lt $request.requestedSeconds - 0.15) { 'SHORT_VIDEO_SPAN' }
    if ($trimDuplicates.Count) { 'ADJACENT_DUPLICATES_REVIEW_MOTION' }
    if ($black.Count) { 'BLACK_FRAMES_REVIEW' }
    if ($freezes.Count) { 'NEAR_STATIC_INTERVALS_REVIEW_EVENT_FRAMES' }
    if ($foregroundMisses) { 'FOREGROUND_CHANGED_REVIEW' }
    if ($Gdi -and (Test-Path -LiteralPath (Join-Path $root 'window-obstruction.txt'))) { 'WINDOW_OBSTRUCTION_REVIEW' }
    if ($null -eq $peakDb -or $peakDb -le -90) { 'SILENT_OR_MISSING_PCM' }
    if (!$colorVerified) { 'COLOR_METADATA_REVIEW' }
    if ($Gdi -and $gdiClockOffsetRangeMs -gt 1) { 'WALL_QPC_MAPPING_REVIEW' }
    if ($flaggedPackets -or $clockErrorMs -gt 33.34 -or $startSkewMs -gt 33.34 -or $endSkewMs -gt 33.34) {
        'AUDIO_CLOCK_OR_COVERAGE'
    }
)
[pscustomobject]@{
    status = if ($issues.Count) { 'REVIEW_REQUIRED' } else { 'MEDIA_CHECKS_PASS' }
    issues = $issues
    width = $v.width
    height = $v.height
    frameCount = $videoClock.Count
    videoSpanSeconds = $span
    meanCaptureFps = ($videoClock.Count - 1) / $span
    ptsPacing = if ($minimumGap -eq $maximumGap) { 'CFR' } else { 'VFR' }
    minVideoGapMs = $minimumGap / 10000.0
    maxVideoGapMs = $maximumGap / 10000.0
    firstVideoQpc100ns = $first
    lastVideoQpc100ns = $last
    firstAudioQpc100ns = $audioBase
    audioEndQpc100ns = $audioEnd
    videoPtsTimeBase = $v.time_base
    gdiClockOffsetRangeMs = $gdiClockOffsetRangeMs
    maximumPtsResidualMs = $maximumPtsResidualMs
    trimFirstFrame = $TrimFirstFrame
    trimEndFrameExclusive = $TrimEndFrameExclusive
    trimLongGapFrameIndices = $trimGaps
    trimDuplicateFrameIndices = $trimDuplicates
    audioFrames = $samples
    audioSampleRate = 48000
    audioChannels = 2
    audioPeakDbfs = $peakDb
    audioFlaggedPackets = $flaggedPackets
    audioClockResidualMaxMs = $clockErrorMs
    audioUncoveredVideoStartMs = $startSkewMs
    audioUncoveredVideoEndMs = $endSkewMs
    avEventSync = 'UNMEASURED'
    longGapFrameIndices = $gaps
    duplicateFrameIndices = $duplicates
    duplicateWgcTimestamps = @($rejected | Where-Object reason -eq 'DUPLICATE_TIMESTAMP').Count
    reversedWgcTimestamps = @($rejected | Where-Object reason -eq 'REVERSED_TIMESTAMP').Count
    blackIntervalCount = $black.Count
    nearStaticIntervalCount = $freezes.Count
    foregroundMisses = $foregroundMisses
    sha256 = (Get-FileHash -LiteralPath $video).Hash
    audioSha256 = (Get-FileHash -LiteralPath $audio).Hash
}
