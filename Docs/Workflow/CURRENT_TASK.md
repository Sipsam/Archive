# Twin Edge V3-TRAILER-CINEMATIC-02

**Complex** | **Checkpoint** `READY_TO_COMMIT` | **Base** `d2843b6f66c100ec7e5e920d3c5ff45ead61c597`

| Work | State | Evidence and next action |
| --- | --- | --- |
| Intake and preservation | COMPLETED | HEAD, tracking branch and live main matched at intake. Rechecked V4/intake.json before and after. All 608 protected files and the two pre-existing untracked originals match. |
| Implement, diagnose and validate observation | COMPLETED | Separate Development build. First blocked window and host cue mismatch diagnosed. Compared track, wide and oblique. Selected landing-peer oblique f103..192, authenticated relay, Landed/Peak_02, matched contact, distinct camera poses and owner target restore. |
| Direction, offline frames and master | COMPLETED | Selected real scene candidates, rendered 81+69+72 staged frames and held the new ridge title plate. Bound P05/P06 receipts, rendered and fully decoded the 540-frame / 864000-sample master. See [capture record](../Marketing/CinematicConceptCaptureRecord.md). |
| Review and Git closure | READY_TO_COMMIT | Stage only capture sources, edit tools and shared records. Verify staged diff, push and compare live main. Media and evidence remain ignored. Existing screenshots preserved. No external release. |
| USER-CREATIVE-APPROVAL | AWAITING_APPROVAL | Await user viewing of the actual concept. Full trailer production requires separate approval and authorization. |

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
