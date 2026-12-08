# Twin Edge 시네마틱 촬영 설계

V3-TRAILER-CINEMATIC-01의 소스 기준은 `14f9346d1cc09a5106373b3caf49a1caf4d4d450`이다. 카메라 및 배우 지시는 [스토리보드](CinematicStoryboard.md), 첫 구현 범위와 인수는 [콘셉트 테스트](CinematicConceptTestPlan.md)를 따른다.

## 제작 방법

| 출처 유형 | 배치 | 비용과 화면 품질 | 근거와 제한 |
| --- | --- | --- | --- |
| `offline_staged` | 산악·두 인물·제단 인서트·타이틀 | 낮음~중간. 1080p 프레임별, 조명과 타이밍 조정 자유 | 기존 Editor 렌더 재사용. Actor와 정적 소품을 배치한 연출. NPC, 새 능력, 실제 승인 이벤트 생성 금지. |
| `live_observation` | 막대·목재·뗏목·지하 점프·함정·PvP·붕괴·R 발사 | 중간. 가동하는 두 피어, 카메라 리허설과 재테이크 비용. 동작·그립·경고는 그대로 보존 | Relay 정상 입력과 승인. 900p부터 단일 고해상도 제출. 카메라 밖 인물과 화면 시계부터 확인. |
| `recorded_replay` | 독립 라이브 화면이 불가능한 단일 짧은 구간의 조건부 대안 | 높음. 렌더 품질·테이크 반복에 유리하나 자세와 기믹 재현 비용 | 기록된 상태를 렌더링. 이벤트의 승인과 재연 영상은 영수증에 각각 표기. 콘셉트 기본 일정에는 구현 없음. |
| `existing_gameplay` | 픽업·함정·소유권과 결승 확인용 정상 플레이 시점 | 낮음. 검증된 대부분의 900p 소스를 바로 사용. 구도·UI가 원본에 고정 | 승인 프레임·PTS와 실제 PCM을 재사용. 900p→1080p는 동일 비율 스케일. 신규 정상 플레이 시점은 같은 방식으로 별도 `live_gameplay` 표기. |

## 실제 프로젝트 및 도구

- [Editor 버전](../../ProjectSettings/ProjectVersion.txt)과 설치 경로에서 6000.3.27f1을 확인했다. [패키지 잠금](../../Packages/packages-lock.json) 및 로컬 캐시에서 URP 17.3.0, Timeline 1.8.13 확인. Cinemachine/Recorder는 manifest·lock·캐시에 없다. [PC_Renderer](../../Assets/Settings/PC_Renderer.asset)의 후처리 리소스와 [Volume 프로필](../../Assets/Settings/DefaultVolumeProfile.asset)의 Bloom·DepthOfField 및 URP 로컬 코드를 확인했다. 실제 촬영 카메라의 후처리와 깊이 동작은 02의 D3D11 A/B 프레임에서 확인한다.
- [V3Gameplay](../../Assets/Game/Gameplay/Scenes/V3Gameplay.unity)와 [LevelBlockoutV3](../../Assets/Game/Level/Scenes/LevelBlockoutV3.unity)를 읽는다. 기존 [TrailerCaptureDirector](../../Assets/Game/Marketing/Editor/TrailerCaptureDirector.cs)처럼 Gameplay의 직렬화 참조를 먼저 읽고 저장 월드를 Edit 모드로 연다. [TrailerFrameCapture](../../Assets/Game/Marketing/Editor/TrailerFrameCapture.cs)의 Camera.Render/ReadPixels, 해제, sRGB PNG 및 기존 검증/인코딩을 재사용한다. 02에서 새 manifest adapter와 샷 전략을 분리한다. 기존 SH 설정·CLI·영수증과 배포 플레이어는 보존한다.
- 편집상 연속 프레임의 시간은 `frameIndex / sourceFps`다. 준비 프레임 이후 Actor와 Camera를 같은 시간으로 먼저 평가하고, Physics.SyncTransforms, 가림·발 지지 검사, Render, ReadPixels·프레임 영수증 순으로 직렬 실행한다. 기존 Edit 렌더는 실시간 셰이더 시간에 의존한다. 재현이 필요한 움직이는 FX는 수동 프레임 샘플링 가능 여부를 확인하고, 불가하면 정적 배경 또는 관찰 소스로 대체한다.
- 카메라 기본 데이터는 앵커 ID와 상대 Pose 키 [시작, 중간, 끝], 세로 FOV, look/focus 대상, easing, near/far, 허용 측면, 장애물 검사다. 02는 고정, 단일 돌리/크레인 보간, 짧은 호 및 두 피사체 중점 추적으로 충분하다. 게임 카메라 흔들림은 승인 원본에 있는 경우 유지한다. 후속 본편에서 측면·수면·발사 추적과 제한된 피사체 전환을 추가 검토한다. 전체 spline, free camera UX, shake 시스템은 02의 필요 조건에서 제외한다.
- Timeline은 본편에서 반복 편집하는 키프레임 저작의 선택지다. 02는 코드 키 평가로 샷과 Pose 영수증을 동일 입력에서 유지한다. Cinemachine은 추적 저작 편의에 유리하나 입력 카메라 분리·렌더 검사와 포즈 기록은 별도 작업이다. Recorder는 오프라인 내보내기가 편해지지만 지원 버전·패키지 잠금·가져오기 비용을 추가한다. 추가 패키지를 검토하게 되면 격리 작업본에서 lock 차이·메모리와 일반/Developer 빌드 제외를 먼저 확인한다.

## Actor Director

[V3NetworkPlayer](../../Assets/Game/Gameplay/Prefabs/V3NetworkPlayer.prefab)의 VisualRoot는 `CHAR_PLAYER_BASE_01` Generic 리그, 생산 `GameplayCharacter.controller`, Cape 메시와 기존 팔레트를 참조한다. P02/P04에서 시각 루트만 임시 복제하고 Animator 자동 재생, 런타임 게임·네트워크 컴포넌트를 실행하지 않은 상태로 기존 클립을 샘플링한다. 망토 색·좌우 배역은 원본에서 확인해 단일 인물 매핑표로 유지한다. P02 최초 후보는 SH02에서 쓴 0·3이다.

| 실제 바인딩 | 연출 |
| --- | --- |
| `Idle`, `Walk`, `Run` | Idle 고정 발과 비동기 샘플 위상으로 두 명을 살린다. Walk는 이동 루트 곡선이 없고 생산 Animator는 root motion을 끈다. 기존 SH02는 경사에서 강제 걷기를 버리고 Idle을 채택했다. 발 이동 클로즈업은 라이브 이동을 우선 사용한다. |
| `Jump` | `AirPose`로 이륙 .18, 공중 .43, 낙하 .62, 착지 .82, 발사 착지 .89를 표시한다. 별도 착지 Clip 없이 실제 지지 접촉 및 같은 Jump 포즈로 컷을 잡는다. |
| `Walk_Carry`, `Run_Carry` | 실제 목재 이동 상태. [Grips](../../Assets/Game/Gameplay/Runtime/GameplayCharacter.Grips.cs)의 원본 손 목표를 보존한다. 막대는 Idle/CarryWalk 및 공중 Jump와 endpoint 기반 손 보정, 뗏목은 Idle 기반 Seat Pose와 Oar Grip이다. |
| PvP 공격·잡기·던지기 | [Contest](../../Assets/Game/Gameplay/Runtime/GameplayCharacter.Contest.cs)의 승인 시각과 런타임 자세를 관찰한다. 생산 Controller에 이름이 대응하는 별도 클립은 없다. |
| `PickUp` | 실제 FBX sub-clip이 Controller에 바인딩된다. [Motion](../../Assets/Game/Gameplay/Runtime/GameplayCharacter.Motion.cs)은 보석 표시 및 Idle/속도 조건에서만 .68초 창을 만들며 배속 1.85로 재생한다. 실테이크에서 표시 유무를 판정한다. 면전에서 연출용 표정·집기 제스처를 추가하지 않는다. |

시작 마크 각각에 캐릭터 캡슐 여유와 양 발 접지 면을 Raycast해 높이를 정하고, 의도한 방향은 능선/제단 또는 상대 몸통 목표를 쓰며 고정 Pose의 yaw로 결정한다. P02와 P04는 월드 병진 0m다. 다른 쇼트에서 오프라인 이동을 검토할 때는 평탄 구간과 지지 Collider를 따라 발 접촉 프레임을 먼저 측정하고, 접촉 구간의 월드 발 위치를 연속으로 비교해 보폭에 병진 속도를 맞춘다. 생산 로직의 Walk/Run 속도 분기(0.15/4 m/s)는 상태 선택 기준이다. 실제 보폭은 샘플로 측정한다. 미끄러짐이나 경사에서 발 뜸이 읽히면 라이브 이동이나 고정 Idle+카메라 이동으로 대체한다. 두 인물·도구가 닿는 사건은 같은 승인 테이크를 쓰고 각각 타이밍을 옮겨 가짜 접점을 만들지 않는다.

## 라이브 관찰 카메라의 경계

1. 첫 02 구현은 `UNITY_EDITOR || DEVELOPMENT_BUILD`와 촬영 전용 실행 인자 양쪽에서 열리는 격리 캡처 후보 하나에 둔다. 일반 빌드와 출시 Developer 버전은 동일 파일과 네트워크 설정을 유지한다. 별도 관전 피어, RPC, 입력 합성, NetworkVariable 변경 없이 한 실제 참가 피어의 렌더 표시만 바꾼다.
2. [PlayerMovement](../../Assets/_Project/Scripts/Player/PlayerMovement.cs)의 소유자 카메라 Transform과 `Camera.main` fallback을 그대로 보존한다. 관찰 카메라는 Untagged Base, 입력·AudioListener·UI 스택 없음. 정상 3인칭으로 시작한 뒤 생산 카메라가 원래 yaw/기준 방향, 조작, AudioListener를 갱신하게 둔다. 생산 카메라는 세션 중 작은 별도 RT를 대상으로 하여 태그와 활성 상태를 보존하고 관찰 카메라만 창으로 900p를 제출하는 방식이 첫 시험이다. ScreenSpaceOverlay Canvas는 카메라의 culling mask로 숨겨지지 않는다. GameplayPresentation의 미니맵·가명·스태미나·상시 안내는 촬영 전용 표시 핸들로만 숨기고, EventSystem과 입력 캡처·상호작용 상태는 바꾸지 않는다. Development 워터마크는 별도 창 촬영 시 실제 포함 여부를 프리뷰로 확인한다. RT 전환으로 입력/로컬 캐릭터/카메라 효과가 달라지면 현 후보는 채택 대기다. 승인된 플레이 원본으로 렌더 비용을 추정할 수 있으나 관찰 합격에는 실제 새 쇼트가 필요하다.
3. 같은 Retake에서 대조 A(생산 화면)와 B(관찰 화면)의 입력 방향·R 조준 기준·잡기/카메라 전환·서버 revision/phase·AudioListener 수를 확인한다. P03은 막대 진행·착지와 두 피어 승인만 집중 확인한다. 촬영 카메라 Pose는 로컬 보간이 끝난 프레임의 두 시각 루트를 기준으로 계산한다. 물리에 참여하거나 입력 방향을 제공하지 않는다. 관찰 테이크의 실제 화면과 로그에서 소유자 누락, 그립 변위, 경고 가시성, 노출·QPC gap을 확인한다.
4. 실시간은 기존 [Gameplay Capture](TrailerGameplayCapture.md)의 1600×900 100% SSAO Off/30fps, 동반 640×360 Low 기반 Custom 50% SSAO Off/30fps·음소거로 시작한다. BitBlt/GDI+AMF와 WASAPI를 재사용한다. 900p의 새 관찰 비용이 크면 효과부터 빼고 720p 30fps 대조 후 화질 Gate를 적용한다. 관찰 카메라만 이동하더라도 게임 시계와 NGO는 실시간을 유지한다. 기록 종료/오류/씬 로드/연결 종료에서 카메라 타깃, Canvas, 임시 품질·Volume을 복구한다.

## 최소 재연 계약

02 기본은 새 Replay 0건이다. 관찰에 실패해 승인 원본으로 독립 구도를 확보할 수 없을 때만 사용자가 허용한 후속 시험으로 P03 막대 1테이크를 후보로 한다. 시각 샘플을 표시가 끝난 프레임마다 원래 시각과 함께 기록한다. 파일 헤더에 source/build, 씬·프리팹/리그 매핑, 앵커, 그래픽, 참가 슬롯을 담고, 각 샘플에 두 actor와 VisualRoot Transform, 애니메이션 state·normalizedTime·blend·AirPose, 손 및 상체 필요 관절의 로컬 자세, 망토 상태, 양끝 좌표·막대 Transform·phase·grip·pivot/orbit·revision·지지면을 담는다. 승인 전후에 NGO server time/tick 및 revision, 로컬 QPC, source frame/PTS/PCM 기준 샘플을 별도 기록한다.

제단으로 확장한다면 실제 gem 위치·가시성·owner·revision 및 seal과 Return 상태, 승인 사건 직전과 직후의 포즈/효과까지 필요하다. 함정은 hazard 위상·활성 표식·충돌 프레임, 뗏목은 seat/oar, PvP는 그립·피격·드롭 상태까지 기록되어야 한다. 30fps 렌더 시 Transform은 같은 구간의 인접 관측 사이에서만 보간하고 승인, 접지, 경고·소유권 상태는 이벤트 경계에서 계단 갱신한다. 원래 물리·NGO를 다시 실행하지 않는다. 클록이 빠지거나 접점/이펙트/경고의 원본 투영과 재생이 다르면 해당 재연은 폐기한다. 시각 상태 누락을 추측해 메우지 않는다.

## 임시 조명, 합성 및 복구

- P01·P02는 원래 하늘과 지형을 키로 쓴다. P01에 전경·골·능선 분리가 부족할 때만 임시 대기감/노출을 비교한다. P02에 맞는 얇은 역광 한 개로 망토를 분리하고, 바위 반사처럼 약한 얼굴 Fill은 헬멧이 검게 묻힐 때만 쓴다.
- P04는 기존 제단/보석 재질과 약한 국소 측면광으로 바닥 면과 헬멧 가장자리를 구분한다. 초점은 보석에서 두 인물 중점으로 한 번만 이동한다. 02에서 Gaussian DOF와 DOF Off를 비교하며 피사체가 흐려지면 Off, Bloom은 HDR 중간 타깃과 노출·번짐을 통과한 경우만 쓴다. 성채는 문 양쪽 벽을 어둡게 남겨 입구 실루엣을 살리고, 회랑은 기존 화염 색과 바닥 전조를 조절 기준으로 삼는다. 하수도는 아치 사이 반사와 배우를 먼저 보고 수면 위 기존 광원의 스펙큘러가 눌리면 노출을 비교한다. 라이브는 Bloom/DOF·추가 그림자 기본 Off, 경고가 보이는 원본과 비교한다.
- 배치 객체와 복제 VolumeProfile은 session-only, HideAndDontSave. 빈 촬영 레이어를 먼저 확인하고 `UniversalAdditionalCameraData`의 postProcessing·volumeLayerMask·volumeTrigger를 관찰 카메라에만 지정한다. 오프라인 Light는 해당 세션의 월드에만 존재한다. 카메라별 볼륨으로 분리하기 어려운 RenderSettings.fog는 Editor 테이크 전후 원값을 기록·복원하며 라이브 전역 fog는 유지한다. HDR 실험은 기존 SDR 경로와 색 대조를 묶고 중복 sRGB/BT.709 변환을 확인한다.
- 세션 진입 시 씬 setup, pipeline, 카메라 타깃/활성, Volume과 RenderSettings, Canvas, AudioListener 상태를 캡처한다. finally 및 Editor 리로드/Play 중단 훅에서 임시 루트와 RT를 파기하고 원값을 복구한다. 씬 저장·에셋 저장 API 없이 닫고 샷 전후 dirty 및 Git diff를 비교한다. 새 릴리스 빌드는 수행 범위 밖이다.

## 비용과 검증 경계

실기 Ryzen 7 4700U / AMD Radeon iGPU / OS 인식 7,968,391,168바이트(약 7.42GiB), 빌드 메모리 부족 이력. 종전 단일 Editor의 720 PNG는 1.78GiB, peak working set 1.74GiB, private 2.52GiB였다. 단일 1080p RGB24 배열은 약 5.93MiB, 같은 사양 540f 전체를 원시 저장하면 약 3.13GiB다. 18f 프리뷰부터 시작하고 한 번에 한 테이크만 렌더/인코딩한다. 새로운 빌드가 필요하면 촬영 한정 후보만 격리하고 활성 앱과 Library를 보존한다. 이전 두 피어 1080p WGC 실측 사례는 12.37–22.28fps였다. 900p AMF 결과와 이전 1080p 오프라인 결과는 새로운 렌즈·후처리/라이브 기능의 성능 보증 범위 밖이다. [하드웨어 및 라이브 측정](TrailerGameplayCapture.md) · [오프라인 실측](TrailerCaptureSystem.md)

새 take 영수증에 capture type, source/build/asset hashes, 앵커와 실제 Pose, 그래픽, 망토, gameplay authority, phase/revision, PTS/QPC와 PCM, 권리 ID 및 승인 범위를 저장한다. L0는 현재 설계의 참조와 타임라인, 변경 격리까지 다룬다. 02에서 프레임·경고·색·오디오와 실제 카메라/Actor 격리 증거를 채운다.

## 콘셉트 촬영 구현

촬영 전용 Development Player는 기존 두 참가자 중 하나에서 `-cinematicPole wide|track|oblique`와 기존 `-fullMatchEvidence` 폴더를 함께 받는다. 산악 리허설의 `trailer-first-pole` 준비 뒤 정상 결합과 이동을 진행하고, `-trailerCuts trailer-pole-swap`의 촬영 대기점에서 카메라를 켠다. 시작 시점의 실제 막대 평면으로 측면 축을 정한다. 고정 와이드는 그 시점의 중점을 유지하고, 추적 구도는 매 LateUpdate에 양 끝점 중점을 평가한다. 원래 카메라의 표시만 160×90 RT로 돌린다. 별도 Untagged URP Base Camera가 창을 렌더한다. 기존 리스너와 owner 시점은 계속 작동한다. 표시 중인 Overlay Canvas의 enabled 값만 임시 변경한다. `observer.tsv`에는 Win32 QPC, 렌더 프레임, phase/revision/지지면, 카메라 회전과 양 끝점의 투영이 남는다. 리허설 중 `observer-stop` 파일로 원래 출력과 Canvas를 복구할 수 있다.

오프라인 진입점은 `TwinEdge.Marketing.Editor.CinematicConceptCapture.Capture`이다. Unity 6000.3.27f1을 `-batchmode -force-d3d11 -quit`로 열고 프로젝트 경로와 executeMethod를 지정한다. 기본 요청은 콘셉트 manifest의 offlineCapture이며, 후보는 환경변수 `TWIN_EDGE_CONCEPT_REQUEST`로 별도 경로를 받는다. 프리뷰는 시작·중간·끝 실제 프레임이다. 본 촬영은 P01·P02·P04를 30Hz로 샘플링하고 정지한 P07은 한 장을 렌더한다. 기존 RGB24 PNG readback, 저장 씬 복구 및 Idle 샘플러를 사용한다. P04는 저장 지지면과 FortressConfig 좌표에서 생산 Model 피팅을 호출한다. 실제 런타임에서 비활성인 예약 블록을 임시로 숨기고 open 상태의 제단·보석만 표시한다. [촬영 기록](CinematicConceptCaptureRecord.md)

## Static look-development session

Run the Windows batch Editor with a new take directory. The capture opens the saved level afresh for each plate, samples the production Idle at the same phases, and measures the visible boot silhouette against the saved floor. Only the temporary probe renders the isolated boots. One perspective camera renders all beauty plates. Session lights, material slots, ambient and fog settings disappear on scene reload. Source assets and the original pipeline stay on disk. Each A take also renders independent shadow-off, local-accent-off, post-off, HDR-off and SSAO-off controls. The batch-only SSAO check restores the renderer feature's active flag in a finally block. The session requires the existing PC pipeline to be selected.

The launcher waits for the pinned Editor and preserves the Shader Graph settings file's original newline bytes if the importer normalizes them.

```powershell
python Tools/Marketing/Capture-CinematicLooks.py Docs/Development/Trailer/V6/new-take
```

After Unity exits successfully, run `python Tools/Marketing/Compare-CinematicLooks.py Docs/Development/Trailer/V6/new-take Marketing/Output/LookDevelopment` from the repository root. The board builder checks camera, pose, corrected marks and subject state across all four versions before composing each comparison. The per-plate JSON records distinguish the sampled actor roots from their final grounded positions. [Look development](CinematicLookDevelopment.md)

## Cross-engine gem stills

Run from the repository root with the pinned Windows Editor and Blender 4.5.17 LTS. The following PowerShell uses a fresh ignored take to preserve reviewed renders. Unity opens the saved level in batch mode, samples the production actors, seats their soles, and writes the visible surfaces and camera to `stage.json`. The Blender builder reconstructs the static meshes and referenced materials and saves a matched D02 project. The beauty option reopens that project and changes the independent camera, second actor's mark and lighting for one render. The direct FBX/action and glTF probe runs separately.

```powershell
$unity = 'C:/Program Files/Unity/Hub/Editor/6000.3.27f1/Editor/Unity.exe'
$blender = 'C:/Program Files/Blender Foundation/Blender 4.5/blender.exe'
$take = Join-Path (Resolve-Path Marketing) ('Blender/Working/review-' + (Get-Date -Format yyyyMMdd-HHmmss))
$env:TWIN_EDGE_GEM_WORK = $take
$env:TWIN_EDGE_GEM_BLEND = Join-Path $take 'TwinEdge-Gem-Cinematic.blend'
$env:TWIN_EDGE_GEM_OUTPUT = Join-Path $take 'renders'
$method = 'TwinEdge.Marketing.Editor.GemEngineStudy.Capture'
$script = 'Tools/Marketing/Blender/gem_study.py'
$env:TWIN_EDGE_GEM_SHOT = ''
New-Item -ItemType Directory -Path $take | Out-Null
& $unity -batchmode -force-d3d11 -quit -projectPath (Get-Location).Path -executeMethod $method -logFile "$take/previews.log" | Out-Null
if ($LASTEXITCODE) { throw 'Check previews.log' }
$env:TWIN_EDGE_GEM_SHOT = 'D02'
& $unity -batchmode -force-d3d11 -quit -projectPath (Get-Location).Path -executeMethod $method -logFile "$take/matched.log" | Out-Null
if ($LASTEXITCODE) { throw 'Check matched.log' }
& $blender -b --factory-startup --python-exit-code 1 -P Tools/Marketing/Blender/inspect_rig.py
& $blender -b -t 6 --python-exit-code 1 -P $script -- --build D02
& $blender -b $env:TWIN_EDGE_GEM_BLEND -t 6 --gpu-backend opengl --python-exit-code 1 -P $script -- --engine EEVEE
& $blender -b $env:TWIN_EDGE_GEM_BLEND -t 6 --python-exit-code 1 -P $script -- --engine Cycles
& $blender -b $env:TWIN_EDGE_GEM_BLEND -t 6 --python-exit-code 1 -P $script -- --engine Cycles --beauty
python Tools/Marketing/Blender/review_boards.py
```

Use `--preview` for a 768×432 Blender plate and `--view Standard` for the color-control preview. Check each Blender exit code before using its output. The Windows board tool uses Pillow. Blender reads production textures from the checkout. Keep that checkout available when reopening the local .blend. The rig probe writes `environment.json` and the glTF round-trip to the local working directory. The original plates, limits, timings and rights are recorded in the study. [Engine comparison](CinematicEngineComparison.md)

## R3 움직임 테스트 재현

프로젝트 루트에서 Blender 4.5.17, FFmpeg/FFprobe, Pillow·NumPy가 있는 Windows Python을 사용한다. 원본 장면은 앞 절의 D02 산출물이다. `build`는 새로운 Motion 장면으로 저장한다. 명령을 다시 실행하면 해당 단계의 R3 로컬 출력이 교체된다. 먼저 animatic을 재생해 연기와 컷을 검토한 뒤 review 단계로 진행한다. [연기·조명·검증 결과](CinematicMotionPrototype.md)

```powershell
$blender = 'C:/Program Files/Blender Foundation/Blender 4.5/blender.exe'
$scripts = 'Tools/Marketing/Blender'
$still = 'Marketing/Blender/Scenes/TwinEdge-Gem-Cinematic.blend'
$motion = 'Marketing/Blender/Scenes/TwinEdge-Gem-Motion.blend'
& $blender -b -t 6 --python-exit-code 1 -P "$scripts/audit_motion_actions.py"
if ($LASTEXITCODE) { throw 'FBX audit failed' }
& $blender -b $still -t 6 --python-exit-code 1 -P "$scripts/gem_motion.py" -- build
if ($LASTEXITCODE) { throw 'Stage build failed' }
& $blender -b $motion -t 6 --python-exit-code 1 -P "$scripts/check_motion.py"
if ($LASTEXITCODE) { throw 'Rig check failed' }
& $blender -b $motion -t 6 --python-exit-code 1 -P "$scripts/gem_motion.py" -- animatic
if ($LASTEXITCODE) { throw 'Animatic render failed' }
python -B "$scripts/edit_motion.py" animatic
```

```powershell
foreach ($pass in 'sample720','review','plates','cycles') {
    & $blender -b $motion -t 6 --python-exit-code 1 -P "$scripts/gem_motion.py" -- $pass
    if ($LASTEXITCODE) { throw "Render failed at $pass" }
}
python -B "$scripts/edit_motion.py" review
if ($LASTEXITCODE) { throw 'Review encode failed' }
python -B "$scripts/edit_motion.py" boards
if ($LASTEXITCODE) { throw 'Board assembly failed' }
python -B "$scripts/validate_motion.py"
```

각 패스는 한 프로세스에서 프레임을 순서대로 렌더한다. `cycles`는 720p 대표 프레임 6개만 생성한다. `rig-frames.json`은 두 배우의 240프레임 평가 행렬, `source-actions.json`은 FBX 액션 17개의 실제 궤적, `delivery.json`은 미디어 타임스탬프 검사 결과와 원본·출력 해시를 담는다.

## 본편 03 촬영과 재현

저장 씬의 일부만 가져오는 Editor 배치 진입점은 `TwinEdge.Marketing.Editor.GemEngineStudy.ExportProductionRidge`다. R3의 기존 .blend와 이 결과로 테라스를 만들고, 같은 장면에서 기다리는 동료와 복로 추격을 파생한다. 제단 접근과 소유 상태는 R3 지하 장면에서 파생한다. 각 .blend는 원본과 같은 로컬 Scenes 폴더에 별도로 저장한다. 컷의 블록·15Hz 애니매틱·최종 PNG는 `Marketing/Blender/Working/Production/<shot>/` 아래에 있다. 각 패스는 한 프로세스 안에서 진행하고 완성된 프레임을 건너뛴다.

```powershell
$b = 'C:/Program Files/Blender Foundation/Blender 4.5/blender.exe'
$s = 'Marketing/Blender/Scenes'
$t = 'Tools/Marketing/Blender'
& $b -b "$s/TwinEdge-Gem-Motion.blend" --python-exit-code 1 -P "$t/production_travellers.py"
& $b -b "$s/TwinEdge-Production-Travellers.blend" --python-exit-code 1 -P "$t/production_trust.py"
& $b -b "$s/TwinEdge-Production-Travellers.blend" --python-exit-code 1 -P "$t/production_pursuit.py"
& $b -b "$s/TwinEdge-Gem-Motion.blend" --python-exit-code 1 -P "$t/production_approach.py"
& $b -b "$s/TwinEdge-Production-Trust.blend" --python-exit-code 1 -P "$t/render_travellers.py" -- block
```

같은 쇼트를 `animatic`으로 이어서 확인하고, 통과한 시퀀스에서만 `final`을 사용한다. B의 획득 후 근접은 owner03 파일에서 `production_decision.py`로 장면을 만든 뒤 같은 세 패스를 쓴다. 소유 리버스와 타이틀은 R3 파일에서 `production_gem.py -- owner|title block|animatic|final`을 사용한다. 시작 프레임은 쇼트의 sceneFrameRange 또는 .blend에 있다. 최종 PNG를 sRGB→BT.709 전달함수로 변환해 H.264 4:2:0, 30fps로 인코딩한다.

Development Player는 기존 Relay 드라이버, 인증, 장치별 오디오·WGC 도구를 사용한다. 관찰기는 untagged Base 카메라만 추가한다. owner 카메라는 기존 입력 회전으로 160×90 RT에 계속 렌더한다. 창 크기는 1280×720이며 실제 사건이 보이는 범위만 1080p로 크롭·확대한다. 일반 HUD overlay만 임시 비활성화하고 경고·접촉·상태 변경은 그대로 촬영한다. `Capture-CinematicObservation.py`의 테이크 이름은 매번 새 이름을 사용한다. 지역별 격리 준비와 기기 도구는 [실제 플레이 촬영](TrailerGameplayCapture.md)을 따른다.

```powershell
$env:TWIN_EDGE_V3_BUILD = 'Builds/V3CinematicProduction'
$env:TWIN_EDGE_V3_BUILD_SOURCE = (git rev-parse HEAD)
$unity = 'C:/Program Files/Unity/Hub/Editor/6000.3.27f1/Editor/Unity.exe'
Start-Process $unity -ArgumentList '-batchmode -force-d3d11 -quit -projectPath D:/MyGame -executeMethod TwinEdge.Gameplay.Editor.GameplayFoundationSetup.BuildPlayer' -WindowStyle Hidden -Wait
python -B Tools/Marketing/Capture-CinematicObservation.py timber sequence-timber-next
python -B Tools/Marketing/Conform-CinematicObservation.py TE-carry Docs/Development/Trailer/V9/verify-carry
python -B Tools/Marketing/Review-CinematicProduction.py
python -B Tools/Marketing/Validate-CinematicProduction.py
```

각 Take.json의 QPC 범위와 WAV 샘플, 원본 크롭, 보정값으로 현장음을 동기화한다. 30fps 트림의 단위는 프레임당 1,600 스테레오 샘플 프레임이다. 검토본의 컷별 입력·게인은 Reels 영수증에 남긴다. 완성 검증은 원본을 다시 열어 파일 해시·디코드·PTS·범위·PCM과 5개 릴의 실제 컷 순서를 확인한다.
