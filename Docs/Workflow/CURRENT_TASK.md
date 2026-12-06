# Twin Edge V3-TRAILER-CINEMATIC-04-R1

**Standard | READY_TO_COMMIT | Base** ad7a4ebcbaeaf41d4a8fe6a4e312f6b0a2c3b7a2. Prior CINEMATIC-04 verified on remote main.

- Six-second private hook assembled from TE-launch, native P03 landing and TE-turn. Both 96-second hashes match. Output, contact sheet, edit binding and validation receipt are under ignored Marketing/Output/OpeningHook. Assembly and scoped QC remain in ignored Marketing/Working/OpeningHook. [Edit and measured results](../Marketing/CinematicOpeningHook.md)
- Source bindings, 180 presentation timestamps, 288000 decoded stereo sample frames, peak, event sync and protection hashes checked. Stage the renderer, edit binding and shared records. Verify normal push. User design PDF and replay log remain untracked.
- Private review only. Await user playback, listening and creative approval before integration. TRAILER-05 requires a separate request.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
