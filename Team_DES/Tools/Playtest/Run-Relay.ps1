param(
    [Parameter(Mandatory)][string]$Build,
    [Parameter(Mandatory)][string]$Run,
    [ValidateSet('rematch','networkResult','networkCombat','networkClose','networkCloseResult','networkCloseRematch','networkCloseUnreachable','networkCloseClientLoss','presentation','settings','transition','transitionRecovery','foundation','foundationImpaired','cameraControls','developerTools','corridorMechanics','corridorScheduling','corridorDamage','corridorSewer','poleRecovery','bridge','bridgeContact','bridgeDisconnect','bridgeGuard','river','riverRecovery','castleUnderground','castleReconnect','castleKeypad','cavernRoles','cavernHazards','cavernReconnect','contest','contestRegions','contestLifecycle','return','returnInput','returnReconnect','mountain','mountainExchange','mountainFromSpawn','mountainEntry','full','canyon','approach','summit','castle','castleWalk','riverLink','riverDownstream','middle','finish')]
    [string]$Case = 'foundation',
    [ValidateSet('Full1','Full2')][string]$FullScenario,
    [string]$PolePlan = 'Docs/Development/Gameplay/V1/MountainPole/ContinuousPlan.json',
    [string]$ReturnPlan = 'Docs/Development/Gameplay/V1/MountainReturn/Route.json',
    [switch]$Headless,
    [switch]$Screenshots,
    [switch]$AudioTrace,
    [switch]$PolishTrace,
    [switch]$PoleGripFrames,
    [switch]$PresentationMetrics,
    [ValidateSet('shared','isolated','views','regression','ssaotiming','ssaoviews')][string]$GraphicsComparison,
    [switch]$CastleBothHall,
    [switch]$CastleSwapRoles,
    [switch]$CastleRoleChecks,
    [switch]$UndergroundSwapRoles,
    [switch]$UndergroundRoleChecks,
    [switch]$CastleReturnStations,
    [ValidateSet('host','client','both')][string]$FirstPerson,
    [ValidateSet('A','B','C','D','E')][string]$NetworkProfile,
    [switch]$NetworkBaseline,
    [ValidateSet(1024,1280,1600,1920,2560)][int]$Width = 1024,
    [string]$EvidenceRoot = 'Docs/Development/Gameplay/V1/RelayRuns',
    [switch]$BridgeTrace,
    [string]$BridgeHazardRoute,
    [ValidateRange(1,20)][int]$BridgeCarryRepeats = 1
)

$ErrorActionPreference = 'Stop'
if ($Run -notmatch '^[a-zA-Z0-9][a-zA-Z0-9_-]*$') { throw 'Use a single directory name for -Run.' }
if ($FullScenario -and $Case -ne 'full') { throw 'FullScenario requires the full case.' }
if ($Case -eq 'full') {
    if (!$FullScenario) { $FullScenario = 'Full1' }
    if ($Headless) { throw 'Full integration requires D3D11 Players.' }
    if ($UndergroundSwapRoles) { throw 'FullScenario sets both Castle and underground role choices.' }
}
if ($GraphicsComparison -and ($Case -ne 'settings' -or $Headless)) { throw 'Graphics comparison requires visible D3D11 settings peers.' }
if ($PoleGripFrames -and ($Case -ne 'mountainExchange' -or $Headless)) {
    throw 'Pole grip frame capture requires the D3D11 mountainExchange case.'
}
if (($BridgeTrace -or $BridgeHazardRoute) -and $Case -notin 'bridge','bridgeContact','bridgeDisconnect') {
    throw 'Bridge diagnostics require an isolated bridge case.'
}
if ($BridgeHazardRoute -and $Case -eq 'bridgeDisconnect') { throw 'The disconnect case has no Return route.' }
if ($BridgeCarryRepeats -gt 1 -and $Case -notin 'bridge','bridgeContact') {
    throw 'Carry repeats require a bridge crossing case.'
}
if ($NetworkBaseline -and ($Case -ne 'foundation' -or !$NetworkProfile)) {
    throw 'The network baseline uses the foundation entry point and requires a profile.'
}
if ($NetworkProfile -and ($Case -in 'full','foundationImpaired' -or ($NetworkProfile -eq 'E' -and !$NetworkBaseline))) {
    throw 'Use network profiles with isolated cases. Profile E belongs to the network baseline.'
}
if ($Case -match '^network' -and !$NetworkProfile) { throw 'Network cases require a network profile.' }
if (($CastleBothHall -or $CastleReturnStations) -and $Case -ne 'castleUnderground') { throw 'Castle route options require castleUnderground.' }
if ($CastleSwapRoles -and $Case -notin 'castleUnderground','castleReconnect','castleKeypad','cavernRoles') {
    throw 'Castle role selection requires a case with actual Castle room admission.'
}
if ($CastleRoleChecks -and $Case -notin 'castleUnderground','castleReconnect','castleKeypad') {
    throw 'Castle role checks require an isolated outbound Castle case.'
}
if (($CastleSwapRoles -or $CastleRoleChecks) -and $CastleReturnStations) {
    throw 'Castle role options require the physical outbound route.'
}
if ($UndergroundRoleChecks -and ($Case -notin 'castleUnderground','cavernRoles' -or $CastleReturnStations)) {
    throw 'Underground role checks require castleUnderground or cavernRoles with physical cavern traversal.'
}
$project = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
Push-Location -LiteralPath $project
$players = @()
$createdOutput = $false
try {
    $exe = (Resolve-Path -LiteralPath $Build).Path
    $dll = Join-Path (Split-Path $exe) 'V3Gameplay_Data/Managed/Assembly-CSharp.dll'
    $hash = (Get-FileHash -LiteralPath $dll).Hash
    $mode = 'v3Smoke'
    $evidence = 'v3Evidence'
    $timeout = 240
    $extra = @()
    $captureFlag = $null
    $marker = 'pass'

    switch -Regex ($Case) {
        '^networkCombat$' { $extra = @('-v3NetworkCombat') }
        '^networkClose' {
            $extra = @('-v3NetworkClose', $Case)
            if ($Case -in 'networkCloseResult','networkCloseRematch') { $extra += '-v3NetworkResult' }
            if ($Case -eq 'networkClose') { $extra += '-twinAudioTrace' }
            $timeout = 390
        }
        '^networkResult$' {
            $extra = @('-v3NetworkResult')
            $timeout = 390
        }
        '^rematch$' {
            $extra = @('-v3Rematch')
            $captureFlag = '-v3RematchScreenshots'
            $marker = 'rematch-pass'
            $timeout = 510
        }
        '^(presentation|settings)$' {
            $mode = 'presentationSmoke'; $evidence = 'presentationEvidence'; $timeout = 330
            $captureFlag = '-presentationScreenshots'
            if ($Case -eq 'settings') { $extra = @('-presentationSettings') }
        }
        '^transition(Recovery)?$' {
            $mode = 'castleReplay'; $evidence = 'castleEvidence'; $timeout = 550; $captureFlag = '-castleScreenshots'
            $extra = @('-castleCavernProbe', '-castleTransitionOnly')
            if ($Case -eq 'transitionRecovery') { $extra += '-castleTransitionReconnect' }
            $marker = 'cavern-pass'
        }
        '^foundationImpaired$' { $extra = @('-v3ImpairedRelay') }
        '^developerTools$' { $extra = @('-v3DeveloperSmoke'); $captureFlag = '-v3DeveloperScreenshots'; $timeout = 600 }
        '^cameraControls$' { $extra = @('-v3CameraControls'); $captureFlag = '-v3ControlScreenshots' }
        '^corridorScheduling$' { $extra = @('-v3CorridorScheduling'); $captureFlag = '-v3CorridorScreenshots'; $timeout = 330 }
        '^corridorSewer$' { $extra = @('-v3CorridorSewer'); $captureFlag = '-v3CorridorScreenshots'; $timeout = 330 }
        '^corridorDamage$' {
            $extra = @('-v3CorridorDamage')
            if ($NetworkProfile -eq 'A') { $extra += '-v3CorridorDamageExtended' }
            $captureFlag = '-v3CorridorScreenshots'
            $timeout = 260
        }
        '^corridorMechanics$' { $extra = @('-v3CorridorMechanics'); $captureFlag = '-v3CorridorScreenshots' }
        '^poleRecovery$' { $mode = 'poleSmoke'; $evidence = 'poleEvidence' }
        '^bridge' {
            $mode = 'bridgeSmoke'; $evidence = 'bridgeEvidence'; $timeout = 560 + 30 * ($BridgeCarryRepeats - 1); $captureFlag = '-bridgeScreenshots'
            if ($Case -eq 'bridgeContact') { $extra = @('-bridgeContactWithoutFall') }
            if ($Case -eq 'bridgeDisconnect') { $extra = @('-bridgeCarryDisconnect'); $marker = 'disconnect-pass' }
            if ($Case -eq 'bridgeGuard') { $extra = @('-bridgeCarryGuard'); $marker = 'guard-pass'; $timeout = 240 }
        }
        '^river(Recovery)?$' {
            $mode = 'riverReplay'; $evidence = 'riverEvidence'; $timeout = 500; $captureFlag = '-riverScreenshots'
            if ($Case -eq 'riverRecovery') { $extra = @('-riverRecovery') }
        }
        '^(castleUnderground|castleReconnect|castleKeypad|cavern)' {
            $mode = 'castleReplay'; $evidence = 'castleEvidence'; $timeout = 1250; $captureFlag = '-castleScreenshots'
            if ($CastleBothHall) { $extra = @('-castleBothHall') }
            if ($CastleReturnStations) { $extra += '-castleReturnStations' }
            if ($Case -eq 'castleReconnect') { $extra = @('-castleOutboundReconnect') }
            if ($Case -eq 'castleKeypad') { $extra = @('-castleKeypadOnly') }
            if ($Case -eq 'cavernRoles') {
                $extra = @('-castleCavernProbe','-castleRoomEntryProbe')
                if (!$UndergroundRoleChecks) { $extra += '-castleTransitionOnly' }
                $marker = 'cavern-pass'
                $timeout = 650
            }
            if ($Case -eq 'cavernHazards') { $extra = @('-castleCavernProbe','-castleCavernHazards'); $marker = 'hazards-pass' }
            if ($Case -eq 'cavernReconnect') { $extra = @('-castleCavernProbe','-castleCavernReconnect'); $marker = 'cavern-pass' }
        }
        '^contest' {
            $extra = @('-v3Contest')
            $captureFlag = '-v3ContestScreenshots'
            if ($Case -eq 'contestRegions') { $extra += '-v3ContestRegions' }
            if ($Case -eq 'contestLifecycle') { $extra += '-v3ContestLifecycle' }
        }
        '^return' {
            $mode = 'returnSmoke'; $evidence = 'returnEvidence'; $timeout = 710
            $extra = @('-returnPlan',(Resolve-Path -LiteralPath $ReturnPlan).Path)
            if ($Case -eq 'returnInput') { $extra += '-returnInput'; $marker = 'input-pass'; $captureFlag = '-returnScreenshots' }
            if ($Case -eq 'returnReconnect') { $extra += '-returnRecovery' }
        }
        '^mountain(Exchange)?$' {
            $mode = 'mountainPoleRun'; $evidence = 'mountainPoleEvidence'; $timeout = 1700
            $extra = @('-mountainPolePlan',(Resolve-Path -LiteralPath $PolePlan).Path)
            if ($Case -eq 'mountainExchange') { $extra += '-mountainFirstExchange'; $marker = 'exchange-pass'; $timeout = 420 }
        }
        '^(full|mountainFromSpawn|mountainEntry|canyon|approach|summit|castle|castleWalk|riverLink|riverDownstream|middle|finish)$' {
            $marker = 'full-match-pass'
            $mode = 'fullMatchRelay'; $evidence = 'fullMatchEvidence'; $timeout = 3900; $captureFlag = '-fullMatchScreenshots'
            if ($Case -ne 'mountainEntry') {
                $extra = @('-mountainPolePlan',(Resolve-Path -LiteralPath $PolePlan).Path,
                           '-returnPlan',(Resolve-Path -LiteralPath $ReturnPlan).Path)
            }
            if ($Case -eq 'full') {
                $extra += @('-fullScenario',$FullScenario)
            }
            else {
                $link = switch ($Case) {
                    'riverLink' { 'river' }
                    'mountainFromSpawn' { 'mountain' }
                    default { $Case }
                }
                $extra += @('-fullMatchLink',$link)
                $timeout = if ($Case -eq 'mountainEntry') { 240 } else { 1800 }
                $marker = 'isolated-link-pass'
            }
        }
    }

    $output = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath((Join-Path $EvidenceRoot $Run))
    if (Test-Path -LiteralPath $output) { throw "Evidence already exists: $output" }
    New-Item -ItemType Directory -Path $output -Force | Out-Null
    $createdOutput = $true
    $hash | Set-Content -LiteralPath "$output/assembly-sha256.txt"
    (Get-FileHash -LiteralPath $exe).Hash | Set-Content -LiteralPath "$output/player-sha256.txt"
    $graphics = if ($Headless) { @('-batchmode','-nographics') } else {
        $widthPixels = if ($Case -eq 'full' -and $Width -eq 1024) { 1280 } else { $Width }
        $height = if ($widthPixels -eq 1024) { 720 } else { [int]($widthPixels * 9 / 16) }
        @('-force-d3d11','-screen-fullscreen','0','-screen-width',"$widthPixels",'-screen-height',"$height")
    }
    if ($CastleSwapRoles) { $extra += '-castleSwapRoles' }
    if ($CastleRoleChecks) { $extra += '-castleRoleChecks' }
    if ($UndergroundSwapRoles) { $extra += '-undergroundSwapRoles' }
    if ($UndergroundRoleChecks) { $extra += '-undergroundRoleChecks' }
    if ($Screenshots -and !$Headless -and $captureFlag) { $extra += $captureFlag }
    if ($AudioTrace) { $extra += '-twinAudioTrace' }
    if ($PresentationMetrics) { $extra += '-v3PresentationMetrics' }
    if ($GraphicsComparison) {
        $extra += @('-graphicsComparison', $GraphicsComparison.ToLowerInvariant())
        $timeout = 930
        if ($GraphicsComparison -in 'views','ssaoviews') { $extra += '-presentationScreenshots' }
    }
    if ($NetworkBaseline) {
        $extra += '-v3NetworkBaseline'
        if ($NetworkProfile -eq 'E') { $extra += '-v3NetworkDisconnect' }
    }
    if ($PolishTrace) { $extra += '-v3PolishTrace' }
    if ($PoleGripFrames) { $extra += '-mountainGripFrames' }
    if ($BridgeTrace) { $extra += '-bridgeTrace' }
    if ($BridgeCarryRepeats -gt 1) { $extra += @('-bridgeCarryRepeats',"$BridgeCarryRepeats") }
    if ($BridgeHazardRoute) {
        $route = (Resolve-Path -LiteralPath $BridgeHazardRoute).Path
        Copy-Item -LiteralPath $route -Destination "$output/replay-route-input.txt"
        $extra += @('-bridgeHazardRoute',"$output/replay-route-input.txt")
    }
    foreach ($role in 'host','client') {
        $arguments = $graphics + @('-runInBackground',"-$mode",$role,"-$evidence",$output,'-logFile',"$output/$role.log") + $extra
        if ($FirstPerson) {
            $perspective = if ($FirstPerson -in $role,'both') { 'first' } else { 'third' }
            $arguments += @('-v3FixturePerspective', $perspective)
        }
        if ($NetworkProfile) { $arguments += @('-relayNetworkProbe', $output, $role, $NetworkProfile) }
        $quoted = $arguments | ForEach-Object { if ($_ -match '\s') { '"' + $_ + '"' } else { $_ } }
        $windowStyle = if (($NetworkProfile -or $GraphicsComparison -or $Case -eq 'developerTools') -and !$Headless) { 'Normal' } else { 'Hidden' }
        $players += Start-Process -FilePath $exe -ArgumentList $quoted -PassThru -WindowStyle $windowStyle
    }
    $deadline = [DateTime]::UtcNow.AddSeconds($timeout)
    $failureDeadline = $null
    $windowRecorded = $false
    while ([DateTime]::UtcNow -lt $deadline) {
        $active = @($players | Where-Object { !$_.HasExited })
        $failed = @($players | Where-Object { $_.HasExited -and $_.ExitCode -ne 0 })
        if (($NetworkProfile -or $GraphicsComparison -or $Case -eq 'developerTools') -and !$Headless -and !$windowRecorded -and $active.Count -eq 2) {
            $players | ForEach-Object { $_.Refresh() }
            if ($players[0].MainWindowHandle -ne 0 -and $players[1].MainWindowHandle -ne 0) {
                "host=$($players[0].MainWindowHandle) client=$($players[1].MainWindowHandle)" |
                    Set-Content -LiteralPath "$output/visible-windows.txt"
                $windowRecorded = $true
            }
        }
        if (!$active.Count) { break }
        if ($failed.Count) {
            if (!$BridgeTrace) { break }
            if (!$failureDeadline) { $failureDeadline = [DateTime]::UtcNow.AddSeconds(4) }
            if ([DateTime]::UtcNow -ge $failureDeadline) { break }
        }
        Start-Sleep -Seconds 1
    }
    $exitCodes = @($players | ForEach-Object { if ($_.HasExited) { $_.ExitCode } else { 'stopped' } })
    $exitCodes | Set-Content -LiteralPath "$output/exit.txt"
    if (($exitCodes -join ',') -ne '0,0') { throw "$Case failed ($($exitCodes -join ',')). See $output" }
    foreach ($role in 'host','client') {
        if (!(Test-Path -LiteralPath "$output/$role-$marker.txt")) { throw "Missing $role $marker in $output" }
        if ($Case -in 'transition','transitionRecovery' -and $Screenshots -and !$Headless) {
            foreach ($label in 'seal','first-pickup') {
                if (!(Test-Path -LiteralPath "$output/$role-$label-1600x900.png")) {
                    throw "$role completed gameplay but missed the $label capture. See $output/$role.log"
                }
            }
        }
    }
    if ($Case -in 'full','finish') {
        $hostResult = Get-Content -Raw -LiteralPath "$output/host-result.txt"
        $clientResult = Get-Content -Raw -LiteralPath "$output/client-result.txt"
        if ($hostResult -ne $clientResult) { throw "Peers disagree on winner or timer in $output" }
    }
    Write-Output "$Case PASS ($output)"
}
finally {
    foreach ($playerProcess in $players) {
        if (!$playerProcess.HasExited) { Stop-Process -InputObject $playerProcess -ErrorAction SilentlyContinue }
        if (!$playerProcess.WaitForExit(5000)) { throw "Player process did not close before evidence cleanup." }
    }
    if (($Case -in 'full','riverDownstream','settings','castleKeypad' -or $BridgeTrace -or $BridgeHazardRoute -or $BridgeCarryRepeats -gt 1 -or $NetworkProfile) -and $createdOutput) {
        foreach ($name in 'room.txt', 'room.tmp', 'room.txt.tmp') {
            $codeFile = Join-Path $output $name
            if (Test-Path -LiteralPath $codeFile) { Remove-Item -LiteralPath $codeFile }
        }
    }
    if (($Case -in 'rematch','corridorMechanics','corridorScheduling','corridorDamage','corridorSewer' -or $NetworkProfile) -and $createdOutput) {
        foreach ($name in 'join-code.txt', 'join-code.tmp', 'replacement-code.txt', 'replacement-code.tmp') {
            $codeFile = Join-Path $output $name
            if ($Case -in 'corridorMechanics','corridorScheduling','corridorDamage','corridorSewer' -and (Test-Path -LiteralPath $codeFile)) {
                $code = (Get-Content -Raw -LiteralPath $codeFile).Trim()
                if ($code) {
                    foreach ($log in Get-ChildItem -LiteralPath $output -File -Filter '*.log') {
                        $contents = [IO.File]::ReadAllText($log.FullName)
                        if ($contents.Contains($code)) {
                            [IO.File]::WriteAllText($log.FullName, $contents.Replace($code, '[redacted]'))
                        }
                    }
                }
            }
            if (Test-Path -LiteralPath $codeFile) { Remove-Item -LiteralPath $codeFile }
        }
    }
    Pop-Location
}
