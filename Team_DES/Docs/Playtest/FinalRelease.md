# Twin Edge 1.0.0 최종 Windows 배포

## 산출물과 출처

두 에디션은 V3-INTEGRATION을 통과한 생산 커밋 `9f7629df3533e3719c0f23968669eb922c05bba3`에서 빌드했다. 배포 준비 당시 로컬 `HEAD`, `origin/main`, 실제 원격 `main`이 이 커밋으로 일치했다. 후속 배포 문서 커밋은 이 문서를 추가한 커밋이며 Assets·Packages·ProjectSettings·Tools의 빌드 입력은 생산 커밋과 같다. Unity 내부 `0.1.0` 및 V3 파일 식별자는 승인 입력을 유지했다. 패키지명과 `ReleaseSource.txt`의 배포 버전은 `1.0.0`이다. [최종 통합](FinalIntegration.md)

| 에디션 | 로컬 실행 파일 | 로컬 ZIP | ZIP 바이트 | 파일 수 | ZIP SHA-256 |
| --- | --- | --- | ---: | ---: | --- |
| 일반 | `Builds/TwinEdge-v1.0.0-Windows-x64/V3Gameplay.exe` | `Builds/TwinEdge-v1.0.0-Windows-x64.zip` | 124,234,939 | 250 | `C43A56EB43CD9CBC4D5EA77BBBAF3A0A3D118BE5FFD87D3A6E470996EC5EC248` |
| Developer | `Builds/TwinEdge-v1.0.0-Developer-Windows-x64/V3Gameplay.exe` | `Builds/TwinEdge-v1.0.0-Developer-Windows-x64.zip` | 150,612,099 | 254 | `3BCF0ADBDC19CD128B7096E0518AF85BBD2A3CCA321645CBF5F1A67E2579478E` |

Unity 6000.3.27f1, Windows x64, Mono, URP. 기존 Library와 Editor job worker 1개로 일반 `BuildOptions.None`과 Developer `BuildOptions.Development`를 순서대로 빌드했다. 두 ZIP은 판별에 필요한 안내와 고지, 전체 런타임을 포함한다. Unity 디버그 심볼과 DoNotShip, 이전 배포·시험 로그를 제외했다. CRC와 경로 목록을 검사하고 전체 파일을 실제 압축 해제해 원본의 파일 크기와 SHA-256에 대조했다. [빌드 도구](../../Assets/Game/Gameplay/Editor/GameplayFoundationSetup.cs)

## 일반 Player

1. Windows x64에서 ZIP의 모든 파일을 쓰기 가능한 폴더에 풉니다. `V3Gameplay.exe`를 더블클릭합니다. 주변 런타임 폴더와 파일을 함께 유지합니다.
2. 인터넷에 연결한 상태에서 각자 닉네임을 입력합니다. 방장이 **방 생성**을 누르고 코드 복사 버튼으로 공유합니다. 상대는 **방 참여**에 코드를 넣습니다.
3. 참가자가 **준비**를 누르고 방장이 **게임 시작**을 누릅니다. 방장이 방을 닫았으면 새 방 코드로 다시 참가합니다. 두 사람이 결과 화면에서 재경기에 동의하면 같은 방에서 다시 준비합니다.

| 입력 | 동작 |
| --- | --- |
| 마우스 / WASD | 시점 / 이동 |
| 왼쪽 Shift / Space | 달리기 / 점프 |
| E | 막대, 뗏목, 퍼즐, 보석 등 상호작용 |
| M / V / Esc | 전체 지도 / 1·3인칭 전환 / 경기 메뉴와 상호작용 취소 |
| 왼쪽 클릭 / F | 복로 공격 / 잡기·던지기·저항 |
| R 누르기·떼기 | 복로 산악 발사 충전·발사 |

왕로에서는 함께 막대를 조작해 산을 오르고 목재를 나르며 다리를 완성한 뒤 함께 뗏목을 젓습니다. 성채에서는 각자 비어 있는 A/B 방을 선택하고 첫 조작 전에 교대할 수 있습니다. 문양을 상대에게 보내고 자신의 방 키패드를 풉니다. 지하에서는 성채 역할과 별개로 비어 있는 시작 발판 A0/B0를 밟아 A/B의 경로를 고릅니다.

협동 발판과 공동 봉인을 통과한 뒤 E로 보석을 얻으면 복로가 시작됩니다. 활성 회랑 또는 문양 하수도를 골라 진행하고 합류 뒤 개인 뗏목, 붕괴 다리와 산악을 통과합니다. 보석을 가진 채 산길 입구 쪽 결승 구역에 도달하면 승리합니다.

메인 메뉴 또는 **Esc → 설정 → 그래픽**에서 낮음·중간·높음, 해상도 비율, 그림자, SSAO 끄기·낮음·높음, FPS 제한·표시와 VSync를 조절합니다. 화면 탭에서 1·3인칭 FOV, 조작·연출 탭에서 시점별 감도와 흔들림, 사운드 탭에서 6개 볼륨을 조절합니다. [그래픽 설정](../Architecture/GraphicsSettings.md)

## Developer Player

ZIP 전체를 풀어 같은 이름의 EXE를 바로 실행합니다. 경기 중 **F3**은 개발 메뉴, **F4**는 성능 오버레이입니다. 일반 Player에서 F3/F4 개발 UI와 자동 시험 Driver는 제외됩니다. 일반 Host의 생산 서버는 현재 Developer Client에 대한 권한 승인과 철회를 지원합니다. Developer Host는 자신과 Developer Client의 권한을 각각 관리합니다. 권한의 기본값은 거부이며 재입장과 재경기에서 다시 승인합니다.

승인된 Developer 참가자는 저장 지점 배치, 성채·봉인 시험 준비, 복로 보석·드롭, 체크포인트 부활, 스태미나·PvP/회랑 피해 보호와 함정 시험 설정을 사용할 수 있습니다. 서버는 현재 연결, 슬롯과 경기를 검증하며 명령을 사용한 경기를 시험으로 표시합니다. 로컬 오버레이, 디버그 그리기, 송신 시뮬레이션과 성능 기록은 해당 프로세스에서 실행합니다. [권한과 개별 명령 범위](../Architecture/DeveloperTools.md)

F3 성능 탭에서 기록을 시작하고 중지·내보내기를 선택합니다. Windows 기본 데이터 위치는 `%USERPROFILE%\AppData\LocalLow\DefaultCompany\MyGame\`입니다. `Player.log`는 이 폴더에, `frames.csv`와 `summary.txt`는 `DeveloperCaptures/<UTC>-<GUID>/`에 저장됩니다. 인증 정보와 방 코드는 공유 전에 가립니다.

## 실제 검증

| 직접 검사 | 결과 |
| --- | --- |
| 압축 해제본 무인자 부팅 | 두 EXE를 각 압축 해제 위치에서 별도 인자 없이 실행했다. 메인 메뉴, D3D11 및 정상 종료를 확인했다. |
| 일반 Host / 일반 Client | D3D11 DTLS Relay, 닉네임, 준비·시작, 이동, M·V, F3/F4 부재. Host 종료를 상대가 관측했고 같은 Client가 새 Host 방에 참가했다. |
| 일반 Host / Developer Client | 같은 Relay에서 준비·시작, 에디션별 F3/F4, 기본 거부, 일반 Host 승인, Developer Client의 상대 이동과 일반 피어의 복제, 권한 철회 후 차단. |
| Developer Host / 일반 Client | 같은 Relay에서 준비·시작, 에디션별 F3/F4, Developer Host 자체 승인과 서버 이동, 권한 철회 후 차단. |
| Developer Host / Developer Client | 최종 두 피어 종료 0/0. 기본 미승인 서버 요청 거부와 양쪽 슬롯별 승인, 양쪽 명령, 철회·재입장·재경기, F4 및 CSV 내보내기. |
| 일반 설정 | 실제 UI에서 프리셋, SSAO 끄기·낮음·높음, 프레임 제한·표시 및 VSync, 1·3인칭 FOV와 감도, 연출·흔들림, Master 14% 저장을 확인했다. |
| Developer 설정과 오디오 | 두 피어 설정 회귀 종료 0/0. 프리셋·SSAO, 시점과 카메라, 여섯 사운드 값과 재입장을 확인했다. 최종 Developer의 WASAPI 48kHz 기준 신호 18개 창에서 50% 볼륨 출력은 각 버스 100%의 0.4974–0.4998이었다. |
| 생산 프로토콜 | 양쪽 NGO 변수와 RPC 등록 IL 1,590개 및 Relay DTLS 기본값 일치. 일반은 공통 서버 승인과 명령 처리를 포함하고 개발자 UI·Driver를 제외한다. 호환 검증 대상은 1.0.0의 두 에디션이다. |

혼합 시험의 기본 미승인과 철회 후에는 실제 UI에서 명령 적용이 차단됐다. 미승인 요청에 대한 직접 서버 응답은 Developer/Developer 시험으로 확인했다. 초기 네이티브 시도는 Windows 방화벽 안내의 입력 가로채기와 F4 캡처 판정 때문에 중단됐다. 후속 실행에서는 해당 안내를 닫고 방화벽 허용 규칙 추가 없이 Relay를 사용했다.

### 통합 전체 경기와 현재 빌드

| 경기 | 실제 복로 | 양쪽 정지 시간 | 승자 | Host / Client 종료 |
| --- | --- | ---: | --- | --- |
| Full1 | Host 활성 회랑, Client 하수도 | 2,389.656936초 | Client 1 | 0 / 0 |
| Full2 | 양쪽 활성 회랑 | 2,344.280910초 | Host 0 | 0 / 0 |

승인 생산 경로의 Git 바이너리 패치 SHA-256은 `1B0EC345CC568C84E4E6E1EF3089D524538061D469428FE221E2D24A4CF08D07`이다. 빌드 직전·직후의 `Assets/`, `Packages/`, `ProjectSettings/`, `Tools/`에서 생산 커밋과 일치했다.

| 에디션 | 후보 14 및 배포 EXE SHA-256 | 후보 14 및 배포 게임 어셈블리 SHA-256 |
| --- | --- | --- |
| 일반 | `F083B0E879A9298CDCF9933A8F3B4F2B013E13F7D3E51221FC0D756B79E28807` | `7DB6EE80B5563401CD7BE34DA5736CB0588CD41088D9E160DE1F5A328263EB8F` |
| Developer | `93043E47ABFCE89AE9D048DBF34108E101EDB367150E6203E0BCEE27CD5A623D` | `35FE34D414520ED66E81F8E28473CCA583CB80CEAAB4CDBC87F150D36ED19D94` |

런타임에서 달라진 항목은 Unity 빌드 및 Developer PlayerConnection GUID, 일반 Player의 Unity 성능 테스트 TextAsset 두 개의 저장 순서와 이에 맞춘 ResourceManager 참조, Developer Burst DLL의 COFF·CodeView 타임스탬프 및 심볼 GUID다. 저장 씬과 나머지 비교 대상 런타임은 일치했다. 전체 경기는 검증된 통합 실행을 인계했고, 새 패키지에서 위 직접 검사를 다시 수행했다. [통합 전체 경기의 실제 입력과 한계](FinalIntegration.md#실제-전체-경기)

## 라이선스와 전달 범위

- Noto Sans KR의 저작권과 OFL 1.1 전문, 기존 CC0 음원의 출처·저자와 CC0 전문, Twin Edge 합성 하수도 물방울 음원의 제작 기록을 각 ZIP에 포함했다. [OFL](https://openfontlicense.org/open-font-license-official-text/) · [CC0](https://creativecommons.org/publicdomain/zero/1.0/) · [음원 고지](../../Assets/Game/Audio/AudioCredits.txt)
- 패킹 목록의 KayKit 입력은 Dungeon Remastered 1.0의 `dungeon_texture.png` 1개이며 Git blob `3c36806274363fbe9edb04e8e4d2b46287778418`을 기존 권리 감사와 대조했다. `KayKit-Notice.txt`에 Kay Lousberg와 제공자 CC0 고지를 넣었다. [KayKit 제공자 고지](https://github.com/KayKit-Game-Assets/KayKit-Dungeon-Remastered-1.0/blob/b0ca9bd96a8072ab36a3a5464f00ed1e06a16d07/LICENSE.txt)
- `RuntimeNotices/`는 실제 Player에 포함된 Unity 패키지의 라이선스·제3자 고지 및 버전 목록이다. Newtonsoft.Json, glTFast 및 Unity Services 플러그인에 해당하는 설치본의 고지를 포함했다.
- 일반 빌드 보고서의 패킹 목록에서 팀 모델·전달용 자료 `Assets/02_Medieval_Fantasy_Models/` 17개, `Assets/05_Gimmick_Working_Assets/` 70개, `Assets/07_Revised_Gimmick_Models/` 62개와 `03_GameConcept`, `06_Character_Animation_Test`, `GimmickModels`, `RaftSetup`의 일부 입력을 확인했다. 대상은 런타임에 패킹된 모델, 부품, 재질, 애니메이션 데이터와 참조 텍스처다. 팀 전달본과 미검토 파생물의 공개 이용·재배포 범위는 권리 확인이 남았다. [팀 원본과 권리](../Architecture/TrapCorridorArchitecture.md#자산과-권리)
- 실제 패킹된 외부 표면 중 Poly Haven의 Seaside Rock·Rock Face·Rock 01에서 4K 노멀·변위 파일 4개를 제공자 체크섬과, ambientCG Rock 024의 AO·변위·노멀 JPG 3개를 제공자 ZIP의 원본 바이트와 대조했다. 이 입력은 CC0다. 다른 지형·성채·물·용암 텍스처 및 팀 변형본은 파일별 출처 확인이 남았다. [Poly Haven CC0](https://polyhaven.com/license) · [ambientCG Rock 024](https://ambientcg.com/view?id=Rock024) · [ambientCG CC0](https://docs.ambientcg.com/license/)
- 전달 범위는 프로젝트 접근 권한이 있는 팀 구성원 간의 비공개 개발·검증용 Player다. 원본·추출 자산의 공유, 팀 외부 공개 배포, GitHub Release와 외부 업로드는 권리 확인과 별도 승인이 필요하다. 이번 배포는 로컬 산출물과 Git 추적 문서에 기록했다.

## 보존과 검증 한계

최종 일반·Developer Player와 두 ZIP은 Git 무시 경로 `Builds/`에 있다. 이전 `V3Playtest-04-R1-20261130-7951c6b`와 `V3Developer-20261130-7951c6b` 폴더와 ZIP, 이전 호환·지하 역할·통합 후보, 임시 압축 해제본 및 디버그 심볼을 제거했다. 최초 Playtest 04는 R1 작업에서 이미 퇴역했다. 현재 `main` 작업 트리만 등록되어 있다.

최종 `release-verification.json`, 파일별 SHA-256 목록, `integration-equivalence.json`, `packed-assets.txt`와 `cleanup-removed.txt`는 Git 무시 경로 `Docs/Development/FinalRelease/V1/`에 남겼다. 최종 WASAPI CSV와 통합 경기의 결과·요약·체크섬을 보존했다. 완료 실행의 원시 로그와 중복 비공식·이전 개발자 캡처를 정리했다. 이전 문서의 원시 경로는 당시 증거를 식별한다. 최신 공식 지도 14장과 관련 개발자·성채·그래픽 캡처, 활성 Library, 사용자 디자인 PDF와 팀 원본을 유지했다.

분리된 PC의 사람 경기와 장시간 조작, 실제 1440p 디스플레이의 UI, 경고음 방향·가독성과 1인칭 피로, 다양한 GPU 및 장시간 Relay 품질은 미검증이다. 통합 실행의 같은 PC D3D11 성능은 해당 환경의 측정이다. 통합에서 남은 막대 해제 직후 원격 위치의 1회 이전 표본은 [통합 결함 판정](FinalIntegration.md#결함-판정)을 따른다. 공개 배포 권리는 보류 상태다.
