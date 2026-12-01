# 양날의 검 (Twin Edge)

두 플레이어가 함께 유적에 도달한 뒤, 단 하나의 보석을 들고 출발점으로 돌아오는 Windows용 온라인 3D 협동 퍼즐·경쟁 게임입니다.

## 핵심 플레이

- 왕로에서는 회전 막대로 산악을 건너고, 목재로 다리를 완성한 뒤 함께 뗏목을 젓습니다.
- 왕로 성채에서는 빈 A방이나 B방에 들어가 역할을 선택합니다. 첫 조작 전에는 방을 바꿀 수 있습니다. 문양을 상대에게 보내고 각 방의 번호를 키패드에 입력한 뒤 함께 지하로 내려갑니다.
- 복로에서는 성채와 별도로 지하 A0/B0 발판에서 각자의 역할을 고르고 공동 봉인을 풉니다. E로 보석을 얻은 뒤 활성 회랑이나 문양 하수도를 지나 복귀합니다. 보석을 가진 채 산길 상단 입구의 결승 구역에 도착하면 승리합니다.

## 사용 기술

- Unity **6000.3.27f1**
- Universal Render Pipeline (URP)
- Netcode for GameObjects (NGO)와 Unity Transport
- Unity Authentication 및 Unity Relay
- Unity Input System

## 개발 시작

```powershell
git clone https://github.com/Sipsam/Team_DES.git
cd Team_DES
```

1. Unity Hub에서 Unity 6000.3.27f1과 Windows Player 빌드 지원을 설치합니다.
2. Hub에 저장소 루트를 추가한 뒤 패키지 복원과 에셋 임포트가 끝날 때까지 기다립니다.
3. `Assets/Game/Gameplay/Scenes/V3Gameplay.unity`를 열어 Play합니다.
4. 지형만 편집하려면 `Assets/Game/Level/Scenes/LevelBlockoutV3.unity`를 엽니다.
5. Relay 개발 및 테스트에는 프로젝트에 연결된 팀 Unity Services 환경의 Authentication과 Relay를 사용합니다.

## Windows 1.0.0 팀 내부 배포

1. 일반 또는 Developer ZIP을 쓰기 가능한 폴더에 모두 풉니다. 함께 풀린 파일을 한곳에 두고 `V3Gameplay.exe`를 실행합니다.
2. 각자 닉네임을 입력합니다. 방장은 방을 만들고 복사한 방 코드를 공유합니다. 상대가 코드로 참가해 **준비**를 누르면 방장이 **게임 시작**을 누릅니다.
3. 방장이 방을 닫았다면 새 방 코드로 참가합니다. 결과에서 두 사람이 재경기에 동의하면 같은 방에서 다시 준비합니다.

인터넷 연결과 Windows x64 PC가 필요합니다. 최종 두 에디션은 같은 생산 프로토콜을 사용합니다. [배포 파일, 조작 안내, 그래픽 설정 및 검증 범위](Docs/Playtest/FinalRelease.md)

개발 중에 일반 Windows 빌드를 만들려면 Unity에서 **Tools > Twin Edge > Gameplay > Build V3 Windows Playtest Player**를 실행합니다. 기본 출력은 `Builds/V3Playtest/`입니다.

## 조작

| 입력 | 동작 |
| --- | --- |
| 마우스 / WASD | 시점 / 이동 |
| 왼쪽 Shift / Space | 달리기 / 점프 |
| E | 막대·뗏목·퍼즐·보석 등 상호작용 |
| 왼쪽 클릭 / F | 공격 / 잡기·던지기·저항 |
| R | 복로 산악 발사 충전 및 발사 |
| M / V | 전체 지도 / 1·3인칭 전환 |
| Esc | 마우스 해제, 활성 상호작용 취소, 경기 메뉴 |

## 주요 폴더

| 경로 | 내용 |
| --- | --- |
| `Assets/Game/Gameplay/` | V3 진입 씬, 런타임, 프리팹, 빌드 도구, 회귀 테스트 |
| `Assets/Game/Level/` | V3 지형 씬, 데이터, 생성기와 검증 도구 |
| `Assets/_Project/` | 플레이어, 세션, 상태, 리스폰 등 V3 공용 코드 |
| `Packages/`, `ProjectSettings/` | 패키지 버전과 Unity 설정 |
| `Tools/Playtest/` | 두 프로세스 Relay 테스트 실행기 |

## 문서

- [개발 작업 지침](AGENTS.md) · [로드맵](Docs/Workflow/ROADMAP.md) · [현재 작업](Docs/Workflow/CURRENT_TASK.md)
- [통합 기획서](Docs/GameDesign/TwinEdge_Latest_GamePlanning_IntegratedSummary.pdf)
- [게임 구조](Docs/Architecture/GameArchitecture.md)
- [게임플레이 시스템](Docs/Architecture/GameplaySystems.md)
- [멀티플레이](Docs/Architecture/Multiplayer.md)
- [플레이테스트 가이드](Docs/Playtest/PlaytestGuide.md)
- [검증 요약](Docs/Playtest/ValidationSummary.md)

## V3 개발자 도구

Windows D3D11 Developer Player의 `V3Gameplay.exe`를 더블클릭합니다. 같은 게임 버전의 일반 Player와 Developer Player는 서로 참가할 수 있습니다. 경기 중 F3은 개발자 메뉴, F4는 성능 오버레이입니다. 서버 명령을 사용하려면 방장이 현재 참가자의 개발 권한을 허용해야 합니다. [개발자 도구 사용법](Docs/Architecture/DeveloperTools.md)
