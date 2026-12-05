# Twin Edge 트레일러 촬영·편집 기술 명세

기획 기준 `f7b2df815fcd6184b938816f10ffaef07f405a51`, 실제 Windows 1.0.0 Player 생산 소스 `9f7629df3533e3719c0f23968669eb922c05bba3`. Windows x64, Unity 6000.3.27f1, D3D11, URP 17.3.0, Unity Authentication + DTLS Relay와 NGO 2.13.3. [통합 검증](../Playtest/FinalIntegration.md) · [배포와 빌드 식별](../Playtest/FinalRelease.md) · [권한과 시계](../Architecture/Multiplayer.md)

## 현재 콘텐츠 및 기존 도구 대조

`V3GameplayBootstrap`은 [저장 씬 관계](../Architecture/GameArchitecture.md#씬과-코드)의 진입점으로, Gameplay 씬에서 월드와 게임 상태를 연결한다. 월드 카메라 참고는 [LatestMapScreenshots](../../Assets/Game/Level/Editor/LatestMapScreenshots.cs)의 지역 bounds 및 `FrameMountain`, `CaptureMountainGroundViews`, `PoleRuntimeCapture` 동기 ReadPixels 스틸과 [공식 촬영 절차](../Playtest/PlaytestGuide.md#official-screenshots)를 사용한다. 최신 보존 지도는 `61cc87e` 세트이며 실제 카메라/재질 입력은 현재 생산 씬에서 다시 읽는다. 공식 지도는 1800×1200 스틸로 프레이밍 레퍼런스다. Runtime 스틸을 시퀀스 녹화 API로 가정하지 않는다. `TrapCorridorScreenshotsV3`와 `TrapCorridorMechanicsScreenshots`의 앵글은 회랑의 좁은 프레이밍을 찾는 참고다. UI와 월드 이벤트는 [프레젠테이션 설계](../GameDesign/PresentationDesign.md)와 생산 코드로 대조한다.

| 영역 / 쇼트 | 생산에서 확인한 내용 | 사용할 기존 기능 및 한계 |
| --- | --- | --- |
| 산악 SH01–06, SH38–39 | 저장 `Mountain_ConnectedGeology`/DeepGullies/FinalPolish, `Mountain.V3.InitialSpawn`, `Start`, `Peak_01~27`, `Final`, `TrailEntrance`, `ReturnFinish`. 32m 양끝과 실제 교대는 서버 지지 조건의 결과다. R은 정상 복로 충전·발사다. | `V3DeveloperStations`의 산기슭/막대/봉우리 포즈, `MountainPolePlan`, `MountainPoleRelayReplay` 및 `mountain / mountainExchange / mountainFromSpawn`. `MountainReturnRelaySmoke`의 `returnInput / return`에서 owner 입력을 참고. SH02는 리그 걷기 샘플에 한정. |
| 다리·협곡 SH07–10, SH37 | `Valley.V3.TimberSupply`, `BridgeEntrance`, 저장 석조 계단과 `BridgePlankV3.socket`. 13건의 왕로 목재 설치 승인이 실제 판자 수와 다르다. 복로 3칸 이내 주황 경고 후 0.65초 붕괴와 점프가 작동한다. | `BridgeRelaySmoke` / `bridge` 및 선택 인자 `-BridgeHazardRoute`. 후속에서는 테스트 준비와 착지·설치 이벤트를 대조한다. `canyon`은 동선 참조. |
| 강 SH11, SH36 | 하류 공동 탑승→상류 정박, 복로 개인 선체→하류의 같은 장애물. 실제 피격은 선체 주황과 탑승 HUD에 반영되며 부두 접촉·소용돌이 힘은 피해 표시가 없다. | `RiverRelayReplay` / `river, riverRecovery`; `riverDownstream`은 Full Match 구간 경로. 하류/상류 `RiverGameplay.Landing`과 저장 Boarding·Raft 마커를 구분한다. 개인 충돌은 1회가 안전한 테이크를 채택하고 파손을 강제하지 않는다. |
| 성채 SH12–16 | 저장 CastleExterior/Interior와 FortressConfig A/B; 빈 방 진입으로 자유 배정, 첫 유효 조작에서 고정. 송신 문양, 발판 상판, 네 자리 실제 uGUI와 양쪽 승인 뒤 지하문. | `CastleRelayReplay` / `castleUnderground, castleKeypad`; 키패드의 실제 UI 입력 경로 재사용. A/B 시험 배치 이후에도 실제 역할 경계를 통과. 두 피어 동일 revision 합성은 새 편집 계약. |
| 지하 SH17–22 | A0/B0 시작 지지와 역할은 성채와 독립. 상대 발판 여덟 그룹, 실제 스위치·용암·함정, 제단에 `JointSealLanding`, `SealInteractionA/B`. 2.5초 공동 유지, 1.5초 봉인 연출, 첫 E와 2초 복로 연출. | `cavernRoles, cavernHazards, transition, castleUnderground`. `transition`은 지하 배치와 성채 구획 준비를 사용하고 나머지는 실제 조작이다. F3 복로 준비는 사전 확인용이며 최초 봉인 캡처에는 정상 공동 봉인을 사용한다. |
| 활성 신규 회랑 SH23–29 | 저장 `Trap Corridor V3 (isolated)`는 이름을 유지한 생산 바인딩이다. 가시, 화염, 화살, 낙하, 붕괴, 충격, 회전 칼날의 일정·전조·붉은 활성·피해가 작동한다. 일반 세 번째 피격 또는 붕괴 추락은 저장 입구로 복귀하고 승인 회랑 피해가 보석을 떨어뜨린다. | `castleUnderground` 생산 복로 및 통합 Full1/Full2 상태 우선. `corridorMechanics, corridorScheduling, corridorDamage`는 개별 발동/판정/격리 재현을 참조한다. 타일별 일정은 생산 플레이에서 기다리거나 빌드가 승인하는 시험 준비로 앵글을 확인한 뒤 정상 밀도에서 채택한다. 일시정지, 강제 발동 또는 무적을 일반 플레이로 표현하지 않는다. |
| 직선 하수도 SH30–31 | 생산 동쪽 분기→남쪽 합류. 내부 X=211~218, Z=2246~2352, −Z, 양쪽 마른 턱 Y=58과 중앙 수면 Y=57.95. 기존 문양 12개로 공유 철문을 풀고 실제 수로에서 습윤 이동을 본다. | `castleUnderground` 혼합 복로 및 `corridorSewer` 검증 참조. 좌표는 [저장 하수도 구조](../Architecture/TrapCorridorArchitecture.md#v3-trap-06-격리-하수도)의 월드 범위이며 카메라 좌표는 Resolve. 문양을 모은 왕로 이력과 실제 마지막 승인 필요. |
| PvP·결과 SH32–40 | 정상 허용 구역의 좌클릭 타격, F 잡기·던지기·저항, 실제 안전 드롭·E 획득, 보석을 든 B의 결승/승자. 보석 소유자는 F 잡기 잠금이며 1.5초 획득 보호·잡기 3초 쿨다운을 지킨다. | `V3GameplaySmoke.Contest`, `contestRegions, contestLifecycle`는 허용 구역/승인 이벤트 참고. `finish`의 정상 결승 조건과 Full Match 결과 확인. 테스트 지급·강제 결과는 증거로 사용하지 않는다. |

기획 PDF에서 이식한 내용은 공동 목표와 보석 경쟁의 기본 구조다. 생산 조작은 Q 대신 V이며, 과거 성내 직진 복로의 5종 함정/상층 하수도와 두 번 피격 규칙, 하수도 오답 사망, 밟는 순간만의 옛 다리 붕괴는 영상 동작에서 제외한다. 현재 하수도는 선택 가능한 우회로로 표시한다. 123m 회랑과 200m 하수도 중심선은 촬영 시점에서 우열을 보장하지 않는다. [승인 기획 PDF](../GameDesign/TwinEdge_Latest_GamePlanning_IntegratedSummary.pdf) · [개정 디자인](../GameDesign/TrapCorridorRenewalDesign.md) · [생산 바인딩](../Architecture/TrapCorridorArchitecture.md#v3-trap-07-생산-바인딩-후보)

### 시험 준비와 실제 움직임

`Run-Relay.ps1`의 `-Case`, `-Build`, `-Run`, `-Screenshots`, `-FirstPerson`, 방향별 설정은 기존 재현과 참조 확인에 사용한다. `FullMatchRelayReplay`의 두 통합 실행은 대조 증거이며 전체 39분대 경기를 새로 녹화할 필요가 없다. Driver에는 시험 배치·준비, 자동 검사, 복제 대기, 중간 캡처 텔레포트 등이 있을 수 있으므로 스틸 옵션과 강제 설정은 촬영용으로 그대로 실행하지 않는다. 각 실제 쇼트에는 참고 케이스의 입력 순서 또는 두 참가자의 수동 입력을 적용하고 정상 승인 구간만 건진다. Full1/Full2에서 검증된 구간과 각 테이크가 실제 촬영될 때 입증할 동작은 별개다. [Run-Relay](../../Tools/Playtest/Run-Relay.ps1) · [게임 규칙](../Architecture/GameplaySystems.md)

F3 저장 지점 이동에는 Host의 슬롯별 권한과 적법한 지원·캡슐 검사가 필요하다. Developer 명령으로 옮긴 실제 테이크에는 명령과 변경 전·후 상태를 적고 시험 표시가 생기는지를 먼저 본다. F3/F4·FPS·디버그·송신 프로필은 닫거나 해제한다. 시험 배지가 화면에 남는 경우 원본에는 보존하되 이름·방 코드와 함께 리뷰 단계에서 위험 표시/승인 UI와 겹치는지 검사한다. 일반 Player의 정상 세션으로 재촬영을 우선하고, 내부 리뷰가 시험 테이크를 쓰면 사용한 준비 상태를 캡처 기록과 발표 노트에 남긴다. 전체 스테미나/무적·보석 지급·시험 완주는 주 연출 동작을 대체할 수 없다. [DeveloperTools](../Architecture/DeveloperTools.md) · [저장 지점 소스](../../Assets/Game/Gameplay/Runtime/V3DeveloperStations.cs)

## 촬영 방식과 하드웨어

Ryzen 7 4700U, AMD Radeon iGPU, OS 인식 약 7.42GiB, 빌드 메모리 부족 이력과 같은 PC 두 피어의 전경/Present/GPU 경쟁을 전제한다. 과거 높음/낮음 동시 렌더링 산기슭 GPU 중앙값 43.35/17.28ms는 캡처 여유가 부족할 수 있음을 보여 준다. 1080p 30fps 녹화는 아직 성능 미검증이다. 02 단일 Editor, 03 단일 전경 캡처 및 필요한 피어만, 04 직렬 인코딩으로 나누고 Editor와 녹화 Player를 동시에 실행하지 않는다. RAM 부족으로 캡처 세션을 잃으면 짧은 쇼트 단위로 재개한다. [하드웨어 증거](../Playtest/FinalIntegration.md) · [공유 GPU 측정](../Architecture/TechnicalQualityAudit.md#v3-perf-client-01)

| 방식 | 적용과 선택 |
| --- | --- |
| Unity Recorder | 6000.3의 Editor 후보. 현재 `Packages/manifest.json`, `packages-lock.json`, `Library/PackageCache`에 `com.unity.recorder`가 확인되지 않았다. Timeline 1.8.13 및 Screen Capture 모듈, URP는 존재한다. Recorder 설치·의존성 추가는 02에서 이득이 있을 때 별도 검토. [Unity Recorder](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.recorder.html) |
| 기존 Editor / Player 스틸 | 기존 bounds, D3D11 워밍업, 씬 로드, 고정 카메라 뷰와 동기 `RenderTexture → ReadPixels → PNG`를 재사용. 02의 짧은 오프라인 폴백은 가능하나 연속 Live에서 GPU 대기와 I/O 병목을 만들 수 있다. 오프라인에서도 전체 프레임을 메모리에 쌓지 않는다. |
| 전용 RT / AsyncGPUReadback | 02 기본 후보. 단일 1080p 카메라용 RT, RGBA8 1장 약 7.9MiB, 3슬롯 readback 약 23.7MiB의 CPU 픽셀 버퍼 외에 RT·깊이·URP 내부 버퍼가 든다. D3D11 기기에서 지원/포맷/감마/상하 방향을 확인한다. [AsyncGPUReadback](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Rendering.AsyncGPUReadback.html) |
| 고정 프레임 샘플링 | 별도 Editor 촬영 전용 카메라와 기존 애니메이터 클립을 정수 frameIndex 시각으로 평가. 30샘플/초, SH02는 60샘플/초 후 30fps에서 한 프레임씩 사용. Unity `Time.captureFramerate`는 오프라인 대안이며 촬영용 터널 밖 게임의 시간이나 라이브 물리에 적용하지 않는다. [Unity 시간 API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Time-captureFramerate.html) |
| 실제 Player 창 녹화 | 실제 client area의 1920×1080, 1600×900, 1280×720을 허용한다. 1080p WGC 진단의 반복 공백을 근거로 HWND 지정 `gdigrab`과 AMD AMF의 적응형 설정을 우선 실측한다. 창 핸들·DPI·알림·가림·HDR·커서·포커스를 확인한다. [Windows 창 캡처](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture) |
| 오디오 별도 수집 | 같은 PC에서는 동반 피어 무음 및 알림 비활성, 캡처 피어 Music 0%와 나머지 버스 설정 기록, Windows endpoint WASAPI loopback 48kHz 스테레오 PCM을 QPC에 맞춘다. 사용 가능한 단일 endpoint를 독점 청음·녹음하고 시작·끝 동기 사건을 기록한다. 캐릭터 대사 목소리 대신 승인 기합과 실제 효과만 쓴다. [WASAPI](https://learn.microsoft.com/en-us/windows/win32/coreaudio/loopback-recording) |
| FFmpeg 및 클립 분할 | 로컬 FFmpeg/ffprobe 9.1, libx264, AAC, gdigrab/dshow 항목 확인. 오프라인은 순차 PNG 또는 검증된 스트리밍 중간본, Live는 타임스탬프가 있는 단일 테이크별 MKV와 PCM WAV를 우선 검토한다. 원본 테이크는 SH ID 단위로 교체 가능하며 재인코딩은 녹화 종료 뒤 한다. [FFmpeg 툴 문서](https://ffmpeg.org/documentation.html) |

### V3-TRAILER-02 · 오프라인 시스템 인수 조건

1. 카메라 경로의 실제 앵커를 읽고 결과를 capture manifest에 남긴다. 공식 카메라의 대상 bounds와 레이아웃에서 시작한다. 별도 캡처 카메라만 생성하고 저장 씬, 생산 카메라 코드, 라이팅·재질·품질의 기본 자산은 그대로 둔다. 한 개의 AudioListener만 활성화한다.
2. 위치 샘플을 `t=i/sourceFps`로 평가한다. `easeInOut`은 시작/끝 정지의 smoothstep, `linear`는 프레임 선형, `player`는 실제 마우스/owner 추적이다. 앵커의 로컬 앞/위/오른쪽, 시작·끝 FOV, look target 선택과 롤 0° 기본을 받는다. 씬 Collider 및 실제 카메라 근평면을 경로 전 구간에서 검사하고 지하/성채 벽, 리브, 난간, 막대와 캐릭터 가장자리의 가림을 확인한다. 산악 실루엣·승인 안개·기존 광원·어두운 성채/지하 계조를 유지한다. 실내 밝기는 기존 광원 방향과 작은 최종 색보정으로 해결하고 필수 발광·위험을 살린다.
3. 각 시퀀스 로드 후 셰이더/노출·포맷을 8초 또는 120 워밍업 프레임 중 측정으로 채택한 기준까지 안정화하고 기록한다. 프레임 ID와 원본 타임스탬프의 단조성, RT 선형/감마 전달과 출력 색을 체크한다. 3슬롯 상한에서 오프라인 샘플 진행을 멈추고 이전 큐 완료 후 다음 프레임을 시작한다. 프레임 저장 성공과 해시 기준으로 부분 출력을 정리해 같은 쇼트로 재시도한다. Async가 실패하면 동일 경로를 동기 ReadPixels로 짧게 비교한다.
4. 우선 샘플은 SH01 산악과 SH02 보폭/렌즈다. 마감은 실제 기대 frame count·중복 없는 모션·무리 없는 메모리 최고점 및 색 비교가 남은 짧은 테이크다. SH02의 걷기 샘플 매핑·지지 높이·보폭이 자연스럽지 않으면 동일 두 캐릭터 idle 대체를 사용한다. 위치 미확정은 R01–02에서 해결한다.

### V3-TRAILER-03 · 온라인 시스템 인수 조건

1. 1.0.0 일반·Developer를 분리 실행 경로에서 읽고 `ReleaseSource.txt` 및 EXE/어셈블리 해시를 기록한다. `-force-d3d11`, 로컬 그래픽 메뉴, 현재 마우스와 V 전환을 사용한다. 100% 렌더 스케일에서 900p SSAO Low·Off, 720p SSAO Low·Off 순으로 30/60fps 제한을 비교한다. 동반은 저해상도, Low 기반 그림자, render scale 50%, SSAO Off, 30fps, Master 0%를 사용한다. 동반 카메라·Canvas 제출을 억제하는 경우 실제 카메라 방향, 정상 입력·NGO·서버 시간 및 SRP 결과를 검증한다. [그래픽 정책](../Architecture/GraphicsSettings.md)
2. 실시간 캡처 시 NGO 30Hz, Fixed Timestep 0.02초와 서버 권한·중력·실제 키 입력을 유지한다. `timeScale`과 `captureFramerate`를 변경하지 않는다. 실제 피어의 상/하향과 방향은 `ThirdPersonCamera` 충돌 및 가림을 확인한다. 3인칭 기본 60°, 1인칭 65°, 제안한 다른 FOV는 기존 로컬 설정으로 적용·복원한다. V의 0.15초 전환은 원칙상 컷 밖에 두며 실제 PvP 잡힘의 3인칭 강제를 유지한다. [카메라 아키텍처](../Architecture/CameraArchitecture.md)
3. 8초 예열 뒤 산악, 회랑, 강, 결과의 동작 중 15초씩 먼저 계측한다. 창·오디오 시계, 게임 렌더 프레임과 획득 타임스탬프를 함께 적는다. Live 큐는 서버 진행을 막지 않으며 포화 시 드롭을 표기하고 테이크를 재시도한다. 같은 PC 두 고해상도 창을 동시에 녹화하지 않는다. SH14는 한 테이크 동시 양쪽 시점이므로 분리 PC 우선, 동반 화면이 낮은 해상도여도 해당 패널에 필요한 해상도와 UI 가독성을 만족하는지 확인한다. 동일 이벤트의 양쪽 동시 수집이 어려우면 정상 승인에 맞춘 순차 편집 대체를 사용하고 한 경기인 것처럼 합성하지 않는다.
4. 우선 검수는 준비 전후 실제 UGS/NGO 통신과 게임 단계, 첫 로컬 획득 f2016, 위험 표시, 실제 결과 카드다. 우회로 거리는 압축해 편집하되 성공한 입력 순서를 바꾸지 않는다. 캡처 원본에는 실측 좌표·FOV·시점 소유자·품질·지원면·실제 판정 및 시험 준비를 명시한다. 게임과 개발자 오버레이가 달라져도 편집의 프레임 표와 재테이크 ID는 유지한다.

03의 테이크는 02의 `sourceKey`와 독립적인 `takeId` 연결, 미디어·영수증 SHA-256, 편집 가능 상태와 공개 승인 범위를 이어받는다. 온라인 데이터에는 실제 빌드 식별자와 현장 PCM 경로를 채운다. 동반 피어의 이벤트 순서·시계 오프셋, 승인 시점 전후 실시간 프레임 드롭, SH14 두 패널의 가시 영역을 짧은 샘플에서 먼저 검증한다. [오프라인 실행과 재촬영](TrailerCaptureSystem.md)

실행 도구와 진단 결과는 [라이브 촬영 기록](TrailerGameplayCapture.md)에 기록한다.

## 기계 처리 계약 · V3-TRAILER-04

실제 렌더와 믹스 경로는 [편집 시스템](TrailerEditingSystem.md)에 있다. 기획 슬롯, 승인된 테이크와 실제 로컬 바인딩을 연결해 두 팀 검토본을 만들었다.

SH28 [2340, 2400)은 실제 충격 링과 넉백을 사용한다. 정상 일반 함정의 1·2회 피격과 안전 드롭은 별도 연결 원본으로 기록한다. 실제 충격의 activation revision과 일반 피해·보석 드롭 revision을 구분하고, A의 E 회수까지 소유권 흐름을 확인한다. 연결 원본의 사용 구간은 후속 편집에서 승인한다. [서버 접촉 승인](../../Assets/Game/Gameplay/Runtime/CorridorTrapController.Damage.cs) · [충격 이동](../../Assets/Game/Gameplay/Runtime/GameplayCharacter.Contest.cs)

### 기획 Manifest와 Capture Manifest

- `TrailerManifest.json` v1은 스토리보드와 같은 0 기반, 시작 포함·끝 제외의 **최종 30fps 프레임**을 사용한다. `sequenceOrder` 순서에 갭/겹침이 없으며 `endFrameExclusive - startFrame = targetDurationFrames`. 영상 전환은 쇼트 슬롯 내부이고 `overlapFrames=0`. 자막과 오디오는 그 위에 독립적으로 놓인다.
- `edit.sourceSegments`의 `sourceKey`는 Capture Manifest가 실제 파일 및 승인 테이크와 연결한다. 추적하는 기획 파일의 `sourceFile=null`과 `trimStatus=PLANNED`는 기획 상태를 표시한다. 실제 상태와 PTS·인·아웃은 로컬 `AdaptiveEditInputs.json`과 테이크별 편집 바인딩에서 읽는다. 60fps SH02의 120개 원본 프레임은 0.5배 재생 시 120개 마스터 프레임이 된다. 신호나 승인 프레임에 맞출 때 원본 수집 시작 시각은 기록된 pre/post 핸들 안에서 이동한다.
- Capture Manifest는 `sourceKey, takeId, status, path, pcmPath, sha256, audioSha256, sourceCommit, exeHash, assemblyHash, captureClass, scenePaths, resolvedAnchorIds, cameraPoses, actorSlotAndAlias, costumeId, matchAlias, phase, localEventFrames, sanitizedServerEventIds, eventClockMap, deviceAndGraphics, devActions, fpsAndTiming, mediaProbe, rightIds, privacyReview, approval`을 기록한다. 시간 매핑 `eventClockMap`에는 영상 첫 PTS와 QPC, 오디오 첫 샘플 QPC와 샘플레이트, 필요 시 NGO 서버 시각과 로컬 관측 시간을 기록한다. 영상에 방 코드·토큰·시험 로그를 구울 근거로 사용하지 않는다.
- 같은 `sourceKey`의 대체 테이크는 새 `takeId`로 기록하고, 이전 체크섬은 보존하면서 승인 참조만 교체한다. 넘겨받은 미해결 Shot/음원/권리 바인딩은 렌더 입력에서 실패 처리한다. 검토용 임시 렌더에는 임시 화면임을 명시할 수 있다.

### 편집 순서

1. ffprobe JSON으로 스트림·해상도·시간축·샘플레이트를 확인한다. raw 테이크와 진단표를 읽어 영상 시작/끝·trim·event index를 결정한다. 원본 PTS를 VFR 기준으로 검사한 뒤 CFR working clip을 만든다. `trim`/ `setpts`로 정확한 프레임 수와 시간 0을 얻고, 실제 60fps slow-motion은 `setpts`로 두 배 길이로 펼친다. 온라인 경고·발사·접촉 컷에는 보간이나 프레임 합성을 적용하지 않는다.
2. 실제 원본 해상도를 Capture Manifest와 mediaProbe에 기록한다. 16:9 비율을 유지하며 900p·720p 원본은 Lanczos 공간 리샘플링으로 1920×1080에 맞춘다. 소스의 색 범위·색원색·전달 함수를 읽고 SDR BT.709 제한 범위로 한 번 변환한다. `setsar=1`과 동일 픽셀 포맷·time base로 표준화한다.
3. SH14는 같은 경기 성채 1단계 revision 2의 실제 A 900p 송신과 B 640×360 수신 원본을 확보했다. 승인한 순차 대안은 A 36f, B 54f이며 첫 입력은 마스터 f1302다. `CompositeBinding.json`의 PTS·QPC와 각 패널의 문양 가림 좌표를 사용한다. 레이블 `A · 송신` / `B · 수신`은 각 화면 상단 안전 영역에 배치한다. A의 실제 현장음과 실측 시계를 함께 사용한다.
4. SH22의 승인 로컬 첫 표시를 f2016에 매핑하고 그 전 음악 fade-out 종료 f2009, 이후 f2064 재진입을 맞춘다. 목재·하수도·결과 등 큰 이벤트에 동기 검사를 수행한다. SH41은 `#171614` 정지 배경 및 권리가 확인된 활자 카드 120f를 별도 생성한다. 카피는 Manifest 프레임을 사용해 UTF-8 글꼴 렌더 후 alpha 합성한다. 한국어 글리프와 Clean의 타이틀/팀명을 검수한다.
5. Audio는 48kHz에서 1 마스터 프레임에 1600샘플, 총 5,280,000개/채널 기준이다. `atrim/asetpts`와 fade/volume을 적용한 현장 PCM에 J/L 컷·환경음·음악을 더한다. 소스는 `audio.sourceKey`/자산 기록과 연결하고 cue in/out, gain dB, fades, ducking을 편집 세션에 저장한다. M03은 ffprobe 실측 15.36초라서 단일 발췌로 797f를 채울 수 없다. 최소 두 패스의 반복을 만들고 연결부 6–12f를 청취해 트림한다. 나머지 곡은 필요한 길이 이상의 단일 발췌 후보가 있다. 시작/끝 동기를 비교해 샘플레이트 변환은 한 번만 수행하며 짧은 구간의 승인 시각은 화면과 오디오에서 최대 1f 이내로 맞춘다.
6. shot 단위 중간본을 순서대로 concat하고 마스터 H.264 `libx264`(High, CRF 18–20 후보), `yuv420p`, AAC 192kb/s 후보 48kHz stereo, `+faststart`로 내보낸다. 검정 시작 12f 페이드, 프레임 3180 카드 진입, f3299 마지막 카드 포함. H.264 인코딩과 AAC 코덱 패딩을 고려해 컨테이너가 제시하는 디코드 구간의 시작/끝과 실제 A/V 길이·정렬을 확인한다. [FFmpeg trim·fps·xstack·loudnorm](https://ffmpeg.org/ffmpeg-filters.html) · [ffprobe](https://ffmpeg.org/ffprobe.html)

### 합격 기준과 재촬영

- 원본 메타데이터에 고유 프레임 ID, PTS 간격 및 캡처 콜백·Writer 드롭 수를 기록한다. 움직임과 실제 승인 구간의 누락·인접 중복·PTS 역행은 0을 목표로 하고, 정적·의도된 정지 장면과 비교한다. Live 원본에서 연속 66.7ms 이상 공백 또는 프레임 변환 후 2개 이상 같은 움직임 프레임이 연속될 때 리뷰를 요구한다. 최신 분석은 `ffprobe -show_frames`, 원본/정규화 프레임 ID 대조, `framemd5` 및 `freezedetect` 참고 수치와 프레임 육안 확인을 조합한다. 고위험 동작과 SH14, SH22, SH39–40은 구간 안의 승인 프레임 손실이 있으면 해당 원본만 재촬영한다.
- 시각/오디오 동기 오차는 대표 접점으로 시작·끝 각각 최대 1프레임, 33.34ms. 서버 절대 시각과 실제 화면·오디오에서 관측한 승인 사이 지연을 혼동하지 않는다. 오디오 드리프트, 왜곡, 플립, 감마 변형이나 경고 가독성 저하는 원본 버전과 설정을 변경해 고친다. 최고 PCM 샘플과 디코드 True Peak 및 LUFS-I도 최종 검수한다.
- 실제 편집 트림에 포함되는 모든 구간의 누락, 반복 프레임, PTS 역행 및 모션 끊김을 검토한다. 워밍업·대기·사용하지 않는 핸들의 공백은 별도 인덱스로 기록할 수 있다. 실제 승인 또는 필요한 핸들이 끊긴 구간은 재촬영한다.
- 마스터의 실제 디코드 수가 3,300f이고 fps 30/1, 1920×1080, H.264, SDR BT.709, AAC 2ch 48kHz, 가시 길이 110.000초를 확인한다. V3-TRAILER-05에서 실제 재생한 결과로 협동→경쟁, 방향, 소유권, 개인정보·권리, 카피 안전 영역과 청취를 팀 검토한다.

## 산출물 관리와 Resolve

02 이후에만 필요에 따라 `Assets/Game/Marketing/{Editor,Cinematics,ShotDefinitions}`를 만들고 별도 촬영 경로로 격리한다. 캡처 계획 기준의 로컬 산출물 루트는 `Marketing/{Footage,Audio,Working,Output}`다. 첫 파일 생성 전에 루트 `/Marketing/`을 로컬 `.git/info/exclude`에 추가하거나 리포 정책 합의 후 공유 ignore를 도입하고 `git check-ignore`로 확인한다. Git 추적 문서와 Manifest는 Docs/Tools에 별도로 둔다. 이 계획 단계의 기존 ignore에는 이 Marketing 루트 규칙이 아직 없다. `Builds/`, `Screenshots/`, `Docs/Development/`는 기존 정책을 사용하고 촬영 테이크가 확정되기 전 기존 배포/공식 자료를 바꾸지 않는다. 짧은 참조 PNG·시험 수치를 필요에 따라 `Docs/Development/Trailer/V1/`에 기록한다.

| Resolve | 완료에 필요한 결과 |
| --- | --- |
| R01–R02 · 02 | SH01/02/10/12 실제 경로 및 시야, 앵커 트랜스폼, 팀 걷기 클립/망토·보폭, 렌더 타이밍·메모리·색 비교. |
| R03–R05 · 03 | 정상 owner 카메라·지지·UI, 성채 같은 승인과 crop, 회랑 타일/revision 7종, 정상 드롭/재획득과 하수도/합류 PvP 위치. 마커/창 크기에 따라 컷을 확인한다. |
| R07 · 03 | 1080p·900p·720p 중 실제 대표 Gate와 샷별 검증을 통과한 원본, 양 피어 비용, 48kHz 효과음 동기, 파일 해시 및 실제 인·아웃 승인. |
| R06 · 04 | 내부 기술 편집 완료. 기존 음원 다섯 곡의 CC0 출처·실제 트림·12f 반복 연결·믹스, 영상 색과 카피를 검증했다. BPM은 측정 기록이 없어 기입하지 않았다. 팀 청취는 05에서 진행한다. |
| R08 · 05 | 수업 노출 범위·공개 권리 검토 및 채널별 별도 승인. |
