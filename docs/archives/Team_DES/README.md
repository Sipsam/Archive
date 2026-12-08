# Team_DES — 양날의 검 (Twin Edge)

원본 `Sipsam/Team_DES`의 기본 브랜치, 전체 개발 이력 및 Windows 1.0.0 배포 파일을 Archive에서 열람하고 복원할 수 있습니다.

- [Archive의 프로젝트 코드](../../../Team_DES/)
- [기본 브랜치 보존본](https://github.com/Sipsam/Archive/tree/Team_DES%2Fmain/Team_DES/) · [솔로·리플레이 브랜치](https://github.com/Sipsam/Archive/tree/Team_DES%2Ffeat%2Fsolo-replay/Team_DES/)
- [prototype 태그](https://github.com/Sipsam/Archive/tree/Team_DES%2Fprototype) · [v1.0.0 태그](https://github.com/Sipsam/Archive/tree/Team_DES%2Fv1.0.0)
- [Archive의 Twin Edge v1.0.0 릴리스](https://github.com/Sipsam/Archive/releases/tag/Team_DES%2Fv1.0.0)

네임스페이스 태그가 가리키는 커밋에는 독립 Team_DES 파일 트리가 루트에 있습니다. 원본의 URL과 GitHub 게시 정보는 [저장소 메타데이터](metadata.json), [원본 참조](refs.json), [릴리스 기록](releases.json)에 남아 있습니다. 원본 프로젝트 문서의 예전 GitHub 경로는 보존된 이력의 일부입니다. 새로 코드를 받거나 배포 파일을 복원할 때에는 위의 Archive 링크를 사용하세요. 원본이 삭제되면 관리 도구의 증분 업데이트에서 `SOURCE_UNAVAILABLE`이 표시됩니다.

## 배포 파일

- [Windows x64 일반판](https://github.com/Sipsam/Archive/releases/download/Team_DES%2Fv1.0.0/TwinEdge-v1.0.0-Windows-x64.zip)
- [Windows x64 Developer 판](https://github.com/Sipsam/Archive/releases/download/Team_DES%2Fv1.0.0/TwinEdge-v1.0.0-Developer-Windows-x64.zip)
- [독립 Git 번들](https://github.com/Sipsam/Archive/releases/download/Team_DES%2Fv1.0.0/Team_DES.bundle) · [SHA-256 체크섬](https://github.com/Sipsam/Archive/releases/download/Team_DES%2Fv1.0.0/SHA256SUMS.txt)

## Windows 빌드 실행

릴리스에서 일반판 또는 Developer ZIP을 받아 [SHA-256 목록](SHA256SUMS.txt)과 비교합니다. ZIP 전체를 쓰기 가능한 폴더에 풀고 `V3Gameplay.exe`를 실행합니다. 개발판의 F3 개발 메뉴와 F4 성능 오버레이, 참가자 권한 및 조작은 [보존된 배포 문서](../../../Team_DES/Docs/Playtest/FinalRelease.md)에 정리되어 있습니다. 음원·폰트·Unity 패키지 등 라이선스와 제3자 고지는 배포 ZIP 안의 원본 고지 파일에서 확인할 수 있습니다.

## 독립 저장소 복원

같은 Archive 릴리스에서 `Team_DES.bundle`과 `SHA256SUMS.txt`를 받아 동일 폴더에 둡니다. SHA-256을 검증한 뒤 새 디렉터리로 복원합니다.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Team_DES.bundle
Get-Content -LiteralPath .\SHA256SUMS.txt
git clone --mirror .\Team_DES.bundle .\Team_DES.git
git -C .\Team_DES.git bundle verify ..\Team_DES.bundle
git -C .\Team_DES.git fsck --full
git -C .\Team_DES.git show-ref --heads --tags
git clone .\Team_DES.git .\Team_DES-work
```

복원 미러에는 원래 이름의 모든 브랜치와 태그가 들어 있습니다. 원본 기본 브랜치는 `main`입니다. [원본 참조 기록](refs.json)의 HEAD와 트리 SHA를 대조할 수 있습니다. 프로젝트 전체 이력에서 Git LFS 포인터는 발견되지 않았습니다.

## Unity 및 외부 서비스

Unity Hub에서 Unity **6000.3.27f1**과 Windows Player 빌드 지원을 설치합니다. `Team_DES-work` 또는 Archive 작업 트리의 `Team_DES/`를 Unity에 등록한 뒤 `Assets/Game/Gameplay/Scenes/V3Gameplay.unity`를 엽니다. `Packages/manifest.json`과 `Packages/packages-lock.json`에 URP, Input System, Netcode for GameObjects, Unity Transport, Authentication 및 Multiplayer Services 패키지 버전이 보존돼 있습니다. 패키지 복원에는 Unity 패키지 레지스트리 접근이 필요할 수 있습니다.

온라인 플레이는 연결된 Unity Cloud 프로젝트와 팀 환경의 Unity Authentication, Unity Relay, 인터넷 연결에 의존합니다. GitHub 저장소를 복원해도 Unity Cloud 설정과 서비스가 함께 복원되지는 않습니다. 아카이빙 과정에서 Unity 서비스를 변경하거나 Unity를 빌드·실행하지 않았습니다.
