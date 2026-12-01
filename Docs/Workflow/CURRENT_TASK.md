# V3 최종 통합

**V3-INTEGRATION** | **Complex** | **Checkpoint** `READY_TO_COMMIT` | **Base** `61148b5feae308b5db8a63aed201e265993365a9`

| Scope | State | Evidence |
| --- | --- | --- |
| Explore and Plan · Workflow | COMPLETED | 로컬과 실제 원격 main 일치. 선행 커밋 788a8ff, 61cc87e, 61148b5 확인. 사용자 추가 버그 및 피드백 없음. |
| Implement · Gameplay replay | COMPLETED | Full1/Full2의 성채와 지하 선택, 실제 키패드, 회랑·하수도 선택, 계측 및 하드웨어 설정을 Development Driver에 연결. |
| Validate · Level, Rendering | COMPLETED | 두 저장 씬·재질·회랑·하수도, 정상 계획, 동쪽 공터, 실제 협곡 하행과 상행, 다리 발판·붕괴 및 대표 연결 통과. 양방향 협곡 전용 12조합과 실제 Player 근거를 보존했다. |
| Validate · Gameplay, Network, UI | COMPLETED | 후보 14 두 전체 경기 0/0 및 양쪽 승자·정지 시간 일치. 같은 소스의 네 Relay 조합, 일반 설정·결과·재경기와 활성 회랑 직접 종료 통과. |
| Review and Finalize · Workflow | IN_PROGRESS | 필수 게이트, 후보 소스 일치 및 변경 범위를 확인했다. 다음 작업은 정확한 경로만 커밋하고 실제 원격 main과 비교하는 것이다. 공식 캡처 게이트는 건너뜀이다. |

변경 경로는 막대 해제와 체크포인트 동기화, Development 재생 및 그래픽 설정, Relay 실행 도구 및 작업 문서다. 증거는 Git 무시 경로 `Docs/Development/FinalIntegration/V1/`에 보존한다. 기존 일반 및 Developer 배포본, 원래 미추적 디자인 PDF 및 replay 로그는 유지한다. [실행·실패 기록](../Playtest/FinalIntegration.md)

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
