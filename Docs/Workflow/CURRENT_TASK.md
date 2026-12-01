# Twin Edge 1.0.0 최종 Windows 배포

**V3-RELEASE** | **Standard** | **Checkpoint** `READY_TO_COMMIT` | **Build source** `9f7629df3533e3719c0f23968669eb922c05bba3`

- 일반과 Developer Windows Player 및 두 ZIP을 승인 생산 소스에서 순차 제작했다. 각 SHA-256과 검증은 [최종 배포](../Playtest/FinalRelease.md)에 있다.
- 두 에디션의 네 Relay 조합과 권한, 그래픽·카메라·오디오, 압축 해제 전체 파일 비교와 무인자 부팅을 통과했다. 후보 14의 통합 전체 경기 결과를 같은 생산 입력과 바이너리 근거로 인계했다.
- 이전 Playtest 04 R1과 이전 Developer Player·ZIP, 임시 후보·압축 해제본 및 원시 출력을 정리했다. 패키지와 증거는 각각 Git이 무시하는 `Builds/`와 `Docs/Development/FinalRelease/V1/`에 보존했다. 외부 공개 및 별도 PC 사람 검증은 보류다.
- 최종 조치는 배포 문서만 커밋·푸시하고 실제 원격 main을 전체 해시로 확인하는 것이다. 이 체크포인트를 담은 배포 문서 커밋이 실제 원격 main에 있으면 [로드맵](ROADMAP.md)의 완료 상태로 해석한다. 배포 Player의 소스는 위 통합 커밋이다.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
