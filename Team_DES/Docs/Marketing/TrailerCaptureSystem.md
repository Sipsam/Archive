# Twin Edge 오프라인 시네마틱 촬영

V3-TRAILER-02의 입력은 [기획 Manifest](../../Tools/Marketing/TrailerManifest.json), [쇼트별 촬영 설정](../../Tools/Marketing/TrailerCaptureSettings.json), 저장 레벨과 저장 Gameplay 카메라다. SH01·SH02·SH10·SH12를 개별 테이크로 촬영한다. 프레임 범위는 시작 포함, 끝 제외다. 110초, 3,300 master frames, 41 shots 및 첫 보석 f2016은 [편집 계약](TrailerCapturePlan.md)을 따른다.

## PowerShell

프로젝트 루트에서 실행한다. Unity Hub의 프로젝트 버전 경로를 기본으로 사용하며, `-UnityPath` 또는 `TWIN_EDGE_UNITY`로 지정할 수 있다. FFmpeg와 ffprobe는 PATH, `-Ffmpeg`·`-Ffprobe` 또는 `TWIN_EDGE_FFMPEG`·`TWIN_EDGE_FFPROBE`에서 찾는다. 인코딩에는 libx264와 zscale이 필요하다. Editor 한 개와 job worker 한 개로 기존 Library를 사용한다.

```powershell
./Tools/Marketing/Capture-Trailer.ps1 -Mode List
./Tools/Marketing/Capture-Trailer.ps1 -Mode Short -Shot SH01 -TakeId ridge-test
./Tools/Marketing/Capture-Trailer.ps1 -Mode Short -Shot SH02 -TakeId spawn-test
./Tools/Marketing/Validate-TrailerCapture.ps1 -Take Marketing/Working/Short/SH02/spawn-test
./Tools/Marketing/Capture-Trailer.ps1 -Mode Full -Shot SH02 -TakeId spawn-retry
./Tools/Marketing/Capture-Trailer.ps1 -Mode All
./Tools/Marketing/Encode-TrailerShot.ps1 -Take Marketing/Footage/SH02/spawn-retry
./Tools/Marketing/Validate-TrailerCapture.ps1 -CaptureManifest Marketing/Footage/SH02/spawn-retry/CaptureManifest.json
```

전체 촬영 전에 두 짧은 테이크의 프레임 검증과 화면을 검토한다. `Marketing/Working/short-gate.json`에 두 쇼트 ID를 키로 두고, 각 항목에 `result: "PASS"`, `receipt` 경로, 해당 영수증의 `sha256`, 화면 검토를 기록한 `review` 문자열을 저장한다. 촬영 스크립트는 대응하는 원본 프레임, 저장 소스, 카메라 설정, 영수증을 다시 확인한다. `-GatePath`로 게이트 파일을 지정할 수 있다. 성공과 실패는 종료 코드로 확인한다. 실패한 테이크의 `Unity.log`, `failure.txt`가 있을 경우 해당 오류, 마지막 완료 프레임을 확인하고 새 Take ID로 해당 쇼트만 재실행한다.

## 저장 씬과 렌더링

- `Assets/Game/Marketing/Editor/`에서 실행한다. `Assembly-CSharp-Editor`가 저장 Gameplay 씬의 기존 카메라·스폰 참조를 읽은 뒤 저장 레벨로 전환한다. Edit 모드의 임시 Camera와 생산 Animator 하위 리그만 사용한다. 씬과 그래픽 파이프라인을 세션 종료 시 복원한다.
- 산악·협곡·성채는 공식 스틸 도구의 region bounds와 framing 계산을 참조한다. 실제 촬영용 16:9 시야는 저장 마커와 쇼트 설정에서 재계산한다. 카메라 구와 인접 프레임 sweep으로 near plane 여유를 검사한다. SH02는 두 리그의 프러스텀과 중심 시선, 발 지지 관련 값을 기록한다. 벽·난간·외관 가림은 대표 프레임에서 추가로 검토한다.
- D3D11, URP High `PC_RPAsset`, Render Scale 1, SSAO High, Linear 프로젝트 색 공간, SDR sRGB RGBA8 RT 및 RGB24 PNG를 사용한다. 저장 씬의 조명·안개와 Gameplay 카메라의 sky clear 설정을 적용한다. 테이크마다 8초 이상 같은 시점에서 예열한다. `Camera.Render`가 반환된 후 같은 RT를 동기 `ReadPixels`로 읽고 한 장씩 저장한다. AsyncGPUReadback 비교는 시험 테이크의 동일 RT에서 수행한다.
- 카메라와 리그 샘플은 정수 `frameIndex / sourceFps`를 사용한다. `frames.jsonl`에 파일명, 프레임 번호, UTC, 저장 시간, 클립 시각, 지지, 포즈와 충돌 검사를 기록한다. URP의 Edit 모드 셰이더 시간은 에디터 경과 시간이다.
- 인코딩은 FFmpeg의 zscale로 sRGB PNG를 SDR BT.709 limited로 변환하고, 소스 FPS·프레임 수를 그대로 유지해 H.264 CRF 16으로 저장한다. 현장음은 `SILENT`로 기록한다. 검증기는 실제 FFprobe의 전체 PTS 그리드, 해상도, 색상 태그, 원본 범위와 SHA-256을 검사한다.

## 로컬 산출물과 후속 사용

`Marketing/Footage/<Shot>/<Take>/`에 MP4, `CaptureManifest.json`, 원본 프레임과 `review-start/middle/end.png`를 둔다. 짧은 시험과 진단은 `Marketing/Working/`, 확인용 조합은 `Marketing/Output/`에 둔다. 세 경로는 Git 무시 대상이다. Capture Manifest에는 저장 소스 commit과 촬영 코드·설정 SHA-256, 실제 앵커, 포즈, 그래픽 장치, 정책과 미디어 실측을 남긴다. 촬영 당시 로컬 촬영 코드의 정확한 입력은 `inputHashes`로 식별한다.

V3-TRAILER-03은 동일한 source key와 take ID 연결을 사용한다. 실제 Player EXE·어셈블리 해시와 두 피어 승인 시각, 원본 PTS/QPC 및 WASAPI PCM 기준시각을 추가하고 라이브 드롭·가림·승인 이벤트·개인정보 검수를 진행한다. 성채 합성은 동일 승인 revision의 양쪽 출력이 필요하다. [온라인 인수 조건](TrailerCapturePlan.md#v3-trailer-03--온라인-시스템-인수-조건)

## 실측 앵커와 카메라

좌표는 저장 레벨의 세계 XYZ(m)다. 네 쇼트의 near/far clip은 0.15m/5,000m이고 roll은 0°다. 각 프레임의 쿼터니언, 지지 투영 및 Collider 검사 결과는 `frames.jsonl`과 테이크 영수증에 있다.

| 쇼트 / 앵커 | 저장 근거 | 카메라 시작 → 끝 | Look target / 수직 FOV |
| --- | --- | --- | --- |
| SH01 / ridge | `Mountain_ConnectedGeology` 및 `Peak_11` (29, 154.4, −15) | (−96.59, 202.4, −134.95) → (−82.41, 218.4, −112.68) | (31.74, 140.4, 4.81) / 44° |
| SH02 / spawn | `InitialSpawn` (−46, 76, −366), `TrailEntrance` 방향 | (−48.46, 77.02, −370.28) 고정 | (−45.38, 77.75, −364.39) / 38° |
| SH10 / canyon | `LowerCheckpoint` (32, 42, 1168), `Canyon Stone Stairway`, `LowerDock` | (−19.33, 104, 1052.83) → (−28, 119, 1035.14) | (19.11, 60, 1144.46) / 42° |
| SH12 / castleFront | `GateLintel` (50, 74, 2135.18), `CastleEntranceReservation` | (117.60, 130, 2004.93) → (50, 120, 2015.18) | (50, 81, 2164.18) / 38° |

SH02는 `V3NetworkPlayer`의 `CHAR_PLAYER_BASE_01` 시각 리그와 생산 망토 팔레트 0·3을 사용했다. `Walk.anim`에 이동 루트 곡선이 없고 생산 Animator의 root motion도 꺼져 있다. 경사진 입구에서 걷기 위치를 강제하는 대신 명세의 고정 Idle을 선택했다. 원본 `Idle.anim`을 60Hz로 평가하고 두 발의 기준 지지점은 각각 Y=76.247m와 76.095m다. 리그의 세계 이동은 0m다.

## 확인한 테이크

| 쇼트 | Take ID | 원본 | 편집에 사용하는 source 범위 | SHA-256 |
| --- | --- | --- | --- | --- |
| SH01 | `all-20261205T130650114` | 30 fps · 180f · 6초 | [30, 150) · 1배 | `2a17e3ca3e0ebe7e04d13c16c32a7da81cc9f90879fe805d7c0067d6d88c64bd` |
| SH02 | `all-20261205T130800279` | 60 fps · 240f · 4초 | [60, 180) · 0.5배 | `4411b7ce75a2825310face92197f5e7a3219bc1db6a48a614ae03e2cca9ea243` |
| SH10 | `canyon-resolved` | 30 fps · 150f · 5초 | [30, 120) · 1배 | `bc34c937220dc77de4a46ac1437bd686b9dfcc7508716cd31f9dfd51eae820a5` |
| SH12 | `castle-resolved` | 30 fps · 150f · 5초 | [30, 120) · 1배 | `df1f153e738dbaf95481ded1e564725a9336148beb6bc4accedbfc7d25441202` |

SH01과 SH02의 짧은 시험은 각각 18f였다. 같은 시점의 ReadPixels 스틸과 첫 원본 PNG는 일치했다. 동일 RT에서 AsyncGPUReadback과 ReadPixels의 RGB 오차는 0이었다. 상하 반전 비교의 평균 채널 오차는 검증 테이크에서 각각 약 30.80과 20.52로 방향 일치를 확인했다. 정식 촬영은 동기 ReadPixels 한 슬롯을 사용했다. 최초 협곡 와이드와 성채 근접 샷은 가림 문제로 제외하고 두 쇼트만 재촬영했다. 최신 짧은 시험의 36개 포즈를 기존 SH01·SH02 전체 원본과 재대조했다. SH01 비교 PNG 18개는 동일 SHA-256이고, SH02 대표 3개의 재촬영 평균 채널 오차는 0.38/255 이하였다.

FFmpeg/ffprobe 9.1의 전체 디코딩과 PTS 검사를 통과했다. 선택한 네 테이크의 720개 PNG에 누락 및 인접 파일 해시 중복이 없었고, 전체 프레임에서 카메라 Collider 검사와 어두운 빈 프레임·마젠타 대체색 검사를 통과했다. 첫 인코딩 프레임을 다시 sRGB로 변환했을 때 원본과 평균 절대 채널 오차는 1.05–1.24/255였다. 쇼트별 5개 시점에서 구도, 동작의 진행, 망토, 발 지지 및 UI 노출을 시각 검토했다. `Marketing/Output/Cinematic-source-contact-sheet.jpg`와 720p 30fps 24초 `Cinematic-source-review-only.mp4`를 팀 재생 검토용으로 남겼다. 테이크는 내부 원본으로 기술 검증됐으며 팀 재생 검토 및 공개 권리 승인은 별도 상태다.

선택한 네 본테이크의 Editor 최대 working set은 1.74GiB, 500ms 간격 private bytes 최고 관측치는 2.52GiB였다. 720개 원시 PNG는 1.78GiB, 네 MP4는 28.37MiB였다. 초기 실패 및 마감 비교 자료를 포함한 로컬 `Marketing/`은 3.03GiB였다. 소스 기준은 `5fb3c4a8457274d2e91010c99cf3a604f915f879`이며 원본 코드·설정의 테이크별 SHA-256을 저장했다. 배포 506개 파일과 공식 스크린샷 39개의 체크섬을 전후 대조했다. [공유 검증 범위](../Playtest/ValidationSummary.md#v3-trailer-02--오프라인-시네마틱)
