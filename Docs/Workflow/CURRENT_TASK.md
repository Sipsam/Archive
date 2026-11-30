# Independent Underground Cooperative Lane Selection

**V3-COOP-ROLE-02** | **Checkpoint** `READY_TO_COMMIT` | **Base** `61cc87e395fc9f596ac9038b9af8f07fcd84cc56`

| Scope | State | Evidence |
| --- | --- | --- |
| Explore and Plan · Gameplay, Network, Level | COMPLETED | Saved Fixed_A0/Fixed_B0 and altar supports, lane-independent approval and slot-owned recovery audited. |
| Implement · Gameplay, Network | COMPLETED | Independent server-approved A/B selection, role lock, checkpoint resume and seal mapping. Protocol 3. |
| Validate and Review · Workflow, Gameplay | COMPLETED | All four role combinations, actual cave traversal and E pickup, expiry, missed jump, same-role rejection, pre-lock exchange, lock, rejoin, rematch, Developer presets and corridor/sewer scoped regression passed. |
| Finalize · Workflow | IN_PROGRESS | Commit the reviewed paths and compare the full commit with live main. Record push verification in the local finalization receipt. |

[Shared results and limits](../Playtest/ValidationSummary.md#v3-coop-role-02) describe the aborted broader corridor run and the passing isolated route check. Ignored evidence and SHA-256 manifests are under `Docs/Development/UndergroundRoles/V1/`. The original untracked design PDF and replay log are outside the task. Official images are skipped for this authority and role-mapping change. Full integration awaits explicit user initiation under [V3-INTEGRATION](ROADMAP.md).

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
