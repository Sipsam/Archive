# V3 client frame-time investigation

**V3-PERF-CLIENT-01** · **Checkpoint** `READY_TO_COMMIT` · **Base** `c0001b519a9f9b980fd00b189185d93d43831f9e`

Complex · Performance, Rendering, Network, Gameplay, UI. The same session ran Explore, Diagnose, Implement, Validate, Review and Finalize. The pre-existing untracked design PDF is outside scope.

| Scope | Worker | State |
| --- | --- | --- |
| PERFCLIENT-A · Source and runtime configuration | Explore → Diagnose | COMPLETED |
| PERFCLIENT-B · GPU competition, focus and role matrix | Diagnose → Validate | COMPLETED |
| PERFCLIENT-C/D · Rendering, CPU, network and pacing attribution | Diagnose | COMPLETED |
| PERFCLIENT-E/F · Development overlay and scoped verification | Implement → Validate | COMPLETED |
| PERFCLIENT-G · Edition scope and Playtest 04 integrity | Validate → Review | COMPLETED |
| PERFCLIENT-H · Commit, push and F4 publication | Finalize | IN_PROGRESS |

[Validation Summary](../Playtest/ValidationSummary.md#v3-perf-client-01) records the three controlled D3D11 Relay repetitions, reverse launch order, visibility and rendering isolation, resolution costs, and matched overlay comparison. GPU scheduling and Present wait reproduced the same-PC asymmetry in either peer. The Development-only F4 update expands the graph range and reduces temporary metric strings. The focused Development Relay run passed in `overlay-review`. The normal Playtest 04 and its approved ZIP passed full contents verification. Separate-PC and full integration evidence remain pending.

Ignored working evidence is in `Docs/Development/ClientFrameTime/V1/`. The diagnostic fixture was removed from Unity source. The next actions are verifying live main, committing the reviewed scope, verifying push, then building and checking the retained Developer Player from the resulting source commit. Publish only the affected official F4 view, then retire disposable evidence and the replaced local Developer Player. The finalization receipt records the pushed hash and screenshot and build identities. Whole-world, full-match and full E2E Relay remain deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
