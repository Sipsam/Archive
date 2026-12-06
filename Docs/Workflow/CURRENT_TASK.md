# Twin Edge V3-TRAILER-CINEMATIC-02-R1

**Complex** | **USER-LOOK-APPROVAL / AWAITING_APPROVAL** | **Base** `2d6ba1ad2c56ccd27b10327b8b2af46701367b10`

| Work | State | Evidence and next action |
| --- | --- | --- |
| Explore, implement and calibrate | COMPLETED | Saved terrain lip, rendered boot silhouette, both altar meshes and the tile 25 blade. Lighting and material overrides run only in the batch capture session. |
| Scoped validation | COMPLETED | Two matching 12-plate runs and four decoded boards. Checked shadow, SSAO, local light, post and HDR separately. 1,645 protected hashes and 1,794 tracked production input hashes matched. [Look record](../Marketing/CinematicLookDevelopment.md). Raw evidence in `Docs/Development/Trailer/V6/final/`. |
| Git integration | READY_TO_COMMIT | Verify exact staged source and shared docs, push and compare full live main hash. Existing untracked PDF and replay log belong to the user. Media, boards and raw evidence stay Git ignored. |
| USER-LOOK-APPROVAL | AWAITING_APPROVAL | User chooses A, B or C from the actual stills. The later 5-10 second motion test requires that selection. Official screenshot and external publication skipped to preserve existing sets and internal-only review. |

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
