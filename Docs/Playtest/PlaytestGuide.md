# V3 Windows playtest

## Install and connect

Use the verified distribution selected for the current human playtest. The [second human playtest checklist](SecondHumanPlaytest.md) describes that historical session.

Each tester needs a Windows PC, keyboard, mouse and an internet connection. Use the same build on both PCs. On a linked Team_DES Unity project, open Unity **6000.3.27f1** and select **Tools > Twin Edge > Gameplay > Build V3 Windows Playtest Player**. Package the `Builds/V3Playtest/` runtime files together and leave the `*_DoNotShip` debug folder on the build machine. Extract the package to a writable folder and launch `V3Gameplay.exe`. The player starts in V3 and connects to the configured Unity Authentication and Relay project.

Use this command to reproduce the windowed Direct3D 11 setup used for the Windows desktop check.

```powershell
.\V3Gameplay.exe -force-d3d11 -screen-fullscreen 0 -screen-width 960 -screen-height 680
```

1. Host selects **Create room**, selects **Copy** beside the code, then sends it to Client.
2. Client pastes the code and selects **Join room**. The Client selects **준비** and the Host selects **게임 시작**. The server starts the match after it approves the request and both peers finish world, spawn and camera initialization. Follow the foothill trail to the starting summit, where the 32 m cooperative pole is stored.
3. Click the world to capture the mouse. During ordinary gameplay Esc opens the Korean match menu and releases the pointer. An open map, keypad or active cancelable interaction handles Esc first. Continuing from the menu restores the previous capture when focused and blocks input on the closing frame.
4. Select **Leave room** to disconnect or leave after the result. Client can try the same code while Host keeps the session alive. Play waits for a second player. Check the restored position and puzzle state after rejoining. After Host leaves, both players return to the room menu and use a new code.
5. Select **Quit game** from the disconnected menu. If a connection fails, record the on-screen message, whether Host is still connected, and which build each tester used.

## Controls

| Input | Use |
| --- | --- |
| Mouse | Look around after capture. The same yaw aims mountain launches in either perspective. |
| V | Switch first-person and third-person views. The saved preference returns after a PvP grab releases. |
| WASD | Move relative to your camera's horizontal view. The pivot can walk on supported ground while the partner is airborne or on another summit. The orbit player uses A/D to turn relative to their view and W/S to raise or lower the pole. |
| Left Shift | Sprint using stamina, including as the grounded pole pivot. Hold with W/S on either raft for a stronger stroke. |
| Space | Jump. |
| E | Use the displayed target. Grab or swap pole roles, collect and install timber, board or leave a docked raft, operate glyphs and switches, use the keypad, channel the seal or pick up the available gem. |
| Left click | Attack in the direction the character faces. The same button operates UI when the mouse is released. |
| F | Grab a nearby opponent, press again to throw, or tap repeatedly to resist when held. Gem carriers cannot grab. |
| R | On a supported return summit, hold to charge and release to launch. W/S adjusts the angle while charging. |
| Esc | Release the mouse. Cancel a pole grip, timber carry, docked raft seat, launch charge, keypad or your seal participation when applicable. |
| Castle keypad | Press E at your keypad. Use its number buttons or the keyboard to enter your four digits, then select 확인. Use 삭제 or Backspace to remove the last digit. Esc or 닫기 closes the keypad. Click the world again to capture the mouse. |

## Route

| Section | Player objective |
| --- | --- |
| Outbound mountain | Approach opposite pole ends and press E. Follow the thin ochre boundary on the rock to read the edge of usable footing. Swing the orbit player onto another shelf and exchange roles once stable. The shaft can pass through rock while both players still need clearance. At Big summit, release the pole and follow the ramp. |
| Outbound bridge and canyon | Use E at the crate, take one timber grip each, carry to the socket and both approve with E. Install all 13 deliveries, cross, then descend the straight stone stairway to the lower dock. |
| Outbound river | Board the linked raft with E. Both players row with W/S and coordinate their strokes. Use the stamina display to pace stronger strokes. Disembark at the upper dock and walk to the castle. |
| Outbound castle | Enter either vacant room to choose A or B. You can change rooms before the first puzzle interaction. The HUD shows both choices. Read the clue and press E on the wall transmitter buttons in order. Use the three large door pads to enter that order. Check the completed sequence on the Sewer Record plaque before leaving each stage. Use your four-digit number at your keypad and both cross the basement door. |
| Underground altar | Activate each timed switch for the opposite lane. Cross before the 25-second timer expires. At the altar, both press E at their seal stations and remain nearby until the seal opens. Use E to acquire the gem and start Return. |
| Return underground and castle | Use the permanent stones, then navigate the trap corridor or enter the twelve outbound glyphs in order at the sewer shortcut. An accepted pad lowers and turns green briefly. A wrong glyph leaves your progress intact. Return to the upper dock. |
| Return river and canyon | Board a solo raft each. W/S rows and A/D steers. After the lower dock, climb the canyon path. |
| Return bridge and mountain | Take the same stairs up from the lower dock. Orange planks warn briefly as you enter their three-slot range. Jump gaps and unstable planks. Charge and aim successive R launches from safe summits. An opponent can strike the gem carrier after pickup protection expires, then acquire the drop with E. |
| Finish | Bring the gem inside the four markers at the top of the mountain approach trail and stay grounded. Compare the shared outcome and stopped time on both PCs. |

## Full route playtest order

Use the full route below during the explicitly started final integration stage. For a scoped task, select only the relevant checks from [Scoped validation](#scoped-validation).

Start with a room lifecycle check. Create, join, start, leave as Client and then rejoin. Verify control recovery after rejoining. Leave as Host and verify both can use a new room. Start the timed course from a fresh room and use the table above. Log elapsed wall-clock time separately from the in-game timer and note retries and pauses. Save a second run for deliberate failures such as a late timed jump, gem loss, a missed launch or a disconnect during a cooperative action.

At each section, check objective clarity, the local camera and framing, input response, camera recovery after Esc, and whether the prompt matches the action when targets overlap. Check PvP grab, throw and resistance in an agreed safe area of the course. Watch for stuck movement after release, respawn or reconnect, one E press affecting two mechanisms, unusable keypad controls, missing controls after a cancelled launch, inaccessible checkpoints, an unrecoverable gem, diverging puzzle state, and either player being unable to finish. Record a blocker as soon as it prevents continuing.

Rate mountain control, timber repetition, raft steering and obstacle avoidance, shared-wall readability, the 25-second crossing window, gem theft fairness and overall duration on separate 1–5 scales. Write down what happened for any low score. The historical 42:25.908 result was an automated replay. Record each tester's actual wall-clock duration here.

### Session sheet

Record the build, date, testers, Host/Client roles, selected Castle rooms, PC specs and network locations once per session. Use one copy of the table per tester.

| Section | Started | Ended | Retries or pauses | Rating / notes |
| --- | --- | --- | --- | --- |
| Outbound mountain | | | | |
| Outbound bridge | | | | |
| Canyon descent | | | | |
| Linked raft | | | | |
| Outbound castle | | | | |
| Underground and seal | | | | |
| Return underground and castle | | | | |
| Solo raft | | | | |
| Canyon ascent | | | | |
| Return bridge | | | | |
| Return mountain and finish | | | | |

### Issue sheet

Record the build and date, Host/Client role, section and phase, nearest landmark/checkpoint, whether either player had the gem, and first failing elapsed time. List exact inputs and reproduction steps. Record expected and observed outcomes from both PCs, occurrence count, whether there was a recovery path, and whether play had to stop. Attach both screenshots or video and relevant excerpts from `%USERPROFILE%\AppData\LocalLow\DefaultCompany\MyGame\Player.log`. Copy logs before restarting and redact active room codes.

## Official screenshots

For visible changes to terrain, environments, materials, characters, props, UI, effects or gameplay, push the validated commit to `origin/main` first. Confirm `git rev-parse HEAD` matches `git ls-remote --exit-code origin refs/heads/main` and use a clean checkout with saved scenes. Skip official capture for nonvisual work.

Run `./Tools/Level/Update-MapScreenshots.ps1` with Unity closed. The script checks live remote main and worktree cleanliness before starting Unity with D3D11. If Unity is already open, perform those Git checks yourself, confirm D3D11, exit Play mode and use **Tools > Twin Edge > Capture Latest Map Screenshots**. The Editor menu checks committed inputs and saved scenes. Use explicit post-push execution. Legacy `-AfterCommit` calls return without capture and `-InstallHook` is retired.

The existing tool stages and validates a full set before replacing managed images in ignored `Screenshots/`. Expect 1800×1200 Top and Perspective views for World, Mountain, Bridge, Canyon, River, Castle and Underground with the suffix `_v3_<seven-character-commit>.png`. Retain the capture camera and warm-up settings, inspect the set for blank frames, missing materials and rendering artifacts, and record the full hash and capture environment. For a UI or other visible change outside the saved map camera views, also capture the affected scene or screen from the same pushed checkout using the relevant game or editor view and record its provenance alongside the map set. Use commit-qualified filenames for those views. Keep pre-commit review and Before/After images in ignored development evidence while reviewing them and label their source and settings. Once the new official set is verified, keep the latest relevant map and runtime views. Remove superseded images and temporary capture checkouts unless an explicit retention requirement applies. Record the verified source and what was published in the shared results.

If capture is blocked by unrelated edits, use a clean worktree at the verified commit. If publication failed and remote main has since moved, verify that the original commit is still in actual remote main's history and use the Editor capture command in a clean checkout of that commit. Verify the recovered set before publishing it and preserve any newer official set. Leave a failure pending against the original hash and inspect any tracked changes caused by Unity. The capture step needs neither a new source commit nor a full gameplay or Relay run.

### Local artifact retention

Keep the current playtest Player and ZIP until a verified replacement is available. Keep only the latest verified distribution by default. Record scoped outcomes and source or build identity in [Validation Summary](ValidationSummary.md) before removing obsolete logs, Development Players, checksums and temporary worktrees or clones. Keep explicit retention exceptions and the active Unity Library. Publication still follows push verification and a visual review of the new set.

## Scoped validation

Use the levels relevant to the change. Select direct regressions and record unused levels only when they matter to the task.

| Level | Coverage |
| --- | --- |
| L0 | Diff, structure, static analysis, paths and serialized references |
| L1 | Compilation and affected unit or EditMode tests |
| L2 | Feature-specific PlayMode, physics and gameplay checks |
| L3 | Isolated Host/Client or live Relay checks |
| L4 | Direct regressions across affected systems |
| L5 | Whole-world, full E2E Relay and full-match integration |

| Change | Select checks |
| --- | --- |
| Documentation or development workflow | L0 links, actual tool interfaces, policy and diff. Skip Unity and Relay. |
| Local workspace cleanup | Check the inventory, Git tracking, retained source and current cache. Use a minimal Unity project open and compile check when verifying the retained workspace. |
| Shader or material | Shader compilation, references, shared shader impact, D3D11 render and proportionate performance checks. Skip route physics and Relay when terrain, Collider and network behavior are unchanged. |
| Terrain or Collider | Compare render and collision geometry, landing supports and affected route plans or physics. Use isolated Relay only for directly impacted multiplayer behavior. |
| Gameplay or interaction | Compile and run applicable feature tests or isolated gameplay, plus directly affected regressions. Select Host/Client checks for network effects. |
| NGO or Relay | Exercise the affected connection, readiness, reconnect or state sync in isolated peers. |
| Final integration | After all major development and explicit user initiation, run world and system regressions, full E2E Relay/full match, final Windows Player checks, and validate the release build. |

Record each relevant result as `PASS`, `FAIL`, `BLOCKED`, `NOT_RUN` or `DEFERRED`, with its target and reason. Reuse prior results and Players only after comparing relevant code, saved mesh/scene, config, dependencies and build provenance. Distinguish static checks, recorded Collider playback and live Relay. Distinguish Editor and Windows Player rendering. Record commands, environment, version, scope, and optional local evidence as needed. Investigate the first failure and rerun the affected checks after a fix. Keep fixture placement and state overrides separate from production rules.

V3-TRAP-01은 문서 및 저장 참조 조사이므로 L0를 적용한다. V3-TRAP-02~07의 공간·7종 함정·밀도·피해·하수도·두 시점·Relay 집중 검증은 [함정 회랑 검증 설계](../Architecture/TrapCorridorArchitecture.md#성능과-검증-설계)를 따른다. 전체 경기와 전체 E2E Relay는 [최종 통합](#final-integration-only)에서만 실행한다.

## Presentation UI check

Open the saved V3Gameplay scene in Play mode, before joining a room, and use **Tools > Twin Edge > Presentation > Toggle UI Component Showcase** to inspect the controls over the live level. The menu item and Showcase exist in the Editor only.

For the scoped check, close Unity and launch Unity 6000.3.27f1 from the repository root with `-batchmode -force-d3d11 -projectPath <root> -executeMethod TwinEdge.Presentation.Editor.PresentationCheck.Validate -logFile <ignored-log-path>`. Omit `-quit` so the Editor can enter Play mode and exit with the check result. The command checks Overlay Canvas input, then captures four resolutions using the standby camera and fixed-size render targets. Create the ignored log parent first.

Working images go to `Docs/Development/Presentation/V1/Review/`. For official UI views, run from the verified pushed checkout and add `-twinPresentationOutput Screenshots -twinPresentationSuffix <seven-character-commit>`. Inspect the UI images and record the full commit, Editor graphics API and capture mode alongside the map set.

### Main menu and Relay presentation

Use the same Editor check with `-twinPresentationOutput Docs/Development/Presentation/V2/Review` for four-size main menu and join/error captures. The Editor drives the live screen handlers in a local fixture. Use Windows Players for user input and Relay evidence.

Build a scoped Windows Player in a separate direct child of `Builds/`, such as `Builds/V3Presentation02`. Launch two copies with `-force-d3d11 -screen-fullscreen 0 -screen-width 1280 -screen-height 720` and separate log paths. Save the player build hashes and record which inputs came through onscreen controls.

1. Type distinct nicknames. With the Windows Korean IME and physical keyboard, compose, backspace, commit and paste Hangul in the nickname field. Restart a Player to check the last submitted nickname. Inspect blank and overlong input.
2. Create a room from the Host menu and copy the code from the waiting room. On the Client, check malformed and unknown codes, then use the paste button and join. Record both names, readiness, visible previews and cape state. Verify Ready and cancel, then select Host Start and check spawn, camera and in-game HUD.
3. Interrupt or leave the Client, check the Host waiting screen, then manually rejoin with the original code and nickname. Confirm the original slot and cape. Close the room from the Host Esc menu, check the Client's new-room message, then create and leave a fresh room.
4. Save the six requested view types from the verified pushed source, including a frame while both previews are visible. Keep live room codes out of published images and logs. Record any sanitization and any view captured with an Editor fixture.

### Gameplay presentation and lobby start

Build a separate Development Player such as `Builds/V3Presentation03`, then run:

```powershell
./Tools/Playtest/Run-Relay.ps1 -Build Builds/V3Presentation03/V3Gameplay.exe -Case presentation -Run pres03-review -Screenshots
```

This check exercises the production Client Ready and Host Start handlers, validates rejected requests, cancellation, pre-start reconnect, match restoration and fresh room creation on two Windows D3D11 Players. Room creation and join use the existing session methods. Map input uses Input System keyboard events. The four layout sizes are 1280×720, 1600×900, 1920×1080 and 2560×1440. The additional zone views use test placement, and the gem fixture advances to SealPending before using the production pickup RPC. Count these as presentation and state checks. Route traversal, physical operation and competitive balance remain human-playtest items.

Keep captures in ignored Relay output until push. The capture fixture hides the lobby code label and renders the camera and uGUI to a fixed target. Legacy IMGUI is outside the camera target. After verifying the pushed source, run the official map procedure and capture the live UI from the matching Player. Keep the build and run SHA-256 receipts and identify fixture views when publishing. Test the actual saved atlas again whenever public terrain, room plans or marker locations change.

## Development build and automated Relay checks

Run from the repository root with Unity closed. The two build methods explicitly include V3Gameplay and LevelBlockoutV3 in that order. The Playtest build uses StandaloneWindows64 with BuildOptions.None. The Development build uses BuildOptions.Development and includes the opt-in replay drivers.

Reuse a Player if its saved scenes, assets, code and build settings match the check. If a rebuild is required, choose only the build method for the required edition. Use the Development edition for the automated runner.

For isolated verification, set `TWIN_EDGE_V3_BUILD` to a direct child of `Builds/` before invoking either build method. Clear it to restore the standard output paths. The Relay runner records both executable and managed assembly SHA-256 hashes for each run.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe'
$root = (Get-Location).Path
$evidence = "$root\Docs\Development\Gameplay\V1\RelayRuns"
New-Item -ItemType Directory -Force -Path $evidence | Out-Null

function Invoke-UnityCheck($method, $name, [switch]$Graphics) {
    $flags = if ($Graphics) { @('-force-d3d11') } else { @('-nographics') }
    $args = @('-batchmode','-quit','-projectPath',('"' + $root + '"'),
              '-executeMethod',$method,'-logFile',('"' + "$evidence\$name.log" + '"')) + $flags
    $process = Start-Process $unity -ArgumentList $args -PassThru -WindowStyle Hidden
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "$method failed. See $evidence\$name.log" }
}

Invoke-UnityCheck TwinEdge.Gameplay.Editor.GameplayFoundationSetup.BuildPlaytestPlayer BuildPlaytest
Invoke-UnityCheck TwinEdge.Gameplay.Editor.GameplayFoundationSetup.BuildFullMatchPlayer BuildDevelopment
$build = 'Builds/V3Development/V3Gameplay.exe'
.\Tools\Playtest\Run-Relay.ps1 -Build $build -Run Foundation1 -Case foundation
.\Tools\Playtest\Run-Relay.ps1 -Build $build -Run Contest1 -Case contest
```

Foundation exercises spawn, owner camera, remote movement, interaction range and respawn. Use the same runner with contestLifecycle for stale requests and pickup/reconnect races, bridgeDisconnect for carry recovery, riverRecovery for dock and raft recovery, castleReconnect for slot restoration, and castleUnderground for normal castle passage, the seal and pickup. Use foundationImpaired for the Unity Transport delay/jitter/loss fixture. Tests may use an initial station placement and expect real Relay. Use a run name that identifies the active validation or issue. Keep failure evidence while investigating. After a passing run, preview eligible raw logs with `Tools/ProjectAudit/clean-development.ps1 -CompletedRun <name>` and add `-Apply` to remove them. The script retains pass files, exit status and result summaries. Diagnostic commands are available via Get-Help and the script parameter list.

Use `-Case castleUnderground -Screenshots` for the castle environment and puzzle presentation. Both peers verify that approved input lowers the same door pad, a wrong input and stage advance raise it, and the wall plaque shows the solved glyphs after each stage. Review the courtyard, transmitter and receiver, and the stair descent and ascent from the owner cameras. The replay continues through the basement checkpoints, all eight timed underground crossings and the seal, then returns via the trap corridor and sewer. The two peers check the same accepted sewer pad, and the client inserts wrong glyphs after the first and eleventh correct entries before opening and traversing the bypass. Use `-Case cavernHazards -Screenshots` for the isolated shelf geometry, both peers’ trap phases, edge hits, slow and knockback recovery, and the retracting stone.

Use `-Case contest -Screenshots` for the isolated attack and carry presentation, hit range boundary, rear and wall rejection, carry walk/sprint and camera collision, resistance, throw, gem ownership and finish checks from staged stations. Use `-Case contestLifecycle` for the separate respawn and reconnect check, including the original cape color after the guest receives a new NGO ID. Both cases compare the displayed cape colors on the two peers.

Use `-Case river` to verify the shared raft's upstream crossing and split, both solo rafts' downstream crossings and arrival order, no-input drift and 15 replicated hazards in both phases. Use `-Case riverRecovery` for controlled rock contact, shared and solo damage thresholds, both peers' hull flashes, rider-only HUD emphasis, cooldown contact and reconnect. Add `-Screenshots` for crossing and hull flash views. **Tools > Twin Edge > Gameplay > Validate Saved River** checks saved dock access, ribbon UV direction, hazard clearance and raft renderer bindings.

Use `-Case cameraControls` for the two-peer WASD yaw/pitch matrix, walking and sprinting distance, sprint stamina, jump, a sprint into a thin wall, Run playback and final position replication. The case uses a local flat fixture for ordinary movement and the saved Start summit for camera-relative pole carry, walk and sprint pace, orbital control and carry while the orbit endpoint is airborne. Add `-Screenshots` for each peer's Run frame and pole HUD.

Use `-Case poleRecovery` for rod-only obstruction, character collision, cancel and disconnect recovery. Use `-Case mountain -PolePlan <plan>` to replay an isolated mountain route from the grips. At the first landing, both peers verify a supported pivot step with the orbit player on another summit at a different elevation, then finish the exchange and route. The replay saves owner-camera and offscreen views of the first landing.

After generating the saved mountain Return plan below, use `-Case return -ReturnPlan <plan>` to measure preview-to-landing distance over the full mountain segment in both peers. Use `-Case returnInput -ReturnPlan <plan> -Screenshots` to exercise concurrent owner previews, charge and aim updates, supported and risky contacts, unclear trajectories, release, cancel and respawn. The fixture drives the Input System and records managed allocation samples for the warmed prediction calculation.

Use `-Case bridge` to verify all 13 timber deliveries, the outbound crossing, proximity boundaries at four, three, two and zero plank slots, replicated warning and removal, Canyon bridge approach recovery and both players’ Return crossings. The legacy `bridgeContact` case runs the same proximity and crossing checks without the dedicated fall station. The probes stage each owner at separate slots before traversing the deck by camera-relative input. `-Screenshots` records the outbound deck, warning and collapse. Repeat with distinct run names for different server-selected hazards. Check both peers’ proximity and Return pass files and exit codes.

### Bridge stability diagnosis

Build a fresh Development Player with `TWIN_EDGE_V3_BUILD` set to a unique direct child of `Builds/`. Run `bridge` first with the default 1024×720 D3D11 windows and no other Player or Editor. For QA-03, PRES-08 Run-015 used headless graphics and the 198-slot route below. The characters still use the original inputs and the server still schedules warnings and removes supports. Repeat the command without `-Headless` for a D3D11 comparison.

```powershell
$evidence = 'Docs/Development/BridgeStability/V1'
New-Item -ItemType Directory -Path $evidence -Force | Out-Null
$id = Get-Date -Format 'yyyyMMdd-HHmmssfff'
$route = "$evidence/Run015-route-$id.txt"
'000001100000001000000010001000000011000000110110000000001001000010000010100000001000000100001000100100010001000000000000001001100010011001100000100000001001010000000001001001000010000000000100000000' | Set-Content -LiteralPath $route
./Tools/Playtest/Run-Relay.ps1 -Build $build -Case bridge -Headless -Run "TraceHeadless-$id" -EvidenceRoot $evidence -BridgeTrace -BridgeHazardRoute $route
```

`-BridgeTrace` records limited frame and event histories per peer for deliveries 8 and 9, proximity, and late Return jumps. The trace distinguishes the driver's center ray, owner capsule contact, and each peer's observed transform. Align records on estimated server time and confirm the event order using each peer's local and frame counters. Compare 8th installation and 9th carry separately because the historic driver labels deliveries from zero. Record the active process inventory and actual frame cadence when introducing load. Use new run IDs for every comparison. Evidence hashes and private Relay logs stay in the ignored output. D3D11 failures attempt to capture the actual Player window. Development station placement precedes the crossing checks. Record it separately from any unexpected route teleport or recovery.

For repeated carry checks, add `-BridgeCarryRepeats 10` to a D3D11 `bridge` run. At deliveries 8 and 9, both owners walk to the original supply, grip the timber, carry to the original socket and confirm support in the same life. The Host uses normal Escape to restore the uninstalled delivery between trials. After the tenth carry the peers install with the original two E approvals. Count both peers' `carry-pass` and `cancelled` markers and inspect server state changes before counting a trial. Then verify all 13 installations and the original Return pass files. Use a separate `bridgeDisconnect` run for opposing-input rotation, reconnect and outbound fall recovery.

The mountain and finish fixtures need route data from the same saved scene. In the same PowerShell session, generate it and run the isolated finish when that path is in scope.

```powershell
Invoke-UnityCheck TwinEdge.Levels.Editor.MountainPoleTuning.VerifyCurrent PolePlan -Graphics
Invoke-UnityCheck TwinEdge.Gameplay.Editor.MountainReturnValidation.Run ReturnPlan
.\Tools\Playtest\Run-Relay.ps1 -Build $build -Run Finish1 -Case finish
```

The finish fixture exercises normal bridge installation, then provides a test gem. It uses production pickup, return traversal and finish eligibility. Both peers must exit successfully and produce their pass files and agree on the winner and stopped timer. Add `-Screenshots` for local replay evidence. Generated route plans and run data are local-only under `Docs/Development/Gameplay/V1/`.

After generating the route data, use `-Case castleWalk` for the castle gate, puzzle rooms, keypads and basement threshold. This fixture starts outside the gate and sets the host and client cameras to different headings. Use `-Case castle` to continue through the actual seal, gem pickup and castle exit. Use `-Case canyon` for the straight stairway and both joints. Host walks down in Outbound and sprints up in Return. Client sprints down and walks up. Add `-Screenshots` for mid-flight views. **Tools > Twin Edge > Gameplay > Validate Canyon Stairway** checks the saved stair mesh, parapets and wet bank, and traverses both joints with the prefab’s CharacterController at 30, 60 and 120 fps. A stalled castle waypoint records its target, camera axes, stick, controller velocity and collision evidence.

Use `-Case mountainFromSpawn -PolePlan <plan> -Screenshots` for an isolated Windows Relay run from the ordinary spawns through the mountain checkpoint. To prepare a named plan from the saved graph, set `TWIN_EDGE_POLE_ROUTE_FILE` to a local text file with a plan name followed by its ordered summit IDs on each line. Use `Start` and `Final` as the first and last IDs. Run `TwinEdge.Levels.Editor.MountainPoleContinuousPlan.VerifyNamedRoutes` and pass the resulting `<name>Plan.json` from the mountain evidence directory to the runner.

Use `-Case mountainEntry -Screenshots` to verify the ordinary spawns, initial camera and foothill inputs through Trail Entrance. This case ends before the pole grips and records the bound camera's position, forward vector and vertical FOV. Feedback 02 already exercised the approved DeepGullies and FinalPolish combination in a scoped Windows Development Player. Validate the latest combined world at final integration. See the [mountain validation summary](ValidationSummary.md#승인된-deepgullies--finalpolish-산악).

For scene checks use the saved Foundation, Cooperative Pole, River, Castle, Underground and World Materials validators under **Tools > Twin Edge > Gameplay**. Inspect candidate mountain connections with **Tools > Twin Edge > V3 Mountain > Analyze Pole Reachability** and the Level Visualization window. After `MountainPoleTuning.VerifyCurrent` rebuilds the saved graph, run `TwinEdge.Levels.Editor.MountainPoleContinuousPlan.VerifyRepresentativeRoutes` to generate `ContinuousPlan.json`, `AlternativeContinuousPlan.json` and `EasternContinuousPlan.json`. These plans cover different starts, intermediate shelves and entries to Big summit. Replay them against a Development Player built from the same saved level.

Use **Tools > Twin Edge > V3 World > Refresh Environmental Geology** to rebuild the saved visual geology and apply the V3 fortress materials. Use `TwinEdge.Levels.Editor.LatestMapScreenshots.CaptureWorkingMap` to review an uncommitted scene under `Docs/Development/Level/V3/WorldWorking/`.

## Network traffic and resilience baseline

Build an isolated Development Player with a unique direct child of `Builds/`, as shown above. Run the cases sequentially with no concurrent Unity Editor or Player beyond the two peers. Use a new `-Run` value for every attempt and keep the output in ignored development evidence.

```powershell
$evidence = 'Docs/Development/NetworkBaseline/V1'
$id = Get-Date -Format 'yyyyMMdd-HHmmssfff'
foreach ($profile in 'A','B','C','D','E') {
    ./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "$profile-$id" -Case foundation -NetworkProfile $profile -NetworkBaseline -EvidenceRoot $evidence
}
./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "BridgeGuard-A-$id" -Case bridgeGuard -NetworkProfile A -EvidenceRoot $evidence
./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "Combat-C-$id" -Case networkCombat -NetworkProfile C -EvidenceRoot $evidence
./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "Result-C-$id" -Case networkResult -NetworkProfile C -EvidenceRoot $evidence
py Tools/Playtest/Summarize-NetworkBaseline.py "$evidence/A-$id" "$evidence/C-$id"
```

The runner opens actual D3D11 windows when a network profile is supplied. Add `-Headless` for a separately labeled headless check. The foundation baseline records 32-second lobby and genuine spawn movement windows. The separate unreliable sequence check adds diagnostic traffic after the movement window. E tests an explicit shutdown and manual rejoin. The bridge guard case uses initial NGO spawn positions at the supply and production grip/steer input, then substitutes a deterministic stale position sample at the existing server range check. The combat case uses the saved summit approach and real mouse, walk and grab input. The result case uses the isolated pickup precondition from the existing result fixture. Its owner pickup, Return, grounded finish, Finished rejoin and same-room rematch exercise the live approval paths.

Review each peer's exit and pass files, connected settings, restored settings, nonzero RTT, missing sequence indices by count, and visible window receipt. Interpret driver packets separately from NGO messages and the diagnostic sequence count. Use the raw per-peer events to distinguish denied requests, server phase changes and distinct driver generations. Keep the Development and normal Players separate. [Measurement layers](../Architecture/NetworkBaseline.md)

## Graceful session shutdown

Build into a new ignored development output. Run the cases sequentially with two visible Windows D3D11 peers and a new run ID every time. `networkClose` exercises lobby departure and Ready reset, Outbound departure and manual rejoin, then the Host's Esc confirmation and actual replacement-room join. `networkCloseResult` closes from Finished after result rejoin. `networkCloseRematch` also checks the same-room scene rebuild and previous match requests. Use the three cases for each impaired profile and a representative normal-link case.

```powershell
$evidence = 'Docs/Development/NetworkClose/V1'
foreach ($profile in 'C','D') {
    foreach ($case in 'networkClose','networkCloseResult','networkCloseRematch') {
        $id = Get-Date -Format 'yyyyMMdd-HHmmssfff'
        ./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "$case-$profile-$id" -Case $case -NetworkProfile $profile -EvidenceRoot $evidence
    }
}
$id = Get-Date -Format 'yyyyMMdd-HHmmssfff'
./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "Close-A-$id" -Case networkClose -NetworkProfile A -EvidenceRoot $evidence
./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "Unreachable-D-$id" -Case networkCloseUnreachable -NetworkProfile D -EvidenceRoot $evidence
foreach ($profile in 'C','D') {
    $id = Get-Date -Format 'yyyyMMdd-HHmmssfff'
    ./Tools/Playtest/Run-Relay.ps1 -Build $build -Run "ClientLoss-$profile-$id" -Case networkCloseClientLoss -NetworkProfile $profile -EvidenceRoot $evidence
}
```

The loss cases apply a verified 100% UTP transmit and receive drop to the Client on an established Relay link. `networkCloseUnreachable` checks the Host's bounded close and the Client's generic disconnect notice and replacement room. `networkCloseClientLoss` keeps the Host and room running until it detects the loss, then checks manual rejoin. Compare UTC close events across peers and subtract driver counters within the same driver generation. Reliable sequence gaps and retransmissions are UTP observations. Per-message transport queue residency and independent wire loss are `NOT_MEASURED`. The runner removes both room-code exchange files. In a separate normal Player, confirm the Windows UI and Relay close and that the Development fixture flags and types are excluded.

## Final integration only

Run the following only after the [roadmap](../Workflow/ROADMAP.md) prerequisites are met and the user explicitly starts final integration. Use the matching Development Player and route data prepared above.

```powershell
.\Tools\Playtest\Run-Relay.ps1 -Build $build -Case full -FullScenario Full1 -Run <unique-full1-id> -Width 1280 -EvidenceRoot Docs/Development/FinalIntegration/V1 -Screenshots -AudioTrace
.\Tools\Playtest\Run-Relay.ps1 -Build $build -Case full -FullScenario Full2 -Run <unique-full2-id> -Width 1280 -EvidenceRoot Docs/Development/FinalIntegration/V1 -Screenshots -AudioTrace
```

Full1 uses Host Castle A and underground B through the active hall, with Client Castle B and underground A through the sewer. Full2 uses Host Castle B and underground A, Client Castle A and underground B, and both enter the active hall. Both click Ready and Start in the lobby, use the production keypad and pick up the first gem with E. Mouse aim and R press and release drive the mountain Return legs from the generated collision plan. The bridge driver reads the server's hazard assignments via a local evidence file and the hall driver samples the local peer's tile warnings, active phases and disabled floor renderers. These observations guide input and limit what automated completion says about human traversal.

Run one pair at a time with the Editor closed. The full and finish cases use Low, 60 FPS and VSync off in memory. At width 1280, both D3D11 windows target 720p. Keep Windows awake, monitor each peer's timeline and preserve failed-run evidence. Verify that both exit successfully, write pass files and report the same winner and stopped timer. Use per-frame intervals for P95/P99 and the mean of the slowest 1% for 1% low. The timeline's CPU, GPU and Present wait are periodic supported samples. Record unsupported counters as `NOT_MEASURED`.

Verify the saved world and affected cross-system boundaries. Test the ordinary Windows x64 Player separately for Relay, settings, authority, movement, lifecycle and direct presentation. Validate combined DeepGullies and FinalPolish in the current Windows candidate. Track full results, versioned evidence and remaining human and platform checks in [Final Integration](FinalIntegration.md).

For a focused downstream regression, use `-Case riverDownstream` with the same Development candidate and a unique run ID. The fixture starts at the lower dock, completes the linked crossing to unlock the solo rafts, and stages the gem for an E pickup. It then checks both actual solo rafts, replicated race order and physical canyon ascent. Use `-Case riverRecovery` for damage, rebuild, slot recovery and E reboarding.

## 산악 단독 편집기 실험

Fortress 검토 도구가 참조하는 `Assets/Game/Level/Testing/MountainTraversalTest.unity`는 단독으로 열어 Play한다. **Tools > Twin Edge > V3 Traversal > Open Test Scene**으로 열 수 있다. WASD/Space는 이동·점프, 우클릭/Esc는 포인터 캡처·해제, Q는 시점 전환, Tab/Enter는 실험 목표 선택·시도, R/Shift+R은 최근 안전 봉우리/Start 복귀, F5는 결과 저장이다.

고정 BaselineConfig와 Sparse/Balanced/Dense 메시를 사용하는 단독 콜라이더 실험이다. 발판 표본, 테스트 포물선과 두 캡슐이 설 수 있는 지점을 실제 MeshCollider에서 조사한다. V3 지형·설정 변경과 별도로 이전 실험의 재현성을 유지한다. 현재 막대·탄성 발사와 Relay 수용 검증에는 위의 V3 회귀를 사용한다. 배치 스모크는 `TwinEdge.Levels.Testing.Editor.TraversalSmoke.Run`을 호출한다. 이 메서드가 직접 에디터를 종료하므로 `-quit`을 생략한다. 검사 출력 경로는 `Docs/Development/Level/V3/TraversalTests/`다.

[검증 요약](ValidationSummary.md) · [게임플레이 시스템](../Architecture/GameplaySystems.md)

## V3 audio foundation and core SFX

Use the development build workflow with `TWIN_EDGE_V3_BUILD=Builds/V3Audio04` and the matching Unity 6000.3.27f1 Windows Player. Keep the normal playtest and distribution artifacts separate.

- Launch the Player with `-force-d3d11 -twinAudioProbe -twinAudioTrace -logFile <local-path>`, then launch a new process with `-force-d3d11 -twinAudioRestore -logFile <local-path>`. Run both steps with no other Twin Edge Player running. The first probe saves 50 percent and the second verifies it and restores the previous preference. Check `AUDIO_PROBE_PASS` and the restoration check.
- Capture the default Windows playback endpoint with WASAPI loopback during the probe. `AUDIO_SIGNAL` entries timestamp the UI at 100/50/0 percent and the same 3D effect at 2/16 m. Compare signal level and peaks. Report Windows loopback separately from Unity source traces and listening evaluation.
- Run `Run-Relay.ps1 -AudioTrace` with `presentation`, `contest`, `bridge`, `riverRecovery` and the relevant castle/cavern case. Use the normal gameplay assertions and compare `AUDIO_PLAY` against authoritative event counts and locations for each peer. The presentation case asserts listener ownership, local Ready/Start cues, and cleanup and rejoin behavior when trace is enabled. Use the existing fixture placements and distinguish a generated test state from a normal gameplay transaction.
- Keep traces, loopback, and build hashes in ignored evidence. Use [Audio Architecture](../Architecture/AudioArchitecture.md) for the mixer and event mapping. Do not publish screenshots as audio evidence.

## V3 dynamic course audio

Build a Development Windows Player at an isolated path such as `Builds/V3Audio05Candidate` using `TWIN_EDGE_V3_BUILD`. Launch with `-force-d3d11 -twinCourseAudioProbe -twinAudioTrace`. Use Windows WASAPI loopback as in the foundation check. The course probe timestamps menu playback, layered 100/50/0 percent output, interrupted crossfade, stream loop seam, and river water at 2 and 18 metres with `AUDIO_COURSE_SIGNAL`. Run `-twinAudioRestore` after the probe to check and restore Master persistence. Use `-twinAudioProbe` separately for the original one-shot pool, priority, gain and listener regression.

Use `Run-Relay.ps1 -AudioTrace` for `presentation` and `castleUnderground` to check local zone choices, start, SealPending, approved first pickup, rejoin, teardown, private cues and the real seal transaction. Use representative `cameraControls`, `contest`, `bridge`, `riverRecovery`, and `returnInput` cases for the affected gameplay transitions. Review `AUDIO_COURSE`, `AUDIO_SPATIAL`, `AUDIO_CHARGE_LOOP` and `AUDIO_PLAY` against the same peer's approvals and movement. The camera-controls case checks walking, sprinting, held input against a wall and jump/landing cues within listener range. Keep raw output and short signal captures under ignored Audio/V2 evidence. Capture takes place without other playback on the same endpoint. Check music direction, speaking effort, loop audibility, and warning intelligibility by human listening separately. Full match and full E2E remain deferred.

### 경기 시작, 공동 봉인 및 최초 복로

Unity 6000.3.27f1에서 D3D11 Development Player를 격리 경로 `Builds/V3Presentation06`에 빌드한다.

```powershell
.\Tools\Playtest\Run-Relay.ps1 -Build Builds/V3Presentation06/V3Gameplay.exe -Case presentation -Run pres06-presentation -AudioTrace -Screenshots
.\Tools\Playtest\Run-Relay.ps1 -Build Builds/V3Presentation06/V3Gameplay.exe -Case transition -Run pres06-seal-return -AudioTrace -Screenshots
.\Tools\Playtest\Run-Relay.ps1 -Build Builds/V3Presentation06/V3Gameplay.exe -Case transitionRecovery -Run pres06-recovery -AudioTrace
```

`presentation`은 Ready 및 Host 승인, 60/30 목표 FPS에서 서버 카운트다운과 첫 획득 재생을 검사한다. 이 케이스의 보석은 격리 배치와 SealPending 설정을 사용하며 획득은 실제 서버 RPC를 사용한다. `transition`은 지하 입구에 격리 배치하고 실제 여덟 번의 발판 교대, 봉인과 획득을 진행해 양쪽 제한과 이전 요청의 거부를 확인한다. `transitionRecovery`는 실제 봉인 및 복로 구간 중 Client가 나갔다가 수동 재입장하는 경로를 추가한다. `MATCH_TRANSITION`에서 서버 승인, 각 피어 표시 및 해제 시각을 구분하고 카운트다운 종료 시각을 0초로 계산한다. 봉인과 복로 연출 중 경기 시계는 계속 흐른다.

1280×720, 1600×900, 1920×1080, 2560×1440 고정 렌더 타깃 캡처와 실제 Player 창 확인을 구분한다. `AUDIO_PLAY` 및 `AUDIO_COURSE`의 시각과 건수를 승인 기록 및 짧은 WASAPI 캡처와 비교한다. 공식 캡처는 푸시된 깨끗한 소스에서 같은 케이스를 사용하며 경기 장면에 필요한 캡처만 선택한다. 전체 경기, 전체 월드 회귀, 전체 E2E 및 2차 사람 플레이테스트는 보류한다.

### Result screen and same-room rematch

Build into a fresh direct child of `Builds/`. Run the focused fixture with separate immutable output for each attempt:

```powershell
./Tools/Playtest/Run-Relay.ps1 -Build Builds/V3Presentation07Review/V3Gameplay.exe -Case rematch -EvidenceRoot Docs/Development/Presentation/V3-PRES-07 -Run ("Run-" + (Get-Date -Format "yyyyMMdd-HHmmss")) -Screenshots -AudioTrace -Width 1600
```

The fixture uses two Windows D3D11 Relay Players. It stages the gem and players at an isolated station, then uses the production acquisition, Return and finish paths with the server's ownership, ground and dwell checks. The separate contest case exercises live combat and a dropped-gem pickup before the same finish gate. Bridge, castle, sewer and underground progress may be seeded for reset checks. Review the per-peer receipts, actual Player window size, and fixed render target sizes independently. Publish matching result, consent, lobby and start views only from the verified pushed source, with the room code hidden. The second human playtest, whole-course and final integration remain deferred.
## V3-PRES-08 settings and Escape

Build a separate Development Windows Player with `TWIN_EDGE_V3_BUILD=Builds/V3Presentation08Review`. Use unique output folders under ignored `Docs/Development/Presentation/V3-PRES-08/`, including a separate log for each launch. Leave the second human playtest Player and ZIP at their existing paths.

- For display and persistence, start a fresh windowed test profile with `-force-d3d11 -presentationSmoke host -presentationLocalSettings -presentationEvidence <run-path> -presentationScreenshots`. Launch again without a screen-mode override and replace the probe flag with `-presentationRestoreSettings`. Use a disposable Windows profile or preserve and restore the five test settings. The second run expects the confirmed values from the first run and tests reset through the real UI.
- For scoped Relay, run `./Tools/Playtest/Run-Relay.ps1 -Build Builds/V3Presentation08Review/V3Gameplay.exe -Case settings -Run <unique-id> -EvidenceRoot Docs/Development/Presentation/V3-PRES-08 -Screenshots -AudioTrace -Width 1600`. This uses two D3D11 Players for countdown gating, local menu input, peer movement, map visibility, leave confirmation and manual re-entry.
- Distinguish 1280×720, 1600×900, 1920×1080 and 2560×1440 fixed render targets from the actual Player window sizes. Check camera and interaction regressions with the affected cases only. Follow the existing WASAPI loopback procedure for representative Master output.
- Publish representative menu and modal captures and the official map set after verifying the pushed source. Keep full-match, full-world and full E2E validation deferred.

## V3-PRES-09 animation and VFX

Build with Unity 6000.3.27f1 using a unique direct child such as `TWIN_EDGE_V3_BUILD=Builds/V3Presentation09Review-<build-id>`. Run the scoped Windows cases with D3D11 and unique evidence IDs. Keep the current verified distribution available while the scoped checks run.

- Run `TwinEdge.Gameplay.Editor.GameplayFoundationSetup.Validate` in the Editor to check the saved controller, clip paths, AirPose and disabled root motion. Set `TWIN_EDGE_V3_FOUNDATION_EVIDENCE` to the unique run directory before opening Unity to isolate the generated validation record.

```powershell
./Tools/Playtest/Run-Relay.ps1 -Build Builds/V3Presentation09Review-<build-id>/V3Gameplay.exe -Case cameraControls -Run <unique-id> -EvidenceRoot Docs/Development/Presentation/V3-PRES-09 -Screenshots -AudioTrace -PolishTrace -Width 1600
```

- Use `cameraControls`, `poleRecovery` and `mountainExchange` for supported motion, jumps, arm alignment and the first supported role exchange on the saved plan. Use `bridge` for live installation and Return collapses, including the PRES-08 late landing regression. Use `river` or `riverRecovery` for shared and solo oars, water contact and damage. Use `castleWalk` for the castle devices, `transition` for the cavern seal, and `contest`, `returnInput`, `presentation`, `settings` and `rematch` for approval, cancellation and restore checks.
- `-PolishTrace` records motion transitions, per-hand world-distance to each grip before and after IK, and emitted and live particles. The before sample is the current controller pose before IK. The movement captures use a visible floor at the controls fixture. The settings case additionally checks 0/50/100%, active cleanup, the 160-particle cap and peer independence.
- Compare matching camera and replay phases when collecting frame timings, batches, allocations and active particles. Record the tested build hashes, graphics API, limitations and any metric unavailable on the capture machine.
- Use the official map procedure on clean pushed source. Inspect warmed D3D11 images and retain the latest relevant commit-qualified set. Use the same source for fixed render targets from scoped gameplay and record the source and build hashes. Use pose and event logs or short recordings alongside stills for motion evidence. Leave full-world, full-match, E2E and the second human playtest deferred.

## V3-PRES-FOLLOWUP pole and transition evidence

Use the saved mountain plan and the isolated transition cases on Windows D3D11 with Unity 6000.3.27f1. Record the Player hashes and use a new run ID for every pair under the optional ignored `Docs/Development/Presentation/V3-PRES-FOLLOWUP/` evidence root.

- Repeat `mountainExchange` at least three times on each measured build. With `-PolishTrace`, `POLE_GRIP` records evaluated Animator states, snapshot phase and revision, role, peer ownership, render offset and both hand-to-grip distances per frame. Split airborne, first landed frames, stationary grip, movement and the exchange by snapshot and frame. Report sample count, median, P95, maximum and consecutive frames above 0.05m. The disabled capsule's reported grounded flag is diagnostic only. Use the snapshot's phase and support for the attached landing.
- Use `-PoleGripFrames` on a separate `mountainExchange` run for close views and consecutive frames at landing and exchange. Keep the render cost of these synchronous captures outside the timing comparison.
- Run `transition` with `-Screenshots -AudioTrace`. Compare the server approval, `MATCH_TRANSITION` display and input messages, and `TRANSITION_CAPTURE` request, end-of-frame visibility and saved or missed messages by sequence on both peers. The driver checks the actual active banner before capturing the fixed layout, and the launcher checks each peer's capture files separately from the gameplay completion markers. Use `transitionRecovery` for re-entry and retain the independently generated evidence.
- Exercise local effect intensity at 0% and 100%, restore the prior setting, and record the capture frame and setting. Use the regular seal interaction and first pickup approvals in these cases. Document actual overlap when repeating a transition with a second active D3D11 pair. Full-world and full-match validation remain deferred.

## V3-PRES-10 presentation integration

Use a unique Development build and evidence run for each Windows D3D11 pair.

```powershell
./Tools/Playtest/Run-Relay.ps1 -Build Builds/V3Presentation10Review-<build-id>/V3Gameplay.exe -Case castleKeypad -Run <unique-id> -EvidenceRoot Docs/Development/Presentation/V3-PRES-10 -Width 1600 -Screenshots -AudioTrace -PresentationMetrics
```

- `castleKeypad` stages the initial position outside the castle, walks the existing route, solves all four puzzle stages and opens the keypad with E. It uses the real uGUI pointer and keyboard paths and the existing server submission. Check the wrong and accepted cue counts per peer, the basement passage and the Client's restored progress after rejoining. Capture the new keypad across the four fixed render sizes with the HUD's private number hidden. The Player window size is a separate input to the replay.
- Run the separate `presentation`, `settings`, `transition` and `rematch` cases for the session, controls, approved seal and pickup, result and fresh lobby boundaries. The transition and rematch cases stage positions or setup progress and use production approval for the reported shared seal, acquisition or finish. Keep that distinction in evidence.
- Use `-PresentationMetrics` in `presentation`, `castleKeypad` or `rematch` to sample their scoped views and record resource counts. Review the two processes separately and retain frame count, elapsed time, window, FPS cap, minimap preference and effect intensity. A Unity counter with no samples is `NOT_RUN`. Scope the results to the Development fixture and machine.
- Build the normal Player with `BuildPlaytestPlayer` into a separate smoke directory. Exercise its menu and check development drivers, F3 and Showcase boundaries independently of test playback. Keep the published second human playtest as the pre-Presentation build. Follow [official screenshots](#official-screenshots) for the post-push map set and the open, entered, rejected and dismissed keypad views.

## World and full-map rendering

Use the fixed mountain view at the beginning of the focused Presentation Relay case. Use a uniquely named Development build and ignored evidence directories under `Docs/Development/RenderingOptimization/V1/`. The historical QA audit lists the camera pose and conditions. Enable Frame Timing Stats and add instrumentation in an isolated checkout for profiling. Check the source commit, patch, executable and managed assembly hashes for each run.

- Reapply windowed 1600×900 after launch and check both the actual HWND and positive GPU timing and draw counter samples. Use 60fps Host, 30fps Client and VSync 0 for historical comparison. Measure the one-rendering-world condition separately and document any remaining rendering by a local Relay companion. Record actual client area when available and label fixed render targets separately.
- With phase, effect intensity and camera pose held constant, sample the closed map, minimap, overview, region sheet and world-mask-zero control. Use at least three 600-frame windows for the principal comparisons. Keep individual run samples, valid timing counts and CPU main, render and Present wait results. Draw calls and batches are distinct counters. Record unavailable pass or resource counters as `NOT_MEASURED`.
- Run the focused `presentation` case to exercise M, Esc, the partner and gem markers, the server clock, the active camera and Listener, window-sized backdrop capture, the Return transition and re-entry. Use `rematch` for results and same-room reset when those checks apply. Use the saved-scene captures for direct geometry and material review. Keep an actual window capture of the full map alongside any fixed-target captures.

## Runtime CPU, allocations, audio and resource lifetime

Use a separate Development checkout and give each Player build, run and profile capture its own ignored output directory. Record the source and instrumentation diff, executable and managed assembly hashes, Unity version, graphics backend, actual window size, frame cap and VSync. Record whether the companion peer also renders, the game phase, camera, map visibility, effect settings and warm-up for each segment. Keep Frame Timing Stats and temporary probes in the profiling checkout. Build the normal Player with the saved Player settings and verify that diagnostic entry points are absent.

Separate process startup, the first menu window and warm steady state. Start steady recording after the recorder setup frame has cleared. Use at least 600 settled frames for steady comparisons and repeat the primary segments under the same conditions. Record frame interval, Present wait and code-marker time separately. Keep allocation call-stack captures separate from timing runs and account for sampler and fixture overhead. Use the Audio Profiler module for mixer and streaming data if the Player capture reports them. Record playing voices separately from allocated AudioSource slots. Mark unavailable counters `NOT_MEASURED`. Verify the requested windows are visible. Reject samples that move to another screen or lose a peer mid-segment.

For lifetime checks, take snapshots after equivalent settling intervals before and after ten representative transitions. Include snapshots while the map, portrait or keypad is in use. Compare live objects, used memory and reserved memory separately. The existing `presentation`, `settings`, `castleKeypad` and `rematch` Relay cases provide scoped entry points for direct regression. Use fixture placement and approved state transitions to reach representative screens without replaying a full match.


## V3-PLAYTEST-03 · 3차 사람 플레이테스트 준비

테스터에게 [3차 플레이테스트 안내와 체크리스트](ThirdHumanPlaytest.md)가 포함된 같은 ZIP을 전달한다. 2차 테스트는 `2079709`의 별도 패키지를 사용한다. 각 회차의 소스와 패키지 식별자는 [검증 요약](ValidationSummary.md#v3-playtest-03--3차-사람-플레이테스트-준비)에 기록한다.

1. 실제 원격 `main`과 소스 커밋을 대조한다. 교체 배포본 검증이 끝날 때까지 현재 배포본과 이번 검사에 필요한 자료를 유지한다. Unity 6000.3.27f1의 `BuildPlaytestPlayer`를 `TWIN_EDGE_V3_BUILD=Builds/V3Playtest-03-YYYYMMDD-COMMIT`으로 실행한다. 패킹 로그에서 두 승인 씬과 산악 메시·재질을 확인한다.
2. 같은 일반 Player를 두 인스턴스로 실행한다. `-force-d3d11 -screen-fullscreen 0 -screen-width 1280 -screen-height 720` 및 서로 다른 `-logFile`을 사용한다. 실제 UI로 한글 메뉴와 닉네임 저장, Relay 생성·참여, 두 캐릭터와 준비, 시작과 카운트다운, 왕로 스폰·HUD·지도·이동·스태미나, 오디오, 설정·Esc 및 퇴장을 확인한다. 가능한 경우 참가자 수동 재입장을 확인한다. F3 입력과 Player 어셈블리의 개발 전용 코드 제외도 확인한다.
3. 실행 파일, 런타임 폴더, 빌더가 동봉한 폰트 라이선스와 오디오 출처·CC0 전문, 3차 안내 및 2차 피드백 참고 항목을 ZIP 루트에 넣는다. `*_DoNotShip`, 로그와 내부 자료는 제외한다. ZIP 멤버를 원본과 SHA-256으로 대조하고 파일 수, 바이트 수 및 ZIP SHA-256을 기록한다.
4. 일반 Player 스모크와 별도 PC 두 사람의 테스트를 독립적으로 기록한다. 전체 경기, 전체 월드 및 전체 E2E Relay는 최종 통합 범위다. 로컬 증거는 선택적으로 `Docs/Development/ThirdHumanPlaytest/V1/`에 보관한다.


## V3-AUDIO-SETTINGS

Build an isolated Windows Development Player to a direct staging child of `Builds/` and keep the verified candidate under `Builds/V3Development/`. Run `-force-d3d11 -twinAudioSettingsProbe` with WASAPI loopback on the default Windows playback endpoint. The probe plays a controlled tone through the existing mixer groups and records `AUDIO_SETTINGS_SIGNAL` windows at 100%, 50% and 0%. Compare digital output against the approved baseline attenuation and check that half Master composed with half Music produces one quarter of the full Music amplitude. The Unity probe reports mixer values, source playback and mute state, and Listener volume. Keep Unity and WASAPI results separate.

Run the existing `-presentationLocalSettings` and `-presentationRestoreSettings` checks in two processes sequentially. Preserve and restore local settings for these probes, including the five new volume keys. The settings and reset fixtures cover the real controls, display confirmation, restart persistence, and all six values. Inspect the three settings tabs with screenshots enabled at 1280×720, 1600×900, 1920×1080 and 2560×1440.

Run `Run-Relay.ps1 -Case settings -Screenshots -AudioTrace` for both menu contexts, Esc, local independence and manual re-entry. Run `-Case rematch -AudioTrace` with distinct nondefault volume values seeded before launch for same-room reconstruction. Full match, full-world and full E2E remain deferred. Follow the post-push official screenshot procedure for the map and affected tabs.

## V3-CAMERA-01

Build a fresh Development D3D11 Player and a separate normal Windows Player. Save source and build hashes under the ignored CameraSystem evidence directory. For the local settings fixture, seed the legacy sensitivity key before process startup and remove the new profile keys in the isolated test preferences. Preserve local settings around the run. Exercise `-presentationLocalSettings` and `-presentationRestoreSettings` sequentially. Confirm that a saved new value takes precedence if the legacy value changes between runs.

Use `Run-Relay.ps1 -Case settings -Screenshots -AudioTrace` for V, map and Escape ownership, both perspective settings, mixed local preferences and re-entry. Review the 720p, 900p, 1080p and fixed 1440p captures for both camera views and the three settings tabs. Check the rendered body with the owner looking forward, down and during mechanic poses. Cover camera-relative movement with `cameraControls`, pole landing and exchange with `mountainExchange`, and Return launch input with `returnInput`. Select the affected `bridgeGuard`, `riverRecovery`, `contest`, `castleKeypad` and `rematch` cases for the shared gameplay and lifecycle paths. Add `-FirstPerson host`, `client` or `both` to seed a perspective in a Development fixture. Use `-FirstPerson client` for the PvP victim check while preserving the Host's raised third-person carry assertion. Add `-PoleGripFrames` for the isolated airborne owner view. Use separate run IDs and apply the local retention policy after recording the results.

Use actual keyboard and mouse input in the normal Windows Player to confirm V, settings, UI ownership and Development exclusion. Compare representative CPU and GPU samples at matching player locations and note view-dependent draw differences. Record the verified push and post-push warmed map and runtime publication independently. Full-world, full-match and full E2E runs belong to final integration.


## V3-TRAP-02

Unity 6000.3.27f1에서 `-batchmode -nographics -quit -executeMethod TwinEdge.Levels.Editor.TrapCorridorReviewV3.ValidateSaved`로 저장 레이아웃과 캐릭터 캡슐을 검사한다. 타일 정규 방향 보행과 달리기, 기둥 주위 대각선 우회, 개별 지지 제거, 점프, 닫힌 마개의 차단과 임시 개방 통과를 검사한다. 저장 씬과 경기 진행 상태는 쓰지 않는다. 격리 체크아웃에서 `TrapCorridorGeneratorV3.GenerateAndSave`를 실행하고 타일 매핑 SHA-256과 레이아웃 검사를 대조한다.

작업 중 D3D11에서는 `-force-d3d11`과 `TwinEdge.Levels.Editor.TrapCorridorReviewV3.ReviewWithGraphics`를 사용한다. 1인칭 눈과 5m 3인칭 궤도는 에디터 카메라 참조 시점이다. 실제 V 입력, 리그 수명과 시점 전환의 Player 계약을 V3-CAMERA-01에서 확인했다. 에디터 `Camera.Render`의 CPU와 GC 표본은 Player 전체 프레임과 별도로 기록한다.

푸시 확인 뒤 [공식 지도 캡처](#official-screenshots)는 깨끗한 별도 체크아웃에서 실행한다. 같은 커밋으로 1800×1200의 워밍업된 D3D11 배치 에디터를 시작해 `TwinEdge.Levels.Editor.TrapCorridorScreenshotsV3.CapturePublished`를 실행한다. 결과는 `Screenshots/Development/TrapCorridor/<short-commit>/`에 `development_trap_corridor_*`로 저장된다. 검증된 최신 공식 지도를 게시하고 공유 결과에 출처를 기록한 뒤 대체된 캡처를 정리한다. 전체 세계, 경기, E2E Relay는 최종 통합에서 다룬다.

## V3-TRAP-03

Unity 6000.3.27f1에서 `-batchmode -nographics -quit -executeMethod TwinEdge.Levels.Editor.TrapCorridorMechanicsReview.ValidateSaved`를 실행한다. 실제 저장 씬과 V3NetworkPlayer 캡슐로 공격 시각, 스윕, 지지 제거와 복원 및 풀 상한을 검사한다. 저장된 ±X 앵커 40개와 별도의 Z 방향 벽 픽스처를 사용한다. 씬을 저장하지 않는다.

PowerShell에서 `$env:TWIN_EDGE_V3_BUILD = 'Builds/V3Development-TRAP03-<run>'`을 지정해 `TwinEdge.Levels.Editor.TrapCorridorMechanicsReview.BuildFocusedPeer`를 실행한다. 같은 빌드의 `Tools/Playtest/Run-Relay.ps1 -Case corridorMechanics -FirstPerson client -Screenshots -AudioTrace -EvidenceRoot Docs/Development/TrapCorridorRenewal/V1/Mechanics`에 `-Build`와 고유 `-Run`을 전달한다. 실제 입장 후 V3 입력으로 점프하고 서버가 원격 캡슐과 화살을 검증하며 승인 충격을 원격 owner에게 전달한다. 시점과 연출 강도는 이 개발 시험에서만 로컬 메모리로 변경한다. 시험 폴더로 발동 시각과 바닥 복원 사건을 전달한다. 생산 스냅샷 검증은 V3-TRAP-04에서 진행한다.

D3D11 작업 검토는 Unity `-batchmode -force-d3d11 -quit -executeMethod TwinEdge.Levels.Editor.TrapCorridorMechanicsScreenshots.CaptureReview`를 사용한다. 푸시 뒤 실제 main과 동일한 깨끗한 체크아웃에서 [공식 지도 캡처](#official-screenshots)를 실행하고, 같은 그래픽 모드에서 `TrapCorridorMechanicsScreenshots.CapturePublished`로 개발 검증용 1800×1200 세트를 만든다. 1인칭과 3인칭은 해당 소스 Development Player에서 고정 렌더 타깃으로 캡처한다. 공식 개발 검증 이미지에 commit과 출처를 표기하고 최신 세트를 확인한 뒤 대체된 이미지를 정리한다.

## V3-TRAP-04

- Run Unity 6000.3.27f1 with `-batchmode -nographics -quit -executeMethod TwinEdge.Levels.Editor.TrapCorridorSchedulingReview.ValidateSaved`. Use a unique `Scheduling/seed-<id>` log. The accelerated run samples 20 seeds over 30 minutes each, then checks the lifecycle and capsule safety using the saved layout.
- Use the [V3-TRAP-03](#v3-trap-03) `BuildFocusedPeer` entry point with a unique Development build output. Run `Tools/Playtest/Run-Relay.ps1 -Case corridorScheduling -Build <exe> -Run <id> -EvidenceRoot Docs/Development/TrapCorridorRenewal/V1/Scheduling -FirstPerson client -NetworkProfile A -Screenshots`. Repeat with separate C/D run IDs. The case stages starting stations and future sewer approvals in isolation. The Castle door and bridge checkpoint tests drive owner input through the existing boundaries.
- Run `TwinEdge.Gameplay.Editor.GameplayFoundationSetup.BuildPlaytestPlayer` with a separate build output. Check that the Player assembly excludes `V3GameplaySmoke`, `RelayNetworkProbe` and the corresponding flags. Start D3D11 with those flags and check that the menu launches without creating fixture or impairment evidence. Keep the whole match, world and E2E Relay for final integration.

## V3-TRAP-05

- Run `TwinEdge.Levels.Editor.TrapCorridorMechanicsReview.ValidateDamage` in Unity 6000.3.27f1 batch mode. It checks absolute strike deadlines independently of the saved-scene attack, support and capsule checks.
- Build a uniquely named Windows Development Player via `BuildFocusedPeer` in [V3-TRAP-03](#v3-trap-03). Run `Tools/Playtest/Run-Relay.ps1 -Case corridorDamage -Build <exe> -Run <id> -EvidenceRoot Docs/Development/TrapCorridorRenewal/V1/Damage -NetworkProfile A -FirstPerson client`. Repeat for C (100 ms / 30 ms / 1%) and D (150 ms / 50 ms / 3%) with different run IDs. C and D apply impairment to both peers' transmit paths.
- The case stages initial stations and deterministic activations in the sealed hall. Physical contact, approval, ordinary input, gem acquisition, owner placement and support changes run through the gameplay paths. Compare `TRAP05 DAMAGE` with per-peer warning and owner events, support changes and simulator readback. Keep failures available while diagnosing them, then record the result and apply the local retention policy. Follow the affected normal-mode regression paths separately.
- Profile A also runs the saved entrance boundary, overlapping floor attacks, same-match rejoin, server pool boundaries and input-driven competition cases. For regressions, use `corridorScheduling` for lifecycle, `contest` for ordinary PvP and stamina, `castleUnderground` for the current Castle Return two-hit rule and sewer, `cavernHazards` for underground hazards, and `rematch` for the existing result and restart flow.

## V3-TRAP-06

- In Unity 6000.3.27f1 run `-batchmode -nographics -quit -executeMethod TwinEdge.Levels.Editor.SewerReviewV3.ValidateSaved`. The check uses the saved V3NetworkPlayer capsule and temporarily operates the saved gate objects. Run `SewerGeneratorV3.GenerateAndSave` on isolated source to check regeneration and repeat the capsule validation there.
- Build a unique direct child of Builds with the existing `TrapCorridorMechanicsReview.BuildFocusedPeer` method. Use `Tools/Playtest/Run-Relay.ps1 -Case corridorSewer -NetworkProfile A -FirstPerson client -AudioTrace -Screenshots` with the executable, a unique run ID and ignored `Docs/Development/TrapCorridorRenewal/V1/Sewer/` evidence root. This case stages completed outbound glyph records and an available altar. It uses the normal first pickup, Castle door crossing, E input, gate approval and owner route movement. After verifying the first epoch and the two-sewer pause, the fixture holds new automatic trap admissions for the real mixed crossings, rejoin and bridge approvals. Measure active hazard evasion separately.
- Use `SewerReviewV3.CaptureReview` under D3D11 for worktree review. After push, use the official map procedure and `SewerReviewV3.CapturePublished` on the same verified clean source. Supplement the geometry capture with actual owner views from the matching Development Player. Record commit, hardware, coverage and hashes. Keep the development label and retain the latest relevant sets.

## V3-TRAP-07

- Run `TrapCorridorReviewV3.ValidateSaved`, `SewerReviewV3.ValidateSaved` and `TrapCorridorSchedulingReview.ValidateSaved` on the candidate. Build a unique Windows Development Player with `GameplayFoundationSetup.BuildPlayer`. Run `castleUnderground` on A to exercise ordinary inputs from the Castle gate through the existing puzzle, cavern and both new Return paths.
- For a focused rerun use `-CastleReturnStations` with `castleUnderground`. This stages an available altar and completed outbound glyph records, uses an approved first pickup, and places each owner north of the actual basement threshold. From there the replay uses actual player movement, recorded glyph inputs and ordinary trap scheduling through both paths. A separate bridge setup follows the physical upstream dock link. Use `-CastleBothHall` to route both slots through the hall.
- For comparisons, use separate runs of `corridorScheduling` and `corridorDamage` on the same D3D11 window size with A/C/D. Keep isolated probes separate from candidate movement results. Capture screenshots in separate runs from timing and performance. Use the official capture procedure after the production gates pass and the candidate matches live main.

### Castle Return boundary

Run `TrapCorridorReviewV3.ValidateSaved` for the east yard wall and the saved portal paths. For live movement and both cameras, use `castleUnderground -CastleReturnStations -NetworkProfile A -FirstPerson client -Screenshots` with the candidate Development Player. The focused replay checks the former Return barrier, walk, sprint, jumps, both cameras, a charged throw, an injected approved shock and the locked sewer. It then follows the hall and the solved sewer through the common merge. The throw uses fixture placement inside the passage and the shock uses the production motion handler without a nearby trap.

## V3-DEVTOOLS-03

Build fresh normal and Developer Windows x64 Players from the same source with `GameplayFoundationSetup.BuildPlaytestPlayer` and `GameplayFoundationSetup.BuildPlayer`. Use separate ignored `Builds/` outputs and preserve the verified Playtest 04 R1 and Developer distributions. Record the EXE and managed assembly hashes and compare production NGO registration order, serialized fields and shared server RPCs. Verify Developer UI and Drivers are excluded from the ordinary Player. Keep evidence in ignored `Docs/Development/DeveloperTools/V3/`.

Shell-open both EXEs without arguments. Use separate actual D3D11 Windows Players for each ordered normal/Developer Host and Client combination over secure Relay. Verify lobby, Ready and Start. Use the ordinary Host's normal UI for default denial, explicit grant, revocation and re-entry. Compare the Developer Client's result to the ordinary peer's replicated position, life and game state. Confirm ordinary F3/F4 absence and existing Escape, graphics, audio and camera settings. Check the previous protocol against a current Host using the archived Player as built.

Run `Run-Relay.ps1 -Case developerTools -Build <Developer.exe> -Run <unique-id> -EvidenceRoot Docs/Development/DeveloperTools/V3` for correlated replies, all teleport targets, both Developer roles, staged seal and actual pickup, trap timing and density, disconnect and rematch. Tag these sessions as developer tests in the evidence. Full-world, full-match and final distribution remain deferred.

## V3-DEVTOOLS-01

Unity 6000.3.27f1에서 BuildPlayer로 `Builds/V3Developer-<date>-<source>/`에 Development Player를, BuildPlaytestPlayer로 별도 검증 폴더에 일반 Player를 빌드합니다. 두 빌드의 어셈블리 해시와 검증 입력을 기록합니다. 기존 Playtest 04 Player와 ZIP을 보존합니다. Development Player는 명시적인 로컬 유지 예외입니다.

```powershell
.\Tools\Playtest\Run-Relay.ps1 -Build 'Builds/V3Developer-<date>-<source>/V3Gameplay.exe' -Case developerTools -Run <unique-id> -Width 1600 -PresentationMetrics -EvidenceRoot Docs/Development/DeveloperTools/V1
```

대표 화면이 필요하면 `-Screenshots`를 추가해 별도 실행합니다. 같은 장면에서 도구 꺼짐, F4, F3, 기록의 표본과 리소스 수를 비교합니다. 방 정보는 무시 경로에서만 관리합니다. 이 절의 전체 관리 코드 제외는 DEVTOOLS-01 당시 계약입니다. 현재 계약은 [V3-DEVTOOLS-03](#v3-devtools-03)을 따릅니다. 강제 배치와 스케줄러 조작은 개발 시험 입력입니다. 전체 월드, 전체 경기와 전체 E2E Relay는 최종 통합 범위입니다.

[개발자 도구의 권한과 지표](../Architecture/DeveloperTools.md)

## V3-PERF-CLIENT-01

Client 프레임 드랍 재현은 D3D11 secure Relay의 왕로 산기슭에서 시작한다. 양쪽 빌드·Graphics API·품질·해상도·FOV·카메라 위치와 방향·연출·FPS 제한을 대조한다. 두 Player를 화면에 일부라도 노출시키고 Host 전경, Client 전경, 다른 창 전경을 비교한다. 실제 Win32 전경을 기록하고 실행 순서와 창 위치를 교차한다. 정지 프리셋 결과와 사람 플레이 입력 결과를 구분한다.

동반 피어의 렌더링을 격리할 때 연결과 시뮬레이션을 유지한다. Camera와 Canvas 억제 후 실제 SRP 카메라 콜백, 남은 UI 제출과 Draw Calls를 확인한다. 카메라가 다시 활성화되는 프레임이 없는지 검증한다. 각 조건에서 8초 예열 후 같은 시간대의 30초 이상을 기록하고, 핵심 조건은 세 번 반복한다. 성능 표본에 동기식 스크린샷과 Deep Profile을 섞지 않는다.

FPS·P50/P95/P99·1% low·지연 프레임 비율과 함께 Unity FrameTiming의 유효 GPU 표본, Present/프레임 제한 마커와 실제 Windows 3D 엔진 사용률을 기록한다. 느린 피어가 역할을 따라가는지, 포커스를 따라가는지 먼저 확인한다. 개발 도구 비교는 동일 조건에서 꺼짐·F4·F3·기록을 별도로 측정한다. 일반 Player 비교는 생산 런타임이 변경될 때 별도 `BuildOptions.None` Player에서 수행한다. [측정 결과와 한계](ValidationSummary.md#v3-perf-client-01)

## V3-GRAPHICS-01

Unity 6000.3.27f1로 일반·Development Player를 각각 별도 `Builds/` 하위 경로에 빌드한다. 4차 배포 Player와 ZIP을 보존한다. 일반 Player에서 실제 입력으로 방 생성, 참여, 준비, 시작과 그래픽 메뉴, V, 지도를 확인한다. F3/F4 개발 기능은 일반 Player에서 열리지 않아야 한다. 그래픽 키가 없는 기존 계정의 기본값, 저장 후 재실행, 복원 모달과 기존 키 보존을 확인한다. 같은 Windows 계정의 피어는 레지스트리 값을 공유하므로 시험 전후 기존 환경설정을 보존한다.

Development 비교의 기본 명령은 `Run-Relay.ps1 -Case settings -Build <Developer.exe> -Run <unique-id> -Width 1920 -GraphicsComparison <mode> -EvidenceRoot Docs/Development/GraphicsSettings/V1`이다.

- `shared`와 `isolated`는 산기슭의 같은 출력·카메라·FOV에서 세 품질 × 세 반복을 기록한다. 두 창을 일부 노출하고 선택한 피어 또는 같은 외부 창을 Win32 전경에 유지한다. 8초 예열 후 30초를 측정하며 Win32 포커스와 CSV의 Unity 포커스, 카메라 콜백, URP 값 및 상한을 대조한다. `isolated`는 Host의 카메라와 Canvas 제출을 끄고 Relay 세션을 유지한다. 유효하지 않은 GPU나 프로파일러 수치에는 `NOT_MEASURED`를 사용한다.
- `views`는 그래픽 탭의 1280×720, 1600×900, 1920×1080, 2560×1440 레이아웃을 검사한다. 저장된 산기슭, 산악, 성채, 회랑, 하수도에 테스트 배치한 뒤 두 시점에서 품질별로 확인한다. 회랑 위험 장면은 고정 시각과 동일한 발동 상태를 사용한다. 낮음의 지도 열기와 카메라 복원은 실제 M 입력으로 확인한다.
- `regression`은 두 피어의 기존 사운드, 카메라 및 연출 검사와 함께 그래픽 값의 독립성 및 재입장을 확인한다. 같은 방 재경기는 별도의 `rematch` 집중 케이스로 확인한다. 전체 월드, 전체 경기, 전체 E2E Relay는 최종 통합에서만 실행한다.

공식 이미지는 [공식 캡처](#official-screenshots)의 소스 확인을 거쳐 그래픽 탭과 관련 품질 비교 장면을 푸시한 소스에서 게시한다. 메뉴와 플레이 영상에는 방 정보를 포함하지 않는다. [설정 계약](../Architecture/GraphicsSettings.md)

## V3-PERF-WORLD-01

Verify the retained Developer Player source label, executable SHA-256 and assembly SHA-256. Run the documented `settings` shared and isolated cases at 1920x1080. Keep the same external Win32 window in the foreground and parts of both Player windows exposed. Record the observed screen, callback camera pose and camera count. The isolated Host must report zero SRP camera callbacks. Run builds, Editor captures and other Players separately. Keep interrupted foreground samples as diagnostic evidence.

Record Player GPU markers, Editor Frame Debugger submissions and whole-frame Player FrameTiming separately. Test one quality input per development-only trial, then restore the approved renderer. Compare High and Low under matching views and workloads. Check colliders and visual hazards for a retained change, and capture images outside timing windows. [Measurements and limits](ValidationSummary.md#v3-perf-world-01)


## V3-TRAP-LIFECYCLE-01

Use two separate Windows D3D11 Development Players. Start the live corridor schedule with the actual Castle door crossing. Observe warning, active trap, flying arrow and open floor support before quitting the application directly. Treat the normal room leave and direct app quit as separate paths. Check the remaining peer's disconnect, pool ownership evidence and both shutdown logs after the pass markers. A late exception fails the run even with a zero exit code.

Use `corridorScheduling` Profile A for rejoin, snapshot restoration, rematch and old packet rejection. Use `corridorDamage` Profile A for damage, gem, floor restoration and normal room exit. Build a separate `BuildOptions.None` Windows Player to check startup, development symbol exclusion and shutdown without replacing Playtest 04.

## V3-PERF-SSAO-01

For a temporary Unity 6000.3.27f1 Development build, derive the renderer and pipeline assets so shader stripping includes the tested URP 17.3.0 feature variants. Restore project quality settings and keep those derived assets out of production. Warm each fixed 1920x1080 foothill run for eight seconds with the same Win32 foreground owner and zero Host render callbacks. Use a short screen and run three interleaved 30-second repeats for a shortlisted input. Record actual SRP camera callbacks, Unity focus alongside HWND/PID, GPU markers and submission counts. Keep screenshot capture outside timing windows. [Results and limits](ValidationSummary.md#v3-perf-ssao-01)

## V3-GRAPHICS-02

Build an ordinary Windows x64 Player with `BuildPlaytestPlayer` (`BuildOptions.None`) and a separate Developer Player with `BuildPlayer`. Preserve Playtest 04 and its ZIP. On memory-constrained machines, use a single Unity job worker and run the Editor builds and D3D11 sessions serially. Preserve the local preference values around the tests.

Use the ordinary Player to verify the graphics row, persistence, all-settings reset and the Development boundary. Seed v1 snapshots with each SSAO Boolean and a custom scale, shadow tuple, FPS limit, VSync and FPS badge. Verify the v2 values the next time graphics settings are saved. Check defaults with the key absent.

Use `Run-Relay.ps1 -Case settings` and `-GraphicsComparison regression` for the preset cycle, settings, map, peer independence and re-entry. Use `-Case rematch` for the scoped rematch. `-GraphicsComparison ssaotiming -Width 1920` compares High, Low and High at the fixed foothill pose with Host rendering isolated. Confirm the same native foreground owner, 1080p output, matching camera pose and unchanged scale and shadows. `-GraphicsComparison ssaoviews` compares Off, Low and High at fixed views and staged trap times. Inspect the actual screenshots and keep only the relevant commit-qualified graphics UI and SSAO comparisons in the post-push set. [Official capture](#official-screenshots)

## V3-COOP-ROLE-01

Build a unique Windows Development Player with `GameplayFoundationSetup.BuildPlayer` and use visible D3D11 Relay with separate run IDs. Start both `castleKeypad` assignments at the castle gate. Use `-CastleSwapRoles` for Host B and Client A and `-CastleRoleChecks` to sample a same-update tie and then walk into the same room, change rooms, and attempt a wrong-room input at the physical pad after the lock. With `-AudioTrace -Screenshots`, verify private clues, collection, keypad input, both checkpoint respawns and re-entry with a new ClientId. The tie samples two actual PlayerObjects in one server update. Regular room selection, four stages, codes and basement passage use normal inputs and server approvals.

Run swapped `castleReconnect` for in-progress re-entry and swapped `castleUnderground` from the castle gate for the existing underground participant lanes, real seal and Return transition, commissioned hall and all twelve recorded sewer inputs. Run `rematch` for two resets and room re-selection and `developerTools` for the approved Developer fixtures. Full match, full E2E and whole-world regression stay in final integration.

## V3-COOP-ROLE-02

Use the Windows Development Player with D3D11 secure Relay. Exercise all four combinations of `-CastleSwapRoles` and `-UndergroundSwapRoles`. Use `castleUnderground` from the Castle gate for representative end-to-end section runs, including the physical connections to the Return corridor and sewer. Use `cavernRoles` for additional combinations. That case places players inside their chosen saved Castle rooms to obtain real role admission before staging Castle completion and moving to the common cavern start. Both cases exercise all eight timed jumps, role-specific seal pads, the first E pickup and the permanent Return supports through production inputs.

Add `-UndergroundRoleChecks` to cover same-lane contention, exchange before the first activation, wrong-lane RPC rejection after lock, timed support expiry, a missed jump and a new ClientId at an approved intermediate landing. Use `-Case cavernReconnect -UndergroundSwapRoles` for seal cancellation and Return recovery across disconnect. That case stages Castle completion and underground entry positions before invoking the ordinary cavern inputs. Use `cavernHazards`, `developerTools` and `rematch` for the existing fixtures and record their coverage separately.
