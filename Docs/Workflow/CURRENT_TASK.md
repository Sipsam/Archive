# Current task

**V3-PLAYTEST-04** · Fourth human playtest distribution

**Checkpoint** `READY_TO_COMMIT` · **Build base** `16000ed560e0ec5da21f507f8f828771075acb79`

Standard · Workflow, Build and Validation. HEAD, origin/main and live main match the approved base. The diff from gameplay source `194d6332fdf7782a9d9636f80a50f87b9616c42e` contains only workflow and validation documentation. The pre-existing untracked design PDF and ignored team transfer packages are retained.

The existing Library produced the ordinary Windows x64 Player. Same-PC D3D11 UI and Relay smoke, developer entry point checks and ZIP member, CRC and file hash checks passed. The package is for the team-internal fourth human playtest. [Validation Summary](../Playtest/ValidationSummary.md#v3-playtest-04--4차-사람-플레이테스트-준비) records the archive identity, smoke and verification limits. [Fourth Human Playtest](../Playtest/FourthHumanPlaytest.md) holds tester instructions and feedback.

Finalize the four playtest and workflow documents, verify and push the documentation commit, and compare it with live main. The build source stays at the hash above. The ignored `Builds/` retains the verified Player and ZIP. Temporary evidence used ignored `Docs/Development/FourthHumanPlaytest/V1/` and is retired after recording results. Official capture is skipped. Actual second, third and fourth human feedback, full integration and release remain deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
