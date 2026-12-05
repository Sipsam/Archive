[CmdletBinding()]
param(
    [switch]$R1,
    [string]$Working,
    [string]$Output = 'Marketing/Output',
    [string]$Ffmpeg = 'ffmpeg',
    [string]$Ffprobe = 'ffprobe',
    [switch]$CaptureReview
)

. "$PSScriptRoot/TrailerEdit.Common.ps1"

if (-not $Working) {
    $Working = if ($R1) { 'Marketing/Working/Trailer04R1' } else { 'Marketing/Working/Trailer04' }
}
$manifestPath = if ($R1) { "$Working/RenderManifest.json" } else { "$PSScriptRoot/TrailerManifest.json" }

$bindings = Read-EditJson "$Working/EditBindings.json"
$manifest = Read-EditJson $manifestPath
$audio = Read-EditJson "$Working/AudioAssembly.json"
$frames = [int]$manifest.durationFrames
$samples = $frames * 1600
$pickupFrame = if ($R1) { $manifest.pickupFrame } else { 2016 }
$allowedBlack = if ($R1) { $manifest.openingBlackFrames } else { 12 }
$revision = if ($R1) { '-R1' } else { '' }
if ($R1 -and ($frames -lt 2700 -or $frames -gt 3600)) { throw 'R1 duration is outside the review range.' }
$hashes = @()
$masters = foreach ($entry in @(@('Review','Review'),@('Clean','Clean-Review'))) {
    $name,$suffix = $entry
    $path = "$Output/TwinEdge-Trailer-$suffix$revision-1080p.mp4"
    $v = Confirm-EditVideo $path $frames
    $a = (Get-EditProbe @('-select_streams','a:0','-show_streams',$path)).streams[0]
    if ($v.codec_name -ne 'h264' -or $v.profile -ne 'High' -or $v.duration_ts -ne ($frames*1000) -or
        $v.time_base -ne '1/30000' -or $v.avg_frame_rate -ne '30/1' -or
        $a.codec_name -ne 'aac' -or $a.sample_rate -ne 48000 -or $a.channels -ne 2 -or
        $a.duration_ts -ne $samples -or $a.start_pts -ne 0) { throw "Master stream contract failed for $path." }
    $pts = (Get-EditProbe @('-select_streams','v:0','-show_packets','-show_entries','packet=pts',$path)).packets.pts |
        Sort-Object { [long]$_ }
    if ($pts.Count -ne $frames) { throw "Video packet count failed for $path." }
    for ($i = 0; $i -lt $frames; $i++) {
        if ($pts[$i] -ne $i*1000) { throw "Frame $i has an invalid master PTS in $path." }
    }
    $blackLog = Get-EditLog @('-xerror','-err_detect','explode','-threads','3','-i',$path,'-map','0:v:0',
        '-map','0:a:0','-vf','blackframe=amount=98:threshold=20','-f','null','NUL') "$Working/$name.decode.log"
    $black = @([regex]::Matches($blackLog,'frame:(\d+) pblack:') | ForEach-Object { [int]$_.Groups[1].Value })
    if (($black | Where-Object { $_ -ge $allowedBlack }).Count) { throw "Unexpected near-black frames in $path. Inspect $name.decode.log." }
    # Decoded pixels must match the corresponding per-shot renders at every frame, including all cut boundaries.
    $expected = "$Working/$name.expected.framemd5"
    $actual = "$Working/$name.master.framemd5"
    $list = "$Working/$name.concat.txt"
    Invoke-EditTool $Ffmpeg @('-nostdin','-v','error','-xerror','-y','-f','concat','-safe','0','-i',$list,
        '-map','0:v:0','-an','-f','framemd5',$expected)
    Invoke-EditTool $Ffmpeg @('-nostdin','-v','error','-xerror','-y','-i',$path,
        '-map','0:v:0','-an','-f','framemd5',$actual)
    $expectedFrames = @(Get-Content -LiteralPath $expected | Where-Object { $_ -match '^0,' })
    $actualFrames = @(Get-Content -LiteralPath $actual | Where-Object { $_ -match '^0,' })
    if ($expectedFrames.Count -ne $frames -or $actualFrames.Count -ne $frames) { throw "Missing decoded frame hashes in $name." }
    for ($i = 0; $i -lt $frames; $i++) {
        if (($expectedFrames[$i] -split ',')[-1] -ne ($actualFrames[$i] -split ',')[-1]) {
            throw "Decoded assembly differs at frame $i in $path."
        }
    }
    $decodedPcm = Invoke-EditTool $Ffmpeg @('-nostdin','-v','error','-xerror','-i',$path,
        '-map','0:a:0','-c:a','pcm_f32le','-f','hash','-hash','sha256','-')
    $hashes += $decodedPcm
    $packets = (Get-EditProbe @('-select_streams','a:0','-show_packets','-show_entries',
        'packet=pts,duration,side_data_list:packet_side_data=side_data_type,skip_samples,discard_padding',$path)).packets
    $first = $packets[0]
    $last = $packets[-1]
    $decodedSamples = (Get-EditProbe @('-select_streams','a:0','-show_frames','-show_entries',
        'frame=nb_samples',$path)).frames.nb_samples | Measure-Object -Sum
    $loudnessLog = Get-EditLog @('-i',$path,'-map','0:a:0','-af','loudnorm=I=-16:TP=-1.8:LRA=11:print_format=json',
        '-f','null','NUL') "$Working/$name.loudness.log"
    $measured = [regex]::Match($loudnessLog,'(?s)\{\s*"input_i".*?\}').Value | ConvertFrom-Json
    if ([Math]::Abs([double]$measured.input_i+16) -gt 1 -or [double]$measured.input_tp -gt -1 -or
        $first.pts + [int]$first.side_data_list[0].skip_samples -ne 0 -or
        $last.pts + $last.duration - [int]$last.side_data_list[0].discard_padding -ne $samples -or
        $decodedSamples.Sum -ne $samples) { throw "Decoded audio contract failed for $path." }
    [pscustomobject]@{
        path = $path; bytes = (Get-Item -LiteralPath $path).Length; sha256 = Get-EditHash $path
        width = $v.width; height = $v.height; fps = $v.avg_frame_rate; frames = $v.nb_read_frames; seconds = $v.duration
        blackFramesInOpeningFade = $black; decodeErrors = 0; integratedLufs = $measured.input_i; decodedTruePeak = $measured.input_tp
        decodedAudioSha256 = $decodedPcm; decodedSamplesPerChannel = $decodedSamples.Sum
        firstAudioPacket = $first; lastAudioPacket = $last
    }
}
if ($hashes[0] -ne $hashes[1]) { throw 'Master audio decodes differ.' }

foreach ($name in 'Trailer-Gameplay-Stem','Trailer-Music-Stem','Trailer-Mix-PreMaster','Trailer-Mix-Mastered') {
    $wav = (Get-EditProbe @('-show_streams',"$Working/$name.wav")).streams[0]
    if ($wav.duration_ts -ne $samples -or $wav.sample_rate -ne 48000 -or $wav.channels -ne 2) {
        throw "Sample grid failed for $name."
    }
}
if ([double]$audio.preEncodeMeasurement.input_tp -gt -1.5) { throw 'PCM true peak missed.' }

$musicStem = "$Working/Trailer-Music-Stem.wav"
$silenceStart,$silenceEnd = $audio.musicSilenceSamples
$silence = Get-EditLog @('-i',$musicStem,'-af',"atrim=start_sample=${silenceStart}:end_sample=$silenceEnd,astats",'-f','null','NUL') "$Working/music-silence.log"
if ($silence -notmatch 'Peak level dB: -inf') { throw 'Music present in first-gem silence.' }
$before = Get-EditLog @('-i',$musicStem,'-af',"atrim=start_sample=$($silenceStart-1600):end_sample=$silenceStart,astats",'-f','null','NUL') "$Working/music-before-silence.log"
$after = Get-EditLog @('-i',$musicStem,'-af',"atrim=start_sample=${silenceEnd}:end_sample=$($silenceEnd+1600),astats",'-f','null','NUL') "$Working/music-after-silence.log"
if ($before -notmatch 'Peak level dB: -[\d.]+' -or $after -notmatch 'Peak level dB: -[\d.]+') { throw 'Music edge absent.' }
$pickupSample = $pickupFrame*1600
if ($audio.pickup.masterVisualSample -ne $pickupSample -or $audio.pickup.masterAudioSample -lt $pickupSample -or
    $audio.pickup.masterAudioSample -ge ($pickupSample+1600)) { throw "Pickup sound is outside master f$pickupFrame." }

if ($CaptureReview) {
    $review = $masters[0].path
    $clean = $masters[1].path
    $ff = @('-nostdin','-v','error','-xerror','-y','-filter_threads','2')
    function Write-ContactSheet($Path, $Frames, $Size, $Grid, $Destination) {
        $selection = ($Frames | Sort-Object -Unique | ForEach-Object { "eq(n,$_)" }) -join '+'
        Invoke-EditTool $Ffmpeg ($ff + @('-i',$Path,'-vf',
            "select='$selection',scale=$Size,tile=${Grid}:padding=3:margin=3",'-frames:v','1','-update','1',$Destination))
    }
    $middle = @($bindings | ForEach-Object { [int][Math]::Floor(($_.startFrame+$_.endFrameExclusive)/2) })
    $edges = @($bindings | Select-Object -Skip 1 | ForEach-Object { $_.startFrame-1; $_.startFrame })
    Write-ContactSheet $review $middle '320:180' '5x9' "$Working/Review-Shots.png"
    Write-ContactSheet $review $edges '256:144' '8x10' "$Working/Review-Shot-Boundaries.png"
    if ($R1) {
        $result = $bindings | Where-Object shotId -eq 'SH40'
        $keypad = $bindings | Where-Object shotId -eq 'SH16'
        $castle = $bindings | Where-Object shotId -eq 'SH13'
        $resultFrames = ($result.startFrame-8)..($result.endFrameExclusive-1)
        $castleFrames = @($castle.startFrame..($keypad.endFrameExclusive-1) | Where-Object {
            ($_ - $castle.startFrame) % 4 -eq 0
        })
        Write-ContactSheet $review $resultFrames '320:180' '8x10' "$Working/Result-every-frame.png"
        Write-ContactSheet $review $castleFrames '320:180' '8x7' "$Working/Castle-and-keypad.png"
        Write-ContactSheet $review @(($pickupFrame-4)..($pickupFrame+7)) '480:270' '4x3' "$Working/Review-Pickup.png"
        Write-ContactSheet $clean @(($pickupFrame-4)..($pickupFrame+7)) '480:270' '4x3' "$Working/Clean-Pickup.png"
        foreach ($master in $masters) {
            $name = [IO.Path]::GetFileNameWithoutExtension($master.path)
            $null = Get-EditLog @('-xerror','-threads','3','-i',$master.path,'-an',
                '-vf','freezedetect=n=-60dB:d=0.5','-f','null','NUL') "$Working/$name.freeze.log"
        }
    } else {
        Write-ContactSheet $review @(1302,1304,1325,1326,1329,1355,2015,2016,2017,2064,2369,2373,2585,2730,3179,3299) '480:270' '4x4' "$Working/Review-Events.png"
        Write-ContactSheet $review (1326..1379) '320:180' '6x9' "$Working/Review-SH14-B-Privacy.png"
        Write-ContactSheet $review @(90,320,1900,2115,3080,3299) '640:360' '2x3' "$Working/Review-Copy.png"
        Write-ContactSheet $clean @(90,320,1900,2115,3080,3299) '640:360' '2x3' "$Working/Clean-Copy.png"
    }
    foreach ($cue in $audio.music) {
        $wave = "$Working/$($cue.id).music.wav"
        $null = Get-EditLog @('-i',$cue.asset,'-af','astats=measure_perchannel=none:measure_overall=all','-f','null','NUL') "$Working/$($cue.id).source-astats.log"
        $null = Get-EditLog @('-i',$wave,'-af','astats=measure_perchannel=none:measure_overall=all','-f','null','NUL') "$Working/$($cue.id).edit-astats.log"
        Invoke-EditTool $Ffmpeg ($ff + @('-i',$wave,'-lavfi','showwavespic=s=1200x180','-frames:v','1','-update','1',"$Working/$($cue.id).wave.png"))
        Invoke-EditTool $Ffmpeg ($ff + @('-i',$wave,'-lavfi','showspectrumpic=s=1200x360:legend=1:fscale=log','-frames:v','1','-update','1',"$Working/$($cue.id).spectrum.png"))
    }
    if (-not $R1) {
        $loop = $audio.music | Where-Object id -eq 'M03'
        $joinStart = $loop.sourceEndSampleExclusive48k-$loop.sourceStartSample48k-$loop.crossfadeSamples
        $joinEnd = $joinStart+$loop.crossfadeSamples
        foreach ($window in @(@('pre',($joinStart-4800),$joinStart),@('join',$joinStart,$joinEnd),@('post',$joinEnd,($joinEnd+4800)))) {
            $id,$start,$end = $window
            $null = Get-EditLog @('-i',"$Working/M03.music.wav",'-af',
                "atrim=start_sample=${start}:end_sample=$end,astats=measure_perchannel=none:measure_overall=all",
                '-f','null','NUL') "$Working/M03-$id-join.log"
        }
    }
    $eventStart = $audio.pickup.masterVisualSample-4800
    $eventEnd = $audio.pickup.masterVisualSample+9600
    Invoke-EditTool $Ffmpeg ($ff + @('-i',"$Working/Trailer-Gameplay-Stem.wav",'-lavfi',
        "atrim=start_sample=${eventStart}:end_sample=$eventEnd,showwavespic=s=1200x240",
        '-frames:v','1','-update','1',"$Working/SH22-field-wave.png"))
}
Write-EditJson "$Working/MasterValidation.json" @{
    masters = @($masters); identicalDecodedAudio = $true; samplesPerChannel = $samples
    preEncodeTruePeak = $audio.preEncodeMeasurement.input_tp; pickup = $audio.pickup
    musicSilenceSamples = $audio.musicSilenceSamples
}
$masters | Format-Table path,bytes,frames,seconds,integratedLufs,decodedTruePeak
