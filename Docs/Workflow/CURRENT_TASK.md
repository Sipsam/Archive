# Twin Edge 공식 게임플레이 트레일러 사전 제작

**V3-TRAILER-01** | **Standard** | **Checkpoint** `READY_TO_COMMIT` | **Intake base** `f7b2df815fcd6184b938816f10ffaef07f405a51`

- 완료 범위는 [연출 브리프](../Marketing/TrailerCreativeBrief.md), [41개 쇼트](../Marketing/TrailerStoryboard.md), [촬영·자동 편집](../Marketing/TrailerCapturePlan.md), [권리](../Marketing/TrailerRights.md), [Manifest](../../Tools/Marketing/TrailerManifest.json) 및 독립 후속 [로드맵](ROADMAP.md)이다. 1.0.0 Windows 배포 입력의 생산 소스는 `9f7629df3533e3719c0f23968669eb922c05bba3`다.
- L0 PASS. JSON 파싱, 12개 시퀀스·41개 쇼트·3,300f 연속성, 원본/속도/타임코드·큐·경로와 저장 마커, 집중 Relay 진입점, FFmpeg 음원 길이, 두 ZIP 고지 해시와 기존 배포·스크린샷 545파일의 작업 전후 바이트 보존을 확인했다. M03은 15.36초 원본의 반복 계약으로 보정했다. 증거 `Docs/Development/Trailer/V1/verification.json`과 작업 전 SHA-256 표는 Git 무시 상태다.
- 생산 소스, Packages, ProjectSettings, 배포본은 변경 없이 유지한다. Unity·Relay 재실행, 빌드, 공식 스크린샷, 실촬영·편집 렌더 및 외부 공개는 이번 범위에서 실행하지 않았다. 기존 미추적 PDF와 로그는 그대로 보존한다.
- 이 작업의 커밋이 실제 원격 main에 일치하면 V3-TRAILER-01을 완료로 해석한다. 다음 사용자 승인 작업은 V3-TRAILER-02다. 기준은 동일 저장 입력, R01/R02의 카메라 경로·캐릭터 애니메이션 및 짧은 D3D11 RT/readback·색·메모리 검증이다. 라이브 녹화, 편집·공개 Resolve는 각 후속 작업에서 처리한다.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
