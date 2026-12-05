# Twin Edge V3 트레일러 편집 및 믹스

V3-TRAILER-04는 기술 승인된 별도 Relay 테이크와 오프라인 시네마틱을 연결해 110초 팀 검토본을 만든다. 팀 전체 재생·청취와 공개 권리 판단은 V3-TRAILER-05의 검수 범위다.

## 재현

Windows PowerShell에서 프로젝트 루트 기준으로 실행한다. 제작에는 PATH의 Gyan FFmpeg/ffprobe 9.1 full build를 사용했다. 스크립트별 `-Ffmpeg`, `-Ffprobe`로 해당 실행 파일을 지정할 수 있다. 필요한 필터와 코덱은 `drawtext`(FreeType), `zscale`, `loudnorm`, `libx264`, AAC다.

```powershell
& Tools/Marketing/Build-TrailerEdit.ps1 -ListVerified
& Tools/Marketing/Build-TrailerEdit.ps1
& Tools/Marketing/Render-Trailer.ps1 -Shot SH14
& Tools/Marketing/Build-TrailerAudio.ps1
& Tools/Marketing/Render-Trailer.ps1
& Tools/Marketing/Validate-TrailerEdit.ps1 -CaptureReview
```

팀 로컬 `Docs/Development/Trailer/V3/` 승인 인덱스와 `Marketing/Footage/`의 미디어·영수증이 필요하다. `TrailerManifest.json`은 슬롯과 큐의 기획 계약이다. 빌드는 실제 해시·테이크·프레임·PTS·PCM 범위를 대조해 `Marketing/Working/Trailer04/EditBindings.json`을 만든다. 트림을 갱신할 때는 승인된 테이크 바인딩과 인덱스를 함께 대조한 뒤 빌드를 다시 실행한다. 카피 위치는 Manifest 기본값과 `TrailerEditSettings.json`의 `SHxx.TXTxx` 단위 조정값을 사용한다. `-Shot`은 해당 슬롯을, `-Variant Review` 또는 `-Variant Clean`은 해당 검토본을 지정한다. `-VideoOnly`로 쇼트 처리와 concat 목록 생성을 분리할 수 있다.

각 쇼트는 원본에서 최종 H.264 인코딩을 한 번 수행하고, 필터·입력·텍스트·인코더 설정과 출력 해시가 일치하는 쇼트를 두 버전에서 재사용한다. 최종 MP4는 쇼트 스트림과 단일 AAC 스트림을 복사 조립한다. 작업 폴더에는 필터 그래프, 조립 목록, 렌더 영수증, WAV stems, 믹스, A/V 검증과 대표 이미지를 둔다. `Marketing/Output/`과 작업 폴더는 Git에서 무시한다.

검토본 경로는 `Marketing/Output/TwinEdge-Trailer-Review-1080p.mp4`, `Marketing/Output/TwinEdge-Trailer-Clean-Review-1080p.mp4`다. CRF 19, H.264 High, AAC 192kb/s, MP4 faststart를 사용한다.

## 고정 타임라인과 영상 처리

- 41개 [시작, 종료) 슬롯, 1920×1080, SAR 1:1, 30/1 CFR, 3300f, 110.000초. SH01에 12f 시작 페이드가 들어가고 나머지 영상 컷은 슬롯 경계를 따른다. SH41은 f3180–3299이고 마지막 프레임까지 타이틀과 팀명을 유지한다.
- SH01 [30,150), SH02 [60,180), SH10·SH12 [30,120)를 사용한다. SH02의 60fps Idle 샘플 120개를 각각 30fps 출력 프레임 하나로 배치한다. 그 외 테이크는 승인 PTS와 소스 프레임 범위를 함께 사용하고, 승인 이벤트가 있는 경우 양쪽 PTS를 구간별로 매핑한다. 정규화는 원본 프레임을 선택하거나 유지하며 프레임 보간을 사용하지 않는다.
- SH14는 실제 성채 1단계(replay stage 0), 동일 경기 revision 2의 A [1290,1326), B [1326,1380) 순서다. A 입력이 f1302다. B의 640×360 주변 문양 두 영역을 가리고, 카메라가 물러나는 원본 f280–291에서 왼쪽 가림을 확장한 뒤 Lanczos로 정규화한다. 가운데 문양과 승인 HUD를 유지한다. Development Build 글자가 오른쪽 하단 게이지와 겹쳐 B 화면에서 게이지 하단도 일부 가려진다. 팀 재생 시 해당 구간의 가독성을 확인한다.
- SH16은 승인 소스 f61–78 동안 실제 입력값과 하단 안내를 소스 좌표로 가린다. 라이브 소스는 1600×900 또는 640×360 좌표의 Development Build 글자 영역에 국소 가림을 적용한다. 대표 프레임에서 방 코드, 로컬 경로, 알림이나 개발 메뉴는 관찰되지 않았다. 외부 공유 전 전체 재생에서 재확인한다.
- SH22는 원본 f177(승인 6.067980초, 컨테이너 6.068초)을 f2016에 배치한다. SH28은 실제 충격 링과 넉백의 승인된 60f를 사용한다. 독립적인 화살 피해와 드롭·E 재획득의 40+20 연결 후보는 이번 편집에서 제외했다. SH32–35는 승인된 실제 PvP 소유 변화 테이크를 사용한다.
- 시네마틱과 WGC의 BT.709 limited 픽셀은 유지한다. GDI는 이미 limited 709 행렬·원색이며, 실제 sRGB 전달 특성을 BT.709로 변환한다. 16:9 전체를 유지하며 Lanczos, yuv420p, SDR BT.709 limited를 적용한다.
- Noto Sans KR의 실제 OTF/OFL 파일을 사용한다. Manifest의 카피, 전후 페이드, 색과 위치를 UTF-8 텍스트 레이어에 적용한다. Clean은 카피 다섯 개와 태그라인을 제외하고 타이틀, 팀명, 게임 HUD, 가림, 전체 오디오를 유지한다.

## 오디오와 검수 범위

- 테이크별 실제 48kHz stereo PCM 인점·아웃점과 오프셋을 사용한다. WAV를 1600 samples/frame에 맞추며 5ms·10ms 에지 페이드로 컷 잡음을 줄인다. SH14는 A의 연속 PCM [356971,500971)을 사용한다. B 바인딩과 겹치는 실제 이벤트 음원을 재생하지 않는다. SH22는 영상 기준 샘플 3225600과 픽업 기준 샘플 3226040을 같은 f2016에 배치한다.
- AB01은 CanyonWind, AB02·AB03은 순수 RiverNature를 사용한다. SH01–02는 MountainWind, SH12는 CastleBirds를 사용한다. AB04는 사건음을 앞 쇼트로 이동시키지 않도록 보류했다. 실제 SFX는 테이크 PCM에 유지한다. 출처와 구간은 [권리 기록](TrailerRights.md)에 있다.
- M03은 48kHz 환산 [33600,680800) 구간을 두 번 사용하고 19200샘플(12f)을 교차 페이드한다. 6·9·12f 후보 중 12f에서 교차 페이드 구간의 인접 샘플 최대 차이가 가장 작았다. 음악은 [2009,2064)에 샘플 단위로 비우고 f2064부터 다시 시작한다. M05는 함정·PvP·붕괴·발사 및 결승 구간에서 음악만 낮춘다. 두 패스 loudnorm으로 마스터링하고 AAC 192kb/s 인코딩 뒤 디코드 측정을 수행한다.
- 검증기는 두 영상의 디코드 프레임을 쇼트별 원본 렌더와 대조하고, CFR PTS, 검정 프레임, 색 태그와 스트림 규격, PCM 샘플 수, AAC 프라이밍·끝 패킷, 동일 디코드 오디오, 루드니스 및 음악 휴지를 확인한다. `Review-Shots.png`, `Review-Shot-Boundaries.png`, `Review-Events.png`, `Review-SH14-B-Privacy.png`, 카피 비교, 음원별 파형·스펙트럼과 M03 연결 창을 팀 검토에 사용한다.

## V3-TRAILER-04-R1 재현

Windows PowerShell, Python 3.11 이상 및 기존 FFmpeg/ffprobe를 사용한다. v1 바인딩이 없으면 기존 `Build-TrailerEdit.ps1`로 복원한다. R1은 기존 바인딩을 읽고 승인 영상·PCM 해시와 영수증을 대조한다. 변경된 트림은 실제 패킷 PTS를 읽으며, 긴 프레임 공백이 있거나 PCM 범위를 벗어난 트림을 거부한다. 기존 미디어와 v1 마스터는 원래 경로에 보관한다.

```powershell
python Tools/Marketing/Build-TrailerR1Bindings.py
& Tools/Marketing/Render-Trailer.ps1 -R1
& Tools/Marketing/Validate-TrailerEdit.ps1 -R1 -CaptureReview
python Tools/Marketing/Compare-TrailerR1.py
```

- 원본·컷·크롭·색보정·음악과 카피를 `TrailerManifest-R1.json`에서 지정한다. 생성한 `EditBindings.json`, `RenderManifest.json`, `EditSettings.json`과 원본 해시 증거는 Git 무시 경로 `Marketing/Working/Trailer04R1/`에 있다.
- 기존 PTS 정규화, BT.709 변환, x264와 AAC 조립을 공유한다. R1은 원본 크롭과 제한된 색 보정 후 최종 인코딩한다. 입력·그래프·인코더·폰트가 같은 기존 쇼트는 SHA-256을 대조해 재사용한다. Review와 Clean에서 카피 차이가 있는 쇼트만 별도 인코딩한다.
- PCM 오프셋, 픽업 핀, 48kHz 2패스 loudnorm을 유지하고 음원별 게인과 덕킹을 새 타임라인에 맞춘다. 두 영상에 동일 AAC 스트림을 쓴다. 첫 보석 f1611의 화면 샘플은 2,577,600, 현장 픽업은 2,578,040이다. 음악을 비운 범위는 [2,566,400, 2,654,400)이다.
- `Comparison/`의 짝 이미지와 영상은 내부 검토용이다. 비교 MP4에서 V1과 R1 믹스를 오디오 트랙으로 선택할 수 있다. 이벤트 CSV는 영수증의 원본 파형 매치와 R1의 CFR·PCM 조립에서 산출한 타임라인 계산값이다. [편집 검토](TrailerCreativeReview.md) · [검증 기록](../Playtest/ValidationSummary.md)
