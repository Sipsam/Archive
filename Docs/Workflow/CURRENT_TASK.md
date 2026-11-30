# Fourth human playtest revision 1

**V3-PLAYTEST-04-R1** | **Checkpoint** `READY_TO_COMMIT` | **Base** `7951c6b7c1043734dca8a3aa09770fb2050721e7`

Built and verified the ordinary Windows Player and ZIP. The extracted pair passed the scoped D3D11 secure Relay, production graphics and local settings checks. Managed IL verified graphics, corridor teardown and edition boundaries. [Results and limits](../Playtest/ValidationSummary.md#v3-playtest-04-r1)

Retired the original Playtest 04 Player and ZIP after verifying R1. The latest Developer Player, user PDF, replay log and team UnityPackages were preserved. Ignored build and validation receipts use `Docs/Development/FourthHumanPlaytest/V2/`. Official screenshot publication was skipped.

Finalize the four shared documents. Commit and push to main, then verify live remote HEAD and write the finalization receipt. Reconcile this checkpoint with that receipt on resume. Actual participant feedback and final integration remain deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
