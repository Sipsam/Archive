# Unified developer session compatibility and permissions

**V3-DEVTOOLS-03** | **Checkpoint** `READY_TO_COMMIT` | **Base** `7f20ddb813db8d0eb15b67727eeb4669403e959d`

Actual origin/main and local HEAD matched. The V3-PLAYTEST-04-R1 receipt verifies that its documentation commit landed. The ordinary R1 and Developer distributions from 7951c6b remain in ignored Builds. Preserve the untracked design PDF and replay log.

| Scope | State | Completion |
| --- | --- | --- |
| Explore and Plan · Network, Gameplay, UI | COMPLETED | Common protocol, participant consent and command dispatch mapped. |
| Implement · Network, Gameplay, UI | COMPLETED | Shared wire schema, server authorization and both edition entry points. |
| Validate and Review · Windows D3D11 | COMPLETED | Separate builds, four secure Relay pairs, consent, previous protocol rejection and lifecycle passed. |
| Finalize · Workflow | IN_PROGRESS | Commit and verify actual main, then capture the official map and affected runtime views. |

Ignored working evidence is under `Docs/Development/DeveloperTools/V3/`. All required candidate builds and focused checks passed. The evidence includes the build and managed schema audits, the native input pairs, the archived R1 rejection and the revised `devdev-04` run. See [Validation Summary](../Playtest/ValidationSummary.md#v3-devtools-03). Next action is to verify current remote ancestry, commit the exact task changes and push. Official map and runtime capture follow verified push. Full integration and distribution remain deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
