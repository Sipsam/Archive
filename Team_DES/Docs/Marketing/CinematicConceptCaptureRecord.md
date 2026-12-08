# V3-TRAILER-CINEMATIC-02 · 18초 콘셉트 촬영 기록

비공개 검토본은 `Marketing/Output/TwinEdge-Cinematic-Concept-18s-1080p.mp4`이다. 기준 소스는 `d2843b6f66c100ec7e5e920d3c5ff45ead61c597`이다. 기술 검증을 마쳤으며 창작 승인은 사용자 시청 후 결정한다.

| 컷 | 채택한 화면 | 선택 근거와 한계 |
| --- | --- | --- |
| P01 | Peak_11 방향 대각선 크레인 2, 44°. 저장 환경광과 안개 | 가까운 암반이 아래로 빠지며 골과 봉우리가 순서대로 열린다. 0은 첫 화면을 암벽이 거의 가렸고, 1은 앞뒤 거리 변화가 작았다. 먼 능선의 단순한 원본 실루엣은 남는다. |
| P02 | Peak_08 지지면, 40° 측후방. 두 생산 리그의 Idle 위상차 0.23초, 망토 A=0/B=3, 약한 따뜻한 후방광 | 입구 후보의 비탈을 벗어나 두 망토와 봉우리가 한 프레임에 놓인다. 후방 정면보다 옆모습과 키 차이가 읽힌다. 저장 재질과 낮은 접촉 그림자 때문에 발이 가볍게 보인다. |
| P03 | 착지 피어 B의 48° 사선 중점 추적. 수평 29m, 높이 12m, 측면 축에서 24°. 실제 900p 화면에서 1280×720 영역을 잡아 1080p로 확대 | 와이드에서는 돌출 지지면에 캐릭터가 작았다. 첫 측면 추적은 첫 착지와 호스트 접촉음의 사건이 달랐다. 선택 테이크는 두 끝과 골을 잇는 대각선이 선명하다. 컷은 상승 후 하강과 접촉에 집중하며 미세한 손동작 판독은 제한적이다. |
| P04 | JointSealLanding, 보석 중심 (64, 7.45, 2197), A/B 지지 높이 6m. 실제 제단과 보석, 34°의 16° 호 이동, 아이보리 측면광 | 보석의 푸른 면을 두 인물이 둘러싼다. 배경 예약 블록을 런타임의 가시 상태에 맞췄다. 반대편 근접 구도는 보석이 어둡고 Gaussian 시험은 캐릭터 윤곽의 선명도가 낮았다. DOF와 Bloom을 끈 컷을 채택했다. |
| P05 | 승인 SH22_MAIN [171,249). 원본 f177 → 마스터 f318 | 제단 중앙에서 A에게 소유가 넘어간 뒤 복로 배너가 나타난다. P04에서 A/B의 화면 순서와 보석 색을 맞췄다. POV 전환에서 원본 표지의 크기 변화가 보인다. |
| P06 | 별도 승인 SH28_MAIN [263,323). 원본 f292 → 마스터 f419 | tile 64, epoch 1, revision 11, gem revision 2의 충격. 붉은 경계, 파란 링, 넉백 뒤 A의 소유가 보인다. |
| P07 | 실제 P01 끝 위치 (-46, 173.5, -135). 차콜 능선, 아이보리 Noto Sans KR, 금색 선 | f450부터 글자를 드러내고 f458부터 f539까지 정착한다. |

## 독립 관찰 증거

동일 PC에서 두 실제 참가자가 secure Relay로 산악 시작점부터 기존 이동·결합·회전 입력을 실행했다. 기존 리허설은 두 끝이 도달 가능한 시점과 첫 교대 직전 녹화 신호를 기다린다. 선택한 B 창에서 Untagged Base Camera가 실제 끝점 중점을 추적하는 동안 생산 카메라가 입력 기준과 AudioListener를 유지했다. `observer.tsv`에는 두 카메라의 서로 다른 회전이 기록됐다. 종료 로그에서 원래 카메라 타깃 복원과 Overlay Canvas 한 개 복구를 확인했다. 첫 리허설은 창 가림으로 기각하고 이후 촬영 창 위치를 조정했다.

선택 구간은 `concept-oblique-01`의 [103,193), 실제 착지는 원본 f174 / 마스터 f221이다. A 지지점 (7.01, 132.12, -182.04)에서 B가 (-2.56, 139.15, -152.32)에 도달했다. 서버와 착지 피어의 Peak_02 승인, revision 3 Landed와 이후 교대 revision 4를 확인했다. 실제 B의 PoleContact와 Landed는 Unity f5018에 함께 관측됐다. WASAPI 템플릿 상관 0.9238, 관측 후 장치 지연 140.363ms, 영상 기준 정렬 보정 +6029 samples다. 원본 WAV [197225,341302)를 사용했다. 최종 90f에는 긴 간격·인접 중복·검은 프레임이 없다. 전체 핸들의 정지 구간은 녹화 대기와 별도로 검토했다. P03은 실제 운동을 원본 프레임 순서대로 편집했다.

## 편집, 검증 및 재현

- `MountainWind`는 f0부터 도입을 열고 `SunsetWalk`는 f81에 진입해 실제 막대 접촉 전에 낮아진다. P04에는 `Cavern` 환경음을 쓴다. [300,390)은 음악 휴지다. P05의 실제 획득음은 한 번, f318의 영상 샘플 508800에서 +442 samples다. `DeterminedPursuit`는 f390에 시작해 타이틀 끝에서 감쇠한다. 두 승인 소스의 영상·PCM SHA와 PTS는 manifest에 기록했다.
- 전체 디코드에서 1920×1080 H.264 yuv420p BT.709 limited, 모든 PTS가 n/30인 540f, 18.000초, AAC 48kHz stereo 864000 samples/channel을 확인했다. AAC 디코드 −16.1 LUFS-I, −1.4 dBTP, 검은 프레임 0. P03/P05/P06 사건 주변 필드 PCM과 최종 AAC의 상관 피크 지연은 각각 0 samples였다. 보석, 충격 및 한글 제목을 디코드 프레임으로 재확인했다. 음향 평가는 파형과 레벨에 근거하며 사람 청취는 사용자 검토에 남아 있다.
- 최종 SHA-256은 `3e3b14f87df9bfa5cb27a4de7432c222d17418780e185b0e6e71e67e9d0fda36`이다. 선택한 영상·PCM은 로컬 `Marketing/Footage/P03/concept-oblique-01/`에 있다. 비교 자료와 master-validation.json은 `Marketing/Working/CinematicConcept/`, 원시 프리뷰·리허설·검사는 `Docs/Development/Trailer/V5/`에 있다. 미디어와 로컬 증거는 Git ignore 대상이다.
- 기존 Library에서 오프라인 capture entry를 실행한 뒤 프로젝트 루트에서 `python Tools/Marketing/Bind-CinematicConceptGameplay.py`, `python Tools/Marketing/Render-CinematicConcept.py --output <새 MP4 경로>`, `python Tools/Marketing/Validate-CinematicConcept.py <MP4 경로> Marketing/Working/CinematicConcept`를 사용한다. 오프라인 테이크 경로는 비어 있어야 한다. [카메라 구현과 실행](CinematicCaptureArchitecture.md)
- 실제 원격 기준점과 608개 보호 파일, 별도 사용자 파일 2개의 체크섬을 작업 전후 대조했다. 기존 일반·Developer 배포본, ZIP, 공식 스크린샷, Review/R1과 승인 원본을 보존했다. 전체 경기와 전체 월드 검증은 최종 통합 범위다. 후속 본편 제작과 외부 공개는 사용자 게이트에 남아 있다.
