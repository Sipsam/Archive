[CmdletBinding()]
param(
    [ValidateSet('List','Short','Full','All')][string]$Mode = 'List',
    [ValidateSet('SH01','SH02','SH10','SH12')][string]$Shot,
    [string]$UnityPath = $env:TWIN_EDGE_UNITY,
    [string]$TakeId,
    [string]$GatePath = 'Marketing/Working/short-gate.json'
)
$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Push-Location $project
try {
    $manifest = Get-Content Tools/Marketing/TrailerManifest.json -Encoding UTF8 -Raw | ConvertFrom-Json
    $settings = Get-Content Tools/Marketing/TrailerCaptureSettings.json -Raw | ConvertFrom-Json
    $shots = @($manifest.shots | Where-Object { $_.captureClass -in 'CINEMATIC_STATIC','CINEMATIC_STAGED' })
    $next = 0
    foreach ($item in $manifest.shots) {
        if ($item.startFrame -ne $next -or $item.endFrameExclusive - $next -ne $item.durationFrames) {
            throw "Noncontiguous master range at $($item.id)."
        }
        $next = $item.endFrameExclusive
    }
    if ($manifest.shots.Count -ne 41 -or $next -ne 3300 -or $manifest.fps -ne 30 -or
        $manifest.width -ne 1920 -or $manifest.height -ne 1080) { throw 'Unexpected master contract.' }
    if ($Mode -eq 'List') {
        $shots | ForEach-Object {
            [pscustomobject]@{ Shot = $_.id; Class = $_.captureClass; Anchor = $_.anchorId
                SourceFps = $_.capture.sourceFps; Frames = $_.capture.minSourceFrames
                Trim = "$($_.edit.sourceSegments[0].inFrame)..$($_.edit.sourceSegments[0].outFrameExclusive)"
                MasterFrames = $_.durationFrames }
        }
        return
    }
    if ($Mode -ne 'All' -and !$Shot) { throw 'Supply -Shot for a single take.' }
    if ($Mode -eq 'All' -and ($Shot -or $TakeId)) { throw 'All assigns unique take IDs for each shot.' }
    if ($TakeId -and $TakeId -notmatch '^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$') { throw 'Invalid take ID.' }
    if (Get-Process Unity,V3Gameplay -ErrorAction SilentlyContinue) {
        throw 'Unity Editor or V3Gameplay is running. Use one Editor and zero gameplay Players for capture.'
    }
    $version = ((Get-Content ProjectSettings/ProjectVersion.txt | Select-Object -First 1) -split ':\s*')[1]
    if (!$UnityPath) { $UnityPath = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe" }
    $UnityPath = (Resolve-Path -LiteralPath $UnityPath).Path
    git check-ignore -q -- Marketing/Footage/check.png
    if ($LASTEXITCODE -ne 0) { throw 'Marketing output must be Git ignored.' }
    $head = (git rev-parse HEAD).Trim()
    if ($LASTEXITCODE -ne 0) { throw 'Cannot read Git HEAD.' }
    $productionPaths = @('Assets/Game/Level','Assets/Game/Gameplay','Assets/Settings','Assets/06_Character_Animation_Test',
        'Assets/03_GameConcept','Assets/_Project','Packages','ProjectSettings')
    git diff --quiet HEAD -- @productionPaths
    if ($LASTEXITCODE -ne 0) { throw 'Saved production inputs differ from HEAD.' }
    $inputs = [ordered]@{}
    $sourcePaths = @(Get-ChildItem Assets/Game/Marketing/Editor -Filter '*.cs' | ForEach-Object {
        $_.FullName.Substring($project.Length + 1).Replace('\','/')
    })
    foreach ($path in @('Tools/Marketing/TrailerManifest.json','Tools/Marketing/TrailerCaptureSettings.json') + $sourcePaths) {
        $inputs[$path] = (Get-FileHash -LiteralPath $path).Hash
    }
    function Get-SelectedSettings($id) {
        [ordered]@{ highPipeline = $settings.highPipeline; nearClip = $settings.nearClip; farClip = $settings.farClip
            warmupSeconds = $settings.warmupSeconds; shortFrames = $settings.shortFrames; shot = $settings.shots.$id }
    }
    $selected = if ($Mode -eq 'All') { $shots } else { $shots | Where-Object id -eq $Shot }
    if ($Mode -ne 'Short') {
        $gate = Get-Content -LiteralPath $GatePath -Raw | ConvertFrom-Json
        foreach ($gateShot in 'SH01','SH02') {
            $record = $gate.$gateShot
            if (!$record -or $record.result -ne 'PASS') { throw "Short gate pending for $gateShot." }
            if (!$record.review -or !(Test-Path -LiteralPath $record.receipt -PathType Leaf) -or
                (Get-FileHash -LiteralPath $record.receipt).Hash -ne $record.sha256) {
                throw "Short gate for $gateShot has no matching reviewed receipt."
            }
            $short = Get-Content -LiteralPath $record.receipt -Encoding UTF8 -Raw | ConvertFrom-Json
            if ($short.shotId -ne $gateShot -or !$short.fpsAndTiming.shortTake -or $short.sourceCommit -notmatch '^[0-9a-f]{40}$') {
                throw "Short gate for $gateShot belongs to a different source."
            }
            git diff --quiet $short.sourceCommit $head -- @productionPaths
            if ($LASTEXITCODE -ne 0) { throw "Short gate for $gateShot predates production input changes." }
            foreach ($path in $sourcePaths) {
                if ($short.inputHashes.$path -ne $inputs[$path]) { throw "Short gate for $gateShot predates $path." }
            }
            $planned = $shots | Where-Object id -eq $gateShot
            $expectedScenes = @($planned.scenes | ForEach-Object { $manifest.scenes.$_ }) + $manifest.scenes.gameplay
            if (($short.scenePaths -join '|') -ne ($expectedScenes -join '|') -or
                $short.resolvedAnchorIds[0] -ne $planned.anchorId -or $short.captureClass -ne $planned.captureClass -or
                $short.plannedCamera.easing -ne $planned.camera.easing -or
                $short.plannedCamera.verticalFovDegrees -ne $planned.camera.verticalFovDegrees) {
                throw "Short gate for $gateShot predates the camera or scene plan."
            }
            $null = & (Join-Path $PSScriptRoot 'Validate-TrailerCapture.ps1') -Take (Split-Path -Parent $record.receipt)
            if (($short.selectedSettings | ConvertTo-Json -Depth 10 -Compress) -ne
                ((Get-SelectedSettings $gateShot) | ConvertTo-Json -Depth 10 -Compress)) {
                throw "Short gate for $gateShot predates its capture settings."
            }
        }
    }
    foreach ($item in $selected) {
        $trim = $item.edit.sourceSegments[0]
        $sourceCount = $item.capture.minSourceFrames
        if ($item.edit.sourceSegments.Count -ne 1 -or $trim.inFrame -lt $item.capture.preHandleFrames -or
            $trim.outFrameExclusive + $item.capture.postHandleFrames -gt $sourceCount -or
            ($trim.outFrameExclusive - $trim.inFrame) * $manifest.fps * $item.edit.playbackSpeed.denominator -ne
            $item.durationFrames * $item.capture.sourceFps * $item.edit.playbackSpeed.numerator) {
            throw "Invalid source grid or handles for $($item.id)."
        }
        $id = if ($TakeId) { $TakeId } else { "$($Mode.ToLowerInvariant())-$([DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfff'))" }
        $root = if ($Mode -eq 'Short') { 'Marketing/Working/Short' } else { 'Marketing/Footage' }
        $directory = Join-Path $project "$root/$($item.id)/$id"
        $drive = [IO.DriveInfo]::new([IO.Path]::GetPathRoot($directory))
        $budget = [long]$sourceCount * $manifest.width * $manifest.height * 4 + 1GB
        if ($drive.AvailableFreeSpace -lt $budget) { throw "Free space below $budget bytes on $($drive.Name)." }
        New-Item -ItemType Directory -Path $directory | Out-Null
        $requestPath = Join-Path $directory 'capture-request.json'
        [ordered]@{ directory = $directory; shotId = $item.id; takeId = $id; shortTake = ($Mode -eq 'Short')
            sourceCommit = $head; inputHashes = $inputs; freeDiskBytesBefore = $drive.AvailableFreeSpace
            selectedSettings = Get-SelectedSettings $item.id
        } | ConvertTo-Json -Depth 5 | Set-Content -Encoding UTF8 -LiteralPath $requestPath
        $prior = $env:TWIN_EDGE_TRAILER_REQUEST
        try {
            $env:TWIN_EDGE_TRAILER_REQUEST = $requestPath
            $log = Join-Path $directory 'Unity.log'
            Write-Host "Capturing $($item.id) ($id) -> $directory"
            $process = Start-Process -FilePath $UnityPath -ArgumentList @(
                '-batchmode','-quit','-force-d3d11','-job-worker-count','1',
                '-projectPath',('"{0}"' -f $project),'-logFile',('"{0}"' -f $log),
                '-executeMethod','TwinEdge.Marketing.Editor.TrailerCaptureDirector.Capture'
            ) -WindowStyle Hidden -PassThru
            try {
                $peakWorkingSet = 0L
                $peakPrivateBytes = 0L
                do {
                    $process.Refresh()
                    $peakWorkingSet = [Math]::Max($peakWorkingSet, $process.PeakWorkingSet64)
                    $peakPrivateBytes = [Math]::Max($peakPrivateBytes, $process.PrivateMemorySize64)
                } until ($process.WaitForExit(500))
                [ordered]@{ peakWorkingSet = $peakWorkingSet; sampledPeakPrivateBytes = $peakPrivateBytes
                    sampleIntervalMs = 500; exitCode = $process.ExitCode
                } | ConvertTo-Json | Set-Content -Encoding UTF8 -LiteralPath (Join-Path $directory 'resources.json')
                $exitCode = $process.ExitCode
            }
            finally { $process.Dispose() }
            if ($exitCode -ne 0 -or !(Test-Path -LiteralPath (Join-Path $directory 'capture-receipt.json'))) {
                $reason = Join-Path $directory 'failure.txt'
                if (Test-Path -LiteralPath $reason) { Write-Host (Get-Content -LiteralPath $reason -Raw) }
                throw "Unity capture failed ($exitCode). See $log."
            }
        }
        finally { $env:TWIN_EDGE_TRAILER_REQUEST = $prior }
        Write-Output $directory
    }
}
finally { Pop-Location }
