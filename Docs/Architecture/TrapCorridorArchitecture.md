# Twin Edge V3 함정 회랑과 하수도 기술 설계

조사 기준은 `e6c15c045af0cef63eb296a315c8179944548be6`의 Windows Unity 6000.3.27f1, URP/D3D11, NGO Authentication + Relay다. 현재 계약과 V3-TRAP-02~07 후보를 아래에 명시한다. [승인 상세 기획](../GameDesign/TrapCorridorRenewalDesign.md) · [현재 레벨](GameArchitecture.md) · [현재 게임플레이](GameplaySystems.md) · [현재 네트워크](Multiplayer.md)

## 저장 레벨과 현재 런타임

[Build Settings](../../ProjectSettings/EditorBuildSettings.asset)의 첫 씬은 [V3Gameplay](../../Assets/Game/Gameplay/Scenes/V3Gameplay.unity)다. [V3GameplayBootstrap](../../Assets/Game/Gameplay/Runtime/V3GameplayBootstrap.cs)이 [LevelBlockoutV3](../../Assets/Game/Level/Scenes/LevelBlockoutV3.unity)를 Additive로 연결한다. [FortressSectionV3](../../Assets/Game/Level/Runtime/FortressSectionV3.cs)에 저장된 generated 루트와 [FortressConfigV3](../../Assets/Game/Level/Data/FortressConfigV3.asset), [FortressGeneratorV3](../../Assets/Game/Level/Editor/FortressGeneratorV3.cs)를 비교했다. 성채 로컬 원점은 월드 (50,58,2144)다.

아래 값은 m 단위, 순서 X/Y/Z다. 집계 bounds는 저장 씬의 BoxCollider 및 생성 MeshCollider AABB를 전체 Transform 계층으로 변환한 값이다. AABB 집계는 외곽 범위이며 그 안의 모든 지점이 고체라는 뜻은 아니다. 런타임 전용 오브젝트는 아래에 별도 계산했다.

| 영역 또는 연결 | 월드 근거 |
| --- | --- |
| 성채 외부 | 저장 외부 Collider 337개, (-22.545,-52,2069.980)~(166.376,105,2449.534). 암반 하부와 접근로 포함. 성벽 중심선 외곽은 config의 X=-5~145, Z=2134~2429. 바닥 기초 (-6,50,2134)~(146,58,2430), 그 아래 RockLayer Y=30~50. 정문은 성벽 남쪽 X=50, Z≈2135.2, 공칭 12×12m. 지도용 CastleGate 표식은 (50,58,2144). |
| 성채 내부 | Collider 244개, (0,57.6,2169)~(121,137,2400.5). keep 계획 X=8~94, Z=2179~2399. 현관 아치는 X=50, Z=2179이며 안뜰 X=20~100, Z=2147~2175 뒤에 있다. |
| A/B 퍼즐방 | 바닥 Y=58. Z=2207–2233 / 2233–2277 / 2277–2307 / 2307–2355. A1~4의 X=50–70 / 50–84 / 50–74 / 50–88, 방 높이 8/13/10/16. B1~4의 X=22–50 / 28–50 / 14–50 / 20–50, 높이 10/9/14/12. 영구 RoomCeilings, 하중 없이도 실제 충돌하는 기초와 수직 리브가 존재한다. |
| 지하문과 계단 | 지하문 실체 (50,58,2389), 생성 연결 발판 bounds (49.535,57.6,2386.03)~(70.465,58,2394.97). 뒤쪽 구조 문턱 X=66~74, Z=2399. 계단 첫 경유점 (70,58,2392), 지하 착지 중심 발 높이 (90,-2,2384). 계단 개구 계획 X=66~124, Z=2395~2419. 계단 구조 Collider 52개, (8,-4.8,2375)~(125.5,91,2420.5). |
| 동굴 | Collider 83개, (4.067,-37,2168)~(132.25,30,2417). 설계 천장 Y=30, 용암 Y=-28, 동굴 바닥 Y=-34, 제단 (64,6,2197). Y=58에서 8~10m 아래는 Y=48~50이므로 동굴 천장보다 높지만 기존 기초와 RockLayer를 가른다. |
| 성채 밖과 강 | 현재 복로는 기존 현관→안뜰→같은 남쪽 정문→접근로로 복귀한다. 접근 발판 X=44~56, Y=57.4~58, Z=2069.98~2147.02. 강 저장 Collider 집계 (-441.848,-90,1150)~(465.201,270.333,1900), 접근 지형 (-444.199,-90,1900)~(408.436,147.234,2140). 집계에는 협곡 사면이 포함된다. [ValleyConfigV3](../../Assets/Game/Level/Data/ValleyConfigV3.asset)의 물 중심 Y=40~50, Z=1150~1900, 상류 끝 (-166,52.8,2110). 상류 부두 Collider (67,50.8,1884)~(83,52,1900), 하류 (16,40.8,1150)~(32,42,1166). |
| 체크포인트 | 저장 UpperCheckpoint (83,52,1882), LowerCheckpoint (32,42,1168)는 지도 UpperDock (76,52,1900), LowerDock (25,42,1150)와 다르다. 현재 왕로 지하문 트리거 중심 (50,58,2386.75), 7×2×3.8m, 복로 (50,58,2390.8), 7×2×3.2m, 슬롯 좌우 1.3m에서 지지면을 스냅한다. 기존 성채 복로 재입장/사망 대체 Pose는 X=52.3/47.7, Y=58.15, Z=2393, 왕로는 상류 부두로 복구한다. 실제 복로 다리 체크포인트는 `Return / Canyon bridge approach`, 중심 (12,190,654), trigger 12×3×5m다. [BridgeGameplay.Return](../../Assets/Game/Gameplay/Runtime/BridgeGameplay.Return.cs) |

[CastleGameplay](../../Assets/Game/Gameplay/Runtime/CastleGameplay.cs), [Layout](../../Assets/Game/Gameplay/Runtime/CastleGameplay.Layout.cs), [Return](../../Assets/Game/Gameplay/Runtime/CastleGameplay.Return.cs)이 퍼즐, 개폐, 하수도와 함정을 소유한다. 왕로 4단계 A/B 송수신·문 발판과 두 키패드는 서버가 승인한다. 두 슬롯의 왕로 지하문 통과가 파티션 개방 조건이다. 현행 Return에서 저장 파티션 대신 같은 내부 바닥을 쓰고 5개 런타임 트랩과 차단벽이 생성된다. Fire/Spikes/Hammer/Arrow/Rock 중심은 (50,58,2226.24), (54,58,2255.84), (50,58,2285.44), (54,58,2315.04), (50,58,2344.64). 각 위치에 4m 높이 가로 차단벽 두 개가 있고 가운데 16m 개구가 남는다. 첫·마지막 피벗 간격은 118.4m다. 복로 지하문에서 keep 현관까지 축 방향 거리는 210m이며 실제 현행 회랑 통과 거리는 차단벽과 진입 위치에 따라 달라진다. 전조/활성/휴식 1.1/1.35/2.95초이며 X·Z 12m 미만 근접 조건에서 각 함정이 시작한다. 활성 시간을 복제하고 모델 경로의 이전·현재 AABB와 플레이어 AABB를 비교하며 발동당 슬롯 1회만 승인한다. 첫 피격 속도 ×0.55와 달리기 차단, 두 번째 피격은 지하문 복귀다. 성채 복구 보호는 2초다.

현재 하수도는 같은 Return 루트의 X=18, Z=2381(입구)→2188(출구) 직선 중심축이며 양측 17m 램프와 Y=64의 159m 덮인 데크로 구성된다. 바닥 폭 5.6m, 벽 포함 약 6.2m, 덮개 밑 높이 약 3.125m다. 런타임 두 문은 Z=2381.1/2187.9, 문양 버튼은 Z=2383.8에 배치된다. 수로 감속이나 별도 피해는 없다. 회랑과 경로를 나누지만 평면상 기존 복로 회랑 영역과 겹치는 상층 통로다. 왕로 정답 네 그룹의 문양 12개, 슬롯당 진행과 공통 `sewerOpen`, 오답 무시·진행 보존, Clear, 문 두 개와 승인 버튼 피드백을 유지한다. 한 슬롯의 12개 정답 완료가 양쪽 문을 연다. 숨은 정답을 새 공개 상태로 전송할 필요는 없다.

[CourseMapData](../../Assets/Game/UI/Runtime/CourseMapData.cs)와 [저장 V3CourseMap](../../Assets/Game/UI/Resources/V3CourseMap.asset) X/Z 구역은 강 [-506.831,499.846]×[1040,2154], 성채 외부 [-88,188]×[2079,2469], 내부 [5,97]×[2176,2402], 계단 [64,124]×[2374,2418], 공동 [3,133]×[2165,2420]이고 Radius는 120/60/40/50/50m다. 계단·공동은 높이를, 내부는 `CastleGameplay.Contains`와 공개 방 bounds를 본다. 동쪽 후보는 내부 시트 밖이고 일부가 외부 시트 Bounds를 넘는다. 기존 마커 추적, 구역 전환과 지도 클램프를 확인하고, 새 공간 공개가 필요하면 제안 범위는 공개 외곽/시트 조정에 한정한다. 개별 함정이나 하수도 선형을 지도 베이크 입력에 넣지 않는다.

## 공간 후보와 단면

기존 keep에 Y=58 회랑을 겹치는 비교안 X=25~75, Z=2246~2352는 검사 상자 Y=48~73에서 저장 Collider AABB 104건과 교차했다. 파티션 개방 후에도 기초와 방 천장이 남는다. 200개 타일에 필요한 개구를 만들려면 왕로의 공용 지지를 별도 구조로 분리해야 하므로, 이 위치는 보존 요구를 만족하는 단순 연결 변경으로 선택할 수 없다.

동쪽 확장을 우선 실측 후보로 둔다. 다음은 조사로 도출한 후보 배치이며 현재 저장 씬에 존재하는 좌표가 아니다.

| 후보 | 시험용 제어 영역 | 저장 Collider 교차 |
| --- | --- | --- |
| 석조 회랑 본체 | 내부 X=151~201, Z=2246~2352, 바닥 Y=58, 천장 Y=73, 구덩이 바닥 Y=48~50. 3m 입구 Z=2349~2352, 3m 출구 Z=2246~2249. 시험 X=149~203, Y=47~74, Z=2244~2354. | 0 |
| 직선 하수도 본체 | 내부 폭 7m 후보 X=211~218, Z=2246~2352, 건조 보행 기준 Y=58. 시험 X=209~220, Y=56~64, Z=2244~2354. 아치 꼭대기와 진입부 오프셋은 후속 결정. | 0 |

```text
                     +Z (지하 계단)
 (50,58,2389) 지하문 ─ 복로 전용 연결 A/B ─ 공통 분기
        왕로 A/B 방 보존                 │            │
  기존 keep X=8..94 | 동쪽 외벽    X=151..201    X=211..218
                   |               회랑 106m     하수도 106m
                   |                -Z 진행       -Z 진행
    기존 현관 앞/안뜰 ◀ 복로 전용 연결 ─ 공통 합류
    남쪽 정문 → 접근로 → 상류 부두 (저장)
```

- 연결 A 후보는 지하문 쪽 복로 전실에서 동쪽 외벽으로 나가 공동 분기와 양 입구 북단을 연결한다. 출구 남단에서 다시 서쪽으로 연결해 기존 현관 앞 또는 안뜰에 합류한다. 개구가 동쪽 성벽, 서비스 윙, 계단탑과 만나는 위치를 별도 단면으로 골라야 한다.
- 연결 B 후보는 동쪽 벽의 외부 갤러리를 따라 북·남단으로 돌리고, 현재 계단 상단과 정문 접근로 주변의 복로 전용 분기/합류를 사용한다. 벽 관통을 줄일 여지가 있으나 연결 거리와 외벽 조망·우회 차단 비용이 커진다. 양 후보 모두 분기 이후 양쪽 연결 길이를 함께 비교하고 계단탑·퍼즐방·왕로 안뜰 동선을 고정 입력으로 둔다.
- 본체 아래 지지까지 확인된 것은 아니다. 해당 고도에는 저장 충돌면이 없으므로 새 기단과 구덩이 외곽 지지 구조가 필요하다. 외곽 암벽, 장식 Renderer, 새 portal의 충돌, 복로 전용 문턱, 아래 암반 및 회랑/하수도 중간 무단 이동은 별도 단면·캡슐 스윕·낙하 검사 대상으로 잡는다. 내측 50×106×15m와 구덩이 유효 깊이를 새 메시 두께와 별개로 측정한다.
- 본체 직선 비교는 106m 대 106m다. [V3NetworkPlayer](../../Assets/Game/Gameplay/Prefabs/V3NetworkPlayer.prefab)의 3.5m/s, 달리기 2.4배(8.4m/s)에서 정상/건조 직선은 약 30.29/12.62초, 전 구간 오염수 ×0.85 가정은 35.63/14.85초다. 현행 하수도 중심선은 `159 + 2√(17²+6²) = 195.06m`, 약 55.73/23.22초다. 모두 단순 기하·속도 산출이며 퍼즐, 체력, 장애물, PvP, 실제 건조·습윤 경로를 포함하는 플레이 시간은 공통 분기→합류에서 양쪽 모두 측정한다. 왕로를 살리기 위해 회랑 경로에는 인위적인 시간 보너스를 두지 않는다.

현 시점에는 승인 치수 변경을 요구하는 증거가 없다. 동쪽 외벽/지지 시공과 구체 연결은 V3-TRAP-02의 실측 게이트다. 거기서 퍼즐방·계단 보존과 치수가 양립하지 않으면 후보와 근거를 남기고 승인 변경을 사용자에게 요청한다.

## V3-TRAP-02 저장 레이아웃

[LevelBlockoutV3](../../Assets/Game/Level/Scenes/LevelBlockoutV3.unity)의 `Trap Corridor V3 (isolated)`를 [TrapCorridorGeneratorV3](../../Assets/Game/Level/Editor/TrapCorridorGeneratorV3.cs)가 개별 생성한다. [TrapCorridorLayoutV3](../../Assets/Game/Level/Runtime/TrapCorridorLayoutV3.cs)는 씬 참조만 저장한다. 좌표 순서는 월드 X/Y/Z, 단위는 m다.

| 구성 | 저장 좌표 및 계약 |
| --- | --- |
| 내부와 격자 | X=151–201, Z=2246–2352, 지지면 Y=58, 천장 슬래브 하단 Y=73. 측벽과 천장 두께 2m. 7개 석조 리브는 천장 아래로 내려온다. 50m 폭과 15m 높이는 리브 사이 단면에서 실측한다. |
| 안전 구역과 경계 | 입구 Z=2349–2352, 출구 Z=2246–2249. 각각 50×3m. 양끝의 6×5m 포털 중심은 X=176. Z=2249–2349의 지지는 독립 타일 Collider가 담당한다. |
| 구덩이와 기단 | X=151–201, Z=2249–2349, 하부 지지 Y=49, 유효 깊이 9m. 양단 옹벽과 측벽이 구덩이를 닫는다. 하부 슬래브 아래에는 기존 동쪽 암반과 맞물리는 경사 기단을 배치했다. |
| 타일과 장애물 | 10열×20행. 행은 북쪽 입구에서 −Z 방향으로 증가하며 열은 +X 방향이다. 1부터 시작하는 ID는 `(row−1)×10+column`. 타일 중심은 X=`148.5+5×column`, Y=58, Z=`2351.5−5×row`. 연속 5×5m Box 지지와 모서리를 가공한 공유 표시 메시를 분리했다. 기둥 24개와 벽 피어 8개는 타일 남동 모서리에서 구덩이 바닥과 천장을 잇는다. |
| 후속 타일 데이터 | 중심, floor bounds, 개별 표시·지지 및 장애물 참조, 장애물을 뺀 X/Z 직사각형 보행 영역과 벽 인접 데이터를 저장한다. 후속 경로 탐색에는 캡슐 반경을 적용한다. 양쪽 외벽 타일 40개는 Y=59.15의 벽면 안쪽 0.03m에 발사 앵커가 있고, ±X 축과 Z 오프셋 ±2.5m를 사용한다. |
| 분기·합류 | A안 변형. 지하문 (50,58,2390.8)에서 전실을 따라 Z=2363으로 내려온 뒤 keep 동벽과 `Curtain_5`의 닫힌 개구를 통해 (176,58,2363) 분기로 이어진다. B안의 Z=2389–2399 직선은 계단탑과 성벽에 걸렸다. 출구는 (176,58,2240) 합류 후 X=156 갤러리에서 Z=2170의 `Curtain_4` 닫힌 개구를 통해 안뜰로 이어진다. 기존 X=50 정문과 접근로를 사용한다. 갤러리 일부는 기존 지지면보다 0.06m 낮다. |
| 닫힌 개구 | 마지막 keep `EastOuter`, `Curtain_5`, `Curtain_4` 세 Box를 같은 전체 윤곽의 석재 조각과 활성 마개로 분할했다. keep 공칭 폭 4.4m, 성벽 개구의 월드 Z 투영 폭 6m, 높이 5m다. 에디터 검증만 저장하지 않은 상태로 마개를 연다. |
| 체크포인트 앵커 | 안전 구역 중심 (176,58,2350.5), 슬롯 (174.7,58,2350.5)와 (177.3,58,2350.5). 실제 체크포인트 바인딩과 리스폰은 기존 지하문 경로를 사용한다. |
| 하수도 예약 | X=211–218, Z=2246–2352, 건조 보행 기준 Y=58. 7×106m 공간이며 내부 바닥과 환경은 후속 저작 대상이다. 입구 (214.5,58,2352), 출구 (214.5,58,2246)에 닫힌 마개가 있고 양끝 갤러리에서만 접근한다. |

[개구 생성기](../../Assets/Game/Level/Editor/TrapCorridorPortalAuthoringV3.cs)는 회랑이 저장된 씬의 기존 성채 외부·내부를 재생성할 때 닫힌 패널을 재구성한다. 기존 `CastleGameplay`의 체크포인트, 5개 함정, 하수도, A/B 퍼즐룸, 계단탑과 지하 레벨은 기존 경로에 남는다. 회랑의 런타임 데이터에는 경기 전환이나 개발 진입점이 없다. 공개 지도 아틀라스와 마커는 기존 상태를 유지하며 공식 성채 외관 카메라에는 확장부가 보인다.

CastleFloor, Wall, StairMasonry, UndergroundStone, WroughtIronGrille 재질과 프로젝트 기본 Cube를 재사용했다. 회랑 전용 파생 바닥 재질 4개, 방사 재질 1개, 타일·석조 리브·경사 기단 메시 3개를 추가했다. 팀 원본과 공용 재질을 보존했으며 외부 에셋을 도입하지 않았다. 고정 석재는 정적 배칭 플래그를 사용한다. 타일 메시와 지지는 개별 상태를 지원한다. 장식에는 국소 광원 8개와 방사 재질을 사용한다.

V3-TRAP-03은 저장된 타일과 벽 참조로 효과와 물리 상태를 구성한다. [집중 검증과 계측](../Playtest/ValidationSummary.md#v3-trap-02)

## 자산과 권리

표의 경로는 저장소 기준이다. 프로젝트의 팀 전달본·생성물에는 아래 저작권 감사에서 원저작자·배포 권한이 확인된 외부 파일과 팀 후보가 함께 있다. 팀 문서의 제작·납품 설명으로 재사용 후보를 지정했으며, 신규 출시 전 모델과 참조 텍스처·재질 단위로 팀 권리 기록을 대조한다. 기존 Player 포함 여부는 권리 확인 범위를 넓혀 주지 않는다. 아래 비용은 예상 병목이다. [팀 작업 에셋 카탈로그](../../Assets/05_Gimmick_Working_Assets/90_Catalog/README.txt) · [수정 모델 원본 안내](../../Assets/07_Revised_Gimmick_Models/README.md) · [품질 감사](TechnicalQualityAudit.md)

| 필요 자산 | 실제 위치와 현재 사용 | 파생/부족 구성, Collider·재질·예상 비용 |
| --- | --- | --- |
| 돌 타일 | [CastleFloor.mat](../../Assets/Game/Level/Data/V3WorldMaterials/CastleFloor.mat), [팀 Floor 텍스처](../../Assets/Terrain3_Test/Castle/Floor). 현재 성채 기초·안뜰. | 팀 재질의 파생 후보. 단일 기초 MeshCollider를 각 타일 기하에 재사용할 수 없어 공통 5m 타일 메시·BoxCollider와 구덩이용 지지 구조를 만든다. 공유 재질 변형으로 200개 중복 Material과 큰 결합 바닥 재생성을 피한다. |
| 성벽, 기둥, 천장, 아치 | [Wall.mat](../../Assets/Game/Level/Data/V3WorldMaterials/Wall.mat), [StairMasonry.mat](../../Assets/Game/Level/Data/V3WorldMaterials/StairMasonry.mat), [CastleRoof.mat](../../Assets/Game/Level/Data/V3WorldMaterials/CastleRoof.mat), [팀 Wall FBX](../../Assets/GimmickModels/03_Door/FIX_CASTLE_WALL_01.fbx). 현재 생성기 박스 벽·포털·현관 기둥·아치·지붕. | 생성기 박스/아치와 팀 URP 재질 재사용 후보. 정적 메시 공유와 단순 벽·기둥 Box 및 지붕 MeshCollider. 저층 아치·새 부벽·현관 연결 모델은 치수에 맞춰 제작한다. FBX 자체 Collider를 레벨 기준으로 삼기 전에 임포트와 재질 매핑 확인. |
| 가시 | [MOV_TRAP_SPIKES_02](../../Assets/07_Revised_Gimmick_Models/04_Traps/MOV_TRAP_SPIKES_02.prefab). 성채 Spikes, 검토용 SpikeLift 분리. | 팀 가시의 시각 파생, 기존 시각 clone은 Collider 비활성, 현행 공격은 별도 Box. 실측 점프 높이용 짧은 가시/구멍 타일과 공유 금속 재질, 함정 공격 Collider 필요. |
| 화염, 철 격자 | [MOV_TRAP_FIRE_02](../../Assets/07_Revised_Gimmick_Models/04_Traps/MOV_TRAP_FIRE_02.prefab), [WroughtIronGrille](../../Assets/07_Revised_Gimmick_Models/Materials/WroughtIronGrille.mat), [StoneBase](../../Assets/07_Revised_Gimmick_Models/Materials/StoneBase.mat). 성채 Fire. | 팀 격자·석재 받침·ParticleSystem. 프리팹의 여러 BoxCollider는 현재 시각 clone에서 꺼진다. 화염 공격은 타일 전체 전용 Collider. 오버드로가 큰 화염 입자를 풀로 제한하고, 안전에 필요한 코어 표현을 별도 보장한다. 격자와 배수구는 간단한 시각 파생 및 필요한 벽 Collider 사용. |
| 화살, 발사 장치 | [MOV_TRAP_ARROW_01](../../Assets/05_Gimmick_Working_Assets/04_Jump_Map_Treasure/MOV_TRAP_ARROW_01.prefab), [팀 화살 FBX](../../Assets/02_Medieval_Fantasy_Models/04_Jump_Map/21_Platform_Spike_Fire_Arrow/MOV_TRAP_ARROW_01.fbx). 현재 움직이는 성채 시각 clone. | 팀 화살 메시 재사용 후보. 기존 모델 Collider 비활성 및 공격 Box 방식 대신 공유 메시·재질과 서버 sweep. 축별 벽 슬롯·무작위 위치를 읽을 수 있는 발사 장치와 충돌 효과를 별도 제작. |
| 낙하 돌 | [MOV_TRAP_ROCK_02](../../Assets/07_Revised_Gimmick_Models/04_Traps/MOV_TRAP_ROCK_02.prefab). 성채 RollingRock. | 팀 돌 파트만 파생. 원본 SphereCollider와 조립물 Box는 현행 시각 clone에서 비활성. 천장 홈, 돌가루, 바닥 그림자 및 충돌 파편 추가. 고비용 물리 파편 대신 표현용 풀 사용. |
| 붕괴 판, 파편 | [MOV_JUMP_VANISH_PLATFORM_01](../../Assets/05_Gimmick_Working_Assets/04_Jump_Map_Treasure/MOV_JUMP_VANISH_PLATFORM_01.prefab), [UndergroundVanishPlatform](../../Assets/Game/Gameplay/Runtime/UndergroundVanishPlatform.cs). 지하 소멸 및 작업 에셋 검토. | 기존 재질·실루엣은 참고 후보. 작업 프리팹 미리보기는 메시 숨김이다. 5m 구조, 독립 지지 Box·구덩이 분류, 균열 표시와 파편 메시 제작. 충돌 파편을 상시 생성하면 비용이 커진다. |
| 충격파 | [GameplayEffects](../../Assets/Game/Gameplay/Runtime/GameplayEffects.cs) 씬 공용 기존 장식 입자/URP 재질. | 회랑 충격파 전용 모델의 현행 사용 근거는 발견되지 않았다. 메시 링과 저비용 재질을 제작하고 Collider 대신 서버 캡슐 검사. 투명 오버드로와 입자 상한 측정. |
| 회전 칼날 | [MOV_TRAP_HAMMER_01](../../Assets/05_Gimmick_Working_Assets/03_Information_Sharing_Doors/MOV_TRAP_HAMMER_01.prefab) 성채 Hammer의 금속 표현 참고. 팀 기계 재질은 파생 후보. | 쌍날·중심축/전조 경로의 완성 구성은 확인되지 않았다. 날 메시와 공격 볼륨이 같은 길이·높이 파라미터를 읽도록 제작한다. 간결한 공유 메시, 날 sweep, 활성 슬롯만 업데이트. |
| 하수도 벽돌·아치·배수관 | [UndergroundStone.mat](../../Assets/Game/Level/Data/V3WorldMaterials/UndergroundStone.mat), [Slate.mat](../../Assets/Game/Level/Data/FortressMaterials/Slate.mat). 현행 런타임 하수도 측벽·덮개와 데크. | 기존 Box deck/side는 신규 통로의 폭·건조로·수로턱 규격에 맞춰 새 생성물로 만든다. 습윤/이끼·배수관·배수구 파생, 레이어와 Collider를 분리한다. 모듈 공유로 셰이더 상태 전환을 줄인다. |
| 오염수 | [ENV_WATER_FACET_02](../../Assets/07_Revised_Gimmick_Models/02_River/ENV_WATER_FACET_02.prefab), [MedievalFlowURP.shader](../../Assets/RaftSetup/MedievalFlowURP.shader). 팀 원형 검토 표면과 기존 라프트/흐름 자원. | 얕은 오염수의 신규 스트립, 물 바닥 Collider와 물 점유 볼륨이 필요하다. 강의 뗏목/수중 보석 판정과 별개로 만든다. 투명 겹침·반사·깊이 비용을 D3D11에서 확인한다. |
| 횃불과 조명 | [FIX_CASTLE_TORCH_01](../../Assets/02_Medieval_Fantasy_Models/03_Door_Opening/16_Fire_Spike_Rock_Traps/FIX_CASTLE_TORCH_01.fbx) 팀 원본. 현행 Castle trapModels에는 미연결. | 장착 구조, 임포트 재질 및 장식 Collider 필요성 확인. 공유 방사 재질과 베이크 가능한 조명 우선. 함정마다 Realtime Light를 생성하지 않는다. |
| 경고/발동음 | [metal-ringing.wav](../../Assets/Game/Audio/Clips/metal-ringing.wav), [sword-unsheathe3.wav](../../Assets/Game/Audio/Clips/sword-unsheathe3.wav), [swing2.wav](../../Assets/Game/Audio/Clips/swing2.wav), [swing3.wav](../../Assets/Game/Audio/Clips/swing3.wav), [Flame.ogg](../../Assets/Game/Audio/CourseClips/Flame.ogg). 현행 함정 경고·기계·화살·화염 및 동굴 루프. | CC0 고지 범위에서 재사용 가능. 7종 식별이 가능하도록 붕괴·낙하·칼날·충격용 레이어/foley가 부족하다. 피어별 16개 풀에 동시 요청이 몰릴 때 손실 계측. 오디오는 Collider/재질 해당 없음. [AudioCredits](../../Assets/Game/Audio/AudioCredits.txt) |
| 하수도 환경음 | [CastleRoom.ogg](../../Assets/Game/Audio/CourseClips/CastleRoom.ogg), [RiverWater.ogg](../../Assets/Game/Audio/CourseClips/RiverWater.ogg), [RiverRain.ogg](../../Assets/Game/Audio/CourseClips/RiverRain.ogg). 현재 성채/계단 bed 및 강 공간음. | CC0 고지 범위에서 재편집 가능. 저연속 흐름, 드립과 잔향 조합을 파생하거나 팀 자체 녹음. 새 루프 수를 늘리기 전에 기존 채널을 재할당하고 루프 전환·메모리·우선순위를 측정한다. [AudioCredits](../../Assets/Game/Audio/AudioCredits.txt) |

CC0 범위 확인은 기존 audio notice의 출처·클립과 감사의 [KayKit 텍스처](../../Assets/KayKit/addons/kaykit_dungeon_remastered/Assets/obj/dungeon_texture.png) blob 대조, 그리고 제공자 원문에 한정했다. 동일 저작자 전체 목록이나 유사 파일 이름으로 개별 권리를 추정하지 않는다. 제3자 후보는 이번 단계에 임포트하지 않았다.

- KayKit Dungeon Remastered 1.0은 공개 패키지 고지 기준 CC0다. 벽·기둥·아치 후보로만 검토한다. 스타일과 Collider 정합을 보고 팀 생성물 우선으로 판단한다. [제공자 패키지](https://github.com/KayKit-Game-Assets/KayKit-Dungeon-Remastered-1.0) · [해당 릴리스 고지](https://github.com/KayKit-Game-Assets/KayKit-Dungeon-Remastered-1.0/blob/b0ca9bd96a8072ab36a3a5464f00ed1e06a16d07/LICENSE.txt)
- Poly Haven의 Charlotte Baglioni 제작 Mossy Brick Floor는 에셋 페이지와 제공자 라이선스에서 CC0 및 상업 배포 허용을 확인했다. 습윤 석재 표현에 맞을 경우 다운샘플한 공유 텍스처 후보로 사용한다. [Mossy Brick Floor](https://polyhaven.com/a/mossy_brick_floor) · [제공자 라이선스](https://polyhaven.com/license)
- Kenney Impact Sounds 1.0은 원문 CC0다. 돌·금속 후보를 후속 청취하고 선택한 파일의 원본 버전과 파생 내역을 오디오 고지에 추가할 수 있다. 제작자가 확보되지 않은 쌍날/발사기·파편/충격파·아치/배수관·하수도 드립은 파생 또는 직접 제작을 기본 후보로 둔다. [Kenney Impact Sounds](https://kenney.nl/assets/impact-sounds)

## 런타임 책임과 발동 스케줄

V3-TRAP-03의 일곱 개별 작동은 [V3-TRAP-04 서버 일정](#v3-trap-04-server-scheduling-and-synchronization)에서 재사용된다. 생산 경로 전환은 V3-TRAP-07 범위다.

| 책임 | 후속 구조 후보 |
| --- | --- |
| 회랑 저작 | `TrapCorridorLayoutV3`에서 200개 안정 ID·행/열·월드 footprint·지지면·Collider·접근 그래프·발사 벽/축·경계/전실·복로 체크포인트를 검증한다. 하수도 진입, 습윤 볼륨, 건조로와 종점은 별도 데이터로 바인딩한다. |
| 정의 및 상태 | `TrapCorridorDefinition`에 종류별 timing/weights와 표현 레퍼런스. 서버 배열에 `tileId, kind, revision, warnAt, activeAt, endAt, restUntil, eligibleAt` 및 seed/파라미터를 저장. 중앙 `TrapCorridorGameplay` 후보가 슬롯 상태, Match/Epoch, 격자와 섹터별 due-time 목록, 공격·투사체·붕괴·경로 통과를 소유한다. |
| 왕로/하수도 | `CastleGameplay`는 왕로 정답·기존 개방/승인·공용 문양 상태의 단일 소유자다. 신규 회랑에는 서버가 승인한 진행과 복로 문턱만 넘긴다. 하수도 건조/습윤은 독립 영역 판정으로 `RiverGameplay`나 현행 `Contains`의 broad bounds에 기대지 않는다. |
| 표현과 검증 | 클라이언트 뷰는 중앙 상태에서 시간과 파라미터를 읽고 콜라이더 전환, 파생 메시/입자/공간음을 일치시킨다. 서버 Collider와 피해가 우선이다. 저작/Development에서만 타일 ID, capsule/arrow/blade sweep과 상태 로그를 노출한다. |

서버는 seeded 난수로 초기 due 시각을 분산하고 타일별로 최소 휴식 이후 개별 후보를 올린다. 구간별 시간 가중 위험 점유율 `Σ(전조+활성 tile-seconds)/(50×측정초)`를 소비량으로 잡아 목표에 맞춰 admission을 늘리거나 보류한다. 우선순위는 오래 기다린 due 후보와 분산된 무작위 순서를 조합한다. 목표보다 여유가 없으면 일정만 미루고 종류를 다시 뽑지 않는다. 종류 선택은 적격 admission마다 한 번 수행하고 타입별 유효 서식/벽·후속 참조를 검증한다. 계측 시 발동 건수 기준 종류별 실측 비율과 기간 가중 점유를 구분한다. 목표가 동일해도 지속 시간이 다른 종류는 더 오래 보인다. 종류별 가중 기대값의 비율 E[전조+활성] / E[전조+활성+휴식+추가 보류]로 초기 보류를 추정한다. 목표별 추가 보류 초기치는 E[전조+활성]/목표−E[전조+활성+휴식]이다. 음수면 보류 없이도 목표에 닿기 어려운지 확인한다. 이 산식에는 안전 탐색·유한 표본·시간 상관이 없으므로 장기 seed 검증으로 보정한다.

퍼센트는 순간 상한이 아니다. 정지·시작 ramp-up과 정상 활성 구간을 따로 표기하고, peak 및 P95/P99 위험 타일 수를 계측한다. 1초 구간 평균을 정확히 맞추기 위해 전체 일정이나 원래 순서를 재시작하지 않는다. 장기간 seed 반복에서 목표 편차, zone별 보류 시간 및 starvation을 기록한 뒤 허용 오차와 실시간 상한이 필요한지 결정한다. 같은 tick에 다수 급증하는 경우에도 경고 시간 보장과 풀 포화를 확인한다.

구조물 footprint는 활성 공격의 기존 물리 지정을 바꾸는 사유가 아니다. 전체 타일 범위를 예약하는 종류는 실제 이동 가능한 면적에서 표현과 공격을 맞춘다. 구조물 받침이 붕괴 중 지지면이 되지 않게 하며, 칼날 중심과 반경 sweep·낙하 드롭석·필요한 앵커의 간섭을 저작 단계에서 걸러 공통 6종이 발동할 수 있게 한다. 예를 들어 blade 중심과 swept ring 근처에 기둥을 두기 어려운 타일은 경계의 일부 공간으로 기둥을 옮긴다. 공통 확률을 조용히 다시 정규화하는 구현은 피한다. 화살은 정규 X/Z 방향 벽면만 저작하고 첫발 중앙과 기존 계약 폭에서 펼칠 두 발의 초기 경로를 모두 검증한다. 발사 후의 벽·기둥 차폐는 실제 판정이다.

플레이어별 3×3은 현재 발 타일과 캡슐 폭을 사용한다. 타일을 여러 보행 표본과 연결 가능한 포털로 표시해 기둥 뒤와 대각선 모서리를 검사한다. 현재 감속 시 실제 속도 및 지원 바닥으로 탐색하며 장애물 캡슐 sweep, 수평 거리와 유효 착지, 현재 전조/활성 및 예약된 발동 시각으로 도달 가능성과 안전 유지 시간을 계산한다. 기본 후보는 점프 정밀 입력을 요구하지 않는 지원 경로다. 필요 시 점프 가능한 경로는 별도 관측 지표로 센다. 밀도를 만족하는 범위에서 양쪽 후보가 유지되는 admission을 먼저 고르고, 밀도 확보에 필요하면 예정 발동을 허용한다. 거절/실패는 플레이어 슬롯·구간·시각·지속·원인으로 집계한다. 폐쇄, 지지 상실, 예정 전조, 현재 감속 도달 불가, 밀도 우선으로 구분한다. 현재 타일 및 3×3 모서리·입구/출구 경계, 외부 화살 통과도 재현한다.

## 물리, 피해, 보석과 이동

[V3NetworkPlayer](../../Assets/Game/Gameplay/Prefabs/V3NetworkPlayer.prefab)는 [NetworkPlayer 원형](../../Assets/_Project/Prefabs/Player/NetworkPlayer.prefab)을 감싸며 높이 2m·반경 0.45m·center Y=1m 캡슐, jumpHeight 1.5m, 중력 20m/s²를 사용한다. 아래 캡슐/구간을 Host와 원격 Client에서 확인한다.

| 대상 | 구현 및 회귀 후보 |
| --- | --- |
| 가시·화염 | 위치/높이를 합의한 Box 또는 단순 볼륨과 실제 캡슐을 비교한다. 가시는 공중 입력 여부와 무관하게 발이 실제 Collider를 넘었을 때만 피한다. 화염은 정상 발·몸 높이와 점프 최고점보다 높은 타일 기둥을 사용한다. 반복 활성 접촉은 기존 cave 함정과 별개인 신규 회랑 피해 게이트를 통과한다. |
| 화살 | 서버의 3발 spawn 시각은 active 시작 후 0/0.25/0.50초다. 서버는 이전 위치→현재 위치로 얇은 sweep을 하여 먼저 닿는 벽·기둥·플레이어에서 제거한다. 30Hz에서 약 0.667m/tick이므로 끝점만 보는 검사는 위험하다. 이동 중 캐릭터 표본과 발사 시각 사이 상대 이동도 검증한다. 경계의 경로별 최대 거리 및 안전 구역을 포함한 출입구 끝에 lifetime guard를 둔다. 풀은 경기 ID와 투사체 ID로 재사용하고 종료 시각/좌표를 배치로 전달한다. |
| 낙하 | 정지 상태에서 15m를 떨어뜨리면 g=20 가정에서도 약 1.22초가 걸린다. 최종 0.7초 전조 또는 0.5초 공격 시간만으로 기대 동작을 구현할 수 없다. 전조 내부의 별도 시각 궤적에 가속/초기속도를 부여해 공격 시작에 바닥 충돌을 맞추는 후보를 우선 검증한다. 공격 0.5초는 충돌부터 집행하고, 낙하 물체는 충돌 표현 뒤 정리한다. 전조 시작 전의 피해나 감지할 수 없는 공격을 만들지 않는다. |
| 붕괴 | 서버는 제거 바닥과 pit의 전용 지지·경계 ID를 기록하고 시작 tick에 Collider를 비활성화한다. 일반 `SafeGround`/gem ray 및 체크포인트 지원에 pit 바닥·암반·하부 월드를 포함하지 않는다. 추락 깊이, 캡슐 진입, 정상 점프 교차를 구분하는 서버 fall plane/volume을 검증한다. active 2초 종료에 복원 예정이면 이전/현재 캡슐 표본과 실제 복원 부피를 먼저 검사한다. 구덩이 안 생명은 즉사·입구 이동 확정 후 복원, 플레이어 좌표 복제가 늦으면 해당 겹침에 한해 충돌 재활성 전 별도 판정을 둔다. 입구 스폰과 카메라가 동시 붕괴/정지/재입장에서도 물리적으로 들어가지는지 확인한다. |
| 충격 | `GameplayCharacter.Contest`의 서버 시작→life를 검증하는 owner 이동 RPC→`CharacterController.Move` 1/120초 이하 세분 이동과 벽 정지를 재사용한다. PvP Hit/Thrown의 감쇠와 제어 종료 잔류 속도를 그대로 빌리면 거리 보장이 어렵다. 전용 motion 이유·거리 예산과 8방향의 5m/약 7m 제한을 제안한다. 0.35초 gate는 `(activationRevision, slot, life)`의 별도 시각이고 일반 I-frame을 조회하지 않는다. 잡기·던지기와 충돌했을 때 물리에는 적용하되 기존 상호작용 수명을 보존하는 우선순위를 후속 검증한다. |
| 회전 칼날 | 같은 서버 시각 및 활성 파라미터로 중앙 회전 두 공격 볼륨과 메시를 만든다. 반경 2.3m와 초당 180°, 무작위 부호를 공유한다. 연속 각도 sweep과 양 에지 디버그 오버레이에서 시각과 Collider가 맞는지 검사한다. 점프 높이는 기존 캡슐의 실제 궤적과 칼날 높이로 정한다. |

[PlayerMovement](../../Assets/_Project/Scripts/Player/PlayerMovement.cs)의 현재 `GroundSpeedScale`은 서버 `movementSpeedMultiplier`(잡힌 상태 경로) × Castle × Underground다. 기존 `wantsSprint`에는 Castle injury 제한이 있고, 스태미나·점프 승인 및 충돌 이동은 [GameplayCharacter.Contest](../../Assets/Game/Gameplay/Runtime/GameplayCharacter.Contest.cs)가 담당한다. 신규 회랑의 0.85/0.70과 오염수 0.85를 별도 사유로 전달하는 후보를 둔다. 기존 배율 합성이나 해당 사유의 중첩 정책을 이번에 결정하지 않는다. 습윤 경계, 진입/이탈 후 잔류 화살, 잡힌 상태, 점프 중 판정, 3인칭/1인칭 및 기존 이동 예외를 시험하고 정책이 필요한 실제 중첩을 확인한다. 최종 수치는 승인 피해 계약을 유지한다.

서버는 안정 슬롯과 [GameplayCharacter](../../Assets/Game/Gameplay/Runtime/GameplayCharacter.cs)의 `RespawnCount`를 묶어 strike/slowUntil/resetAt/invulnerableUntil과 마지막 구역 진입을 저장한다. 0.35초 판정과 일반 피해는 server time으로 정렬한다. 같은 tick 다중 타격은 확정 시각과 안정적인 ID로 순서를 정하고 첫 승인부터 즉시 gate를 적용한다. 피격 번호와 별도로 감속·기록 만료를 계산하며 일반 예외와 피격 순서를 테스트한다. 안전 지대 진입/회랑 이탈은 서버 볼륨의 경계 사건으로 한 번만 reset한다. 입구와 출구에 계속 머무는 사람도 이후 화살에 맞고 기록이 유지된다. 일반 이동·충격·결투와 공유하는 스태미나 차감은 전용 서버 호출에서 `max(0,current−cost)`로 수행하고 기존 회복 지연과 동시 sprint 비용 순서를 검증한다. 기존 `SpendStamina`는 비용 미달이면 거절하는 경로도 있어 두 번째 피격 차감에 그대로 사용할 수 없다.

[GemOwnership](../../Assets/Game/Gameplay/Runtime/GemOwnership.cs)의 `TryDropServer`는 1.5초 획득 보호를 적용한다. 승인된 회랑 피해만 호출할 수 있는 명시적 강제 드롭 사유를 추가하는 후보가 필요하다. 기존 `Release`의 owner/state/position/revision과 픽업 경합을 재사용한다. [RespawnManager](../../Assets/_Project/Scripts/Game/RespawnManager.cs)는 같은 프레임에 해당 소유자가 떨어뜨린 보석도 지역 목적지로 옮길 수 있다. 세 번째 피격 직후 일반 복구가 이를 상류 부두 등으로 덮으면 목표 위반이다. 회랑 사망 사유에서만 피격 위치/인접 유효 지지 최종 결과가 한 번 확정되게 한다. 붕괴 중 이미 바닥에 놓인 보석도 제거 상태가 바뀔 때 확인한다. 지지 후보는 같은 회랑/안전 구역 상단의 walkable mask, 캐릭터 캡슐 공간, 안정 경계 및 최근 제거 여부로 제한하고 가장 가까운 유효 지지, 결정적 동률 순서, 입구 안전 fallback을 제안한다. 기존 지하·강의 지역 복구, PvP drop 보호와 죽음 규칙은 다른 사유에서 기존 경로를 유지한다.

## V3-TRAP-03 독립 함정 구현

[CorridorTrapDefinition](../../Assets/Game/Gameplay/Runtime/CorridorTrapDefinition.cs)의 전조와 휴식은 양끝 사이 1/3 및 2/3을 계산한다. 선택 가중치는 승인된 구간별 표를 사용한다. [CorridorTrapMechanics](../../Assets/Game/Gameplay/Runtime/CorridorTrapMechanics.cs)의 호출자가 종류, 안정 타일 ID, zone, match, epoch, 증가 revision, 전조 시작 서버 시각 및 seed를 전달한다. 중앙 `Tick`은 두 시점의 같은 생명 캡슐 표본을 받는다. 활성 구간은 시작을 포함하고 끝을 제외한다. 타일당 현재 발동 하나와 최근 revision을 보관하고 종료 후 지원을 복원하고 시각 자원을 풀에 반환한다.

| 함정 | 판정 및 표현 |
| --- | --- |
| 가시 | 저장된 5×5m footprint에서 Y=58부터 0.85m의 공격 볼륨과 캡슐을 비교한다. 팀 `MOV_TRAP_SPIKES_02` 단철가시 메시 16개와 어두운 바닥 소켓을 사용한다. 가시는 예고 중 올라와 활성 첫 시각에 정해진 높이에 닿는다. |
| 화염 | 5×5×5m 공격 볼륨을 매 활성 표본 검사한다. `MOV_TRAP_FIRE_02` 단철 격자와 바닥 불씨 및 5m 코어 화염 메시를 사용한다. 추가 불씨만 연출 강도에 따라 숨긴다. |
| 화살 | Y=59.15에서 20m/s로 0/0.25/0.50초에 발사한다. 첫 발은 중앙이며 나머지 두 발은 타일 폭에 반지름 0.02m 여유를 둔 seed 표본이다. 저장된 40개 앵커는 ±X다. 월드 sphere sweep과 직전·현재 이동 캡슐의 상대 경로를 비교해 가장 이른 충돌을 승인한다. 동률이면 월드 차폐를 먼저 적용하고 플레이어끼리는 슬롯으로 결정한다. 화살은 4초의 별도 수명과 안전 지대를 포함한 경계를 갖는다. 팀 `MOV_TRAP_ARROW_01` 메시와 세 철제 발사구, 안쪽 방향 표시, 재사용 충돌 링을 사용한다. |
| 낙하 | 팀 `MOV_TRAP_ROCK_02` 돌이 천장 하단에서 내려와 전조가 끝날 때 Y=58에 닿는다. 활성 첫 표본에서 충돌 링과 5×5×4m 공격 부피가 함께 나타난다. 돌은 충돌 초기에 사라지고 판정은 0.5초까지 유지한다. |
| 붕괴 | `floorRenderer`와 `floorSupport`를 한 타일 단위로 끈다. 균열 전조와 활성 붉은 가장자리를 표시한다. 캡슐이 바닥판 하단 아래 구덩이에 진입하면 슬롯·생명·발동당 복구를 요청한다. 2초가 지나도 구덩이 또는 복원판을 가로지르는 캡슐이 있으면 복원을 보류한다. replica 뷰는 해당 revision의 서버 복원 확인을 받는다. 유효 타일 지원은 활성 타일 BoxCollider의 동일성으로 구분한다. |
| 충격 | seed에서 8방향을 고르고 축당 5m를 0.5초 동안 기존 owner 이동 RPC와 최대 1/120초 CharacterController 하위 단계에 전달한다. 직선 최대 5m, 대각선 최대 7.071m이며 측면 충돌에서 수평 성분을 끊는다. 이동 중 일반 조작을 제한하고 종료 때 남은 수평 힘을 넘기지 않는다. 동일 발동·슬롯·생명의 접촉 재요청 간격은 0.35초다. 캐리·PvP 모션·특수 이동 중에는 기존 제어가 우선하며 진행 중 충격도 중첩하지 않는다. |
| 칼날 | 타일 중심에 Y=58.45–58.69의 폭 0.24m 상자 두 개를 배치한다. 철 날과 공격 볼륨은 가장 먼 모서리까지의 반경 2.3m, 초당 180° 및 seed 방향을 공유한다. 서버는 이전 각도와 현재 각도 사이의 캡슐 분리 거리와 칼날 끝 이동 상한을 비교한다. 마지막 분할의 보수적 허용 범위는 4mm다. |

`Detected`는 일반 접촉, 추락 복구 또는 충격을 발동 식별자, 슬롯, 생명, 시각, 위치 및 해당되는 투사체 ID와 함께 전달한다. `ProjectileChanged`는 발사와 종료의 원점·방향·시각·판정 위치·소멸 사유를 전달한다. V3-TRAP-04는 두 이벤트를 서버 tick, 회랑 수명 및 상태 복제에 연결한다. V3-TRAP-05는 이 접촉을 서버 피해 승인에 사용한다.

[TrapMechanicAssets](../../Assets/Game/Level/Data/TrapCorridorV3/TrapMechanicAssets.asset)는 팀 모델의 메시를 선택한다. 저장 타일은 붕괴에 재사용한다. [CorridorTrapPresentation](../../Assets/Game/Gameplay/Runtime/CorridorTrapPresentation.cs)은 직접 작성한 발사구·균열·링·화염·쌍날을 팀 돌·철·방사 재질과 조합한다. 필수 전조, 활성 붉은 테두리와 공격 형상은 연출 강도 0%에서 유지한다. 시각 슬롯·화살·충돌 표현은 풀로 재사용하고 [공간음](AudioArchitecture.md#이벤트-소유권)은 같은 시각 경계를 한 번만 소비한다. 원본 프리팹의 Collider, Animator 및 ParticleSystem은 복제하지 않는다.

정상 Castle Return과 저장된 닫힌 마개는 유지한다. 격리 에디터와 Development Player 시험에서 개별 발동을 요청한다. [검증 결과](../Playtest/ValidationSummary.md#v3-trap-03)

## 권한, 재입장과 경기 수명

[V3Gameplay의 NGO 설정](../../Assets/Game/Gameplay/Scenes/V3Gameplay.unity)은 30Hz, 패키지는 NGO 2.13.3 및 UTP 2.7.4이며 Fixed Timestep은 0.02초다. [OwnerNetworkTransform](../../Assets/_Project/Scripts/Networking/OwnerNetworkTransform.cs)은 일반 이동의 소유자 권한을 유지한다. 서버는 복제된 캡슐 위치 표본으로 일정, 충돌·화살 명중, 충격 방향, 일반 피해, 붕괴/사망, 감속·스태미나, 보석, 체크포인트 및 수명 전이를 승인한다. Client hit claim이 정본이 되는 경로는 도입하지 않는다. Host/Client 위치 표본 지연과 잘못 온 생명 이벤트를 관찰한다. [현재 NGO/UTP 기준](NetworkBaseline.md)

[GameStateManager](../../Assets/_Project/Scripts/Game/GameStateManager.cs)의 `CommitFirstGemReturn`, NGO server time과 `MatchIdentity`(NetworkObjectId), [NetworkSpawnCoordinator](../../Assets/_Project/Scripts/Networking/NetworkSpawnCoordinator.cs)의 승인 슬롯과 씬 재생성을 재사용한다. 첫 보석과 Return 이후 지하문을 위쪽에서 바깥 방향으로 실제 통과한 첫 슬롯 사건에 한 번 시작한다. 단순 Phase 변경이나 재입장 스폰이 문 통과로 카운트되지 않게 한다. 시작한 일정은 빈 구역에서도 진행한다. 두 슬롯의 경로별 진입→같은 경로 종점→합류 통과를 승인한 뒤 pause한다. 재진입과 상대 종점이 같은 tick에 경합하면 승인된 경계 순서를 적용하고 현재 true/false crossing 기록을 확인해 중간 퇴장·입구 역주행을 종점으로 세지 않는다. pause 때 살아 있는 화살 제거, 활성 뷰 종료, 붕괴 캡슐 처리와 바닥 복원. 종료 전 회랑 재진입은 증가하는 활성 epoch과 새 seed로 시작한다. 복로 다리 시작 체크포인트의 실제 승인 이벤트를 안정 슬롯별로 latch하고 양쪽이면 완전 종료 상태로 고정한다. 연결 해제는 pass/bridge 비트를 부여하지 않는다.

- 작은 서버 스냅샷 헤더에 match ID·epoch·layout version·lifecycle·스냅샷 revision·server time 기준을 둔다. 위험/붕괴 타일과 이미 진행 중인 화살을 담은 복구 스냅샷과 정상 운용의 변경분을 구분한다. 200개 배열을 서버에 두고 8bit 타일 ID, 비트셋, 종류, 활성 revision, 서버 시간 기준 오프셋과 발사/충격/칼날 파라미터를 배치로 동기화하는 후보를 우선 검증한다. 클라이언트는 오프셋을 절대 서버 시각으로 복원한다. 동기화를 시도할 수 없는 layout/epoch 또는 순번 간극에는 스냅샷 재동기화 정책을 적용한다.
- 매 tick 배열 전체를 전송하거나 타일별 NetworkObject를 만들지 않는다. 신뢰성을 요구하는 전이와 Collider/스냅샷은 ordering 기준을 유지하고, 클라이언트가 계산하는 표현용 시간은 지속 전송을 피한다. 현재 NGO 전이와 유사하게 서버 시각의 현재 단계를 표시한다. 적용 지연을 계측하고, 최초 경고 손실을 줄이려는 lookahead는 승인 전조 시간을 바꾸지 않도록 타일 위험 점유와 발동 약속을 별개로 기록한다. 화살은 서버 발사 원점·초기 방향·시각을 사용해 피어에서 경로를 표현하고 충돌 승인으로 교정한다. 현행 큐·payload/relay 제약에서 스냅샷을 실측해 필요 시 분할한다.
- 재입장 슬롯은 기존 방에서 새 NGO client ID와 새 PlayerObject를 받을 수 있다. 서버의 회랑 일정·pass/bridge·해금 상태를 유지하고 현재 활성 phase, 바닥 Collider, 진행 중 화살을 복원한다. 슬롯 복구와 owner 제어 전에 layout 첫 스냅샷과 수신 기준을 시드한다. 현재 안전 구역의 스폰이 기존 체크포인트 복구에 해당하면 명시적인 구역 진입 초기화 경로를 한 번 적용한다. 재입장 중 경고 SFX는 이미 지난 사건을 전부 재생하지 않는다.
- 같은 방 재경기는 새 `V3Gameplay` Single 및 월드 Additive 인스턴스, 새 match identity, 새 seed, 새 타일·풀·피해·pass 상태로 시작한다. 이전 ID·epoch·life의 요청, 시각 callback, 투사체·복원, 음향을 버린다. Host 정상 종료, Client 이탈 후 재입장, Ready/Start, 방 교체와 같은 Relay 연결의 재경기 계약을 그대로 사용한다. [Multiplayer](Multiplayer.md)

## 카메라, 하수도와 오디오

[ThirdPersonCamera](../../Assets/_Project/Scripts/Camera/ThirdPersonCamera.cs), [GameplayInput](../../Assets/Game/Gameplay/Runtime/GameplayInput.cs), [GameplayCharacter.FirstPerson](../../Assets/Game/Gameplay/Runtime/GameplayCharacter.FirstPerson.cs)의 기존 V, 시야·감도·시점 전환 가드, 잡힐 때 3인칭, 조작 방향, owner body, 한 카메라 및 Listener를 유지한다. 구역에 들어와도 V 토글을 잠그지 않는다. 3인칭 sphere cast가 기둥 사이·아치·좁은 수로의 벽을 따라 빠르게 교정되는지, 아치 아래서 시점 전환·잡힘·풀림을 확인한다. 1인칭 극단 FOV와 바닥 카메라 각에서 고개를 들 필요 없이 보는 낙하 그림자·발사 벽 방향·붕괴 가장자리, 자기 몸·도구 가림을 확인한다. 기존 HUD, 조작법과 지도 모달, 흔들림·연출 강도 극단을 양쪽 시점에서 검증한다. 함정 승인 피격에서 기존 shake hook을 재사용할 때 PvP shake와 중복 경합을 확인하고, 0%에서는 전조/붉은 표면·실제 공격 형상을 계속 표시한다. [카메라 검증](../Playtest/ValidationSummary.md#v3-camera-01)

[AudioService](../../Assets/Game/Audio/Runtime/AudioService.cs), [CourseAudio](../../Assets/Game/Audio/Runtime/CourseAudio.cs), [TimedTrapAudio](../../Assets/Game/Audio/Runtime/TimedTrapAudio.cs)와 [AudioArchitecture](AudioArchitecture.md)의 여섯 버스 설정을 사용한다. 상태 동기화를 보는 피어별 공간 경고·발동음으로 네트워크 중복 방송을 피하고, 피격 등 서버 승인 이벤트의 기존 cue와 분리한다. 현재 일회성 풀은 16개이며 비어 있는 채널을 먼저 쓰고 중요도가 낮은 voice를 교체한다. 회랑 밀도에서도 가까운·임박한 경고를 재생 우선순위에 맞춰 선별하고 승인 피격과 주요 게임 알림 우선순위를 유지한다. 수신 시간·거리·중복 cue cooldown 및 타일 그룹 경쟁으로 버려진 건수를 Development에서 센다.

CourseAudio의 지속음 9개는 음악·bed 전환 쌍 4개와 water/rain/lava/flame/charge 5개다. 하수도는 위치/업데이트 컨텍스트에 따라 기존 Ambience bed 또는 기존 공간 loop 슬롯을 바꿔 물·드립·잔향을 재생하는 후보를 우선한다. 단일 Listener를 사용하고 양쪽 피어가 서로 다른 경로를 탈 때 로컬 구역별 믹싱을 확인한다. 지속음은 공용 슬롯과 구역별 잔향 표현으로 관리한다. 흐름·자연광·횃불은 보행 구역과 물 경계를 읽게 돕고 방향·거리 판단을 가리지 않아야 한다.

## 성능과 검증 설계

기존 [V3-PERF-01](../Playtest/ValidationSummary.md#v3-perf-01--월드와-전체-지도-렌더링)의 Host GPU 중앙값 33.47→22.08ms(지도 닫힘), 32.95→4.26ms(열림), [V3-PERF-02](../Playtest/ValidationSummary.md#v3-perf-02--cpu-gc-오디오와-자원-수명)의 시작 할당 8.00MB 절감과 대기실/결과 256/164 B/frame 절감은 각 기존 표본이다. [V3-NET-BASELINE](../Playtest/ValidationSummary.md#v3-net-baseline--network-traffic-and-resilience) 정상 A 이동에서 Host UTP Tx/Rx 9,115/6,555 B/s, Client 6,525/9,160 B/s였다. 이 수치를 회랑 측정값이나 경성 예산으로 사용하지 않는다.

| 영역 | 저작/코드 선택과 기록 |
| --- | --- |
| 정적·동적 렌더링 | 내장 테스트에서 빈 회랑, 200개 지원 타일, 구조물·지붕·구덩이, 평균·피크 활성의 Renderer·Collider·배치·SetPass·삼각형 및 CPU/GPU frame time을 분리한다. 벽·기둥 정적 배칭, 타일 공유 메시·소수 재질부터 검토한다. 바닥 메시를 결합하더라도 개별 제거·표현·Collider를 지원한다. VFX 크기, 오버드로, 오염수 투명도, shadow/light, 프레임 상한과 지도 상태를 같이 기록한다. |
| 스케줄러·물리 | 단일 업데이트로 due 후보와 두 슬롯 주변의 실제 위험 영역만 검사한다. 화살·파편·파티클 풀은 피크 기준으로 검증하고 200개 Update/Animator 없이 구현한다. tick별 스케줄 CPU, 듀 후보, sweep·낙하·Collider 변경 수, active/peak 화살, 리빌드/충돌 CPU와 steady/state-change GC를 프로파일한다. 동시에 여러 붕괴를 정지·복원할 때 프레임 스파이크를 확인한다. |
| 전송·앱 수명 | 대기/정상/피크, 재입장 스냅샷과 재경기 별로 적용 지연 P50/P95/P99, 타일 변경 수, NGO messages/bytes, UTP B/s·retransmit, fragmentation과 메모리·할당을 기록한다. 정지/종료 후 서버·피어 풀과 pending 효과가 정리되는지 비교한다. |
| 음향·D3D11 | 두 Windows Player의 GPU·CPU·GC를 피어별로 실제 계측한다. 연출 0%와 기본 설정, 양 시점, 시선 밀집/분리, 복로 상위 활성·하수도, 16+9 음원 사용과 우선 경고 누락을 비교한다. 같은 PC 경쟁 부하와 개별 PC 체감은 환경을 구분한다. |

| 작업 | 집중 검증 및 완료 조건 |
| --- | --- |
| V3-TRAP-02 | L0/L1 실제 저장 및 생성 입력, 10×20/5m, 50×106/15m와 두 안전 구역·8~10m 깊이, 30~40 구조물과 모든 타일 유효 통로. 캡슐 sweep과 재현 가능한 world bounds로 지하·왕로 보존, 성문/강 연결, 분기·합류, 입구 respawn 지원 검증. |
| V3-TRAP-03 | L1/L2 각 전조/활성, 타일 판정과 표시, 가시/칼날 점프와 칼날 간 간격·각속도·반경. 화살 위치·0.25초 간격·20m/s·충돌·수명, 낙하 타임라인, 붕괴/복원과 충격 8방향 거리·반복 간격·장애물 정지. 피격 승인과 표시를 isolated host와 owner 피어에서 비교. |
| V3-TRAP-04 | L1~L3 seed 반복에서 구간별 장기 평균·순간 peak·종류 선택 통계·독립 주기·보류 지연과 안전 유지 실패. 두 피어에서 revision과 서버 시각, 왕로 비활성, 최초 문 통과, 빈 구역 활성, 양쪽 탈출·정지, 재진입·갱신, 다리 도달/완전 종료, 재입장·재경기 및 이전 이벤트 제거. 완전 종료 전 중간 재입장과 이탈을 포함. |
| V3-TRAP-05 | L2~L4 1/2/3회, 현재/최대 스태미나 경계와 달리기·점프, 감속/피격 만료 별개, 같은 발동 반복, 0.35초 일반 무적·충격 예외·붕괴 즉사. 복로 안전 구역 화살과 진입 edge, 캡슐-바닥 복원, 보호 중 드롭·동일 프레임 세 번째 타격·붕괴 보석 복구. 양쪽 PvP, 지하 현행 피해·사망·체크포인트 회귀. |
| V3-TRAP-06 | L1~L4 정답·오답·Clear·기억/해금 공유, 회랑 전체 우회/중간 이동 없음. 입구/출구·강 지원, 마른/젖은 걷기·달리기·점프와 환경음, PvP 드롭 및 카메라 아치, 실제 선택 경로 거리·시간. |
| V3-TRAP-07 | L3/L4 D3D11 Relay 두 피어에서 양 시점·7종·밀도·안전·오디오/0%·성능·전송량 및 재입장/재경기 재검증. 구역 시작/종료, 양 경로와 기존 강·지하·다리 연결 집중 확인. 최신 정상 Player 집중 검증 후 공식 캡처. |

[Playtest Guide](../Playtest/PlaytestGuide.md#scoped-validation)의 범위 분류를 따른다. 기존 [Run-Relay.ps1](../../Tools/Playtest/Run-Relay.ps1)의 `castleUnderground`, `castleKeypad`, `castleReconnect`, `cavernHazards`, `cameraControls`, `settings`, `contestRegions`, `rematch`를 직접 회귀에 사용한다. 현행 [CastleRelayReplay](../../Assets/Game/Gameplay/Testing/CastleRelayReplay.cs)는 구 복로 경로를 가정하므로 전환 전 분리된 신규 집중 시나리오와 레이아웃 readiness를 추가한다. 새 Case명은 도구의 ValidateSet에 들어간 뒤에만 실행 기록으로 남긴다. 체크인된 네트워크 프로브와 [NetworkBaseline 요약 도구](../../Tools/Playtest/Summarize-NetworkBaseline.py)로 base와 비교한다. 결과에는 소스·build hash·설정·seed·시나리오·피어·관측 길이·Dev/Normal 범위·측정 한계를 포함한다. L5, 전체 경기, 전체 E2E Relay는 사용자 승인 후 V3-INTEGRATION에서만 실행한다.

## 구현 전환과 남은 결정

- V3-TRAP-02는 레벨 데이터/생성물과 지원 검증부터 작업한다. 확장에 연결되는 실제 플레이 경로는 격리돼 있거나 기존 모드에서 폐쇄된 상태로 둔다. 보존하는 원본과 현재 월드 경로가 fresh clone에서 계속 작동하는지 먼저 확인한다.
- 03~05의 신규 trap·서버·피해 바인딩과 06 하수도는 개발 전용 조건/격리 단계가 후보이며 기본 게임에서는 기존 Castle Return이 유일한 활성 경로다. 입구·기존 회랑·현재 하수도·부활 소유권이 서로 다른 경로에 동시에 열리지 않게 한다. 06의 모델 제작은 선행 공간을 확인한 뒤 진행할 수 있고 실제 전환은 04/05와 연결한다.
- 07에서 왕로/신규 복로/문양 우회/복구/수명 게이트를 한 소스에서 검증한 뒤 출시 씬 바인딩을 한 번에 전환한다. 검증 중 실패하면 기존 바인딩 유지 상태에서 수정할 수 있게 하고, 구현 전환이 완료되기 전 중간 커밋에서 기존 경로를 제거하지 않는다.
- 실측 필요 항목은 회랑 지지와 연결 clearance, 내부 벽 앵커/칼날 간섭, 붕괴 복원과 이동 지연, 습윤 속도 합성, 충격 중 PvP 잡기, 스냅샷 크기/밀도 허용 오차, 음향 가독성, 팀 원본 출시 권리다. 승인 변경이 필요해지는 지점은 공간 또는 계약의 양립 불가가 실측으로 확인됐을 때다. 현재 본체 후보와 제안 방식은 승인된 규칙을 그대로 사용한다.

## 조사 재현과 산출물

저장 YAML Transform, BoxCollider, 생성 MeshCollider의 로컬 AABB와 GUID를 Python으로 읽었다. `python Docs/Development/TrapCorridorRenewal/V1/Planning/spatial-audit.py` 결과와 원본 보존 SHA-256, 출처·검증 기록은 선택적 로컬 증거이며 해당 디렉터리는 Git에서 무시한다. 저장 Collider 분석은 정점별 삼각형 충돌·런타임 배치·렌더·물리 플레이 검증과 별개의 L0 근거다. 승인 치수와 경로 선택을 재현하는 데 필요한 월드 수치는 공유 문서 위 표에 있다. V3-TRAP-01은 L0 수치·링크·소스/산출물 보존 검증으로 마무리한다.

## V3-TRAP-04 server scheduling and synchronization

[CorridorTrapController](../../Assets/Game/Gameplay/Runtime/CorridorTrapController.cs) belongs to the current `GameStateManager.MatchIdentity`. It samples approved peer capsules and advances the existing mechanics on the NGO server tick at 30 Hz. Each match has a seed. Epoch and stable tile ID derive the independent streams. Schedule hashes are reproducible with the same seed, clock sequence, support and safety inputs.

- [CorridorTrapScheduler](../../Assets/Game/Gameplay/Runtime/CorridorTrapScheduler.cs) admits tiles when their approved rest and independent due times have elapsed. It forecasts warning-or-active occupancy at the next warning start, then corrects the budget using time-weighted occupancy error. The zone targets are 20/25/35/40%. The budget ramps up over 2.5 seconds. It chooses a kind once per admission using the approved weights, including the 15% arrow weight on the 40 real wall tiles.
- [CorridorTrapSafety](../../Assets/Game/Gameplay/Runtime/CorridorTrapSafety.cs) searches each capsule's 3x3 neighborhood on the saved floor. It uses tile centers and alternate points from saved walkable areas, capsule sweeps, support and predicted arrival at the server's approved walk or sprint speed. It favors admissions that leave a reachable supported tile safe for 2.5 seconds after arrival. Density and long waits can take priority. The search samples walkable paths and reports failures with their duration. Jump paths and routes beyond the sampled points are outside this search.
- [Corridor wire state](../../Assets/Game/Gameplay/Runtime/CorridorTrapController.Network.cs) batches changes in reliable ordered NGO named messages. Each schedule is 19 bytes for tile ID, kind, activation revision, warning server time and presentation seed. Both peers derive active start and end from the approved definitions. The server sends schedules 0.5 seconds ahead of the warning boundary. This lead covers transmission before the approved warning begins. The client estimates the current time from NGO local time minus its input buffer, allows up to 350 ms of correction over NGO's buffered server estimate, and clamps the display clock forward. It skips finished warnings and expired schedules.
- The previously implemented projectile sweep approves the endpoint. The wire state carries origin, direction, shot time, expiry and approved termination position and reason. Flight remains independent of the launcher phase. Collapse support and renderer changes are tied to server support edges and their activation token. An outstanding hole survives cancellation until the server can safely restore the floor.
- [Corridor lifecycle](../../Assets/Game/Gameplay/Runtime/CorridorTrapLifecycle.cs) begins with the approved first gem pickup and the actual Return-direction Castle basement door crossing. Both approved slots need entry, endpoint and merge progress to pause. Hall reentry takes precedence over a same-tick pause and opens a new epoch after a pause. Both existing Return bridge checkpoint approvals take precedence over reentry and permanently stop the corridor. Disconnect cancels a partial route. The future sewer submits its server boundaries through the isolated interface.
- The rejoin snapshot includes the current match/epoch, batch, lifecycle, completed route and bridge bits, server time, live schedules, open supports and flying arrows. At a sequence gap the client requests a new snapshot. Local movement around the corridor waits until support is initialized. Same-room rematch uses the existing scene reconstruction to create fresh state.
- Production commissioning requires an assigned palette and open commissioning seals. The saved scene keeps the seals closed and the normal Castle Return as its playable route. The Development fixture opts in separately. V3-TRAP-05 can consume `Detected` with the activation identity, slot and life, and supply `SafetySpeedScale`. Injury, stamina, gem drop and production fall recovery remain V3-TRAP-05 work.

[Focused validation and limits](../Playtest/ValidationSummary.md#v3-trap-04)

## V3-TRAP-05 쓰리 아웃과 경쟁

`CorridorTrapController`는 물리에서 생성한 사건을 접촉 시각, 타일, 슬롯, 투사체 순으로 받아 현재 경기, 발동, 승인 슬롯과 PlayerObject 및 생명을 검증한다. 물리 디스패치의 일련번호는 같은 사건의 재처리를 막는다. 가시·화염·화살·낙하·칼날만 일반 기록을 증가시킨다. 각 유효 피격의 기준은 승인 tick의 NGO 서버 시각이다. 기한과 같은 시각에는 기존 기한이 먼저 끝난다. 같은 tick의 후속 일반 접촉은 앞서 설정한 0.35초 무적을 확인한다. 동일 발동의 이후 물리 접촉은 이 기한 뒤 다시 승인할 수 있다.

| 함정 | 감속 종료 | 피격 초기화 |
| --- | ---: | ---: |
| 가시 | 2초 | 5초 |
| 화염 | 4초 | 10초 |
| 화살 | 3초 | 8초 |
| 낙하 | 5초 | 15초 |
| 회전 칼날 | 3초 | 10초 |

첫 피격은 걷기·달리기에 0.85를 곱하고 현재 스태미나의 절반을 소비한다. 두 번째는 0.70을 곱하고 최대 스태미나의 30%를 0까지 차감하며, 해당 함정 기준으로 두 기한을 갱신한다. 감속이 끝나도 기록은 초기화 기한까지 남는다. 스태미나 소비와 회복은 기존 서버 풀에서 실행된다. 해당 프레임의 기존 FixedUpdate 소비·회복 뒤 NGO PreUpdate에서 이 풀의 현재값을 차감한다. 차감 이후 다음 회복 검사는 기존 소비 대기 시각을 따른다. 차감으로 소진되면 기존 회복 대기를 시작하고 달리기와 잡기 유지를 정리한다. 기존 조건을 만족하면 감속 중에도 점프와 달리기를 승인한다. 안전 후보는 동일한 감속 배율과 서버 달리기 임대를 사용한다. 회랑 속도 배율은 지면 이동 계수에 곱해지고 별도 제어 모션의 힘을 바꾸지 않는다.

입구·출구 안전 구역 진입과 회랑 이탈에서 한 번씩 상태를 초기화한다. 이동 표본 동안 발생한 화살 또는 칼날 접촉은 보간한 접촉 시점의 영역을 먼저 확인하고 마지막 위치 표본으로 영역을 갱신한다. 안전 구역 안에 머무는 동안 화살 피해와 PvP가 가능하다. 충격은 기존 반복 간격과 owner 캡슐 이동을 사용한다. 충격과 PvP는 일반 기록을 변경하지 않는다. 붕괴의 열린 지지가 확인되면 일반 기록 및 일반 무적에 관계없이 추락을 처리한다. 정지 전에 열린 바닥은 채워질 때까지 유효한 추락과 점유를 검사한다.

유효 일반 피해는 서버 보석 소유자를 확인하고 획득 보호 중에도 기존 단일 소유권을 해제한다. 바닥판, 안전 구역 지원면, 보석 공간을 확인하고 홀의 저장된 통행 가능 영역에서 가장 가까운 지원 후보를 고른다. 거리가 같으면 저장된 타일과 영역 순서를 사용한다. 입구 앵커는 마지막 후보이며 구덩이 바닥과 복원 대기 타일은 제외한다. 이미 놓인 보석은 승인된 지지 변경으로 현재 면이 무효가 된 경우 다시 배치한다.

세 번째 피격이나 붕괴에서는 보석의 드롭 및 revision을 먼저 확정하고 기존 교전 정리, 스태미나 복원, 부활 보호와 owner 배치 경로를 실행한다. 회랑 사망에는 기존 지역 보석 이동을 적용하지 않는다. 저장된 두 입구 앵커의 Y=58에 기존 복구 여유 0.12m를 적용한다. 붕괴 지지는 서버에서 실제로 점유가 끝난 뒤 기존 지원 승인 메시지로 복원한다. 서버는 원격 owner의 입구 텔레포트가 도착할 때까지 그 PlayerObject를 새 피해 대상으로 승인하지 않는다.

서버가 쓰는 PlayerObject 변수는 경기·epoch·생명·revision과 영역·피격 수·마지막 함정·세 기한을 전달한다. 복제 시각을 기준으로 만료를 판단한다. 같은 경기에서 회랑 체크포인트 구간의 슬롯이 재입장하면 해당 입구 포즈를 사용하며 새 PlayerObject의 기록은 0부터 시작한다. 지원과 일정은 별도 회랑 스냅샷에서 이어진다. 새 경기에서는 새 경기 및 PlayerObject와 함께 초기화한다. 송신, 경고와 지지 지연은 [집중 검증](../Playtest/ValidationSummary.md#v3-trap-05)을 참조한다. 하수도 경계는 V3-TRAP-06에서, 생산 경로 전환 및 표현·네트워크 최종 검토는 V3-TRAP-07에서 진행한다.
## V3-TRAP-06 격리 하수도

[SewerGeneratorV3](../../Assets/Game/Level/Editor/SewerGeneratorV3.cs)는 저장 씬에 독립 루트를 생성하고 회랑 저장 앵커에서 양 끝 위치를 읽는다. 내부는 월드 X=211~218, Z=2246~2352, 진행 방향 −Z다. 건조로는 Y=58의 양쪽 1.5m, 중앙 4m 수로의 물리 바닥은 Y=57.74, 수면은 Y=57.95다. 0.21m 수심과 0.26m 보행 턱을 구분한다. 양 끝 2m는 건조 문턱이다. 벽은 Y=60.85에서 시작하는 석조 곡면 천장과 만나며 중앙 천장 높이는 4.5m다. 반복 리브 안쪽 정점 높이는 4.4m다. 수면은 단일 불투명 애니메이션 메시로, 하부 바닥 Collider가 캐릭터와 보석을 지지한다. 양 끝의 철제 문 Collider는 개방 전 양방향 진입을 막는다.

기존 북쪽 갤러리의 분기 (176,58,2363)와 남쪽 갤러리의 합류 (176,58,2240)를 공동으로 사용한다. 경계는 두 문 안쪽 0.65m에 배치한다. 서버가 승인된 소유자의 연속 위치로 진입, 종점, 합류를 순서대로 확인한다. 기존 회랑과 하수도의 중심선 분기–합류 거리 기준은 123m와 200m다. 각각 갤러리와 내부 직선 축을 더한 값이며 실제 플레이 시간은 이동 경로, 입력 및 함정에 따라 달라진다. 현재 개발 접근은 기존 성채 소켓을 격리하고 갤러리 양 끝의 하수도 마개만 일시적으로 해제한다. 생산 연결과 기존 경로 교체는 TRAP-07의 작업이다.

팀 저장소의 UndergroundStone, StairMasonry, CastleFloor, WroughtIronGrille, BatteredPlinth 및 SconceEmber를 재사용한다. WetMasonry와 MossPatina는 UndergroundStone 파생 재질이다. SewerWater는 기존 MedievalFlowURP의 두 색상과 불투명 패스 구조를 사용하고, 하수도 전용 셰이더에서 월드 좌표 파문, 사선 반사와 가장자리 어두운 띠를 계산한다. 공유 원본 재질과 모델은 그대로 사용한다. 신규 외부 에셋은 없다. 드립 음원과 배포 고지는 [오디오 아키텍처](AudioArchitecture.md)를 참조한다.

TRAP-07에서 지하문·안뜰의 저장 소켓을 생산 경로에 연결하고 새 회랑 팔레트와 체크포인트를 승인한다. 기존 복로 시작·종료 바인딩과 새 공통 분기·합류는 이 전환에서 함께 검사한다. 두 경로의 실제 선택, 활성 함정 회피 시간, 플레이어별 D3D11 프레임 성능과 표현을 비교한다. 전체 월드, 경기 및 E2E Relay는 최종 통합 범위다. [집중 검증 결과와 제한](../Playtest/ValidationSummary.md#v3-trap-06)

## V3-TRAP-07 생산 바인딩 후보

일반 Gameplay 씬이 함정 팔레트를 참조하고 저장 레벨이 성채 연결 마개 세 개를 참조한다. 첫 보석으로 복로 전환을 마친 뒤 동쪽 진입 소켓과 남쪽 안뜰 소켓을 연다. 성채 안쪽의 기존 복로 직진은 동쪽 분기 이후 닫힌다. 기존 함정 다섯 개와 상층 하수도, 기존 복로 체크포인트는 생산 바인딩에서 생성하지 않는다. 기존 왕로 지하문 체크포인트와 문양 기록은 같은 CastleGameplay가 관리한다.

성채 외부 또는 내부를 다시 생성하면 저작 도구가 새 Collider를 저장 회랑에 재바인딩한다. 소켓 세 개와 양쪽 레벨이 일반 Gameplay 씬의 필수 입력이다.

### V3-TRAP-FOLLOWUP 동쪽 공터 경계

keep 동벽 소켓은 X=94, 동쪽 갤러리 측벽의 시작은 X=130이고 두 위치 사이의 성채 기단 보행면은 Y=58이다. 양쪽 벽을 Z=2360과 Z=2366에 두고 X=94~130.5, Y=57~63으로 연결한다. 벽은 keep 문설주와 갤러리 벽에 각각 겹친다. 기존 keep 석조 재질과 같은 크기의 BoxCollider를 사용하므로 플레이어 캡슐과 시점 충돌이 같은 표면을 따른다. 바닥은 성채 기단을 계속 사용한다.

`TrapCorridorPortalAuthoringV3.AddSockets`가 keep 내부 생성물의 `PermanentStructure` 아래에 이 경계를 저작한다. keep을 다시 만들 때 벽도 생성되며 회랑만 다시 만들 때는 갤러리 시작점을 공유해 같은 위치에서 연결한다. 세 소켓의 개방 조건은 첫 보석 승인 이후의 기존 Return 상태를 따른다.

서버가 실제 지하문 통과와 분기 접근을 확인한 슬롯에 회랑 입구 체크포인트를 승인한다. 두 부활 포즈는 저장된 Slot 0과 Slot 1 앵커에서 읽는다. 하수도로 갈 때도 같은 승인 지점을 지난다. 문양 패널은 CastleGameplay의 기존 정답과 슬롯별 진행을 사용하고 공유 승인으로 양끝 철문을 연다.

후보는 승인된 전조 시작보다 1.5초 앞서 일정을 전송하며 안전 탐색은 미래 예약을 포함한다. Client는 현재 epoch와 revision의 서버 일정에서 붕괴 지원면 제거 시점을 파생한다. 서버 지원면 복원 승인 및 스냅샷이 바닥 복귀를 결정한다. 기존 격리 시험은 Development 전용 진입에서 별도로 유지한다.

## V3-TRAP-LIFECYCLE-01

During direct application shutdown, NGO and scene cleanup can destroy the native trap view before the Bootstrap's `OnDisable` disposes its managed controller. The observed exception came from reading `Root.gameObject` in a retained view after its Transform had been destroyed.

Bootstrap clears the active controller reference first. The controller gates render and packet callbacks, unregisters its tick and message handlers, and unsubscribes mechanics events before mechanical cleanup. Same-match snapshots and epoch changes can still replace replica mechanics while reusing the live Presentation.

Presentation tracks each rented trap view and arrow, accepts a return once, avoids accessing destroyed Unity objects, and clears pool and impact ownership on repeated-safe disposal. A closed Presentation cannot create new views. Mechanics still restores surviving floor support and keeps its existing server damage, projectile sweep, gem and match/epoch rules. [Focused validation](../Playtest/ValidationSummary.md#v3-trap-lifecycle-01)
