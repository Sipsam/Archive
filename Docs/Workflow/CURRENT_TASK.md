# V3 graphics quality and low-end performance

**V3-GRAPHICS-01** | **Checkpoint** `READY_TO_COMMIT` | **Base** `d3fc492529c54313826adcb23f571fcdf654ad65`

Complex. Rendering, Performance, UI and Gameplay. The preceding Developer Player and F4 publication are closed in the ignored ClientFrameTime receipt.

| Scope | Worker | State |
| --- | --- | --- |
| PC quality, URP, presentation and hazard contracts | Explore | COMPLETED |
| Common graphics UI, process-local settings and pipeline | Implement | COMPLETED |
| Windows D3D11 Normal and Development checks | Validate / Review | COMPLETED |
| Commit, verify push, update Developer Player and publish affected runtime images | Finalize | IN_PROGRESS |

[Validation Summary](../Playtest/ValidationSummary.md#v3-graphics-01) records the three matched preset runs, fixed-camera visual checks, normal Player smoke, saved settings and re-entry/rematch. Same-hardware results cover the fixed foothill view. Presets use 67/85/100% and the approved PC assets for High. Playtest 04 and its ZIP matched the baseline. The untracked team PDF remains outside scope. Whole-world, full-match, full E2E and separate-PC coverage remain deferred.

The reviewed Developer build and runtime input hashes are in the ignored GraphicsSettings V1 evidence. The build uses the Windows Development Player and Unity scripts-only rebuild against the saved world. Verify the staged scope and live main, commit and push. From the verified source, publish the graphics tab and selected comparison images, then retain the verified Developer Player and retire disposable review artifacts. Record the full commit and verified hashes in the ignored finalization receipt.
## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
