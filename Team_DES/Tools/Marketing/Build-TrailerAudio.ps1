[CmdletBinding()]
param(
    [switch]$R1,
    [string]$Working,
    [string]$Ffmpeg = 'ffmpeg',
    [string]$Ffprobe = 'ffprobe'
)

. "$PSScriptRoot/TrailerEdit.Common.ps1"

if (-not $Working) {
    $Working = if ($R1) { 'Marketing/Working/Trailer04R1' } else { 'Marketing/Working/Trailer04' }
}
$manifestPath = if ($R1) { "$Working/RenderManifest.json" } else { "$PSScriptRoot/TrailerManifest.json" }
$settingsPath = if ($R1) { "$Working/EditSettings.json" } else { "$PSScriptRoot/TrailerEditSettings.json" }

$manifest = Read-EditJson $manifestPath
$settings = Read-EditJson $settingsPath
$bindings = Read-EditJson "$Working/EditBindings.json"
$perFrame = 1600
$total = $manifest.durationFrames * $perFrame
$silenceFrames = if ($R1) { $manifest.musicSilenceFrames } else { @(2009,2064) }
$audioFormat = 'aresample=48000,aformat=sample_fmts=flt:channel_layouts=stereo'
$ffArgs = @('-nostdin','-v','error','-xerror','-y','-filter_complex_threads','2')
$assembly = @()
$pickup = $null

function Get-Fades([int]$Length, [int]$In, [int]$Out) {
    $filters = @()
    if ($In) { $filters += "afade=t=in:ss=0:ns=$In" }
    if ($Out) { $filters += "afade=t=out:ss=$($Length-$Out):ns=$Out" }
    $filters -join ','
}

function Get-PcmSlice([int]$First, [int]$End, [int]$Samples) {
    if ($First -lt 0 -or $End -le $First -or $Samples -le 0) { throw 'Invalid PCM slice.' }
    $rate = [int][Math]::Round(48000 * ($End-$First) / $Samples)
    "atrim=start_sample=${First}:end_sample=$End,asetpts=N/SR/TB,asetrate=$rate,$audioFormat,apad=whole_len=$Samples,atrim=end_sample=$Samples,asetpts=N/SR/TB"
}

function Write-Stem($Base, $Layers, $Destination) {
    $cmd = @()
    $graph = @()
    $labels = @()
    $index = 0
    if ($Base) {
        $cmd += @('-i',$Base)
        $graph += '[0:a]asetpts=N/SR/TB[bed]'
        $labels += '[bed]'
        $index++
    }
    foreach ($layer in $Layers) {
        $cmd += @('-i',$layer.path)
        $graph += "[${index}:a]adelay=$($layer.start*$perFrame)S:all=1,apad=whole_len=$total[l$index]"
        $labels += "[l$index]"
        $index++
    }
    $graph += "$($labels -join '')amix=inputs=${index}:normalize=0:duration=first,atrim=end_sample=$total,asetpts=N/SR/TB[out]"
    $graphFile = "$Destination.ffgraph"
    Write-EditText $graphFile ($graph -join ";`n")
    Invoke-EditTool $Ffmpeg ($ffArgs + $cmd + @('-/filter_complex',$graphFile,'-map','[out]','-c:a','pcm_f32le',$Destination))
}

$fieldFiles = foreach ($binding in $bindings) {
    $id = $binding.shotId
    $shot = $manifest.shots | Where-Object id -eq $id
    $samples = $binding.durationFrames * $perFrame
    $path = "$Working/$id.field.wav"
    $s = $binding.inputs | Select-Object -First 1
    if (-not $s.pcmPath -or $binding.silent) {
        Invoke-EditTool $Ffmpeg ($ffArgs + @('-f','lavfi','-i','anullsrc=r=48000:cl=stereo',
            '-af',"atrim=end_sample=$samples",'-c:a','pcm_f32le',$path))
    } else {
        $first = [int]$s.audioInSample
        $end = [int]$s.audioOutSampleExclusive
        $gain = $shot.audio.gainDb
        # Short edges preserve proximity of cues to the approved cut.
        $fades = Get-Fades $samples 240 480
        if ($id -eq 'SH14') {
            # Use one uninterrupted A clock range. The B trim's shared-PCM window overlaps A.
            $end = $first + $samples
        }
        if ($end -gt $s.sourcePcmSamples) { throw "PCM ends before $id." }
        if ($id -eq 'SH22') {
            $pin = $s.eventPin
            $eventSample = [int]$pin.audioEvent.audioSample
            $residual = [int][Math]::Round($pin.audioEvent.shiftedResidualMs * 48)
            $split = $eventSample - $residual
            $pinSamples = ($pin.masterFrame-$binding.startFrame) * $perFrame
            $nextSamples = $samples-$pinSamples
            $prefix = Get-PcmSlice $first $split $pinSamples
            $suffix = Get-PcmSlice $split $end $nextSamples
            $filter = "[0:a]asplit[a][b];[a]$prefix[pre];[b]$suffix[post];[pre][post]concat=n=2:v=0:a=1,$fades,volume=${gain}dB[out]"
            $pickup = @{ sourceEventSample = $eventSample; sourceVisualSample = $split; residualSourceSamples = $residual
                masterVisualSample = $pin.masterFrame * $perFrame
                masterAudioSample = $pin.masterFrame * $perFrame + [int][Math]::Round($residual*$nextSamples/($end-$split)) }
        } else {
            $slice = Get-PcmSlice $first $end $samples
            $filter = "[0:a]$slice,$fades,volume=${gain}dB[out]"
        }
        $filterPath = "$Working/$id.field.ffgraph"
        Write-EditText $filterPath $filter
        Invoke-EditTool $Ffmpeg ($ffArgs + @('-i',$s.pcmPath,'-/filter_complex',$filterPath,'-map','[out]','-c:a','pcm_f32le',$path))
        $assembly += @{ id = $id; asset = $s.pcmPath; sha256 = $s.audioSha256; sourceIn = $first; sourceOutExclusive = $end
            masterIn = $binding.startFrame * $perFrame; masterOutExclusive = $binding.endFrameExclusive * $perFrame
            sampleCount = $samples; sourceOffsetSamples = $s.audioOffsetSamples; gainDb = $gain; event = $null }
        if ($id -eq 'SH22') { $assembly[-1].event = $pickup }
    }
    $path
}
Join-EditMedia $fieldFiles "$Working/Field.concat.txt"
Invoke-EditTool $Ffmpeg ($ffArgs + @('-f','concat','-safe','0','-i',"$Working/Field.concat.txt",
    '-af','asetpts=N/SR/TB','-c:a','pcm_f32le',"$Working/Field-Only.wav"))

$assetRoot = 'Assets/Game/Audio/CourseClips'
$ambience = foreach ($bed in $settings.ambience) {
    $asset = "$assetRoot/$($bed.asset)"
    $path = "$Working/$($bed.id).bed.wav"
    $length = ($bed.end-$bed.start)*$perFrame
    $out = $bed.sourceStartSample+$length
    $fades = Get-Fades $length ($bed.fadeIn*$perFrame) ($bed.fadeOut*$perFrame)
    Invoke-EditTool $Ffmpeg ($ffArgs + @('-i',$asset,'-af',
        "$audioFormat,atrim=start_sample=$($bed.sourceStartSample):end_sample=$out,asetpts=N/SR/TB,$fades,volume=$($bed.gainDb)dB",
        '-c:a','pcm_f32le',$path))
    $assembly += @{ id = $bed.id; asset = $asset; sha256 = Get-EditHash $asset; sourceIn = $bed.sourceStartSample
        sourceOutExclusive = $out; sampleCount = $length; gainDb = $bed.gainDb
        masterIn = $bed.start*$perFrame; masterOutExclusive = $bed.end*$perFrame }
    @{ path = $path; start = $bed.start }
}
Write-Stem "$Working/Field-Only.wav" $ambience "$Working/Trailer-Gameplay-Stem.wav"

$musicEvidence = @()
$music = foreach ($cue in $manifest.audioCues | Where-Object candidateAsset) {
    $id = $cue.id
    $path = "$Working/$id.music.wav"
    $asset = $cue.candidateAsset
    $stream = (Get-EditProbe @('-select_streams','a:0','-show_streams',$asset)).streams[0]
    $samples = ($cue.endFrameExclusive-$cue.startFrame)*$perFrame
    $start = [int][Math]::Round($cue.sourceIn*48000)
    $out = [int][Math]::Round($cue.sourceOut*48000)
    $gain = $cue.gainDb + $settings.musicGainDb
    $fades = Get-Fades $samples ($cue.fadeInFrames*$perFrame) ($cue.fadeOutFrames*$perFrame)
    $crossfade = $cue.loop.joinCrossfadeFrames * $perFrame
    $passes = 1
    $graph = "[0:a]$audioFormat"
    if ($crossfade) {
        $passes = 2
        if (2*($out-$start)-$crossfade -ne $samples) { throw "Incorrect loop coverage for $id." }
        $graph += ",atrim=start_sample=${start}:end_sample=$out,asetpts=N/SR/TB,asplit[p][q];[p][q]acrossfade=ns=${crossfade}:c1=tri:c2=tri,atrim=end_sample=$samples"
    } else {
        if ($out-$start -ne $samples) { throw "Incorrect source coverage for $id." }
        $graph += ",atrim=start_sample=${start}:end_sample=$out,asetpts=N/SR/TB"
    }
    if ($out -gt ([double]$stream.duration*48000)) { throw "Music range exceeds $asset." }
    $graph += ",$fades,volume=${gain}dB"
    $ducks = if ($R1) { $settings.musicDucks } elseif ($id -eq 'M05') { $settings.pursuitDucks }
    if ($ducks) {
        $ramp = '0.133333333'
        foreach ($duck in $ducks) {
            $a = Format-EditNumber (($duck.start-$cue.startFrame)/30)
            $b = Format-EditNumber (($duck.end-$cue.startFrame)/30)
            $amplitude = Format-EditNumber (1-[Math]::Pow(10,$duck.db/20))
            $graph += ",volume='1-$amplitude*max(0,min(1,min((t-$a)/$ramp,($b-t)/$ramp)))':eval=frame"
        }
    }
    $graphFile = "$path.ffgraph"
    Write-EditText $graphFile "$graph[out]"
    Invoke-EditTool $Ffmpeg ($ffArgs + @('-i',$asset,'-/filter_complex',$graphFile,'-map','[out]','-c:a','pcm_f32le',$path))
    $musicEvidence += @{ id = $id; asset = $asset; sha256 = Get-EditHash $asset; duration = $stream.duration
        sourceRate = $stream.sample_rate; sourceChannels = $stream.channels; passes = $passes; crossfadeSamples = $crossfade
        sourceStartSample48k = $start; sourceEndSampleExclusive48k = $out; gainDb = $gain
        masterStart = $cue.startFrame; masterEndExclusive = $cue.endFrameExclusive }
    @{ path = $path; start = $cue.startFrame }
}
Write-Stem $null $music "$Working/Trailer-Music-Stem.wav"
Invoke-EditTool $Ffmpeg ($ffArgs + @('-i',"$Working/Trailer-Gameplay-Stem.wav",'-i',"$Working/Trailer-Music-Stem.wav",
    '-filter_complex','[0:a][1:a]amix=inputs=2:normalize=0:duration=first[out]','-map','[out]',
    '-c:a','pcm_f32le',"$Working/Trailer-Mix-PreMaster.wav"))

function Measure-Loudness($Path, $Log, $Filter = 'loudnorm=I=-16:TP=-1.8:LRA=11:print_format=json') {
    $report = Get-EditLog @('-i',$Path,'-af',$Filter,'-f','null','NUL') $Log
    $matches = [regex]::Matches($report,'(?s)\{\s*"input_i".*?\}')
    if ($matches.Count -ne 1) { throw "Missing loudness measurement in $Log." }
    $matches[0].Value | ConvertFrom-Json
}

$pre = Measure-Loudness "$Working/Trailer-Mix-PreMaster.wav" "$Working/loudness-pass1.log"
$normalization = "loudnorm=I=-16:TP=-1.8:LRA=11:measured_I=$($pre.input_i):measured_TP=$($pre.input_tp):measured_LRA=$($pre.input_lra):measured_thresh=$($pre.input_thresh):offset=$($pre.target_offset):linear=true:print_format=json"
$mastered = "$Working/Trailer-Mix-Mastered.wav"
$null = Get-EditLog @('-y','-i',"$Working/Trailer-Mix-PreMaster.wav",'-af',"$normalization,aresample=48000,apad=whole_len=$total,atrim=end_sample=$total",'-c:a','pcm_f32le',$mastered) "$Working/loudness-pass2.log"
$preEncode = Measure-Loudness $mastered "$Working/loudness-mastered.log"
$aac = "$Working/Trailer-Mix-AAC.m4a"
Invoke-EditTool $Ffmpeg ($ffArgs + @('-i',$mastered,'-c:a','aac','-b:a','192k','-ar','48000','-ac','2',$aac))
$decoded = Measure-Loudness $aac "$Working/loudness-decoded.log"
Write-EditJson "$Working/AudioAssembly.json" @{
    field = $assembly; music = $musicEvidence; pickup = $pickup; musicSilenceSamples = @($silenceFrames | ForEach-Object { $_*$perFrame })
    samplesPerChannel = $total; premasterMeasurement = $pre; masteringFilter = $normalization
    preEncodeMeasurement = $preEncode; decodedMeasurement = $decoded
}
if ([Math]::Abs([double]$decoded.input_i+16) -gt 1 -or
    [double]$preEncode.input_tp -gt -1.5 -or [double]$decoded.input_tp -gt -1.0) {
    throw 'Loudness or true peak target missed. Review AudioAssembly.json.'
}
