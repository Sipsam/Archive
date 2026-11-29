# Current task

**V3-TRAP-04** · Server scheduling and state synchronization

**Checkpoint** `READY_TO_COMMIT` · **Base** `b22a48b2e23986aeb9048bf76a6cf8801233dfca`

Complex · Gameplay, Network, Physics and Performance · Lightweight Task-Centric Orchestration V2. Local HEAD, origin/main and live main matched at intake and remote verification. The level-design PDF was already untracked. The preceding TRAP-03 push and publication are reconciled in ROADMAP.

| Subtask | State | Worker, dependency and result |
| --- | --- | --- |
| TRAP04-A | `COMPLETED` | Verified saved 200-tile layout, 40 exterior arrow anchors and existing TRAP-03 server mechanics, published receipt and preserved paths. |
| TRAP04-B–D | `COMPLETED` | Scheduler, density and capsule checks passed `seed-final-20261129-140403552` with 20 × 1,800 s, seed replay and 29.9985% overall. |
| TRAP04-E–F | `COMPLETED` | A/C/D passed late-join replication, approved support and projectile edges, actual door/bridge approvals, epoch changes and same-room reset. Sewer API used isolated inputs. |
| TRAP04-G–H | `COMPLETED` | Final Development build `V3Development-TRAP04-20261129-140005864`. Relay runs `acceptance-A-20261129-140742533`, `acceptance-C-20261129-140854410` and `acceptance-D-20261129-141019927`. Saved mechanics, castleKeypad, contest and normal Player exclusion passed. Measured timing and instrumentation limits are in Validation Summary. |
| TRAP04-I | `IN_PROGRESS` | Review the exact staged code, tools and shared docs, commit, push and verify full local/remote hash. Keep Development images local for this staged scheduling task. Record the actual hash and publication outcome in the ignored receipt. |

Evidence belongs to ignored `Docs/Development/TrapCorridorRenewal/V1/Scheduling/`. Both manifests matched all 426 preserved paths, including 423 PNGs. The existing Castle Return and commissioning seals remain intact. Full world, full match and full E2E remain deferred. The next gameplay task requires user direction.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, record the actual hash and remote and publication outcomes in ignored evidence and the task report. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
