# The Gem · STYLE D 엔진 비교

**V3-TRAILER-CINEMATIC-02-R2 · 내부 정지 프레임 · USER-LOOK-APPROVAL 대기**

두 여행자가 열린 봉인에 도착한 순간이다. 앞의 빨간 망토 배우가 먼저 손을 내밀고, 맞은편의 파란 망토 배우는 아직 서 있다. 같은 보석을 향해 서로 다른 결정을 내리는 간격이 D02를 고른 이유다. 게임의 보석 소유권이 바뀌는 실제 플레이는 기존 18초 콘셉트에 있다. 이번 컷은 오프라인 연출이다.

## 이미지 선택

프로젝트 루트의 `Marketing/Output/CinematicEngineComparison/`에서 확인한다. 아래 여섯 파일은 1920×1080이다.

| 파일 | 볼 부분 |
| --- | --- |
| Compare-Composition.jpg | D01은 결정의 면을 가장 크게 보여 주지만 빨간 배우가 거의 잘린다. D03은 어두운 천장 아래 두 배우의 전신이 읽히지만 금빛 받침이 결정보다 무겁다. D02는 손을 내미는 동작, 결정, 상대 얼굴을 한 번에 보여 준다. |
| Compare-Engines.jpg | 위쪽 세 컷이 D02 동일 구도다. 아래쪽 Unity Baseline과 A는 보존한 R1 원본이며 두 배우의 위치·자세와 카메라가 다르다. |
| Gem-Unity-D.png | 가까운 배우의 고개와 팔, 어두운 석조 바닥, 밝은 청록 결정이 선명하다. 받침의 노란 면과 하드한 그림자 경계가 기믹 화면의 인상을 일부 남긴다. |
| Gem-Blender-EEVEE.png | 따뜻한 가장자리광과 푸른 천장 결이 실내 깊이를 만든다. 금빛 받침 아래와 캐릭터 암부가 짙고, 근접 그림자 경계에 거친 입자가 남는다. |
| Gem-Blender-Cycles.png | 같은 빛에서 바닥과 금빛 받침의 반사광이 두 인물의 팔·헬멧을 연다. 그림자 전이가 부드럽다. 받침과 바닥까지 밝아져 결정과 시선을 나눈다. |
| Gem-BeautyRender.png | **제안하는 룩.** Cycles에서 빨간 배우의 등 너머로 보석과 상대 얼굴을 나란히 본다. 한쪽 망토와 헬멧에는 따뜻한 빛을, 반대편 얼굴에는 보석 쪽에서 들어오는 청색광을 놓았다. 돌 표면과 결정의 다각면을 유지했다. 상대의 망토는 몸 뒤에 일부 가려진다. |

정지 홍보 컷에는 Cycles Beauty를 추천한다. EEVEE는 같은 카메라의 블로킹과 비용 확인에 적합하다. 이 장면에서 Cycles의 이득은 간접광과 부드러운 접촉 그림자에 집중된다. 금색 받침의 넓은 실루엣과 판형 망토는 세 엔진에 공통인 생산 모델의 특성이다. 최종 룩과 렌더러의 선택권은 사용자에게 있다.

## 생산 자산과 좌표

| 대상 | 실제 연결과 이식 |
| --- | --- |
| 두 배우 | `V3NetworkPlayer.prefab`의 캐릭터 시각 계층은 `CharacterWithAnimation.prefab`을 참조한다. 그 안의 `CHAR_PLAYER_BASE_01`은 생산 FBX의 Body와 Generic 리그, 6개 신체 재질을 쓴다. 별도 `CHAR_PLAYER_BASE_01.prefab`에도 같은 FBX가 연결된다. Cape와 LeatherBelt는 프리팹이 뼈에 붙이는 실제 Cube 메시다. FBX만 열면 이 둘과 게임의 팔레트가 빠진다. 생산 함수가 망토에 적용한 슬롯 0·3의 property block 값을 추출했다. |
| 포즈 | 빨강은 FBX의 `CharacterArmature\|PickUp` 길이의 22%, 파랑은 컨트롤러의 `Idle.anim` 0.63초를 Unity에서 샘플링했다. Blender 동일 구도에는 스키닝 결과와 실제 망토·벨트 변환을 전달했다. 각 배우가 지지하는 JointSealLanding 윗면은 월드 Y=6m다. 정사영 부츠 마스크에 이어 실제 메시 최저점을 맞췄다. |
| 제단과 보석 | `V3Gameplay.unity`의 생산 배치와 `UndergroundGameplay.Layout.cs`의 맞춤 크기를 사용했다. 별도 제단과 ITEM_GEM_01 내부 받침은 같은 OBJ를 쓴다. 청색 결정은 GLB다. 독립 제단의 실제 경계는 약 1.242×1.040×1.242m, 결정은 0.149×0.319×0.105m다. 열린 상태에서 보이지 않는 MOV_GEM_SEAL_01은 생산 배치 (0,1.45,0), 맞춤 크기 (2,1.8,2), Cube와 MedievalMatte_45 참조만 조사했다. |
| 지하 공간 | LevelBlockoutV3 저장 씬에서 JointSealLanding, FacetedCavernWalls, CaveCeiling, BedrockAroundCavity와 카메라에 걸리는 고정 선반·스위치만 전달했다. 이동 발판, 상호작용 표기와 안내 문자는 촬영에서 뺐다. 무대 원점은 Unity (64,6,2197)m다. |
| 단위·렌즈 | Unity 원점 상대 좌표 (x,y,z)를 Blender (x,z,y)m로 옮겼다. 반사 변환에 맞춰 삼각형 순서를 바꾸고 법선은 역전치로 변환했다. Unity가 스킨을 베이크할 때 이미 반영한 스케일을 한 번만 적용했다. D02 카메라는 원점에서 (−0.56,1.94,−3.05)m, 목표 (+0.02,1.32,+0.10)m, 수직 FOV 43°, near/far 0.05/140m다. Blender 세로 센서에 같은 화각을 설정했다. Beauty만 렌즈·카메라와 B의 위치·방향을 바꿨다. |

각 렌더러의 메시 이름, 소스, 원래 transform/scale, 서브메시, UV·법선, 슬롯별 재질과 텍스처 경로는 로컬 `Marketing/Blender/Working/stage.json`에 있다. 장면·프리팹·모델·클립·재질·텍스처의 SHA-256은 공유 manifest와 로컬 `Docs/Development/Trailer/V7/sources.json`에 있다. 팀 캐릭터·월드와 표면 소스의 사용 범위는 내부 검토다. [입력 manifest](../../Tools/Marketing/Blender/GemStudy.json) · [권리 기록](TrailerRights.md)

## 조명, 표면과 색

Unity는 6000.3.27f1, Windows D3D11, URP PC 설정에서 세션 전용 spot key·fill·rim, 보석 점광원, 부드러운 그림자와 기존 SSAO를 사용했다. 안개는 끄고 Neutral 톤매핑과 Bloom 0.09를 비교했다. 보석광 off와 후처리 off 대조 PNG는 Working에 남겼다. Unity가 2048 shadow atlas에 추가광을 넣기 위해 일부 shadow map 해상도를 절반으로 줄였다.

Blender는 같은 방향에서 Area 광원을 사용하고 천장과 먼 선반을 별도로 비췄다. 실제 Base Color는 sRGB, AO와 Normal은 Non-Color, DX normal의 녹색 채널은 임포터 설정대로 뒤집었다. 원본 Tint, Metallic과 1−Smoothness를 Principled BSDF에 연결했다. 두 슬롯이 한 서브메시에 그려지는 받침은 마지막 생산 슬롯의 외관으로 재구성했다. Unity 월드 셰이더의 월드 투영을 면별 UV로 옮겼다. 경사진 암석의 삼축 혼합과 Unity 간접광 전용 AO는 근사다. 보석은 생산 결정에 제한적 청색 발광·면 반사를 더했다. Beauty에서는 결정 자체의 발광과 인물에 닿는 보조광을 조정했다. 두 엔진의 광도 단위와 광원 면적은 다르다.

Unity 출력은 Linear 프로젝트 → Neutral → sRGB render target → RGB24 PNG다. Blender 출력은 scene-linear → AgX → sRGB SDR PNG다. Standard 미리보기에서는 금색 윗면과 결정 하이라이트가 쉽게 포화됐다. AgX를 선택한 근거는 결정 면과 헬멧 반사를 함께 읽을 수 있다는 점이다. 영상 편집에서는 두 PNG를 sRGB로 해석하고 BT.709 primaries/transfer와 비디오 범위로 한 번 변환한다. 이번 작업은 무음 스틸이다.

Unity에서 보석광을 껐을 때 전체 픽셀의 8.43%, 후처리를 껐을 때 21.46%가 적어도 한 RGB 채널에서 2단계 넘게 변했다. Cycles 768×432 대조에서 점광원을 켜면 받침 ROI (350,192)–(417,240)의 평균 RGB가 각각 2.49, 5.22, 8.12단계 올랐다. 맞은편 얼굴 ROI의 청색은 평균 3.09단계 올랐다. 저장한 .blend를 다시 열어 21개 메시의 정점 위치와 두 몸체의 접지, 여섯 원본 2K·4K 텍스처 로드를 검증했다. Beauty 한 장은 FFmpeg zscale로 sRGB RGB → 제한 범위 BT.709 YUV420P 변환까지 확인했다.

## 이 PC에서 측정한 비용

Ryzen 7 4700U, AMD Radeon Graphics, 가시 물리 RAM 7.42GiB. 인테이크 당시 가용 RAM은 0.72GiB, D 드라이브 여유는 111.83GiB였다. Blender 실행 파일은 `C:/Program Files/Blender Foundation/Blender 4.5/blender.exe`다. EEVEE 미리보기에서 AMD OpenGL 드라이버 `atio6axx.dll`이 로드됐다. Cycles의 HIP·CUDA·OptiX·oneAPI 열거 결과에는 CPU만 있었다. 엔진은 순차 실행했다.

| 최종 1920×1080 | 한 장 렌더와 PNG 저장 | 프로세스 최대 상주 메모리 | 실행 조건 |
| --- | ---: | ---: | --- |
| Unity D02 | 0.45초 | 1.43GiB | 에디터 시작·씬 로드 제외. D3D11 Camera.Render, ReadPixels, PNG |
| EEVEE D02 | 11.21초 | 1.94GiB | 32 samples, 프로세스 시작부터 종료까지 12.54초 |
| Cycles D02 | 72.63초 | 1.82GiB | CPU 6 threads, 24 samples, denoise, 프로세스 전체 73.71초 |
| Cycles Beauty | 78.34초 | 1.84GiB | 같은 샘플수, 선택적 보석 반사광과 DOF, 프로세스 전체 79.50초 |

각 값은 해당 스틸 한 장의 관측치다. 최대 메모리는 Windows 프로세스 working set이며 시스템 전체·GPU 전용 메모리와 구분된다. D02 비용을 일정하다고 가정하면 30fps의 5–10초는 EEVEE 약 28–56분, Cycles 약 3.0–6.1시간이다. 110초 3,300프레임은 각각 약 10.3시간과 66.6시간이다. 애니메이션 조정·캐시·재시도·편집·다른 장면 복잡도는 제외했다. 이 PC에서는 Cycles를 짧은 핵심 컷에 쓸 근거가 있고, 전편 견적으로 확대하려면 승인 뒤 시간축 검증이 필요하다.

## 리그와 후속 제작

Blender 4.5.17 LTS CLI의 FBX importer로 원본 CharacterArmature의 32개 뼈(끝 뼈 포함)와 17개 액션을 열었다. Blender 4.5의 action slot을 지정해 Idle 1–101, PickUp 1–31 프레임을 각각 세 위상에서 평가했다. 원본 FBX 좌표에서 시작과 22% 사이 머리 이동은 Idle 0.046m, PickUp 0.296m였고 두 발 뼈 위치는 유지됐다. GLB 보석의 가져오기와 선택 메시 glTF 내보내기도 성공했다.

승인 후 5–10초 카메라·연기 테스트를 제작할 근거는 있다. 저장한 비교용 .blend에는 고정 포즈가 들어 있다. 후속 작업에는 직접 불러온 리그의 게임 스케일 정렬, 망토와 벨트의 뼈 부착, Idle→PickUp 전환과 프레임 간 접지·노이즈 검토가 필요하다. 움직임과 시간축 디노이즈 품질은 미검증이다.

## 검증과 보존

이후 R3에서 같은 동굴 무대와 실제 리그로 240프레임을 촬영했다. EEVEE 연속 렌더 측정과 같은 포즈·카메라의 Cycles 표본 6쌍은 [움직임 검토 기록](CinematicMotionPrototype.md)에 있다.

보호 대상 1,645개, 생산 입력 1,794개, 별도 R1 비교 자료 16개의 SHA-256을 대조했다. Player 둘과 ZIP, 공식 스크린샷, Review/R1/Clean, 승인 원본·PCM, 기존 18초·룩 자료와 생산 설정을 보존했다. 이전 MP4는 1920×1080, 30fps, 540프레임이다. 무대와 로컬 장비 영수증은 `Marketing/Blender/Working/`, 실행 로그·측정값·파일 검사는 `Docs/Development/Trailer/V7/`에 있다. 렌더·.blend·원시 자료는 Git ignore 대상이다. 게임 전체 통합과 Relay 검사는 이번 정지 촬영 범위 밖이다. 공식 스크린샷 갱신과 외부 공개는 보류했다. [재현 명령](CinematicCaptureArchitecture.md)
