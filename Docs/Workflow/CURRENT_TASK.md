# Twin Edge V3-TRAILER-04-R1

**Complex** | **Checkpoint** `READY_TO_COMMIT` | **Intake base** `a28fc889c1e4b65e7e3e7767d42627056b34071f`

| Work | Worker and domains | State | Evidence and next action |
| --- | --- | --- | --- |
| Source intake and editorial audit | Explore, Plan · Marketing, Cinematics | `COMPLETED` | Actual remote matched. Verified approved source media/PCM and protected inventory, reviewed source handle sheets, and documented all 41 original slots. |
| R1 cut and mix | Implement · Editing, Audio, Art Direction | `COMPLETED` | 40 cuts, 3,000 frames, f1611 pickup. First render showed partial HUD in wide crops. Revised the wide framing and gave the prologue pole action both players when the source framed them. |
| Review and close | Validate, Review, Finalize | `COMPLETED` | Final decode, PTS, loudness, reference frames, privacy framing and 604 protected hashes passed. Stage only the R1 tools and shared docs, commit, push, and compare full live main. This checkpoint closes when the hashes match. Team viewing and listening remain pending. |

The final media hashes are in [Validation Summary](../Playtest/ValidationSummary.md#v3-trailer-04-r1--연출-개선-review-master). The masters and comparison evidence are Git-ignored. Official screenshot publication is skipped for the trailer-only edit.

The untracked design PDF and replay log predate intake. Preserve both.
The previous V3-TRAILER-04 checkpoint closed at the verified shared base. R1 local evidence goes to ignored `Marketing/Working/Trailer04R1/`.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
