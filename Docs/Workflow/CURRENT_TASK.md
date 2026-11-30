# V3 SSAO candidate screening

**V3-PERF-SSAO-01** | **Checkpoint** `VALIDATING`

V3-PERF-WORLD-01 closed as an investigation without a production optimization. V3-TRAP-LIFECYCLE-01 passed the direct quit, pool ownership, rejoin and focused gameplay checks. Its separate ordinary Player verified D3D11 front-end launch and close. The clean Developer replacement remains pending until the SSAO experiments finish.

The screening Player uses temporary derived Renderer and Pipeline assets. The production High, Medium and Low settings are preserved. At 1920x1080 with the companion camera isolated, screen downsampling, Depth source with supported reconstruction qualities, and reduced AO samples. Require matching foreground and SRP callbacks. Repeat promising candidates for at least 30 seconds three times and review paired images. Changes to the approved graphics contract require user review.

Ignored receipts are under `Docs/Development/CorridorLifecycle/V1/` and `Docs/Development/SsaoScreening/V1/`. Playtest 04, its ZIP, and the retained Developer Player remain protected. Whole-world, full-match and full E2E Relay stay deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
