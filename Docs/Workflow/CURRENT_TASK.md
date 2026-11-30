# Free Castle Puzzle Role Selection

**V3-COOP-ROLE-01** | **Checkpoint** `READY_TO_COMMIT` | **Base** `788a8ff13fdea7f1f7642f33cbbaf29d7015420a`

V3-DEVTOOLS-03 closure was reconciled with the live base and its finalization receipt. Preserve the original untracked design PDF and replay log.

| Scope | State | Completion |
| --- | --- | --- |
| Explore and Plan · Gameplay, Network, UI | COMPLETED | Audited actual room bounds, stations, participant lifecycle, private RPCs and replay routing. |
| Implement · Gameplay, Network, UI | COMPLETED | Server room choice and independent progress, existing participant-based underground and Return contracts, Korean HUD and replay fixtures. |
| Validate and Review · D3D11 Relay | COMPLETED | Both assignments, tie, conflict, switching, lock, privacy, physical routes, death, manual re-entry, rematch and Developer presets. Both Windows editions built and share the NGO schema. |
| Finalize · Workflow | IN_PROGRESS | Commit and verify live main, then publish official map and runtime views from the verified source. |

Candidate receipts, source hashes and finalization evidence use ignored `Docs/Development/CastleRoles/V1/`. The [shared results](../Playtest/ValidationSummary.md#v3-coop-role-01) record the separate production-path and fixture checks. Independent underground role selection is V3-COOP-ROLE-02. Whole-world, full-match and full E2E validation remain deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
