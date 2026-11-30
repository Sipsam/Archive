# V3 configurable SSAO quality

**V3-GRAPHICS-02** | **Checkpoint** `READY_TO_COMMIT` | **Base** `77a4fec4615bd37ca32148aec23c46c56c35b723`

Local HEAD and live remote main matched at intake. The base includes the V3-TRAP-LIFECYCLE-01 production fix `03d1dd0`. The user approved the opt-in Downsample option from V3-PERF-SSAO-01.

The index covers settings migration, the Korean three-state control, the Downsample renderer and pipeline, focused Player checks and shared contracts. The original URP assets, scenes and lifecycle production code are outside the diff. Prior evidence is under ignored `Docs/Development/SsaoScreening/V1/`. Build and run evidence for this task is under ignored `Docs/Development/GraphicsSsao/V1/`.

Both Windows x64 builds passed. The ordinary D3D11 options, both v1 migrations, restart, reset and developer boundary passed. D3D11 settings Relay, rematch, paired visual review and isolated 1080p GPU spot check passed with peer exit codes 0/0. The first timing harness lost native foreground control and the overlapping visual run failed its countdown input guard. Both were replaced by passing serial runs. [Shared results](../Playtest/ValidationSummary.md#v3-graphics-02)

Verify live main and the staged diff, commit and push. After verification, promote the validated Developer Player, then publish the scoped runtime views from the verified source and record `publication.txt` and `finalization.txt` in the task evidence. Reconcile this committed checkpoint with Git and those receipts. Preserve Playtest 04, its ZIP and the pre-existing untracked PDF and replay log. Whole-world, full-match and full E2E Relay stay deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
