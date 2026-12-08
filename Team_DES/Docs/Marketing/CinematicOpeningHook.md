# Twin Edge 6초 오프닝 테스트

**최종 편집 결정 (V3-TRAILER-05).** 사용자는 R1·R2를 96초 본편과 직접 비교한 뒤 기존의 차분한 오프닝을 선택했다. 두 테스트는 제작 및 검증을 완료했다. 최종 편집에서의 미채택은 창작 결정이다. 아래 기록과 비교 영상·설정은 보존한다. [최종 납품](FinalTrailer.md)

복로의 R 발사와 왕로의 협동 착지를 예고 몽타주로 앞세웠다. 3초에 음악을 낮추고 두 여행자의 여정을 시작한다. [독립 MP4](../../Marketing/Output/OpeningHook/TwinEdge-OpeningHook-6s-1080p.mp4) · [프레임 비교](../../Marketing/Output/OpeningHook/OpeningHook-ContactSheet.jpg)

| 마스터 [in, out) | 편집 원본 및 트림 | 화면과 소리 |
| --- | --- | --- |
| H01 [0,45) | TE-launch, sequence-launch-01 관찰기 conform [46,91) | f1에 LaunchFire. 1664×936 중앙 크롭으로 보석을 든 비행 인물과 출발 지형을 함께 잡았다. 보정된 테이크 PCM의 발사·비행음을 사용했다. |
| H02 [45,90) | TE-landing, concept-oblique-01의 P03_MAIN.mkv [133,178) | 하드 컷. 화면 왼쪽 아래 지지점에서 오른쪽 위 동료까지 32m 막대 전체를 유지한다. f86에 Peak_02 착지 및 PoleContact. P03-field.wav의 보정된 접촉음을 사용했다. |
| H03 [90,180) | TE-turn, travellers-production의 travellers.mp4 [28,118) | 하드 컷. 후방의 두 전신이 능선을 향해 걷는다. 기존 지지발 교대 10곳에 등록 StepSoft를 배치하고 MountainWind 환경음을 깔았다. 두 레이어는 Blender 연출용이다. |

음악은 CC0 Sunset Walk의 12.79초부터 한 구절을 사용했다. 첫 어택을 발사에 붙이고 막대 접촉 전에 음악을 낮춰 탐험 장면까지 이어간다. 피크 여유는 믹스 전체에 일정한 게인을 적용해 확보했다. P03 네이티브 sRGB 입력에 기존 BT.709 변환을 한 번 적용했다. 여행자는 기존 STYLE D 중간톤 대비와 채도 보정을 사용했다. 신규 촬영·렌더·문구는 없다. 그립·피벗 클로즈업은 반대쪽 인물이 프레임 밖에 있었고, 역할 교대는 플레이 시점이었다. 능선 단독 컷보다 여행자 전신 컷에서 이동 주체가 잘 읽혔다.

원본을 보관한 PC에서 프로젝트 루트 기준 `python Tools/Marketing/Render-OpeningHook.py preview`로 조립본을 만들고, 같은 명령의 `final`로 독립 MP4와 편집 바인딩을 생성한다. [트림·PTS·현장음·음악 바인딩](../../Tools/Marketing/OpeningHook-EditBinding.json)

## 출력 검증과 검토 범위

MP4 SHA-256은 `b47f99310d89d28b427d1fc9ef93cd9cce50277bedd3e9bcad190a78894cbd25`다. 6.000초, 1920×1080, H.264 High, SDR BT.709 limited, 30fps CFR, 180개 PTS와 AAC 스테레오 48 kHz 채널당 288,000샘플을 실제 출력에서 확인했다. 전체 복호 오류와 검은 프레임은 0개다. AAC 복호 후 −23.98 LUFS-I, −1.93 dBTP였다. 발사·착지·발걸음 주변 네 구간에서 믹스 대비 AAC의 추가 지연은 0샘플이었다. [로컬 검증 영수증](../../Marketing/Output/OpeningHook/OpeningHook-Validation.json)

조립본을 0.25초 간격으로 확인하고 최종본의 컷 양쪽과 주요 동작을 비교했다. 점검 프레임에 개발자 UI나 개인 식별 정보는 보이지 않았다. H02는 양 끝점을 한 화면에 유지해 개별 캐릭터와 착지 직전 회전량이 작다. H03의 기존 180프레임 리그 검사에서 지지발 높이 오차는 0.000003m 미만이었다. 전 구간 사람의 실시간 시청·청취와 연출 승인은 남아 있다.

기존 Review·Clean 해시, v1.0.0 배포본·ZIP을 포함한 보호 자료와 편집 원본, 제작 Blender 씬 7개를 대조했다. 96초 본편 반영 및 V3-TRAILER-05는 별도 사용자 요청을 기다린다.

## R2 · 발사와 협동 동작을 가까이 본 6초

발판에서 협곡으로 건너가는 인물, 막대를 잡는 손, 반대편 여행자의 상승 순으로 첫 3초를 편집했다. f90에서 전신 보행으로 전환하고 f150에서 두 사람이 향하는 산등성이를 드러낸다. [독립 R2 MP4](../../Marketing/Output/OpeningHook/TwinEdge-OpeningHook-R2-6s-1080p.mp4) · [R1과 같은 프레임 비교](../../Marketing/Output/OpeningHook/OpeningHook-R2-Comparison.jpg) · [다섯 쇼트의 시작·중간·끝](../../Marketing/Output/OpeningHook/OpeningHook-R2-ContactSheet.jpg)

| 마스터 [in, out) | 실제 원본과 입력 프레임 [in, out) | 선택 근거 |
| --- | --- | --- |
| H01 [0,45) | hook-r2-launch-02, WGC [65,110) | 9.5m 후방 사선. 출발 인물은 첫 화면 높이의 약 20%이며, f1에 실제 발사음이 시작된다. 가까운 발판이 빠지면서 협곡과 비행 방향이 보인다. |
| H02A [45,66) | TE-grips, sequence-grips-01 네이티브 WGC [2,25) | 붉은 망토 인물이 돌아서 손을 얹는 순간을 선택했다. 같은 테이크의 PoleGrab이 f51에 들도록 배치했다. |
| H02B [66,90) | hook-r2-ascent-02, WGC [30,51) | 8m 측면 추적. 양 끝의 발 위치에서 측정한 고도각은 9.60°→18.96°다. 동료가 5.06m 오르는 동안 지지점 높이는 132.12m를 유지했다. 손잡기와 상승은 서로 다른 Relay 사건이다. |
| H03A [90,150) | TE-turn, travellers.mp4 [40,100) | 이미 걷고 있는 두 전신을 선택했다. 원래 리그의 지지발 교대 7회에 StepSoft를 배치했다. |
| H03B [150,180) | TE-ridge, 기존 18초 콘셉트 P01 variant 2 [44,74) | 인물이 걸어 들어가는 방향에서 산등성이 너머가 열리는 실제 산악 크레인 컷으로 전환했다. |

Unity 6000.3.27f1에서 촬영용 사본의 스크립트만 빌드했다. 실제 D3D11 두 피어와 720p WGC·WASAPI를 썼다. 새 발사·상승 테이크의 영상, PCM, 시계, 이벤트와 Take.json은 각각 [발사 원본](../../Marketing/Working/Gameplay/SH38/hook-r2-launch-02/)과 [상승 원본](../../Marketing/Working/Gameplay/SH04/hook-r2-ascent-02/)에 있다. 첫 상승 테이크는 투구 상단이 잘려 제외했다. 두 채택 테이크 모두 종료 후 Camera.main·렌더 대상·HUD 복원을 확인했다. Blender 재렌더링은 없었다. 예고 몽타주에서 상승하는 인물의 반대쪽 지지자는 화면 밖에 있다. 두 실제 착지는 각각 원본 후반에 있으므로 착지 충격음을 앞당겨 넣지 않았다.

### 음향과 검증

Sunset Walk의 R1 구간과 본편 첫 구절, Determined Pursuit의 71.8초 구간을 계측했다. R1 구절의 0.5초 RMS는 −31.0~−10.4 dBFS로 편차가 컸다. Determined Pursuit는 −15.4~−13.7 dBFS여서 한 구절로 액션을 유지하고, 손이 붙는 순간에 음악을 낮춘 뒤 보행부터 완화했다. 음악·발사 현장음·막대 현장음·발걸음 Foley·산악 환경음 5개 스템을 분리했다. 발사음과 그립음은 실제 PCM이며, 능선 전환에서 발걸음 스템은 끝난다.

| AAC 복호 계측 | R1 | R2 |
| --- | ---: | ---: |
| 통합 LUFS-I | −23.98 | −16.99 |
| 최대 3초 Short-term LUFS | −22.0 | −15.2 |
| 최대 400ms Momentary LUFS | −14.1 | −14.3 |
| True Peak dBTP | −1.93 | −3.87 |

Clean 본편의 실제 0–6초는 −18.05 LUFS-I, 6–12초는 −17.00 LUFS-I다. R2는 6.000초, 1920×1080, 30 CFR, H.264 High SDR BT.709 limited, AAC 스테레오 48kHz다. 180개 PTS와 채널당 288,000샘플, 다섯 쇼트 모두의 원본 대비 출력 프레임을 검증했다. 전체 복호 오류·검정 프레임은 0이며, 검사한 5개 구간의 믹스 대비 AAC 추가 지연은 0샘플이다. 720p 현장 원본을 사용한 인물 윤곽과 지형의 세부 묘사에는 한계가 있다. 대표 프레임에서 개발자 표시와 개인정보가 보이지 않았다. 사람의 연속 시청·청취 및 최종 연출 승인은 대기 중이다.

R2 SHA-256은 `e3bd9caf5abe756cd9781ce659c6480827b43578e572e3a6c8afd83f9a68a289`다. 기존 6초 R1과 96초 Review·Clean, 배포본을 포함한 보호 목록 1,724개 해시를 대조했다. 촬영 PC에서 `python Tools/Marketing/Render-OpeningHook.py preview --r2`로 조립본을 확인하고 `final --r2`로 별도 파일을 출력한다. 영상·비교판·스템·촬영 증거는 로컬 Git 무시 경로에 보존한다. [공유 편집 바인딩](../../Tools/Marketing/OpeningHook-R2-EditBinding.json) · [최종 검증 JSON](../../Marketing/Output/OpeningHook/OpeningHook-R2-Validation.json)
