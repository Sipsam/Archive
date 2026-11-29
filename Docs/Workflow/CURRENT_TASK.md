# Current task

**V3-TRAP-05** · Three strikes and competition

**Checkpoint** `READY_TO_COMMIT` · **Base** `e538db3181500765e82d340aa3831acf57d8cb22`

Complex · Gameplay, Physics and Network · Lightweight Task-Centric Orchestration V2. The new hall remains sealed from the live Castle Return. The prior TRAP-04 remote completion and the TRAP-02 publication receipt are reconciled in ROADMAP.

| Subtask | State | Worker and result |
| --- | --- | --- |
| TRAP05-A–D | `COMPLETED` | Server caps and absolute strike times, three strikes, stamina, owner slow, and safety accepted through saved checks and live Relay. Saved check `saved-final-20261129-150214516` includes the diagonal and pier routes. |
| TRAP05-E–H | `COMPLETED` | Force drop and revision, support recovery, owner return to saved entrance, PvP, rejoin and lifecycle verified by focused Relay. Prior failure logs are retained. |
| TRAP05-I | `COMPLETED` | Same Development assembly accepted in `damage-acceptance-A-20261129-152255050`, `damage-acceptance-C-retry-20261129-152709680` and `damage-acceptance-D-20261129-152609785`. The normal D3D11 exclusion is `normal-final-20261129-151240925`. Baseline Castle Return, underground, contest, scheduling and rematch evidence is in Validation Summary. |
| TRAP05-J | `IN_PROGRESS` | Review the exact index, commit, push and verify the full live main hash. Record the receipt in ignored evidence. Official publication is skipped for the isolated runtime change. |

Evidence and build IDs are under ignored `Docs/Development/TrapCorridorRenewal/V1/Damage/` and `Builds/`. Preservation `preservation-20261129-150814789` matched 426 input paths, including 423 PNGs. The pre-existing design PDF remains untracked. [Validation and limits](../Playtest/ValidationSummary.md#v3-trap-05). Full world, full match and full E2E remain deferred. The next gameplay task requires user direction.
## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, record the actual hash and remote and publication outcomes in ignored evidence and the task report. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
