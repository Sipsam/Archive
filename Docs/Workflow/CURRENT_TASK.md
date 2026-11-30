# V3 active corridor teardown

**V3-TRAP-LIFECYCLE-01** | **Checkpoint** `IN_PROGRESS` | **Intake base** `faad4e9eeca6adfac66ea8367d03e0f13440c3ef`

V3-PERF-WORLD-01 closes as an investigation without a production optimization. The third shared High/Low repeats and exact occluded submissions remain deferred. The representative Client direct-quit exception is tracked here independently. The original stack and build evidence are retained in ignored `Docs/Development/WorldRendering/V1/probe-stations/`.

Complex. Diagnose the active-session quit, preserve trap simulation and replica behavior, and validate the production fix in focused Windows Players before a separate commit. V3-PERF-SSAO-01 follows as a limited screening task. Playtest 04, its ZIP, the retained Developer Player and the untracked team PDF remain outside the change scope.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
