# Twin Edge 최종 트레일러

**V3-TRAILER-05 · 로컬 납품 완료 · 제작 종료**

기준 커밋은 `787c9d74ee33ee4e4fc0d67b75578c8c7030faf5`다. 사용자는 96초 본편과 6초 Opening Hook R1·R2를 직접 비교했다. 두 여행자가 등장해 같은 목표를 향해 협동하고, 보석을 얻은 뒤 경쟁하는 이야기에는 기존의 차분한 도입부가 더 잘 어울린다고 판단했다. R1·R2는 제작과 기술 검증을 마친 비교본으로 남긴다.

## 납품 파일

촬영 PC의 `D:\MyGame\Marketing\Output\Final\`에 보관한다. 세 파일 모두 Git 무시 대상이다.

| 파일 | 바이트 | SHA-256 |
| --- | ---: | --- |
| [TwinEdge-Official-Trailer-1080p.mp4](../../Marketing/Output/Final/TwinEdge-Official-Trailer-1080p.mp4) | 74,200,166 | `a961dc47dd63cb189ebb57e243599ae5c21b25c9a71c132e2a108b8d636fd9c6` |
| [TwinEdge-Trailer-NoText-1080p.mp4](../../Marketing/Output/Final/TwinEdge-Trailer-NoText-1080p.mp4) | 74,120,867 | `8653b8f86444e1771a1bc9f92a46015f535e0f53297ee8b5feff761a902afc08` |
| [TwinEdge-Trailer-Thumbnail.png](../../Marketing/Output/Final/TwinEdge-Trailer-Thumbnail.png) | 753,588 | `6b69389521fe3d290482420bf8aa34e69d54f786235891f6d95b6461a3e621a2` |

Official은 CINEMATIC-04 Review, NoText는 Clean을 파일 복사했다. 양쪽 모두 원본과 직접 바이트 비교 및 SHA-256 대조를 통과했다. 차분한 도입부터 마지막 타이틀까지 트림·쇼트 순서·색보정·음악·효과음이 그대로다. 신규 촬영, 장면 렌더, remux와 재인코딩은 없었다. Official에는 홍보 카피와 태그라인이 있고 NoText에서는 이 두 요소만 빠진다. 게임명, 팀명, 실제 게임 HUD와 현장음은 양쪽 모두에 남는다.

## 영상과 음향

Blender EEVEE의 STYLE D 연출로 제작한 인물·제단·보석 획득과 타이틀 배경을 Unity 산악 전경, 실제 두 피어 Relay 관찰 영상 및 플레이어 시점과 연결했다. 제단의 손 접촉은 연출이고, 막대 협동·PvP 타격과 드롭·회수·승리는 실제 게임 사건이다. 마스터에는 편집 구간 39개, 연속 쇼트 36개가 있다. [제작 기록](CinematicProduction.md) · [프레임별 편집 명세](../../Tools/Marketing/CinematicFinalEditManifest.json)

최종 파일 각각을 ffprobe로 확인했다. 96.000초, 1920×1080 (16:9), 30fps, 2,880프레임, H.264 High, yuv420p, SDR BT.709 limited, AAC-LC 스테레오 48kHz다. 해시가 일치하는 CINEMATIC-04 검증에서 CFR 프레임 시계, 전체 복호 오류 0, 예상 밖 검정 프레임 0, 채널당 4,608,000샘플을 확인했다. 두 파일의 복호 PCM은 바이트가 같고 AAC 복호 계측은 −15.61 LUFS-I, −1.91 dBTP다. [기존 검증 영수증](../../Marketing/Working/CinematicFinal/Validation.json)

## 썸네일과 재현

NoText의 0기준 f1704 (56.800초)는 `TE-owner`의 마스터 구간 [1692,1718) 중 13번째 프레임이다. 실제 원본은 `Marketing/Output/CinematicProduction/owner03.mp4`의 f25다. 두 생산 캐릭터와 청색 결정 위의 어두운 공간에 기존 OFL Noto Sans KR로 아이보리 워드마크와 금색 선을 합성했다. 1920×1080 RGB SDR PNG를 디코드하고 480×270으로 축소해 제목과 보석을 확인했다. 사용자 식별 정보, 방 코드, 비공개 퍼즐 단서는 보이지 않았다. 이미지의 인물·보석·파생 재질은 기존 내부 검토 권리 범위를 따른다. [쇼트 원본 타임라인](../../Marketing/Output/CinematicFinalReview/Timeline.csv) · [권리 기록](TrailerRights.md)

납품 재현은 위 해시의 기존 Review·Clean을 각각 최종 파일명으로 복사한 뒤 프로젝트 루트에서 `python Tools/Marketing/Make-FinalTrailerThumbnail.py`를 실행한다. 이 PC에서는 FFmpeg 9.1과 Pillow 12.2.0을 사용했다. 편집 자체의 재현에 필요한 Manifest, 제작 스크립트, 영상·PCM, Blender 프로젝트 및 이식 설정은 유지했다. [본편 재현 절차](CinematicFinalEdit.md) · [썸네일 스크립트](../../Tools/Marketing/Make-FinalTrailerThumbnail.py)

## 보존과 정리

v1.0.0 일반·Developer Player와 ZIP 506개 파일, 공식 스크린샷 39개의 전후 SHA-256이 일치했다. Opening Hook R1·R2의 영상, 바인딩, 비교 자료와 원본은 사용자의 비교 결정과 재현을 위해 보존했다.

관찰 테이크 11개의 Take.json에 기록된 원본·변환 영상, PCM, 두 시계와 이벤트 기록의 해시를 확인했다. 전체 대체 영상의 프레임 PTS가 각각 검증된 QPC 시계의 상대 시간과 100ns 단위로 일치했다. 이로써 최종 편집의 프레임·음향·이벤트 재현에 필요한 자료가 남아 있음을 확인했다.

자동 실행 정책이 삭제 명령을 실행 전에 차단했다. 삭제한 파일과 확보 공간은 각각 0개, 0바이트다. 납품 후 정리 직전과 직후의 `Marketing/` 및 `Builds/` 파일 크기 합은 모두 61,749,135,527바이트였다. 정리 대상으로 확인한 24개 경로(27,963,561,666바이트)가 남았다. 아래 경로는 프로젝트 루트 기준이다. [로컬 잔여 경로 목록](../Development/Trailer/V11/closure-after.json)

| 남은 경로 | 내용 |
| --- | --- |
| `Marketing/Output/TwinEdge-Cinematic-Trailer-{Review,Clean-Review}-1080p.mp4` | 승인 마스터와 동일한 원래 이름의 복사본 2개 |
| `Marketing/Working/CinematicFinal/{master,preview,Assembly.mp4}` | 중간 인코딩과 조립 프리뷰 |
| `Marketing/Working/Gameplay/SH*/sequence-*/frames.bgra` | 대체 원본을 검증한 11개 무압축 버퍼, 25,266,585,600바이트 |
| `Builds/V3TrailerGameplayCapture` 및 같은 이름의 하이픈 접미사 빌드 7개 | Intake, AdaptiveAccepted, CastleBridgeRun, CavernCollapse, ContestSewer, SealBridgeAccepted, SignalLaunch |

이전 R2 작업에서 삭제가 차단된 `Builds/MountainReturnValidation/`과 `Marketing/Working/Gameplay/` 아래 `SH04/hook-r2-ascent-01`, `SH04/hook-r2-ascent-02`, `SH38/hook-r2-launch-02`의 `frames.bgra`도 남아 있다. 위 24개 경로의 합계에서는 제외했다. 다른 프로토타입·사용자 원본과 활성 Unity Library도 보존했다.

## 승인 범위

사용자의 최종 창작 선택과 비공개 팀 검토용 납품을 기록했다. 별도 팀 전체 시청·청취는 확인되지 않았다. 수업 발표·제출, 녹화·재공유 및 외부 공개는 참석자·수신자 범위와 미확인 자산 권리에 따라 별도 승인 대기다. 미디어 외부 업로드는 없었다. [자산별 출처와 사용 범위](TrailerRights.md)
