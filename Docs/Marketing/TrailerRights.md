# Twin Edge 트레일러 권리 기록

초안의 목적은 비공개 팀 검토와 수업 발표 준비다. [FinalRelease](../Playtest/FinalRelease.md)의 Player 권리 감사에서 반복 검증할 입력과 영상 공개 전 별도 확인 항목을 가져왔다. 수업 자료 공유 링크, 강의 녹화·재송출, YouTube·Steam·GitHub Release·기타 공개 업로드는 팀 외부 공개 판단을 거친다. 참석 범위와 자료 보관 범위까지 확인한 후 실제 배포를 결정한다.

| 사용군 | 출처 및 현재 상태 | 연결 쇼트 / 공개 전 확인 |
| --- | --- | --- |
| 캐릭터·애니메이션·팀 전달 자산 | 프로덕션 캐릭터 FBX/Generic 리그, `02_Medieval_Fantasy_Models`, `05_Gimmick_Working_Assets`, `07_Revised_Gimmick_Models` 등 FinalRelease 패킹 목록. 비공개 개발 전달만 기록돼 있으며 개별 영상 공개권은 확인 대기다. | SH02–SH40. 실제 카메라에 나온 망토·인물·막대·목재·뗏목·성채 부품·함정·보석 및 팀 애니메이션별 원저자, 팀 합의, 외부 원본/파생물, 상업 홍보 가능 여부 확인. 권리 문서에는 전체 제작진 개인정보가 필요하지 않다. |
| KayKit | Kay Lousberg의 Dungeon Remastered 1.0. FinalRelease에서 실제 패킹 `dungeon_texture.png` 1개의 blob `3c36806274363fbe9edb04e8e4d2b46287778418` 및 제공자 CC0 고지 대조. | 패킹 일치 범위에만 근거를 적용하고 실제 보여지는 다른 텍스처의 공급자를 각각 확인. [고정 제공자 고지](https://github.com/KayKit-Game-Assets/KayKit-Dungeon-Remastered-1.0/blob/b0ca9bd96a8072ab36a3a5464f00ed1e06a16d07/LICENSE.txt) |
| 지형·외부 표면 | FinalRelease의 바이트 대조 범위는 Poly Haven Seaside Rock·Rock Face·Rock 01의 노멀·변위 4개와 ambientCG Rock 024 AO·변위·노멀 3개. 이 파일들의 CC0 근거를 확보했다. | 특히 SH01·10·12의 원경·지형, 실내 물·용암·성채 표면과 팀 파생물은 실제 렌더러의 재질 슬롯별 출처를 확인. [Poly Haven](https://polyhaven.com/license) · [ambientCG Rock 024](https://ambientcg.com/view?id=Rock024) |
| 기존 SFX·환경음 | 실제 `CoreAudioCues.asset`, `V3CourseAudio.asset` 및 AudioCredits의 CC0 항목. 게임 믹서의 피치·트림 등 등록 가공을 포함한다. | 테이크의 런타임 큐와 편집에 별도 얹은 음원 모두 자산 파일, 제작자, 취득 출처, 라이선스와 수정 내역 기록. [AudioCredits](../../Assets/Game/Audio/AudioCredits.txt) · [CC0 전문](../../Assets/Game/Audio/CC0-1.0.txt) |
| 자체 제작 합성음 | `SewerDrips.wav`는 Twin Edge 제작 기록에 따라 합성한 드립이다. AudioCredits에서 프로젝트 제작을 확인했다. | SH31 및 오디오 J컷 후보. 팀의 영상 이용 동의 범위 확인. [제작 기록](../../Assets/Game/Audio/AudioCredits.txt) |
| Noto Sans KR | 실제 추적 중인 `NotoSansKR-Regular.otf` 및 OFL 1.1 저장 고지. 화면으로 래스터화한 제목·자막에 사용한다. | 카드와 카피 전체. 폰트 파일 자체를 편집 패키지에 복제하는 경우 기존 저작권·OFL 고지와 폰트 배포 조건 적용. [저장 폰트](../../Assets/Game/UI/Fonts/NotoSansKR-Regular.otf) · [OFL 전문](../../Assets/Game/UI/Fonts/OFL.txt) |
| 브랜드 | 승인 UI의 영문 `TWIN EDGE`, 팀명 `양날의검`. 카드에는 위 폰트로 조판한다. | SH41. 팀명 및 로고 파일 사용 시 팀 승인과 정확한 버전 기록. 기존 이미지 로고 사용 여부는 선택 사항이다. [Presentation Design](../GameDesign/PresentationDesign.md) |
| BGM | AudioCredits에 Ancient Mysteries — sperrylion, Sunset Walk — KiluaBoy, Whispers in the Fog — Ruhinre, Determined Pursuit — Emma_MA, Sunset Plains — Yoiyami가 각각 CC0로 등록돼 있다. 별도 신규 홍보곡은 정해지지 않았다. | M01–M06 후보. 원본 URL, 크레딧, 파일 해시, 실제 편집 인·아웃을 청취 승인 후 남긴다. 외부 후보가 필요하면 영상 동기화, 편집, 공개 플랫폼·지역·수익화·크레딧 및 Content ID 조건을 증빙한 음원만 넣는다. 이번 작업의 구매와 신규 음원 다운로드는 0건이다. [기존 크레딧](../../Assets/Game/Audio/AudioCredits.txt) |

## 영상·음원 출처 기록

오프라인 테이크 영수증의 `TERRAIN-SURFACES`는 실제 지형과 원경, `TEAM-WORLD`는 팀 월드 모델과 재질을 가리킨다. SH02의 `TEAM-CHARACTERS`에는 생산 리그, 기존 Idle 클립 및 게임 망토 팔레트 인덱스 0·3이 포함된다. 네 클립은 무음 소스이며, 현장 PCM과 오디오 체크섬은 null이다. 기존 권리 증빙과 확인 대기 항목의 범위는 위 표를 따른다. 출력은 내부 검토용이다.

V3-TRAILER-03은 HWND 기반 GDI, WGC와 프로세스 단위 WASAPI를 시험했다. 대상 Player의 렌더링 스트림으로 오디오 수집을 제한했다. 실제 장면의 음원별 사용, 플레이어 가명·망토, 개발 표시와 퍼즐 정보 검토를 쇼트별 영수증에 기록한다. 방 생성·참여 로그와 원본 진단은 로컬 보관한다. 팀의 재생 검토와 외부 공개 승인은 대기 상태다. [라이브 촬영 기록](TrailerGameplayCapture.md)

라이브 영수증의 `GAME-SFX`는 생산 `CoreAudioCues`·`V3CourseAudio`의 실제 현장 PCM 사용을 가리킨다. 실제 WAV에서 목재 운반·설치음, 뗏목 노젓기, 공동 봉인·보석 획득, PvP 타격·잡기·저항·던지기, 결승 승리음을 대조했다. Music은 0%다. 쇼트별 WAV와 보정 인점은 로컬 영수증을 사용한다. SH14의 B측 주변 문양과 SH16 숫자·하단 안내는 로컬 바인딩의 좌표로 가린다. 공개 전 이 가림과 하단 개발 표시를 재생으로 확인하고 실제 효과·환경음의 권리를 검토한다.

후속 편집은 쇼트 ID 또는 큐 ID마다 실제 입력의 이름, Git blob 또는 SHA-256, 테이크/사용 프레임, 저작자, 원본 URI, 라이선스 증거와 확인일, 편집·가공, 허용 범위와 승인 담당자의 확인을 남긴다. 둘 이상이 참조하는 텍스처나 음원은 한 권리 레코드를 공유한다. 확인 대기 입력이 남은 공개본은 배포 승인 대상으로 올리기 전에 각 항목을 해결하거나, 승인된 동일 게임 콘텐츠의 대체 쇼트로 교체해 다시 감사한다. 라이브 화면의 닉네임과 두 분할 피어 출력에도 동일 절차를 적용하고 가명 외 개인정보, 방 코드, 인증 정보, 로컬 경로와 진단 문구는 최종 영상·오디오·메타데이터에서 검수한다.
