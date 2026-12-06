# Twin Edge V3-TRAILER-CINEMATIC-04

**Complex | READY_TO_COMMIT | Base** 89dea525217443438739510114057474b6ae6bcb, prior 03 closure verified against actual remote main.

- Editorial, sound, private preview and both 96-second masters completed. Source, frame/PTS, 48 kHz stereo sample count, AAC identity, levels, shot boundaries and preservation checks passed. The final title, gem contact strip, comparison and shot sheet are in ignored `Marketing/Output/CinematicFinalReview`. [Deliverables and validation](../Marketing/CinematicFinalEdit.md)
- Ignored `Marketing/Working/CinematicFinal` contains the stems, mix, assembly and full-decode receipt. `Docs/Development/Trailer/V10` holds intake, preview, stance-foot, sync and preservation evidence. Large capture sources, builds and official sets retained. User design PDF and replay log still untracked.
- Stage only editorial scripts, manifest and shared records. Verify push by full hash. Private media remain on the workstation. External publication and official capture skipped under this internal-review task. Await user viewing and listening. TRAILER-05 requires a separate request.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
