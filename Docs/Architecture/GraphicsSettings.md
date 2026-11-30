# 그래픽 품질 설정

일반 Windows Player와 Developer Player의 공통 설정에서 **그래픽** 탭을 연다. 새 설치와 그래픽 저장 키가 없는 기존 설치는 승인된 PC 품질을 사용한다. 설정 기본값 복원은 이 품질과 무제한 FPS, VSync 꺼짐, FPS 표시 꺼짐으로 되돌린다.

| 설정 | 낮음 | 중간 | 높음 |
| --- | ---: | ---: | ---: |
| 3D 렌더링 해상도 | 67% | 85% | 100% |
| 주광원 그림자 아틀라스 | 512 | 1024 | 2048 |
| 그림자 거리 | 25m | 35m | 50m |
| 주광원 캐스케이드 | 1 | 2 | 4 |
| SSAO | 꺼짐 | 켜짐 | 켜짐 |
| 추가 광원과 그림자 | 기존 | 기존 | 기존 |

품질 버튼은 낮음, 중간, 높음을 순환한다. 렌더링 해상도, 그림자 품질·거리, SSAO를 개별 변경하면 사용자 지정이 된다. 사용자 지정에서 품질 버튼을 누르면 낮음 프리셋부터 다시 순환한다. 프리셋은 최대 FPS, VSync, FPS 표시 값을 보존한다. 그림자 품질은 주광원 아틀라스와 캐스케이드를 함께 선택하고 그림자 거리는 25–50m에서 1m씩 조절한다. URP 17.3의 100% 근처 스케일 스냅을 반영해 렌더링 해상도는 50~95%와 100%를 제공한다.

VSync가 켜져 있으면 PC 출력은 디스플레이 주사율을 따르고 FPS 제한 선택은 잠긴다. 끄면 보관한 30, 60, 120 또는 무제한 제한을 적용한다. 무제한은 Windows Player의 기존 `Application.targetFrameRate = -1`이다. FPS 배지는 화면 하단 중앙에 배치하고 0.25초 동안의 비스케일 프레임 간격으로 계산한다. Developer F4는 별도로 화면 좌상단에 배치된다. FPS 배지의 그래픽은 레이캐스트를 받지 않는다.

## Windows D3D11 적용

Unity 6000.3.27f1과 URP 17.3.0을 사용한다. Standalone 기본 QualitySettings의 PC 항목은 `PC_RPAsset`을 선택하고 VSync가 0이다. `PC_Renderer`는 Forward+와 SSAO 하나를 사용한다. SSAO의 원본 값은 Downsample 꺼짐, Intensity 0.4, Direct Lighting Strength 0.25, Radius 0.3이다. 추가 광원 그림자의 2048 아틀라스와 256/512/1024 해상도 단계 및 기존 개별 광원은 그대로 사용한다. Development 빌드 옵션은 개발 운전자와 F3/F4를 포함하며 기본 URP 설정은 두 에디션에서 공유한다. 일부 개발 운전자는 자체 측정 또는 리플레이를 위해 FPS 상한을 사용한다.

높음과 동등한 값은 원본 PC 파이프라인을 사용한다. 다른 값은 `Object.Instantiate`로 만든 프로세스 전용 URP 복제본에 `renderScale`, `mainLightShadowmapResolution`, `shadowDistance`, `shadowCascadeCount`를 적용하고 `QualitySettings.renderPipeline`에 지정한다. SSAO 끄기는 `Assets/Settings/Resources/PC_RPAsset_NoSSAO.asset`과 그 렌더러를 사용한다. URP 렌더러 데이터 목록은 읽기 전용이며 렌더러의 SSAO 상태를 바꾸면 공유 원본에도 적용되므로 기능이 빠진 별도 렌더러를 사용한다. 원본 PC 파이프라인이나 렌더러 저작 값을 변경할 때 두 설정을 대조한다. SSAO 내부 샘플·다운샘플 설정과 추가 광원 그림자 토글은 사용 가능한 런타임 API의 범위 밖이므로 노출하지 않는다.

URP 내부 렌더링 크기는 출력 창 크기와 독립적이다. 기존 화면 모드 확인 모달, 화면 공간 Overlay Canvas, HUD, 투영 이름표와 지도 마커는 출력 해상도를 사용한다. 월드 공간 효과는 월드와 함께 렌더링된다. 대기실과 결과의 RenderTexture 크기는 기존 값이다. URP는 이 카메라에도 내부 스케일을 적용할 수 있다. 전체 지도의 월드 배경은 기존 출력 크기의 캐시에 현재 월드 색상을 복사하고 지도 종료 시 카메라 마스크와 클리어 설정을 복원한다.

## 로컬 수명과 게임플레이

`LocalGraphicsSettings`는 시작 시 기존 PlayerPrefs 저장 구조의 `TwinEdge.GraphicsSettings` 스냅샷을 한 번 읽는다. 키가 없거나 버전이 다른 스냅샷은 기본값을 사용한다. 슬라이더 입력은 즉시 적용하고 입력이 잠잠해지면 저장한다. 설정을 닫거나 애플리케이션이 종료될 때 보류된 저장을 마친다. 사용자 지정 값, FPS 제한, VSync, 배지 상태는 재실행과 씬 전환을 거쳐 복원된다. 동일 Windows 계정의 Player는 같은 저장 위치를 공유한다. 실행 중 값은 프로세스별 메모리를 사용하며 같은 계정의 다음 실행은 마지막 저장을 읽는다.

품질 설정은 카메라, 시점, FOV, 조작, 사운드, 선택적 연출 효과와 별개다. NGO, 물리, 콜라이더, 함정 스케줄 및 피해, 오브젝트 표시 규칙을 변경하지 않는다. 회랑 낙하 경고 바닥 그림자는 조명 그림자에 의존하지 않는 `Impact shadow` 메시다. 위험 전조와 활성 메시, 착지 링과 경로 표시는 기존 게임플레이 수명과 재질을 사용한다. [검증 결과와 적용 범위](../Playtest/ValidationSummary.md#v3-graphics-01)

V3-PERF-WORLD-01 isolated the graphics submission difference at the 1080p foothill. Changing High render scale to 67% preserved Draw Calls and Triangles. Switching only High SSAO off reproduced the Low submission counts. [Measurements and limits](../Playtest/ValidationSummary.md#v3-perf-world-01)

## V3-PERF-SSAO-01

URP 17.3.0 keeps SSAO controls in serialized renderer feature settings. The approved PC renderer uses Blue Noise, full-resolution Depth Normals, eight AO samples, high-quality blur, intensity 0.4 and radius 0.3. The NoSSAO renderer has no SSAO feature. Downsampling halves each AO target dimension. Depth uses camera depth and Low, Medium or High normal reconstruction. The AO sample settings are Low four, Medium eight and High twelve.

Temporary derived renderer and pipeline assets tested these inputs in separate Development runs. The original renderer and approved production presets remain unchanged. Downsampling is the candidate for an optional custom AO quality setting. The captured images differ locally, so a default change requires explicit review of the visual and performance evidence. [Measurements and paired images](../Playtest/ValidationSummary.md#v3-perf-ssao-01)
