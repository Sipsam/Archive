# V3 검증 요약

## V3-PRESENTATION-AD-FUSION-01

**Opening and banner revision from `4d3ee87`.** The 26-shot review master extends the original landing from 60 to 150 frames. It cuts from the split-screen introduction to the player perspective at frame 450. The old pole insert and its field recording are absent. Polished explanatory copy appears over timber, seal and individual rafts. The number of shots carrying graphics increased from 8 to 11. Decoded samples verified the 5-second opening cut, the 12–15 second split, title and Korean copy, and the unobstructed result. Both 84-frame footer boundaries were checked on adjacent frames (1580/1581 and 2000/2001).

The revised file is 93,692,147 bytes, SHA-256 `6c8b82b24a00553b0337a5ef159f1770b643c6a8e962ff3636cfa4b16d8a9806`. Windows FFmpeg 9.1 decoded all 3,504 frames (116.8 s, 1080p/30 CFR, H.264 High BT.709) and 5,606,400 stereo PCM samples per channel. Decoded AAC measured −15.32 LUFS-I and −1.97 dBTP. Zero decode errors or detected black frames, valid PTS and zero measured lag at the four PCM anchors. The prior cut and its evidence are retained locally under `Presentation/Working/AdvertisementFusion/4d3ee87/`. [Current timeline](../../Presentation/Output/AdvertisementFusion-Timeline.csv) · [Current measurements](../../Presentation/Output/AdvertisementFusion-Validation.json)

**First cut at `4d3ee87`.** Windows / FFmpeg 9.1, source main `629bbbd`. Local teammate input was fully readable and decodable, 27,377,580 bytes, SHA-256 `9c65c8ece45fd2f58d0c569c9591f8c3c65200d62be477ed973b649b7b1b3c18`, 113.333333 s at 1280×720/24 Hz, H.264 Constrained Baseline, stereo AAC 44.1 kHz. The attachment has matching reported dimensions, duration and size; its independent digest was unavailable. Polished retained its expected hash and 96,660,878 bytes. The 27-shot frame EDL references original pictures and source PCM. The final encoded shot sheet was visually sampled for the split, game logo, captions, castle and lava action, ownership reversal and natural result UI. Source A's embedded transitions were trimmed before the final cut.

Decoded master: 116.800 s, 94,165,314 bytes, SHA-256 `df92e7bae5d26cd5c6a0ed6056a06790cfeebc38f6a3aac4ea105a6f6c4d3f61`. 3504 frames at 1920×1080/30 CFR, SAR 1:1, High H.264, limited-range BT.709, yuv420p. Stereo AAC 48 kHz, 5,606,400 decoded samples per channel, −15.32 LUFS-I, −1.97 dBTP. Full decode, exact video PTS, contiguous audio packets, glyph checks and zero detected black frames. Frame comparison on every selected teammate frame (24→30 duplication) and the entire SH20 beat passed. Four decoded PCM correlation anchors in SH20, SH33 and SH34 measured 0 ms lag. The untagged teammate input was treated as HD BT.709. Color normalization was checked in coded luma to avoid different gray conversion defaults for tagged and untagged streams.

The MP4 and JPG are private, ignored local review media. The frame timeline and measurements are tracked. The rights record and the user's continuous screening/listening remain open. No new capture, build, Relay match, official submission or external media publication. [Measurements](../../Presentation/Output/AdvertisementFusion-Validation.json) · [Timeline](../../Presentation/Output/AdvertisementFusion-Timeline.csv) · [Source and audio decisions](../Presentation/AdvertisementCreativeDirection.md#ad-fusion-01--팀원-영상과-실제-경기)

## V3-PRESENTATION-VIDEO-02

R1은 110.000초 중 108.13초가 실제 플레이이며 51.50초에 첫 획득이 보인다. 전 프레임 PTS, 전체 디코드, 검정 화면, 채널당 5,280,000샘플 검사 통과. AAC −16.55 LUFS-I, −3.19 dBTP. 현장음 접점 14개의 영상 대비 차이 절댓값 최대 24.21ms. 1080p·540p·270p 시각 표본을 확인했다. 사람 시청·청취와 강의실 평가는 대기 중이다. [원본 보존, 한계 및 증거](../Presentation/FinalProjectVideo.md#r1-수업-발표용-비교본)

## V3-PRESENTATION-VIDEO-01

로컬 제출용 영상 110.000초·3,300프레임·채널당 5,280,000샘플. 전 프레임 PTS와 전체 디코드, 검정 화면 검사 통과. 실제 게임플레이 103초. 복호 AAC −16.41 LUFS-I, −3.11 dBTP. 원본 사건 5개와 최종 오디오 접점 차이 절댓값 최대 9.12ms. 사람 시청·청취 및 수업 제출 동의는 별도 확인 대상이다. [파일 해시와 검증 근거](../Presentation/FinalProjectVideo.md)

## V3-TRAILER-05

사용자 비교 후 기존 CINEMATIC-04 마스터를 최종 채택했다. 두 납품본의 파일 크기, SHA-256, 직접 바이트 대조와 ffprobe 스트림 검사를 통과했다. 96.000초·1080p·30fps·2,880프레임이다. 전체 디코드와 AAC 음향 계측은 동일 해시의 기존 검증을 인계했다. PNG의 실제 디코드, 1920×1080 sRGB, 축소 제목 가독성과 출처를 확인했다. 배포본·공식 이미지 545개 해시 보존. 삭제 정책 차단으로 회수 0바이트. 제작 종료, 별도 팀 청취와 수업·외부 배포 승인 대기. [파일별 SHA-256, 권리와 잔여 경로](../Marketing/FinalTrailer.md)

## V3-TRAILER-CINEMATIC-04-R2

Standalone 6.000-second revision on base `bdae21a8e0308489b5397c562138333fae38bff2`. Two short D3D11 Relay observations supplied the rear launch and ascending pole endpoint. Final source comparison covered all five shots and 180 presentation timestamps. Full decode yielded 288000 stereo sample frames, zero black frames, -16.99 LUFS-I and -3.87 dBTP. R1 and both 96-second masters retained their hashes. Human viewing and listening are pending. [Cut ranges, comparison and local evidence](../Marketing/CinematicOpeningHook.md)

## V3-TRAILER-CINEMATIC-04-R1

Standalone 6.000-second candidate from base `ad7a4ebcbaeaf41d4a8fe6a4e312f6b0a2c3b7a2`. Full decode passed at 180 CFR frames and 288000 stereo sample frames. AAC true peak measured -1.93 dBTP. Both 96-second hashes matched. Human playback and listening pending. [Edit, checksum and private evidence](../Marketing/CinematicOpeningHook.md)

## V3-TRAILER-CINEMATIC-04

Source base `89dea525217443438739510114057474b6ae6bcb`. Both internal MP4s decoded fully at 1920×1080 on a 30fps CFR grid. All 2,880 presentation timestamps and 39 edit ranges matched. Stereo decoded PCM matched across both versions at 4,608,000 samples per channel. Measured −15.61 LUFS-I, −1.91 dBTP after AAC and −15.58 LUFS-I, −2.13 dBTP before encoding. No unexpected black frames. The sole adjacent full-frame repeat is the held win card at f2666. Ten event-window correlations against the stem sum had zero additional samples of decode displacement. The registered pickup is editorial Foley at f1643. Actual SH22 evidence is preserved. Protected R3 inventory differs solely at the pre-existing CINEMATIC-03 observer. Full human viewing, listening and public rights approval are pending. [Checksums, timeline, comparison and delivery](../Marketing/CinematicFinalEdit.md)

## V3-TRAILER-CINEMATIC-03

41 private selects total 3,300 frames at 30fps. Seven new Blender EEVEE shots, eleven native WGC/WASAPI Relay takes and earlier approved and staged sources cover all five acts. The review reels contain 5,280,000 stereo sample frames at 48kHz. Original/conformed hashes, all video frames, CFR edit PTS, cuts, matched field cues and reel audio length were checked. The stabilized victory card accounts for one adjacent repeat. All eleven observed trims passed duplicate/gap selection and reproduced both the 1080p video and WAV hashes from the original capture. Stored scenes reopened with all image files and both actor attachments. The maximum absolute sole-to-support gap across the measured poses was under 0.2 mm.

Eight shooting sessions restored a live owner camera. Steps, strike and launch reached isolated-link completion before teardown. In a separate Development build, normal stop and an injected pose-writer failure both restored the prior RT, main camera and enabled overlay. Separate HWND captures show the independent view and the recovered owner HUD. The earlier build propagated the file exception to the Relay error listener. Its replacement logs a capture warning and permits play to continue. Eight capture-only sessions stopped after the action, producing the peer-disconnect diagnostic when the recorder closed its host. These sessions establish only the recorded event. Full-match, full-world and two-human runs remain deferred.

The 3,462-entry protection inventory differed only in the requested observer code. All nine R3 motion hashes matched. Private dailies and BGRA/PNG, PCM and Blender originals are local. Individual creative approval, human viewing/listening, external rights clearance and publication remain open. [Sequence reels, resource costs and evidence](../Marketing/CinematicProduction.md) · [Source and take manifest](../../Tools/Marketing/CinematicProductionManifest.json)

## V3-TRAILER-CINEMATIC-02-R3

The eight-second staged gem review decoded at 1920×1080 with 240 CFR frames and 384,000 samples per channel. The pickup cue aligned at f191 with zero measured sample offset. All 240 evaluated poses passed the sole, attachment, forearm/core and gem-state checks. Six matched 720p EEVEE/Cycles pairs and a 15fps animatic are available locally. All 3,462 protected hashes matched. Human viewing and listening remain at USER-CREATIVE-APPROVAL. The existing game distribution and official screenshot sets are preserved. [Motion evidence, costs and limits](../Marketing/CinematicMotionPrototype.md)

## V3-TRAILER-CINEMATIC-02-R2

Unity D3D11 and Blender 4.5.17 LTS EEVEE and CPU Cycles rendered the D02 gem still. The independent Cycles beauty and both comparison boards complete six decoded 1920×1080 files. Reopening the .blend verified 21 mesh objects against exported vertices, floor contact and six 2K/4K texture inputs. FBX Idle and PickUp action slots evaluated at three phases. Windows exposed only the CPU to Cycles. Preserved 1,645 protected hashes, 1,794 production inputs and 16 R1 look artifacts. Local logs and receipts are under `Docs/Development/Trailer/V7/`. Motion, Relay, full production and publication have separate gates. [Images, costs and limits](../Marketing/CinematicEngineComparison.md)

## V3-TRAILER-CINEMATIC-02-R1

Two D3D11 Editor runs reproduced all twelve 1920x1080 stills byte-for-byte. Camera, corrected actor marks and Idle phases, gem and blade fixture matched across styles. Four comparison boards decoded. The production SDR readback showed changes in separate shadow, SSAO, point-light and post-processing controls. HDR toggle produced identical output. No live Relay, locomotion or public-release claim. The 1,645-file protected inventory and 1,794 tracked production inputs matched across verification. Media are ignored. Creative selection remains at USER-LOOK-APPROVAL. [Look record](../Marketing/CinematicLookDevelopment.md)

## V3-TRAILER-CINEMATIC-02

The internal 18.000-second H.264 BT.709 concept passed full decode, all 540 video timestamps, 864000 decoded stereo samples per channel, picture/event review and AAC loudness at -16.1 LUFS-I / -1.4 dBTP. Unity 6000.3.27f1 D3D11 supplied staged frames and a separate Development Player supplied the two-peer secure Relay landing at f221. Selected 900p observation trim [103,193) has zero long gaps and adjacent duplicates. Checked live WASAPI contact, camera restoration, approved first pickup f318 and shock f419, title f450/458/539, decoded A/V correlation and the protected inventory. The user viewing and listening gate is open. Final integration and public distribution have separate scope. [Capture record and local evidence paths](../Marketing/CinematicConceptCaptureRecord.md)


V3-WORKSPACE-CLEANUP에서 이전 로컬 빌드, 배포 ZIP, 공식 이미지, 게시 영수증 및 원시 검증 자료를 정리했다. 아래의 이전 로컬 경로와 파일명은 당시 검증의 출처를 나타낸다. 공유 결과와 테스트 범위는 해당 시점의 기록이다.


## V3-TRAILER-04-R1 · 연출 개선 Review Master

기준 `a28fc889c1e4b65e7e3e7767d42627056b34071f`, Windows와 FFmpeg/ffprobe 9.1. 기존 영상과 PCM만 사용해 40컷, 3,000프레임, 100.000초의 별도 내부 검토본 두 개를 제작했다. 1920×1080, 16:9, 30/1 CFR, H.264 High, yuv420p, SDR BT.709 limited, AAC stereo 48kHz다.

| 내부 검토본 | 바이트 | SHA-256 |
| --- | ---: | --- |
| `TwinEdge-Trailer-Review-R1-1080p.mp4` | 75,345,135 | `EAD221E91B80642A2D753748D57B476963163DC6342E0E454BA5EEC6A8D13EE8` |
| `TwinEdge-Trailer-Clean-Review-R1-1080p.mp4` | 75,164,790 | `747BC6B384C66FA5248ECD2549A9F86CEC2FEA6A7AECFE3A3D38051FFFAD2C86` |

- 두 출력의 디코드 오류와 예상치 못한 검정 프레임은 0개다. 3,000개 영상 PTS와 디코드 프레임을 해당 쇼트 렌더에 대조했다. 저변화 감지 구간에는 막대의 지지 대기, 카메라 이동이 적은 다리 통과, 봉인 유지 및 승리 UI가 포함됐다. 두 파일 모두 완전히 동일한 연속 화면은 최대 2프레임이었다.
- 디코드 PCM은 두 출력에서 동일하며 채널당 4,800,000샘플이다. 인코딩 전 −15.93 LUFS-I 및 −1.79 dBTP, AAC 디코드 −15.96 LUFS-I 및 −1.72 dBTP. 최초 보석 원본 f177은 마스터 f1611에 배치했다. 실제 픽업은 시각 기준 +440샘플 (+9.17ms)이고 음악을 비운 [f1604, f1659) 안에 있다. SH20–22의 현장음 stem을 새 위치로 옮긴 뒤 v1의 동일 구간과 해시 일치를 확인했다.
- 비교 프레임에서 프롤로그의 붉은 함정, 막대 양끝의 두 플레이어, 성채에서 가림 없이 보이는 실제 발판 승인과 개방, PvP의 두 캐릭터와 드롭 배너, 시험 시간 없이 읽히는 승리 및 Player B를 확인했다. 성채 송수신 보드와 키패드 입력은 R1에서 생략했다. 카드의 한글 팀명과 Review 태그라인을 확인했다. [편집 검토](../Marketing/TrailerCreativeReview.md)
- 최종 v1.0.0 일반·Developer 배포와 두 ZIP, 공식 스크린샷, 두 v1 검토본, 승인 영상·PCM을 포함한 고유 604개 보호 파일의 SHA-256이 일치했다. Unity, Player 재빌드, 공식 스크린샷 재촬영 또는 새 배포는 수행하지 않았다.
- 승인 원본과 출력은 각각 Git 무시 경로 `Marketing/Footage/` 및 `Marketing/Output/`에 있다. 바인딩, A/V 계산, 비교 이미지·클립, 쇼트 경계, 파형·스펙트럼, 해시와 검사 기록은 Git 무시 경로 `Marketing/Working/Trailer04R1/`에 있다. 팀의 전체 시청·청취와 외부 공개 권리 검토는 대기 상태다. [재현](../Marketing/TrailerEditingSystem.md) · [권리](../Marketing/TrailerRights.md)

## V3-TRAILER-04 · 전체 Review Master

기준 `4d8a8f33651874793a68a0b6d6b65fd53c7ce101`. Windows 11과 FFmpeg/ffprobe 9.1에서 시네마틱 4개와 37개 라이브 소스 키의 영수증·SHA-256, 41개 슬롯과 실제 PCM 바인딩을 검증했다. 각 검토본은 1920×1080, 30/1 CFR, 3300f, 110.000초, H.264 High CRF 19, SDR BT.709 limited, AAC 48kHz stereo다. 두 영상에서 전체 디코드 오류가 없었고, 모든 디코드 프레임을 쇼트 렌더와 대조했다. 시작 페이드 밖의 예상치 못한 검정 프레임은 검출되지 않았다.

| 내부 검토본 | 크기(바이트) | SHA-256 |
| --- | ---: | --- |
| `TwinEdge-Trailer-Review-1080p.mp4` | 75,987,425 | `87065B6FCE87366C59F11F11B9E872E7EED0929040C9E8F77F960385AEBDA654` |
| `TwinEdge-Trailer-Clean-Review-1080p.mp4` | 75,865,860 | `1FA07B8D7A5A9AE0ACB73A0AED248F0DCA012F9F02924F9306EDC2D2101308C1` |

두 검토본의 디코드 PCM SHA-256이 일치했다. AAC 프라이밍 1024샘플과 끝 패딩 768샘플을 제외한 디코드 길이는 채널당 5,280,000샘플이다. 최종 믹스 인코딩 전 −1.79 dBTP, AAC 디코드 −16.01 LUFS-I 및 −1.64 dBTP를 측정했다. 첫 보석은 실제 원본 f177에서 마스터 f2016으로 배치했고, f2015와 f2016의 소유 표시 변화를 확인했다. 실제 픽업 PCM은 현장음 stem에서 샘플 3226041로 대조됐다(시각 기준 +9.19ms, 상관 0.9254). 음악 stem은 [2009,2064)에 무음이고 f2064부터 경쟁 음악이 들어온다. M03의 12f 루프 연결 전·중·후 RMS는 −24.35, −25.27, −23.39 dBFS였다.

41개 대표 프레임, 모든 쇼트 경계, SH14 B측 전체 54프레임, SH16 가림, 한글 카피와 f3299 카드, SH22·SH28 및 PvP·결승의 대표 프레임을 검토했다. SH14 B측에서 Development Build 글자가 게이지 하단과 겹쳐 가림에 일부 포함된다. 기존 배포 506개 파일(두 ZIP 포함), 공식 스크린샷 39개, 시네마틱 4개 파일의 작업 전후 SHA-256이 일치했다. 출력은 Git 무시 경로 `Marketing/Output/`, 바인딩·가림 시트·필터 및 검사 기록은 Git 무시 경로 `Marketing/Working/Trailer04/`에 있다. 팀의 전체 재생·청취와 공개 개인정보·영상 권리 검수는 V3-TRAILER-05에 남았다. Unity 실행, Player 재빌드와 공식 스크린샷 재생성은 이번 편집 범위에서 제외했다. [재현 및 범위](../Marketing/TrailerEditingSystem.md) · [음원 출처와 승인 범위](../Marketing/TrailerRights.md)

## V3-TRAILER-03 · 실제 게임플레이 촬영

**적응형 대표 Gate 검증.** Windows 11 빌드 26300, Unity 6000.3.27f1, Ryzen 7 4700U, AMD Radeon D3D11의 같은 PC Relay 두 피어에서 시험했다. 초기 1080p WGC의 반복 공백 이후 900p·100%·SSAO Off·30fps·BitBlt, HWND gdigrab/AMD AMF를 선택했다. 산악, 공동 뗏목, 활성 회랑, 결과 원본은 29.88–29.96fps이고 지정 검수 구간에서 66.7ms 이상 공백 및 인접 동일 디코드 프레임이 0개였다. WASAPI 48kHz 스테레오 PCM의 보석 획득과 승리음은 실제 화면과 각각 대조했다. 별도 편집 바인딩에서 오디오를 3,033샘플 앞당기면 두 사건의 잔차가 약 1.6ms다. 이 결과의 검증 범위는 대표 표본이며 제작 테이크는 개별 승인한다. [실측, 빌드 출처 및 검증 범위](../Marketing/TrailerGameplayCapture.md)

1.0.0 배포본 및 두 ZIP 506개 파일, 공식 이미지 39개의 작업 전후 SHA-256이 일치했다. 기존 SH01·02·10·12는 영수증과 전체 PTS, 프레임 수, 영상 SHA-256을 다시 통과했다. 캡처 증거와 41개 편집 입력 현황은 Git 무시 경로에 보존했다. 전체 경기 재실행, 공식 스크린샷 재생성, 최종 편집, 팀 재생 검토와 외부 공개는 수행 범위에서 보류했다.

라이브 내부 편집 입력 35개를 1600×900으로 검증했다. 실제 협동 막대와 목재, 공동·개인 뗏목, 성채·지하 협동, 공동 봉인과 첫 E, 회랑 7종, 마지막 하수도 문양과 열린 철문·수로, PvP, 붕괴와 R, 결승 승인과 결과를 대조했다. SH28에서 충격 동안 A의 보석 소유를 확인하고 몇 초 뒤의 실제 화살 피해·드롭·E 재획득을 같은 원본에 기록했다. SH22의 실제 획득 원본 f177을 마스터 f2016에 고정했다. SH14는 같은 경기의 성채 1단계 revision 2를 A 900p GDI와 B 640×360 WGC에서 관측해 90f 순차 대안을 바인딩했다. 라이브 35개와 SH14 두 소스의 SHA-256, 실제 트림, 망토 내역과 가림 좌표를 기록했다. 효과음과 화면을 대조한 최대 잔차는 27.014ms였다. 팀 전체 재생과 공개 권리 확인이 남았다. [실제 편집 입력](../Marketing/TrailerGameplayCapture.md#내부-편집-입력)

## V3-TRAILER-02 · 오프라인 시네마틱

저장 씬 소스 `5fb3c4a8457274d2e91010c99cf3a604f915f879`, Unity 6000.3.27f1, URP 17.3.0, AMD Radeon D3D11, High/100%/SSAO High에서 검증했다. SH01·SH02 짧은 시험 18f씩, 네 쇼트 전체 720 source frames, H.264 인코딩과 실제 PTS 및 SHA-256을 확인했다. SH02 원본은 60fps, 생산 Idle 고정 대체다. 첫 협곡·성채 프레이밍을 제외하고 수정 테이크를 확인했다. [테이크, 포즈, 색상, 경로 및 검토 범위](../Marketing/TrailerCaptureSystem.md)

Editor 스크립트는 `Assembly-CSharp-Editor.dll`에서 확인했다. 배포 506개 파일 및 공식 스크린샷 39개 SHA-256이 작업 전후 일치했다. 원본과 로컬 증거는 `Marketing/`, `Docs/Development/Trailer/V2/`의 Git 무시 경로에 있다. 생산 Player 빌드, 공식 이미지 생성, Relay, 실제 팀 재생 검토와 외부 공개는 이번 검증 범위 밖이다.

## V3-RELEASE · Twin Edge 1.0.0

승인 생산 소스 `9f7629df3533e3719c0f23968669eb922c05bba3`. 기존 Unity 6000.3.27f1 Library에서 Windows x64 Mono URP 일반 `BuildOptions.None`과 Developer `BuildOptions.Development`를 순차 빌드했다. 실제 두 에디션에서 D3D11 DTLS Relay 네 조합, 일반 Host의 승인·철회와 Developer Client 명령, F3/F4 경계, 카메라·오디오·그래픽 및 정상 종료 뒤 새 방 참여를 확인했다. 두 ZIP은 전체 실제 압축 해제와 파일별 SHA-256, 실행 인자 없는 부팅을 통과했다.

- 일반 ZIP 124,234,939바이트, 250파일, SHA-256 `C43A56EB43CD9CBC4D5EA77BBBAF3A0A3D118BE5FFD87D3A6E470996EC5EC248`.
- Developer ZIP 150,612,099바이트, 254파일, SHA-256 `3BCF0ADBDC19CD128B7096E0518AF85BBD2A3CCA321645CBF5F1A67E2579478E`.

후보 14와 생산 입력, 양쪽 EXE 및 게임 어셈블리의 일치를 확인해 통합의 Full1과 Full2 성과를 인계했다. 이전 R1과 이전 Developer 배포본 및 임시 후보를 정리했다. 배포 패키지와 로컬 증거는 Git 무시 경로에 있다. 팀 내부용 고지를 동봉했으며 외부 공개와 별도 PC의 사람 검증은 보류다. [최종 배포 경로, 결과와 권리 범위](FinalRelease.md)

## V3-INTEGRATION

실제 원격 main `61148b5`에서 사용자가 최종 통합을 시작했다. 저장 월드, 산악 결합, 집중 회귀 및 후보 14의 네 가지 Relay 조합과 일반 Player 직접 검증을 통과했다. 두 정상 전체 경기가 일반 산기슭 스폰부터 실제 결승까지 통과했다. Full1은 Client 승리, 양쪽 2,389.656936초, 사망 Host 2·Client 1이다. Full2는 Host 승리, 양쪽 2,344.280910초, 사망 Host 0·Client 1이다. 두 경기 모두 양쪽 종료 코드 0이다. 별도 PC의 사람 경기, 실제 1440p 디스플레이, 경고음 청취와 방향 인지는 미검증이다. [최종 통합 검증과 승인 후보](FinalIntegration.md)

## V3-DEVTOOLS-03

- Base `7f20ddb813db8d0eb15b67727eeb4669403e959d`. Unity 6000.3.27f1 built separate Windows x64 candidates. The ordinary candidate used `BuildOptions.None`. The last Developer rebuild changed only its guarded smoke fixture. Production sources and saved scenes were identical. The original R1 and Developer Player and ZIP remain under `Builds/`.
- **PASS** · Both new assemblies use the same ordered NGO variable and RPC registrations across 1,530 audited IL entries. Saved scene and prefab composition was unchanged. The ordinary assembly includes the server dispatcher and excludes the Developer menu, overlay, visualization and test drivers. Both built Relay SDK assemblies select DTLS by default. The archived R1/Developer assemblies already matched 1,460 registration entries. Their original split came from NGO protocol values 0, 54017 and 54018 and the explicit Developer build GUID payload.
- **PASS** · Actual same-PC D3D11 Relay, normal Host / normal Client, Developer Host / normal Client, and normal Host / Developer Client. Both editions started by shell-opening the EXE with no flags. Native keyboard input confirmed Developer F3/F4 in a live match and their absence in the normal Player. The ordinary settings UI kept camera, graphics and sound controls. V toggled the normal player's camera. Developer Host and Developer Client applied representative teleports to an ordinary peer. The ordinary Host exercised default denial, explicit grant and revocation. Its test badge and the normal peer's changed position were visible in Player output.
- **PASS** · Developer Host / Developer Client on D3D11 secure Relay. The revised fixture verified both peers' server results, default denial, revoked permission, an invalid target, replayed revisions and a previous match ID. It exercised self, opponent and both-player teleports, respawn, stamina and invulnerability flags, the staged seal and first production pickup, protected gem drop and grant, manual spike warning and expiry, hold, resume and density restoration. It verified CSV export, local UTP profile restore, re-entry and rematch. The first fixture exposed a timing race in the reset assertion. The final fixture observes reset on both peers before granting again.
- **PASS** · The archived R1 Player failed to join a current normal Host and received no approved PlayerObject. A current ordinary Host closed a mixed room through the production menu. The Developer guest returned to the landing screen with the Host closure notice. Direct ordinary Host application quit separately exercised the existing connection-loss view.
- Managed SHA-256 prefixes were `012bdbed28de` for the ordinary Player and `92030615d831` for the Developer Player. See `audit-final.txt`, `audit-legacy.txt`, `devdev-04/` and the native `nn-`, `dn-`, `nd-` and `legacy-` receipts in the ignored evidence folder. The focused suite used representative stations and abilities. It did not enumerate all saved positions or replay the full damage and hazard matrix.
- Local evidence lives under ignored `Docs/Development/DeveloperTools/V3/`. Full-world, full E2E Relay, complete ordinary matches, separate PCs and replacement distribution remain **DEFERRED**.

## V3-PERF-CLIENT-01

**REPRODUCED · ATTRIBUTED · ENVIRONMENT_LIMITATION.** 같은 PC의 두 Player가 렌더링하면 Windows 전경에 따른 3D 엔진 배분과 그래픽 대기가 심한 비대칭을 만들었다. Client가 전경을 가져오면 느린 쪽은 Host로 바뀌었다. 별도 PC의 사용자 신고는 이 결과와 조건을 맞춰 재확인할 수 있다. [조사 방법](PlaytestGuide.md#v3-perf-client-01) · [기술 분석](../Architecture/TechnicalQualityAudit.md#v3-perf-client-01)

### 출처와 조건

- 기준 `c0001b519a9f9b980fd00b189185d93d43831f9e`. 착수 시 HEAD, origin/main 및 실제 원격 main 일치. 보관 Developer Player의 `dbda71a` 폴더명은 선행 작업 기준을 가리킨다. `DeveloperBuildSource.txt`는 `c0001b5`를 기록하며 EXE와 어셈블리 해시는 DEVTOOLS-01 최종 빌드 및 공식 실행 영수증과 일치한다. 해당 수정의 C# 파일 세 개는 Player PDB 문서 체크섬과 현재 소스가 일치했다.
- 일반 Playtest 04의 EXE 및 어셈블리는 아래 `16000ed` 영수증과 일치하며 ZIP SHA-256은 `928bbf93d94cf9e6f296b8619b721a22d4a122d8c85f5793120a9d407288c83e`다. 일반 어셈블리 IL에서 FPS 제한·VSync·background 설정 호출이 발견되지 않았다. 배포 당시 PC 품질과 ProjectSettings의 VSync 0 및 background 활성 설정을 확인했다. 일반 Player에 적용되는 OS·드라이버 실효 FPS 상한은 `NOT_MEASURED`다.
- 진단 Player `c0001b5+perf-client-matrix-v3`, Unity 6000.3.27f1 Development, 게임 어셈블리 SHA-256 `66a6f58f54fbf3621fd33599f3bc8f31770e82e849c4dd3c737547198f1acc9e`, EXE `93043e47abfce89ae9d048dbf34108e101edb367150e6203e0bcee27cd5a623d`. Windows 11 26300, Ryzen 7 4700U, 8 논리 CPU, AMD Radeon Graphics 드라이버 31.0.21924.61, 주 디스플레이 1920×1080. 전원 구성표는 고성능이었다. Windows GPU 스케줄링 유효 상태 및 드라이버의 배경 FPS 정책은 `NOT_MEASURED`다. 시스템 설정 변경은 없었다.
- 양쪽 secure Relay, 왕로 산기슭 정지, 동일 3인칭 카메라 위치 약 `(-49.79, 77.21, -369.56)`, 수직 FOV 60°, PC/PC_RPAsset, Render Scale 1.0, 1600×900 Windowed, D3D11, 두 피어 60fps 제한, VSync 0, 연출 100%, background true. 자동 실행용 driver가 60fps를 설정한다. Win32 전경은 각 활성 피어에서 표본의 100%, 나머지 피어에서 0%였다. 배경 Player에서도 `Application.isFocused`가 true로 남는 것을 확인했다. 실행 순서와 창 위치를 바꾼 `r2-retry`, `r3`, `r4`에서 각 조건 8초 예열 뒤 피어별 30.95~31.05초를 기록했다. 프레임 간격과 GPU 타임스탬프를 수집했고 캡처·Deep Profile을 제외했다.

### 프레임 및 GPU

각 표의 수치는 3회 구간별 통계의 중앙값이다. 1% Low는 가장 느린 1% 프레임 평균의 역수다. 시간은 ms, 초과율은 33.33/50/100ms 순서의 %다. 약식 `격리` 조건에서는 동반 피어의 Camera와 Canvas 제출을 억제하고 Relay·권한·시뮬레이션을 유지했다.

| 조건 / 피어 | FPS / 1% Low | 평균 | P50 / P95 / P99 | 최대 | 초과율 | GPU |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Host 전경 / Host | 53.13 / 32.63 | 18.82 | 17.74 / 25.92 / 28.88 | 34.08 | 0.12 / 0 / 0 | 16.76 |
| Host 전경 / Client | 8.17 / 5.35 | 122.36 | 120.94 / 170.39 / 184.53 | 190.50 | 100 / 99.21 / 82.42 | 97.17 |
| Client 전경 / Host | 8.08 / 5.28 | 123.71 | 122.60 / 165.37 / 185.67 | 193.79 | 100 / 99.60 / 80.88 | 97.51 |
| Client 전경 / Client | 51.07 / 31.61 | 19.58 | 18.71 / 26.23 / 29.30 | 38.32 | 0.13 / 0 / 0 | 17.28 |
| 양쪽 배경 / Host | 28.29 / 15.57 | 35.35 | 33.71 / 49.68 / 57.19 | 72.97 | 52.83 / 4.11 / 0 | 29.15 |
| 양쪽 배경 / Client | 28.60 / 16.02 | 34.97 | 33.52 / 49.38 / 60.43 | 66.99 | 51.54 / 4.78 / 0 | 28.12 |
| Host 전경·월드 / Host | 53.64 / 40.39 | 18.64 | 18.60 / 21.59 / 23.83 | 29.15 | 0 / 0 / 0 | 17.69 |
| Host 전경·월드 / Client 격리 | 57.67 / 26.06 | 17.34 | 16.86 / 20.52 / 34.09 | 49.14 | 1.06 / 0 / 0 | 1.58 |
| Client 전경·월드 / Host 격리 | 57.25 / 25.92 | 17.47 | 17.06 / 22.48 / 33.72 | 58.65 | 1.12 / 0.06 / 0 | 2.04 |
| Client 전경·월드 / Client | 55.90 / 41.29 | 17.89 | 17.65 / 20.77 / 22.68 | 31.16 | 0 / 0 / 0 | 16.99 |

- **GPU/CPU와 프레임 대기.** Host 전경에서 Client의 Main Thread 경과 121.28ms, FrameTiming main 9.84ms, render 3.97ms, present wait 113.41ms였다. `Gfx.WaitForPresentOnGfxThread` 92.10ms, `Gfx.WaitForGfxCommandsFromMainThread` 4.07ms, `WaitForTargetFPS` 0.03ms였다. Client 전경에서 Host의 같은 Present 마커는 87.03ms, FPS 대기는 0.04ms였다. 느린 피어의 낮은 FPS와 반대로 FPS 제한 대기는 거의 없었다. Client의 단독 월드 렌더 조건에서 Main Thread 17.83ms, render 4.02ms, Present 마커 7.58ms, FPS 대기 1.42ms였다. 각 값의 계측 범위는 겹칠 수 있다. 별도 VSync 대기와 일반 모드 Render Thread 경과 프로파일러 마커는 `NOT_MEASURED`다.
- **GPU 엔진과 메모리.** 약 5초 Windows 프로세스별 3D 엔진 표본에서 Host 전경 시 Host 79~84%, Client 12~13%, Client 전경 시 Host 12~13%, Client 79~82%였다. 양쪽 배경은 각 42~46%, 격리 피어는 약 2%였다. Host 포커스 조건의 CPU는 논리 CPU 하나를 100%로 환산해 Host 239%, Client 88%였다. 같은 조건의 대표 Unity 사용/예약 메모리는 Host 164/326MiB, Client 165/322MiB, 관리 힙 12.8/11.5MiB였다. OS Working Set은 실행별 대표값 336~566MiB였다. 시스템 가용 RAM 감소와 페이지 인이 관측됐으며 이들의 독립 지연 기여는 `NOT_MEASURED`다.
- **렌더링.** 정상 피어는 활성 `Main Camera` 하나, AudioListener 하나, 빈 URP 스택을 사용했다. `Menu World Camera`와 Additive `MountainPreviewCamera`는 렌더링하지 않았다. 같은 렌즈에서 약 3,967~3,981 Draw Calls, 3,821~3,834 Batches, 73 SetPass, 143만 triangles였다. 런타임 스냅샷 예시는 활성 Renderer 2,246개, shadow caster 설정 2,202개, 켜진 Light 22개, 활성 Canvas 2개, 생성된 로비·결과 portrait RT 0개다. URP CPU 프로파일러에서 Opaque와 SSAO를 확인했고 Main/Additional Shadow Caster pass 호출은 양측에서 0이었다. 격리 피어의 SRP 카메라 콜백과 활성 Canvas는 0, Opaque·SSAO·shadow pass 호출도 0, 잔여 draw는 약 2/frame이었다. 개별 GPU pass 비용, 실제 픽셀 단위 가시 Renderer·Light 기여, 활성 구역·1인칭·전체 지도 상태 비용은 이 정지 표본에서 `NOT_MEASURED`다.
- **GC·물리·Relay.** Host 전경에서 Host/Client GC는 2,256/813 B/frame, Physics.Simulate는 0.29/1.37ms, Canvas.BuildBatch는 양쪽 약 0.02ms였다. `r4/host-focus` Client의 `GC.Collect`는 2호출, 합 12.52ms였다. Client 전경·격리 조건의 Client 물리는 0.26ms였다. 마커별 합과 최대 개별 GC pause는 별도 지표이며 후자는 `NOT_MEASURED`다. 왕로 구간의 활성 위험 타일과 화살은 0, NGO 오브젝트는 5개였다. Host 전경에서 Client의 계측 가능한 NGO DeserializeAndHandle 합은 0.033ms/frame, 종료 표본 RTT 266ms, UTP 송신/수신 1,025/7,358 B/s, Client 재전송 0이었다. Host의 같은 구간 신뢰 재전송 중앙값은 247회로, 느린 Client 수신과 양립한다. 원격 위치 스터터, 메시지별 실제 처리 지연, 상태 배치 고유 적용 시간, Animator와 UI.Layout 시간은 `NOT_MEASURED`다.
- **가시 영역 통제.** 두 창의 실제 해상도를 896×504로 맞추고 서로 가리지 않게 배치했다. Host 전경이면 Host/Client 59.93/47.64FPS, Client 전경이면 42.17/59.95FPS였다. 같은 크기로 완전히 겹쳤을 때 두 순서에서 57.99/51.33FPS, 56.99/59.94FPS였다. 포커스 차이는 두 창이 온전히 노출돼도 관측됐다. 이 낮은 해상도에서 완전히 가려진 피어도 약 3,978~3,980 draw를 계속 제출했으며 8FPS 수준의 하락은 `NOT_REPRODUCED`다. 각 배치·전경 조합은 한 번 측정했다.

### 해상도와 완화 후보

Client 전경에서 동반 Host의 렌더링을 격리하고 같은 렌즈와 품질로 요청 크기별 31초를 측정했다. 내부 렌더 크기는 요청과 일치했다. 1920×1080 창의 일부는 주 디스플레이 밖이었다. Render Scale은 1.0이었다.

| 실제 클라이언트 영역 | FPS / 1% Low | P95 / P99 ms | GPU ms |
| --- | ---: | ---: | ---: |
| 1280×720 | 59.94 / 52.24 | 17.32 / 17.69 | 10.47 |
| 1600×900 | 57.53 / 26.38 | 20.28 / 23.63 | 15.93 |
| 1920×1080 | 42.74 / 21.94 | 32.08 / 37.82 | 22.47 |

**MITIGATED.** 동일 PC 진단에서는 창 전경을 확보하고 동반 렌더링을 분리하면 Client의 지연 꼬리가 줄었다. 이 하드웨어의 단일 월드 렌더링에서 720p는 60fps에 근접한 선택 후보다. 정상 플레이어 둘의 720p 성능·화질, 1440p, Render Scale 0.9/0.75 및 그림자·SSAO 후보는 `NOT_MEASURED`다. 일반 화질과 해상도 기본값은 그대로다.

### 개발 오버레이

1600×900 Host 전경에서 Client 렌더링을 격리하고 도구를 Host에서만 조작했다. 같은 렌즈와 8초 예열 뒤 모드별 약 31초를 측정했다. 기록 저장은 계측 구간 뒤에 완료했다. GPU와 FPS 차이는 모드당 한 구간의 변동을 포함한다.

| 기준 도구 모드 | FPS | P95 / P99 ms | GPU ms | GC B/frame | Canvas.BuildBatch ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| 꺼짐 | 57.86 | 20.33 / 23.74 | 15.86 | 2,236 | 0.016 |
| F4 | 59.47 | 18.86 / 19.80 | 14.79 | 2,583 | 0.019 |
| F3 개요 | 58.58 | 19.10 / 20.71 | 15.80 | 2,382 | 0.017 |
| 기록 | 55.87 | 24.87 / 26.89 | 15.97 | 2,246 | 0.017 |

후보 게임 어셈블리 SHA-256 `793979cf128c45a83442a64841ba35f972f0e97190009c5d8637cfe6dea8f15a`. 같은 조건에서 수치 문자열 변경을 비교하기 위해 그래프 세로 범위를 기준처럼 50ms로 유지했다. 후보의 꺼짐/F4는 각각 59.79/59.50FPS, P95 18.41/18.50ms, P99 19.61/19.73ms, GPU 14.48/15.01ms, GC 2,233/2,364 B/frame이었다. F4의 대응 꺼짐 대비 증분은 약 346→131 B/frame이었다. 후보와 기준의 F4 FPS는 59.50/59.47이었다.

**FIXED · Development F4.** 같은 Player에서 512개 수치의 문자열 생성과 기존 텍스트 버퍼에 직접 쓰기를 번갈아 실행해 `GC Allocated In Frame`을 관측했다. 문자열 경로 17,755~21,059 B/frame, 버퍼 경로 908~6,986 B/frame이었다. 두 경로의 정상·비정상·큰 수 출력도 대조했다. Unity Mono의 스레드별 직접 할당 API는 이 실행에서 값이 증가하지 않아 레이아웃과 텍스트 개별 GC 바이트는 `NOT_MEASURED`로 남긴다. 실제 구현은 임시 수치 문자열을 줄이고 4Hz 갱신, 정렬 작업 배열, ring buffer와 CSV 형식을 유지했다. 그래프의 표시 범위는 50ms씩 자동으로 늘고 줄며 원시 표본은 그대로 기록한다.

### 검증과 보존

- `overlay-review` Windows D3D11 Development Player의 집중 secure Relay 검사 종료 0/0. 양쪽 F4의 50ms 초과 표본 확대, 텍스트 크기, F3/F4 입력 경계, 기존 V/M, 이동과 CSV 내보내기를 확인했다. 검증용 지연과 화면 캡처는 성능 표본 이후에 실행했다. 개발 전용 수정이다. 별도 일반 Player 성능 비교는 이번 변경의 검증 범위에 해당하지 않았다. 보관 중인 Playtest 04의 승인 ZIP SHA-256, 214개 ZIP 멤버의 CRC와 기존 Player 대비 SHA-256을 재검증했다.
- 첫 포커스 예비 시험은 Win32 전경 전환 확인 단계에서 멈췄다. 두 번째 예비 시험에서 런타임의 카메라 재활성화를 발견해 격리 대신 양쪽 렌더 포커스 표본으로 분류했다. 초기 교차 실행에서는 계측기 정수 합산이 넘쳤고, 수정 후 교차 조건 전체를 다시 통과했다.
- 격리 자료는 Git이 무시하는 `Docs/Development/ClientFrameTime/V1/`와 임시 `Builds/V3PerfClient-*/`를 사용했다. 최종 Developer Player는 실제 빌드 소스의 커밋을 폴더와 `DeveloperBuildSource.txt`로 확인한다. 공식 결과는 해당 커밋의 `Screenshots/Development/DeveloperTools/developer-f4-overlay_<source>.png`다. 이 작업에서 별도 PC, 정지 표본 외 생산 구역, 전체 월드, 전체 경기와 전체 E2E Relay를 실행하지 않았다.

## V3-DEVTOOLS-01

기준 `dbda71a504aac09ab938884200b792f41e2525f8`. Unity 6000.3.27f1, Windows 11 26300, Direct3D 11, 같은 PC 실제 Relay 두 피어, 1600×900, 60fps 제한, VSync 0, 연출 100%. 최종 집중 실행 `devtools-09`는 0/0으로 종료했다. 게임 어셈블리 SHA-256 `741ba86cd8825a1c4200296bbfbc6fc71cacf55b8e0bcc1cf0b679cb9e31bc5d`. EXE SHA-256 `93043e47abfce89ae9d048dbf34108e101edb367150e6203e0bcee27cd5a623d`. [검증 절차](PlaytestGuide.md#v3-devtools-01) · [도구 권한과 지표](../Architecture/DeveloperTools.md)

- F3·F4 전환, F3 입력 소유권과 커서 해제, Esc 복귀, 기존 M 지도 및 V 시점, 반복 토글 후 Canvas/모달 수, 양쪽 이동을 확인했다. Host 관리자 토글과 부활, Client 로컬 관리자 호출 거부, 양쪽 로컬 UTP B 적용과 복원, CSV·요약 저장을 확인했다.
- 두 플레이어 산기슭 배치와 제단 봉인 시험, 생산 E 승인 경로를 통한 복로, 회랑 시험 epoch, 신규 발동 보류와 밀도 50%/기본 복원, 선택 타일 Spike 전조·활성·종료, 회랑 입구 배치를 확인했다. 재입장 스냅샷, Host 개발 토글 초기화, 보석 지급과 기존 결승 승인 및 같은 방 재경기 상태 초기화를 양쪽에서 확인했다.
- Development 04는 함정 검사 전 자동화 버튼 이름 인코딩 오류로 중단했다. Development 05는 같은 PC의 비대칭 성능으로 피어 동기화 한도를 초과했다. 06에서는 UTF-8 라벨과 동기화 장벽을 보완했다.
- `b6bd455` 푸시 뒤 재실행에서 F3 본문이 좁아지는 배치와 수동 발동 타일의 휴식 중 자동 재승인 오류가 재현됐다. F3 행 높이를 제한하고 F4를 왼쪽 위에서 내용 높이에 맞춰 표시하며, 수동 스케줄 예약에 휴식 종료 시각을 보존했다. 07과 최종 09에서 재개·재입장·재경기 검사를 통과했고, 09의 레이아웃 검사는 메뉴 본문 높이와 F4 전체 텍스트 표시도 확인했다.
- 별도 BuildOptions.None의 게임 어셈블리 SHA-256은 `d346f4dd80c119a5be0d2b04dec2312e53a9d3637cf2e71286fa350f2f08d340`이다. 개발 메뉴와 관리자 기능, UTP 조작을 포함한 15개 심볼이 일반 어셈블리에 없음을 확인했다. 개발 플래그를 준 실제 Windows D3D11 창에서 F3·F4를 입력했다. 후속 UI와 스케줄 보완 코드는 Development 컴파일 조건으로 제외된다.
- 4차 일반 배포 ZIP의 CRC, 214개 멤버와 Player 파일의 SHA-256 일치 및 승인 ZIP SHA-256을 확인했다. 기존 배포본, ZIP과 미추적 설계 PDF를 보존했다.

### 성능 계측 비교

산기슭 정지 장면의 모드별 120프레임 평균이다. Main은 대기를 포함하고, 할당은 B/frame, 다른 시간은 ms다. 메모리는 각 창이 보고한 Unity 사용 메모리 MiB와 관리 힙 MiB다.

| 피어 / 모드 | Frame | Main | GPU | GC | Canvas.BuildBatch | Unity / 관리 힙 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Host 꺼짐 | 16.88 | 16.70 | 13.81 | 2266 | 0.02 | 161.4 / 11.5 |
| Host F4 | 16.84 | 16.65 | 13.60 | 4016 | 0.02 | 162.0 / 11.4 |
| Host F3 | 16.88 | 16.69 | 13.77 | 2238 | 0.02 | 162.2 / 12.0 |
| Host 기록 | 16.92 | 16.70 | 13.70 | 2273 | 0.02 | 162.5 / 21.0 |
| Client 꺼짐 | 95.19 | 94.46 | 88.28 | 355 | 0.02 | 160.4 / 11.1 |
| Client F4 | 98.18 | 97.31 | 90.10 | 7378 | 0.03 | 161.3 / 12.0 |
| Client F3 | 107.28 | 106.39 | 100.29 | 1062 | 0.02 | 161.4 / 12.0 |
| Client 기록 | 73.79 | 73.57 | 69.88 | 1546 | 0.02 | 161.9 / 21.0 |

UI.Layout은 미계측이다. F4에서 두 피어의 할당이 함께 증가했고, 기록 모드 관리 힙에는 고정 프레임 버퍼가 포함된다. 같은 PC GPU 경쟁과 창 상태의 영향을 받은 단일 계측이다. 관측된 시간 차이는 도구의 독립 비용이나 Client 최적화 결과로 해석할 수 없다. 통과 범위는 대표 프리셋과 Spike이며 전체 프리셋, 장시간 누수 검증, 실제 피해 종류별 반복, 별도 PC 및 전체 월드·경기·E2E Relay는 포함하지 않았다. 직접 배치와 개발 상태는 사람 플레이테스트 및 완주 근거에서 제외한다.

실행 근거는 무시 경로 `Docs/Development/DeveloperTools/V1/devtools-09/`, `normal-audit.txt`, `playtest04-preservation.txt`다. 별도 Development Player `Builds/V3Developer-20261130-dbda71a/V3Gameplay.exe`는 사용자 지속 시험용으로 유지한다. 일반 Player 검증 사본은 임시 산출물이다.

## V3-PLAYTEST-04-R1

2026-11-30 KST 팀 내부 배포용이다. 빌드 시 HEAD, `origin/main`, 실제 원격 `main`은 모두 `7951c6b7c1043734dca8a3aa09770fb2050721e7`였다. 기존 Playtest 04는 `16000ed560e0ec5da21f507f8f828771075acb79`에서 빌드했다. 배포 확인을 기록한 후속 문서 커밋과 Player의 빌드 소스는 별개다.

| 배포 항목 | 확인값 |
| --- | --- |
| 일반 Player | `Builds/V3Playtest-04-R1-20261130-7951c6b/V3Gameplay.exe` |
| ZIP | `Builds/V3Playtest-04-R1-20261130-7951c6b.zip` |
| 크기와 파일 수 | 원본 231,926,104 B, ZIP 124,178,860 B, 원본 214개, ZIP 멤버 214개 |
| ZIP SHA-256 | `474c16fbf81ae5ac7a4e1cc23452fa81efb783e765552c164f3b2d580d0391c3` |
| EXE / 게임 어셈블리 SHA-256 | `f083b0e879a9298cdcf9933a8f3b4f2b013e13f7d3e51221fc0d756b79e28807` / `8d2bb3c81af13b03cc4a083211a02e5ff46ba2b8235ee2933bd0287b1339849c` |
| 빌드 | Unity 6000.3.27f1, StandaloneWindows64, BuildOptions.None, Mono, 기존 URP. V3Gameplay → LevelBlockoutV3. 기존 Library, Job Worker 1개, 빌드 종료 코드 0. |

- **생산 콘텐츠 PASS.** 소스 diff에서 V3-GRAPHICS-01(`faad4e9`), V3-TRAP-LIFECYCLE-01(`03d1dd0`), V3-GRAPHICS-02(`7951c6b`)와 공유 문서를 검토했다. 두 씬, 패키지 구성과 프로젝트 설정은 기존 Playtest 04와 동일하다. 실제 게임 어셈블리 IL에서 URP 렌더링 해상도, 그림자 아틀라스·거리·캐스케이드, FPS·VSync 및 v1 저장 읽기와 SSAO의 두 대체 파이프라인·렌더러 포함을 확인했다. 회랑에서는 파괴된 뷰 방어와 중복 반환 방지, Presentation 정리 및 Controller 콜백 해제, Mechanics 정리가 반영됐다. 기존 서버 함정·붕괴 복원 동작의 집중 검증은 [V3-TRAP-LIFECYCLE-01](#v3-trap-lifecycle-01)을 참조한다.
- **개발 기능 제외 PASS.** V3-DEVTOOLS-01 및 V3-PERF-CLIENT-01의 Development 관리 메뉴, 세션 조작, 배치·피해·보석·퍼즐·함정 제어, UTP 임페어먼트 적용, CSV 계측과 시험 운전자 진입점이 일반 게임 어셈블리에서 제외됐다. 씬의 transport 시뮬레이터 입력은 0이다. 게임 중 실제 F3·F4 입력과 개발 플래그로 부팅한 일반 Player에서 개발 UI는 표시되지 않았다. 일반 FPS 배지는 동작했다.
- **D3D11 일반 Player Relay smoke PASS.** ZIP을 해제한 일반 Player 두 개를 AMD Radeon(TM) Graphics에서 1280×720 창, Direct3D 11.0(level 11.1)으로 실행했다. 별도 Authentication 프로필과 생산 UI로 secure Relay(DTLS 기본값) 방 생성·코드 복사·참여, 한글 닉네임 입력(붙여넣기)·저장, Client 준비·Host 시작, 두 캐릭터의 왕로 스폰, 이동, V 시점 전환, M 지도 및 닫은 뒤 월드 렌더링, Esc 설정을 확인했다. Host의 확인 모달을 통한 정상 방 종료 후 Client의 종료 안내와 신규 방 참여가 통과했다. 양쪽 Player 종료 코드 0.
- **그래픽 및 기존 설정 PASS.** 높음 기본값, 낮음 67%/512/25m/1/SSAO 끄기, 중간 85%/1024/35m/2/높음, 높음 100%/2048/50m/4/높음, 사용자 지정 해상도·그림자와 SSAO 끄기·낮음·높음, 30/60/120/무제한, VSync 및 FPS 표시를 실제 UI와 저장값에서 대조했다. Host가 사용자 지정일 때 Client는 높음을 유지했다. Client를 낮음으로 바꾼 뒤에도 Host의 사용자 지정은 유지됐다. 시점별 FOV와 감도, 흔들림·연출 강도 및 음량 6개의 UI와 저장 동작을 확인했다. 사용자 지정 값과 한글 닉네임의 재실행 복원, v1 SSAO false→끄기 및 true→높음과 변경 시 v2 저장을 확인했다.
- **산기슭 짧은 적용 확인.** 같은 3인칭 위치에서 Host 창을 전경에 둔 상태로 최대 FPS 무제한, VSync 끄기를 유지했다. FPS 배지 순간 표본은 높음 70, 낮음 93이었다. 3D 월드의 선명도 차이가 보였고 창 해상도는 동일했다. 같은 GPU의 두 창과 포커스가 표본에 영향을 줄 수 있다. 반복 GPU 벤치마크는 [V3-GRAPHICS-01](#v3-graphics-01) 및 [V3-PERF-SSAO-01](#v3-perf-ssao-01)에 기록돼 있다.
- **패키지·보존 PASS.** ZIP 멤버 목록과 CRC, 압축 해제한 전 파일의 크기·SHA-256을 빌드 원본과 대조했다. Mono와 네이티브 런타임, 기존 고지 4건과 R1 한글 시작 안내를 동봉했다. Development 로그, DoNotShip 자료와 시험 도구는 제외했다. 검증 후 이전 일반 Player와 ZIP을 삭제했다. `Builds/V3Developer-20261130-7951c6b/`는 유지했다.
- **커버리지.** 실제 참가자 평가, 별도 PC 성능, 물리 IME 조합, 실제 1440p, 전체 성채 진행과 활성 회랑 종료의 직접 재현은 미검증이다. 전체 월드 회귀, 전체 자동 경기와 전체 E2E Relay는 최종 통합에 보류했다. 비시각 작업으로 공식 스크린샷 게시를 생략했다. 배포본과 검증 영수증은 Git 무시 경로 `Builds/`, `Docs/Development/FourthHumanPlaytest/V2/`에 각각 보관한다. [R1 참가자 안내](FourthHumanPlaytest.md)

## V3-PLAYTEST-04 · 4차 사람 플레이테스트 준비

아래는 원본 Playtest 04의 역사적 기록이다. 현재 배포 경로는 [R1](#v3-playtest-04-r1)을 참조한다.

2026-11-30 KST 팀 내부 배포용이다. 빌드 당시 로컬 HEAD, `origin/main`과 실제 원격 `main`은 `16000ed560e0ec5da21f507f8f828771075acb79`였다. 최종 게임플레이 커밋 `194d6332fdf7782a9d9636f80a50f87b9616c42e`부터 빌드 기준까지의 diff는 워크플로와 검증 문서 6개이며 `Assets/`, `Packages/`, `ProjectSettings/`와 빌드 도구는 동일하다. 이 결과와 [4차 참가자 안내](FourthHumanPlaytest.md)는 빌드 이후의 문서 변경이다.

| 배포 항목 | 확인값 |
| --- | --- |
| 일반 Player | `Builds/V3Playtest-04-20261130-16000ed/V3Gameplay.exe` |
| ZIP | `Builds/V3Playtest-04-20261130-16000ed.zip` |
| 빌드 설정 | Unity 6000.3.27f1 (672d562a42a7), StandaloneWindows64, AMD64 PE, BuildOptions.None, Mono, 기존 URP |
| 실제 그래픽 API | Windows 11 Pro 26300, AMD Radeon(TM) Graphics, 1280×720 창, Direct3D 11.0 feature level 11.1. 두 Relay 인스턴스에서 기존 자동 선택이 D3D11을 사용했고, 압축 해제본에서 `-force-d3d11` 부팅도 확인했다. 빌더의 D3D12 호환 런타임 파일도 유지했다. |
| 실제 빌드 씬 순서 | `Assets/Game/Gameplay/Scenes/V3Gameplay.unity`, `Assets/Game/Level/Scenes/LevelBlockoutV3.unity` |
| 크기와 파일 수 | 패키지 입력 231,911,193 B, ZIP 124,172,851 B, 실제 파일 214개, ZIP 멤버 214개 |
| ZIP SHA-256 | `928bbf93d94cf9e6f296b8619b721a22d4a122d8c85f5793120a9d407288c83e` |
| EXE / 게임 어셈블리 SHA-256 | `f083b0e879a9298cdcf9933a8f3b4f2b013e13f7d3e51221fc0d756b79e28807` / `e48e02089b1422b1024cafb38a64ca45227e281ce4cc63988231fb89ce67bebe` |

- **L0 생산 참조 PASS.** 승인된 씬과 패킹 목록에서 DeepGullies `ConnectedRidgeline`, FinalPolish `MountainBlend`, 회랑 팔레트 및 하수도 메시·물 재질·물방울, 저장된 동쪽 공터 통로와 석조 경계를 확인했다. 게임 어셈블리와 생산 바인딩에서 이전 사람 피드백이 반영된 막대·손 그립과 등반, 다리 건설·복로 붕괴, 공동·개인 뗏목, 왕로 A/B와 실제 키패드, 지하 협동과 봉인, 보석·Return·PvP를 대조했다. 회랑 200타일, 함정 7종, 일정·바닥·원격 피해, 20/25/35/40% 밀도 목표, 쓰리 아웃과 입구 체크포인트, 하수도·12문양 공유 해금·오염수 0.85배, 시점·설정·HUD·지도·재입장·재경기의 생산 경로를 확인했다. 두 저장 복로 레이아웃과 세 성채 소켓이 활성 바인딩에 쓰이며, 해당 분기는 기존 출구를 차단하고 기존 복로 함정·하수도를 생성하지 않는다. 왕로 이후 동작 범위는 [TRAP-07](#v3-trap-07--집중-통합-검증)과 [TRAP-FOLLOWUP](#v3-trap-followup)의 집중 결과를 따른다.
- **일반 Windows 빌드 PASS.** 기존 Library에서 `-batchmode -quit -force-d3d11 -buildTarget Win64 -projectPath D:\MyGame -executeMethod TwinEdge.Gameplay.Editor.GameplayFoundationSetup.BuildPlaytestPlayer`를 사용했다. `TWIN_EDGE_V3_BUILD`를 위 배포 폴더로 지정했다. Unity 빌드 결과 Success, 프로세스 종료 코드 0이다.
- **일반 Player의 개발 진입점 검사 PASS.** Mono.Cecil로 실제 `Assembly-CSharp.dll`, `Unity.Netcode.Runtime.dll`의 타입, 멤버와 IL을 확인했다. 게임의 Development Relay 운전자, 강제 피해·위치·보석·해금·Phase 전환, 고정 시드 주입, F3 진단, Showcase와 기타 게임 fixture 진입점은 없었다. NGO에는 사용 중단된 호환 심볼이 남고, 일반 Player의 transport 구성에는 시뮬레이터 설정·적용 호출이 없다. 과거 산악 실험용 MonoBehaviour는 어셈블리에 남지만 배포 씬에 바인딩되지 않고 시작 훅이 없다. 실험 씬은 빌드 씬 목록에서 제외됐다. Unity의 Performance Testing 패키지가 빌드 버전과 기본 설정 메타데이터 두 건을 직렬화했고, 시험 어셈블리, 실행 결과 및 로그는 분배 파일에 없다.
- **L3 일반 Player smoke PASS.** 동일 PC에서 두 1280×720 창의 생산 UI와 Windows 입력으로 진행했다. 메인 메뉴에서 서로 다른 한글 닉네임 입력, 실제 Relay 방 생성·코드 복사·붙여넣기·참여, Client 준비·Host 시작, 카운트다운, 왕로 최초 스폰, WASD 이동과 달리기, `V`로 두 시점, `Esc` 경기 메뉴, `M` 전체 지도와 닫은 뒤 월드 렌더링을 확인했다. 플레이 중 두 FOV와 두 감도, 흔들림·연출, 여섯 음량 슬라이더를 각각 변경해 UI 값을 확인했다. 포커스와 마우스 캡처 상태에서 `F3`를 눌러 개발 UI 미노출을 확인했다. Host의 방 나가기 확인 후 Client의 방 종료 안내와 새 Relay 방 참여도 통과했다. 압축 해제한 실행 파일을 다시 열어 마지막 한글 닉네임이 복원됐다. 일반 조작 범위의 테스트이며 별도 PC, 물리 IME 조합 또는 믹서 출력 계측을 수행하지 않았다.
- **패키지·고지 PASS.** ZIP 멤버 목록과 CRC를 검사하고 일시 해제한 214개 전체 파일을 원본 크기와 SHA-256으로 대조했다. EXE, UnityPlayer, Mono, 게임 데이터, 네이티브 플러그인과 런타임, 한글 시작 안내, Noto Sans KR OFL, 오디오 출처와 CC0 전문을 동봉했다. 출처 문서에 프로젝트 합성 `SewerDrips.wav`가 기재돼 있다. 패킹된 KayKit `dungeon_texture.png`의 Git blob `3c36806274363fbe9edb04e8e4d2b46287778418`을 기존 감사와 대조하고 `KayKit-Notice.txt`에 Kay Lousberg와 해당 릴리스 CC0 고지를 넣었다. 팀 원본·파생 에셋의 공개 배포 권리 감사는 보류한다. [KayKit 제공자 고지](https://github.com/KayKit-Game-Assets/KayKit-Dungeon-Remastered-1.0/blob/b0ca9bd96a8072ab36a3a5464f00ed1e06a16d07/LICENSE.txt)
- **보류 범위와 보존.** 2·3·4차 실제 참가자 제출, 별도 PC, 1440p, 사람의 회랑 회피·하수도 선택·경고음 청취와 장시간 성능은 미검증이다. 지연 시 짧은 전조와 붕괴 시점 차이·원격 피해 지연은 이전 집중 표본이며, 공중 막대 1인칭 가림과 간헐적 다리 회귀도 안내서의 관찰 항목이다. 전체 월드, 전체 자동 경기와 전체 E2E Relay는 최종 통합에 보류했다. 공식 캡처는 비시각 작업이라 생략했다. 이번 빌드·smoke 로그, 임시 캡처, 어셈블리 검사와 ZIP 해제 검증은 Git 무시 경로 `Docs/Development/FourthHumanPlaytest/V1/`을 사용했다. 공유 결과 기록 후 임시 자료를 정리하고 무시되는 `Builds/`의 일반 Player 폴더와 ZIP을 남겼다. 공유 문서는 Git 추적 대상이다.

## V3-WORKSPACE-CLEANUP

검증 기준 소스는 `194d6332fdf7782a9d9636f80a50f87b9616c42e`다. 메인 프로젝트의 기존 Library를 사용한 Windows Unity 6000.3.27f1 D3D11 배치 에디터에서 스크립트 컴파일을 통과했다. `TwinEdge.Levels.Editor.TrapCorridorReviewV3.ValidateSaved`와 `TwinEdge.Levels.Editor.SewerReviewV3.ValidateSaved`는 모두 종료 코드 0과 PASS를 기록했다. 두 명령은 저장 레이아웃과 CharacterController를 사용하는 국소 검사다.

V3-PLAYTEST-04 Player와 공식 캡처는 제작하지 않았다. 사람 플레이테스트, 전체 월드, 전체 경기와 전체 E2E Relay 검증은 기존 보류 상태다.

## V3-PRES-02 · 메뉴와 온라인 대기실

검증 기준은 `fe1db9774fc41ebd85a4db1627aa91dd19bbba11`의 작업 트리다. 선택적 로컬 증거는 무시되는 `Docs/Development/Presentation/V2/`에 둔다.

| 범위 | 결과 | 근거 |
| --- | --- | --- |
| Unity 6000.3.27f1 D3D11 Editor | PASS | `check-03.log`에서 1280×720, 1600×900, 1920×1080, 2560×1440의 메인 메뉴, 방 참여 오류, 대기실과 로딩을 검사했다. 대기실 fixture에서 같은 폭의 슬롯, 두 RenderTexture, 미리보기의 Animator와 자원 해제, Collider·NetworkObject·AudioListener·게임 입력 컴포넌트 부재를 확인했다. 공통 입력과 페이드도 통과했다. |
| Windows D3D11 Development Player와 Relay | PASS | `build-05.log`와 `verified05-run.txt`에서 실제 창의 버튼과 필드를 조작했다. 방 생성 요청 연타, 코드 복사·붙여넣기, 두 닉네임과 포트레이트, 자동 왕로 시작과 정상 스폰, Client 퇴장·수동 재입장, 새 NGO ID의 슬롯 1과 망토 복원, Host 방 종료를 확인했다. 초기 후보에서 새 방 생성과 퇴장 복귀도 확인했다. |
| 대기실 시각 및 오류 분류 | PASS | Host 실시간 대기실의 망토 배정 대기와 실제 배정 상태를 캡처했다. 양쪽 스폰 및 수동 재입장 화면에서 망토 색상이 일치했다. 로컬 형식 오류와 서비스 문자 제한, 제3 Player의 정원 초과, 방장의 퇴장으로 닫힌 방을 각각 확인했다. `provider-03.log`의 직접 SDK 진단은 실제 창 조작 검증과 구분한다. |
| 물리 키보드 Windows 한국어 IME | PASS | `build-04.log`의 Windows D3D11 Player에서 사용자 확인으로 조합 중 표시, Backspace 삭제, Enter 확정, Ctrl+V 붙여넣기를 모두 확인했다. 별도의 OS 키 주입 결과는 수동 확인과 구분한다. |
| 공식 캡처 | 소스 게시 후 수행 | 원격 main과 일치하는 클린 체크아웃에서 월드 세트와 실제 Player 화면을 캡처한다. 출처와 파일 목록을 캡처 영수증에 기록한다. |

2차 사람 플레이테스트는 기존 패키지로 두 테스터를 기다린다. 전체 경기, 전체 E2E Relay와 월드 통합 검증은 최종 통합으로 보류한다.

## 전체 경기 자동 완주 기록

Unity 6000.3.27f1 Windows Development Player 두 프로세스가 실제 Relay를 사용했다. 두 회차 모두 정상 스폰에서 출발한 뒤 공동 봉인·보석 픽업·복로·결승을 통과했다.

| 회차 / Build | 코드 기준 | 결과 |
| --- | --- | --- |
| Run16 / FullMatchBuild16 | 전체 경기 통합 기준 ce0760012b72014167853d7a96a3fa3ed927fae4. Build15 Player 데이터에 Development 스크립트 빌드 적용. | Finished, 승자 0, Host Victory / Client Defeat, 2,545.908초, 리스폰 0/0, 종료 0/0 |
| PlaytestFinalFull / V3PlaytestDevelopmentFinal | 플레이테스트 개선 기준 c4b6e942d7102dc532dab0c3d87c2ebd5bccf61a. Development Windows 빌드로 재생. | Finished, 승자 0, Host Victory / Client Defeat, 2,551.247초, 리스폰 0/0, 종료 0/0 |

| 과거 빌드 | Assembly-CSharp.dll SHA-256 |
| --- | --- |
| FullMatchBuild16 | 92b71e149c8edb225cc10b86f9f6d01ad1c38f2c4fbba1e011708d088d0222dc |
| V3PlaytestDevelopmentFinal | 415ac2d79348726bc417a0101d837ad1d68885589412c3e70890ac77bd2115cb |
| V3Playtest (일반 Windows) | 6a4bd814f1bb3282efcf8896dc34cdfde30e5d9c5aca350bc2f9773d830cb40f |

코드 기준은 검증된 구현과 연결되는 Git 버전이다. 과거 두 바이너리의 바이트는 위 해시로 식별한다. Build16의 소스 해시 목록 16개 중 14개가 줄바꿈 차이를 허용했을 때 ce07600과 일치한다. 두 파일은 다르므로 해당 커밋의 체크아웃만으로 같은 DLL을 재현한다고 볼 수 없다. 소스 해시 목록, 두 Development Player 및 관련 원본 로그는 로컬 외부 백업에 보존했다. 동작을 재현하려면 [빌드 및 Relay 재생 절차](PlaytestGuide.md#development-build-and-automated-relay-checks)를 사용한다. 역사적 Build16의 스크립트 전용 갱신에는 먼저 Build15 Player 데이터가 필요하다.

## 주요 회귀와 결함 기록

- Finish16은 보석 없는 Client의 선행 진입을 거부하고 Host의 실제 진입을 승인했다. 양쪽 Finished와 454.441초가 일치했다.
- 최종 Development 회귀에서 Foundation, 막대·다리 연결 끊김, 강 복구, 성채 재접속, 산악 R 입력, PvP 및 보석 수명주기를 확인했다.
- 초기 지연·손실 검사에서 Host의 원격 위치 복제 검사가 한 번 실패했다. 빌드와 플레이를 분리한 기준/최종 지연·손실 회차는 통과했다. 초기 실패 원인은 미확정이다.
- 일반 Player의 Windows 데스크톱 시험은 실제 Relay 생성·참가·시작·Client 재입장·Host 종료·재생성, 마우스 캡처와 Escape를 확인했다. 개발 전체 재생이 일반 Player에서 빠지는 것도 검사했다.
- 완주 과정에서 발견한 산악 피어 진행 장벽, Big summit 체크포인트 이름 비교, 강 재생 초기화, 복로 단계 전환 및 결승 후 종료를 보완했다. 플레이테스트 개선에는 E 입력 소비, 개발 패널 입력, 카메라 충돌 검사 버퍼, HUD 착지 판정 간격이 포함됐다.

## 성능 표본

Windows 11, Ryzen 7 4700U/Radeon, D3D11 1024×720, 같은 PC의 두 Development Player가 실제 Relay로 통신했다. GC는 누적 할당, RTT는 약 5초 간격 표본이다.

| 회차 | 평균 FPS Host / Client | 누적 GC MiB Host / Client | RTT p50 / p95 / 최대, Host와 Client |
| --- | --- | --- | --- |
| Run16 | 59.6 / 59.6 | 1,000.71 / 149.44 | 150/184/2792 ms, 150/183/2791 ms |
| PlaytestFinalFull | 59.1 / 59.4 | 993.64 / 144.94 | 151/184/881 ms, 150/184/757 ms |

Run16 왕로 산악은 약 905초와 Host 누적 GC 707.67 MiB를 기록했다. 최대 프레임 GC는 Run16 두 피어 1.76 MiB, 최종 회차 Host 0.43 MiB / Client 0.32 MiB였다. 캡처 빈도와 Relay 표본 조건이 다르므로 RTT 및 FPS 변화의 원인은 확정할 수 없다. CPU/GPU·물리 마커 및 RPC/NetworkVariable 바이트의 완주 전체 수집은 범위 밖이었다.

## 프로젝트 정리 후 재검증

`c4b6e94`에 정리 변경을 적용한 별도 새 클론을 Unity 6000.3.27f1로 임포트했다. C# 컴파일, Build Settings의 V3 두 씬 로드, 저장 씬·프리팹 GUID 대조와 애니메이터 확인이 통과했다. V3 씬의 누락 스크립트는 0개였다. URP Volume/Renderer의 기존 미해결 GUID 11개는 정리 전후 동일했다. 새 일반 빌드 패킹에 KayKit 던전 텍스처가 포함됐다.

| 정리 후 재생성 | Assembly-CSharp.dll SHA-256 |
| --- | --- |
| 일반 Windows Player | 65a85e4592bff2d4738cc5ed51ea76c9605d952b6e84bd9d330e1e96004eaf37 |
| Development Windows Player | 1067980089b932e0d05fa0600dea6616fc71a930004c1f0e9e2b0933254035b2 |

- 보존한 일반 Player와 재생성한 일반 Player에서 각각 실제 Relay 방 생성, 참가, 시작, Client 재입장, Host 종료 및 새 방을 검증했다. 실제 Windows 입력으로 마우스 캡처와 해제를 확인했다.
- 새 Development Player는 Foundation, 보석 수명주기, 성채·지하, PvP·결승, 복로 R 입력을 검증했다. 성채·지하에서 두 피어가 퍼즐, 공동 봉인, 보석 E, 함정 복로와 하수로 재접속을 통과했다.
- PvP 첫 회차는 Client 던지기 이동 거리 검사에서 중단됐다. 같은 바이너리를 단독으로 재실행해 타격·잡기·저항·던지기, 보석 탈취, 보석 없는 플레이어 거부와 Client 승리를 양쪽에서 확인했다. 초기 실패 원인은 미확정이다.
- 왕로 연속 막대 계획과 복로 9구간 `Route.json`을 현재 에셋에서 다시 생성했다. 42분 전체 경기를 정리 후 다시 실행하는 대신 위의 구간 회귀를 실행했다. 이 절의 검증은 동일 PC의 두 프로세스에서 수행했다.

## 2026-11-22 산악 재개 상태

- `V3MountainCandidate9`에서 산악 32m 막대 Relay를 재검증했다. Host와 Client의 종료 코드가 모두 0이고, 양쪽이 `GameplayCheckpoint_Big summit`에 도착했으며 역할 교대 9회를 기록했다.
- 같은 Candidate 9에서 전체 경기 회차는 산악을 통과한 뒤 다리 공급 지점에서 중단됐다. 별도 Candidate 9 다리 회차도 양쪽 모두 두 입력 목재 운반의 12초 제한을 통과하지 못했다.
- 보존한 `V3Development` Assembly-CSharp.dll 해시 `0FD3C2C7596D0D69C768823F46FAFBF61810DB0402C5BF3B5209B469106CD8C0`로 다리 격리 회귀를 다시 실행했으며, 양쪽 종료 코드 0과 외곽/복로 붕괴 다리 통과를 확인했다.
- Candidate 9 assembly 해시는 `440B8BD50CAFEF9FC642875C0F21CF5034F2920EF352E63E8488ECC17B402FD5`다. 기존 정상 바이너리와 후보 소스의 다리 동작 불일치가 확인되었으며, 새 Development Candidate 빌드 생성은 execute-method 호출이 종료 코드 1로 차단돼 완료하지 못했다.

## 2026-11-22 V3 산악과 월드 최종 검증

- Windows D3D11에서 두 Development Player가 실제 Relay로 연결됐다. 정상 스폰과 자동 시작부터 동쪽 산악 경로, 다리 목재 13개, 협곡과 공동 뗏목, 성채, 지하 공동 봉인과 실제 보석 획득, 개인 뗏목, 붕괴 다리, 개인 발사 9회씩, 결승까지 한 세션으로 완료했다.
- 양쪽 Finished, 종료 코드 0/0, 리스폰 0/0이다. 두 피어의 승자와 보석 소유자는 Host(ID 0)이고 서버 타이머는 2687.190408732537초다. 정상 경로에는 순간이동과 강제 Phase 전환이 없다. `V3CastleReplayFull2`의 Development Assembly-CSharp.dll SHA-256은 `7659744372651E80303CFE102C802240A69ADCA93092D773CBC411730F7E417B`다.
- 성채 보행 격리는 Host 33°와 Client 137°로 정문, 네 퍼즐 방, 키패드, 지하 문턱을 통과했다. 성채·지하 격리와 최종 후보의 다리·결승 및 협곡·하부 부두 격리도 각각 종료 코드 0/0을 기록했다. 이전의 Tuned 연속 계획 6개와 동쪽→중앙→동쪽 Relay 증거를 재사용했다.
- Unity 6000.3.27f1에서 두 V3 씬과 일반·Development Windows 빌드를 검증했다. 두 씬의 누락 스크립트는 0개다. 이전 감사와 같은 URP Volume/Renderer GUID 11개가 남아 있다. 일반 Player의 Assembly-CSharp.dll SHA-256은 `0523FA5FD29A216E9141834C3863BB4BA8FAE054645AE669D5C7F544FCD7FCDD`다.
- 협곡·강 렌더 표면과 기존 충돌 메시의 이음부를 대조했다. D3D11에서 다리 아래 깊이, 강변 암벽, 성채 표식과 석재, 지하 발광 용암을 확인했다. 강의 플레이 구간 고저차는 10m다.

## 승인된 DeepGullies / FinalPolish 산악

- 승인 결과의 소스 기준은 `6498cd4`다. 원격 `main`과 일치하는 깨끗한 체크아웃에서 Editor D3D11 공식 캡처 14장(1800×1200)을 푸시 이후 게시했다. 로컬 `Screenshots/`의 파일명은 해당 커밋을 가리킨다.
- DeepGullies 저장 메시의 구조, 렌더 메시와 MeshCollider 참조 일치 및 첫 막대 교차 구간의 보행 분리를 확인했다. 산악 정적 검사에서 29개 지점의 방향 연결 94개와 착지 지지 표본을 대조했고 연속 계획 4개가 통과했다.
- 앞선 Windows 격리 Relay에서는 양쪽이 정상 스폰에서 서쪽 선반을 경유해 Big Summit에 도착했다. 별도 복로 격리에서는 개인 발사를, 산기슭 격리에서는 스폰 카메라와 Trail Entrance까지의 이동을 확인했다. Revision 2에서는 기록된 Relay 좌표를 사용해 양쪽 각각 막대 운반 109구간과 지표 표본 12,962개를 Collider에서 대조했다. 이 Windows 실행 및 기록 대조는 앞선 후보의 검증이다.
- 승인된 FinalPolish는 DeepGullies 메시와 두 저장 씬을 그대로 사용한다. Unity D3D11에서 Forward+ 조명, 셰이더 컴파일, 재질 및 텍스처 참조, 씬 재개방, 산악 서브메시와 재질 슬롯 각 1개를 확인했다. 비산악 대조 프레임은 픽셀 단위로 일치했다.
- 피드백 02에서 DeepGullies 메시와 FinalPolish 재질을 함께 패킹한 Windows Development Player를 D3D11 격리 Relay로 확인했다. 최종 통합에서는 최신 월드의 지형, 충돌 및 D3D11 화면을 확인한다.
- 선택적 로컬 증거는 `Docs/Development/Level/V3/MountainRedesign/Verification.md`와 그 아래 `RidgelineReview/DeepGullies/FinalPolish/Verification.md`에 있다.

## V3 플레이테스트 피드백 1 · 체크포인트와 복구

- 11월 22일 로컬 `V3Playtest`의 실행 파일, 어셈블리, 패킹된 씬을 포함한 7개 파일 해시가 당시 일반 Player 빌드 기록과 일치했다. `3805710`은 추정 소스이며, 이번 변경은 원격과 일치한 최신 `main` `97611f3`에서 시작했다.
- Unity 6000.3.27f1 Windows Development Player에서 같은 PC의 두 프로세스로 격리 Relay를 실행했다. 왕로 막대의 실제 충돌과 복로 다리의 발판 붕괴 및 낙하로 새 복구 위치를 검증했다. 성채 지하문은 왕로와 복로 양쪽에서 체크포인트 복제 및 슬롯별 복구를 확인했다.
- 실제 공동 봉인과 보석 획득으로 복로 제단 복구 지점을 설정했다. 지하문 복구 후에도 복로, 성채 관문 및 열린 봉인이 유지됐다. 성채 함정의 두 번째 피격은 복로 지하문 복구를 사용했다. 기존 Big summit과 뗏목 복구, 보석의 구간별 재배치·재획득 회귀도 통과했다.
- 격리 Relay 6개 사례가 양쪽 종료 코드 0으로 완료됐다. 성채 재접속 후 양쪽 출구 통과도 확인했다. 일부 격리 테스트는 구간 배치, 단계 설정 또는 사망 호출을 검증용으로 사용했다. 선택적 로컬 기록은 `Docs/Development/CheckpointRecovery/V1/Verification.md`에 있다.

## V3 플레이테스트 피드백 4·5 · 카메라 기준 조작과 달리기

- 원격과 일치한 `main` `7f16d56`에서 시작했다. Unity 6000.3.27f1 Windows Development Player를 빌드하고 같은 PC의 두 D3D11 프로세스로 실제 Relay를 실행했다. `cameraControls`에서 양쪽 종료 코드는 0이었다. Development Player의 `Assembly-CSharp.dll` SHA-256은 `6439fd9414552eb68c26fd237d453840953194c6202f42ec4e78d16faf7842cb`다.
- 두 피어 각각 방위 0°·90°·180°·270°와 기울기 −25°·65°에서 WASD 32개 조합을 확인했다. 평지 시험장에서 걷기 3.500m/s와 달리기 8.400m/s를 실측했다. 기존 V3 달리기 기준인 5.6m/s의 1.5배다. 점프 상승 1.436m와 착지, 두께 0.2m 벽 앞 정지, 서버 스태미나 소모·회복, 로컬·원격 Run 애니메이션과 양쪽 최종 위치 복제를 확인했다.
- 저장된 시작 봉우리에서 서로 다른 카메라를 쓰는 축 담당의 수평 이동과 회전 담당의 A/D 방향 반전 및 W/S 고도를 확인했다. 회전 중 고정 축과 32m 길이가 유지됐다. 시험장과 막대 그립 접근의 시작 위치는 테스트에서 배치했다. 사람 조작감과 발 미끄러짐은 이 자동화로 평가하지 않았다. 선택적 로컬 기록은 `Docs/Development/CameraControls/V1/Verification.md`에 있다.
- 같은 빌드의 `poleRecovery`와 `bridgeDisconnect`도 양쪽 종료 코드 0으로 통과했다. 막대에는 기존 입력 검증과 충돌 복구를, 다리에는 두 피어의 협동 운반·회전과 연결 끊김 후 복구를 확인했다.

## V3 플레이테스트 피드백 3·6 · 왕로 막대

- Unity 6000.3.27f1 Windows Development 빌드에서 승인된 DeepGullies 지형과 FinalPolish 재질을 함께 사용했다. D3D11 실제 Relay의 `cameraControls`와 `poleRecovery`는 각각 양쪽 종료 코드 0을 기록했다. 최종 Development Player의 `Assembly-CSharp.dll` SHA-256은 `79B599526EB3F7042B41E87E670304B2C9783BA2806C77D314CA64E4ACFFE195`다.
- 시작 봉우리에서 카메라 기준 Pivot WASD, 보행 3.500m/s, 달리기 8.400m/s 및 스태미나 소비를 확인했다. 공중에 있는 Orbit 끝점도 두 피어에서 32m 길이를 유지하며 함께 이동했다. 몸통 중앙만 가로막은 시험에서는 예전 막대 캐스트가 장애물을 감지했고 새 규칙으로 회전이 계속됐다. 실제 캐릭터 캡슐 충돌은 실패와 개별 복구를 일으켰다.
- 저장 콜라이더의 기존 방향 연결 94개를 모두 보존하고 9개를 추가했다. 추가된 9개 호에서 이전 막대 쿼리가 실제 암석을 감지하는 위치를 기록했다. 승인 경로 4개와 대표 경로 3개의 연속 계획이 통과했다. 경사 45° 이하의 지형 연결 검사에서 시작 봉우리와 주 능선 및 Final 사이의 보행 분리가 유지됐다. 선택적 로컬 기록은 `Docs/Development/CooperativePole/V1/Verification.md`에 있다.
- 동쪽 경로의 첫 착지에서는 높이 차이 4.122m인 두 봉우리에서 실제 지형 지지를 유지했다. 막대 몸통이 시험용 장애물과 겹쳐 있는 동안 착지, Pivot 이동, 역할 교대가 통과했다. 이동 뒤 양쪽 끝점 간격은 32.000m였고 두 피어의 끝점 좌표는 일치했다. 경계 메시 29개가 생성됐고 표시용 Collider는 0개였다. 첫 착지의 두 플레이어 카메라에서 황토색 경계 표시를 확인했다.
- 같은 빌드의 동쪽 산악 격리 Relay에서 그립 위치에 배치한 뒤 정상 이동과 RPC로 264개 동작과 역할 교대 9회를 완료했다. 두 피어가 모두 Big Summit 체크포인트에 도착했다. 그립 해제 후 검증용으로 외곽에 배치한 Host는 일반 중력으로 낙하해 해당 체크포인트로 복구됐으며 Client 위치는 유지됐다. 두 프로세스 종료 코드는 0이었다.

## V3 플레이테스트 피드백 7·26 · 산악 라운딩과 착지 예측

- 저장된 DeepGullies의 렌더러와 MeshCollider가 같은 메시를 공유한다. 기존 삼각형과 X/Z 좌표를 보존했고, 29개 봉우리에서 기존 유효 지지 표본 62,448개를 모두 유지했다. 유효 지지 표본의 최대 높이 변화는 0.2mm였다.
- 기존 방향 연결 103개와 승인·대표 연속 계획 7개를 확인했다. 경사 45° 이하의 면 연결에서 최초 스폰과 Start 사이의 접근로가 유지됐고 둘 다 작은 봉우리와 Final부터 분리됐다. 서쪽 침식 홈 중심부의 정점 148개는 높이가 같았다.
- Windows D3D11 격리 Relay의 동쪽 막대 경로에서 두 피어가 모두 264개 동작과 역할 교대 9회를 거쳐 Big Summit에 도착했다. 첫 착지에서 높이 차이 4.130m인 두 봉우리의 지지를 유지한 채 함께 이동했다. 막대 길이는 32.000m였고 이동 후 두 피어가 같은 끝점 좌표를 받았다.
- 최종 Windows Development Player에서 두 피어가 각자의 R 충전 링을 확인했다. 방향 8개, 발사 고도 3개, 충전량 3개의 조합에서 지지 가능한 접촉, 위험 접촉, 예측 보류가 모두 나왔다. R 해제·Esc·리스폰으로 표시가 사라졌고, 예열 후 예측 계산 20회의 관리 힙 할당 측정값은 피어당 0바이트였다.
- 최종 빌드의 격리 Relay에서 양쪽 모두 Final에서 Start까지 복로 9구간을 착지했고 종료 코드는 0/0이었다. 18회 모두 예상 봉우리와 실제 봉우리가 일치했다. 착지 위치 오차는 0.080–0.108m였다. 최종 `Assembly-CSharp.dll` SHA-256은 `4E94BC4E82B53051DF52180B35B5F083F5DCC9A770B0E730B203D783C03B5D14`다. 선택적 로컬 기록은 `Docs/Development/MountainGeometryLaunch/V1/Verification.md`에 있다.

## V3 플레이테스트 피드백 8·9·10·11·27 · 플레이어 외형과 PvP

- Unity 6000.3.27f1에서 저장된 V3 캐릭터 프리팹 및 씬 검증을 통과했다. Windows D3D11 Development Player의 격리 Relay에서 두 피어가 머리 위 메시 제거와 캡슐 유지, 서로 다른 망토 색과 양쪽 표시 일치를 확인했다. 리스폰과 잡힌 상태에서의 연결 해제 후 새 NGO ID로 재접속해도 같은 슬롯의 색상을 복원했다.
- 기존 main의 거리 2.650m를 3.445m로 조정했다. 평지에서 3.425m 타격은 성공하고 3.465m, 후방, 벽 너머 및 자기 타격은 거부됐다. 기록된 서버 타격은 공격 자세의 접촉 시각에서 0.004초 뒤에 발생했고 두 피어에서 후속 자세와 피격 반응을 관찰했다.
- 잡기 중 보행 3.500m/s, 달리기 8.400m/s를 측정했다. 양쪽 피어에서 잡힌 자세와 달리는 잡기 자세를 확인했다. 잡는 플레이어의 카메라는 상대 위로 시점을 확보했고 시험용 벽 앞에서 멈췄다. 저항, 던지기의 벽 충돌, 스태미나 고갈 및 회복, 보석 보호 시간·드롭·탈취 및 동시 픽업 회귀가 통과했다.
- 별도 `cameraControls` 회귀에서 카메라 기준 이동, 스태미나 달리기, 점프, 막대 보행·달리기, 공중 회전 담당을 둔 이동과 양쪽 위치 복제를 확인했다. 최종 `contest`, `contestLifecycle`, `cameraControls`의 종료 코드는 각각 0/0이었다.
- 같은 PC에서 실행한 자동 피어와 스테이션 배치에 한정된다. 최종 Development Player의 `Assembly-CSharp.dll` SHA-256은 `3F577FFECFFEBF38066457B5671E119FFD274FEDCA14B5969F492CF86879CC41`다. 선택적 로컬 기록은 `Docs/Development/PlayerAppearancePvP/V1/Verification.md`에 있다.

## V3 플레이테스트 피드백 2·25 · 붕괴 다리와 직선 계단

- Unity 6000.3.27f1 Windows D3D11 Development Player의 `bridge`와 `canyon` 격리 Relay를 같은 PC의 두 피어로 실행했다. 두 회차 모두 종료 코드 0/0이다. 검증한 `Assembly-CSharp.dll` SHA-256은 `CFCFB0380F76016ADD46859BCF34697BC62F89A7531406C8A9DE00FE7AAE25D0`다.
- 다리에서 4칸 대기, Host 3칸과 Client 반대 방향 2칸, 직접 접촉을 검증했다. 전조 중 지지가 남고 이후 두 피어의 렌더러와 Collider가 제거됐다. 범위 밖 높이와 옆길은 판정에서 제외됐다. 두 피어의 제거 개수와 판자 목록이 서버의 선택과 일치했다. 붕괴 후 추락은 협곡 쪽 다리 진입 체크포인트에서 복구했고 제거 상태가 유지됐다. 두 피어는 목재 13회 설치와 왕로 횡단, 복로의 일반 점프 28회와 달리기 점프 6회를 각각 완료했다.
- 저장 씬의 계단 및 난간 렌더·Collider 공유, 하류 수로 표본과 다리·부두 접합부를 확인했다. 30·60·120fps의 CharacterController 재생에서 3.5m/s 보행과 8.4m/s 달리기로 양방향을 통과했다. 격리 Relay에서 Host는 왕로 하강을 보행, 복로 상승을 달리기로 완료했고 Client는 반대로 완료했다. 계단에는 점프 입력을 사용하지 않았다.
- 격리 회차는 초기 위치와 단계 전환을 테스트에서 설정했다. 전체 월드와 전체 경기는 최종 통합으로 보류했다. 선택적 로컬 기록은 `Docs/Development/BridgeStairway/V1/Verification.md`에 있다.

## V3 플레이테스트 피드백 12·13·24 · 강과 뗏목

- 기준 main `5109724`의 왕로와 복로는 장애물 10개를 공유했다. 같은 강 구간에 5개를 추가해 각 단계가 15개를 복제한다. 암초 3→5, 유목 2→3, 물고기 2→2, 악어 1→2, 소용돌이 2→3이다.
- 저장된 수로의 표본 372개, 양쪽 부두의 건식 접근, 뗏목 3척의 정박 위치와 공동 뗏목 폭의 장애물 회피 경로를 확인했다. 하류 부두 쪽 협곡 계단은 30·60·120fps의 CharacterController 검사에서 보행·달리기로 양방향 통과했다.
- Windows D3D11 격리 Relay의 `river`에서 두 탑승자가 공동 뗏목으로 상류 부두에 도착했고, 복로에서는 A/D로 장애물을 우회해 두 개인 뗏목이 하류 부두에 도착했다. 각 단계에서 두 피어의 장애물 개수가 15개였다. 복로 무입력 이동과 저장 수면의 UV 및 셰이더를 대조해 물리 유속과 수면 스크롤이 하류 방향임을 확인했다.
- `riverRecovery`에서는 공동 뗏목 5회, 개인 뗏목 3회의 실제 암초 피해와 선체 플래시를 양쪽에서 확인했다. HUD는 피해를 입은 뗏목의 탑승자에게만 강조됐다. 쿨다운 중 접촉은 새 피격 표시를 만들지 않았다. 임계치 복구, 다른 뗏목의 상태 유지와 재접속 검사도 통과했다.
- Unity 6000.3.27f1 Development Player, 같은 PC의 실제 Relay 두 프로세스에서 두 케이스 모두 종료 코드 0/0이었다. `Assembly-CSharp.dll` SHA-256은 횡단 `737CCC737A176DBB0243D26DD396EBB64EEF41135B68621DF8CDC8D9203D5845`, 복구 `1DF269EF3A6E82B97D2A9ACB9E50D99A4DC559DDEE2C39307DC8571C5AFFCEA1`다. 복구에서는 시험용 암초를 사용했다. 이후 변경된 재생 경로는 횡단에서만 쓰인다. 선택적 로컬 기록은 `Docs/Development/RiverRaft/V1/Verification.md`에 있다.

## V3 플레이테스트 피드백 14–19 · 성채 환경과 퍼즐 UX

- 최종 저장 씬에서 안뜰·지하문 입구·계단 접합부와 동굴 진입부의 겹치는 바닥 면을 정리했다. 기존 Collider 직렬화 레코드 914개와 체크포인트 관련 레코드 3개가 기준 씬과 일치했다. Unity 6000.3.27f1 D3D11 Editor에서 저장 씬 검증과 통로 다섯 시점의 차폐 검토를 통과했다.
- 같은 Windows PC의 D3D11 Development Player 두 개로 `castleUnderground`를 실제 Relay에서 재생했다. 두 피어가 각 방의 송신·수신 안내, 서버 승인 발판의 하강, 오답과 단계 전환 시 복원, 네 단계의 하수도 기록과 양방향 계단·체크포인트를 확인했다. 복로에서 함정 통로와 하수도를 통과하고, 기존 12개 문양으로 하수도를 연 뒤 재접속 후에도 개방 상태가 복원됐다. 종료 코드는 0/0이다.
- 격리 회차의 `Assembly-CSharp.dll` SHA-256은 `859E51D82632F36CA788825CB21BEEB40F9914EB6034499FE69C7C4CA39727E1`이다. 이 회차와 별도로 최종 저장 씬의 입구 천장 연장과 동굴 진입부 렌더 접합을 검증했다. 기존 보행 Collider와 런타임 퍼즐 코드는 두 검증에서 동일했다. 첫 회차는 호스트가 기존 슬롯을 해제하기 전에 Client가 재접속을 시도해 중단됐다. 재생기를 호스트의 슬롯 해제를 기다리도록 수정한 뒤 재접속 두 번을 통과했다. 선택적 로컬 기록은 `Docs/Development/CastlePuzzle/V1/Verification.md`에 있다.

## V3 플레이테스트 피드백 20–23 · 지하와 하수도

- 지하·성채 저장 씬 검사와 Unity 6000.3.27f1 Windows Development 빌드를 통과했다. `cavernHazards` D3D11 격리 Relay에서 두 피어가 보조 이동 발판이 생성되지 않고, 협동 발판 111개와 수축석 2개가 남는 것을 확인했다. 중간 선반 6곳에서 로컬 좌우 메시 범위와 피해 범위가 일치했고 스위치 접근 지점은 판정 밖에 있었다. 불꽃·화살·가시의 전조와 공격, 가장자리 피격의 감속·밀림·회복, 수축석 함정을 확인했다. 공격 폭 안에서 보이도록 복로와 왕로의 지하 화살은 공격 중 위로 들리는 형태로 조정했다.
- `castleUnderground` D3D11 격리 Relay에서 같은 PC의 두 피어가 왕로 성채 4단계의 오답 초기화, 지하 협동 점프 8그룹의 기한 내 통과, 봉인과 보석, 복로 지하 횡단을 확인했다. 하수도 승인 상판의 하강·녹색 표시와 복원은 두 피어가 봤다. 1번째와 11번째 정답 뒤에 넣은 오답은 진행, 부상, 이동 제한과 리스폰에 영향을 주지 않았다. 실제 왕로 문양 12개가 승인된 뒤 두 피어에 개방이 복제됐고, Client 재접속 후에도 우회로를 걸어서 통과했다. 별도로 Host의 복로 회랑 피격·리스폰 규칙을 확인했다.
- 두 격리 사례의 종료 코드는 각각 0/0이다. 검증한 `Assembly-CSharp.dll` SHA-256은 함정 `93723588552C469F8D9BBA9B9B6816F543A6021229E42D15196E6CAFA4BDCAB2`, 지하·하수도 경로 `EBAFCDC298E8267AE9AA0ED6B551ED723A0AC96CB8661CADE76BF58AC6A3A963`이다. 두 빌드의 관련 함정 소스는 일치한다. 후속 빌드는 하수도 시각 요소와 캡처 구도를 조정했다. 선택적 로컬 기록은 `Docs/Development/DungeonSewer/V1/Verification.md`에 있다.

## 2차 사람 플레이테스트 준비

- 2026-11-27에 당시 원격 main과 일치한 깨끗한 `2079709428e58847bd08e9d582e288eef0dc3833`에서 Unity 6000.3.27f1 일반 Windows x64 Player를 빌드했다. `V3Gameplay`와 `LevelBlockoutV3`, 승인된 산악 메시와 재질의 패킹을 확인했다. 기존 11월 22일 빌드 208개 파일의 SHA-256은 작업 전후 일치했다.
- 동일 Windows PC의 일반 Player 두 개를 D3D11로 열어 메인 화면과 로비, Relay 방 생성 및 참가, 양쪽 기본 스폰과 자동 왕로 시작을 확인했다. 산기슭과 금색·파란색 망토가 보였고 일반 Shift 달리기에서 스태미나가 줄었다. 패킹된 어셈블리의 지상 달리기 배율은 2.4이며, 개발용 재생 드라이버와 진단 UI 심볼이 제외됐다. F3 입력에도 진단 UI가 표시되지 않았다.
- 선택적 로컬 패키지는 `Builds/V3Playtest-20261127-2079709.zip`이며 SHA-256은 `D0C2CF1CD44F2737315CD6F86368774A9304349CE91D6EA59BB3E51D37691C1A`다. ZIP의 208개 파일을 빌드 및 체크리스트와 대조했다. 선택적 로컬 증거는 `Docs/Development/SecondHumanPlaytest/V1/`에 있다.

## V3-PRES-01 · uGUI 공통 UI

- Unity 6000.3.27f1 Windows Editor D3D11에서 C# 컴파일과 저장된 V3Gameplay·LevelBlockoutV3 씬 로드를 통과했다. 비어 있는 공통 Root에서는 기존 방 메뉴가 표시되며 Canvas와 Raycaster는 꺼져 있었다. Preview가 활성화되면 Input System EventSystem 하나를 재사용하고 AudioListener 수는 같았다.
- 모의 마우스로 버튼의 호버·누름과 모달 열기를 통과했다. 모달의 포커스 및 복귀, 닉네임의 한글 확정 문자 입력, 방 코드 필드, 비활성 버튼, 게임 입력·커서 가드, 같은 프레임 클릭 전달 차단, 280ms 페이드 및 레거시 화면 복귀를 확인했다. 미접속 세션과 Phase는 동일했다. Windows IME 조합 키 입력과 새 Player는 검증하지 않았다.
- Noto Sans KR 동적 아틀라스의 한글·브랜드명·숫자·기호와 현대 한글 음절 11,172개의 글리프 범위를 확인했다. Showcase는 1280×720, 1600×900, 1920×1080, 2560×1440에서 패널 레이아웃과 긴 오류 문구 잘림 검사를 통과했다. 진행바에 같은 값을 120회 적용해도 그래픽이 다시 생성 대상으로 표시되지 않았다.
- 첫 푸시 이미지에서 2560×1440 워드마크 잘림을 발견했다. 브랜드 줄 높이를 늘리고 네 해상도에서 배치와 워드마크 렌더 픽셀을 검사해 통과했다. 재현 명령은 [Presentation UI check](PlaytestGuide.md#presentation-ui-check)에 있고 선택적 로컬 결과는 `Docs/Development/Presentation/V1/check-05.log`와 `WordmarkReview/`에 있다.
- 기존 Player 208개 파일과 2차 플레이테스트 배포 ZIP의 SHA-256이 일치했다. 두 사람의 2차 플레이테스트와 최종 통합 대기 상태는 유지한다.

## 남은 확인

최신 소스의 전체 월드 회귀, 전체 자동 경기 및 E2E Relay, 최종 배포 빌드 검증은 사용자가 시작하는 최종 통합 단계로 보류했다. 이전 전체 경기의 결과는 해당 후보 빌드의 기록이다.

### 피드백 01–09의 사람 2인 재플레이

[2차 플레이테스트 체크리스트](SecondHumanPlaytest.md)에 실행·방 참가 절차와 경기 기록표를 정리했다.

| 피드백 | 별도 PC에서 확인할 항목 |
| --- | --- |
| 01–04 | 체크포인트에서 양쪽 조작 복구, 카메라 방향별 이동과 달리기, 막대 역할 교대와 고도 차, 복로 발사 예측과 실제 착지의 일치. |
| 05–07 | 캐릭터와 상대의 식별, PvP 명중과 잡기·탈출, 붕괴 다리 전조와 직선 계단 왕복, 조정된 뗏목 장애물의 가독성과 피격 인지. |
| 08–09 | 성채 안내·기록 판독과 계단 시야, 지하 양쪽 레인의 함정 전조 및 버튼 접근, 25초 안에 이어지는 점프, 하수도 승인 눌림과 오답 후 즉시 재입력, 12문양으로 양쪽 우회. |

사람 2인의 별도 PC 전체 경기, 실제 조작과 밸런스, 장시간 네트워크 임페어먼트와 실기 성능은 개별 검증이 필요하다. 위 타이머는 한 PC에서 동작한 두 자동화 피어의 결과다. 상세 원본은 선택적으로 참고할 수 있는 로컬 증거다. 새 클론에서의 재현 절차는 [빌드 및 Relay 재생 절차](PlaytestGuide.md#development-build-and-automated-relay-checks)를 따른다.


## V3-PRES-03 · HUD, 지도, 튜토리얼과 대기실 준비

Unity 6000.3.27f1의 Windows x64 Development Player와 D3D11에서 확인했다. 공유 소스에는 동작과 재현 명령을 기록하고, 선택적 로컬 증거는 무시 경로 `Docs/Development/Presentation/V3/` 및 `Docs/Development/Gameplay/V1/RelayRuns/`에 보관한다.

| 범위 | 결과와 증거 |
| --- | --- |
| L0/L1 · 공개 지도 입력과 빌드 | PASS. 저장된 씬에서 외부 메시 367개와 공개 마커 38개를 사용해 아틀라스와 9개 구간 시트를 생성했다. Unity 컴파일과 Windows Player 빌드는 `bake-01.log`, `build-07.log`에 기록했다. |
| L2/L3 · 실제 Relay 준비와 복원 | PASS. `pres03-relay-04`의 두 Player가 Host 단독 대기, Runtime Ready와 사용자 준비 분리, 준비 전·취소 후 시작 거부, Client 비인가 시작 거부, 정상 시작과 중복 요청, 시작 전 이탈과 신규 준비 초기화, 복로 중 수동 재입장, Host 종료와 새 방 생성을 확인했다. |
| L2/L4 · HUD와 지도 | PASS. 같은 두 Player에서 M, N, Esc를 입력해 지도 전환 및 입력 소유권을 확인했다. 1280×720, 1600×900, 1920×1080, 2560×1440 고정 D3D11 렌더 타깃의 HUD, 지도 크기 및 텍스트 배치를 검사했다. 연결된 두 캐릭터의 한국어 이름과 주요 구역·기믹, 체크포인트 알림 및 공개 마커를 캡처했다. |
| L2/L3 · 지도 상태 배치 | PASS. 산악, 다리, 강, 성채, 지하와 분리된 복로 위치는 테스트 배치로 확인했다. 보석 시험은 봉인 대기와 위치를 설정한 뒤 실제 획득 RPC, 승인 드롭·재획득, 복구 재배치, 복로 재접속 상태를 검증했다. |
| L4 · 직접 조작 회귀 | PASS. `pres03-controls-02`의 카메라 기준 이동, 스태미나와 실제 막대 협동 입력이 통과했다. |
| 성능 | 고정 텍스처의 비압축 기본 레벨 합계 5,214,480바이트. 경기 중 활성 카메라 1개와 EventSystem 1개를 확인했다. 동일 조건의 도입 전후 CPU/GPU 시간, 관리 힙과 Canvas 재빌드 계측은 NOT_RUN. |
| 사람 조작 및 최종 통합 | DEFERRED. 2차 실제 플레이테스트의 미니맵 가독성, 이름표와 안내의 실제 조작 경험, 경쟁 밸런스 및 전체 월드·전체 경기·전체 E2E Relay는 후속 범위다. 기존 2차 Player 및 ZIP을 사용한다. |

## V3-PRES-04 · 오디오 기반과 핵심 효과음

기준 소스 `1b5fb17`에 V3-PRES-04 변경을 적용한 Unity 6000.3.27f1 Windows D3D11 Development Player를 사용했다. Build 03은 Build 02에 성채 문과 지하 발판의 큐 위치 보정을 적용한 빌드다. 로컬 선택 자료는 `Docs/Development/Audio/V1/` 및 `Docs/Development/Gameplay/V1/RelayRuns/`에 있다. 실행 파일·관리 어셈블리 해시는 각 Relay 실행에 남겼다.

- **PASS · D3D11 Editor와 Foundation Player.** Editor에서 기존 uGUI 입력·표시 검사를 통과했다. Player에서 여섯 믹서 그룹, 모든 큐·클립 연결, 3D 클립 모노 임포트, 16개 소스, 즉시 중복 거부, 높은 우선순위 소스 교체와 세션 정리를 확인했다. Master 0·50·100%가 적용됐고, 별도 Player 실행에서 저장된 50%를 복원했다.
- **PASS · Windows WASAPI 루프백.** 기본 Realtek 헤드폰 엔드포인트의 48 kHz 스테레오 디지털 출력에서 0%가 무음이었다. 50% RMS는 100%의 약 49%, 문 효과음의 16 m RMS는 2 m의 약 34%였다. 16개 소스 동시 재생 검사에서 최대 0.416 FS와 클리핑 샘플 0개를 기록했다. 로컬 녹음 `probe-03.wav`와 수치 `signal-03.txt`를 보관했다. 사람 청취 평가는 남아 있다.
- **PASS · Relay 대기실·HUD 및 PvP.** `pres04-presentation-02`에서 Client 준비·취소, Host 시작, Listener 전환, 지도 입력, 보석 상태와 체크포인트·복구, 수동 재입장과 방 종료를 확인했다. `pres04-contest-02`에서 피어별 공격 10회·실제 타격 6회·잡기 4회·던지기 2회·저항 성공 1회를 확인했다. 첫 빗나간 공격에는 타격음이 없었고, 재입력 쿨다운을 유지했다. 승자와 패자는 각각 자신의 결과 큐를 1회 재생했다.
- **PASS · Relay 다리와 뗏목.** `pres04-bridge-02`에서 기존 3칸 접근 검사와 물리 붕괴·회복을 통과했다. 같은 발판에서 재생된 전조와 붕괴의 간격은 두 피어에서 0.618–0.683초였다. `pres04-riverRecovery-02`에서는 통제된 장애물과 실제 조작으로 피해 쿨다운, 파손, 복구 및 수동 재입장을 확인했다. Host에서 범위 내 공유 뗏목 5회와 개인 뗏목 3회의 실제 피해음 8회를 기록했다.
- **PASS · Relay 성채·지하.** `pres04-castleUnderground-03`에서 레인별 문·퍼즐 완료, 입력자 전용 승인과 오답, 협동 스위치와 첫 발판, 함정 전조·발동·피격, 봉인과 별도의 보석 획득을 양쪽 기록으로 확인했다. 성채 오답 초기화와 하수도 오답 무시, 복구, 이미 열린 문 복원과 성채 출구를 통과했다. 기존 Build 02에서 찾은 범위 밖 완료음과 첫 발판음을 Build 03에서 실제 문과 첫 발판 위치로 보정했다.
- **DEFERRED · 사람 청취, 2차 실제 플레이테스트 및 최종 통합.** 현재 결과 초기 동기화의 무재생은 코드 경로로 확인했다. 완료된 경기 재입장 전용 Relay 시나리오는 실행하지 않았다. 전체 월드, 전체 경기, 전체 E2E Relay와 스크린샷 게시를 범위에서 제외했다.


## V3-PRES-05 · 코스 음악과 캐릭터 오디오

기준 소스는 `32c51dd`, 검증 환경은 Unity 6000.3.27f1의 Windows D3D11 Development Player다. 로컬 선택 자료는 `Docs/Development/Audio/V2/`와 `Docs/Development/Gameplay/V1/RelayRuns/pres05-*`에 있다. 공유 클론에서 검증을 재실행할 때는 [Playtest Guide](PlaytestGuide.md#v3-dynamic-course-audio)를 사용한다.

- 초기 Build 01에서 `presentation`, `castleUnderground`, `contest`, `bridge`, `riverRecovery`, `returnInput`, `poleRecovery`의 실제 Relay 검사를 통과했다. `contest` 양측에서 공격 기합 10회, 실제 피격 신음 6회, 던지기 기합 2회를 관측했다. 빗나간 첫 공격에서는 타격음과 피격 신음이 없었고, 서버 결과 후 승리·패배 피어가 각각 다른 음악을 선택했다.
- 초기 다리 실행은 실제 목재 들기·운반·설치 및 동일 발판의 경고 뒤 붕괴음, 강 실행은 공동·개인 뗏목의 탑승·노젓기와 기존 피해 큐를 확인했다. Build 06에서도 이 큐의 승인 경로와 파라미터는 동일하다. 별도 `finish` 링크 실행은 결과 음악이 `contest`에서 이미 확인되어 범위를 줄이기 위해 중단했다.
- 최종 Build 06은 `Builds/V3Audio05Spatial`의 Windows D3D11 Development Player다. Build 05와 06의 관리 메서드 본문 3,520개를 비교한 결과, 용암 소스 감쇠 범위가 24m에서 48m로 바뀌었다. 패킹된 오디오 리소스는 바이트 단위로 같았다. Build 05의 출력·Master·프레젠테이션·이동 결과를 재사용했다. 빌드 해시와 비교 결과는 로컬 `asset-check-06.txt`와 `compare-build-05-06.txt`에 있다. 기존 37개 큐와 WAV를 기준 소스와 대조하고 Windows 배포 폴더의 CC0 전문 및 음원 고지를 확인했다.
- Build 05의 48 kHz 스테레오 WASAPI 출력에서 음악·환경음·효과음 동시 재생과 페이드 도중 재요청, 대표 음악 루프 경계에 신호가 있었다. Master 50% RMS는 동일 구간의 0.497배, 0%는 0이었다. 강물 18m RMS는 2m의 0.382배였다. 측정 창의 최대 피크는 0.2083 FS이고 클리핑 표본은 0개였다. 재실행 시 이전 Master 설정 복원, 활성 Listener 1개와 16개의 일회성 풀 우선순위도 통과했다.
- 신규 33개 클립은 12,563,957바이트다. Windows 런타임 파일은 PRES-04 Development Player보다 8,147,561바이트 늘었다. 서비스는 16개의 일회성 슬롯과 9개의 지속음 슬롯을 사용한다. 메뉴 실제 재생 소스 1개와 음악·환경음 검증 구간의 2개를 관측했다. Unity Audio Used Memory는 각각 3,448,135바이트와 3,701,640바이트였다. 직전 60프레임의 Player 전체 GC 할당은 두 구간에서 평균 120바이트/프레임이었다. DSP CPU는 미계측이다.
- Build 05 `presentation`은 두 피어의 구역 선택, 짧은 경계 왕복, 봉인 대기, 드롭·탈취 중 재생 지속, 강물과 복로 비, 수동 재입장과 새 방 생성 후 정리를 확인했다. `cameraControls`은 실제 걷기와 달리기, Listener 거리 안의 벽 막힘, 점프 1회·착지 1회 및 공중 발걸음 억제를 양쪽에서 확인했다. 강물·전환·루프·복합 믹스와 두 피어의 발걸음 예시는 로컬 WASAPI 자료로 남겼다.
- Build 06 `cavernHazards`는 양쪽 피어의 용암 루프와 Host 근처 활성 화염의 시작 및 종료를 확인했다. 실제 전조·피격·낙하 복구 검사도 통과했다. `castleUnderground`도 양쪽 피어에서 통과했다. 계단의 착지음은 초기 Host 57회·Client 54회에서 최종 각각 4회·3회로 줄었다. 양쪽에서 실제 공동 봉인을 푼 뒤 왕로 음악이 이어지고, 서버가 첫 획득을 승인한 뒤 복로 음악이 선택됐다. 퍼즐 입력자 전용 피드백, 레인별 문, 첫 협동 발판, 함정 전조·발동·피격, 복귀·재입장도 확인했다. 막대는 저장된 산악 경로에서 첫 역할 교대에 해당하는 승인 동작까지 재생했다. 두 피어가 같은 막대 중심에서 교대음 한 번을 기록했고, 해당 지점에서 검증을 종료했다.
- 사람 청취 평가, 2차 실제 플레이테스트와 전체 경기·전체 E2E Relay는 보류다. 사람 청취에서는 왕로·복로의 분위기 대비, 전환과 루프의 자연스러움, 함정·붕괴 전조와 피격 및 퍼즐 피드백의 가청성을 확인한다. 공식 스크린샷은 생략한다.

## V3-PRES-06 · 경기 시작, 공동 봉인과 최초 복로

기준은 `e49ce54`다. Unity 6000.3.27f1 Windows D3D11 Development Player 두 개를 같은 Windows PC에서 실제 Relay에 연결했다. 로컬 선택 자료는 무시 경로 `Docs/Development/Presentation/V4/`, `Docs/Development/Gameplay/V1/RelayRuns/pres06-*` 및 `Screenshots/`에 있다. 빌드와 관리 어셈블리 SHA-256은 실행별 자료에 있다. 재현 절차는 [Playtest Guide](PlaytestGuide.md#경기-시작-공동-봉인-및-최초-복로)를 따른다.

| 검증 | 결과와 근거 |
| --- | --- |
| 준비, 시작, 입력 및 경기 시간 | **PASS · Build 05 `pres06-presentation-05`.** Ready·취소·비인가 시작 거부, 시작 전과 숫자 카운트다운 중 Client 종료, 새 Ready, 정상 3초 및 0초 경기 기준을 확인했다. 목표 60/30 FPS에서 공통 시작/종료는 27.546/30.546초였고 Host/Client 최초 표시는 27.546/27.578초, 입력 승인 시점은 각 피어가 추정한 서버 시간으로 30.547/30.717초였다. W·Shift·Space와 직접 공격 요청을 제한했고 종료 후 보행이 복귀했다. |
| 실제 공동 봉인 | **PASS · Build 06 `pres06-transition-06`.** 지하 입구에 격리 배치한 뒤 실제 여덟 그룹 교대·이동 및 두 사람의 E 입력으로 봉인을 해제했다. 한 사람만 참여할 때는 해제되지 않았다. 양쪽에서 획득 거리 내의 서버 RPC와 공격을 거부했다. SealPending 상태를 유지했으며, 공통 시작/마감은 147.896/149.396초, 최초 표시 147.896/147.900초, 입력 승인 149.408/149.401초였다. |
| 실제 첫 획득과 반복 획득 | **PASS · Build 06 `pres06-transition-06`.** 정상 E 입력에서 서버가 한 소유자를 확정했다. 복로 시작/마감 149.913/151.913초, 최초 표시 149.931/149.919초, 입력 승인 151.915/151.928초였다. 피어별 문구, 카메라 방향, 연출 중 직접 전투 요청과 만료 후 이전 세대 요청 거부를 확인했다. Build 05 `presentation`의 격리 보석 재획득·탈취·재배치와 이후 수동 재입장은 전환을 반복하지 않았다. |
| 연결 및 복원 | **PASS · Build 06 `pres06-recovery-06`.** Seal 및 Return의 서버 입력 제한 중 Client가 종료했고 Host는 각 구간의 마감 전에 통지를 받았다. 재입장 후 일련번호, 기존 기한과 Phase를 보존했고 만료된 배너와 음향을 반복하지 않았다. Build 05에서 Host 종료, 메인 메뉴 및 새 방을 확인했다. |
| 레이아웃 및 실제 Player 창 | **PASS** · 1280×720, 1600×900, 1920×1080, 2560×1440 고정 D3D11 타깃의 문구·HUD·미니맵 배치와 1600×900 이미지 검토. 실제 Windows 창은 1280×720, 1600×900, 1920×1080을 확인했다. 이 데스크톱에서 2560×1440 창 요청은 1920×1080으로 제한됐다. |
| Windows 출력 | **PASS** · 성공한 카운트다운에서 기존 Click 세 번과 Confirm 한 번, 승인된 봉인음과 첫 획득음은 각 피어에서 한 번씩 기록됐다. 음악은 공동 봉인에서 왕로를 유지하고 첫 획득에서 Pursuit로 전환했다. 두 피어의 WASAPI 합산 피크는 시작 및 격리 픽업 자료 0.47929 FS, 실제 봉인 및 픽업 자료 0.43064 FS이며 두 녹음 모두 클리핑 표본이 없었다. Build 06에서 기존 Confirm 큐의 Master 0% WASAPI 피크·RMS가 0이었고, 50% RMS는 100%의 약 0.500배였다. 별도 Player에서 기존 설정을 복원했다. |
| 검증 범위 | **DEFERRED** · 별도 두 PC 사람 플레이테스트, 사람 청취, 전체 월드·전체 경기·전체 E2E Relay. 배포용 2차 Player 및 ZIP은 기존 자료를 유지한다. |

## V3-PRES-07 · 결과와 재경기

- 기준은 `8a80a39`다. Unity 6000.3.27f1 Development Windows D3D11 Player 두 개와 실제 Relay에서 집중 검증했다. 빌드 및 실행별 경로와 SHA-256은 선택적 로컬 증거 `Docs/Development/Presentation/V3-PRES-07/RunSummary.md`에 있다.
- 격리 PvP는 입력으로 공격·보석 드롭·재획득을 거쳐 실제 결승 체류를 승인받았다. 재경기 픽스처는 시작 지점과 보석을 배치한 뒤 서버의 획득·Return·결승 로직을 사용했다. 두 피어의 확정 시각, 승패, 포즈, 닉네임·망토, 입력 잠금과 승패음 1회를 대조했다. Finished 수동 재입장에서 결과와 음악을 복원했고 승패 큐는 다시 재생되지 않았다.
- 같은 Relay 방에서 연속 두 번 재구성했다. 동의 한 건, 취소, 중복 및 잘못된 경기 요청, 상대 종료, 재구성 중 Client 단절, 새 경기 진행 중 재입장, 양쪽 결과 화면에서의 방 나가기와 Host의 새 방 생성을 확인했다. Client Ready와 Host Start로만 새 카운트다운을 시작했다.
- 다리 목재·붕괴, 성채 문·하수도, 지하 발판·봉인, 손상된 뗏목과 탑승 슬롯을 배치했다. 첫 재구성 직전 보석은 실제 획득 상태였고 두 번째에는 픽스처가 서버 드롭을 호출했다. 두 번 모두 월드와 최초 스폰, 체크포인트, 스태미나, 튜토리얼, 결과 변수와 요청 대상을 초기 상태에서 확인했다. 새 경기에서 실제 서버 획득과 결승을 다시 통과했다. Master와 지도 표시 설정을 유지했다.
- 최초 및 두 재경기 대기실에서 피어마다 NetworkObject 5, 활성 카메라 3, 활성 Listener 1, EventSystem 1, Canvas 2, 캐릭터 2, 미리보기 2, AudioSource 25 및 레벨 루트 6으로 일치했다.
- 1280×720, 1600×900, 1920×1080, 2560×1440 고정 타깃을 확인했다. 실제 Player 창은 앞의 세 크기가 적용됐고 2560×1440 요청은 1920×1080으로 제한됐다. 자동 실행의 실제 창 캡처는 검은 프레임이었다. 공식 UI 증거는 푸시 후 깨끗한 소스에서 빌드한 Player의 D3D11 고정 타깃을 사용한다.
- 기존 PvP, 대기실, 시작·취소, HUD·미니맵, 공동 봉인, 첫 복로 및 수동 재입장을 격리 검증했다. 2차 사람 플레이테스트, 전체 월드 회귀, 전체 경기 및 최종 E2E Relay는 보류다.
## V3-PRES-08 · 공통 설정과 Esc 메뉴

- 기준은 `1ce2263`이다. 선택적 로컬 증거는 `Docs/Development/Presentation/V3-PRES-08/`에 실행별로 분리한다. Run-001은 Unity 6000.3.27f1 D3D11 Editor의 메인 메뉴, 로비 및 uGUI 입력 검사를 통과했다.
- Windows D3D11 Run-007과 Run-008에서 전체화면 적용, 취소와 15초 만료의 창 크기 복원, 확정 모드·음량·감도·연출·미니맵의 재실행 복원, 설정값 보정과 닉네임을 보존하는 기본값 복원을 확인했다. 실제 창 요청 1280×720, 1600×900 및 1920×1080은 일치했고 2560×1440은 이 바탕 화면에서 1920×1080으로 제한됐다. 고정 렌더 타깃은 별도로 기록한다.
- Run-007의 Windows 입력 장치 경로에 같은 40단위 델타를 넣었을 때 10%, 100%, 200%에서 카메라 요는 각각 0.60°, 6.00°, 12.00° 변했다. WASAPI 메뉴 음악 샘플의 RMS는 0% −192.93, 50% −41.51, 100% −32.18 dBFS였다. 곡의 서로 다른 시각을 샘플링했으며 Master 적용의 대표 출력이다.
- Run-011에서 두 Windows D3D11 Player와 실제 Relay로 같은 방 재경기 두 차례와 중간 재구성 복구를 확인했다. 양쪽 Player에서 다섯 설정값이 재구성 전후 일치했다.
- Run-013은 카메라 기준 WASD, 걷기·달리기, 이동 충돌, 막대 기준축 검사를 통과했다. Run-014는 두 Windows D3D11 Player와 실제 Relay에서 지도, 미니맵, 설정·조작법 복귀, 로컬 입력 독점, 상대 이동과 경기 시간, 방 나가기 확인·취소 및 수동 재입장을 확인했다. 봉인 연출은 0·50·100%에서 필수 배너와 서버 입력 제한을 유지했다. 설정 화면, 경기에 표시되는 화면과 모달은 네 고정 해상도로 캡처했다.
- Run-019와 Run-020의 headless Relay에서 실제 Esc의 산악 충전 취소와 카메라 벽 충돌 검사를 각각 통과했다. Run-022의 Windows D3D11 Relay는 성채 키패드와 전체 지도에서 Esc 한 번에 현재 화면만 닫히는 동작, 복로 0·50·100%의 장식 조명 및 화면 강조, 필수 안내와 서버 입력 기한, 두 역할의 종료와 재입장을 확인했다. 화면 모드와 저장의 최종 런타임 재확인은 Run-017과 Run-018에 있다.
- Run-015에서 목재 운반 Esc 취소가 통과했다. 같은 실행의 후반 복로 점프 7→4는 착지 지지체 검사에서 실패했다. Run-021의 기준 빌드와 Run-023의 격리된 Windows D3D11 최종 후보는 모두 다리 사례를 통과했다. 2차 사람 플레이테스트, 전체 경기·월드·E2E Relay 및 최종 통합은 보류한다.
- V3-PRES-09 시작에서 실제 원격 `main`의 `97ce4fc` 및 이전 공식 게시 영수증을 대조했다. 지도 14장과 런타임 8장의 SHA-256이 모두 일치했다.

## V3-PRES-09 · 캐릭터 애니메이션과 효과

기준은 `97ce4fc`다. Unity 6000.3.27f1과 Windows D3D11 Development Player 두 개 및 실제 Relay를 사용했다. 실행별 SHA-256과 선택적 로컬 로그는 무시 경로 `Docs/Development/Presentation/V3-PRES-09/`에 있다. [재현 절차](PlaytestGuide.md#v3-pres-09-animation-and-vfx)

- Unity 자산 조사에서 팀 Generic 리그에 대해 Idle, Walk, Run, Jump, Walk_Carry 파생 클립과 원본 Run_Carry, PickUp, Victory, Defeat의 Transform 바인딩 240개씩을 확인했다. 저장 Foundation 검사는 활성 일곱 클립, AirPose와 root motion 비활성화를 확인했다. 결과 미리보기의 기존 승패 클립은 유지했다.
- 022255 실행군은 설정·이동·PvP·다리·강·산악 복로 발사·지하 전환·막대 복구·재경기 집중 검증을 통과했다. 이동에서 걷기 3.5m/s, 달리기 8.4m/s 및 Run 재생 속도 1.5배를 확인했다. 양쪽에서 도약·낙하·착지 연속 상태와 기존 점프·착지음을 확인했다. 업데이트된 023322 후보의 이동과 보석 획득·드롭·탈취·재배치도 통과했다.
- 설정 픽스처는 0%에서 장식 파편 제거, 50%에서 착지 입자 5개, 100%에서 9개를 확인했다. 한 풀에서 160개 상한을 확인했다. 상대 피어의 연출 강도, 복로 필수 안내와 서버 입력 제한은 유지됐다.
- 022255 다리 실행은 13개 목재 설치와 후반 복로 착지를 통과했다. PRES-08 Run-015와는 붕괴 발판 배치가 달랐다. 023322 후보는 여덟 번째 설치를 양쪽에서 확인한 뒤 아홉 번째 운반(`Two-input carry 8`)에서 양쪽이 실패했다. 이 실행 시간에는 별도 Unity 배치 빌드가 겹쳤다. 실패 자료를 보존했다. 격리한 `Run-isolated-bridge-20261128-024351`은 13개 설치와 복로 보행 점프 30회 및 달리기 점프 5회를 두 피어에서 통과했다. 두 횡단 경로에서 순간이동·리스폰은 없었다.
- 격리 다리에서 움직이는 목재의 손 오차 중앙값은 소유자 0.262m, 원격 0.260m에서 보정 후 모두 로그 정밀도 1mm 미만이었다. 강의 정박·항해 표본에서 소유자와 원격의 중앙값은 각각 0.587m와 0.588m에서 1mm 미만으로 줄었고, 최대 잔차는 0.064m였다. 손과 모델 그립 사이의 월드 거리를 같은 프레임에서 비교했다.
- 저장 경로의 첫 막대 역할 교대와 자세 해제를 양쪽에서 통과했다. 공중 회전의 렌더 루트 보정 전 실행은 최대 0.261m의 잔차를 보였다. 수정 후 양쪽의 움직이는 표본 1,072개는 로그 정밀도 1mm 미만이었다. 정지·전환 구간에는 최대 0.174m의 잔차가 남았다. 성채 실제 패드·키패드와 양쪽 지하문 통과도 집중 검증했다.
- 협곡의 초기 실행은 보행과 달리기 속도를 만족했으며, 하강 중 장식 착지가 반복됐다. 지지면 보정을 추가한 `Run-verified-canyon-20261128-030353`은 양쪽의 보행·달리기 왕복과 상하 접합을 통과했다. 두 피어 모두 일반 착지 자세 및 입자 기록이 0회였다.
- 기록된 동시 활성 입자는 강에서 각 피어 최대 28개, 격리 다리에서 Host 30개·Client 27개였다. Windows Development Player는 같은 에디션의 공식 PRES-08 대비 66,259바이트 늘었다. 선택적 풀은 하나의 공유 재질과 최대 160입자를 사용한다. CPU/GPU 프레임 시간, 배치 수와 프레임별 관리 힙 할당은 미계측이다.
- 2차 플레이테스트 Player와 ZIP의 208개 항목을 대조했다. 이전 공식 캡처와 점검 기록을 보존했다. 2차 사람 플레이테스트와 전체 월드·전체 경기·최종 E2E는 보류한다.
- V3-PRES-10 시작 시 실제 원격 `main`의 `04b92d13dfa7040aed0e3fff37ec84c1e341455e`와 공식 게시 영수증을 대조했다. 지도 14장과 런타임 24장의 SHA-256이 일치했다. 초기 지도 셰이더 대체색은 동일 Editor의 두 번째 예열 캡처에서 해결했다. 지하 배너 동시 캡처 최초 실패는 보존했다. 원본 Client는 봉인 일련번호 2의 첫 표시를 150.736초에 기록했다. 151.085초 기한을 넘긴 153.176초에 입력이 재개됐으며, 봉인 캡처의 활성 패널 조회 예외로 복로에 이르기 전에 실행이 중단됐다. 같은 공식 빌드의 격리 실행에서는 양쪽 피어가 봉인과 첫 보석 획득을 승인받고 복로 일련번호 3의 배너를 표시했고 캡처를 남겼다. 동시 실행의 복로 배너 표시 여부는 미관측이다.

## V3-PRES-10 · 프레젠테이션 통합과 성채 키패드

기준은 `04b92d1`이다. 선택적 로컬 증거는 Git에서 무시하는 `Docs/Development/Presentation/V3-PRES-10/`에 실행별로 보관한다. [재현 절차](PlaytestGuide.md#v3-pres-10-presentation-integration)

- 일반 V3 씬과 프리팹의 호출과 MonoScript GUID를 확인했다. 마지막 일반 IMGUI 경로인 성채 키패드와 별도 Esc·포인터 처리를 제거했다. 키패드는 공통 uGUI, Noto Sans KR, 단일 입력 소유권 및 기존 서버 승인·입력자 전용 큐를 사용한다. F3, 조건부 Relay Driver, Editor Showcase와 과거 프로토타입의 공유 가드는 유지한다.
- `Run-Integration-Presentation-20261128-035512`와 `Run-Integration-settings-20261128-035720`에서 메뉴·두 캐릭터 대기실·카운트다운 취소와 시작·HUD·지도·설정·재입장·방 종료와 새 방을 확인했다. 오디오 추적에서 활성 Listener와 코스 선택, 종료 후 메뉴 음악만 남는 것을 확인했다. 지도 및 코스 일부는 구간 배치를 사용했다.
- `Run-Integration-transition-20261128-035826`은 지하 구간 진입 배치 뒤 실제 협동 발판, 공동 봉인 승인과 최초 보석 획득을 통과했다. `Run-Integration-rematch-20261128-040124`는 구간 배치 뒤 서버 결승 승인, 양쪽 결과와 정지 시간, 두 번의 같은 방 재경기, 새 경기 재입장, 방 종료와 새 방을 통과했다. 각 재경기 뒤 저장한 대기실 자원 카운트는 최초 대기실과 일치했다.
- `Run-NormalSmoke-20261128-035856`에서 Unity 6000.3.27f1 Windows x64 일반 Player를 별도 경로에 빌드했다. 실제 D3D11 1280×720 창에서 한국어 메인 메뉴와 설정 열기·복귀, 빈 닉네임 안내를 확인했다. F3 화면 진단은 나오지 않았으며 일반 어셈블리와 실행 로그에서 Relay Driver 및 Showcase 경계를 확인했다. 짧은 로컬 스모크이며 배포 빌드 검증은 보류한다.
- 최초 `Run-KeypadCandidate-20261128-035011`은 네 단계 완료와 실제 E, 지도·Esc·닫기를 통과했다. 렌더 타깃 캡처 후 화면 클릭과 숫자 패드 입력의 합산 검사는 실패했다. 실패 로그를 보존하고 렌더 타깃에서 실제 창으로 복귀하는 테스트의 Canvas 갱신 타이밍을 수정했다.
- `Run-KeypadVerified-20261128-040656`의 두 피어는 실제 E 승인, 화면 클릭과 숫자열·숫자 패드, 두 삭제 경로, 네 자리 제한, 오답·승인과 입력자 전용 효과음, HUD 복귀와 입력 가드, 문 통과 및 재입장을 통과했다. 네 고정 렌더 타깃의 한국어와 버튼 배치를 검사했으며 실제 Relay Player 창은 1600×900이었다. `Run-UnityChecks-20261128-040212`의 Foundation, Castle 및 Presentation Editor 검사도 통과했다.
- PRES-08 후반 다리 최초 착지 실패와 PRES-09 왕로 8번째 목재 운반 최초 실패는 기존 격리 통과와 함께 보존한다. 막대 착지에서 정지 자세로 전환할 때의 최대 17.4cm 손 오차는 남아 있다. 실제 2560×1440 창은 1920×1080 테스트 바탕 화면에서 제한되며 고정 렌더 타깃은 별도로 검증한다.
- 실제 원격 `main`에 푸시된 `1ca281b`에서 공식 지도 14장과 키패드 4장의 게시 영수증을 확인했다. 후속 작업에서 18장 및 이전 캡처 198장의 SHA-256을 재대조했다. 선택적 로컬 영수증은 `Docs/Development/Presentation/V3-PRES-10/publication.txt`다.
- 2차 사람 플레이테스트 패키지는 `2079709`의 프레젠테이션 적용 전 배포본으로 유지한다. 최신 표현의 가독성, 실제 IME와 포커스, 음악·환경음·경고의 청취 및 모션·효과 품질은 사람이 별도로 평가해야 한다. 전체 월드, 전체 경기, 전체 E2E Relay와 최종 배포 Player 검증은 V3-INTEGRATION으로 보류한다.

### 대표 자원과 성능

Unity 6000.3.27f1 Windows 11 D3D11 Development Player 두 개를 같은 데스크톱에서 1600×900, VSync 0, 연출 100%, 미니맵 표시 설정으로 실행했다. 구간별 120프레임을 수집했다. Presentation은 Host 60fps/Client 30fps, 재경기는 양쪽 60fps 제한이다. 아래는 Host 평균이며 메인 스레드 시간은 FPS 제한 대기를 포함한다. 비교용 이전 후보를 동일 조건으로 실행하지 않았다.

| 구간 | 표본 시간 | 프레임 간격 / 메인 스레드 | 관리 힙 할당 |
| --- | --- | --- | --- |
| 최초 메뉴 표시 직후 | 2.23초 | 18.58 / 18.54ms | 205,228 B/프레임 |
| 두 미리보기 대기실 | 2.00초 | 16.68 / 16.53ms | 1,480 B/프레임 |
| 왕로 HUD | 2.18초 | 18.20 / 17.91ms | 2,235 B/프레임 |
| 전체 지도 | 3.43초 | 28.61 / 28.42ms | 3,543 B/프레임 |
| 성채 키패드 | 2.00초 | 16.69 / 16.61ms | 2,200 B/프레임 |
| 결과 | 2.00초 | 16.66 / 16.52ms | 1,456 B/프레임 |

전체 지도 Host의 GPU 시간은 유효 99표본에서 24.56ms였다. 같은 구간의 렌더 카운터는 표본 전체 평균 7,810 Draw Calls/Batches였으며 월드 렌더링을 포함한다. 기타 구간의 0 카운터는 수집 불가로 취급했다. Canvas 배치 카운터가 반환된 전체 지도는 Host 0.02ms, Client 0.01ms였다. UI Layout, 오디오 DSP CPU와 전체 Presentation 네트워크 요청량은 미계측이다. 오디오 메모리는 위 Host 표본에서 약 3.45–3.79MB였다.

대표 리소스 표본에서 각 피어의 Root/EventSystem/Listener는 각각 1개, 활성 Canvas 2개, AudioSource 25개였다. 대기실의 미리보기 RT 두 개는 1,230,736B, 결과 RT 하나는 1,573,832B였으며 경기 HUD에서는 둘 다 해제됐다. 지도 아틀라스 4개는 5,216,272B였다. 키패드의 열기·승인·재입장 표본에서 카메라 1개, 네트워크 오브젝트 5개, 파티클 시스템 1개·활성 입자 0개가 유지됐다. 메뉴 복귀에서 네트워크 오브젝트가 0개이고 메뉴 음악만 재생됐다. 로드된 Material 수는 화면에 따라 변했으며, 구독·코루틴과 파티클 렌더 비용은 별도 계측하지 않았다. 활성 입자 및 풀 상한의 기믹별 증거는 PRES-09 결과를 사용한다.

### PRES-01–10 승인 요구사항 매트릭스

| 작업 | 승인 범위와 근거 | 남은 확인 |
| --- | --- | --- |
| 01 | 공통 한국어 uGUI, 브랜드, Noto Sans KR와 Editor Showcase. PRES-01 레이아웃과 클릭 검증, 최신 씬·빌드 경계 확인 | 실제 접근성과 가독성 |
| 02 | 메뉴, 닉네임, 방 참여·오류, 두 대기실 미리보기, 로딩과 재입장. PRES-02의 IME 및 최신 세션 검사 | 별도 두 PC와 실제 IME 재확인 |
| 03 | 수동 시작, HUD, 공개 지도, 이름표와 온보딩. 최신 지도 입력·알림 및 구간 검사 | 전체 경로의 현장 가독성 |
| 04 | Mixer, Master와 승인된 핵심 SFX. PRES-04와 최신 Listener·입력자 전용 큐 검사 | 사람 청취 |
| 05 | 코스 음악, 환경음, 발걸음과 음성. PRES-05와 최신 코스·세션 정리 검사 | 사람 청취와 비측정 DSP |
| 06 | 카운트다운, 공동 봉인, 최초 복로 전환 및 입력·카메라 유지. 최신 집중 Relay와 이전 재입장 증거 | 전체 경로의 전환 체감 |
| 07 | 승패·서버 시간·결과 모션/음향·재경기. 최신 두 회차 격리 검사 | 사람 시각 평가 |
| 08 | 공통 설정과 Esc 우선순위. 최신 설정 Relay와 일반 Player 확인 | 2560×1440 실제 데스크톱 |
| 09 | 팀 모션, 그립, 이벤트 VFX, 효과 강도. PRES-09 로그와 해시가 일치한 공식 이미지, 최신 연출 강도 확인 | 17.4cm 전환 오차와 사람 시각 평가 |
| 10 | 성채 uGUI, 일반 V3 IMGUI 정리, 집중 Relay·Editor와 일반 Player 검사 통과 | 게시 영수증과 원격 해시는 [현재 작업](../Workflow/CURRENT_TASK.md) 절차에 따라 기록 |

## V3-PLAYTEST-03 · 3차 사람 플레이테스트 준비

- 소스는 당시 실제 원격 `main`과 일치한 `1ca281bfd4a2bccfd2f751f4e9c903184794bffa`다. Unity 6000.3.27f1의 Windows x64 일반 Mono Player(`BuildOptions.None`)로 빌드했다. 패킹 로그에서 `V3Gameplay`, `LevelBlockoutV3`, 승인된 DeepGullies의 `ConnectedRidgeline` 및 FinalPolish의 `MountainBlend`를 확인했다. 기존 Authentication 및 Relay 설정으로 접속했으며 시작 옵션을 생략한 Player에서도 D3D11을 확인했다.
- **일반 Player 스모크 통과.** 한 Windows PC의 1280×720 D3D11 인스턴스 두 개에서 한글 메뉴, 한글 닉네임 입력란 붙여넣기와 재실행 후 저장, Relay 생성·참여, 두 캐릭터 대기실, 참가자 준비, 방장 시작, 3→2→1과 왕로 안내, 산악 최초 스폰, 이름표와 HUD, 미니맵과 전체 지도, 이동과 스태미나, Esc와 설정, 양쪽의 정상 퇴장 및 참가자의 같은 방 수동 재입장을 확인했다. WASAPI 루프백에서 메뉴·왕로 BGM과 시작 확인음을 원본 큐와 대조했다. F3는 진단을 표시하지 않았고 일반 Player 어셈블리에 진단·Relay 드라이버·Showcase가 없음을 확인했다.
- 선택적 로컬 Player는 `Builds/V3Playtest-03-20261128-1ca281b/V3Gameplay.exe`다. 빌드 폴더는 230,367,685바이트, 배포 ZIP은 123,772,983바이트다. `Builds/V3Playtest-03-20261128-1ca281b.zip`의 SHA-256은 `8AFDAC3647728C9DD44A2F3ABEA535BD1EF82F98AF956538F07ECCD1BB09808F`다. 213개 멤버를 원본과 SHA-256으로 대조했다. 한국어 안내와 체크리스트, 2차 피드백 참고 항목, Noto Sans KR OFL, 오디오 출처 및 CC0 전문을 포함했다.
- 1차 Player 208개 파일과 2차 `2079709` Player 208개 파일 및 ZIP이 기존 해시와 일치했다. 2차 테스트 제출 기록은 확인되지 않아 기존 대기 상태를 유지한다. 3차도 별도 PC의 두 사람을 기다린다. 실제 한국어 IME, 플레이 경험 및 성능·품질 평가는 [3차 체크리스트](ThirdHumanPlaytest.md)에 남겼다. 기존 다리 간헐 실패와 막대 전환 오차를 별도 확인 항목으로 유지한다. 전체 경기, 월드 회귀, 전체 E2E Relay 및 최종 배포는 계속 보류한다.
- 선택적 로컬 증거는 Git에서 무시하는 `Docs/Development/ThirdHumanPlaytest/V1/`의 빌드 로그, Player 로그와 UI 캡처, 오디오 대조, 보존 및 ZIP 검증 기록이다. [재현 절차](PlaytestGuide.md#v3-playtest-03--3차-사람-플레이테스트-준비)

## V3-QA-AUDIT · 기술 품질·안정성 감사

- 소스 `48d03add26e080fab81b02f12df528d20c212982`의 활성 경로와 이전 자료를 대조했다. 기존 1·2차 Player 매니페스트, 2·3차 ZIP 및 216개 보호·공식 캡처 해시를 재확인했다. 1차 ZIP은 로컬과 GitHub 릴리스 목록에서 찾을 수 없었다. Unity 6000.3.27f1 AssetDatabase 검사에서 V3 두 씬의 누락 스크립트는 0개이고 기존 URP GUID 11쌍은 동일했다.
- 별도 계측용 Development Player의 D3D11 두 피어 Relay에서 최초 메뉴 할당 205,171 B/프레임을 관측했다. 예열 후 600프레임은 120 B/프레임이었고 설정 세 번 왕복 뒤에도 같았다. 새 산악 HUD 표본은 Host 2,232 B/프레임이었다. 최초 로드 단계별 할당과 UI 비용 귀속은 후속 작업에서 다룬다.
- 기존 PRES-10 전체 지도 28.61ms와 24.56ms GPU, 7,810 draws/batches는 당시의 월드 포함 표본이다. 실제 창 1600×900 두 피어의 고정 산악 카메라 600프레임 비교에서 Host GPU 평균은 지도 닫힘 32.09ms, 전체 지도 33.25ms, 전체 지도를 유지하고 양쪽 가시 월드를 제외한 경우 3.38ms였다. 이 표본에서 월드 렌더링이 비용을 지배했다. 개별 렌더 패스와 별도 PC 실측은 남아 있다. 다리 착지·목재 운반의 간헐 실패와 막대 손 오차 17.4cm는 잔여 Findings로 보존했다.
- 감사의 RTT 순간값은 같은 PC 실제 Relay에서 얻었다. 전체 트래픽·RPC/변수 갱신량, 실제 손실, 음향 DSP/스트리밍 CPU는 미계측이다. 2차와 3차 사람 플레이테스트는 제출 대기다. 전체 경기·전체 월드·전체 E2E Relay·최종 배포는 계속 보류한다.
- 선택적 로컬 증거는 Git 무시 경로 `Docs/Development/QualityAudit/V1/`에 있다. 공유 결과는 과거 테스트의 출처와 한계를 보존하며 최신 일반 Player의 전체 검증으로 승격하지 않는다. [감사 결과와 후속 작업](../Architecture/TechnicalQualityAudit.md)

## V3-STABILITY-01 · 다리 지지 및 목재 운반

기준 소스는 `862d0dee4644612525ac20c120076841874c9bd8`다. Unity 6000.3.27f1 Windows Development Player를 같은 PC에서 실제 Relay에 연결해 격리 다리 경로를 실행했다. D3D11 1024×720 및 1600×900과 headless를 비교했다. 계측된 양쪽 프레임 제한은 60fps, VSync는 0, Fixed Timestep은 0.02초, NGO TickRate는 30이었다. 변경 전 무작위 배치의 3회는 양쪽 모두 통과했다. [실행 절차](PlaytestGuide.md#bridge-stability-diagnosis)

- **QA-03** · PRES-08 Run-015는 headless였고 Host는 접지 직후 `Plank_004` 중심 레이 검사를 실패했다. 당시 캡슐의 실제 접촉은 기록되지 않았다. 수정 전 계측 D3D11, headless, 배치 Editor 동시 실행에서 원본 198칸 배치를 재생했다. 세 회차 모두 7→4에서 양쪽 접촉 및 단언을 통과했다.
- **QA-04** · 원본은 아홉 번째 직진 운반에서 실패했다. 별도 Unity 배치 빌드를 곁들인 재실행은 통과했다. 네 Player D3D11 비교에서는 두 Relay 쌍 모두 여덟 번째 직진 운반 중 실패했다. 서버의 목재 z=503.594와 Client 복제 z=501.070의 거리가 기존 2.5m를 넘어 반납됐다. 반납을 확인한 Client의 실제 캡슐은 z=503.461에서 `Plank_104`에 접지해 있었다. 두 Driver는 계속 전진하면서 미설치 다리에서 떨어졌다. 양쪽의 중앙값 16.67ms, p95 16.69ms와 고정 스텝 기록에서는 지속적인 프레임 정체가 관측되지 않았다. 재현 실패의 직접 원인은 서버의 이동과 지연된 복제 위치의 불일치였다. 원본 아홉 번째 실패의 직접 원인과 당시 복제 지연은 미확인이다.

수정 빌드 `Build-Fix-20261128-055524586`의 `Assembly-CSharp.dll` SHA-256은 `3C60FCCEACBA16402BD843CFE19B759BCF12C584CA802B6CB02ABC8E7FD97F7F`다. 서버는 다음 손잡이 자세를 기존 보유 범위로 검사한 뒤 이동한다. 실제 범위를 벗어난 보유자의 반납, 지지체·장애물 검사, 두 피어의 설치 승인 및 요청 세대 검사는 기존대로 적용된다.

| 수정 검증 | Host | Client |
| --- | --- | --- |
| 격리 D3D11 `FixNormal-20261128-055735876` | 운반 8·9 각각 10회 성공, 실패 0 | 운반 8·9 각각 10회 성공, 실패 0 |
| 네 Player D3D11 `FixLoaded-20261128-060225689` | 운반 8·9 각각 10회 성공, 실패 0 | 운반 8·9 각각 10회 성공, 실패 0 |

- 두 환경 모두 첫 9회는 정상 Esc 반납으로 되돌렸고 10회차는 양쪽 E로 서버 승인 설치했다. 13개 설치 뒤 양쪽이 동일한 복로에서 보행 26회와 달리기 7회, 7→4를 통과했다. 횡단 중 순간이동과 리스폰은 없었다. 전조는 3칸에서도 시작됐고 0.65초 설정에 따라 고정 스텝에서 0.66초 뒤 Collider가 제거됐다. 별도의 의도적 낙하에서 복로 체크포인트 복구를 확인했다.
- `FixRotation-20261128-060726988`은 양쪽 0/0으로 통과했다. 반대 입력 회전, Client 연결 해제에 따른 목재 반납, 같은 방 재입장, Big summit 낙하 복구를 확인했다.
- 부하 반복의 8·9번 구간에서 47개 프로세스 표본 모두 네 Player가 실행 중이었다. 프레임 p95는 16.68–16.70ms였고 최대 2개의 고정 스텝이 관측됐다. 수정 후 해당 구간에서 2.5m 한계에 도달한 사례는 기록되지 않았다. 반복 결과는 해당 환경에서의 무실패 기록이며 보류 가드가 작동한 실시간 표본은 없다.
- QA-03은 원본 배치로 수행한 주 검증 5회에서 양쪽이 성공했다. 원인을 단정할 수 없어 `INTERMITTENT`로 유지한다. QA-04는 재현된 서버 이동 문제를 수정했다. 과거 아홉 번째 사례는 `INTERMITTENT`로 유지한다. 별도 PC의 사람 시험에서 늦은 복로 발판의 가장자리 착지와 지연 중 아홉 번째 공동 운반·회전을 확인할 항목으로 남긴다.
- 선택적 로컬 증거는 Git 무시 경로 `Docs/Development/BridgeStability/V1/`의 역사 복구 문서, 빌드·Relay 해시, 양쪽 이벤트와 프레임 기록, 프로세스 목록 및 보존 결과다. 네 Player 운반 실패의 양쪽 창 캡처는 검은 화면이었다. 판정에는 서버와 양쪽 캡슐 증거를 사용했다. 공식 캡처 게시, 전체 경기, 전체 월드 및 전체 E2E Relay는 이번 검사에서 제외했다.

## V3-PERF-01 · 월드와 전체 지도 렌더링

기준 소스는 `a764f1427addeb49ceac092b4a39f365ea326a74`다. `BaselinePlayer-20261128-062807456`과 `FinalPlayer-20261128-065944857`은 Unity 6000.3.27f1의 각각 격리 계측과 변경 소스로 빌드한 Windows Development Player다. 실제 Relay의 Outbound에서 안정된 산악 시점과 연출 100%를 사용했다. Ryzen 7 4700U, 내장 Radeon 드라이버 31.0.21924.61, 약 7.97GB RAM, Windows 11의 동일 PC에서 D3D11 1600×900 창을 다시 적용했다. Host 60fps, Client 30fps, VSync 0이었다. 고정 Host 위치는 약 (-49.560, 77.311, -369.155), 오일러 각 (355.000, 30.069, 0.000), 수직 FOV 60°, 설정상 궤도 거리 5m다. 실제 창 상태와 카메라 드리프트를 표본별로 확인했다. 1920×1080 데스크톱에서 실제 1440p 성능은 미계측이다.

주 비교의 값은 상태별 2초 예열 뒤 600프레임 표본 세 개의 통계 평균이다. 프레임 간격은 FPS 제한과 대기를 포함한다. GPU는 중복 타임스탬프를 제거한 유효 표본의 평균이다. Main, Render Thread, Present wait는 겹칠 수 있다. Draw Calls와 Batches는 개별 카운터이며 이 표본의 평균값이 일치했다.

| 두 월드 렌더링 | 평균 / 중앙 / P95 / P99 ms | GPU ms | Main / Render / Present ms | Draw Calls 및 Batches 각각 | SetPass | GC B/프레임 |
| --- | --- | ---: | --- | ---: | ---: | ---: |
| Host 닫힘 기준 | 39.56 / 37.95 / 56.46 / 69.13 | 33.47 | 16.14 / 5.51 / 23.42 | 7,867.41 | 61.00 | 2,935 |
| Host 닫힘 변경 | 28.11 / 26.98 / 41.09 / 46.95 | 22.08 | 13.61 / 3.33 / 14.45 | 3,241.47 | 61.00 | 2,801 |
| Host 전체 지도 기준 | 39.39 / 37.95 / 56.15 / 66.70 | 32.95 | 16.82 / 5.63 / 22.46 | 7,875.09 | 61.00 | 2,895 |
| Host 전체 지도 변경 | 16.70 / 16.70 / 18.84 / 20.81 | 4.26 | 6.61 / 0.36 / 10.05 | 16.97 | 7.99 | 2,754 |
| Client 닫힘 기준 → 변경 | 39.47 / 37.44 / 55.17 / 68.65 → 34.57 / 33.47 / 42.59 / 50.99 | 32.80 → 24.81 | 8.75 / 5.53 / 30.70 → 6.47 / 3.22 / 28.06 | 7,867.28 → 3,236.21 | 61.00 → 60.93 | 837 → 900 |
| Client 전체 지도 기준 → 변경 | 40.04 / 37.50 / 58.02 / 68.83 → 33.35 / 33.35 / 34.39 / 35.54 | 33.32 → 5.58 | 9.21 / 5.58 / 30.81 → 3.58 / 0.37 / 29.73 | 7,875.03 → 16.97 | 61.00 → 7.99 | 887 → 885 |

한 월드 렌더링 조건은 `Single-20261128-064434248`과 `Single-20261128-070954301`이다. Client는 같은 PC에서 실제 Relay의 물리·네트워크를 수행했고 카메라 월드 마스크를 0으로 유지했다. 보조 창의 합성과 UI는 GPU를 계속 사용했다. Client GPU는 닫힘 6.48→4.91ms, 전체 지도 7.15→6.46ms였다. 따라서 이 결과는 한 월드와 최소 렌더링 동반 피어에 해당한다.

| 한 월드 렌더링 Host | 평균 / 중앙 / P95 / P99 ms | GPU ms | Main / Render / Present ms | Draw Calls 및 Batches 각각 | SetPass | GC B/프레임 |
| --- | --- | ---: | --- | ---: | ---: | ---: |
| 닫힘 기준 | 22.30 / 21.68 / 28.16 / 39.56 | 20.69 | 14.74 / 5.93 / 7.60 | 7,868.49 | 61.00 | 2,786 |
| 닫힘 변경 | 18.29 / 18.08 / 21.92 / 24.03 | 16.70 | 13.37 / 3.50 / 4.86 | 3,239.33 | 61.00 | 2,768 |
| 전체 지도 기준 | 22.08 / 22.08 / 25.50 / 27.01 | 20.49 | 15.26 / 6.01 / 6.79 | 7,873.15 | 60.97 | 2,786 |
| 전체 지도 변경 | 16.74 / 16.69 / 18.00 / 20.66 | 5.03 | 6.68 / 0.35 / 10.03 | 16.97 | 7.99 | 2,691 |

고정 다리의 26개 모듈에서 2,392개 개별 드로 대상이 78개로 줄었다. 세 공유 메시의 런타임 크기 추정은 피어당 133,488B다. 닫힌 상태의 Host 제출 삼각형은 기준 1,407,789개와 변경 1,407,916개로 프레임 변동 범위에 있었다. 전체 지도는 1600×900의 색상 한 프레임을 사용한다. 32bpp 기준 픽셀 저장 용량은 5,760,000B다. Unity 할당 평균은 Host 닫힘과 전체 지도에서 각각 164.48MB와 164.75MB였으며 이 카운터는 GPU 전체 메모리를 포함하지 않는다. 두 Development 빌드의 파일 합계는 303,750,129B와 303,781,765B였다. 변경판에 월드 지오메트리 또는 텍스처 에셋을 추가하지 않았다.

두 D3D11 창의 Host 지도 닫힘 평균과 P95는 여전히 60fps 프레임 예산을 넘었다. 전체 지도는 평균 16.70ms였고 P95 18.84ms였다. 산악 불투명, SSAO 및 깊이·노멀 작업이 남아 있다. 파티클, Forward+, UI의 개별 GPU 시간과 GPU 메모리 총량은 `NOT_MEASURED`다. [패스 대조와 QA-13](../Architecture/TechnicalQualityAudit.md#v3-perf-01-패스-분리)

같은 두 창의 600프레임 보조 표본에서 Host 미니맵 GPU는 30.76→16.08ms, 지하 공동 시트는 34.82→3.62ms였다. 지하 시트 비교는 산악 위치에서 열었다. 1600×900 지하 시트 전후 캡처에서 모달 바깥 정적 산악 여백의 RGB가 일치했다. 화면 전체에서 채널값 차이가 2를 넘은 픽셀은 0.77%였고, 시트 선택 버튼의 갱신 시점 차이를 확인했다.

- `Focused-20261128-071413330`은 두 D3D11 피어에서 M/Esc, 카메라와 Listener, 서버 시간, 상대 이동에 따른 마커, 실시간 보석 상태, 지도를 연 상태에서의 복로 전환, 실제 Relay 재입장을 통과했다. 구역 배치로 산악·다리·강·성채 내부·지하를 캡처했다. 호스트의 2560×1440 실제 창 요청은 1920×1080으로 제한됐고 2560×1440 HUD 검사는 고정 렌더 타깃으로 수행했다.
- `Rematch-20261128-071540133`은 결과와 같은 방 재경기 검사에서 양쪽 통과했다.
- `Bridge-20261128-071650766`은 1600×900 설정의 두 Windows D3D11 피어에서 13회 운반·설치, 횡단, 발판 전조와 붕괴, 복로를 통과했다. V3-STABILITY-01의 운반 가드와 기존 접촉 경로를 그대로 검증했다.
- `FocusedBaseline-20261128-071959352`와 변경판의 동일 다리 배치 1600×900 D3D11 타깃 캡처를 비교했다. 고정 프레임을 포함한 검사 영역에서 RGB 채널 차이가 2를 넘은 픽셀은 0.70%였으며 육안 검토에서 부재, 난간 및 지형 실루엣을 확인했다. 별도 다리 재생 캡처의 960×540 타깃에서 운반, 전조와 붕괴도 확인했다.
- `NormalPlayer-20261128-072119343`은 일반 Windows Player 빌드와 D3D11 부팅을 통과했다. 크기는 230,376,597B다. 두 최적화가 포함됐으며 Development 계측 및 재생 심볼은 제외됐다. 배포용 Frame Timing Stats는 0이다.

선택 로컬 증거는 Git 무시 경로 `Docs/Development/RenderingOptimization/V1/`이다. 실행별 SHA-256, 상태별 표본 및 원시 결과와 푸시 후 게시 영수증을 여기에 보관한다. 전체 경기, 전체 월드 회귀, 전체 E2E Relay와 별도 PC 사람 검증은 이 집중 검증의 범위 밖이다. [검증 절차](PlaytestGuide.md#world-and-full-map-rendering)

## V3-PERF-02 · CPU, GC, 오디오와 자원 수명

기준은 `323a324a78b171cf602d8f35969f7fafb92327be`다. `BenchBase-20261128-120424561`, `Candidate-20261128-120758341`, `Candidate-20261128-121440260`은 Unity 6000.3.27f1 Windows Development Player다. 두 후보의 제품 코드는 같다. 후자의 격리 대기실 테스트는 입력한 닉네임으로 표시 검증을 수정했다. Ryzen 7 4700U, 내장 Radeon 31.0.21924.61, 7.97GB RAM, Windows 11 Pro 10.0.26300에서 D3D11 실제 1600×900 창을 확인했다. VSync는 0이고 단독 Player와 Presentation Host는 60fps, Presentation Client는 30fps다. 결과 검증은 두 피어 모두 60fps다. Relay 비교에서 두 창이 모두 보이도록 위치를 다르게 배치했다. 미니맵 설정은 켜짐, 연출 강도는 100%다. 구간별 카메라 위치·방향, 서버 Phase, 상대 창과 예열 시간은 실행 영수증에 있다.

### 최초 메뉴와 예열 메뉴

`BenchBase-Cold-20261128-121007303`과 `Candidate-Cold-20261128-121111164`은 단일 창 표본이다. 시작부터 메뉴 페이드 완료까지 계측된 6프레임과 표시 직후 120프레임에서 GC 할당 합계는 41.71→33.71MB, `GC.CollectionCount(0)` 증가량은 42→31이었다. 최초 메뉴만 보면 194,073→151,373 B/프레임이다. 그 구간의 프레임 간격 평균/중앙/P95/P99는 19.77/16.74/38.40/41.55→19.99/16.73/38.32/40.08ms다. 29개 산악 경계 메시의 이름, 정점·인덱스 수와 좌표·인덱스 SHA-256이 일치했다. 경계 생성 계측 합계는 1,004→1,020ms였다. 시작 시간과 CPU 개선은 이 단일 실행 쌍에서 확정할 수 없다.

예열 메뉴는 600프레임 세 번 모두 488 B/프레임이었다. 창 핸들이 없었던 진단 실행에서는 수집기 초기화 프레임을 제외한 정상 표본이 120 B/프레임이었다. `ProfilerRecorder` 초기화 버스트는 예열 뒤 비교에 포함하지 않았다. Mono 스레드 할당 API는 이 Player에서 할당을 반환하지 않아 코드 귀속에는 Unity 할당 스택을 사용했다. `MeasuredBase-Stacks-20261128-114321719`의 별도 스택 캡처는 첫 126프레임에서 산악 경계의 35.62MB와 그중 `ClearPath` 필터 델리게이트의 8.00MB를 식별했다. [초기화 스택과 잔여 비용](../Architecture/TechnicalQualityAudit.md#qa-c--cpu-gc와-메모리)

시작 구간의 포함 시간은 부트스트랩 `OnEnable` 212→234ms, 세션 UI 구성 148→149ms, 월드·기믹 바인딩 176→207ms였다. 오디오 `Awake`는 40→55ms, 카탈로그·지도 및 지속음 소스를 준비하는 `Start`는 311→13ms였다. 파일 캐시를 고정하지 않은 한 쌍의 관측값이며 부모와 하위 마커는 중복 합산하지 않는다.

### 정상 상태 CPU와 할당

`BenchBase-Pair-20261128-121654838`과 `Candidate-Lobby-20261128-122432342`의 대기실은 피어별 600프레임 세 번이다. 기준 실행은 완료된 대기실·산악 HUD·전체 지도 구간 뒤에 UGS 세션 제거로 끊겼다. 구간 끝에 메뉴 카메라가 기록된 Client 강 표본은 제외했다. 후보 대기실에서 양쪽 승인 닉네임과 `(나)`, 연결 인원 표기를 확인했다.

| 대기실 | 전체 GC 평균 / 중앙 B/프레임 | `RefreshControls` 평균 ms | 프레임 간격 평균 / 중앙 / P95 / P99 ms | Main 작업 / Present 대기 / Render / GPU 평균 ms |
| --- | ---: | ---: | ---: | ---: |
| Host 기준 → 변경 | 2,032 / 1,864 → 1,697 / 1,608 | 0.055 → 0.031 | 23.84 / 23.67 / 34.18 / 40.37 → 19.62 / 18.20 / 29.40 / 37.29 | 15.65 / 8.19 / 2.94 / 13.63 → 14.60 / 5.03 / 2.92 / 9.59 |
| Client 기준 → 변경 | 931 / 742 → 678 / 488 | 0.046 → 0.027 | 33.43 / 33.34 / 34.74 / 38.07 → 33.38 / 33.38 / 34.90 / 37.66 | 9.95 / 23.48 / 2.85 / 23.07 → 9.63 / 23.73 / 2.79 / 19.42 |

할당 스택의 Host 대기실 문자열 256 B/프레임이 전체 Player 중앙값 차이와 일치했다. `UI Layout` 마커는 평균 약 0.006–0.008ms였고 안정된 대기실의 Canvas Batch 평균은 0.001ms 미만이었다. GPU와 TLS 할당은 실행 사이에 변동했다. 표시 코드의 포함 CPU 시간은 `RefreshControls` 마커를 근거로 비교했다. 빈 계측 구간은 약 0.0005ms였다.

`BenchBase-Result-20261128-122614652`와 `Candidate-Rematch-20261128-122749427`의 결과 화면도 피어별 600프레임 세 번이다. 결과 문자열의 164 B/프레임은 양쪽 Player의 전체 GC 중앙값 차이와 일치했다.

| 결과 | 전체 GC 평균 / 중앙 B/프레임 | `RefreshResult` 평균 ms | 프레임 간격 평균 / 중앙 / P95 / P99 ms | Main 작업 / Present 대기 / Render / GPU 평균 ms |
| --- | ---: | ---: | ---: | ---: |
| Host 기준 → 변경 | 2,099 / 1,812 → 1,929 / 1,648 | 0.041 → 0.013 | 31.33 / 29.83 / 44.66 / 54.50 → 31.56 / 30.18 / 44.84 / 53.08 | 15.97 / 15.33 / 3.26 / 18.14 → 15.86 / 15.72 / 3.12 / 18.52 |
| Client 기준 → 변경 | 779 / 652 → 613 / 488 | 0.043 → 0.014 | 28.01 / 27.60 / 40.39 / 46.33 → 28.50 / 27.92 / 40.96 / 49.68 | 8.74 / 19.31 / 3.32 / 15.54 → 8.87 / 19.67 / 3.35 / 16.18 |

`BenchBase-Audio-20261128-124225855`과 `Candidate-Audio-20261128-123808858`은 구역마다 3초 예열 뒤 600프레임과 양쪽 카메라를 기록했다. 아래 Host 표본에는 두 피어의 Unity 타임라인 기록 비용이 포함된다. 산악·강·성채·지하·복로의 Host 카메라 위치와 방향은 표본의 기록 정밀도에서 일치했다. 전체 지도는 열기 전 이동량에 따라 위치가 약 5cm 달랐다.

| 상태 | GC 중앙값 B/프레임 | 프레임 간격 평균 / 중앙 / P95 / P99 ms | Main 작업 / Render / GPU 평균 ms |
| --- | ---: | ---: | ---: |
| 산악 HUD | 2,656 → 2,656 | 35.46 / 34.62 / 49.67 / 53.98 → 35.96 / 34.89 / 50.90 / 54.15 | 15.79 / 3.63 / 29.77 → 15.99 / 3.63 / 30.31 |
| 전체 지도 | 2,604 → 2,604 | 16.80 / 16.70 / 17.95 / 19.25 → 16.68 / 16.66 / 17.78 / 18.79 | 7.89 / 0.38 / 5.18 → 7.20 / 0.35 / 5.10 |
| 강 HUD | 2,884 → 2,884 | 18.23 / 17.79 / 23.31 / 26.09 → 17.87 / 17.22 / 22.55 / 25.54 | 14.70 / 3.06 / 12.84 → 14.99 / 3.16 / 12.90 |
| 성채 HUD | 2,848 → 2,848 | 19.27 / 18.69 / 25.77 / 30.40 → 18.17 / 17.53 / 22.81 / 26.26 | 14.57 / 2.98 / 13.63 → 14.82 / 3.05 / 12.94 |
| 지하 HUD | 2,376 → 2,336 | 29.83 / 30.28 / 46.02 / 52.75 → 26.76 / 28.28 / 41.99 / 45.07 | 13.66 / 1.09 / 21.40 → 13.62 / 1.12 / 19.61 |
| 복로 HUD | 2,800 → 2,760 | 26.42 / 24.82 / 38.73 / 50.68 → 23.10 / 22.99 / 29.06 / 33.55 | 15.56 / 3.50 / 21.09 → 15.69 / 3.55 / 17.98 |

`MeasuredBase-Keypad-20261128-115403555`과 `Candidate-Keypad-20261128-124858381`도 실제 두 1600×900 창에서 비교했다. 기준은 수집기 초기화 프레임을 제거한 599×3프레임, 후보는 600×3프레임이다. Host GC 중앙값 2,608 B/프레임과 Client 648 B/프레임이 각각 일치했다. Host의 프레임 간격 평균/중앙/P95/P99는 29.91/28.65/46.51/58.41→27.36/26.14/41.10/51.48ms, Main 작업/Render/GPU 평균은 14.52/1.08/17.15→12.57/1.05/14.47ms였다. 판정과 자원 회귀를 확인한 표본이며 이 시간 차이를 변경 코드에 귀속하지 않는다.

후보의 구역별 포함 CPU 시간은 `GameplayPresentation.Refresh` 평균 0.10–0.13ms, 카메라 0.02–0.04ms, 캐릭터 `LateUpdate` 0.02–0.03ms였다. Host의 뗏목 `FixedUpdate`는 프레임당 0.05–0.14ms였다. 산악 HUD는 약 30ms GPU 시간이 남았다. 이 표는 배치된 고정 시점으로 전환·지도·HUD의 회귀를 확인한다. 조작 중 물리나 Animator의 개별 연산 비용, 피크 PvP 부하는 `NOT_MEASURED`다.

접지·겹침 결과 배열은 전체 히트를 순회하는 판정 계약을 따르므로 이번 범위에선 교체하지 않았다. HUD·이름표·지도 갱신 전체를 재작성할 근거는 표본에서 확인되지 않았다. 반복 전환 뒤 관측 자원 수를 근거로 추가 풀링이나 세션 수명 변경도 제외했다.

### 오디오 CPU와 스트리밍

`Export-20261128-124733387`과 `Export-20261128-124642909`는 기준·후보 두 피어의 각 600프레임에서 Unity Audio Profiler의 지표를 추출했다. 아래 값은 Host 평균이며 CPU 단위는 Audio 모듈의 %다. 결과는 별도 기준 캡처의 120프레임이다.

| 상태 | Total CPU 기준 → 후보 | DSP 기준 → 후보 | Streaming 기준 → 후보 | 실제 재생 |
| --- | ---: | ---: | ---: | ---: |
| 메뉴 | 2.28 → 2.01 | 1.15 → 0.98 | 0.90 → 0.80 | 1 |
| 산악 | 2.15 → 2.18 | 0.89 → 0.90 | 1.17 → 1.19 | 2 |
| 강 | 2.70 → 2.75 | 0.98 → 0.99 | 1.48 → 1.51 | 3 |
| 성채 | 2.30 → 2.36 | 0.93 → 0.94 | 1.16 → 1.19 | 2 |
| 지하 | 2.47 → 2.49 | 0.92 → 0.91 | 1.42 → 1.44 | 3 |
| 복로 산악 | 2.20 → 2.30 | 0.90 → 0.91 | 1.13 → 1.21 | 2 |
| 결과 | 1.49 | 0.83 | 0.58 | 1 |

경기 구간의 `AudioService.LateUpdate`는 후보 Host에서 프레임당 0.034–0.074ms였다. 스트림 1–3개에서 Decode 버퍼는 124–372KB, 전체 오디오 메모리 카운터는 약 3.45–3.90MB였다. 25개 슬롯 중 실제로 재생된 수를 표에 표시했다. 안정 표본의 수락된 일회성 큐는 0건이었다. 전환의 Crossfade, 강물·비·용암, 보석 관련 큐, 방 종료 뒤 메뉴 음악과 과거 큐 미재생은 후보의 직접 경로에서 확인했다. 독립 Decode CPU와 지속 교전의 큐 발생률은 `NOT_MEASURED`다. 계측된 메인 스레드·믹서 비용에서 채택할 오디오 최적화 후보는 없었다.

### 반복 전환과 수명

`MeasuredBase-Life-20261128-114336642`은 메뉴↔설정, Client의 메뉴↔같은 방 대기실, 인게임 Esc↔설정, 전체 지도 열기/닫기를 각 10회 수행했다. `MeasuredBase-Keypad-20261128-115403555`은 두 실제 D3D11 창에서 승인된 E 입력과 Esc로 키패드를 각 10회 열고 닫았다. 두 피어의 오답·정답, 입력자 전용 큐, 지하문과 재입장도 검증했다.

| 전환 | Host의 관측 결과 |
| --- | --- |
| 메뉴·설정 | 루트 1, Canvas 2, EventSystem 1, 미리보기 0이었다. 시작 직후 생성 중인 경계 메시가 표본 사이에 추가됐다. |
| 대기실 왕복 | 대기실의 미리보기와 RenderTexture가 앞뒤에 각각 2개였다. 메뉴로 나간 Client에서는 미리보기와 경기 NetworkObject가 해제됐다. |
| Esc·설정 | 오브젝트 수와 RenderTexture 개수가 일치했다. Unity 할당 메모리는 165.419→165.422MB였다. |
| 전체 지도 | 배경 RenderTexture는 닫힘 0, 열림 1, 다시 닫힘 0이었다. 매번 월드 카메라를 복구했다. 닫힘 기준 Unity 할당은 163.20→164.28MB, 예약은 296.99→313.77MB였다. |
| 키패드 | 10회 전후 동일한 오브젝트·RenderTexture 수를 관측했다. Unity 할당은 162.718→162.767MB였고 Mono 사용량은 12.52→12.91MB였다. |

같은 실행에서 루트 1개, EventSystem 1개, 사용 중인 Listener 1개, AudioSource 슬롯 25개, 지도 텍스처 4장, 고정 다리 공유 메시 3개를 반복 관측했다. 복로 전환 시 지도 프레임이 해제됐고 실제 Relay 재입장 뒤 HUD가 복원됐다. Host 퇴장, Client의 종료 수신, 새 방 생성과 정리도 통과했다. `MeasuredBase-Rematch-20261128-115111959`은 같은 방 재경기 두 회를 통과했다. 표본에 따른 예약 메모리 차이와 씬 캐시가 관측됐다. 장시간 힙 생존 분석, 구독·Coroutine 개수, GPU 메모리 전체는 `NOT_MEASURED`다.

### 후보의 직접 회귀

- `Candidate-Rematch-20261128-122749427`은 승패, 승인 닉네임, 서버 경기 시간과 1시간 표기 경계, Finished의 재입장, 같은 방 재경기 두 회와 새 경기에서의 자원 개수 복원을 양쪽에서 확인했다.
- `Candidate-Pole-20261128-123013886`은 두 D3D11 Relay 피어의 산악 첫 역할 교대와 승인된 착지를 통과했다. 경계 메시 전후 해시는 단독 Player에서 비교했다.
- `Candidate-Settings-20261128-123222656`은 두 피어의 설정, Esc 메뉴, 오디오 풀과 방 정리를 통과했다. 실행에 사용한 로컬 설정 복원도 확인했다.
- `Candidate-Keypad-20261128-124858381`은 양쪽에서 10회 키패드 왕복, 입력 초기화, 오답·정답, 지하문과 Relay 재입장을 통과했다.
- `Candidate-Audio-20261128-123808858`은 실제 Relay에서 준비와 시작, HUD, 지도와 상대·보석 마커, 복로 전환, 구역별 오디오, 재입장 및 방 정리를 통과했다. 전체 월드, 경기 완주, 전체 E2E Relay와 별도 PC의 사람 플레이테스트는 보류다.

### 빌드와 증거

Development 파일 합계는 303,887,975→303,889,378B다. 후보 크기에는 수정된 격리 테스트도 포함된다. `Normal-20261128-123304473`은 저장된 Frame Timing Stats 0과 `BuildOptions.None`으로 빌드한 230,379,567B의 일반 Player다. `Normal-Normal-20261128-123740220`은 실제 D3D11 창에서 계측 플래그로 시작해 일반 부팅을 확인했다. 어셈블리의 프로브와 Relay 테스트 타입 여섯 개가 제외됐다. 최초 일반 부팅의 런처는 종료 직후 로그 파일 잠금으로 설정 복원을 검증하지 못했다. 런처 수정 후 재실행은 직전 설정 복원을 확인했다. 비교 가능한 완전 재빌드 시간과 GPU 메모리 총량은 `NOT_MEASURED`다.

선택 로컬 증거는 Git이 무시하는 `Docs/Development/RuntimeOptimization/V1/`이다. 빌드·실행별 소스와 어셈블리 SHA-256, 시작 옵션, 화면·카메라 조건, 입력 검증, Unity 타임라인과 카운터를 보관했다. 공식 캡처 240장, 배포 실행 파일 세 개, ZIP 두 개와 미추적 디자인 PDF는 시작·종료 전 해시를 대조했다. 형상 해시·화면 표기와 직접 회귀를 검증했으므로 공식 스크린샷 게시를 생략한다. [실행 절차](PlaytestGuide.md#runtime-cpu-allocations-audio-and-resource-lifetime)

## V3-NET-BASELINE · Network traffic and resilience

기준 소스는 `bda29df`다. 두 Windows Development Player를 같은 Ryzen 7 4700U / Radeon PC에서 실제 보안 Relay에 접속했다. Windows 11 Pro 10.0.26300, 물리 메모리 표시 7,781,632KiB, 실제 1024×720 D3D11 창 두 개, 60 FPS 상한, VSync 0, 0.02초 Fixed Timestep, 30Hz NGO다. Run마다 exe와 managed assembly의 SHA-256, 적용 읽기값, 독립 파일과 OS 창 핸들을 보관했다. RTT 통계는 0 및 비연결을 제외한 최근 신뢰성 RTT 표본이며, 대기실 Client 표본은 새 신뢰성 송신이 없으면 이전 RTT를 유지한다. 정상 상태 표와 접속·복구 구간을 분리했다. [계측 계층과 제약](../Architecture/NetworkBaseline.md)

### 정상 Relay 트래픽

`Final-A-20261128-161326005`의 A 표본이다. 전송량은 UTP 드라이버 계층의 B/s, 패킷은 해당 측정 구간 총수다. 순서는 행별 Tx/Rx다. 백분위는 최근접 순위다.

| 피어·구간 | 초 / RTT 표본 | RTT 평균 / 중앙값 / P95 / P99 / 최대 (ms) | RTT 인접 표본 Δ P95 (ms) | UTP Tx/Rx B/s | UTP Tx/Rx 패킷 | 신뢰성 간극/재전송 |
| --- | ---: | --- | ---: | ---: | ---: | ---: |
| Host 대기실 | 31.76 / 123 | 119.7 / 118 / 142 / 152 / 155 | 34 | 5,229 / 1,686 | 476 / 412 | 0 / 63 |
| Client 대기실 | 31.71 / 123 | 128 / 128 / 128 / 128 / 128 | 0 | 1,681 / 5,317 | 410 / 483 | 0 / 0 |
| Host 이동 | 32.06 / 123 | 137.2 / 136 / 165 / 185 / 187 | 41 | 9,115 / 6,555 | 1,239 / 1,232 | 0 / 10 |
| Client 이동 | 31.97 / 123 | 132.7 / 131 / 160 / 191 / 208 | 42 | 6,525 / 9,160 | 1,223 / 1,243 | 0 / 11 |

| 피어·구간 | NGO RPC Tx/Rx | 변수 Δ 메시지 Tx/Rx | Transform Tx/Rx | TimeSync Tx/Rx | 관측 마커 합계 Tx/Rx |
| --- | ---: | ---: | ---: | ---: | ---: |
| Host 대기실 | 0 / 0 | 392 / 0 | 0 / 0 | 31 / 0 | 423 / 0 |
| Client 대기실 | 0 / 0 | 0 / 387 | 0 / 0 | 0 / 31 | 0 / 418 |
| Host 이동 | 0 / 0 | 407 / 12 | 916 / 959 | 32 / 0 | 1,355 / 971 |
| Client 이동 | 0 / 0 | 12 / 404 | 955 / 919 | 0 / 32 | 967 / 1,355 |

이동 중 Transform은 피어별 약 29–30 메시지/초였다. Host는 대기실에서도 변수 Δ 메시지를 12.34회/초 보냈다. 어떤 필드가 그 메시지를 유발했는지와 반복 필요성은 미확인이다. 취합 시점과 로컬 호스트 실행 여부에 따라 두 피어의 마커 총수가 달라질 수 있다. Ready·Start, combat, 픽업과 재경기는 별도의 사건으로 계측했다.

| A 구간 | Host/Client 프레임 간격 중앙값 (ms) | GPU 프레임 중앙값 (ms) | 프로브 CPU (ms/frame) |
| --- | --- | --- | --- |
| 대기실 | 19.87 / 17.50 | 17.66 / 16.37 | 0.216 / 0.205 |
| 이동 | 21.59 / 21.44 | 19.40 / 19.58 | 0.220 / 0.201 |

이동에서 선택된 NGO 메시지 수신·처리 마커는 Host 40.60ms / 1,413프레임, Client 48.20ms / 1,417프레임이었다. 전체 프레임 관측 할당은 Host 11.5kB/frame, Client 9.5kB/frame이다. 여기에는 계측 파일, 입력 Driver와 전체 앱 할당이 포함된다. 네트워크 전용 관리 할당과 UTP 소켓·잡의 독립 비용은 `NOT_MEASURED`다.

| 짧은 사건 구간 | Host/Client 표본 길이 (초) | Host Tx/Rx B/s | Client Tx/Rx B/s | 사건 및 관측한 RPC Tx/Rx |
| --- | --- | --- | --- | --- |
| A 전투 | 4.15 / 4.15 | 7,461/3,937 | 3,719/7,355 | 타격·잡기·던지기 각 1회. Host 3/0, Client 0/3 |
| A 보석부터 결과 | 6.30 / 6.23 | 6,034/2,453 | 2,455/6,130 | 양쪽 픽업 경합, 승인 소유자와 결승 각 1회. Host 1/2, Client 2/1 |
| A 같은 방 재경기 | 8.56 / 8.92 | 5,125/1,479 | 1,507/5,173 | 새 NGO 씬과 카운트다운 1회. Host 2/4, Client 4/2 |
| C 다리 가드 | 0.51 / 0.53 | 4,706/4,619 | 5,530/4,608 | 일단 양손을 잡은 뒤 전진·보류·재개·반납 각 1회. Host 0/6, Client 9/0 |

사건 구간은 피어별 첫·마지막 유효 전송 표본의 차이다. 로컬 Host RPC와 마커 초기 등록 이전의 짧은 입력은 별도 Driver 승인 로그에서 확인했다. 이 구간들은 지속 비율과 분리하며 입력별 RPC 메서드 빈도 및 직렬화 바이트는 `NOT_MEASURED`다.

### 실제 송신 임페어먼트

UTP 설정은 피어마다 송신 지연 ms / 지터 ms / 손실 확률 %다. 수신 측 추가 설정은 0이다. RTT와 전송량은 두 피어가 같은 입력을 사용한 Outbound 정상 이동 구간이다. 별도 시퀀스 시험은 피어당 300개의 비신뢰 NGO 메시지를 보냈다. 수신 누락 및 신뢰성 시퀀스 간극은 각각 해당 계층의 지표다. B의 무손실 설정에서도 신뢰성 간극은 관측됐다.

| 프로필 / 설정 | 피어 (초 / 표본) | RTT 평균/중앙값/P95/P99/최대 (ms) | Δ P95 (ms) | UTP Tx/Rx B/s | 신뢰성 간극/재전송 | 시퀀스 수신 누락 |
| --- | --- | --- | ---: | --- | --- | ---: |
| A · 0/0/0 | Host / Client | 위 정상 이동 표 참조 | 41 / 42 | 9,115/6,555 · 6,525/9,160 | 0/10 · 0/11 | 0 / 0 |
| B · 50/10/0 | Host (32.13 / 124) | 227.1/226/254/273/280 | 40 | 9,362/6,768 | 11/49 | 0 |
| B · 50/10/0 | Client (32.18 / 125) | 224.9/225/251/259/261 | 34 | 6,736/9,409 | 12/42 | 0 |
| C · 100/30/1 | Host (32.13 / 123) | 338.5/338/374/400/404 | 56 | 8,876/6,369 | 56/25 | 3 |
| C · 100/30/1 | Client (32.20 / 123) | 337.4/337/373/391/394 | 48 | 6,350/8,935 | 72/41 | 2 |
| D · 150/50/3 | Host (32.13 / 123) | 445.0/443/492/502/503 | 61 | 8,712/5,786 | 110/65 | 9 |
| D · 150/50/3 | Client (32.15 / 123) | 446.8/444/493/524/525 | 66 | 5,757/8,763 | 116/60 | 5 |

B·C·D는 시뮬레이터 설정을 0/0/0으로 복원한 뒤 8초 이동에서 RTT 중앙값 Host/Client 132/128ms, 132/131ms, 134/134ms로 돌아왔다. C는 링 버퍼 수정 직전 Development Player에서 UTP·복구를 측정했다. 두 빌드의 Relay·시뮬레이터 적용·이동 입력과 UTP 카운터 호출은 같다. C의 당시 NGO 마커 합계는 폐기했다.

### 상태와 복구

- A–D에서 각각 두 Runtime Ready, Client Ready·취소, 취소 후 Start 거부, 서버 3초 카운트다운과 Outbound 진입을 두 피어가 관측했다. 실제 입력으로 이동과 상대 복제를 확인했다. Outbound의 Client 수동 재입장은 기존 슬롯·닉네임·망토·체크포인트·경기 식별자와 오브젝트 수를 복원했다. Client 조인 요청부터 두 Runtime Ready까지 A/B/C/D/E는 3.68/3.94/3.83/4.10/3.82초, 실제 양쪽 조작 확인까지 8.34/8.58/8.49/8.70/8.47초였다. 인증과 NGO 씬 복원의 독립 단계별 시간은 `NOT_MEASURED`다.
- E에서는 Client가 Ready 후 Start 전에 연결을 종료했다. 서버는 기존 Ready를 지웠고 이전 준비 상태로 낸 Start를 거부했다. 양쪽이 수동 재입장과 다시 승인된 카운트다운, 두 번째 Outbound 재입장과 조작 복구를 통과했다. 정상 Relay에서 Client는 명시적인 Host 종료 안내를 받았다. Host는 새 방을 만들고 초기 대기실을 확인했다.
- A와 C 전투의 실제 클릭·이동·F 입력으로 타격, 잡기, 던지기와 이전 생명 요청 거부를 두 피어가 확인했다. 초기 C 실행의 Host 종료 대기는 UTP 타임아웃보다 먼저 끝났다. 후보에서 양쪽 설정 복원과 종료 대기를 확인한 뒤 A와 C가 통과했다.
- A와 C 결과 픽스처는 기존 기준과 같이 픽업 가능한 보석을 사전 배치하고, 실제 승인 경로로 이전 ActionRevision과 보석 revision 요청을 거부했다. 근접 픽업 경합에서 양쪽이 단일 소유자와 같은 Return sequence를 확인했다. 소유자가 저장 결승에 걸어 들어가 서버 승자와 정지 시간을 공유했다. Finished 수동 재입장과 같은 방 재경기에서 결과·보석 상태·닉네임·망토·기존 슬롯, 새 경기 ID, 이전 오브젝트 제거, 기존 설정 및 새 Ready·Start를 확인했다. 실제 봉인 퍼즐은 이 픽스처의 측정 범위 밖이다.

### 다리 보류 가드

Relay 양쪽이 개발 전용 시험 구간에 생산 스폰 경로로 처음 배치돼 실제 E 입력과 운반 입력을 사용했다. 서버의 기존 2.5m 검사에 입력되는 위치 표본을 결정적으로 공급했다. 정상 A의 첫 검증에서 목재 z=332.0500, 현재와 다음 손잡이 z=332.0500 / 332.1000, Client 제공 표본 z=329.5750에서 실제 보류 분기에 진입했다. 현재 거리 2.475m는 유효하고 다음 거리 2.525m는 범위를 초과했다. 최신 서버 위치를 다시 읽을 때 운반이 재개됐으며 현재 거리 2.55m 표본에서 양쪽이 반납을 확인했다. 이 검증은 분기를 직접 실행한 픽스처 근거이며, 실제 Relay 손실만으로 가드가 자연 발생하는지와 QA-03 및 원본 아홉 번째 운반의 원인은 여전히 미확정이다.

`Final-Guard-C-20261128-161258550`에서도 네 분기를 관측했다. 서버 12.35286초에 보류됐고, 12.77475초에 Client의 실제 복제 위치가 z=332.0000에서 332.0239로 갱신된 뒤 운반을 재개했다. 12.79159초의 현재 범위 이탈 표본은 반납을 일으켰다. 피어별 실제 캡슐과 서버 위치·손잡이·범위 검사를 각각 기록했다. 적용된 C의 지연·지터·손실은 실행 후 양쪽에서 0/0/0으로 복원됐다.

### 발견 사항과 변경 판단

- **NET-01 · 종료 신호와 단절 대기.** C 결과 사례에서 Host는 원래 방을 종료하고 새 방을 생성했다. 첫 Client 실행은 기존 드라이버가 약 30초 후 정리됐지만 명시적 종료 안내 검사를 통과하지 못했다. `Close-Classify-C-20261128-162845869`에서 동일한 클라이언트 지연을 재현했다. 기존 드라이버는 마지막 시작 확인 뒤 30.15초에 정리됐으며 세션은 `Connection`으로 분류됐다. 새 방 생성과 같은 방 재경기는 양쪽 검증을 통과했다. C·D의 별도 Outbound 종료에서도 Host가 Client의 단절을 감지하기 전 29.91초/29.57초 동안 3.18MB/2.74MB를 송신했다. 신뢰성 재전송은 9,199/8,221건이며 수신은 1.84/1.73kB였다. 이는 통제된 Client 종료에서 관측한 전환 구간이고 지속 플레이의 B/s와 분리한다.
- 후속 [V3-NET-CLOSE-01](#v3-net-close-01--graceful-session-shutdown)의 완료 기준은 C/D 각 3회 연속 Client의 명시적 종료 확인과 새 방 참가, 피어 도달 불가 시 안전한 타임아웃 복구, Finished·Outbound 수동 재입장 및 같은 방 재경기다.
- 정상 이동과 대기실에서는 전송량 병목이나 상태 불일치를 관측하지 않았다. 관측된 대기실 변수 Δ를 필드에 귀속한 뒤에만 반복성 개선을 판단할 수 있다. Tick Rate, 신뢰성 채널, RPC 최소 간격, 변수 직렬화와 Transform 동기화는 기준 그대로다.

개별 RPC 메서드의 전체 빈도와 바이트, 변수별 변경·전송, 실제 와이어 계측과 Relay 서비스 내부 비용, 네트워크 전용 관리 할당 및 장기 자원 수명은 `NOT_MEASURED`다. 분리 PC의 사람 시험과 전체 월드·전체 경기·전체 E2E Relay는 보류했다.

### 빌드와 증거

`Build-Dev-20261128-160758718`은 정상 프로파일 계측과 주 집중 사례에 사용했다. `Build-Dev-20261128-162625141`은 종료 분류 재실행에 사용했다. 두 빌드와 각 실행에는 입력·실행 파일·관리 어셈블리의 SHA-256을 보관했다. `Build-Normal-20261128-163030295`는 별도 `BuildOptions.None` 빌드다. `NormalBoot-20261128-163321169`는 실제 D3D11 창에서 시험 플래그를 주고 부팅했으며 계측 타입·가드 및 RPC 시험 진입점의 어셈블리 제외와 파일 미생성을 확인했다.

선택 로컬 증거는 Git이 무시하는 `Docs/Development/NetworkBaseline/V1/`이다. 공식 캡처 240장, 배포 실행 파일 세 개와 ZIP 두 개, 미추적 디자인 PDF의 원래 해시를 대조했다. 공식 스크린샷 게시를 생략한다. [재현 명령](PlaytestGuide.md#network-traffic-and-resilience-baseline)

## V3-NET-CLOSE-01 · Graceful session shutdown

기준은 `3ee464cbc8c8c7c456d12092b051f8c4b1ee3de6`이다. Unity 6000.3.27f1, NGO 2.13.3, UTP 2.7.4, Multiplayer Services 2.4.1을 사용했다. 같은 Windows PC에서 두 D3D11 Development Player와 실제 보안 Relay를 사용했다. Profile A는 송신 0/0/0, C는 100ms/30ms/1%, D는 150ms/50ms/3%이며 두 피어의 적용값을 읽어 확인했다. 실행별 빌드 해시, 드라이버 세대, 상대 NGO ID, 경기 ID, UTC 종료 시각을 기록했다. [재현 절차](PlaytestGuide.md#graceful-session-shutdown)

### NET-01 재현과 원인

- 기존 빌드의 `Base-C-20261128-174554694`에서 새 경기 시작 확인 30.13초 뒤 Client 드라이버가 닫히고 `Connection`으로 분류됐다. UTC를 추가한 `Trace-Base-C-20261128-175153098`에서 Host는 기존 종료 사유를 요청했고 0.027초 뒤 Multiplayer Services 퇴장을 시작했다. Host 드라이버는 종료 요청 약 0.129초 뒤 닫혔다. Client는 해당 사유 수신 없이 30.271초 후 `Connection`을 기록했다. 기존 `Close-Classify-C-20261128-162845869`의 분류와 일치했다.
- 설치된 NGO의 `DisconnectClient(reason)`은 종료 사유를 큐에 넣은 뒤 즉시 상대 연결을 정리한다. UTP의 큐 처리와 마지막 드라이버 업데이트는 상대 수신 확인을 기다리지 않는다. Multiplayer Services는 NGO 종료 뒤 Relay 핸들러를 정리하고 방을 삭제한다. 이 순서에서 지연·손실이 있는 연결의 종료 사유 전달 기회가 제한됐다. Client 수신·분류 기록에서는 UI나 테스트 기한에서 사유가 유실된 증거가 없었다. 정확한 UTP 내부 큐 잔류, 물리 패킷 유실과 Relay 내부 상태는 `NOT_MEASURED`다.
- Host는 연결이 살아 있을 때 신뢰성 메시지를 보내고 Client 퇴장 메시지를 수신 확인으로 사용한다. 서버는 해당 연결만 끊고 Host 종료 중에는 새 승인 요청을 받지 않는다. 정상 Client 퇴장도 같은 메시지를 사용하므로 Host가 현재 슬롯을 일찍 해제할 수 있다. 최대 2초 대기는 종료 메시지 교환에 적용한다. Client가 Host 종료를 받았지만 종료 콜백을 못 받으면 2초 후 자체 정리를 시작한다. 사유를 받지 못한 피어의 기존 30초 타임아웃과 `Connection` 복구를 유지한다. [런타임 계약](../Architecture/Multiplayer.md#방-종료-신호와-정리-순서)

### 정상 종료와 직접 세션 회귀

아래 시간은 Host의 종료 승인 UTC로부터 초 단위로 계산했다. RTT는 종료 직전 UTP 신뢰성 채널의 Host/Client 순간값이다. C와 D에서 각각 세 차례 연속 Client의 사유 수신과 ACK, `HostLeft`, 한국어 방 종료 안내, NGO와 Multiplayer Services 정리 및 새 방 참가를 확인했다.

| Profile · 경로 · 실행 시각 ID | RTT ms | Client 수신 / Host 확인 | Client 안내 / NGO 종료 / 세션 정리 | 새 방 생성 / 참가 |
| --- | ---: | ---: | ---: | ---: |
| A · Outbound · `180044639` | 144 / 130 | 0.092 / 0.149 | 0.395 / 0.255 / 0.765 | 4.510 / 8.127 |
| C · Outbound · `175517199` | 321 / 318 | 0.172 / 0.329 | 2.357 / 2.204 / 2.723 | 4.740 / 8.397 |
| C · Finished · `175621556` | 283 / 302 | 0.149 / 0.312 | 2.324 / 2.171 / 2.676 | 4.498 / 8.112 |
| C · 재경기 후 Outbound · `175706890` | 355 / 316 | 0.177 / 0.329 | 2.356 / 2.203 / 2.544 | 4.673 / 8.425 |
| D · Outbound · `175802637` | 438 / 409 | 0.184 / 0.393 | 2.381 / 2.235 / 2.780 | 4.758 / 8.541 |
| D · Finished · `175856360` | 450 / 400 | 0.663 / 0.854 | 2.844 / 2.689 / 3.247 | 5.846 / 9.690 |
| D · 재경기 후 Outbound · `175946981` | 413 / 433 | 0.206 / 0.393 | 2.395 / 2.245 / 2.752 | 4.763 / 8.411 |

두 피어 모두 대기실 Ready 초기화와 재승인, Host Start, Outbound 수동 재입장의 닉네임·망토·체크포인트와 이동 복구를 통과했다. C/D의 Finished 재입장에서는 승자 슬롯, 정지된 서버 시간, 보석 소유와 연출을 확인했다. 재경기에서는 이전 동의·행동 revision 거부와 새 카운트다운을 확인했다. 새 방에서 이전 플레이어 객체·입력이 남지 않았고 준비 상태와 보석이 초기화됐다. UI 및 오디오 Listener는 각각 하나였고 로컬 설정이 유지됐다. A/C/D Outbound 로그에서 세션 정리 뒤 메뉴 음악과 코스 앰비언스 해제를 관측했다.

### 도달 불가와 전환 구간 트래픽

- `Matrix-D-networkCloseUnreachable-20261128-180133271`은 Host 종료 직전 Client의 UTP 송수신 손실을 100%로 설정하고 읽어 확인했다. Host는 ACK 없이 2.025초에 Multiplayer Services 정리를 시작해 2.819초에 완료했다. Client는 약 30초 만에 `Connection`으로 복구했다. Host 승인 기준 Client 분류 29.830초, 안내 29.954초, NGO 종료 29.933초, 세션 정리 30.536초, 새 방 생성 6.474초 및 참가 34.157초였다.
- `Matrix-C-networkCloseClientLoss-20261128-180237053` 및 `Matrix-D-networkCloseClientLoss-20261128-180355180`은 Host가 기존 방을 유지한 상태에서 Client 통신을 차단했다. 두 Client 모두 `Connection`으로 복구했고 Host가 슬롯을 정리한 뒤 기존 방에 수동 재입장했다. 이후 Host 정상 종료와 대체 방 참가도 통과했다.

| Outbound Client 종료 경로 | Profile | Host 슬롯 해제 | Host UTP 송신 / 수신 | 신뢰성 재전송 |
| --- | --- | ---: | ---: | ---: |
| 기준 빌드 · Client 로컬 NGO 종료 | C | 29.91초 | 3.18MB / 1.84kB | 9,199 |
| 기준 빌드 · Client 로컬 NGO 종료 | D | 29.57초 | 2.74MB / 1.73kB | 8,221 |
| 후보 · 정상 퇴장과 수신 확인 | C | 0.160초 | 1,585B / 685B | 연결 중 차분 표본 없음 |
| 후보 · 정상 퇴장과 수신 확인 | D | 0.252초 | 2,142B / 1,205B | 연결 중 표본 0 |
| 후보 · Client UTP 송수신 차단 | C | 30.207초 | 1,459,317B / 1,953B | 4,160 |
| 후보 · Client UTP 송수신 차단 | D | 30.242초 | 1,040,844B / 1,953B | 3,039 |

송수신량은 종료 이벤트를 둘러싼 0.25초 주기의 드라이버 누적값 차분이다. 마지막 연결 표본까지의 재전송 차분이며 전환 경계 전체의 정확한 수를 뜻하지 않는다. 완전 차단 실험에서는 신뢰성 수신 증가와 간극 증가가 모두 0으로 관측됐다. 기준과 후보의 강제 종료 방식 및 직전 부하가 달라 차단 구간의 재전송 수치 차이를 최적화 효과로 귀속할 수 없다. 정상 퇴장에서는 신호 수신 직후 슬롯 해제를 확인했고, 실제 두절에서는 약 30초 대기와 재전송이 남았다.

### 일반 Player와 증거 범위

`Build-Normal-20261128-180515878`의 `BuildOptions.None` Player 두 개를 실제 Windows D3D11 1280×720 창에서 검증했다. `NormalRelay-20261128-180903346`에서 Windows 키보드·마우스 입력으로 Ready와 Start, Esc 종료 승인, Client의 기존 한국어 방 종료 안내, Host 새 방 생성과 Client 참가 및 퇴장을 확인했다. NGO 어셈블리에 UTP 시뮬레이터 설정이 없고 게임 어셈블리에는 계측과 시험 드라이버가 없었다. 시험 플래그를 주고 실행해도 증거 파일이 생성되지 않았다. 첫 일반 Player 시도는 창 포커스에서 중단됐고 런처를 수정해 동일 빌드로 통과했다.

공유 변경 파일은 Git에 추적한다. 선택적 로컬 실행·빌드·시각 증거 및 SHA-256은 Git 무시 경로 `Docs/Development/NetworkClose/V1/`의 `Build-Dev-20261128-175207804`, 각 실행 디렉터리와 `latest-summary.txt`에 보관한다. 별도 Relay 내부 자원 해제 시각과 정확한 와이어 손실은 미계측이다. 공식 캡처 240장, 배포 실행 파일 세 개와 ZIP 두 개 및 미추적 디자인 PDF를 기존 해시와 대조했다. 비시각 변경에 공식 캡처 게시를 생략했다. 전체 경기, 월드 및 전체 E2E Relay는 최종 통합으로 보류한다. 2·3차 사람 플레이테스트는 제출 대기다.

## V3-PRES-FOLLOWUP

Unity 6000.3.27f1 Windows D3D11 Development Player 두 개와 실제 Relay를 사용했다. 소스 기준은 `611b3a8`이다. 선택적 로컬 증거는 무시 경로 `Docs/Development/Presentation/V3-PRES-FOLLOWUP/` 아래에 있으며 빌드별 입력 diff, 명령, Player 및 관리 어셈블리 SHA-256, 실행별 로그와 이미지가 있다. 기준은 `Build-Dev-20261128-183321799`, 후보는 `Build-Dev-20261128-183932385`다. [재현 절차](PlaytestGuide.md#v3-pres-followup-pole-and-transition-evidence)

### QA-05 막대 착지 전환

양쪽 피어에서 저장 산악 경로의 첫 착지와 역할 교대, 상이한 봉우리 사이의 Pivot 이동, 기존 32m 거리 및 지지 검사, 그립 해제가 기준·후보 각각 3회 통과했다. 초기 그립 위치만 픽스처로 배치했고 이후에는 실제 조향과 서버 역할 교대 요청을 사용했다. 기준의 두 번째 회차에는 후보 Editor 빌드가 겹쳤다. 각 피어의 각 캐릭터 프레임에서 두 손 중 큰 오차를 m로 집계했다. 착지 전환은 Orbit의 `Rotating`→`Landed`부터 Animator의 안정 Idle 전까지다. 교대 표본은 피어가 역할 변경을 본 뒤 16프레임이다.

| 구간 | 기준 표본 | 기준 중앙값 / P95 / 최대 (m) | 후보 표본 | 후보 중앙값 / P95 / 최대 (m) |
| --- | ---: | --- | ---: | --- |
| Pivot 정지 | 24,852 | 0.00002 / 0.00002 / 0.00004 | 23,563 | 0.00002 / 0.00002 / 0.00004 |
| Pivot 이동 | 12,173 | 0.00002 / 0.00002 / 0.00004 | 12,453 | 0.00002 / 0.00002 / 0.00004 |
| 공중 Orbit | 32,956 | 0.00002 / 0.00002 / 0.00003 | 33,318 | 0.00002 / 0.00002 / 0.00003 |
| Orbit 착지→정지 | 167 | 0.17356 / 0.17394 / 0.17395 | 87 | 0.00002 / 0.00002 / 0.00002 |
| Orbit 정지 | 2,954 | 0.00002 / 0.00002 / 0.00004 | 1,589 | 0.00002 / 0.00002 / 0.00004 |
| 역할 교대 | 192 | 0.00002 / 0.00002 / 0.00003 | 192 | 0.00002 / 0.00002 / 0.00003 |

기준에서 `Landed` 스냅샷이 활성화되는 순간 공중 Animator 포즈가 남아 있는데 렌더 루트 보정이 0으로 떨어졌다. 왼손 0.06992m, 오른손 0.17395m가 같은 프레임에 관측됐다. 5cm 초과 구간은 격리 기준 회차에서 한 피어·역할에 최대 12연속 프레임(첫 표본부터 마지막까지 188.8ms)이었고, 빌드와 겹친 기준 회차는 104연속 프레임(2,236.4ms)이었다. 후보에서는 관측된 5cm 초과 프레임이 0이었다. 보정 상한은 기존 0.27m이며 후보 착지에서 최대 0.18095m를 사용하고 안정 Idle에서 0m로 돌아왔다. 카메라·막대 끝점·서버 승인·물리 루트는 기존 경로를 사용한다. 사람의 착지 가독성 평가는 남아 있다.

별도 그립 프레임 실행에서 양쪽 정지·공중 장면과 착지 및 교대 직후 각 5프레임을 검토했다. 동기 이미지 저장은 실제 프레임 간격에 영향을 줬으므로 자연스러움의 재생 속도 증거에는 포함하지 않았다. 이미지 저장을 끈 후보 세 회차의 양쪽에서 착지 스냅샷 경계를 넘을 때 보정 벡터 변화는 로그 정밀도에서 0m였고, 이어지는 Animator 전환 중 인접 프레임 최대 변화는 0.06946m였다. 다른 착지 구간과 실제 체감은 사람 검증 범위다.

### QA-08 배너 캡처

원본 PRES-09 동시 실패와 격리 통과의 Player 및 관리 어셈블리 해시는 각각 동일했다. 일반 캡처는 양쪽 960×540, 격리 복로 고정 캡처는 1600×900이었다. 원본 Client는 봉인 일련번호 2의 표시를 기록한 뒤 기한을 넘긴 다음 프레임에서 활성 패널 조회가 실패해 복로 단계에 이르지 못했다. 격리 실행에서는 양쪽이 동일한 복로 일련번호 3을 표시했다. 원본 실패에 실제 복로 미표시가 있었는지는 미관측이다.

현재 기준 격리 재실행에서 봉인 및 첫 보석 획득, 양쪽 복로 캡처와 Seal·GemPickup 재생 이벤트가 확인됐다. 후보 Driver는 전환 일련번호와 Canvas의 실제 활성 표시를 프레임 끝에서 확인한다. 캡처 결과는 게임플레이 통과 마커와 별도로 확인한다. 서버의 카운트다운·봉인 1.5초·복로 2초와 입력/카메라 계약은 같은 코드를 사용한다.

동일 후보 빌드에서 아래 각 실행의 양쪽 필수 배너를 이미지로 확인했다. 값은 같은 일련번호의 서버 시작 시각부터 피어가 유효한 배너를 캡처한 프레임의 추정 서버 시각까지다.

| 실행 | 봉인 Host / Client (ms) | 복로 Host / Client (ms) |
| --- | ---: | ---: |
| 격리, 100% | 16.5 / 135.3 | 18.4 / 165.5 |
| 격리, 0% | 16.9 / 14.6 | 16.5 / 119.8 |
| 두 방 동시 실행, 100% | 33.3 / 278.1 | 40.2 / 181.7 |

동시 실행은 독립된 막대 Relay 방의 두 Player가 봉인·복로 이벤트 시각에 함께 실행된 조건이다. 원본의 부하 규모와 프레임 정지 원인은 미확정이다. 각 경우 서버의 1.5초 봉인 및 2초 복로 기한, 카메라 회전 유지, 잠금 및 stale ActionRevision 거부, 보석 소유자 일치, HUD 복귀를 검사했다. 양쪽 Seal·GemPickup 오디오 이벤트와 0%에서도 나타난 필수 안내를 확인했다. 100% 이미지의 복로 강조와 0%의 장식 억제를 비교했다. 오디오 수치의 사람 청취 평가는 포함하지 않았다.

`Candidate-transitionRecovery100-20261128-190016754`에서는 양쪽 봉인 이미지를 저장한 뒤 Host가 재입장 후 보조 제단 이미지를 찍을 때 활성 카메라가 아직 없어 중단됐다. 해당 증거를 보존했다. 테스트 Driver가 활성 카메라를 기다리도록 한 `Build-Dev-20261128-190651092`의 `Retry-TransitionRecovery-20261128-190944505`에서 양쪽 배너와 캡처, 봉인·복로 중 이탈 및 재입장, 일련번호와 기한 유지, 재입장 시 만료 배너 미재생을 통과했다. 새 로그는 캡처의 실제 경과 시각과 배너 비활성 프레임도 기록한다. 캡처 요청·표시·저장이 같은 프레임이면 추정 서버 시각은 같은 표본이다.

`cameraControls`는 양쪽의 표준 이동·달리기·스태미나·점프, 산악 Pivot/Orbit 입력을 통과했다. `poleRecovery`는 개인 추락 복구, 역학/캡슐 검사, 공중에서 Client가 이탈한 뒤 막대 정리와 생존자 이동을 통과했다. `mountainExchange`는 양쪽 산악 경계 메시와 Collider 부재 단언을 통과했다. 전체 월드·전체 경기·전체 E2E와 2·3차 사람 플레이테스트는 기존 보류 상태다.


## V3-AUDIO-SETTINGS

Windows Development Player, Unity 6000.3.27f1, D3D11. 선택된 AudioMixer 그룹에 동일한 440 Hz 표본을 연속 재생하고 다른 자식 버스를 음소거했다. Unity는 16개 일회성 소스와 9개 지속음 소스, 믹서 이득과 Listener, 음소거 중 재생 상태를 확인했다. WASAPI의 Realtek 기본 출력은 48 kHz 스테레오이며, 아래 수치는 구간별 디지털 RMS다.

| 버스 | 100% | 50% | 0% |
| --- | ---: | ---: | ---: |
| Music | 0.00792457 | 0.00395412 | 0 |
| Gameplay SFX | 0.02240635 | 0.01119375 | 0 |
| Ambience | 0.00627680 | 0.00313078 | 0 |
| UI | 0.02503902 | 0.01251084 | 0 |
| Character Voice | 0.01780102 | 0.00889151 | 0 |
| Master, Music 50% | 0.00395413 | 0.00196949 | 0 |

100%에서 그룹 간 이득 차이는 승인 스냅샷과 일치했다. 50%는 각 출력 진폭의 약 절반이고 Master와 Music을 모두 50%로 설정했을 때 Music 100% 표본의 24.85%였다. UI 음소거 이후에도 Music 소스가 재생됐다. 기존 카탈로그의 일회성 큐 55개와 지속음 출력 연결을 대조했다. 이 측정은 디지털 출력과 저장된 라우팅에 대한 검사이며 사람의 청취 결과는 포함하지 않는다.

로컬 Player에서 여섯 저장값과 슬라이더의 일치, 재실행 복원, 기본값 복원과 닉네임 유지, 화면 모드의 확인·취소·15초 만료를 검증했다. Relay `settings`의 두 D3D11 Player에서 방 생성·참여, Host 편집과 Client 독립성, 수동 재입장, 메뉴 복귀, 설정·확인 모달의 Esc 우선순위를 통과했다. 첫 Relay 검사에서 두 프로세스가 Windows PlayerPrefs를 공유하면서 Client가 Host의 새 값을 읽었다. 실행 중 값을 프로세스별로 유지하는 수정 후 두 피어가 통과했다. 별도 Relay `rematch`에서 각 버스에 서로 다른 비기본값을 주입한 뒤 두 피어가 두 번 같은 방에서 경기 씬을 재구성했고 여섯 값이 유지됐다. 이 검사는 별도 경기 상태를 구성하는 집중 검증이다.

메인 메뉴와 경기에서 세 탭을 각각 1280×720, 1600×900, 1920×1080, 2560×1440 고정 렌더 타깃으로 검사했다. 초기 캡처에서 짧은 탭의 행이 세로로 늘어난 것을 발견해 행 높이를 고정했고, 재검사에서 버튼·슬라이더 크기를 단언했다. 이 PC에서 실제 창은 1920×1080까지 관측됐으며, 2560×1440 결과는 고정 타깃이다.

선택 증거는 로컬의 무시 경로 `Docs/Development/AudioSettings/V1/`에 있다. `Verified/audio/unity-result.txt`, `Verified/signal-result.txt`, `Verified/build-hashes.csv` 및 `routing.txt`는 각각 Unity 단언, WASAPI 수치, Player/관리 어셈블리 해시 및 직렬화 연결을 기록한다.

`Verified/settings/`, `Verified/rematch/`와 `Verified/rematch-volume-seed.json`에 두 피어 및 재경기 입력이 있다. 전체 월드, 전체 경기, 전체 E2E와 사람 청취 검증은 보류했다.

## V3-CAMERA-01

Unity 6000.3.27f1, Windows D3D11, 동일 PC의 두 실제 Relay 피어. 작업 기준은 `e7c220fbea023db101d11eef8bd551b6980da806`이다. 선택 로컬 증거는 무시 경로 `Docs/Development/CameraSystem/V1/`에 있다.

- `Candidate-20261129-023631499`의 로컬 실행과 재실행에서 기존 감도 이전, 신형 키 우선, 새 카메라 설정과 여섯 음량 복원, 기본값 복원, 닉네임 보존 및 화면 모드 확인·취소·만료를 통과했다. 같은 후보의 연속 전환·혼합 피어·전체 지도·수동 재입장 검사는 통과했다. 첫 시각 검토에서 아래 보기 구도가 몸을 놓치고 점이 흐려 눈 위치와 중앙 점을 조정했다.
- `Retest-20261129-024402650`에서 정면 중앙 점과 아래 보기 몸통이 보였다. 수직 FOV는 1인칭 50°·65°·90°와 3인칭 45°·60°·90°였다. 각 시점에서 입력 델타 40으로 감도 10·100·200%의 yaw가 0.60°·6.00°·12.00°였다. 1인칭의 기준 시점 흔들림 오프셋은 설정 100/100, 100/50, 50/50, 0/100, 100/0에서 각각 0.014438m, 0.007219m, 0.003609m, 0m, 0m였다. 초기 벽 단언은 회전된 벽의 축 정렬 경계를 사용해 두 피어에서 실패했고 실제 표면 거리를 측정하도록 수정했다.
- 실제 창은 1280×720, 1600×900, 1920×1080까지 관측했다. 2560×1440은 고정 렌더 타깃이다. 전체 월드, 전체 경기, 전체 E2E와 사람 체감 검증은 보류했다.
- `Direct-20261129-024451229`에서 양쪽 `cameraControls`, `mountainExchange`, `returnInput`, `bridgeGuard`, `riverRecovery`가 통과했다. 범위는 이동과 점프, Pivot/Orbit, 첫 실제 막대 착지·교대·해제, 발사 방위·고도·접지, 운반 범위 가드, 공동·개인 뗏목의 물리 피격과 재입장이다. 산악 교대, 발사, 목재, 뗏목에서 혼합 시점을 사용했다. PvP 최초 실행은 동기 렌더 캡처가 있는 타격 뒤 쿨다운 검사에서 실패했다. 카메라 집중 실행에서 해당 스윙·피격 캡처를 생략하고 잡힘 상태 캡처를 유지한다.
- 같은 Direct 실행의 `castleKeypad`는 성채 이동·상호작용과 키패드의 V 입력 소유권, 재입장을 통과했다. `Finish-20261129-030150153-Direct`에서는 두 피어가 비기본 FOV·감도·흔들림·선호 시점을 같은 방에서 두 번 재구성해 유지했으며, 혼합 시점에서 지하 협동 발판·봉인·첫 획득 전환 및 서버 입력 잠금을 통과했다.
- `Final-20261129-025113923-Settings`에서 1인칭 렌즈의 실제 수직 이동은 Host 0.013466m, Client 0.013306m였고 사용자 방향 변화는 0°였다. 0.15초 보간의 입력 큐와 완료 프레임을 포함한 관측값은 Host 0.189초, Client 0.234초였다. 두 피어 모두 전환 중 역전 입력과 회전 벽 충돌, 20회 왕복, 설정과 지도 입력 잠금, 프레임 해제 가드와 재입장을 통과했다. 각 실행에서 게임플레이 Camera와 AudioListener는 한 개였고 같은 몸 렌더러를 재사용했다.
- Frame Timing을 켠 별도 D3D11 Development 표본에서 1280×720, 시점당 120프레임을 비교했다. Host 1인칭/3인칭의 평균 GPU는 11.81/11.25ms, 메인 스레드는 17.86/17.25ms였다. Client는 GPU 19.72/18.85ms, 메인 스레드 33.05/33.17ms였다. 가시 구역과 프레임 상한, 동시 실행의 영향을 포함한 표본이다. 런타임 코드의 단독 비용으로 해석하지 않는다. 계측 전용 설정은 원래 값으로 복원했다.
- `Capped-20261129-030525362-Settings`는 최종 로컬 몸 메시로 양쪽 설정 검사를 통과했다. 목의 8개 경계 정점을 기존 가중치에 연결하는 삼각형 6개를 추가한 뒤 85°에서 정지와 걷기를 확인했다. `Capped-20261129-030525362-Direct/contest`에서 3인칭 Host의 기존 잡기 카메라와 1인칭 Client의 잡힘 강제 3인칭, V 차단, 저항과 던지기 후 1인칭 복원, 공격·보석·결과를 검증했다. 앞선 시도는 기존 3인칭 프레이밍 단언에 1인칭 Host를 지정하거나 벽 타격 배치 표본이 1cm 오차 경계에 걸려 중단됐다. 증거를 보존했고 재실행에서 범위와 서버 판정의 기존 기준을 통과했다.
- `Normal-Capped-20261129-031038103`의 별도 일반 Windows Player 검사에서 실제 키보드와 마우스로 V, 전환 중 마우스, FOV·감도 슬라이더, 지도·설정 입력 잠금, 3인칭 복귀, Host 종료와 새 방 참여를 확인했다. 일반 어셈블리에서 Development 카메라·네트워크 시험 진입점을 찾을 수 없었고 F3 입력에도 진단 UI가 표시되지 않았다. 별도 PC의 두 참가자와 장시간 멀미·조작성 평가는 남아 있다.


## V3-TRAP-02

작업 기준은 `3ab6e4f62c615297929ab3f04d02fcedf3c7a30a`. Unity 6000.3.27f1, Windows D3D11, AMD Radeon(TM) Graphics에서 검증했다. 재현 명령은 [Playtest Guide](PlaytestGuide.md#v3-trap-02)에 있으며 재생성과 검토 로그는 선택 로컬 경로 `Docs/Development/TrapCorridorRenewal/V1/Layout/`에 있다.

- L0. 기존 씬 문서 5,511개 중 세 벽의 Transform, Renderer, BoxCollider와 씬 루트 목록만 바뀌었다. 닫힌 패널과 기존과 같은 외곽의 석재를 저장했다. A/B, 지하 구조 및 정상 복로 코드에는 변경이 없다. 새 씬과 에셋의 GUID는 추적 경로, 설치된 URP 및 Unity 기본 참조로 확인했다. 이전에 알려진 URP 참조는 별도다.
- 재현. 별도 체크아웃의 처음 임포트에서 저장 씬을 열고 재생성 전후에 같은 검사를 통과했다. 타일 매핑 SHA-256은 `3422c2b9c92e11c5b67ded5629f44caf3ef72086dd7c422ee3605309c4f4ea49`로 일치했다.
- L1/L2. V3NetworkPlayer 프리팹과 같은 반경 0.45m, 높이 2m, step offset 0.3m인 실제 CharacterController로 검사했다. 직교 경계 이동 740회와 대각선 직진 278회가 통과했다. 기둥에 닿는 32개 모서리는 궤적을 꺾어 통과했다. 지지를 하나씩 비활성화한 타일 200개 모두 Y=49에 착지했고 이웃 지지는 유지됐다. 전체 회랑 달리기, 달리기 점프, 두 부활 슬롯의 접지 및 이동, 양쪽 벽 40개 발사 구간의 물리 시작점도 통과했다. 달리기 점프 표본의 최고점은 1.598m였다. 기둥 32개와 측벽 6개 시점의 5m 카메라 공간 스윕을 통과했다.
- 연결. 마개가 닫힌 경로는 실제 캡슐이 통과할 수 없었다. 검증 씬에서 마개를 잠시 비활성화했을 때 지하문에서 Z=2363 분기와 회랑 입구로 통과했다. 출구에서 합류를 지나 안뜰과 기존 정문 및 남쪽 접근로까지 이동했다. 하수도 예약 공간의 양쪽 입구 앞까지 도달했다. 예약 공간 중앙부의 PhysX 검사는 기존 솔리드를 찾지 못했다.
- L3/L4. 신규 Development Player의 격리 `castleKeypad`에서 두 Relay 피어가 A/B 네 단계, 키패드, 물리 지하문, 왕로 체크포인트 복구와 재접속을 통과했다. 기존 함정·하수도 전 구간 재생은 이 검사 범위 밖이다. 기존 정문과 남쪽 접근로는 저장 씬 캡슐 검사에 포함했다.
- 재질 재검증. 최초 공식 지도 실행에서 URP가 횃불 재질의 발광 키워드를 빼고 파일을 저장했다. 생성 단계에 URP 재질 검증을 적용하고 재생성했다. D3D11 재검증 전후 재질 SHA-256이 같았고 저장 씬 및 타일 매핑은 최초 검증과 일치했다. 격리 Relay Player는 이 재질 보정 전의 동일 레이아웃을 사용했다.
- 시각. D3D11 1800×1200 에디터에서 개발용 대표 시점 11개를 검토했다. 5m 궤도는 서쪽 벽 앞에서 0.492m로 줄어들었다. 1인칭과 3인칭은 눈과 렌즈 위치의 참조 캡처다.
- 정적 비용. 회랑 루트 자체는 GameObject 834개, Renderer 407개, Collider 353개, 공유 Mesh 4개, Material 10개, 삼각형 7,684개, 장식 조명 8개다. Git의 저장 씬은 5,096,959 bytes로 1,770,579 bytes 증가했고 신규 생성 에셋 8개는 47,561 bytes다.
- 계측. 동일 카메라의 4회 워밍업 후 12회 호출을 표본으로 잡았다. `Camera.Render` CPU 중앙값은 회랑 입구 7.797ms, 확장부를 포함한 외관 6.969ms, 같은 외관 카메라에서 새 루트 표시와 조명을 숨긴 참고 4.454ms였다. 에디터의 전체 Unity 할당 메모리는 약 345.0MB, 카메라 호출 스레드의 표본당 관리 할당은 0바이트였다. 배치 에디터가 GPU 프레임, draw call, batch, SetPass 카운터를 반환하지 않았다. 카메라 호출 표본은 플레이 프레임이나 활성 함정의 비용과 별도다.

전체 경기, 전체 월드와 전체 E2E Relay는 최종 통합 범위다. 후속 하수도 환경과 생산 경로 전환, 서버 함정 시뮬레이션 및 활성 함정 성능을 다루지 않았다.

## V3-TRAP-03

기준은 `64bea85fed7314007b7f2995bb4d2d204cc0c50d`다. Unity 6000.3.27f1, Windows D3D11 및 AMD Radeon(TM) Graphics를 사용했다. [실제 구현](../Architecture/TrapCorridorArchitecture.md#v3-trap-03-독립-함정-구현)과 [재현 절차](PlaytestGuide.md#v3-trap-03)를 참조한다. 로그와 빌드 해시는 선택 로컬 경로 `Docs/Development/TrapCorridorRenewal/V1/Mechanics/`의 실행별 폴더에 있다.

- **L0/L1.** 저장 씬과 팀 원본 경로를 보존했다. 타일 200개와 닫힌 마개, 화살 앵커 40개, 일곱 함정의 구간별 시간과 가중치, 새 공간 큐 14개를 검사했다. 이전 큐 55개, 믹서와 Player 권한 설정은 기존 구성을 사용한다. 일반 Windows Player를 별도 빌드해 개발 진입점이 어셈블리에 없음을 확인했다.
- **저장 씬 물리.** V3NetworkPlayer 캡슐로 5×5m 공격 범위의 시작·종료·인접 경계, 가시와 화염의 공중 높이, 초반·최종 낙하의 바닥 충돌 정렬을 확인했다. 칼날의 양방향 sweep은 20ms, 30Hz 및 310ms 표본을 통과했다. 40개 ±X 앵커의 실제 시작 공간, 20m/s 및 0.25초 간격을 검사했다. 선두 벽 및 기둥 차폐, 저프레임 이동 캡슐 명중과 제거, 안전 지대와 Z축 별도 벽 픽스처를 확인했다. 화살은 발사 장치 활성 종료 뒤에도 비행했다.
- **실제 입력.** 격리 Relay에서 두 피어가 일반 점프를 입력했다. 1.5m대 최고점에서 가시·칼날은 비접촉, 화염·낙하는 접촉을 확인했다. 가시·칼날은 낮은 공중과 하강에서도 접촉했다. 입력으로 첫 화살의 경로를 벗어나고 칼날 사이를 이동했다. 제거 타일에서 걷기 추락과 지원 독립성을 확인했다. 걷는 속도의 점프는 구덩이에 들어갔고 달리기 점프는 반대편 지지에 착지했다.
- **서버와 원격 owner.** 실제 Relay에서 서버가 원격 캡슐의 화살 접촉을 승인하고 projectile ID로 제거했다. 충격의 직선 5.000m·대각선 약 7.07m, 벽·기둥 정지, 제어 제한 및 종료 뒤 이동 복귀를 확인했다. 원격 owner를 열린 타일로 밀었을 때 실제 구덩이에서 추락 사건을 받았다. 양쪽에서 바닥 표시·지지를 제거했고, 복구 뒤 서버 복원 확인에 맞춰 다시 켰다. 발동 시각과 바닥 복원 확인은 격리 시험 전달이다. 기존 `contest`와 `castleKeypad` Relay도 통과했다.
- **표현과 음향.** D3D11 에디터에서 1800×1200의 전조·활성 15장과 실제 Relay 카메라의 1280×720 표본을 확인했다. 1인칭의 0% 연출 설정에서 필수 전조와 공격 표현, 붉은 가장자리 및 실제 개구부를 확인했다. 두 피어의 로그에 새 Gameplay SFX 큐 14종의 공간 재생이 기록됐다. 사람 청취 평가는 범위 밖이다.
- **풀 관측.** 대표 일곱 함정 동시 활성 샘플은 표현 루트 포함 GameObject 173개, Renderer 115개, Collider 5개, 화살 2개를 사용했다. 8회 반복 뒤 상한은 각각 216개, 147개, 5개, 공유 Mesh 7개와 Material 3개였다. 비활성 상태에는 활성 표시·Collider·화살이 0개였다. 배치 에디터의 렌더 없는 `Tick` 512회 평균은 활성 일곱 함정과 캡슐 한 개에서 34.44µs, 비활성 0.25µs였다. 두 표본의 관리 할당은 0B였다. 전체 경기의 프레임 시간과 GPU 계측은 남아 있다.
- **진단과 한계.** 첫 저장 시험은 인접 기둥에 막혀 열린 경계로 옮겼다. 첫 Relay 시험의 NGO 보정에서 Client 시각이 잠시 역행해 replica 표시 시각을 단조 증가하도록 보정했다. 동기식 이미지 저장이 화살 검사 틱을 지연시켜 실제 owner 렌즈 촬영을 별도 단계로 옮겼다. 시각 검토에서 가려진 렌즈 위치와 팀 화살의 실제 비행축을 바로잡았다. 실패 로그는 별도 실행 폴더에 보존했다. 생산 스냅샷, 밀도 제어, 승인 화살 종료의 전송, 쓰리 아웃의 피해·보석·체크포인트 연결은 후속 작업이다. 전체 월드, 전체 경기와 전체 E2E Relay는 최종 통합에 남긴다.


## V3-TRAP-04

Base `b22a48b2e23986aeb9048bf76a6cf8801233dfca`. Optional local evidence is under `Docs/Development/TrapCorridorRenewal/V1/Scheduling/`. The checkout preserved the pre-existing untracked design PDF. Intake verified 388 previously listed artifacts (385 PNGs) and the 38 separate official TRAP-03 images. [Reproduction](PlaytestGuide.md#v3-trap-04)

The 30 Hz accelerated run `seed-final-20261129-140403552` covered 20 independent seeds for 1,800 s each and replayed seed 1. The same inputs yielded the same hash. The first 3 s were excluded from the steady window. The saved layout had 200 tiles and 40 eligible exterior-wall anchors. All 1,118,351 admissions honored the basic rest. Steady density was 19.9999/25.0000/35.0000/39.9939% by zone and 29.9985% overall (target tolerance 3 and 2 percentage points respectively). Ramp density was 9.7733/12.2044/17.0367/19.3222%. Total risk P50/P95/P99/max was 60/61/62/65. Each tile received 3,712 to 7,526 activations across all seeds. The longest within-tile interval was 13.033 s. Extra hold averaged 1.678 s and peaked at 7.866 s. The instrumented headless scheduler averaged 3.841 us/tick and the measured loop allocated zero managed bytes in that run.

| Kind | Ordinary tiles (892,705) | Wall tiles (225,646) |
| --- | ---: | ---: |
| Spike | 188,377 (21.1018%) | 40,289 (17.8550%) |
| Flame | 168,585 (18.8847%) | 36,552 (16.1988%) |
| Arrow | 0 | 33,970 (15.0546%) |
| Falling | 117,328 (13.1430%) | 25,151 (11.1462%) |
| Collapse | 93,153 (10.4349%) | 19,598 (8.6853%) |
| Shock | 130,284 (14.5943%) | 28,021 (12.4181%) |
| Blade | 194,978 (21.8413%) | 42,065 (18.6420%) |

Weight confidence checks used per-admission expected weight for the actual zone and wall eligibility. All categories were within the larger of 0.10 percentage point or five approximate binomial standard errors. The expected weights follow the admitted mix of rows, since the duration and density budget affect admission counts. Seed acceleration did not drive human capsules or physics, so the saved capsule checks and live evidence below cover those inputs.

The saved-scene regression `mechanics-regression-20261129-140447816` passed the prior seven mechanics, timing, presentation, support and reuse checks. The focused `castleKeypad-20261129-135406273` and `contest-20261129-135709255` Relay checks passed against a preceding Development build. Corridor activation was disabled in those regression cases. Their input paths were unaffected by the subsequent clock and fixture fixes.

The final Development build `V3Development-TRAP04-20261129-140005864` passed two Windows D3D11 Players on secure Unity Relay at NGO 30 Hz. A used 0/0/0. C used 100 ms/30 ms/1% and D used 150 ms/50 ms/3% per peer. Both peers confirmed the applied settings and restored zero impairment. Room codes were redacted. The runs staged altar, bridge delivery and approach stations in isolation, used the real gem pickup, walked through the existing basement threshold with input, and obtained both existing Return bridge checkpoint approvals using owner movement. The new hall remained sealed from Castle Return.

| Profile / evidence | Accepted schedules matching host | Rejoin payload and content | Batch application P50/P95/P99, ms | First Client warning to server Active P50/min, ms | Client Active skew P50/P95, ms |
| --- | ---: | --- | --- | --- | --- |
| A `acceptance-A-20261129-140742533` | 523 | 1,925 B, 76 schedules, 9 open supports, 5 arrows | 94/146/335 | 735/72 | -7/45 |
| C `acceptance-C-20261129-140854410` | 554 | 2,011 B, 75 schedules, 6 open supports, 7 arrows | 206/530/666 | 732/321 | -24/104 |
| D `acceptance-D-20261129-141019927` | 587 | 1,871 B, 73 schedules, 3 open supports, 6 arrows | 286/873/1,280 | 681/-75 | 8/320 |

Application and first presentation boundary use a shared-PC monotonic wall clock. The 37-byte inactive snapshot and the active rejoin payload are named-message sizes. Actual transport fragmentation per snapshot is `NOT_MEASURED`. Both peers agreed on all sampled schedule fields, and each run matched one approved player arrow endpoint along with world and cleanup endpoints. Approved support transitions matched 95/95, 74/74 and 79/79. D support apply P50 was 297 ms, with P95 787 ms including rejoin. Flight offsets are approximate sample comparisons, with median 0.58/1.47/0.52 m over 5/4/8 paired A/C/D samples. Outside staged warps, nearest-time remote owner position median error was at most 0.005 m across the three profiles. Per-update age also contains idle time and does not estimate moving-only latency.

The server transmitted 318/985/1,023 named batches and the active clients applied 312/319/343. The first Client transport generation averaged TX/RX 2,977/8,663 B/s in A, 2,896/8,380 in C and 2,628/8,229 in D, with median RTT 182/387/501 ms. These counters include ordinary match traffic. Host transmit during the long, transport-detected disconnect reached sustained 26,167 B/s in C and 17,683 B/s in D, averaging across the sampled spans with 3,310 and 2,043 reliable resends. Schedule lead remained 0.5 s. C discarded three schedules already expired on receipt. A and D each showed three delta activations with no observed warning. Of 436 D warning/attack pairs, 89 showed under 500 ms and six first appeared after server activation. Frame jumps, reliable backlog and clock estimation vary within a profile. Logical convergence passed while effective warning time varied.

The two slots' 2.5-second candidate samples succeeded/failed at 36/1 and 34/2 in A, 27/9 and 27/9 in C, and 28/10 and 21/14 in D. Observed failure duration reached 1.8 s in C/D. Logs record scheduled-warning, route and support exclusions. Density policy offers best effort. Server risk peaked at 63 during live sampling. Host restore-pending samples peaked at zero, while the replicas sampled three to four pending approvals. Actual occupied restoration was covered by the saved mechanics check, and the focused peers covered real support edges.

In A, the Host scheduler/safety/mechanics CPU median per nonzero frame was 0.159/0.019/1.145 ms. Host frame/GPU medians were 17.04/11.98 ms and median GC allocation was 5,242 B in nonzero frames. These instrumented figures include the Development fixture, trace, screenshot and reconstruction overhead. Pool high-water and cue decisions are in each metrics file. For example, A created at most 95 pooled tile views on Host and 90 on Client. Host accepted 44 of 1,026 corridor cue requests and Client accepted 75 of 651. No A pool saturation rejection was logged with the existing trace. Production GPU budget and exhaustive long-duration audio performance are `NOT_MEASURED`.

The matrix verified scheduled remote-owner shock, independent owner input, mixed first/third person cameras, empty-room scheduling, reentry epoch after pause, manual client rejoin, two real bridge approvals, permanent stop, no restart on post-stop entry, fresh same-room match and rejection of the prior match packet. The future sewer boundary calls were tested in isolation. A complete played-through hall route and the future playable sewer were outside this focused test, and no full match, world integration or full E2E Relay was executed.

The normal release build and D3D11 flag exclusion passed in `normal-build-20261129-140509365` and `normal-exclusion-20261129-140838993`. Saved scenes, prefabs, seals, level assets and project settings have no tracked changes. The existing Castle Return remains the live route. Development scheduling captures are held as local evidence. No official set was added for this staged scheduling task. The final preservation pass `preservation-20261129-140314325943` matched all 426 intake paths, including 423 PNGs. Injury, stamina, gem drop and production fall recovery remain V3-TRAP-05 work.

## V3-TRAP-05

Base `e538db3181500765e82d340aa3831acf57d8cb22`. Optional local evidence is under `Docs/Development/TrapCorridorRenewal/V1/Damage/`. [Reproduction](PlaytestGuide.md#v3-trap-05) and [implementation](../Architecture/TrapCorridorArchitecture.md#v3-trap-05-쓰리-아웃과-경쟁).

- Intake `intake-20261129-142519675` verified all 426 recorded artifacts, including 423 PNGs and the untracked design PDF.
- `saved-20261129-143019675` passed deterministic strike count, expiry, immunity and exception checks. The separate saved-layout tests passed all seven existing physics mechanics and a safety-candidate check. The deterministic state fixture injects clock values. The saved-scene fixture drives capsule and support geometry.
- Initial live evidence from build `V3Development-TRAP05-20261129-143301954` passed A `damage-A-20261129-143718747` and C `damage-C-20261129-143846064`. It hit both owners with real arrows, measured walking, sprinting and jumping during slow, separated slow expiry from strike expiry, and observed two lethal strikes in the same server tick at separate slot poses. The gem dropped from the real carrier on all three hits and stayed near the lethal contact until opponent pickup. The remote owner then fell through a real collapse and respawned, with the gem recovered on normal floor. Both peers saw restoration. The pure shock moved its target with full stamina and zero strikes. The case uses staged positions and selected physical activations.
- Initial D `damage-D-20261129-143956896` stopped before damage because the replica received Carried without sampling Available. The test now waits for both peers to observe Available before pickup. The failure run is retained.
- TRAP-04 timing observations remain in the previous section. TRAP-05 activation lead, warning time and support protocol retain that design. The active task record tracks final-build coverage and remaining validations.

The follow-up Development build `V3Development-TRAP05-20261129-144143521` passed both Windows D3D11 Relay peers on A/C/D. The extended A run used simultaneous floor contacts to check tile ordering and immunity. Staying on the same Flame activation produced a second and lethal third hit after immunity elapsed. Two actual wall-fired arrows hit while the player stood inside the entrance edge. Owner movement back into entrance safety cleared the record. The wounded remote owner manually rejoined at the saved entrance with a new PlayerObject, zero strikes and the same active match and epoch.

| Profile and evidence | Remote strike 1/2 application after server approval | Remote arrow visible warning to actual approval | Collapse opening/restoration application | Safety success/failure by 1.00 / 0.85 / 0.70 |
| --- | ---: | ---: | ---: | --- |
| A `corridorDamage-A-20261129-144439236` | 123/130 ms | 901–922 ms in the three baseline waves | 95/91 ms | 42/36 · 6/13 · 22/12 |
| C `corridorDamage-C-20261129-144550048` | 220/271 ms | 935–987 ms | 184/193 ms | 40/28 · 5/15 · 22/8 |
| D `corridorDamage-D-20261129-144633674` | 704/281 ms | 867–905 ms | 251/251 ms | 44/29 · 6/18 · 22/8 |

These are small sets of controlled activations. Wall time compares the two processes on one PC. Safety counts sample different positions, hazard windows and gait, so they do not estimate an isolated speed effect. The D case used the recorded 150/50/3 transmit setting on both peers and restored zero. Its remote owner stayed on its replica floor during the 251 ms opening gap. The server confirmed the owner entrance teleport within 500 ms of the collapse death, and support restoration followed. Gem revisions on the Host drop stayed at 5, 7 and 9 through the paired contacts and became 11 once the opponent fell after pickup. Two different lethal contacts in the same tick produced two distinct life changes. The scripted D attacks all displayed a warning before damage. The prior TRAP-04 observed late or absent warning coverage remains open for V3-TRAP-07. No timing or immunity policy was adjusted for these runs. Driver traffic in D averaged host TX/RX 7,968/2,614 B/s and client 2,603/7,872 B/s, including ordinary traffic. The raw scopes and method are in optional local `analysis-20261129-145059999`.

The same Development build passed `contest-A-20261129-144720305`, `castleKeypad-A-20261129-144847560` and `cavernHazards-A-20261129-145226094` at the existing live stations. These cases cover ordinary PvP, gem protection and release, stamina exhaustion, current Castle Return and underground hazard feedback. Normal build `V3Playtest-TRAP05-20261129-144722472` booted D3D11 with damage, scheduling and impairment flags and produced no fixture or instrumentation output. Its Assembly-CSharp also lacks these flags and test symbols. See `normal-exclusion-20261129-145422044` for hashes and boot evidence.

Final stored-geometry run `saved-final-20261129-150214516` passed all seven mechanics, absolute state deadlines and safety routes. At scales 1.00, 0.85 and 0.70, the 7.071 m diagonal took 2.020, 2.377 and 2.886 s at planned walk speed. The 8.245 m saved pier detour took 2.356, 2.772 and 3.365 s. With 31 warning lead values per site, each saved site accepted 26, 24 and 20 cases at the three scales. The physical route probes use actual saved support and pillar colliders. They are separate from the live mixed-gait candidate counts.

Follow-up build `V3Development-TRAP05-20261129-145635778` again passed the representative C and D runs in `corridorDamage-final-C-20261129-150304711` and `corridorDamage-final-D-20261129-150403532`. The D replay showed 320/885 ms from server approval to observation of the first/second remote strike, and 212/230 ms for support opening/restoration. These samples add to the earlier D observations rather than replacing them. Server deadlines remained authoritative. Both peers kept their current life and a single gem revision per accepted ownership change. The previous TRAP-04 values remain the wider scheduling reference. In that sample, 89 of 436 warnings displayed for under 500 ms. Six first warnings appeared after activation, with a maximum delay of 75 ms. Support application was 297/787 ms at P50/P95, and safety candidate lapses lasted up to 1.8 s.

Per-contact Development stopwatch measurements include local server approval work and any existing weapon/gem/respawn presentation and diagnostic calls it triggered. In the A sample `corridorDamage-final-A-20261129-150119009`, 43 immune rejections had an 8.2 µs median. Ordinary approved medians were 146/225 µs for counts 1/2, with gem-drop outliers. Three lethal approvals had a 2.16 ms median and 14.18 ms maximum. The Development thread allocation counter returned zero even for instrumented paths containing log formatting. Allocation and isolated replication bytes remain unmeasured by a reliable per-operation counter. Driver totals include unrelated gameplay messages. [Reproduction](PlaytestGuide.md#v3-trap-05).

The A server-pool fixture used the live Player's maximum 100 and checked 100/80/60/30/18/0, a same-tick sprint spend before damage, and recovery before damage followed by the existing consumption delay. This fixture stages numeric inputs separately from live physical approvals. Its A run also confirmed an input-driven PvP hit during first slow. An early competition replay then staged a grab during an unfinished owner knockback and moved the target out of reach. The failed logs were retained and the fixture was synchronized to the prior owner motion.

The `corridorScheduling-final-A-20261129-150502236` replay passed both live bridge approvals, permanent stop, same-room rematch and old-match event rejection. When the preceding scheduling replay lost its gem during the live hall, the scripted finish stage failed. The revised fixture confirms real ownership with the usual pickup path before staging the finish. The independent `rematch-A-20261129-145447216` passed on the preceding build.

In `castleUnderground-final-A-20261129-150635426` the live Castle Return profile recorded first-hazard injury, 1.93 m/s with Shift held, second-contact death, basement checkpoint recovery and the completed trap crossing. The separate peer used the existing sewer in the same focus case. The saved route and scene assets retain their commissioning seals.

The first competition retry `corridorDamage-competition-A-20261129-151018932` passed real held-victim Falling contact, carry relation preservation and a throw into Flame followed by one lethal life change. Its fully charged collapse throw crossed onto the opposite support. The revised isolated setup grabs near the end of warning to exercise a short throw into the opening. The runtime uses the existing CharacterController motion and fall volume for both trajectories. Preserve both runs as distinct inputs.

The normal-source rebuild `V3Playtest-TRAP05-20261129-151240925` passed the managed assembly symbol/flag scan and Windows D3D11 boot with Development flags. See the build, hashes and exclusion receipt in `normal-final-20261129-151240925`. The final preservation verification `preservation-20261129-150814789` matched all 426 baseline hashes, including the 423 PNGs, both listed playtest ZIPs and the pre-existing untracked design PDF.

Acceptance build `V3Development-TRAP05-20261129-151913096` passed both peers in `damage-acceptance-A-20261129-152255050`, `damage-acceptance-C-retry-20261129-152709680` and `damage-acceptance-D-20261129-152609785`. Both endpoints reported the expected simulator settings and restored zero impairment. The first C attempt ended at Relay join timeout before game inputs. Its logs remain under `damage-acceptance-C-20261129-152434358`. The successful retry used the same Player assembly.

- Extended A passed a live attack during first slow, physical Falling damage while held, entry into Flame after a real throw, and a short PvP throw into an open collapse tile with owner respawn at the correct entrance and subsequent restoration. Shock during arrow immunity left the recorded strikes and deadlines unchanged. Actual stamina spending during carry and the second Falling debit exhausted the holder and released the victim, with the existing recovery delay.
- Support removal under the already-dropped gem produced one relocation revision to walkable floor. Restoration left that final position and revision in place. The current Castle route regression exited normally. The real dungeon and public Castle Return cleared their existing gates and checkpoints.
- The accepted A run recorded 95 dispatched damage, shock and fall candidates. There were 69 immunity rejections and one stale-life rejection. The ordinary first/second approval medians were 152/170 µs, the immunity median was 8.2 µs, and four lethal approvals had a 1.46 ms median and 11.95 ms maximum. This is instrumented Development time. The counter and traffic limitations above still apply.
- Live coverage is representative. The saved West/East arrows exercised the entrance safety edge. Independent same-frame regional death causes and every prior-strike permutation of collapse and safe-exit contact were not separately staged. Full-world, full-match and full E2E Relay remain final integration work. Keep the existing narrow sewer boundary interface for TRAP-06. Warning, support and owner-replication timing remain follow-up findings for TRAP-07.

## V3-TRAP-06

Windows Unity 6000.3.27f1 and candidate source based on `40bc41ffb2d41b0a134de39950ac0af7e71a85d5`. Optional local evidence is under ignored `Docs/Development/TrapCorridorRenewal/V1/Sewer/`.

- Saved capsule retry `saved-retry-20261129-212136674` passed. Both dry routes reached the shared merge, the water supported the saved player capsule, the dry lip was traversable, and the ceiling, both locked ends and camera collision rays hit real colliders. A first probe put the capsule too close to the gallery rail and was retained. Calculated fork-to-merge axes are 123m for the hall and 200m for the sewer. The sewer axis corresponds to 57.14 seconds at dry walking speed or 62.29 seconds with 102m at wet walking speed. These are geometric estimates.
- First Relay A run `sewer-A-20261129-211912613` measured 3.500/8.400m/s dry and 2.975/7.140m/s wet on both owners. It exercised the existing first pickup and Castle door crossing, the actual locked entry, both slots' E input, incorrect input, Clear, 12 approvals and both gate changes. The seeded records came from the normal castle answer generator. Host fixture input took 10.093 seconds and used placement beside each station. The run failed at the Client's dry-lane waypoint when held lateral input overshot the target while waiting for the replicated dry state. Both owners had already passed the jump and wet landing checks.
- Retry `sewer-extended-A-20261129-213210491` passed the revised waypoint, actual endpoints, one-slot completion at the merge and two-slot pause. Its first grab probe used the gem carrier, which the existing grab rule rejected. The fixture now stages the gem on the channel bed before grab, then reacquires it for wet combat.
- `sewer-final-A-20261129-214908567` passed previous-match input rejection, the physical shared gates and two-sewer pause. Both players passed dry grab and resistance, held-view switching, dry-to-water throw, wet PvP, a channel-bed gem drop and other-owner pickup. The subsequent active mixed route repeatedly respawned the straight-running Host through the existing corridor damage contract. The revised fixture holds additional admissions after checking the first real pause so it can isolate mixed route geometry and lifecycle.
- Existing Castle replay `castleKeypad-regression-20261129-215343994` detected duplicate sewer station roles. The bootstrap now constructs the new panel only after commissioning, so the ordinary Castle station catalog keeps its original IDs and uniqueness. The corrected replay `castleKeypad-final-20261129-221417264` passed both peers' outbound puzzle, keypads, actual basement crossing and reconnect.
- Same-room rematch `rematch-regression-20261129-215649076` passed on both Windows Players, including two reconstructions that reset the shared Castle and sewer state. The scoped result fixture supplied the starting stations and used the real finish and consent paths.
- In the final-direction Relay sample, each peer selected sewer ambience at its own position and faded out the two reused spatial loops on exit. Only the submitting peer heard its glyph accept or error cue. Both peers heard the approved entrance gate. D3D11 mixer probe `audio-settings-20261129-215831442` verified the 16 one-shot plus nine loop source budget, isolated Ambience 0% and Master 0% listener mute. This used the shared mixer probe's reference signal. It did not measure digital sewer audio output.
- Separate checkout regeneration `regenerate-final-20261129-215029825` and capsule replay `regenerated-saved-20261129-215824791` passed with the final water shader and walkway finish. The candidate scene retains the original 8,424 serialized non-root-list objects and appends the isolated sewer. The root list adds one entry.
- Worktree D3D11 review `review-final-20261129-220138637` rendered seven geometry views on AMD Radeon Graphics. The isolated saved root counts are 173 objects, 158 renderers, 24 colliders, 8 materials, 6 distinct meshes and 4,086 instanced mesh triangles. The warmed editor camera CPU submission median was 5.798ms with 0B managed caller allocation per render. GPU frame time, draw calls, batches and SetPass were `NOT_MEASURED` by this editor batch context. The water uses one opaque pass. Runtime player frame performance and full-route comparison remain TRAP-07 work.
- `sewer-lifecycle-A-20261129-221046885` passed the actual mixed route, new epoch, incomplete return and same-room manual rejoin with the shared gates still open and wet movement cleared. Its bridge setup used `Camera.main` before the reconnect transition returned the owner view. The fixture now waits for that view using the bootstrap's stable camera reference.
- Final normal Windows Player `normal-final-20261129-221047427` passed D3D11 startup and Development entry-point exclusion in `normal-final-exclusion-20261129-222209240`. The managed assembly lacks the fixture names and switches. The process produced no fixture evidence or markers when launched with those switches. The unpacked directory is 395,658 bytes larger than the TRAP-05 normal reference.
- The parallel load run `castle-return-final-20261129-221848750` passed the existing outbound route and basement recovery, then missed a jump at timed underground crossing 8. Solo retry `castle-return-retry-20261129-223226318` passed 0/0. Both peers crossed the existing outbound rooms, keypad and basement, restored the existing Return checkpoint, completed the approved gem pickup and took the original five-trap or elevated glyph sewer route to the castle gate.
- Final focused windows Relay A `sewer-acceptance-A-20261129-222939195` passed on both peers with exit codes 0/0. It verified both sewer trips, the mixed physical pass with new epoch, a disconnected partial trip, restored shared unlock and dry movement on rejoin, and both existing bridge checkpoint approvals. The first bridge approval did not stop the scheduler. The second terminated the epoch. The mixed geometry portion held new admissions after the first verified pause. Both owner perspectives, grab, resistance, throw, water combat and gem pickup were exercised.
- In that run both Host and Client measured dry walk/sprint 3.500/8.400m/s and wet walk/sprint 2.975/7.140m/s using displacement and elapsed simulation time. The later dry leg was 74.523m/21.292s on Host and 74.178m/21.194s on Client. Each peer stopped on its own merge approval, so the recorded gallery legs include replica and waiting behavior. The Host completed the staged glyph entry in 9.865s, including the wrong input probe and short placements beside the pads.
- The mixed run's covered hall interior segment measured 100.184m in 11.933s from 359 server position samples with admissions held. The same run separately verified physical entry, endpoint and merge. This sample measures clear-lane sprinting. Active hazard evasion and human route-choice timing remain separate.
- Pre-push preservation `preservation-prepush-20261129-224230740` matched 426 hashes including 423 PNGs, both listed archive ZIPs and the untracked design PDF. Official captures are a post-push step. Full world, full match and full E2E Relay remain deferred to final integration.

## V3-TRAP-07 · 집중 통합 검증

기준은 실제 main `511536b85494caeeccd10815b53b04ba0cbd51cb`이며 선택적 로컬 근거는 `Docs/Development/TrapCorridorRenewal/V1/Integration/`에 있다.

- 기존 426개 해시와 TRAP-06 공식 PNG 26개가 일치했다. 현 보존 목록의 PNG 449장은 공식 스크린샷 폴더의 전체 파일 목록과 일치했다. 기존 ZIP과 미추적 디자인 PDF도 확인했다.
- 1280×720 D3D11 Development Player 두 개와 실제 secure Relay 30 Hz의 기준 일정 A/C/D가 모두 0/0으로 끝났다. 같은 발동의 Client 전조와 서버 활성 시각을 맞춘 D 표본 422개 중 160개가 500ms 미만이며 2개는 서버 활성 이후였다. 실제 표시 프레임과 추정 시계는 구분한다. 재입장이나 에포크 경계에서 한쪽에만 있는 로그는 같은 짝의 지속 시간으로 계산하지 않았다.
- 최초 후보의 1.5초 lead는 D에서 372개 중 19개를 500ms 미만으로 기록했고 서버 활성 이후의 전조 기록은 0개였다. 이 후보는 Final 밀도 35.64%로 가속 검증에 실패했다. 미래 휴지 완료 시각으로 예약을 평가한 후속 후보는 20개 시드의 30분 시험에서 구간별 20.0192%, 24.9985%, 34.9977%, 39.9910%와 전체 30.0016%를 기록했다. 이전 후보의 Relay 수치를 후속 소스의 결과에 합산하지 않는다.
- 초기 격리 Damage C/D는 두 피어 모두 0/0이다. D에서 원격 슬롯의 일반 피격 두 건은 서버 승인 이후 약 390ms, 354ms에 owner에서 관측됐다. 이 표본은 규모가 작으며 생산 경로의 피해 지연을 대표하지 않는다.
- 수정된 소켓 참조로 저장 캡슐 검사와 지도 베이크가 통과했다. 하수도 저장 검사와 가속 일정 검증도 통과했다. 첫 왕로·지하 입력 재생은 실제 키패드, 협동과 첫 보석을 확인했으나 잘못된 소켓 참조로 기존 복로를 사용했다. 신규 회랑 완주나 하수도 통과의 근거에는 포함하지 않는다.
- `focused-last-row-A-20261129-235850289`의 Host는 시드 `1925120332`에서 실제 활성 회랑을 통과했다. 분기에서 공통 합류 승인까지 160.322m, 24.727초, 사망 0회였다. 같은 실행의 Client는 12문양 공유 개방 후 247.108m, 52.351초로 합류했다. 문양 입력 26.317초와 오염수 18m 구간 3.014초가 포함된다. 실제 이동 거리에는 시험 입력의 우회와 패널 접근이 포함된다. 두 슬롯 승인 후 회랑이 일시 정지했다. Client가 안뜰의 기존 현관 기둥에 걸려 정문·부두 이어 달리기는 별도 검증이 필요하다.
- 같은 실행의 Host 회랑 구간은 실제 D3D11 프레임 1,284개를 기록했다. Main Thread P50/P95/P99는 16.777/28.283/35.793ms, GPU 유효 표본 1,191개의 P50/P95/P99는 14.754/25.425/30.038ms였다. Render Thread는 유효 표본이 없었다. GC 기록에는 Development 운전자와 계측이 포함된다. 기존 복로와 같은 가시 영역의 대조 성능으로 해석할 수 없다.
- 재예약 후보의 C/D 일정 시험 및 A/C/D 피해 시험은 0/0이다. D의 365개 전조 짝 중 8개가 500ms 미만이며 서버 활성 이후 시작은 0개였다. 활성 기록이 있고 전조 짝이 없는 D의 17건과 C의 27건은 모두 재입장 스냅샷으로 받은 발동이었다. 일정 기반 Client 지지 제거 11건의 서버 활성 대비 차이는 중앙값 323ms와 최대 369ms였다. 모든 지원 전이와 스냅샷 패킷 분할 수를 대표하는 표본 범위에는 미달한다.
- 일정 A 재시도 `schedule-rejoin-retry-A-20261130-000120126`는 안정된 카메라 참조에서 재입장 이후 양쪽 다리 체크포인트와 최종 정지를 확인해 0/0으로 끝났다. 일정 기반 지원 제거가 서버 활성보다 앞선 표본은 재시도 13개에서 관측되지 않았다. 지연 범위는 85–183ms였다. 부하가 겹친 첫 A에 약 331ms 앞선 로그 짝 한 건이 있어 별도로 보존했다.
- 일반 D3D11 빌드의 `normal-smoke-20261130-000612736`에서 두 창의 실제 UI 방 생성·참여, 준비·시작, 왕로 스폰, 카메라·오디오 설정, V 전환, M 지도와 닫은 뒤 렌더링, F3 개발 UI 미노출, Host 종료 확인과 Client 안내를 확인했다. 시험 및 임페어먼트 진입점은 어셈블리에 없었다. 일반 Player의 직접 플레이는 왕로 시작 구간까지다.
- 최신 안뜰 운전자에서 혼합 경로와 양쪽 회랑 경로가 모두 0/0이다. 혼합 실행 시드 `1722107118`에서 Host 회랑은 292.692m/43.051초, Client 하수도는 233.964m/48.488초였다. 양쪽 회랑 시드 `225902892`의 Host는 233.831m/36.154초, Client는 230.748m/38.028초였다. 두 실행의 각 슬롯 사망은 0회였다. 두 피어가 정문에서 부두까지 연속 이동했고 분리된 다리 접근 배치에서 실제 체크포인트 두 번으로 현재 경기의 회랑을 종료했다.
- `production-castle-input-A-20261130-003817530`은 기존 성채 정문 앞에서 출발해 A/B 퍼즐과 키패드, 지하문, 지하 협동, 공동 봉인, 첫 보석, 역방향 지하 통과, 신규 복로와 상류 부두까지 0/0으로 끝났다. 준비 과정에서 실제로 버린 보석을 상대 슬롯이 회수했다. 시드 `1348746290`에서 Host 회랑은 192.743m/33.646초, Client 하수도는 234.232m/48.951초였다. 두 슬롯 모두 신규 복로에서 사망 0회였다.
- 실제 A 양쪽 회랑에서 1.00/0.85/0.70 배율의 안전 탐색 결과는 각각 264/10/9개였다. 확보 실패는 각각 12/2/4개였고 가장 긴 연속 실패는 0.667/0.200/0.433초였다. 왕로부터 연결한 A의 0.70 최대 실패는 1.067초였다. 밀도 우선과 실제 지지·장애물 조건을 유지한 결과다.
- 종료 C 재시도와 세 번째 D는 기존 Host 종료, Client 안내, 새 Relay 방 참여까지 각각 0/0이다. 처음 C는 새 방 접속 시간 초과, 처음 D는 준비 단계, 두 번째 D는 시험 Esc 입력에서 중단됐다. 같은 방 재경기 A는 0/0이다.
- `owner-hint-mixed-A-20261130-005919893`에서 Host의 8m 이내 경고 요청은 62건으로 수락 56건, 반복 억제 4건, 우선순위 제외 2건이었다. 전체 요청은 거리 제외 3929건, 수락 708건, 반복 억제 44건, 우선순위 제외 6건, 동시 큐 제한 4건이었다. Client 하수도 내부에서 물·물방울 루프가 활성화되고 이탈 이후 정리됐다. 이 로그는 게임의 오디오 재생 요청과 공간음 상태를 기록하며 사람 청취 평가는 별도로 남는다.
- 최종 owner HUD 변경의 D 피해 시험 `owner-hud-damage-D-20261130-011348553`은 0/0이다. 앞선 D 표본 949ms/1060ms에 대해 최종 원격 감속 두 건은 279ms/296ms였다. 첫째와 둘째 승인 순간의 스태미나 0.500/0.700이 같은 owner 기록에서 일치했다. 개별 두 건의 비교이며 신뢰성 있는 복제는 누락 수신과 재입장의 상태 경로로 유지한다.
- 최종 일반 빌드 `normal-owner-build-20261130-010432746`에서 생산 팔레트와 승인 피해 수신이 존재하고 개발 운전자·임페어먼트 진입점이 제외됐다. 실제 D3D11 메뉴 부팅과 정상 종료가 통과했다.
- 최종 owner HUD 변경의 격리 피해 A/C/D가 모두 0/0이다. 같은 소스의 Unity 믹서 참조 신호에서 여섯 버스의 100/50/0%, 음소거 격리, Master 합성을 확인했다. 하수도 트레이스와 달리 참조 시험은 일정한 신호를 사용했다. 신규 하수도의 WASAPI 출력과 사람 청취는 미측정이다.
- 전체 월드·경기·E2E는 최종 통합 범위다. 별도 PC, 사람의 경로 선택·난이도, 연출·지도·시점의 전 조합에 대한 동등 조건 성능 비교 및 배포 권리의 최종 감사가 남는다. 이번 작업에서는 기존 원본 에셋과 음원을 사용했다.

## V3-TRAP-FOLLOWUP

기준 `84b3c0f1f7571264074ff1ec149ed2b63672e9b7`. 실제 원격 게시 커밋 `194d6332fdf7782a9d9636f80a50f87b9616c42e`에서 Unity 6000.3.27f1 Windows D3D11 공식 지도 14장과 동쪽 공터 1장을 게시했다. 정리 전에 원격 커밋, 게시 영수증과 이미지 해시 15개를 대조했다. 당시 로컬 증거 경로는 `Docs/Development/TrapCorridorRenewal/V2/Boundary/`였다. [경계 저작](../Architecture/TrapCorridorArchitecture.md#v3-trap-followup-동쪽-공터-경계) · [집중 재현](PlaytestGuide.md#castle-return-boundary)

- 수정 전 `baseline.log`에서 두 생산 씬의 참조를 확인하고 Return 소켓에 개방 상태를 적용했다. 프리팹의 높이 2m, 반경 0.45m, 스킨과 단차 설정을 적용한 실제 CharacterController가 X=113, Z=2363의 갤러리 축에서 남쪽으로 걸어 Z=2355.93, 북쪽으로 달려 Z=2379.97까지 기단 위로 이탈했다. X=127에서는 남쪽으로 Z=2186.43까지 176m 이상 지면을 따라 이동했다.
- 수정 후 `after.log`와 `final-capsule-audit.log`에서 동일 시도의 캡슐은 Z=2360.78~2365.22에 머물렀다. Keep 문설주와 갤러리 접합부, 양쪽 공터에서 통로로의 역방향 접근, 분기와 합류 사이 외측, 하단 지형·구덩이 및 정문 바깥의 지지와 충돌을 표본으로 검사했다. 공터 바닥은 기존 안뜰에서 접근할 수 있고 복로 측벽에서 멈춘다. 성채 남벽 X=77의 바깥쪽 접근은 막혔으며 X=50의 기존 정문은 통과했다.
- Unity 6000.3.27f1에서 `TrapCorridorReviewV3.ValidateSaved`와 `SewerReviewV3.ValidateSaved`가 통과했다. Keep 내부와 회랑을 실제 생성기로 다시 만든 뒤 두 벽과 세 소켓을 통과 경로에서 검사했다. 동쪽 개방 통로를 X=85에서 X=177.57까지 지면을 밟아 연속 이동했고, 양쪽 이탈은 다시 막혔다. `regeneration.log`와 `d3d11-review/`에 Editor 물리와 D3D11 장면이 있다.
- Windows Development Player의 A `mixed-boundary-A`에서 두 피어가 기존 복로 직진벽 끝에서 멈추고 실제 걷기, 달리기, 점프, 달리기 점프로 양쪽 새 벽을 넘지 못했다. Host 3인칭과 Client 1인칭 렌즈도 벽 안쪽에 유지됐다. Client의 최대 충전 던지기와 별도 승인 충격 입력은 실제 owner 이동 처리에서 벽에 막혔다. 던지기는 통로 안에서 위치를 잡는 시험이며 충격은 해당 위치에 함정을 배치하는 대신 승인 입력을 주입했다.
- 동일 실행에서 실제 첫 보석과 새 입구 체크포인트, 공통 분기, 잠긴 하수도 철문, 12문양 해금, 회랑과 하수도, 공통 합류, 정문과 상류 부두를 확인했다. Host는 회랑에서 함정으로 한 번 사망한 뒤 입구 체크포인트에서 재개했다. 두 피어 종료 코드는 0/0이다. 최종 재생 코드의 변경은 걷기 및 달리기 시 출력되던 점프 로그를 정리한 것이다.
- 같은 빌드의 `outbound-keypad-A`는 기존 정문에서 왕로 A/B 네 단계, 실제 키패드, 왕로 지하문 통과와 재접속 후 상태 보존까지 0/0으로 완료했다.
- 전체 월드, 전체 경기, 전체 E2E Relay는 최종 통합으로 보류했다.

## V3-GRAPHICS-01

기준 `d3fc492529c54313826adcb23f571fcdf654ad65`. Unity 6000.3.27f1, URP 17.3.0, Windows D3D11, AMD Radeon 내장 GPU 한 대에서 검증한다. [설정 계약](../Architecture/GraphicsSettings.md) · [검증 절차](PlaytestGuide.md#v3-graphics-01)

- `PASS` · 일반 검증용 `V3Graphics-NormalReview`의 1280×720 실제 창에서 기본 높음, 낮음 전환, FPS 배지 및 로컬 저장을 확인했다. 별도 두 창에서 실제 입력으로 Relay 방을 생성하고 참여·준비·시작했다. 낮음에서 상대와 이름표, 두 시점, 전체 지도와 닫은 뒤 월드 복원, F3/F4 미노출을 확인했다. 일반 어셈블리에는 그래픽 설정이 들어 있으며 개발 관리자·계측·시험 진입점 7개가 제외됐다. 이 일반 빌드 이후의 공통 UI 변경은 도움말과 설정 행의 높이 조정이며 Developer Player의 네 렌더 타깃에서 확인했다.
- `PASS` · Playtest 04 디렉터리의 214개 파일과 ZIP의 SHA-256이 작업 전 값과 일치했다. 사용자 배포 경로는 유지한다.
- `PASS` · `shared-1080`에서 동일 PC의 실제 동시 렌더링으로 1920×1080 산기슭 품질별 3회가 0/0으로 완료됐다. 피어별 고정 렌즈, 수직 FOV 60°, VSync 0, 제한 -1, Client 전경, 회차마다 8초 예열과 30초 이상을 사용했다. 첫 표는 3회 중앙값이다.

| 두 피어 렌더링 | 품질 | FPS | 프레임 P50/P95/P99 ms | 1% low FPS | GPU ms | Main ms | Present 대기 ms |
| --- | --- | ---: | --- | ---: | ---: | ---: | ---: |
| 전경 Client | 높음 | 29.23 | 32.94 / 49.00 / 53.48 | 17.63 | 28.46 | 7.39 | 25.24 |
| 전경 Client | 중간 | 37.04 | 26.00 / 37.80 / 43.34 | 18.10 | 22.61 | 7.10 | 18.40 |
| 전경 Client | 낮음 | 60.18 | 15.73 / 27.03 / 30.64 | 22.30 | 11.69 | 6.26 | 9.26 |
| 배경 Host | 높음 | 5.58 | 181.14 / 258.73 / 310.49 | 3.10 | 155.95 | 19.02 | 159.18 |
| 배경 Host | 중간 | 5.30 | 187.28 / 279.08 / 317.72 | 3.04 | 160.29 | 18.06 | 165.03 |
| 배경 Host | 낮음 | 15.23 | 60.14 / 128.17 / 149.61 | 6.01 | 48.60 | 15.69 | 39.22 |

각 피어의 SRP 월드 카메라 한 개를 관측했다. 전경 Client의 높음·중간은 3,984 Draw Calls, 3,837 Batches, 73 SetPass, 1,434,158 Triangles였다. 낮음은 2,079 / 2,005 / 51 / 726,127이었다. 세 품질 전경 GC 중앙값은 모두 328 B/frame이다. SSAO 마커는 높음·중간에서 기록됐고 낮음에서는 0이다. 배경 GPU와 Present 값에는 공유 GPU 상태가 포함된다.

- `PASS` · `isolated-1080-win32`에서 같은 카메라 좌표·방향, 해상도, FOV 및 프레임 상한으로 품질별 세 번을 계측했다. Win32 전경은 두 Player 외부에 유지됐다. Host는 secure Relay 시뮬레이션을 유지하면서 SRP 카메라 0개와 잔여 제출 2 Draw Calls, 2 Batches, 1 SetPass, 4 Triangles를 기록했다. Client의 실제 렌더 카메라는 한 개였다.

| 동반 렌더링 격리 | FPS | 프레임 P50/P95/P99 ms | 1% low FPS | GPU ms | Main ms | Present 대기 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 높음 | 39.02 | 25.54 / 30.81 / 33.69 | 26.47 | 24.56 | 7.10 | 18.21 |
| 중간 | 44.38 | 21.88 / 30.68 / 36.46 | 26.13 | 20.40 | 6.83 | 14.80 |
| 낮음 | 75.46 | 12.44 / 19.48 / 24.97 | 34.03 | 11.60 | 6.02 | 6.44 |

Client의 높음·중간은 3,984 Draw Calls, 3,837 Batches, 73 SetPass, 1,434,146 Triangles였다. 낮음은 2,079 / 2,005 / 51 / 726,115였다. 세 품질 모두 GC 중앙값이 328 B/frame이었다. SSAO 마커가 높음·중간에서 기록됐고 낮음에서는 0이었다. 카메라가 다시 활성화되거나 위치·방향이 달라진 초기 격리 실행과 전경 제어 실패로 다른 실행이 겹친 표본은 제외했다.

- `PASS` · 같은 Development 빌드와 Win32 외부 창 전경으로 `shared-1080-win32`를 추가했다. 두 피어 모두 실제 카메라 한 개로 렌더링했고 0/0으로 끝났다. 두 실행의 render callback이 산기슭 위치와 방향을 확인했다. 격리 실행 357회와 동시 실행 372회의 Win32 확인에서 전경은 모두 Player 외부였다. 아래는 같은 외부 전경 조건의 동시 렌더링 3회 중앙값이다.

| 두 피어 렌더링 | 품질 | FPS | 프레임 P50/P95/P99 ms | 1% low FPS | GPU ms | Main ms | Present 대기 ms |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Client | 높음 | 19.61 | 48.78 / 70.82 / 85.06 | 10.90 | 43.35 | 8.30 | 40.30 |
| Client | 중간 | 25.24 | 38.30 / 55.29 / 65.02 | 13.50 | 33.62 | 7.41 | 30.72 |
| Client | 낮음 | 44.54 | 21.68 / 32.13 / 37.19 | 22.29 | 17.28 | 6.87 | 14.16 |
| Host | 높음 | 20.06 | 48.03 / 70.07 / 79.59 | 12.12 | 40.61 | 15.64 | 32.02 |
| Host | 중간 | 25.78 | 37.53 / 53.48 / 61.54 | 15.16 | 32.10 | 14.89 | 22.85 |
| Host | 낮음 | 44.10 | 22.27 / 30.94 / 35.23 | 20.32 | 17.54 | 14.79 | 7.65 |

동시 렌더링의 Draw Calls, Batches, SetPass, Triangles 및 Client GC 중앙값은 격리의 Client 값과 일치했다. Host GC는 높음·중간·낮음 각각 2,248 / 2,208 / 2,168 B/frame이다. 같은 상한과 VSync에서 낮음의 Client GPU 중앙값은 동시 렌더링에서 60%, 격리에서 53% 줄었다. SSAO 마커 활성 여부를 확인했으며 개별 렌더 패스의 GPU 시간은 `NOT_MEASURED`다.

- `PASS` · `local-write`와 `local-restore`에서 개별 변경 후 사용자 지정, 30/60/120 FPS, VSync의 상한 잠금과 해제, FPS 배지 및 재실행 복원을 확인했다. 그래픽 키가 없을 때 기본값, 전체화면 확인·취소·시간 만료, 기존 음량·감도·FOV·연출 값과 기본값 복원도 검사했다.
- `PASS` · 실제 창은 1280×720, 1600×900, 1920×1080으로 열렸다. 2560×1440 실제 창 요청은 1920×1080으로 제한됐다. 수정한 그래픽 탭의 레이아웃은 네 해상도의 D3D11 고정 렌더 타깃으로 검사했다. 첫 1920×1080 검사에서 발견한 도움말 한 줄의 높이를 수정한 뒤 네 크기가 모두 통과했다.
- `PASS` · `rematch-720` 두 피어가 결과와 두 번의 같은 방 재경기를 통과했다. 각 결과에서 로컬 그래픽 스냅샷과 활성 파이프라인 객체가 처음과 일치했고, 결과 미리보기의 RenderTexture와 기존 사운드·카메라 설정이 유지됐다.
- `PASS` · `visuals-complete` 0/0. 1600×900 Windows D3D11 실제 owner 뷰에서 품질별로 산기슭, 산악 정상 지면·체크포인트·경로 표시, 성채 내부, 회랑, 하수도 내부와 두 플레이어를 비교했다. 고정한 경고·활성 상태에서 낙하 바닥 경고, 붉은 경계, 가시, 불꽃, 화살, 칼날, 붕괴 개구부와 충격 링을 1·3인칭에서 확인했다. 접속한 실제 피어를 각 장면에 시험 배치하고 회랑 발동 시각을 고정했다. 낮음에서 전체 지도 배경을 캡처하고 M으로 닫은 뒤 양쪽 카메라 마스크가 복원됐다. 대기실과 결과 미리보기는 기존 RenderTexture를 사용했다.
- `PASS` · `regression-720-fixed-input` 0/0. 그래픽 사용자 지정 상태의 Host와 높음 상태의 Client가 서로의 설정에 영향 없이 진행했다. 1·3인칭 전환과 FOV·감도, 사운드·연출, Escape·지도 입력, 떠나기와 같은 경기 수동 재입장 후 로컬 설정을 확인했다. 스크립트 입력 시험은 Windows 물리 장치의 이벤트를 분리했으며 일반 Player smoke는 물리 입력을 사용했다.
- 정량 성능 표본은 산기슭이다. 다른 장면과 사용자 지정 50%의 가독성 조합, 별도 PC의 성능은 별도로 남는다. 전체 월드, 전체 경기 및 전체 E2E Relay는 이번 범위에서 보류한다. 무시 경로 `Docs/Development/GraphicsSettings/V1/`의 요약과 게시 영수증에 소스와 산출물 해시를 둔다.

## V3-PERF-WORLD-01

Base `faad4e9eeca6adfac66ea8367d03e0f13440c3ef`. Unity 6000.3.27f1, URP 17.3.0 and Windows D3D11 on one AMD Radeon integrated GPU. The retained Developer Player source, executable and assembly matched its publication receipt. [Saved world audit](../Architecture/TechnicalQualityAudit.md#v3-perf-world-01)

The foothill trials used 1920x1080, vertical FOV 60 degrees, VSync 0, uncapped FPS, eight seconds of warm-up and 30 seconds of timing. The Client SRP callback confirmed position `(-47.198, 76.795, -371.062)` and direction `(0.499, 0.087, 0.862)`. The isolated Host reported no camera callbacks and residual counts of two Draw Calls, two Batches, one SetPass and four Triangles. High foothill counts were 3,984 Draw Calls, 3,837 Batches, 73 SetPass and 1,434,146 Triangles.

The initial run changed external foreground windows. The serial retry used HWND and owning PID, with no Editor overlap. All nine isolated trials passed the focus check. The last shared High and Low trials changed windows and were excluded. These are medians of valid Client runs.

| Foothill condition | Quality | Runs | FPS / 1% low | P50 / P95 / P99 ms | GPU ms | Main / Present ms |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Companion rendering isolated | High | 3 | 23.67 / 11.70 | 40.23 / 60.67 / 73.71 | 37.63 | 8.37 / 30.16 |
| Companion rendering isolated | Medium | 3 | 28.25 / 10.75 | 33.65 / 48.47 / 59.98 | 31.19 | 8.14 / 24.30 |
| Companion rendering isolated | Low | 3 | 48.33 / 18.76 | 19.29 / 32.53 / 41.50 | 17.27 | 6.65 / 11.37 |
| Both peers rendering | High | 2 | 15.36 / 6.91 | 64.33 / 97.71 / 123.10 | 58.03 | 10.70 / 52.47 |
| Both peers rendering | Medium | 3 | 18.76 / 6.40 | 51.20 / 77.00 / 99.33 | 40.68 | 8.57 / 41.51 |
| Both peers rendering | Low | 2 | 30.19 / 12.87 | 31.90 / 50.77 / 69.25 | 26.60 | 8.28 / 23.11 |

Even with constant foreground, isolated High GPU run medians ranged from 28.27 to 38.74 ms. Isolated Client median GC was 328 B/frame at every preset. High exceeded 33.33/50 ms in median counts of 564/98 frames and Low in 61/5 frames. The baseline fixture did not record Render Thread or memory metrics.

A separate instrumented High foothill Development run collected 300 frames of Unity Profiler markers. Compare markers within this run only. The CPU values aggregate the named marker blocks.

| Marker | CPU ms | GPU ms |
| --- | ---: | ---: |
| DrawOpaqueObjects | 2.222 | 26.348 |
| SSAO | 0.173 | 11.581 |
| DrawDepthNormalPrepass | 2.332 | 2.445 |
| DrawSkybox | 0.093 | 0.316 |
| DrawTransparentObjects | 0.461 | 0.076 |
| Draw Main Light Shadowmap | 0.003 | <0.001 |
| Draw Additional Lights Shadowmap | 0.003 | <0.001 |
| UI.RenderOverlays | 0.172 | NOT_MEASURED |

UI GPU, isolated depth-only or post-process GPU, cascade counts and per-pass Draw Calls and Triangles were unmeasured. Default Editor D3D11 batch reported unsupported local Frame Debugger capture. The threaded retry reported local support but returned no events for the camera request.

At High, changing only SSAO to off kept scale at 100%, atlas at 2048, distance at 50 m and cascades at four. It produced 2,079 Draw Calls, 2,005 Batches, 51 SetPass and 726,115 Triangles, matching the preset submission delta. Separate changes to scale 67%, shadow distance 25 m and 0 m, atlas 512 and one cascade preserved High submission counts. The original pipeline was restored. Foreground and Unity focus differed during parts of the single-factor run, so timing was diagnostic.

The 64 m partition preserved all 519,159 indices and the original physical collider. Its 222 cells increased vertex storage from 87,154 to 98,041. The same binary's single High screen changed Draw Calls from 3,984 to 4,275, Triangles from 1,434,146 to 1,328,214 and GPU from 33.67 to 41.36 ms. Low changed Draw Calls from 2,079 to 2,224, Triangles from 726,115 to 673,149 and GPU from 22.88 to 15.12 ms. The increased submission, geometry storage and unfavorable High sample ruled out production retention.

Depth Priming Auto kept preset inputs and restored the renderer mode after one screen per quality. High GPU rose from 41.31 to 44.50 ms. Low GPU rose from 25.08 to 31.22 ms, with Draw Calls increasing from 2,079 to 3,981. The candidate was rejected.

The representative High fixture separately recorded 30 seconds after eight seconds of warm-up. The isolated Host had zero callbacks and the Client had one render camera. The moving foothill camera displaced 3.82 m. The Host's actual gem pickup and door crossing started the existing corridor schedule. Client announcements increased from 329 to 1,274 during the corridor sample and from 1,562 to 2,481 during the sewer sample. Trap density and admissions remained at their existing values.

| High diagnostic view | Draw Calls | Triangles | GPU ms | Render Thread ms |
| --- | ---: | ---: | ---: | ---: |
| Moving foothill | 3,985 | 1,434,210 | 38.37 | 4.59 |
| Summit | 3,938 | 1,421,674 | 39.87 | 4.07 |
| Bridge | 3,933 | 1,419,802 | 20.92 | 3.41 |
| Castle interior | 2,291 | 214,942 | 22.63 | 2.89 |
| Underground | 2,590 | 1,344,546 | 41.97 | 3.89 |
| Active corridor | 3,557 | 1,312,242 | 47.26 | 22.00 |
| Sewer | 1,468 | 1,265,160 | 36.48 | 8.23 |

These single runs had foreground transitions and do not establish a ranking or before-and-after performance. The six stationary views had zero active shadow lights. Frustum bounds and Renderer visibility flags included distant groups in indoor views. They do not establish pixel occlusion or per-pass draw attribution.

After collection, the Client direct quit raised a destroyed-reference `NullReferenceException` through `V3GameplayBootstrap.OnDisable` and `CorridorTrapPresentation.Return`, despite 0/0 process codes. V3-TRAP-LIFECYCLE-01 tracks this separately.

The investigation closed without a production candidate. A third shared High and Low repeat and actual occluded submissions remain deferred. Candidate visual and physics regression, ordinary Player replacement and official screenshots were inapplicable. Existing Playtest 04 and its ZIP preserved all 215 SHA-256 entries. The Developer Player executable and assembly matched the retained receipt. Evidence is ignored under `Docs/Development/WorldRendering/V1/`. Whole-world, full-match and full E2E Relay were deferred.


## V3-TRAP-LIFECYCLE-01

Production diff tested against `0b01bf5577ca9372106e998c0ccbfafc65287b44`. The original Windows D3D11 direct Client quit stack reached `Component.gameObject` from `CorridorTrapPresentation.Return` after NGO quit and Bootstrap disable. The correct regression checks inspect shutdown logs independently from exit codes. [Lifecycle contract](../Architecture/TrapCorridorArchitecture.md#v3-trap-lifecycle-01)

- `PASS` Three direct Client quits and one direct Host quit on Windows D3D11 Development secure Relay. The quitting peer observed epoch 1, a warning, an active trap, one or two flying arrows and one to six open floor supports. Both peers completed 0/0 in every case and the remaining peer observed the disconnect. Both roles passed isolated checks for duplicate pool returns, distinct subsequent rents, destroyed roots, repeated disposal and no allocations after disposal. The logs contained no recurrence of the teardown exception. The earlier driver attempts failed before quit because a fixture name was corrupted in generation. The verified retry selected a saved floor tile by its row and column.
- `PASS` Focused Profile A `corridorScheduling` and `corridorDamage` each finished 0/0. These exercised real rejoin, current snapshot restoration, same-room rematch, retired match packet rejection, affected damage and gem rules, floor support restoration and ordinary room close.
- `PASS` A separate Windows x64 `BuildOptions.None` retry opened the real D3D11 menu window, excluded the development symbols and closed with exit code zero and no teardown exception. The first ordinary build stalled at the Burst postprocess under system resource contention. The serial retry used one Unity job worker. The normal Player test covered front-end launch and close. Live corridor cases used Development secure Relay.

Build hashes, runtime and edition receipts are in ignored `Docs/Development/CorridorLifecycle/V1/`. No replacement of Playtest 04 or its ZIP was required. Whole-world, full-match and full E2E Relay remain deferred.

## V3-PERF-SSAO-01

Unity 6000.3.27f1, installed URP 17.3.0 and Windows D3D11 on one AMD Radeon integrated GPU. A temporary Development binary contained the verified corridor production diff and derived SSAO renderers. The baseline used stock High. Every candidate retained 100% render scale, a 2048 shadow atlas, 50 m distance and four cascades. All timing used the actual 1920x1080 render camera at the established foothill pose and FOV 60. The isolated Host produced no SRP camera calls. HWND and owning PID confirmed one external foreground per timing matrix. The Unity focus bit stayed at 1 throughout the Client trials despite the external Win32 foreground, so the native window observations determine the foreground description.

### Eight-second screening

Each trial had eight seconds of warm-up. These GPU medians are from this run only. Compared to the three interleaved stock samples, only downsampling gave a favorable screening signal. Depth Low and High change reconstruction quality relative to Depth Medium. Reduced AO samples changes eight to four with Depth Normals retained.

| Input | GPU ms | SSAO GPU ms | Depth Normals GPU ms | Disposition |
| --- | ---: | ---: | ---: | --- |
| Stock High range | 26.61-28.41 | 5.02-5.81 | 1.96-2.10 | Reference |
| Downsample | 21.22 | 1.58 | 1.89 | Repeat |
| Depth, Medium reconstruction | 33.80 | 7.79 | NOT_MEASURED | Rejected |
| Depth, Low reconstruction | 34.58 | 8.15 | NOT_MEASURED | Rejected |
| Depth, High reconstruction | 40.24 | 11.11 | NOT_MEASURED | Rejected |
| Four AO samples | 34.06 | 5.61 | 2.71 | Rejected |

The Depth Normals marker produced zero usable blocks in Depth configurations. The Depth-only timing marker was unavailable. Total Draw Calls and geometry counts remained near stock for all variants. SSAO Off was not repeated.

### Downsample repeat and visual review

Three 30-second samples per input with eight-second warm-up, alternating comparison order. All six native foreground checks passed. Three-run medians follow.

| Setting | FPS / 1% low | P95 / P99 ms | GPU ms | SSAO GPU ms | Depth Normals GPU ms | Draw Calls / Batches / Triangles |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Approved High | 27.77 / 12.88 | 50.69 / 73.42 | 30.279 | 6.439 | 2.007 | 3,984 / 3,837 / 1,434,146 |
| Downsample only | 32.44 / 16.55 | 42.93 / 52.38 | 25.944 | 1.904 | 2.271 | 3,984 / 3,837 / 1,434,146 |

The SSAO marker improved in each pair. Whole-frame GPU time changed by +0.97, -9.60 and -5.77 ms respectively. The three-run median improvement was 14.3% and the SSAO marker median fell 70.4%. Treat this as a result on one system, with varying whole-frame improvement. No cross-run comparison to the earlier WorldRendering GPU marker run is used.

Ten paired 1920x1080 views captured foothill, mountain, castle, corridor and sewer in first and third person, outside timing. Geometry and the inspected route and puzzle cues remained legible in the paired views. Contact contrast differed locally. The center-crop mean absolute luma difference ranged from 0 to 1.56 levels on an 8-bit scale; the largest crops were in the sewer. These raster differences include animated water, characters and UI changes. The visual capture staged camera stations and did not establish complete active-hazard visual parity. Runtime lifecycle checks cover live warnings and projectile/floor state separately, under the approved presets.

V3-GRAPHICS-02 approved Downsample for opt-in use with the existing approved presets. The combined binaries, foreground data, measurement summary and PNG pairs for this investigation were recorded under ignored `Docs/Development/SsaoScreening/V1/`. [Implementation checks](#v3-graphics-02)

## V3-GRAPHICS-02

Windows x64 ordinary (`BuildOptions.None`) and Developer builds succeeded in Unity 6000.3.27f1 with URP 17.3.0. Source baseline `77a4fec` includes corridor teardown fix `03d1dd0`. The ordinary assembly includes the SSAO control and excludes the 16 checked development symbols. Both alternate renderer and pipeline assets are in the ordinary package. Playtest 04 and its ZIP were preserved.

For SSAO Low, the pipeline differs from approved High only in asset name and renderer reference, and the renderer differs only in asset name and `Downsample`. All SSAO feature parameters match the Downsample candidate from V3-PERF-SSAO-01. The original PC and NoSSAO assets are byte-identical to the base.

The Developer D3D11 settings Relay case passed 0/0 with checks for default High, the actual three pipelines and renderers, the approved preset cycle, Custom, FPS limit, VSync, FPS badge, local camera and sound settings, map input, peer independence, and re-entry. The focused rematch passed 0/0 with SSAO Low seeded, preserving the selected pipeline and settings across two result and rematch cycles. These are same-PC sessions with two distinct Unity Authentication profiles.

The ordinary Player launched and closed cleanly in D3D11 with Development command-line flags and F3/F4 input. No developer overlay appeared. With the graphics key absent, the settings screen showed the approved High defaults. Actual clicks confirmed the three SSAO states. In two v1 snapshots, false restored as Off and true as High. The next graphics save wrote v2 while preserving Custom, 77% render scale, Medium shadows at 39 m, a 60 FPS stored cap, VSync and the FPS badge. Other existing preference values survived the SSAO saves. Low restored on relaunch, and the settings confirmation restored the full default High snapshot.

The 1600×900 D3D11 visual case passed 0/0. It used fixed first- and third-person viewpoints at the foothill, mountain, castle interior, corridor and sewer, with the same scale and shadows in all three SSAO modes. The staged Falling, Collapse and Spike views held the trap phase constant. The inspected captures show the fall shadow, warning cues, red active outline, collapse opening, partner, gem, checkpoint notification and HUD. Low's local contact contrast differs from High. The map opened in Low and restored the world camera on close. Graphics settings renders at 1280×720, 1600×900, 1920×1080 and 2560×1440 passed the layout checks. This review covers the recorded stations and trap phases. Water, character animation and time-limited HUD notices can vary between captures.

For the production implementation spot check, the two D3D11 peers used the same 1920×1080 foothill view and cap/VSync settings as the isolated comparison. The Host reported zero render camera callbacks. The Client used its fixed camera at FOV 60, and 24 Win32 observations per sample matched the same external foreground window. Each sample ran for 12 seconds after an eight-second warm-up.

| Sequence | SSAO GPU ms | Whole-frame GPU ms | Draw Calls / Batches / Triangles |
| --- | ---: | ---: | ---: |
| High | 6.490 | 30.707 | 3,984 / 3,837 / 1,434,198 |
| Low | 2.149 | 29.569 | 3,983 / 3,836 / 1,433,702 |
| High | 8.003 | 35.110 | 3,984 / 3,837 / 1,434,146 |

The medians retain the earlier improvement direction on this machine. Submission counts were close in this short run and matched in the earlier three-repeat comparison. The short sample does not replace that comparison. Full-world, full-match and full E2E Relay remain deferred.

Build hashes, native foreground observations and the post-push capture receipt are recorded in ignored `Docs/Development/GraphicsSsao/V1/`. The commit-qualified runtime capture set is published under ignored `Screenshots/Development/GraphicsSettings/`. [Settings contract](../Architecture/GraphicsSettings.md)

## V3-COOP-ROLE-01

기준 소스는 실제 main의 `788a8ff13fdea7f1f7642f33cbbaf29d7015420a`다. Unity 6000.3.27f1 Windows x64 Player로 같은 PC에서 D3D11과 Unity Relay DTLS를 사용했다. Candidate02는 기본 배치의 네 단계, 실제 uGUI 키패드, 물리 지하문과 재입장을 통과했다. 역할 교환 인자가 Player에 전달되지 않은 탐색 실행이므로 교환 결과에는 사용하지 않는다. 첫 검증 후보 Candidate03의 어셈블리 SHA-256은 `D6EF732FB44F0D3BF579F936E402420F0A21633AAAD33378FB88A410814A942B`다.

- `normal-Candidate03` 및 `swap-Candidate03`은 두 배치 모두 0/0이다. 네 단계의 실제 힌트와 송신기, 세 문양과 오답 초기화, 양쪽 문 열림, 두 uGUI 키패드, 효과음 대상, 지하문 체크포인트·통과 및 새 ClientId로 수동 재입장을 검증했다.
- 교환 실행은 서버 갱신 한 번에 들어온 두 Relay PlayerObject의 위치 표본과 별도의 실제 이동 충돌을 검증했다. Host는 A를 떠나 B를 선택했고 Client는 A를 얻었다. 고정 후 Host가 실제 A 발판 옆에서 보낸 요청과 역할 이전이 거부됐다. 기본 실행은 A가 먼저 힌트를 읽은 뒤 미선택 Client가 남은 B를 얻었다.
- `rejoin-Candidate03`은 0/0이다. 상류 부두 복구 뒤 새 ClientId에 기존 참가 슬롯과 고정 역할, 첫 단계 기록 및 진행 중이던 벽 메시지가 연결됐다.
- `developer-Candidate03`은 0/0이다. 승인된 Host B·Client A 이동 프리셋, 개발자 성채 해금과 네 기록, 기존 복로 준비 경로를 확인했다. 일반·Developer Player의 NGO 등록 1,560개가 같은 순서였다.
- `return-Candidate05`은 0/0이다. 교환 배치의 왕로 퍼즐과 키패드, 실제 지하문, 지하의 왕복 발판과 공동 봉인, 첫 보석의 생산 Return 전환, 신규 회랑, 실제 기록한 열두 문양과 공유 철문 해금 및 배수로 통과를 이어서 검증했다.
- `rematch-Candidate05`은 0/0이다. 두 차례 같은 방 재경기에서 기존 배정과 잠금이 초기화되고 로컬 번호가 비어 있는 것을 확인했다. 첫 재경기에서는 같은 참가자가 반대쪽 방에 들어가 새 역할을 얻었다.
- `swap-Candidate04`은 0/0이다. 두 역할, 점유 충돌 및 고정 후 상대 방 안내를 1280×720 HUD로 검토했다. Candidate03 이후 변경은 Development 캡처와 재경기 검증 픽스처에 한정된다. Candidate05 어셈블리 SHA-256은 `915C29942FBAFC20C58AD7E3A19F174A7C57E5826E7FBCB2567F7CE94BBD9B95`다.
- 첫 복로 실행의 지하 점프 실패는 단일 피어 쌍 재실행으로 통과했다. 재경기 픽스처에는 양쪽이 새 역할을 관측할 때까지 기다리는 지점과 countdown 부동소수점 오차 허용을 추가했다.

검증 로그와 후보 산출물은 Git 무시 경로 `Docs/Development/CastleRoles/V1/` 및 `Builds/`에 있다. 공식 캡처는 검증·푸시 뒤 진행한다. 전체 월드, 전체 경기, 전체 E2E Relay는 최종 통합에서 다룬다.

## V3-COOP-ROLE-02

**PASS** | Windows x64 Unity 6000.3.27f1, D3D11, same-PC Unity Authentication and DTLS Relay, profile A | Base `61cc87e`

| Host Castle / Underground | Development replay | Result |
| --- | --- | --- |
| A / A | `AA-Candidate04` | 0/0, eight timed crossings, both pads, first E pickup and permanent Return decks. |
| A / B | `AB-Candidate05` | 0/0, eight timed crossings, both pads, first E pickup and permanent Return decks. |
| B / A | `BA-Candidate07` | 0/0, extended role checks and eight timed crossings, real seal and E pickup, role-side altar respawn and reverse physical route to the Castle door. |
| B / B | `BB-Candidate05` | 0/0, eight timed crossings, both pads, first E pickup and permanent Return decks. |

- `cavernRoles` used physical Castle room admission at prepared entry poses, then staged completed Castle progress and the common cavern entry. Both players used normal movement, Space, and E to select and traverse the underground routes. The three builds share identical production runtime inputs in the local source hash receipt.
- The extended replay verified occupied A0, pre-lock exchange, rejection of a wrong-role A0 request after lock, 25-second support expiry, paired recovery, a real missed jump and new ClientId recovery on an approved fixed shelf. `Reconnect-Candidate07` exercised interrupted joint seal, rejoined altar participation, real first gem pickup, permanent Return decks, gem relocation and recovery after another reconnect.
- The saved-scene structure check passed. `Hazards-Candidate05` verified the 111 timed supports in eight groups, six fitted attack volumes, plus replicated warnings, hits, slow and knockback for one lane, and falling from the independent retracting stone. `Developer-Candidate05` verified the common start and both altar presets. `Rematch-Candidate05` verified two same-room resets of the role and lock values. Ordinary and Development builds matched 1,590 ordered NGO registration entries and the SDK DTLS default. The ordinary assembly excludes the replay drivers and Developer UI.
- The earlier `AB-Candidate01` physically solved the Castle and completed the cave both ways with Host on underground B. Its Client reached the gallery after all twelve approved sewer inputs and wet/dry movement, and timed out waiting for the common merge approval. `Corridor-Candidate05` passed the direct saved hall/sewer connections, including both actual merge approvals and scheduler pause. The focused results cover that boundary separately. Earlier BA retries revealed replay capsule conflicts and an outward jump over the wall-side shelf. The final driver uses separated approach points and jumps inward over the lava. The first reconnect attempt hit its last-jump replay timeout. The retry ran by itself.
- The per-peer exit codes, scoped replay markers, Player and assembly SHA-256 hashes, source manifests and diagnostics are in ignored `Docs/Development/UndergroundRoles/V1/`. The replay runs cover both roles on one PC. Whole-world, separate-PC human coverage, full match and full E2E Relay remain for final integration. This change to authority and role mapping uses the existing presentation and map assets, so official image publication is skipped.

## V3-PRESENTATION-AD-01 · 실제 플레이 광고 설계

기준 `6f385fe`. 4,065,640,497바이트 사람 플레이 원본의 전체 영상·오디오 디코드와 115,931개 영상 PTS를 확인했다. S/A 15개 원본 후보 186초. 검토 목록 20행의 ID·소스 범위·길이, 로컬 검토 이미지 32개, 시나리오의 연속 구간·선별 범위·총 107초(실제 플레이 104초)를 검증했다. 음성 내용·반응은 직접 청취 및 동의 대기다. 검증 대상은 원본과 문서이며 최종 광고 재생·게임 빌드·공식 스크린샷 게시는 이번 단계 범위 밖이다. [미디어 정보·근거·한계](../Presentation/RealPlayerFootageAnalysis.md) · [편집 시나리오](../Presentation/GameplayAdvertisementScenario.md)

## V3-PRESENTATION-AD-02 · 단일 경기 광고 마스터

기준 `f098396`. AD-01 원본 해시 일치. Windows 로컬 FFmpeg 9.1에서 완성본 전체 A/V 디코드 통과. 108.8초, 1920×1080, 30fps CFR, 3,264프레임, H.264 High yuv420p limited BT.709, AAC 48kHz 스테레오 채널당 5,222,400샘플. 연속 PTS와 faststart를 확인했다. 예상 밖 검정 프레임 0개. 최초 색 태그 누락 및 소스 휘도 차이를 수정하고 다시 측정했다. 주요 사건 13곳에서 원본과 마스터 대응 화면의 평균 절대 휘도차 최대 0.396(8비트), 오디오 파형 시차 0ms(8kHz 비교), 상관계수 최저 0.9966. 디코드 음량 −16.32 LUFS-I, −1.75 dBTP.

원본에서 우선 검토한 네 구간에 음향 신호가 있다. 로컬 인식기와 모델 조합은 확인되지 않았고 사람 목소리와 사담은 미확인이다. 결과창의 별칭 가림과 실제 경기 시간, 두 선체, 봉인과 소유권 UI를 화면 표본에서 확인했다. 두 사람의 영상·음성 동의, 사용자 전체 시청·청취 및 수업 제출 승인은 대기 중이다. [마스터 식별값과 검토 자료](../Presentation/FinalProjectVideo.md#ad-02-실제-경기-광고)

## V3-PRESENTATION-AD-RESET-01

기준 `b15bbad`. Windows에서 AD-02 MP4와 사람 원본의 SHA-256을 기존 기록과 대조했다. 이전 편집 타임라인·Contact Sheet와 원본 표본을 검토했다. 새 [스토리보드](../Presentation/AdvertisementStoryboard.md)의 23개 쇼트는 빈틈이나 중복 없이 0–110초(30fps, 3,300프레임)를 덮는다. 영상 파일 12개의 위치, 재생 창 길이·범위, 관찰·Driver 동시음 경로와 후보 음악 3개의 권리표 해시를 확인했다.

Windows FFmpeg와 Pillow로 실제 소스에서 여섯 장을 합성해 1920×1080 JPEG 디코드를 검사했다. 비교 판면의 31:07 빨강과 31:15 파랑, 같은 시각의 뗏목 분할, 실제 복로 HUD와 광고 활자의 분리를 보드에서 확인했다. 로컬 `Presentation/Working/AdvertisementReset/Advertisement-StyleBoard.jpg`는 2320×2110, SHA-256 `a61381068e95c230738abf0c3edadb1d2eecb5444477deade90451327fef8cb6`. 이미지와 조사 표본은 Git 무시, [재현 도구](../../Tools/Presentation/Build-AdvertisementStyleFrames.py)와 문서는 추적 대상이다. 신규 게임 캡처·빌드·광고 마스터 제작은 범위 밖이다. 음악의 실제 컷 적합성, 첫 관객의 이해와 창작 채택은 사용자 시사 대기다.

## V3-PRESENTATION-AD-RESET-02A · 10초 모션 시사본 두 편

기준 `5ad507fab364f2fbaa7b0d675cb159482e4f7e08`. Windows에서 프로젝트 루트의 `python Tools/Presentation/Render-AdvertisementMotionTests.py` 다음 `python Tools/Presentation/Validate-AdvertisementMotionTests.py`를 실행한다. 기존 로컬 원본, FFmpeg/ffprobe, Pillow, NumPy, SciPy, Impact와 프로젝트 Noto Sans KR을 사용한다. MP4 두 편과 16개 출력 프레임의 Contact Sheet는 로컬 `Presentation/Working/AdvertisementReset/MotionTests/`에 둔다. 편집·음향 소스와 해시, 출력 측정치는 같은 폴더의 [Bindings](../../Presentation/Working/AdvertisementReset/MotionTests/Advertisement-MotionTests-Bindings.json)와 [Validation](../../Presentation/Working/AdvertisementReset/MotionTests/Advertisement-MotionTests-Validation.json)을 추적한다.

| 검토본 | 실제 그림과 음향 | 디코드 결과 |
| --- | --- | --- |
| Opening | 2.5초씩 독립 관찰 timber-04의 공동 운반 → 기존 Blender title의 보석 단독 인서트 → strike-01의 타격과 드롭 → raft-01의 공동 뗏목 위 게임명. 세 관찰 컷은 각각의 field-trim.wav를 쓴다. SunsetWalk 5.32초에서 열고 타격에서 반주를 낮춘다. 20ms 단위 RMS 상승으로 찾은 원곡 12.82초 악센트가 게임명 첫 프레임에 온다. | −17.35 LUFS-I, −1.43 dBTP. SHA-256 `5cdf09c9d63415b5aea50528b766c086817196300fdb1ee622dc1c670ba9b35f` |
| TurningPoint | 같은 Relay Driver 시점 SH20, SH22 바인딩. 두 봉인 참여 HUD → 획득 전 실제 제단의 보석을 75프레임 정지 확대 → 해제 배너와 E 상호작용 → A 소유와 복로 배너. 0.88초부터 쓴 SunsetWalk는 해제 전에 사라진다. 같은 테이크의 field.wav에 기록된 봉인·획득음을 열고, 픽업 직후 마스터 230프레임에서 DeterminedPursuit 원곡 10.90초의 파형 상승으로 진입한다. | −17.29 LUFS-I, −5.07 dBTP. SHA-256 `f46356a8c24ca044458ad259964d6d6f7c9ef5a15ad078e84e08fb652206aec0` |

각 10.000초, 1920×1080, 30fps CFR, 300프레임, H.264 yuv420p limited SDR BT.709, AAC 스테레오 48kHz. 전체 A/V 디코드 오류 및 검정 프레임 0, 채널당 디코드 PCM 480,000샘플. 모든 영상 프레임 PTS 및 오디오 패킷 연속성 검사 통과. 첫 믹스의 타격 상관계수 0.267을 확인해 반주를 낮췄다. 최종 타격·봉인·획득 파형 시차 모두 0ms(12kHz 상관 비교), 각각 r=0.7119, 0.9999, 0.9999. 완성본의 사건 화면 4개와 대응 원본의 8비트 휘도 평균 절대차 최대 0.239.

AD-02의 시간 역행과 녹화 위 자막을 대신해 첫 화면부터 두 사람이 든 목재, 같은 보석을 떨어뜨리는 타격, 한 배에 탄 두 사람의 게임명으로 약속을 만든다. 시네마틱 보석과 서로 다른 관찰 테이크는 독립 컷이다. 전환부에서는 화면 아래에서 만난 적·청 선이 COMPETE에서 갈라진다. 영문·한글 활자와 실제 복로 배너를 1080p 및 448px 너비 표본에서 확인했다. 축소하면 E 안내와 참여 수치는 작고 제단의 기존 SEAL A/B 글자가 인물과 겹친다. 보석 정지 확대의 2.5초가 길게 느껴지는지, 소리를 들으며 처음 보는 사람이 경쟁 전환을 짚는지는 사용자 연속 시청·청취 대기다. 사람 경기의 혼합음은 사용하지 않았다. 시사본의 기술 검증을 마쳤으며 전체 110초 제작과 창작 채택은 사용자 검토 이후다. 게임 화면 변경, 새 촬영·빌드 및 공식 맵 캡처 게시 대상은 없다.

## V3-PRESENTATION-AD-RESET-02B · 전체 광고 내부 검토본

02A 기준 4a59595. Windows, 기존 원본과 FFmpeg 소프트웨어 인코더. 23개 보드 구간, 29개 편집 단위. 110.000초, 1920×1080 H.264 High, 30 CFR, yuv420p limited SDR BT.709, AAC stereo 48kHz. 3,300프레임 및 채널당 PCM 5,280,000샘플 전체 디코드. 오류·검정 프레임 0, 영상 PTS와 오디오 패킷 연속성 확인. −16.57 LUFS-I, 디코드 피크 −2.13 dBTP. 5.50초 타격, 42.967초 봉인, 45.467초 획득의 원본 PCM 대비 시차는 모두 0ms. 그림 대조 네 프레임의 휘도 MAE 최대 0.221. 원본 26개 해시를 대조했다. [검증 수치](../../Presentation/Output/AdvertisementReset-Validation.json) · [편집 바인딩](../../Presentation/Output/AdvertisementReset-Timeline.csv)

로컬 검토본은 Presentation/Output/TwinEdge-GameplayAdvertisement-Reset-1080p.mp4, 91,021,472바이트, SHA-256 0e02ec179fe7df152fafccad20de51f10efb6dbc1ef6195793abc39bdbddb60c. 같은 폴더의 AdvertisementReset-ContactSheet.jpg와 AdvertisementReset-BannerComparison.jpg는 디코드 표본이다. MP4·JPG는 로컬 보관하며 CSV·JSON을 공유한다. 이전 224px 판면과 새 128px 판면을 동일 사건에서 대조했다. 첫 카피 실제 잉크 높이는 영문 117→62px, 한글 49→35px. 복로 시작, 실제 드롭·탈취, 재획득, 승리와 경기 시간을 표본으로 확인했다. 작은 화면에서는 제단의 기존 월드 글자와 작은 E 안내가 경쟁한다. 영문·한글 글리프 검사 및 축소 표본 검토 완료.

사람 원본의 제목 표시줄을 잘라내고 플레이어 별칭을 프레임별로 탐지해 흐림 처리했으며 결과창 이름을 가렸다. 혼합 트랙의 음성 내용·권리 분리 확인이 없어 전부 뮤트했다. 프레임 표본과 수치 검증 후 전체 상영·청취와 창작 판단은 사용자 검토 대기다. 수업 제출·외부 이용 전 두 참여자 및 팀 자산·서체의 이용 범위 확인이 남는다. 게임 변경·신규 촬영·배포본 교체·공식 캡처 게시 없음.

## V3-PRESENTATION-AD-RESET-02C · 광고 시각 마감

기준 f1d8e3a. 02B 마스터의 SHA-256과 원본 입력을 확인하고 Windows에서 23개 보드 구간을 원본 영상으로 재조립했다. 검토용 MP4는 `Presentation/Output/TwinEdge-GameplayAdvertisement-Polished-1080p.mp4`, 96,660,878바이트, SHA-256 `6fc613798e201f7a13e52de698a473f495eeefee77a93142bd2fa9bb616d81f9`다. 같은 폴더의 AdvertisementPolished-ContactSheet.jpg와 AdvertisementPolished-Comparison.jpg는 디코드한 프레임이다. MP4와 JPG는 로컬 보관하고 [검증 JSON](../../Presentation/Output/AdvertisementPolished-Validation.json)과 [재현 명령](../Presentation/AdvertisementCreativeDirection.md)은 추적한다.

- 전체 디코드 결과 110.000초, 1920×1080 H.264 High, 30fps CFR, 3,300프레임, yuv420p limited SDR BT.709. 오류·검정 프레임 0. 영상 PTS와 오디오 패킷 연속성 확인. 48kHz AAC 스테레오, 채널당 5,280,000샘플, −16.57 LUFS-I, −2.13 dBTP. 02B AAC 스트림 복사 및 페이로드 해시 일치. 타격·봉인 해제·최초 획득음 모두 원본 PCM 시차 0ms. 네 사건 표본의 원본 대비 휘도 MAE 최대 0.238.
- 이름 가림을 거치지 않은 사람 원본에서 플레이와 승리 UI를 복원했다. 84.9초 캐릭터 이름 영역의 원본 대비 휘도 MAE는 36.787에서 2.906으로, 100초 결과창 이름은 13.829에서 1.329로 줄었다. 결과창에 경기 시간 01:02:31이 보인다. 사람 경기의 감마는 1.035, 채도 배율은 1.0이다. 같은 84.9초 게임 영역의 8비트 휘도 중앙값은 02B 92, 02C 94였다. sRGB Driver 변환은 한 번 적용하고 기존 관찰·Blender 원본은 기존 색 처리를 사용했다.
- 성채 송신실 1초를 추가하고 A 송신과 B 수신을 같은 사건에서 전체 화면으로 연결했다. B의 640×360 해상도와 원본 카메라 가장자리에서 잘린 월드 안내 글자는 남는다. 제단의 양옆 여백과 하단 광고 판면을 걷어 SEAL A/B와 복로 HUD를 함께 볼 수 있다. 같은 순간의 개인 뗏목 분할선은 24px에서 8px로 줄였다. 보석 비교는 실제 서로 다른 두 시점에 탈취 전후를 표기한다.
- 전체 컷 표본과 주요 장면의 전후 화면을 검토했다. 기존 원본·마스터·배포본 보존. 게임 소스·렌더링 변경, 새 촬영·빌드와 공식 스크린샷 게시는 해당 없음. 연속 시청과 청취에 따른 창작 승인은 사용자 검토 대기다. 사람 혼합음은 제외했으며 LMS 제출·외부 공개에는 두 참여자와 팀 자산·음악·서체의 이용 범위 확인이 남는다.
