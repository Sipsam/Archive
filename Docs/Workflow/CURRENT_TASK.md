# Current task

**V3-TRAP-06** · Sewer bypass renewal and wet movement

**Checkpoint** `READY_TO_COMMIT` · **Base** `40bc41ffb2d41b0a134de39950ac0af7e71a85d5`

Complex · Level, Gameplay, Rendering, Audio and Network · Lightweight Task-Centric Orchestration V2. Live Castle Return remains active through TRAP-06.

| Subtask | State | Worker and result |
| --- | --- | --- |
| TRAP06-A | `COMPLETED` | Explore confirmed the reserved anchors, sealed galleries, legacy puzzle owner, and live main. |
| TRAP06-B/C | `COMPLETED` | Saved and regenerated capsules and final D3D11 review passed in `saved-retry-20261129-212136674`, `regenerated-saved-20261129-215824791` and `review-final-20261129-220138637`. |
| TRAP06-D–G | `COMPLETED` | `sewer-acceptance-A-20261129-222939195` passed both actual paths, movement, glyphs, PvP, gem, cameras, mixed epoch, manual rejoin and both existing bridge approvals. Reused mixer and local audio traces passed. |
| TRAP06-H | `COMPLETED` | Normal exclusion, same-room rematch and corrected Castle keypad passed. `castle-return-retry-20261129-223226318` passed actual legacy Return and both original routes with 0/0. |
| TRAP06-I | `IN_PROGRESS` | Review the exact index, commit and verify remote main. Official maps and development views follow verification. |

Optional ignored evidence under `Docs/Development/TrapCorridorRenewal/V1/Sewer/`. Intake `intake-20261129-210645283` verified 426 hashes including 423 PNGs and the pre-existing untracked PDF. TRAP-05 receipt in `Damage/finalize-20261129-152921645/receipt.txt` matches live main.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, record the actual hash and remote and publication outcomes in ignored evidence and the task report. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
