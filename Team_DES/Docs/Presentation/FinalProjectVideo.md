# Twin Edge 최종 프로젝트 게임플레이 영상

## AD-02 실제 경기 광고

로컬 시사용 파일은 `Presentation/Output/TwinEdge-GameplayAdvertisement-1080p.mp4`이다. 108.8초, 130,318,280바이트, SHA-256 `eff9723717b8a1bd21ff5a91a4bda58dbc2682fd12742762b15ab164b6dbb741`. 같은 폴더의 `GameplayAdvertisement-ContactSheet.jpg`, `GameplayAdvertisement-Timeline.csv`, `GameplayAdvertisement-Validation.json`으로 주요 화면, 원본 구간과 실측값을 확인할 수 있다.

원본 해시는 AD-01의 전체 디코드 검증 기록과 일치한다. 소스의 YUV 외관과 1920×1020 픽셀을 유지하며 위아래에 30px를 더했고, 녹화된 창 제목줄을 어두운 색으로 덮었다. 출력은 SDR BT.709다. 108.8초 중 실제 경기 105초, 끝 카드 3.8초다. 승리 후 소리가 카드까지 이어진다. 원음은 스테레오 한 트랙이다. 게임 BGM과 사람 음성의 포함 여부·내용은 미확인이다. 추가 음악은 없고 글꼴은 Noto Sans KR(OFL)이다.

프로젝트 루트에서 Python(Pillow, NumPy, SciPy) 및 PATH의 FFmpeg·ffprobe로 재현한다. 사용자는 카피와 소유권 알림이 수업 환경에서 읽히는지, 실제 두 사람이 함께한 재미가 전해지는지 시사하고, 특히 봉인·용암·탈취·결승 때의 원음을 확인한다. 경기 화면과 별칭 사용, 목소리·사담 사용에 대한 두 사람의 동의 및 기존 팀 자산의 수업 이용 범위가 확인될 때까지 내부 검토용이다. [실제 타임라인](GameplayAdvertisementScenario.md) · [권리 기록](../Marketing/TrailerRights.md)

```powershell
python Tools/Presentation/Render-GameplayAdvertisement.py --preview
python Tools/Presentation/Render-GameplayAdvertisement.py
python Tools/Presentation/Validate-GameplayAdvertisement.py
```

## 기존 과제 영상

대학교 「게임 개발 이론 및 실제」 최종 과제는 1분 30초~2분 안에 게임의 재미를 보여주는 영상 한 편이다. 두 사람이 한 보석을 향해 함께 가고, 돌아올 때에는 그 보석을 서로 빼앗을 수 있다는 규칙을 한국어 자막과 실제 플레이로 설명한다.

[제출용 MP4](../../Presentation/Output/TwinEdge-FinalProject-Gameplay-1080p.mp4) · [장면표](../../Presentation/Output/FinalProjectVideo-ContactSheet.jpg) · [로컬 검증 결과](../../Presentation/Output/FinalProjectVideo-Validation.json)

## R1 수업 발표용 비교본

[110초 R1 MP4](../../Presentation/Output/TwinEdge-FinalProject-Gameplay-R1-1080p.mp4) · [36컷 장면표](../../Presentation/Output/FinalProjectVideo-R1-ContactSheet.jpg) · [프레임별 타임라인 CSV](../../Presentation/Output/FinalProjectVideo-R1-Timeline.csv) · [같은 막대 장면의 자막 비교](../../Presentation/Output/FinalProjectVideo-R1-CaptionComparison.jpg) · [복호 검증 JSON](../../Presentation/Output/FinalProjectVideo-R1-Validation.json)

| 장면 | 기존 영상 | R1 | 달라진 점 |
| --- | --- | --- | --- |
| 도입 | 0–9초 | 0–7초 | 막대 회전, 공동 운반, 타격 위에 게임명과 한 명의 승자라는 규칙을 얹었다. |
| 막대 협동 | 9–22.33초 | 7–20초 | 지지하는 A와 상승하는 B, 착지와 다음 축 교대를 이어 보여준다. |
| 목재와 뗏목 | 22.33–36.33초 | 20–30초 | 공동 운반과 설치를 연결하고 완성 다리 횡단과 동승으로 넘어간다. |
| 성채와 지하 | 36.33–55.50초 | 30–46초 | 같은 승인 사건의 A 입력과 B 화면에서 켜지는 문양 하나를 차례로 보여준다. 이어지는 발판 승인과 문 개방은 별도 사례다. 지하에서는 스위치와 25초 제한을 먼저 보여준다. |
| 공동 봉인과 획득 | 55.50–64.67초 | 46–55.17초 | 실제 2/2 참여에서 최초 E 획득까지 이어진다. A가 보석을 얻는 순간은 61.00초에서 51.50초로 옮겼다. 복로 배너가 먼저 읽히도록 설명을 늦췄다. |
| 복로 선택 | 64.67–76.47초 | 55.17–70초 | 충격에 밀린 A가 보석을 유지하는 장면과 하수도 문 개방을 대비했다. 이후 같은 회랑 경기의 별도 화살 피해로 보석을 놓치고 A가 다시 줍는 순간을 추가했다. |
| 경쟁과 역전 | 76.47–92.87초 | 70–92초 | 7.93초 동안 붕괴 다리에서 보석을 든 A와 B가 뛰는 모습을 한 컷에 담았다. 잡기 저항과 던지기 사례 뒤 85–92초에는 별도 대결의 원래 210프레임과 현장 PCM을 그대로 배치했다. B의 명중, A의 드롭, B의 E 재획득과 HUD가 이어진다. |
| 복로 결승과 마무리 | 92.87–110초 | 92–110초 | 개인 뗏목, 붕괴 다리, 산악 발사 후 보석 소유자의 결승 진입과 B 승리 판정을 보여준다. 108.13초부터 엔드 카드다. |

최초 획득에서 엔드 카드 직전까지의 경쟁 플레이가 46.00초에서 56.63초로 늘었다. 도입 뒤 첫 획득까지의 협동은 52.00초에서 44.50초로 줄었다. 정적 타이틀은 7.00초에서 1.87초, 게임 화면의 편집 자막은 88.83초에서 86.50초가 됐다. R1의 일반 플레이어 시점은 78.47초, 독립 관찰은 29.67초로 실제 플레이가 3,244프레임(98.3%)이다.

기존 영상 29개·PCM 28개의 해시를 확인하고 기존 촬영분의 막대 관찰 테이크를 추가해 영상 30개·PCM 29개를 사용했다. 다리 원본 `adaptive-bridge-return-b-0043`의 복로 준비 이후에 A 소유와 두 인물의 이동을 확인했다. 이 컷은 두 사람이 나란히 달리고 뛰는 상황까지 보여준다. 한 경기에서 장거리 도주, 격차 축소, 탈취, 재추격까지 이어지는 사람 플레이 원본은 확인되지 않았다. 기존 검증 Driver와 촬영분으로 표현 가능한 범위에서 편집을 마쳤다. 신규 촬영과 게임 변경은 0건이다. [촬영 기록](../Marketing/TrailerGameplayCapture.md) · [R1 편집 명세](../../Tools/Presentation/FinalProjectVideo-R1-Manifest.json)

Noto Sans KR로 주요 문장을 46px에서 60px, 키워드를 28px에서 36px로 키웠다. 협동의 금색과 경쟁의 옅은 청록색, 가장자리 그라데이션으로 실제 HUD와 편집 자막을 구분했다. 막대의 먼 쪽 인물과 복로 배너가 있는 컷은 자막을 오른쪽 아래로 옮겼다. 조립본 전체를 컷별로 표본 검토하고 1080p와 960×540, 480×270에서 대표 문구와 배치를 확인했다. 원본 HUD와 승리 화면의 편집 범위, 방 정보·시험 시간·개발자 표시는 화면 표본으로 점검했다. 강의실 프로젝터의 실측, 사람 청취와 첫 시청자의 재미 평가는 대기 중이다.

R1은 75,404,166바이트, SHA-256 `35517c7140708c4ef3e04df4de68941299de33e4680e72dd3bb02a0269637ae0`이다. 1920×1080, H.264 High, yuv420p, SDR BT.709, 30fps CFR, 3,300프레임과 정상 PTS를 확인했다. AAC 스테레오 48kHz를 복호한 결과 채널당 5,280,000샘플, −16.55 LUFS-I, −3.19 dBTP였다. 전체 디코드 오류 및 예상 밖 검정 프레임은 0개였다. 회랑 발소리와 잡기·저항·던지기에서 음악을 낮춘 뒤 현장 PCM과 최종 AAC의 14개 파형 접점을 대조했다. 원본 화면 PTS 대비 차이는 −23.21~+24.21ms였다.

촬영 PC에서 `python Tools/Presentation/Render-FinalProjectVideo.py --r1`으로 조립하고 검토한다. 검토한 조립본을 위 R1 MP4 경로로 복사한 뒤 `python Tools/Presentation/Review-FinalProjectVideo-R1.py`와 `python Tools/Presentation/Validate-FinalProjectVideo.py --r1`으로 검토 자료와 검증 결과를 재생성한다. 기존 제출본은 원래 해시를 유지한다. 공식 영상·NoText·썸네일의 납품 해시, 일반·Developer Player와 ZIP 및 공식 스크린샷 545개 파일을 기존 보존 기록과 대조했다. 영상과 검토 자료는 로컬 Git 무시 경로에 보관한다. 수업 제출 여부는 사용자 비교 후 결정한다.

## 편집과 원본

아래 시각은 초 단위로 반올림했다. 편집 명세에는 반개방 프레임 구간, 원본의 PTS 단위와 입·출점, PCM 샘플 범위, 테이크, 해시 및 권리 ID가 있다. FPS 표기는 원본 스트림의 r_frame_rate다. 가변 간격으로 기록한 원본은 PTS에 맞춰 정상 속도 30fps로 재표본화했다. [프레임별 명세](../../Tools/Presentation/FinalProjectVideoManifest.json)

| 시각 | 실제 화면과 전달할 재미 | 선별 결과 |
| --- | --- | --- |
| 0:00–0:09 | 두 사람이 같은 목재를 드는 장면과 보석을 두고 부딪히는 장면을 예고편처럼 짝지은 뒤 게임명과 왕복 규칙을 제시한다. | RETRIM · TE-carry, TE-strike |
| 0:09–0:22 | 32m 막대의 양 끝 결합, 피벗, 봉우리 지지면 착지, 다음 축으로 역할 교대. | AVAILABLE · SH03–05, P03 독립 관찰 |
| 0:22–0:36 | 같은 목재의 공동 운반과 설치, 완성된 다리 횡단, 공동 뗏목의 노젓기. 완성 다리 횡단은 별도 경기다. | RETRIM · TE-carry/install, SH08–09, TE-row |
| 0:36–0:46 | A가 전송한 문양이 B의 벽에 나타난다. 같은 승인 사건의 두 화면을 순서대로 제시하고 별도 발판 승인·문 개방 사례로 잇는다. 수신 원본은 640×360이며 주변 문양을 흐렸다. | COMPOSITE · SH13, SH14 A/B, SH15–16 |
| 0:46–0:56 | 상대가 연 발판에서 25초 안에 점프하고, 역할을 바꾼 다음 사례에서 반대쪽이 착지한다. | AVAILABLE · SH17, TE-jump, SH19 |
| 0:56–1:05 | 한 경기에서 공동 봉인 2/2, 제단 개방, A의 첫 E 획득, 실제 보석 부착과 복로 배너까지 이어진다. 획득 순간에는 편집 음악을 비웠다. | RETRIM · SH20–22 공용 원본 |
| 1:05–1:16 | 회랑을 돌파하는 선택과 기억한 문양으로 하수도에 들어가는 선택을 교차 편집했다. 충격 함정에서는 소유권을 유지한다. 경로별로 다른 경기의 사례다. | AVAILABLE · TE-danger, SH28, SH30–31 |
| 1:16–1:33 | 잡기 저항과 충전 던지기 사례 뒤에 관찰 시점의 쟁탈을 보여준다. 마지막 7초는 플레이어 화면 한 컷에서 A의 소유, B의 타격, 드롭, B의 실제 E 재획득을 따라간다. | RETRIM · SH33–34, TE-strike, SH32/35 공용 원본 |
| 1:33–1:50 | 각자 탄 뗏목, 붕괴하는 다리, 산악 충전·발사·착지, 보석을 가진 B의 실제 결승 진입과 승리. 결과 화면은 시험 시간을 제외한 구도로 편집했다. | AVAILABLE · SH36, TE-collapse, TE-launch, SH39–40, 게임명 |

플레이어 시점은 70.3초(63.9%), 독립 관찰은 32.7초(29.7%), 타이틀 카드는 7초(6.4%)다. 실제 게임플레이가 **103초(93.6%)**다. 전체 35컷에 영상 입력 29개, 현장 PCM 28개를 사용했다. 편집용 관찰 테이크와 P03, 플레이어 촬영 파일에서 직접 구성했다. 기존 리뷰 2편과 공식·NoText 마스터, 두 오프닝 바인딩을 확인했다. 이전 완성 MP4의 영상·오디오는 사용하지 않았다.

추가 촬영·오프라인 시네마틱은 0초다. 실패 후 재시도와 사람 반응은 OMIT로 결정했다. 사용 동의가 확인된 팀원 반응 녹음은 인계 자료에서 확인되지 않았다. 실제 조작은 격리된 두 Relay 피어의 자동 Driver가 수행했다. 기능별 촬영에는 출발 위치나 경기 상태 준비가 포함된다. 봉인, 입력, 소유권 이전과 승리 판정은 생산 규칙으로 발생했다. [테이크별 촬영 조건](../Marketing/TrailerGameplayCapture.md) · [통합 경기 기록](../Playtest/FinalIntegration.md)

## 파일과 확인 범위

- 110.000초, 1920×1080, 16:9, 30fps CFR, H.264 High, yuv420p, SDR BT.709 limited, AAC 스테레오 48kHz.
- 69,899,013바이트. SHA-256 `6e5619af010d465fdbf4cf594f67e42ee465689cdeab5b21de0b568936ce3d80`.
- 영상 3,300프레임의 PTS와 채널당 복호 PCM 5,280,000샘플을 확인했다. 전체 디코드 오류와 검정 프레임은 0개다. 최종 AAC 계측은 −16.41 LUFS-I, −3.11 dBTP다.
- 전체 조립 후 시각 표본에서 자막, 성채 양면, 소유권 전환, 마무리 화면을 검토했다. 첫 장면을 공동 운반으로 변경하고 수신 문양의 주변 처리와 초반 규칙 설명을 조정했다. 봉인·첫 획득·타격·탈취·승리에서 복호 AAC와 원본 PCM의 파형 매치 및 원본 화면 PTS 간 차이는 −9.00~+9.12ms였다.
- 원본이 있는 촬영 PC에서 `python Tools/Presentation/Render-FinalProjectVideo.py`로 전체 조립본을 만들 수 있다. 검토 후 동일 파일을 출력 경로에 두고 `python Tools/Presentation/Validate-FinalProjectVideo.py`로 재검증한다. Git에는 명세·스크립트·공유 기록을 보관하며 영상과 검증 원본은 로컬 경로에 있다.

## 제출 전 시청과 권리

처음 보는 시청자가 성채에서 누가 단서를 보내는지, 약 1:01에 무엇이 경쟁을 시작시키는지, 약 1:29에 누가 보석을 주웠고 무엇을 해야 이기는지 설명할 수 있는지 확인한다. 실제 발표 환경의 스피커로 획득·탈취음과 배경음악의 균형을 확인할 필요가 있다. 팀 전체 청취와 첫 시청자의 재미 평가는 대기 중이다.

음악은 기존 CC0 Sunset Walk와 Determined Pursuit, 현장음은 실제 WASAPI 게임 출력, 글꼴은 Noto Sans KR(OFL)이다. 팀 캐릭터·기믹·외부 파생 모델 및 일부 재질에는 비공개 개발 전달 기록만 있다. 확인된 CC0 표면·효과음의 권리는 해당 자산에 한정된다. LMS 전달과 보관, 수업 상영·녹화, 외부 공개는 각각 팀 동의와 자산 사용 범위를 확인해야 한다. 작업 범위는 로컬 파일 제작까지다. [권리 기록](../Marketing/TrailerRights.md) · [게임 음원 크레딧](../../Assets/Game/Audio/AudioCredits.txt)
