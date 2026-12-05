[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Take,
    [string]$Ffmpeg = $(if ($env:TWIN_EDGE_FFMPEG) { $env:TWIN_EDGE_FFMPEG } else { 'ffmpeg' }),
    [string]$Ffprobe = $(if ($env:TWIN_EDGE_FFPROBE) { $env:TWIN_EDGE_FFPROBE } else { 'ffprobe' })
)
$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$root = (Resolve-Path -LiteralPath $Take).Path
if (!$root.StartsWith((Join-Path $project 'Marketing') + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Use a take under the project Marketing root.'
}
$validate = Join-Path $PSScriptRoot 'Validate-TrailerCapture.ps1'
$rawCheck = & $validate -Take $root
$receiptPath = Join-Path $root 'capture-receipt.json'
$receipt = Get-Content -LiteralPath $receiptPath -Encoding UTF8 -Raw | ConvertFrom-Json
$timing = $receipt.fpsAndTiming
$media = Join-Path $root "$($receipt.sourceKey).mp4"
$output = Join-Path $root 'CaptureManifest.json'
if ((Test-Path -LiteralPath $output) -or (Test-Path -LiteralPath $media)) {
    throw 'This take already has media or a manifest. Validate it or preserve the previous files under a separate take.'
}
$staging = Join-Path $root ('encode-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $staging | Out-Null
$partial = Join-Path $staging 'video.mp4'
$filter = 'format=gbrp,zscale=matrixin=gbr:primariesin=709:transferin=iec61966-2-1:rangein=full:matrix=709:transfer=709:primaries=709:range=limited:dither=ordered,format=yuv420p'
$encodeArgs = @(
    '-hide_banner','-loglevel','error','-xerror','-y','-threads','2','-framerate',$timing.fps,'-start_number','0',
    '-i',(Join-Path $root 'frame_%06d.png'),'-an','-map_metadata','-1','-filter_threads','2','-vf',$filter,
    '-c:v','libx264','-threads','2','-preset','fast','-crf','16','-g',$timing.fps,'-fps_mode','passthrough',
    '-video_track_timescale','60000','-color_range','tv','-colorspace','bt709','-color_primaries','bt709',
    '-color_trc','bt709','-movflags','+faststart',$partial
)
& $Ffmpeg @encodeArgs
if ($LASTEXITCODE -ne 0) { throw "FFmpeg encoding failed in $staging." }
$rawProbe = & $Ffprobe -v error -show_entries 'stream=codec_name,codec_type,width,height,pix_fmt,color_range,color_space,color_transfer,color_primaries,r_frame_rate,avg_frame_rate,time_base,duration_ts,nb_frames' -of json $partial
if ($LASTEXITCODE -ne 0) { throw "ffprobe failed on $partial." }
$probe = ($rawProbe -join [Environment]::NewLine) | ConvertFrom-Json
& $Ffmpeg -hide_banner -loglevel error -xerror -threads 2 -i $partial -map 0:v:0 -f null NUL
if ($LASTEXITCODE -ne 0) { throw "Intermediate decode failed on $partial." }

$record = [ordered]@{}
foreach ($property in $receipt.PSObject.Properties) { $record[$property.Name] = $property.Value }
$record.status = 'ENCODED'
$record.path = $media.Substring($project.Length + 1).Replace('\','/')
$record.pcmPath = $null
$record.audioSha256 = $null
$record.audioStatus = 'SILENT'
$record.sha256 = (Get-FileHash -LiteralPath $partial).Hash
$record.captureReceiptSha256 = (Get-FileHash -LiteralPath $receiptPath).Hash
$record.framesReceiptSha256 = (Get-FileHash -LiteralPath (Join-Path $root 'frames.jsonl')).Hash
$record.mediaProbe = $probe.streams[0]
$record.rawCheck = $rawCheck
$record.resources = Get-Content -LiteralPath (Join-Path $root 'resources.json') -Encoding UTF8 -Raw | ConvertFrom-Json
$record.rightIds = @('TERRAIN-SURFACES','TEAM-WORLD')
if ($receipt.shotId -eq 'SH02') { $record.rightIds += 'TEAM-CHARACTERS' }
$record.privacyReview = [ordered]@{ status = 'OFFLINE_REVIEW_PENDING'; scope = 'Saved level and staged aliases A/B; no live session or audio' }
$record.approval = [ordered]@{ status = 'PENDING_REVIEW'; scope = 'Internal source take' }

foreach ($sample in @{ start = 0; middle = [int][Math]::Floor($timing.count / 2); end = $timing.count - 1 }.GetEnumerator()) {
    Copy-Item -LiteralPath (Join-Path $root ('frame_{0:D6}.png' -f $sample.Value)) -Destination (Join-Path $staging ($sample.Key + '.png'))
}
$stagedManifest = Join-Path $staging 'CaptureManifest.json'
$record | ConvertTo-Json -Depth 25 | Set-Content -Encoding UTF8 -LiteralPath $stagedManifest
Move-Item -LiteralPath $partial -Destination $media
try {
    $mediaCheck = & $validate -CaptureManifest $stagedManifest -Ffprobe $Ffprobe
}
catch {
    Move-Item -LiteralPath $media -Destination $partial
    throw
}
foreach ($sample in 'start','middle','end') {
    Move-Item -LiteralPath (Join-Path $staging "$sample.png") -Destination (Join-Path $root "review-$sample.png")
}
Move-Item -LiteralPath $stagedManifest -Destination $output
Remove-Item -LiteralPath $staging
$mediaCheck
