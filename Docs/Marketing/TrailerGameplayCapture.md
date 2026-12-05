# Twin Edge 실제 게임플레이 촬영

V3-TRAILER-03의 기준은 `7710f4d58f1b176946310e7ee3f7855d8558195b`다. 일반·Developer 1.0.0 배포본은 생산 커밋 `9f7629df3533e3719c0f23968669eb922c05bba3`에서 제작했다. 편집 입력은 [기획 Manifest](../../Tools/Marketing/TrailerManifest.json)와 [촬영 계약](TrailerCapturePlan.md)을 따른다. 41개 슬롯, 3,300 마스터 프레임, 첫 획득 f2016을 유지한다.

## 진단 촬영

Windows SDK 10.0.26100.0을 사용하는 x64 Native Tools 명령 프롬프트에서 아래 두 헬퍼를 빌드한다. 출력 폴더는 Git 무시 경로다. Unity 배치 빌드와 두 Player 실행은 순차 진행한다.

```cmd
mkdir Docs\Development\Trailer\V3
cl /nologo /W4 /EHsc /std:c++17 /O2 /FoDocs\Development\Trailer\V3\TrailerWindowCapture.obj /FeDocs\Development\Trailer\V3\TrailerWindowCapture.exe Tools\Marketing\TrailerWindowCapture.cpp d3d11.lib dwmapi.lib windowsapp.lib user32.lib
cl /nologo /W4 /EHsc /std:c++17 /O2 /FoDocs\Development\Trailer\V3\TrailerProcessLoopback.obj /FeDocs\Development\Trailer\V3\TrailerProcessLoopback.exe Tools\Marketing\TrailerProcessLoopback.cpp Ole32.lib Mmdevapi.lib
```

```powershell
./Tools/Marketing/Capture-TrailerGameplay.ps1 -Mode List
./Tools/Marketing/Capture-TrailerGameplay.ps1 -Mode ListVerified -Shot SH05
$player = Get-Process -Name V3Gameplay | Where-Object MainWindowHandle -eq $captureHwnd
./Tools/Marketing/Capture-TrailerGameplay.ps1 -Mode Short -Shot SH11 -TakeId river-probe -PlayerId $player.Id -NativeTools Docs/Development/Trailer/V3
$take = 'Marketing/Working/Gameplay/SH11/river-probe'
./Tools/Marketing/Capture-TrailerGameplay.ps1 -Mode Encode -Take $take
./Tools/Marketing/Validate-TrailerGameplay.ps1 -Take $take
```

`$captureHwnd`는 실제 촬영 피어의 Win32 창 핸들이다. Player를 borderless 모드로 띄우고 실제 client area와 캡처 대상의 크기가 일치하는지 확인한다. Short는 Player 실행 및 경기 준비가 끝난 뒤 시작한다. 8초 예열 후 HWND·PID·DPI·위치·전경을 기록하고 BGRA 원본과 48kHz 16-bit 스테레오 PCM을 분리 수집한다. WGC는 Player 창만 사용하고 커서를 제외한다. WASAPI는 대상 PID 및 자식 프로세스의 렌더링 스트림을 대상으로 한다. 시스템 알림, 개발자 오버레이, 가명, 방 정보, 퍼즐 정답과 카메라 가독성은 별도 화면·청취 검토 항목이다. [Microsoft 프로세스 루프백](https://learn.microsoft.com/en-us/samples/microsoft/windows-classic-samples/applicationloopbackaudio-sample/)

캡처는 WGC 두 프레임 버퍼와 D3D11 staging 텍스처 한 개를 사용한다. BGRA 기록과 후처리를 시간상 분리한다. Encode는 각 실제 WGC QPC에서 첫 QPC를 뺀 값을 MP4 PTS에 100ns 단위로 보존한다. 원본 WAV의 인덱스·샘플 수·QPC·플래그는 `audio-clock.csv`에 기록한다. Validate는 전체 영상과 오디오를 디코딩하고 해상도, 원본 PTS, 흑색 구간, 인접 동일 디코드 프레임, 66.7ms 이상 공백, PCM 형식과 패킷 시계, 영상 구간의 PCM 커버리지와 해시를 검사한다. QPC 커버리지 검사와 화면·음향 사건 간 실제 동기 검사는 서로 다른 결과다. 현재 도구 출력은 진단용이며 `MEDIA_CHECKS_PASS`가 자동 편집 승인으로 이어지지 않는다.

## 기존 Driver의 사용 범위

| 구간 | 실제 재사용 경로 | 촬영 전 분리할 시험 동작 |
| --- | --- | --- |
| 산악 | `FullMatchRelayReplay`의 실제 이동과 `MountainPoleRelayReplay.ReplayFromSpawn`의 E 입력 경로. | 단독 산악 Driver는 클라이언트를 그립으로 순간이동시키고 `UseRpc`를 직접 호출한다. 첫 교대 시험의 추가 충돌체도 실제 지형 근거에서 제외한다. |
| 다리 | `BridgeRelaySmoke.ReplayOutbound`의 실제 운반·설치·횡단과 정상 복로 경로. | 공급장·소켓 사전 배치, 설치 또는 붕괴 후 위치 복구, 합성 시험 상태를 별도 기록한다. 설치 승인 횟수와 지지면 수를 각각 수집한다. |
| 강 | `FullMatchRelayReplay`의 `riverDownstream`과 `RiverRelayReplay.ReplayCrossing`. | 아래 부두 배치는 준비다. 개인 뗏목 검사를 위한 시험 봉인 해제는 최초 획득 증거로 쓰지 않는다. |
| 성채·지하 | `CastleRelayReplay.ReplayFromGate`와 실제 역할·키패드·지하 이동 및 `underground-seal-and-pickup`. | 외부 방 직접 RPC, 오래된 revision 재전송 시험, 발판 위치 준비, 개발자 봉인 해제는 촬영 승인에서 제외한다. SH14는 두 캡처의 동일 revision 또는 순차 대안이 필요하다. |
| 회랑·하수도·PvP | 성채 이후 정상 복로 분기, `V3GameplaySmoke`와 집중 회랑·하수도·PvP Driver의 관측 경로. | `TryApplyCorridorShockServer` 직접 시험, 강제 복로 시작, 함정 준비 옵션 및 시험용 보석 지급과 실제 발동·피해·드롭을 따로 기록한다. |
| 결승 | `MountainReturnRelaySmoke.ReplayFromSummit`의 R 입력, `FullMatchRelayReplay.ReplayFinish`의 보석 소유자와 결과 대조. | `finish` 프리셋은 보석 배치 전 시험 봉인 단계를 사용한다. 실제 결승 승인·승자 관측과 준비 사실을 함께 기록한다. |

기존 배포 Developer Driver는 일반 구간의 두 피어를 60fps로 덮어쓴다. 별도 `Builds/V3TrailerGameplayCapture/`는 격리 링크에서 `-trailerProbeFps 30|60 -trailerProbeAlias A|B`를 받는다. 생산 닉네임 검증의 최소 길이에 맞춰 화면에는 `Player A` 또는 `Player B`를 사용한다. 기존 `DeveloperBuildSource.txt`는 기반 커밋을, 빌드 입력 해시와 EXE/관리 어셈블리 해시는 로컬 계측을 포함한 정확한 후보를 식별한다. 양 피어 CSV는 phase, action/gem revision, 슬롯과 관측 QPC·NGO 시간을 기록한다. 실제 서버 승인 순간, WGC에 나타난 프레임, 외형 팔레트와 승인 권리를 별도로 확인해야 한다.

집중 실행은 두 Player의 `-fullMatchRelay host|client`와 공통 `-fullMatchEvidence <새 로컬 경로> -fullMatchLink <구간> -twinAudioTrace`로 연결한다. `-trailerProbeAlias`의 A/B는 영상 인물이다. `-trailerCapePreview`는 Development 로컬 화면의 망토만 지정하며 서버 배정은 CSV에 남긴다. 선택할 쇼트는 `-trailerCuts <마커>`로 설정한다. 예를 들어 SH30의 링크는 `castle`, 마커는 `trailer-sewer-final-glyph`다. B의 `client-trailer-sewer-final-glyph-ready.txt`가 생기면 GDI `-RecordingSignal <증거 경로>/trailer-sewer-final-glyph-recording.txt`로 정상 입력 구간을 이어간다. 각 실행의 창 크기와 그래픽·믹서 값은 아래 Gate 설정을 사용한다. 산악·복로의 필요 계획 파일은 `Run-Relay.ps1`의 기본 경로를 재사용한다.

## 보존 및 편집 입력

작업 전후 1.0.0 일반·Developer 디렉터리와 두 ZIP 506개, 공식 이미지 39개의 SHA-256을 대조했다. SH01 180f/30fps, SH02 240f/60fps, SH10·SH12 각 150f/30fps의 원본과 기존 영수증·PTS·SHA-256을 다시 확인했다. [기존 Take ID와 SHA-256](TrailerCaptureSystem.md#확인한-테이크)

로컬 `Docs/Development/Trailer/V3/AdaptiveEditInputs.json`에는 4개 시네마틱, 35개 라이브, SH14 합성과 후속 SH41을 포함한 41개 슬롯이 있다. 실제 검증한 소스만 바인딩했고, 미승인 입력은 빈 상태로 표시했다. SH28은 기존 60f와 `SH28_MAIN`을 유지한다. 충격 링과 넉백을 기록하고 일반 함정 피해로 발생한 보석 드롭을 별도 연결 원본으로 검토한다. [샷 계획](TrailerStoryboard.md#sh28--회랑-충격-타일)

## 초기 1080p 성능 Gate

초기 1080p 시도는 미통과였다. Windows 11 Pro 빌드 26300, Ryzen 7 4700U, AMD Radeon 내장 그래픽 31.0.21924.61, D3D11, NVMe에서 측정했다. 인수 시 Windows의 가용 물리 메모리는 약 0.89GiB, D:의 여유는 약 139.67GiB였다. 두 Relay 피어 중 촬영 피어는 SDR 1920×1080, render scale 100%, VSync Off, Music 0%로 실행했다. 동반 피어는 640×360 Low, 30fps, Unity `-noaudio`를 사용했다. 각 검사는 8초 예열 뒤 15초를 목표로 했다.

| 진단 Take ID | 촬영 설정 | 실측 프레임 / PTS 구간 | 실측 fps | 66.7ms 이상 공백 / 최대 |
| --- | --- | ---: | ---: | ---: |
| `final-river-high-30` | 공동 뗏목 · High · 30fps 제한 | 203 / 14.856초 | 13.60 | 94 / 166.73ms |
| `final-river-ssao-downsample-30` | 공동 뗏목 · 100% · SSAO Downsample · 30fps 제한 | 173 / 14.772초 | 11.64 | 124 / 433.50ms |
| `final-river-high-60` | 공동 뗏목 · High · 60fps 제한 | 335 / 14.989초 | 22.28 | 63 / 133.39ms |
| `final-mountain-high-30` | 산기슭 실제 이동 · High · 30fps 제한 | 186 / 14.956초 | 12.37 | 116 / 283.44ms |

WGC 4개 네이티브 표본의 HWND 소유 PID, 실제 96 DPI, client bounds, 전경 HWND와 실제 WGC QPC를 저장했다. 표본 시퀀스의 전경 이탈은 0개다. PCM 패킷 시간 범위는 네 표본의 첫 영상 프레임에서 마지막 프레임까지 포함한다. 이 값은 클록 커버리지이며 실제 효과음과 화면 사건의 동기 오차는 미확정이다. 동일 타임스탬프가 발생한 짧은 비교 실행과 캡처 콜백 종료 크래시는 원시 진단으로 남겼다. 최종 네 표본은 수정된 recorder로 종료했다. 표본의 A/B 망토는 기존 게임 배정을 사용했으며 승인 시네마틱의 0·3 조합과 전체 원본의 연속성을 별도로 확인해야 한다.

네 진단 영상은 전체 디코드와 WGC QPC→MP4 PTS 대조를 통과했다. 디코드 흑색 구간과 인접 동일 프레임은 0개였다. PCM 피크는 −38.9~−5.0dBFS, 패킷 불연속·시각 오류 플래그는 0개였다. 진단에서 사용한 기존 믹서 값은 Master 50%, Gameplay SFX 0%, Ambience 48%, UI 81%, Character Voice 64%다. Music은 0%로 지정했다. Gameplay SFX가 0%여서 이 자료는 필수 효과음·A/V 사건 승인에 사용할 수 없다. 다음 Gate에서는 실제 SFX를 켜고 시작·끝 사건을 확인한다.

각 Take 폴더의 `media-validation.json`에 영상과 WAV의 전체 SHA-256, PTS 범위, 프레임과 패킷 검사 결과를 보존했다. 네 테이크의 BGRA는 7,440,076,800바이트, 인코딩 영상은 61,668,480바이트, WAV는 17,353,136바이트다. 별도 Development 시험 EXE와 게임 어셈블리의 식별자는 `capture-build-qpc-hashes.json`에 있고, 실제 계측 입력은 `capture-build-qpc-input.json`으로 대조한다.

Stock Developer의 공동 뗏목 표본은 FFmpeg WGC와 CPU x264에서 15초에 346프레임이었다. WGC에서 AMD AMF로 바로 전달했을 때 `SubmitInput` 오류 18, D3D11 NV12 변환에서는 텍스처 생성 오류 `80070057`을 관측했다. HWND를 지정한 `gdigrab`과 AMF NV12는 다른 실제 1080p 뗏목 표본에서 410프레임을 기록했다. 1.667초의 초기 공백과 후반 67ms 공백이 있어 진단용으로 유지했다. [FFmpeg WGC 9.1](https://raw.githubusercontent.com/FFmpeg/FFmpeg/n9.1/libavfilter/vsrc_gfxcapture_winrt.cpp) · [FFmpeg gdigrab 9.1](https://raw.githubusercontent.com/FFmpeg/FFmpeg/n9.1/libavdevice/gdigrab.c)

후속 `alt-river-gdi-clock`에서는 1080p 505프레임을 17.967초에 기록했다. 66.7ms 이상 공백은 7개이며, 최대 1.733초의 시작 지연 이후에도 67ms 공백이 5개 있었다. FFmpeg의 원본 epoch PTS와 Win32 wall/QPC 교차 표본을 함께 기록했고 오프셋 범위는 0.432ms 이하였다. 전경 HWND는 기록 중 하나였고, WASAPI PCM이 영상 구간을 포함했다. 효과음 사건을 통한 A/V 검증은 대기다. `gdi-measurements.json`에 출력과 WAV 해시 및 타임스탬프를 보존했다.

네 WGC 표본과 마지막 GDI 표본의 7초 대표 프레임을 `probe-review-grid.png`로 검토했다. 실제 산악 이동·공동 뗏목, Player A/B 가명과 HUD가 보였고, 검토 프레임에서 데스크톱·외부 앱·Relay 방 코드는 보이지 않았다. 화면 오른쪽 아래의 Development Build 표시는 제작 테이크에서 가독성·크롭 검토 또는 다시 촬영해야 할 항목이다. 이 확인 범위는 대표 5프레임이며 팀 재생 검토는 대기다.

2026-12-05의 초기 증거는 `Marketing/Working/Gameplay/`와 `Docs/Development/Trailer/V3/`에 있다. 이 초기 시도에서 승인한 라이브 테이크는 0개였다. 적응형 원본의 대표 Gate와 실제 편집 입력은 아래 실행 기록에 있다.

## 적응형 원본 재시험

원래 마스터는 1920×1080, 30fps, 3,300프레임, 110초다. 라이브 1080p·900p·720p 원본을 허용하고 Capture Manifest에 실제 크기를 기록한다. 900p·720p는 후속 편집에서 비율을 유지하며 Lanczos로 맞춘다. 실제 승인과 이동을 위한 트림은 원본 PTS로 선택한다. 시작 인코더 지연이나 사용하지 않는 핸들의 공백은 전체 보고서에 남기고 실제 채택 범위를 따로 검사한다.

기존 HWND `gdigrab`, FFmpeg NV12 → AMD AMF, WASAPI 프로세스 루프백으로 실제 공동 뗏목 8초급 표본을 비교했다. 촬영 피어는 100% render scale, VSync Off였다. 동반 피어는 640×360, Low 기반 그림자, 실제 render scale 50%, SSAO Off, 30fps, Master 0%였다. 50%는 Low의 67%를 조정한 Custom 설정으로 기록한다. 동반 카메라와 Canvas는 활성 상태로 유지했다. 기존 그래픽 시험의 제출 억제는 고정 렌즈를 전제로 하므로, 움직이는 피어의 카메라 기준 입력까지 확인하기 전에는 적용하지 않는다.

| 원본 / SSAO | Player 제한 | 시작 1초 이후 캡처 fps | 66.7ms 이상 공백 / PTS 중복·역행 |
| --- | ---: | ---: | ---: |
| 1600×900 / Low | 30 | 30.00 | 1 / 2 |
| 1600×900 / Low | 60 | 30.00 | 1 / 1 |
| 1600×900 / Off | 30 | 30.00 | 0 / 0 |
| 1600×900 / Off | 60 | 29.71 | 14 / 13 |
| 1280×720 / Low | 30 | 30.00 | 0 / 1 |
| 1280×720 / Low | 60 | 25.84 | 29 / 18 |
| 1280×720 / Off | 30 | 30.00 | 0 / 0 |
| 1280×720 / Off | 60 | 30.00 | 0 / 0 |

900p SSAO Off·30fps를 대표 재검증에 사용한다. 720p Off·30fps도 짧은 비교에서 통과했다. 전 표본의 시작 지연과 GDI 원본 패킷 간격은 `adaptive-matrix.json`에 있다. 짧은 비교의 인코더 PTS는 1/30 단위로 양자화됐으므로 실제 GDI 패킷 간격과 별도로 집계했다. 900p Off·30fps의 사용 후보 구간에서 GDI 원본 최대 간격은 46.781ms였다. 대표 재검증은 1ms 인코더 PTS, 원본 UTC→QPC 교차 측정, WASAPI 패킷 QPC를 남긴다.

GDI 검증은 `Validate-TrailerGameplay.ps1 -Gdi -Take <경로> -TrimFirstFrame <프레임> -TrimEndFrameExclusive <프레임>`을 사용한다. 폴더의 `sample.mkv`, `capture-window.json`, FFmpeg `-debug_ts` 로그 `capture.log`, Win32 QPC/FILETIME 브래킷 `wall-qpc.csv`, `field.wav` 및 `audio-clock.csv`가 입력이다. 출력 PTS의 원본 대비 1ms 매핑과 전체 디코드를 확인한 뒤 실제 편집 구간의 공백·인접 동일 프레임을 따로 집계한다. 영상은 `-fps_mode passthrough -enc_time_base 1:1000`을 사용한다. 결과는 기술 검수이며 게임 사건 A/V와 화면 검토는 별도다.

`Capture-TrailerGameplay.ps1 -Mode Gdi -Shot SH11 -TakeId <ID> -PlayerId <PID> -NativeTools Docs/Development/Trailer/V3`는 준비된 실제 Player의 borderless client와 WASAPI를 함께 기록한다. 촬영 창을 `-force-d3d11 -force-d3d11-bitblt-model`로 실행한다. 집중 Driver가 기록 대기 파일을 사용할 때는 `-RecordingSignal`로 해당 Replay의 새 파일을 지정한다. GDI 원본은 `-Mode TagGdi -Take <경로>`로 비디오 스트림을 다시 인코딩하지 않고 색상 태그를 기록하고, 검증 시 `-TaggedGdiVideo`를 지정한다.

대표 재검증에서는 Master 100%·Music 0%·Gameplay SFX 100%·Ambience 100%·UI 81%·Character Voice 64%를 실제 실행 로그로 확인한다. 별도 Development 캡처 빌드는 기존 Relay 흐름과 집중 회랑·결승 사전 배치 경로를 사용한다. 결과 표본의 준비는 정상 결승과 분리해 기록한다. 실제 E 획득, 보석 소유, 물리 이동, 정상 결승과 양 피어의 관측 로그를 대조한다.

같은 실제 900p 뗏목 진행에서 5초씩 처리를 순차 비교했다. FFmpeg의 user+system CPU 시간은 `gdigrab` 패킷 복사 0.734초, BMP 디코드·NV12 변환까지 1.563초, AMF 포함 1.984초, 파일 쓰기까지 1.969초였다. 각 단계는 각각 150·150·149·149프레임을 기록했다. 이 측정은 GDI 획득과 화면 복사를 합산하며, 개별 GPU 복사 시간과 디스크 지연을 따로 확정하지 않는다. FFmpeg 최고 RSS는 36–82MiB, 실행 중 가용 RAM은 약 1,263–1,310MiB였다. Unity는 별도 로그에서 두 피어의 프레임과 GPU·Present 대기를 보고한다. [캡처 도구](../../Tools/Marketing/Capture-TrailerGameplay.ps1)

첫 결과 재검증은 실제 정상 결승 및 WASAPI 효과음이 확인됐지만 새 실행 경로에서 표시된 Windows 보안 안내가 화면을 가렸다. 해당 표본 영상은 제외했다. 효과음 원본과 PCM의 상관 매칭으로 `GemPickup`과 `Win`을 확인했고, 게임의 재생 호출부터 PCM 접점까지 각각 131.84ms와 138.50ms였다. 이 숫자는 화면·음향 동기 오차가 아니다. 기존 촬영 전용 실행 경로에서 가림을 검사한 뒤 다시 측정한다. 일반·Developer 배포본과 Windows 규칙은 변경하지 않는다.

기존 촬영 경로의 기본 Flip 모델은 가림이 없어도 GDI에서 갱신되지 않은 화면을 전달했다. 해당 결과 영상의 프레임 수와 PTS만으로 결승을 승인할 수 없었다. 촬영 피어의 런타임 인자 `-force-d3d11-bitblt-model`만 바꾼 900p 재시험에서는 실제 보석 획득 이펙트와 결승 전환, Player B 승리 카드를 확인했다. 동반 피어·배포 설정과 Windows 규칙은 그대로 유지했다. [Unity의 D3D11 스왑체인 설정](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerSettings-useFlipModelSwapchain.html)

BitBlt 결과 표본에서 최초 보석 이펙트는 원본 f69, 게임 HUD가 사라지는 결승 전환의 첫 관측은 f349였다. 실제 PCM의 `GemPickup`·`Win` 원본 상관 매칭은 각각 0.8914와 0.9942였다. 화면 대비 원음 지연은 61.61ms 및 64.78ms이며 두 관측 차는 3.17ms였다. 오디오 재생을 영상 대비 3,033샘플(48kHz) 앞당기는 바인딩을 적용하면 두 잔차는 −1.58ms와 +1.59ms다. WASAPI 원본은 수정하지 않았다. 이 바인딩을 다른 테이크에 그대로 적용하지 않고 각 원본의 화면·음향 접점을 대조한다. `adaptive-bitblt-result-900/av-alignment.json`에 원본 프레임, 샘플, QPC, 보정 근거를 기록했다.

### 선택 설정의 대표 Gate

촬영 피어 **1600×900·100%·SSAO Off·30fps·VSync Off·D3D11 BitBlt**와 HWND `gdigrab`/NV12/AMD AMF를 채택했다. 640×360·50%·SSAO Off·30fps·Master 0% 동반 피어의 실제 리플레이와 Relay 상태를 유지했다. 네 표본에서 전체 디코드, 유효 GDI PTS 매핑(최대 0.50ms 잔차), 실제 움직임·활성 가시/화염/붉은 위험 표시와 결과 카드를 확인했다. 66.7ms 이상 공백은 각 파일 시작 1개로 실제 검수 구간에서 제외했다. 활성 회랑의 초기 대기 정지 구간은 2.27초까지로 별도 기록했다.

| Take | 실제 원본 | 평균 캡처 fps | 검수 구간의 장시간 공백 / 동일 디코드 프레임 | PCM 피크 |
| --- | ---: | ---: | ---: | ---: |
| `adaptive-bitblt-mountain-900` | 569f / 18.970초 | 29.94 | 0 / 0 | −23.1dBFS |
| `adaptive-bitblt-river-900` | 569f / 18.970초 | 29.94 | 0 / 0 | −20.5dBFS |
| `adaptive-bitblt-corridor-900` | 568f / 18.973초 | 29.88 | 0 / 0 | −13.4dBFS |
| `adaptive-bitblt-result-900` | 809f / 26.968초 | 29.96 | 0 / 0 | −16.4dBFS |

진단 결과 영상의 색상 태그는 별도 확인 대상으로 남겼다. 제작 테이크는 변환과 실제 색상 태그를 기록하고, 원본별 동기·망토 연속성·시각 검토를 거쳐 승인한다. 이 네 표본은 승인 쇼트 수에 포함하지 않는다. 별도 실행 빌드의 EXE·어셈블리 해시는 `adaptive-build-hashes.json`과 각 실제 마커 로그에 연결된다. 실행 후보는 `Builds/V3TrailerGameplayCapture/`를 재사용했고, 이전 캡처 전용 빌드는 `Builds/V3TrailerGameplayCapture-Intake/`에 보존했다.

### 내부 편집 입력

| sourceKey | 실제 Take | 디코드 프레임 [in, out) | 오디오 앞당김 |
| --- | --- | ---: | ---: |
| `SH03_MAIN` | `adaptive-preview-pole-side-900` | [61, 151) | 4,841 samples |
| `SH04_MAIN` | `adaptive-pole-rotation-0119` | [403, 523) | 5,222 samples |
| `SH05_MAIN` | `adaptive-pole-swap-0119` | [112, 202) | 5,735 samples |
| `SH06_MAIN` | `adaptive-pole-swap-0119` | [187, 307) | 5,735 samples |
| `SH07_MAIN` | `adaptive-preview-bridge-side-900` | [65, 155) | 5,686 samples |
| `SH08_MAIN` | `adaptive-preview-bridge-side-900` | [155, 245) | 5,686 samples |
| `SH09_MAIN` | `adaptive-bridge-return-b-0043` | [64, 184) | 6,469 samples |
| `SH11_MAIN` | `adaptive-live-sh11-retry-235518-4` | [132, 222) | 3,326 samples |
| `SH13_MAIN` | `adaptive-castle-a-0036` | [260, 320) | 6,613 samples |
| `SH15_MAIN` | `adaptive-castle-b-0036` | [131, 191) | 5,014 samples |
| `SH16_MAIN` | `adaptive-castle-b-0036` | [61, 151) | 5,338 samples |
| `SH17_MAIN` | `adaptive-cavern-b-0109` | [628, 718) | 5,268 samples |
| `SH18_MAIN` | `adaptive-cavern-b-0109` | [718, 808) | 5,268 samples |
| `SH19_MAIN` | `adaptive-cavern-a-0109` | [76, 226) | 5,650 samples |
| `SH20_MAIN` | `adaptive-preview-seal-900` | [12, 102) | 5,916 samples |
| `SH21_MAIN` | `adaptive-preview-seal-900` | [102, 162) | 5,916 samples |
| `SH22_MAIN` | `adaptive-preview-seal-900` | [171, 261) | 5,916 samples |
| `SH23_MAIN` | `adaptive-tracked-corridor-retry-0029` | [149, 209) | 5,534 samples |
| `SH24_MAIN` | `adaptive-tracked-corridor-retry-0029` | [255, 300) | −712 samples |
| `SH25_MAIN` | `adaptive-corridor-angle-0142` | [120, 165) | 5,661 samples |
| `SH26_MAIN` | `adaptive-tracked-corridor-retry-0029` | [299, 344) | 5,528 samples |
| `SH27_MAIN` | `adaptive-corridor-early-0150` | [420, 465) | 6,166 samples |
| `SH28_MAIN` | `adaptive-corridor-shock-0202` | [263, 323) | 3,907 samples |
| `SH29_MAIN` | `adaptive-corridor-early-0150` | [347, 407) | 6,166 samples |
| `SH30_MAIN` | `adaptive-sewer-framed-0205` | [82, 172) · 권장 `[76, 121)` + `[160, 205)` | 4,862 samples |
| `SH31_MAIN` | `adaptive-sewer-live-0119` | [288, 378) | 4,641 samples |
| `SH32_MAIN` | `adaptive-pvp-strike-0119` | [32, 92) | 6,596 samples |
| `SH33_MAIN` | `adaptive-pvp-resist-0119` | [67, 127) | 4,934 samples |
| `SH34_MAIN` | `adaptive-pvp-throw-0119` | [65, 125) | 5,029 samples |
| `SH35_MAIN` | `adaptive-pvp-strike-0119` | [98, 218) | 6,596 samples |
| `SH36_MAIN` | `adaptive-solo-rafts-0119` | [321, 381) | 3,091 samples |
| `SH37_MAIN` | `adaptive-collapse-b-0109` | [105, 150) | 3,834 samples |
| `SH38_MAIN` | `adaptive-launch-high-0109` | [81, 141) | 2,218 samples |
| `SH39_MAIN` | `adaptive-live-finish-235838-2` | [321, 351) | 3,618 samples |
| `SH40_MAIN` | `adaptive-live-finish-235838-2` | [360, 405) | 3,618 samples |

SH03은 두 실제 E 결합과 초기 공동 이동을 A 시점에서 보여준다. B는 원경에 작게 보인다. SH04의 A는 실제 피벗을 유지하고 B는 최고 약 40°까지 올라간 막대의 반대쪽에서 상단으로 내려온다. SH05에서는 B쪽 접촉 입자 f166과 실제 서버 revision 4에 따른 역할 HUD f187을 확인했다. SH06은 같은 B 시점의 실제 교대 뒤 다음 막대 들기를 사용한다. 들어 올리는 반대편 A는 이 구도의 대부분에서 프레임 밖에 있다.

SH11은 부두 시작 배치 뒤 A와 B가 실제 공동 뗏목에 올라 노를 젓는 대체 구간이다. 보이는 노젓기 위상과 실제 `RaftStroke` PCM을 두 지점에서 대조했다. SH39·40은 결승 근처 시험 배치 뒤 B가 실제 E로 보석을 얻고 걸어서 결승을 승인받은 동일 경기의 원본을 공유한다. B 승자는 두 피어에서 일치했다. 이 결승 준비는 SH22의 첫 획득 증거에 사용하지 않는다. 두 테이크 모두 실제 생산 팔레트 A=0, B=3 배정을 확인했다.

SH07·08 재촬영에서 마우스로 실제 A의 3인칭 각도를 조정했다. 두 손잡이와 전진, 기존 지지면이 늘어난 f169 및 HUD의 1/13 표시 f171을 확인했다. 같은 원본의 두 번째 설치까지 효과음과 화면을 대조한 보정 후 최대 잔차는 16.68ms였다. 원본의 66.7ms 이상 공백 2개는 두 채택 구간 앞에 있다. SH09는 별도 경기에서 실제 13회 설치 결과를 양쪽 피어가 승인하고 B 시점에서 A와 B가 완성 다리 끝을 함께 건너는 정상 원본이다. 같은 원본의 복로 붕괴 후보에는 A의 보석 소유가 보여 SH37에는 연결하지 않았다.

SH13은 A1의 정상 진입과 역할 HUD가 보이는 범위를 사용하고 두 피어의 실제 방 선택을 기록했다. SH15에서 B의 첫 발판 상판은 f152에 내려갔고 실제 승인음이 PCM에 있다. SH16의 B는 실제 숫자키 입력과 확인을 거쳤고 f78에 모달이 사라졌다. 양쪽 실제 개방 승인은 별도 로그로 확인했다. 공개용 편집에서 f61–77의 키패드 숫자 표시와 하단 개인 번호 안내를 가리는 좌표는 원본 바인딩에 있다. 원본은 팀 내부 검토 대상으로 보관한다.

SH17·18은 기존 지하 집중 준비점에서 두 피어가 독립적으로 역할을 승인받고 실제 첫 그룹, B의 점프와 착지를 기록했다. B0 위치와 첫 25초 카운트다운은 원본 f670부터 보인다. SH19는 별도 실제 경기에서 B의 상대 스위치와 A의 용암 위 점프 및 안정 착지를 기록했다. 촬영 준비는 지하 입구의 격리 배치까지만 적용했다.

SH20–22는 성채 앞에 준비 배치한 한 Relay 경기에서 실제 성채·지하를 지나 연속 촬영했다. f29에 공동 참여 2/2, f102에 제단 개방, f103에 승인 배너, f104에 개방 VFX가 보인다. 서버는 2.5초 유지 조건을 적용한다. SH20의 시작 전 핸들은 0.569초였고, 채택 범위에 실제 참여 전환과 유지가 포함된다. 제단이 열린 뒤 양 피어에서 gem revision 1을 관측했다. A의 첫 실제 E 획득과 Return 전환에서 gem revision 2 및 action revision 6을 관측했다. 로컬 원본 f177에서 A에 보석이 붙고 f178에서 복로 배너가 보인다. SH22의 로컬 획득 f177은 원본 6.067980초이며 편집 바인딩에서 마스터 f2016에 고정한다. 실제 봉인음과 획득음의 보정 뒤 잔차는 −9.21ms와 +9.20ms였다.

SH23·24는 A가 실제 보석을 든 정상 회랑에서 가시 타일 6(epoch 1, revision 9)과 화염 타일 27(epoch 1, revision 10)을 피해 가는 원본을 공유한다. 가시는 f180에서 붉은 활성 윤곽이 보이고, 화염은 f285에 기둥 옆으로 보인다. 테이크 뒤쪽 프레임 공백은 두 채택 구간 밖에 있다. 각 효과음에 맞춘 바인딩을 따로 적용했다.

SH25의 벽 발사구는 타일 130, epoch 1, revision 16이고 실제 투사체 233·234를 기록했다. A가 움직이는 동안 원본 f156과 f163에 화살이 전경을 지난다. SH26의 타일 18은 epoch 1, revision 10이며 f310부터 낙하체가 보이고 f332에서 착점에 닿는다. SH27은 epoch 1, revision 12 타일 95의 전조와 서버 지지면 제거를 확인했다. 열린 틈의 붉은 경계는 f450에서 읽힌다. SH29는 epoch 1, revision 12의 타일 76·86에서 실제로 회전하는 칼날과 A의 회피를 보여준다. 밀도와 콜라이더는 생산 규칙을 따랐다.

SH28은 이미 정상 스케줄에 올라 있는 충격 타일을 향해 일반 이동하는 집중 테이크다. 타일 64(epoch 1, revision 11)가 승인된 뒤 f292의 붉은 경계·파란 링과 A의 약 4.35m 이동이 보인다. 그동안 보석 revision 2와 A의 소유가 유지됐다. 약 4.77초 뒤 다른 타일 121(revision 16)의 화살 285가 실제로 A에게 닿았다. f433에 보석이 떨어졌고 A의 실제 E 재획득은 f434의 revision 4에서 보인다. 같은 원본에 독립된 두 인과가 있다. 60f 기본 트림과 함께, 실제 충격 40f `[271, 311)` 및 이후 화살·드롭·재획득 20f `[423, 443)`의 선택 바인딩을 남겼다. 파일 중간의 공백 두 개는 두 사용 범위 밖에 있다.

SH30의 첫 원본은 B의 머리가 발판을 가렸다. 재촬영에서는 왕로의 실제 문양 기록을 사용했고, B가 마지막 E를 눌러 f84의 녹색 승인과 안내를 기록했다. 양쪽 철문이 정상 승인 뒤 비활성화된 로그를 대조했다. 같은 원본의 실제 승인 45f와 열린 아치 통과 45f의 순차 바인딩을 권장한다. 승인음과 뛰는 발의 접점을 실제 PCM에서 대조했고, 트림에 전체 문양 순서는 보이지 않는다. SH31에서 B는 정상 승인 뒤 마른 턱에서 젖은 수로로 걷고 스프린트한다. 18m 습윤 진입 표본에서 실제 감속을 확인했고, 오디오 로그에서 수로의 물과 드립 스트림 재생을 확인했다. 채택 구간의 WASAPI PCM에는 현장음과 두 발 접점이 있다.

SH32·35는 같은 실제 B 공격 테이크에서 f45의 타격과 A 보석 드롭, f110의 실제 B E 획득 및 소유 HUD를 기록했다. SH33에서 A의 반복 F 저항 뒤 f125에 정상 잡기가 풀렸다. SH34는 별도 실제 잡기의 충전 후 f110 방출을 기록했다. SH36은 정상 개인 뗏목 두 척의 탑승을 양쪽 로그에서 확인했다. 선택한 대체 구간에는 보석을 소유한 B가 빗속에서 개인 뗏목을 조향해 장애물을 피하는 장면이 들어간다.

SH37의 교체 소스는 B가 실제 E로 보석을 얻은 뒤 정상 복로 다리를 건넌 별도 경기다. 원본 f109에서 주황 전조, f124에서 제거된 발판, f138에서 B의 실제 점프가 보인다. SH38의 소스는 실제 R 충전과 B 옆에 일부 보이는 유효 예측 링, f115 발사, f189 자연 착지를 함께 보존한다. 60f 트림에는 충전과 발사가 들어가고, 자연 착지는 후속 편집의 선택 원본으로 남겼다.

망토 연속성은 실제 생산 팔레트 또는 별도 Development Player의 로컬 A=0·B=3 기록에 근거한다. 서버가 실제 배정한 팔레트도 각 영수증에 있다. 여러 실제 경기에서 필요한 구간을 따로 촬영했고, 같은 원본을 공유하는 컷에는 해당 경기와 실제 이벤트를 일치시켰다.

GDI RGB를 BT.709 제한 범위 NV12로 변환한 뒤 인코더가 누락한 sRGB 전달·709 원색 태그를 SPS 리먹스로 기록했다. 리먹스 이전과 이후 전체 디코드 프레임 해시와 시간축은 일치했다. 영상·PCM SHA-256, 실제 PTS와 WAV 인·아웃은 각 `Marketing/Footage/<Shot>/<Take>/CaptureManifest.json` 및 `EditBinding.json`, 41개 슬롯의 `Docs/Development/Trailer/V3/AdaptiveEditInputs.json`에 있다. `Capture-TrailerGameplay.ps1 -Mode ListVerified`로 검증된 입력을 조회한다. Development Build 하단 표시는 최종 공개 검토 전 크롭·가림 확인 대상이다. 팀 전체 재생과 공개 권리는 대기 상태다.

재촬영에는 같은 Shot과 새로운 `TakeId`를 사용한다. 기술 검수된 교체 테이크는 `Capture-TrailerGameplay.ps1 -Mode UseTake -Shot <Shot> -TakeId <Take>`로 지정한다. 도구는 승인 영수증, 실제 미디어 SHA-256, 트림 길이와 고정 이벤트를 대조한 뒤 편집 목록의 해당 입력만 수정한다. SH14는 합성 바인딩과 두 영수증의 실제 동일 승인도 확인한다.

### SH14 동일 승인 순차 편집 원본

`adaptive-castle-framed-0054`의 두 피어는 같은 Relay 경기, 성채 1단계의 송신 revision 2를 관측했다. A의 실제 E 입력은 영상 f219와 f220 사이였고 첫 승인 표시는 A f222에 나타났다. B의 동일 수신이 영상에 처음 나타난 f246은 B 로컬 복제 관측에서 43.2ms 뒤다. 이 값은 렌더링과 샘플링이 포함된 관측 차이며, 공통 QPC에서 실제 A의 입력·서버 승인 관측·B 복제 관측·영상 프레임을 각각 기록했다.

A는 1600×900 GDI/AMF, B는 640×360의 HWND 전용 백그라운드 WGC로 기록했다. B의 전체 원본은 약 25.5fps였고, 사용 구간에는 66.7ms 이상 공백이 없으며 실제 문양의 첫 표시가 포함됐다. 기획 Manifest의 같은 승인 순차 편집 대안으로 A 36f와 B 54f를 f1290–1379에 바인딩했다. A 입력은 f1302에 맞춘다. A의 WASAPI PCM을 공유하며 생산 문양 송신에는 별도 고유 효과음이 없어서 입력 시각과 실제 PCM 커버리지를 각각 기록했다. B의 양옆 문양을 가리는 좌표와 원본 PTS는 `Marketing/Footage/SH14/adaptive-castle-framed-0054/CompositeBinding.json`에 있다. 최종 합성과 공개 검토는 대기 상태다.

## 제작 검수 결과

라이브 35개와 SH14 양편의 37개 `sourceKey`를 검증했다. 고유 영상 27개와 PCM 26개는 1,171,312,961바이트다. 900p 전체 원본은 평균 28.51–29.95fps다. 채택한 기본 라이브 트림은 27.74–30.24fps이고 66.7ms 이상 공백, 인접 동일 프레임, PTS 역행은 없었다. 가장 낮은 트림은 SH26의 45f 낙하 구간이다. 실제 동작 프레임과 가시 이벤트를 유지했다. `Docs/Development/Trailer/V3/adaptive-accepted-hashes.json`에 각 바인딩의 원본 해상도, Take ID, 영상·PCM SHA-256, PTS와 원본 공백 위치가 있다. 테스트 또는 가려진 구간의 원본은 로컬에 보존했다.

효과음과 대응 화면 프레임을 대조한 바인딩의 최대 잔차는 SH31에서 27.014ms였다. SH14의 고유 송신음 대신 같은 경기의 입력·수신 QPC와 실제 필드 PCM을 검증했다. 조기 승인 테이크의 정확한 카메라 월드 좌표는 기록되지 않아 영수증의 실측 영상과 시점 설명을 사용한다. 후속 계측 테이크는 실제 카메라 자세와 시야각을 기록한다. 팀 재생, 최종 가림 확인 및 공개 권리 승인은 대기 상태다.
