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

원본의 v0.1.0(자산 8개)과 v0.2.0(9개)은 Draft입니다. 두 버전의 Windows CPU 실행 패키지, wheel, 매뉴얼, 벤치마크, 요구사항 인수표 등은 별도 재배포 권한이 확인되지 않아 Archive에는 자산명·크기·SHA-256만 보관했습니다. 원본을 삭제하면 이 Draft 파일은 Archive에서 받을 수 없습니다. 태그의 소스와 설치 문서는 복원할 수 있습니다.

P0 모델 ZIP(1,883,503,273바이트)은 `redistribution_verified=false`로 기록되어 Archive에 복제하지 않았습니다. 원본 설치 프로그램은 [원본 GitHub Release](https://github.com/Sipsam/2026_ICT_Model/releases/tag/portable-model-bundle-v1.0.0) 및 별도 Google Drive 사본에 의존합니다. 원본 저장소 삭제 후 GitHub 다운로드는 사용할 수 없으며 Drive 사본의 가용성도 Archive에서 보장할 수 없습니다.

권한 있는 로컬 사본이 있으면 SHA-256이 `7bd09665bafe0bf4b274f9c56f1b6ff6ceca25724516ae77b9a7e32b3cc1752d`인지 확인하고 `setup.bat -LocalArchive <ZIP경로>`로 지정합니다. 모델 없이도 소스와 연구 결과를 열람할 수 있습니다. CPU 추론에는 모델과 실행 의존성이 별도로 필요합니다. [설치 안내](../../../2026_ICT_Model/docs/step17/installation.md) · [이용 조건](../../../2026_ICT_Model/docs/licenses.md)

원본 문서의 GitHub 절대 링크 중 코드·문서 링크는 위에서 복원한 저장소의 해당 커밋과 경로에서 열 수 있습니다. Vultr 배포 브랜치는 종료된 서비스의 구성 기록입니다.
