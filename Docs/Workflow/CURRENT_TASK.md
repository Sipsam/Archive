# Current task

**V3-WORKSPACE-CLEANUP** · Local artifact cleanup before Playtest 04

**Checkpoint** `READY_TO_COMMIT` · **Base** `194d6332fdf7782a9d9636f80a50f87b9616c42e`

Standard · Workflow, Storage and Build. Cleanup and scoped validation are complete. This checkpoint closes when its documentation commit is verified on live main. Playtest 04 can use that verified documentation commit as its source baseline. Its game and build inputs match the base.

Removed the earlier Builds, 522 official PNGs, raw development evidence and 19 temporary worktrees (11 in the project and 8 external). Removed old Logs and obj. Rider regenerated two current obj files. Retained the project's Library, Rider and Unity settings, tracked sources and assets, team transfer packages and the pre-existing untracked design PDF. The historical TRAP-FOLLOWUP publication was verified against its live source and all 15 PNG hashes before cleanup.

Git integrity, tracked path, scene GUID and package lock checks passed. Windows Unity 6000.3.27f1 D3D11 compiled the retained project and passed both saved-scene harnesses. The shared [validation result](../Playtest/ValidationSummary.md#v3-workspace-cleanup) identifies the commands and coverage. Temporary logs were removed. Nonvisual work, so official capture is skipped. The Playtest 04 build, human playtest, full world, full match, full E2E Relay and release remain deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
