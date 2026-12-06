# Twin Edge V3-TRAILER-CINEMATIC-02-R3

**Complex | USER-CREATIVE-APPROVAL / AWAITING_APPROVAL | Base** 32448bfee18ebd338393c4398e8b6959d6e2f851 (live main verified).

- Explore completed. R2 stage, rig probe, six stills and 3,462 protected hashes checked. Evidence in Docs/Development/Trailer/V8. Preserve untracked design PDF and replay log.
- Implementation completed. Reopened the separate motion stage and measured all 240 poses. Corrected early hand penetration, performer-local lean axes and nine frames of right forearm/core overlap. Final geometry check found zero core overlaps and sub-millimetre hand contact on f190.
- Validation completed. G02 camera clearance revised after the moving preview. Rig matrices, remaining cameras and lights matched. Both final videos decoded, matched plates aligned, pickup Foley offset was zero and all 3,462 preservation hashes matched. [Local media, performance and evidence](../Marketing/CinematicMotionPrototype.md).
- READY_TO_COMMIT. Stage the five marketing scripts, motion receipt and shared records. Verify the live main hash after normal push. Keep R3 media and V8 evidence local.
- AWAITING_APPROVAL. User watches and listens to the motion review. Full production, full Cycles animation and external publication require separate authorization. Official game screenshots remain the existing preserved set.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
