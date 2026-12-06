# Twin Edge V3-TRAILER-CINEMATIC-02-R2

**Complex | USER-LOOK-APPROVAL / AWAITING_APPROVAL | Base** 500da4d58baa7c39b27875dfbb90d7804a3121a1

- COMPLETED. Three Unity previews, D02 Unity D3D11 and matched EEVEE/Cycles stills, independent Cycles beauty, production clip and pose checks. Six decoded 1080p deliveries. [Comparison and measured costs](../Marketing/CinematicEngineComparison.md).
- COMPLETED. Protected 1,645 existing files, 1,794 production inputs and 16 R1 plates/boards. Logs and hash receipts in Docs/Development/Trailer/V7. Media and Blender workspace ignored.
- READY_TO_COMMIT. Stage marketing-only Editor code, Blender tools/manifest and shared records. Verify live main and push. Preserve the untracked design PDF and replay log.
- AWAITING_APPROVAL. User chooses style and renderer from the local images before any motion test. Full production, official screenshots and external release deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
