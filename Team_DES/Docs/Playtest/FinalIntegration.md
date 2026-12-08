# Twin Edge V3 최종 통합

## 후보와 승인 상태

- 착수 시 로컬 `HEAD`, `origin/main` 및 실제 원격 `main`은 `61148b5feae308b5db8a63aed201e265993365a9`였다. 선행 작업은 Developer 호환성 `788a8ff13fdea7f1f7642f33cbbaf29d7015420a`, 성채 역할 `61cc87e395fc9f596ac9038b9af8f07fcd84cc56`, 지하 역할 `61148b5feae308b5db8a63aed201e265993365a9`다. 각 작업의 완료 범위는 해당 집중 검증 기록을 따른다. [검증 요약](ValidationSummary.md)
- 사용자는 추가 버그나 피드백이 없다고 보고했다. 기존 관찰 항목에는 간헐적 다리 운반·점프, 지연 조건의 회랑 전조·원격 피해, 1인칭 막대 가림 및 같은 PC의 GPU 경쟁이 있다. [기술 품질 감사](../Architecture/TechnicalQualityAudit.md)
- 통합 필수 기술 게이트를 통과했다. 이 기록을 포함한 통합 커밋을 `V3-RELEASE`의 승인 후보 소스로 사용한다. 기존 일반 및 Developer 배포본과 ZIP을 보존한다. 실제 배포는 별도 `V3-RELEASE`에서 진행한다.
- 후보는 `Builds/V3Integration-Normal14/` 및 `Builds/V3Integration-Developer14/`다. 두 빌드 입력과 커밋의 게임·실행 도구를 비교할 Git 바이너리 패치 SHA-256은 `1B0EC345CC568C84E4E6E1EF3089D524538061D469428FE221E2D24A4CF08D07`이다. 일반 EXE·게임 어셈블리 SHA-256은 `F083B0E879A9298CDCF9933A8F3B4F2B013E13F7D3E51221FC0D756B79E28807`과 `7DB6EE80B5563401CD7BE34DA5736CB0588CD41088D9E160DE1F5A328263EB8F`다. Developer EXE·게임 어셈블리는 `93043E47ABFCE89AE9D048DBF34108E101EDB367150E6203E0BCEE27CD5A623D`와 `35FE34D414520ED66E81F8E28473CCA583CB80CEAAB4CDBC87F150D36ED19D94`다. `edition-audit-14.txt`.

## 현재 검증 기록

Unity 6000.3.27f1, Windows 11 빌드 26300 x64, Ryzen 7 4700U, AMD Radeon 통합 GPU, 기존 Library, Editor Job Worker 1개를 사용한다. OS가 인식한 물리 메모리는 약 7.42 GiB다. Player 빌드와 D3D11 Relay 쌍은 순차 실행한다. 원시 증거와 체크섬은 Git 무시 경로 `Docs/Development/FinalIntegration/V1/`과 아래에 명시된 도구 출력에 보존한다. 후보 Player는 Git 무시 경로 `Builds/`에 있다.

| 게이트 | 결과 | 직접 확인 범위 |
| --- | --- | --- |
| 산악 왕로 계획 | PASS | 저장 월드에서 캡슐 지지·회전·역할 교대 260동작. `mountain-plan.log`, `Docs/Development/Gameplay/V1/MountainPole/ContinuousResult.txt`. |
| 산악 복로 계획 | PASS | 저장 월드의 실제 Editor CharacterController 9구간. `mountain-return.log`, `Docs/Development/Gameplay/V1/MountainReturn/Route.json`. |
| 저장 씬 및 직렬화 참조 | PASS | Unity에서 두 등록 씬을 열어 누락 스크립트 0을 확인했다. 기존 기본 볼륨 프로필과 PC Renderer의 리소스 필드에서 미해결 소스·GUID 조합 25개를 기록했다. `UnityValidation.txt`, `UnityUnresolvedGuids.csv`. [QA-13](../Architecture/TechnicalQualityAudit.md#v3-perf-01-패스-분리) |
| 저장 월드 | PASS | 저장 성채·지하 캡슐, 네 접합 좌표, 회랑·하수도 및 29개 재질 맵을 확인했다. 전체 상면·측면과 성채·지하 샘플을 검토했다. 협곡 범용 검사에는 1,050개 중 358개 겹침이 있다. 전용 검사는 렌더·충돌 메시 일치, 양방향 30·60·120 FPS 캡슐 경로 12조합과 최대 높이 편차 0.157m를 기록했다. 실제 Player의 하행·상행·동쪽 공터 경계와 대표 복로 연결도 통과했다. 확인한 경로는 대표 표본이다. `saved-world.sha256`, `world-canyon.log`, `RiverDownstream-Developer13/`, `returnBoundary-Developer11/`. |
| 저장 다리와 붕괴 형상 | PASS | 기존 발판 Collider 검사 및 붕괴 형상 4,096개 시드, Editor 실제 캡슐 32개 시드 통과. `world-bridge-deck.log`, `world-bridge-collapse.log`. |
| 최신 D3D11 산악 결합 | PASS | Development 빌드 패킹에서 DeepGullies 및 FinalPolish를 확인했다. 실제 산기슭·정상에서 재질과 지지 위치를 관측했다. 후보 13에서 막대 해제 후 두 정상 체크포인트를, 집중 후보 08에서 정상 R 입력 9회씩과 착지를 확인했다. |
| 일반·Developer 바이너리 | PASS | 후보 14의 두 에디션은 1,590개 NGO 등록 순서와 DTLS 기본값이 일치한다. Windows x64 `BuildOptions.None`의 일반 빌드에서 Developer UI·재생 Driver는 제외됐고 공유 서버 명령 처리부는 포함됐다. `edition-audit-14.txt`. |
| 네 가지 실제 Relay 조합 및 서버 권한 | PASS | 후보 14의 일반/일반, 양방향 혼합, Developer/Developer가 종료 0/0으로 통과했다. 두 혼합 조합에서 Host 승인, 상대 일반 Player의 실제 이동 복제 및 개발 UI 미노출을 확인했다. Developer/Developer에서 양쪽 승인·거부·명령·복제·철회 및 Host 종료를 확인했다. `NormalNormal-14/`, `DeveloperNormal-14/`, `NormalDeveloper-14/`, `developerTools-Developer14/`. |
| Windows WASAPI 및 믹서 음량 | PASS | 후보 06의 48kHz 스테레오 루프백, 18개 440Hz 기준 창. 각 버스의 50% 출력은 100%의 0.4971–0.4995, 0%는 4×10⁻⁹ 미만이다. Music 50%에 Master 50%를 결합한 출력은 Music 단독 100%의 약 0.248이다. `WASAPI-Developer06-signal.csv`. |
| 붕괴 다리·실제 R·결승 집중 검증 | PASS | `Finish-Developer14`는 준비된 정상 지점에서 시작한다. 실제 목재 13회, 복로 28회 보행 점프·6회 달리기 점프씩, R 입력 9회씩, 보석 없는 피어의 결승 거부와 보석 소유자 Host의 승리, 같은 정지 시간 443.83260906256731초, 종료 0/0이다. 전체 경기 요건과 별도로 기록한다. |
| 정상 방 종료 및 활성 회랑 앱 직접 종료 | PASS | 일반 Host의 메뉴 종료를 `NormalNormal-14/`에서 확인했다. 별도 `DirectHall-client-14/`와 `DirectHall-host-14/`는 준비된 제단과 문 앞 위치에서 시작해 실제 문 통과로 함정을 가동했다. 전조·활성과 화살·열린 바닥을 관측한 뒤 해당 Player를 Windows 창 닫기로 직접 종료했다. Client 종료 직전 화살 1·열린 바닥 3, Host 종료 직전 화살 3·열린 바닥 5다. 상대가 단절을 관측했고 두 실행 모두 0/0이었다. |
| 일반 Player·설정 | PASS | 후보 14 일반 Player의 실제 한국어 닉네임, 메뉴, Relay, Ready·Start, 경기 HUD·이동, 지도, 1·3인칭, 그래픽 프리셋, SSAO, FPS 제한·표시, VSync와 종료 안내를 확인했다. 1·3인칭 FOV 86°/51°, 감도 179%/49%, 연출 71%와 흔들림 17%가 실제 UI에서 저장됐다. `NormalNormal-14/` 및 `NormalSettings-14/`. |
| 결과·같은 방 재경기 | PASS | `MixedResultPosition-14/`는 결과 UI용 집중 검사다. Developer Host가 준비된 제단의 보석을 E로 가져온 뒤 시험 명령으로 막대 시작 위치와 보석을 준비했다. 실제 이동으로 결승에 들어가 서버가 승리를 승인했다. Developer Host는 승리, 일반 Client는 패배, 양쪽 시간은 `02:59`였다. 두 피어가 실제 재경기 버튼을 눌러 같은 방의 대기실과 두 번째 정상 스폰에 진입했다. |

후보 09의 집중 검사에서 `graphics`, `castleReconnect`, `cavernReconnect`, `rematch`, `networkClose` A, `networkCombat` C, `networkCloseUnreachable` D, `corridorDamage` A, `bridgeGuard` A가 통과했다. 후보 14 `settings-Developer14/`도 0/0으로 프리셋·SSAO·FPS·VSync, 시점·FOV·감도·연출·음량 및 지도·설정 복귀를 확인했다. 2560×1440 이미지는 고정 렌더 타깃이다. 현재 Windows 데스크톱은 1920×1080이다. 선행 고정 SSAO 시점과 정적 함정 모습은 그래픽 에셋, 저장 씬, 패키지 및 설정 경로의 입력이 같음을 Git으로 확인했다. [선행 시각 검사](ValidationSummary.md#v3-graphics-02)

재사용한 집중 결과는 후보 09·11과 14의 패치와 호출 경로를 대조했다. 저장 씬과 패키지·설정·오디오, 서버의 역할·재입장·재경기·피해·권한·종료 구현은 일치한다. 막대 해제와 체크포인트의 수정은 후보 09에 이미 들어 있었다. 이후 변경은 전체 경기와 관련 집중 Driver, 해당 실행용 그래픽 상태와 실행 도구에 적용됐다. `reused-inputs-09-14.txt`.

- 성채·지하 재입장은 같은 슬롯과 해당 역할, 지하 협동 진행 및 실제 E 회복을 확인했다. `castleReconnect-Developer09/`, `cavernReconnect-Developer09/`.
- C의 실제 PvP 타격·잡기·던지기 및 이전 생명 요청 거부, D의 차단 상태 종료, A의 정상 종료와 회랑 전조·원격 피해·스태미나·보석 드롭/회수·바닥 지지 복원을 확인했다. `combatC-Developer09/`, `closeD-Developer09/`, `closeA-Developer09/`, `corridorA-Developer09/`.
- 8·9번 목재 반복 운반과 실제 붕괴 점프, 지연 중 서버 운반 보류 및 재개, 개인 뗏목 파괴·재건·동일 슬롯 복귀·실제 재탑승을 확인했다. `bridgeContact-Developer09/`, `bridgeGuard-Developer09/`, `riverRecovery-Developer11/`.

`rematch-Developer09`에서 최초 대기실과 두 차례 같은 방 재경기 뒤 양쪽 자원 수가 일치했다. NetworkObject 5, 카메라 3, AudioListener 1, EventSystem 1, Canvas 2, 플레이어 2, AudioSource 25, 미리 보기 카메라 2, 레벨 루트 8을 기록했다. `host-resources-{initial,1,2}.txt`, `client-resources-{initial,1,2}.txt`. 재입장 집중 검사는 슬롯·역할·생산 상태 복원을 확인했다. 전체 자원 수의 재입장 전후 비교는 `NOT_MEASURED`다.

`Full1-Developer13`의 `*.log`에서 메뉴, 산악, 다리, 강, 성채, 동굴과 복로의 음악·환경 전환, UI 클릭·수락, 캐릭터 피격 음성, 함정 전조 및 보석 획득 효과의 재생을 확인했다. Client의 실제 하수도 구간에 `AUDIO_SPATIAL water=True rain=True`가 기록됐다. 하수도에서 물·물방울이 활성화된 Unity 출력과 WASAPI 기준음의 버스 감쇠를 각각 관측했다. 하수도만의 루프백 신호, 경고음의 사람 청취와 방향 인지는 미검증이다.

## 실제 전체 경기

| 경기 | Host 성채 / 지하 / 복로 | Client 성채 / 지하 / 복로 | 결과 |
| --- | --- | --- | --- |
| Full1 | A / B / 활성 회랑 | B / A / 하수도 | 후보 14 PASS. 승자 Client 1. 경기 시간 양쪽 `2389.6569362005407`초. 종료 0/0. |
| Full2 | B / A / 활성 회랑 | A / B / 활성 회랑 | 후보 14 PASS. 승자 Host 0. 경기 시간 양쪽 `2344.2809099667566`초. 종료 0/0. |

저장된 월드의 일반 스폰에서 시작한다. 시나리오별 실제 구역 도달, 체크포인트, 보석, 사망·재시도, 종료 코드, 승자와 타이머는 각 실행 근거에 따라 기록한다. Driver는 실제 키패드 입력과 E 획득을 사용한다. 다리에서는 서버가 뽑은 함정 배치를 개발 검증 파일로 관측한다. 회랑에서는 각 피어가 현재 전조·활성 단계와 바닥 렌더러 상태를 관측해 이동을 선택한다. 후보 13까지 낮음·30 FPS, 후보 14부터 낮음·60 FPS로 실행한다. 현재 사람의 시야, 청취 및 반응은 직접 검증하지 않았다. [실행 절차](PlaytestGuide.md#final-integration-only)

별도 PC의 사람 경기와 장시간 조작, 실제 1440p 디스플레이, 경고음의 사람 청취·방향 인지는 미검증이다. 전체 자동 경기는 두 D3D11 Player 창을 숨긴 상태에서 진행했다. 고정 카메라의 장면 캡처와 일반 Player 전경 조작은 별도 증거에 있다. 자동 경기의 CPU·Present wait·메모리·Relay 값은 같은 PC의 이 실행 설정에 한정된다. 연속 GPU 프레임 시간과 고품질·별도 PC 성능은 `NOT_MEASURED`다.

### Full1 후보 14

- `Full1-Developer14/`에서 Ready·Start, 일반 산기슭 스폰, 실제 협동 막대 260동작과 두 정상 체크포인트, 목재 13회·왕로 다리, 협곡 하행과 공동 뗏목을 확인했다. 성채 4단계 및 양쪽 실제 키패드, 지하문, 역할별 협동 발판과 공동 봉인을 통과했다. Client가 첫 E로 보석을 획득해 Return이 시작됐다.
- Host는 활성 회랑에서 두 번 부활해 입구 체크포인트부터 재시도했다. Client는 하수도 문양 12개와 습윤 감속·건조 속도 복구를 통과했으며 18m 습윤 표본은 3.005초였다. 양쪽이 합류·정문·상류 부두, 개인 뗏목과 하류 부두 순위, 협곡 상행, 다리 체크포인트 및 회랑 함정 종료를 확인했다.
- Client가 실제 붕괴 다리 181→179 점프에서 떨어졌다. 실제 체크포인트에서 한 번 재시도해 양쪽 각각 보행 점프 20회·달리기 점프 10회를 완료했다. Client가 정상에 이전된 보석을 E로 회수했다. 양쪽 R 발사·착지 9회씩, Host의 무보석 결승 거부 및 Client의 승리 승인을 확인했다. 사망 Host 2·Client 1이다.
- `host-result.txt`, `client-result.txt`, `*-full-match-pass.txt`, `exit.txt`, `*-timeline.txt`, `integration-summary.json`, `evidence.sha256`에 양쪽의 정지 시간, 승자, 실제 체크포인트, 구간별 성능과 체크섬을 보존했다.

### Full2 후보 14

- `Full2-Developer14/`의 소스와 Development 게임 어셈블리는 Full1과 같다. Ready·Start와 정상 산기슭 스폰부터 막대 260동작, 정상 체크포인트, 목재 13회, 다리·협곡·공동 뗏목, 성채 4단계·실제 키패드·지하문, 지하 협동 발판·공동 봉인을 통과했다. 두 성채와 지하 조합은 각각 서버가 승인했다. 이번에는 Host의 첫 E가 보석을 획득했다.
- 양쪽이 실제 활성 회랑을 통과했다. Host 약 29.154초, Client 약 30.290초였고 이 구간의 사망은 양쪽 0이다. Host는 피격으로 떨어뜨린 보석을 회랑에서 E로 다시 주웠다. 두 피어는 합류, 실제 정문, 상류 부두, 개인 뗏목·하류 순위, 협곡 상행과 양쪽 다리 체크포인트를 통과해 함정을 종료했다.
- Client는 붕괴 다리 점프 193→191에서 떨어져 실제 접근 체크포인트부터 한 번 재시도했다. 통과한 경로에서 양쪽 각각 보행 점프 30회·달리기 점프 5회를 기록했다. 양쪽 모두 R 발사·착지 9회씩 완료했다. 서버가 보석 없는 Client의 결승을 거부하고 보석을 가진 Host의 승리를 승인했다. 사망 Host 0·Client 1이다.
- `host-result.txt`, `client-result.txt`, `*-full-match-pass.txt`, `exit.txt`, `*-timeline.txt`, `integration-summary.json`, `evidence.sha256`에 결과와 구간별 증거를 보존했다.

### 전체 경기 계측

| 실행 | Host / Client 평균 FPS | Host / Client 1% low FPS | Host / Client P95 ms | Host / Client P99 ms |
| --- | --- | --- | --- | --- |
| Full1 후보 14 | 59.81 / 59.83 | 47.91 / 48.34 | 16.757 / 16.734 | 17.068 / 17.041 |
| Full2 후보 14 | 59.80 / 59.83 | 47.02 / 48.44 | 16.738 / 16.734 | 17.071 / 17.040 |

Full1은 Host/Client 각각 프레임 143,120/143,148개를 남겼다. 후기 산악 복로 1% low는 54.10/44.25 FPS였으며 왕로 산악은 51.12/52.27 FPS였다. 구역·입력 부하가 달라 장시간 악화의 인과는 확인할 수 없다. 활성 회랑 Host 및 습윤 하수도 Client의 P99는 17.028/17.029ms였다. `integration-summary.json`에 모든 구간의 개별 표본이 있다.

Full1에서 양쪽 최고 엔진 할당 메모리는 175.86/176.08 MB, 누적 관리 할당은 587.76/229.90 MB, 마지막 관리 사용량은 13.52/13.52 MB, NetworkObject는 양쪽 5개였다. 종료 프레임 CPU 16.67/16.67ms와 Present wait 12.05/15.13ms, 표본 RTT 범위 148–688/133–274ms, 마지막 UTP 신뢰성 재전송 6,113/8,469회, 활성 위험 최고 63/64개와 투사체 최고 19/18개를 기록했다. 구간·방향별 송수신량은 `*-timeline.txt` 및 `integration-summary.json`에 보존했다.

Full2는 프레임 140,380/140,436개, 양쪽 최고 엔진 할당 175.49/175.09 MB, 누적 관리 할당 555.73/207.54 MB, 마지막 관리 사용량 13.50/12.99 MB를 기록했다. NetworkObject는 양쪽 5개였다. 종료 CPU 16.68/16.64ms와 Present wait 11.39/14.83ms, RTT 범위 133–677/132–217ms, 마지막 UTP 신뢰성 재전송 5,741/5,776회였다. 활성 위험 최고 63/62개와 투사체 최고 24/23개, 활성 회랑 P99 17.640/17.042ms를 관측했다. 왕로 산악 1% low는 50.84/52.46 FPS였고 복로 산악은 52.01/52.54 FPS였다.

## 실패 및 수정 이력

- Development 01은 회랑 컨트롤러의 타입을 Unity 객체처럼 검사해 컴파일에 실패했다. Development 02는 이 문제를 수정했으며 Unity의 대상 런타임에 없는 보간 문자열 API 오버로드에서 컴파일에 실패했다. 후보 03에 두 수정이 포함됐다. 빌드 로그와 종료 코드를 보존한다. 두 실패는 자동 검증 코드에서 발생했다.
- 후보 03은 Windows x64 Development 빌드에 성공했고 패킹 로그에 DeepGullies `ConnectedRidgeline.asset`과 FinalPolish `MountainBlend.mat`가 포함됐다. 기준 소스의 패치 SHA-256은 `6954EA9B4C77A700DF956DA43FE444338E2EA8D4B8EFC6AF21E7F637D38AA69D`, 어셈블리는 `5D4EB9F3267BDF27354917DCC10F9D740A43DCED30639B998E569C97C2656E33`이다.
- `Full1-Developer03`은 같은 PC의 1280×720 D3D11, 낮음, 30 FPS 제한, VSync 끄기로 실행했다. 실제 Relay 일반 스폰과 산기슭 이동, E 입력을 통한 두 막대 그립을 통과했다. 막대 계획의 회전 6번에서 양쪽 종료 코드 2, 경기 시간 약 126초, 사망 0/0, 보석 봉인 상태, 승자 미정이었다. 두 피어의 캡처·타임라인·스택·동작별 스냅샷을 보존했다. Driver가 계획 좌표를 카메라 기준 입력으로 변환하지 않아 목표 131.49° 근처로 진행하지 못했다. 후보 04에서 예정 회전을 실제 카메라 기준 입력으로 변환한다. 게임 규칙은 유지했다.
- 후보 04는 같은 패치 `B58AC8D037273CC335B29619A756411031A799A439B2EBB4362F1DA4FF356354`로 Development 및 `BuildOptions.None` 일반 Windows x64 빌드가 각각 성공했다. 어셈블리 SHA-256은 Development `7AD44C41314333EEB4B91887CDA933D781F872DCFB8BE7FB3730EF75D3447F2E`, 일반 `DA3472DC12251C8F46CDCE7A923A57B38162A30437E8C5E73798195EF0260AE0`이다. `Full1-Developer04` 실시간 타임라인에서 이전 막대 실패 지점을 통과했다.
- 후보 04의 산악 복로에는 기존 Driver의 직접 발사 RPC가 남아 있다. 이 실행은 진단에 사용한다. 다음 후보는 마우스 입력으로 방향을 맞추고 R 누름·해제로 충전 및 발사 승인과 착지를 확인한다.
- `Full1-Developer04`는 양쪽이 막대 계획 260동작을 끝냈고 서버에서 두 실제 `Final` 지지점을 확인했다. 해제 직후 Host는 원격 Client의 막대 시작점 부근의 기존 위치를 한 번 더 표본화했고, 지상 Client의 정상 체크포인트가 `Pole start`로 덮였다. 약 911초, 사망 0/0, 보석 봉인, 승자 없음, 종료 2/2다. 실제 복구 지점에 영향을 주는 P1로 분류했다. 수정 후보에서 해제 위치를 먼저 보존하고, 서버가 원격 owner의 해제 위치 갱신을 받을 때까지 체크포인트 다시 등록을 기다린다. 재검증이 필요하다.
- 후보 04의 정상 도달까지 Host/Client 평균 29.92/29.90 FPS, 1% low 24.45/23.39 FPS, P95 33.438/33.424ms, P99 34.216/34.262ms였다. 숨김 창에서 플레이 입력과 D3D11 고정 카메라 캡처를 사용했다. 지속 렌더링 GPU 시간은 `NOT_MEASURED`다. 각 피어의 GC, 메모리, Present wait, RTT, UTP 처리량 및 재전송 표본은 실행의 `integration-summary.json`과 `*-timeline.txt`에 있다.
- 후보 05에서 서버 여부에 잘못된 NGO 프로퍼티를 참조해 컴파일이 실패했다. 후보 06은 NetworkManager의 서버 상태를 사용한다. 두 에디션 빌드가 성공했다. 패치 SHA-256 `C698F054E896A2294EACD7EAB0EFD9498F7A8A04D7611B312E4EFC4AC22D4507`. 어셈블리 SHA-256 Development `70405A5CCA7505D6BBE8CDE2AAD686907639AA45D899FB80FB2FBD3C49B8090D`, 일반 `B8E1317D59BBDB300469D60A35361747AD4FFCB99DC648019A51954B92164C65`. `Full1-Developer06`은 실제 대기실 클릭으로 시작해 양쪽 산기슭 스폰 및 초기 왕로 이동을 확인했다.
- 같은 실행에서 Host와 Client가 막대 260동작을 마치고 약 929초 표본까지 `GameplayCheckpoint_Big summit`을 유지한 채 다리 구간으로 진입했다. 이 실행에서 정상 해제 이후 양쪽 체크포인트가 유지됐다.
- 후보 06은 양쪽 `*-outbound-pass.txt`에 실제 목재 배송 13회, 원본 Collider와 다리 통과를 기록했다. 이후 약 1,027초에 양쪽이 종료 코드 2로 중단됐다. Driver가 발판 설치 수를 배송 수 13과 혼동했다. 사망 0/0, 보석 봉인, 승자 없음이다. 다음 후보는 배송 13회와 전체 발판 설치를 각각 검사한다.
- 후보 06의 Host/Client 평균 29.84/29.85 FPS, 1% low 20.21/20.67 FPS, P95 33.492/33.494ms, P99 34.243/34.204ms였다. 각 구역과 지속 렌더링의 한계는 실행의 `integration-summary.json`에 근거한다.
- 일반·일반 조합의 첫 native UI 실행 스크립트는 Windows PowerShell의 소스 읽기 인코딩 때문에 Python에서 시작 전 실패했다. 일반 Player 실행 결과에 포함하지 않는다.
- 후보 07은 배송과 발판 검사를 교정했다. 패치 SHA-256 `DBA8065FF8B89C185E6B7711E5B14B2878DDBE5BC9E75476D0E38451FADA7A7D`, 어셈블리 `3FEC99F80DFFE14E3DAFCC2580EFAAE36B0A8BDE866BFA50A0EB8B246CD32198`. `Full1-Developer07`의 실제 협곡 하행에서 Host/Client 최대 높이 오차 0.115/0.086m와 최고 속도 양쪽 8.40m/s를 확인했다. 범용 겹침 표본과 전용 캡슐·Player의 실제 계단 통과 결과를 모두 남겼다.
- 후보 07에서 Host 성채 A·지하 B와 Client 성채 B·지하 A를 서버가 승인했다. 양쪽이 실제 키패드, 지하문, 8개 협동 발판과 공동 봉인을 지났다. 첫 E 획득 후 양쪽이 ClientId 1을 보석 소유자로 관측했다. Host는 입구 체크포인트 복구 4회 뒤 활성 회랑을 통과했다. Client는 실제 문양 12개, 두 철문, 수로 감속 및 건조 복귀를 통과했다. 두 경로의 공통 합류와 정문 통과 뒤 경기 시간 약 1,954초에 상류 부두로 복귀 중이다.
- 후보 07의 Client 개인 뗏목은 복로에서 세 번째 충돌로 파괴됐다. 양쪽은 보석이 하류 부두로 이전된 것을 관측했다. Driver의 연속 항해 검사로 약 2,011초에 2/2, 승자 미정, 마지막 생명 수 Host 4·Client 0으로 종료됐다. Client 뗏목이 재건되기 전에 검사가 끝났다. Driver에서 저장된 강 하상의 안내 경로와 일반 재건을 사용해 재탑승하고, 아래 부두에서 실제 E로 보석을 되찾도록 수정했다. 게임의 함정이나 피해를 변경하지 않았다.
- 후보 07의 Host/Client 평균 29.93/29.93 FPS, 1% low 25.33/25.46 FPS, P95 33.493/33.486ms, P99 34.210/34.234ms다. 양쪽 회랑 위험 타일·투사체 주기 표본의 최대는 각각 65개·13개였다. 하수도의 18m 습윤 구간은 3.135초였다. `Full1-Developer07/integration-summary.json`, `*-timeline.txt`, 피어별 로그. 메뉴·산악·강·성채·동굴의 음악·환경·효과와 하수도 공간음을 로그에 남겼다. 하수도 실제 청취와 디지털 원음 비교, 고품질·별도 PC 성능은 미검증이다.
- `developerTools-Developer07`은 양쪽의 기본 미승인 요청 거부와 Host 승인, F3/F4를 확인했다. 같은 PC 동시 내보내기에서는 하나의 밀리초 폴더만 생성됐고 Client가 완료 확인에서 실패했다. 기록별 GUID를 추가했다. 이후 명령과 수명 주기 검사를 재실행해야 한다.
- 일반 후보 06은 직접 실행해 D3D11 초기화를 확인했다. Native UI 자동화는 Windows 전경 전환 거부에서 멈췄다. 일반/일반 Relay, 이동 및 설정은 이 시도에서 검증하지 않았다.
- `Finish-Developer08` 어셈블리 SHA-256 `54801B26DB0096778E00AAD7D6015D6A20420F464F7FCC252E94399B0023E316`. 준비된 정상 위치와 보석 개방은 이 집중 검사의 설정이고, 이후 E·붕괴 다리·R·결승은 실제 입력 및 승인이다. 두 피어가 9개씩 착지했고 사망은 0/0이었다. 첫 결승 진입은 보석 없는 Client였으며 서버가 경기를 계속했다. Host가 보석을 들고 들어가 승리했다.
- 후보 09에서 같은 PC의 분리된 CSV 기록과 이후 Developer 명령이 통과했다. 양쪽 에디션은 1,590개 등록과 DTLS 기본값이 일치한다. 일반·일반 native 시도는 두 D3D11 창과 Host 방 생성까지 진행했지만 Client 조인 확인을 통과하지 못했다. 입력 방식 변경 후 재검증이 필요하다.
- `Full1-Developer09`은 Host 회랑 사망 2회 및 Client의 18m 습윤 통과 3.036초를 기록했다. 복로 Host 개인 뗏목이 세 번째 충돌로 파괴됐고 재건과 상류 부두의 실제 부활을 확인했다. 부활의 서버 상호작용 제한 중 보낸 E가 승인되지 않아 약 1,963초, 2/2, 보석 ClientId 1, 승자 미정으로 끝났다. 마지막 생명 수 Host 3·Client 0이다. 새 Driver는 실제 부두 상호작용 대상과 로컬·서버의 상호작용 가능 여부를 기다리고 정상 E와 좌석 승인을 대조한다.
- `NormalNormal-09-NativeRetry`는 실제 Windows UI에서 한국어 닉네임 두 개, 방 생성·조인, Ready·Start와 일반 경기 시작을 통과했다. 두 일반 프로세스가 0으로 닫혔다. 키 입력 시도 뒤 화면 비교에서 V·M·Escape 전환은 확인되지 않았다. F3 UI 제외는 일반 어셈블리 검사에 근거한다. 물리 IME 조합은 미검증이다.
- `returnBoundary-Developer09`의 집중 설정은 Host가 이용 가능 상태를 관측하자마자 획득해 원격 피어가 중간 상태를 관측할 기회를 놓쳤다. Client 1, Host runner 종료. 후보 수정은 두 피어의 설정 관측을 기다린다.
- `bridgeContact-Developer09`는 다리의 8·9번 운반을 각각 3회 반복하고 실제 붕괴 점프를 통과했다. `riverRecovery-Developer10`은 실제 E 재탑승을 확인했으나 이어지는 독립 재입장 검사에서 재탑승이 비교 대상 뗏목을 움직였다. 검사 순서를 교정한 `riverRecovery-Developer11`은 0/0으로 재건·상류 부활·재입장 슬롯·영향받지 않은 선체와 실제 재탑승을 모두 통과했다.
- `returnBoundary-Developer11`은 0/0이다. 준비된 제단·지하문 근처 위치를 이 집중 검사에 사용했다. 실제 지하문 통과 뒤 동쪽 공터의 이동, 점프, 던지기와 물리 벽, 활성 회랑·습윤 하수도, 공통 합류와 정문, 그리고 실제 다리 체크포인트 양쪽 승인 및 회랑 종료를 확인했다. 다리 검사에서는 이미 완료된 배송 상태를 준비했다.
- `Full1-Developer11`은 두 실제 복로와 하류 부두 도착까지 진행했다. Host/Client 모두 자연 사망 0, 최초 보석은 ClientId 1이었다. Client는 준비 파일을 읽었을 때 상대 뗏목의 서버 승인 순위를 아직 적용하지 않았고 약 2,028초에 2/2로 종료됐다. 종료와 함께 보석이 이전됐다. 실제 순위 도착과 양쪽 복제를 기다리는 Driver 수정이 남았다.
- 후보 11 패치 SHA-256 `13C3B83505D2A3FDCCCFEC6B8B0EC33FCBD835C7F5F861E30C819412BA1E3502`. 일반 어셈블리 `D7076169B357975EC54590B217151BF9F1500D39606BD476E914C11C13B8C698`, Developer `BC4E2F807B2A9AABC0FFE88255632627C29A806CF73328BDC9276A81C465BCA1`. 세 네이티브 조합 증거는 `NormalNormal-11/`, `DeveloperNormal-11/`, `NormalDeveloper-11/`에 있다. 한글 닉네임, 두 시작 화면, 미니맵·전체 지도, 경기 메뉴, 일반 UI의 F3 부재 및 정상 종료 안내를 확인했다. 전체 경기·전체 UI 그래픽 매트릭스는 Development 실행과 따로 기록한다.
- Full1 후보 11 Host/Client 평균 29.93/29.93 FPS, 1% low 25.44/25.51 FPS, P95 33.469/33.466ms, P99 34.211/34.287ms였다. 첫 격리 `RiverDownstream-Developer12`는 공동 뗏목 완주가 개인 뗏목의 실제 선행 조건임을 재확인했다. 집중 Driver는 다음 후보에서 하류 부두부터 출발해 공동 뗏목으로 이를 충족한다.
- `RiverDownstream-Developer13`은 0/0이다. 하류 스폰과 보석 준비는 집중 설정이다. 공동 뗏목 완주로 개인 뗏목을 해금하고 E를 통해 복로로 전환했다. 두 피어가 개인 뗏목 두 척의 실제 도착과 서버 완주 순위를 모두 관측했다. 협곡 복로의 최고 속도는 양쪽 8.41m/s, 높이 편차는 Host/Client 0.116/0.087m였다.
- `Full1-Developer13`은 Host 성채 A·지하 B·회랑, Client 성채 B·지하 A·하수도에서 실제 일반 진행, Client 첫 E 보석, 개인 뗏목 두 척, 협곡 왕복 및 다리 체크포인트·회랑 종료를 확인했다. Client가 붕괴 다리 점프 188→186에서 떨어져 실제 부활했다. 경기 약 2,077초, Host 회랑 부활 2·Client 다리 부활 1, 보석 이전, 승자 미정, Host runner 종료·Client 2다. 다음 Driver는 정상 체크포인트의 재시도 경로와 실제 보석 회수를 지원한다.
- 후보 13 Host/Client 평균 29.94/29.94 FPS, 1% low 25.88/25.88 FPS, P95 33.477/33.479ms, P99 33.976/34.051ms였다. `Full1-Developer13/integration-summary.json`에 구간별 표본과 지원된 CPU·Present·메모리·Relay 값이 있다. 실제 GPU 프레임 측정은 `NOT_MEASURED`다.
- 후보 14 출처 `61148b5feae308b5db8a63aed201e265993365a9+patch-SHA256-29B6488899FA448A85068F5D1F3D5262E1F9555D07821DFDAFE77735B8359FE9`, Development 게임 어셈블리 SHA-256 `35FE34D414520ED66E81F8E28473CCA583CB80CEAAB4CDBC87F150D36ED19D94`. 집중 `Finish-Developer14`에서 양쪽 재시도 0, 사망 0, 종료 0/0이다. 같은 후보의 Full1은 10:12:27 KST에 시작했다.
- 일반 결과 UI 집중 검사의 초기 시도는 목록 스크롤 입력, 이후 시도는 시험 배치의 보석 이전과 카메라 기준 이동 때문에 결승 볼륨에 도달하지 못했다. 최종 집중 검사는 배치 후 보석을 준비하고 실제 걷기로 결승을 통과했다. `MixedResult-14/`, `MixedResult-14-Retry/`, `MixedResultWalk-14/`, `MixedResultPosition-14/`에 각 근거를 보존했다. 두 정상 전체 경기의 입력과 규칙에는 영향을 주지 않았다.

## 결함 판정

검증 범위에서 미해결 P0·P1은 없다. 정상 체크포인트를 덮던 생산 P1을 수정했고 두 전체 경기에서 양쪽 정상 체크포인트와 이후 진행을 확인했다. 막대 해제 직후 Host 타임라인에 원격 Client의 이전 위치가 한 표본씩 남는 P2가 있다. 다음 표본에서 현재 위치를 관측했고 실제 화면의 지속 시간은 `NOT_MEASURED`다. 공식 캡처 게시 상태는 건너뜀이다. [기술 품질 감사](../Architecture/TechnicalQualityAudit.md#v3-integration)

## 1.0.0 배포 인계

승인 생산 커밋은 `9f7629df3533e3719c0f23968669eb922c05bba3`다. 1.0.0 일반·Developer 재빌드의 EXE 및 게임 어셈블리는 각각 후보 14와 SHA-256이 일치했다. 저장 씬과 생산 입력 대조, Unity 빌드 메타데이터 차이, 최종 EXE의 네 Relay 조합과 ZIP별 무결성은 배포 기록에 있다. Full1과 Full2를 배포에 인계했다. 별도 PC의 사람 경기와 외부 공개 권리는 보류다. 배포 검증 후 기존 후보 Player와 완료 실행 원시 로그를 정리했다. 두 경기의 요약, 결과 및 체크섬은 기존 Git 무시 경로에 남았다. [1.0.0 배포 기록](FinalRelease.md)
