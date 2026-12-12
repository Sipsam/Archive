# 2026_ICT_Model — AI 기반 PCB 외관검사 및 품질관리 지원 시스템

[Archive 프로젝트 코드](../../../2026_ICT_Model/) · [모델 선정 근거와 평가 비교](../../../2026_ICT_Model/docs/models.md) · [원본 브랜치·태그 객체](refs.json) · [Release 및 자산 기록](releases.json)

## 소스와 이력 복원

Archive의 `2026_ICT_Model/`에는 원본 기본 브랜치의 파일이 있습니다. 독립 프로젝트 구조로 작업하려면 새 폴더에서 다음 명령을 실행합니다. Archive에서 네임스페이스 참조를 받은 뒤 원본 커밋과 태그 객체에 원래 이름을 붙입니다. 태그의 주석과 작성자 정보도 함께 복원됩니다.

```powershell
git init ICT-restored
cd ICT-restored
git remote add archive https://github.com/Sipsam/Archive.git
git fetch --no-tags archive 'refs/heads/2026_ICT_Model/*:refs/remotes/archive/2026_ICT_Model/*' 'refs/tags/2026_ICT_Model/*:refs/tags/*'
git branch deploy/vultr-linux-mvp 07b7c74754bf078aca9e7fd85c3958b9dbaa2f65
git branch release/v0.2.0-acceptance 07b7c74754bf078aca9e7fd85c3958b9dbaa2f65
git branch refactor/image-only-v2 24d8b88a13b56c42a643e5c2a450f2aa56701e87
git switch --detach 9270e2f68c7b19804f9d021b21f7f7235e546d3b
git switch -c main 9270e2f68c7b19804f9d021b21f7f7235e546d3b
git fsck --full
```

## Windows CPU 패키지와 모델

Archive 정식 Release에서 Windows CPU ZIP, wheel, 사용자 매뉴얼, 벤치마크, 요구사항 인수표와 체크섬을 받을 수 있습니다. 원본 Draft의 파일을 그대로 게시했으며 파일별 크기와 SHA-256을 확인했습니다.

- [v0.1.0 Windows CPU Release](https://github.com/Sipsam/Archive/releases/tag/2026_ICT_Model/v0.1.0) · 8개 자산 · 2,838,038바이트
- [v0.2.0 Windows CPU Release](https://github.com/Sipsam/Archive/releases/tag/2026_ICT_Model/v0.2.0) · 9개 자산 · 3,299,454바이트

Windows x64에 Python 3.11.9(Launcher 포함)를 설치하고 ZIP을 새 폴더에 풉니다. 소스로 설치할 때는 위에서 복원한 프로젝트 루트를 사용합니다. 원본 설치 문서의 clone 명령은 원본 저장소를 가리킵니다. 아래 모델 준비 절차에 따라 `setup.bat`를 실행한 뒤 `start.bat`로 시작합니다. v0.2.0은 설치 프로그램이 안내하는 초기 관리자 설정을 먼저 완료하세요.

P0 모델 ZIP(1,883,503,273바이트)은 `redistribution_verified=false`로 기록되어 Archive에는 메타데이터만 담은 Draft를 만들었습니다(첨부 0개). Draft는 Draft는 공개 다운로드를 제공하지 않습니다. 원본 설치 프로그램은 [원본 GitHub Release](https://github.com/Sipsam/2026_ICT_Model/releases/tag/portable-model-bundle-v1.0.0) 및 별도 Google Drive 사본에 의존합니다. 원본 저장소 삭제 후 GitHub 다운로드는 사용할 수 없으며 Drive 사본의 가용성도 Archive에서 보장할 수 없습니다.

RF-DETR Large는 Apache-2.0, Wide ResNet 초기 가중치는 BSD-3-Clause입니다. ConvNeXt V2-Tiny 초기 가중치에는 CC BY-NC 4.0이 적용되어 별도 허가 없이는 비상업적 용도로만 사용할 수 있습니다. AI Hub는 출처를 표시한 학습 모델의 배포를 허용하고 원본·단순 가공 데이터의 공유를 제한합니다. P0의 PatchCore는 AI Hub **SMT 공정 개선 멀티모달 데이터** 개별 이미지에서 선별한 패치 특징 벡터를 메모리 뱅크에 보존합니다. 이 뱅크를 포함한 ZIP의 공개 재배포가 해당 이용 조건을 충족한다는 확인 자료가 없어 게시를 보류했습니다. [AI Hub 데이터 71900](https://aihub.or.kr/aihubdata/data/view.do?dataSetSn=71900) · [AI Hub 이용 FAQ](https://aihub.or.kr/aihubnews/faq/list.do) · [RF-DETR 이용 조건](https://rfdetr.roboflow.com/latest/faq/) · [ConvNeXt V2 모델 카드](https://huggingface.co/timm/convnextv2_tiny.fcmae_ft_in1k) · [Wide ResNet 모델 카드](https://huggingface.co/timm/wide_resnet50_2.tv2_in1k)

권한 있는 로컬 사본이 있으면 SHA-256이 `7bd09665bafe0bf4b274f9c56f1b6ff6ceca25724516ae77b9a7e32b3cc1752d`인지 확인하고 `setup.bat -LocalArchive <ZIP경로>`로 지정합니다. 모델 없이도 소스와 연구 결과를 열람할 수 있습니다. CPU 추론에는 모델과 실행 의존성이 별도로 필요합니다. [설치 안내](../../../2026_ICT_Model/docs/step17/installation.md) · [이용 조건](../../../2026_ICT_Model/docs/licenses.md)

원본 문서의 GitHub 절대 링크 중 코드·문서 링크는 위에서 복원한 저장소의 해당 커밋과 경로에서 열 수 있습니다. Vultr 배포 브랜치는 종료된 서비스의 구성 기록입니다.
