# Current task

**V3-TRAP-07** · Trap corridor production integration, quality and performance

**Checkpoint** `READY_TO_COMMIT` · **Base** `511536b85494caeeccd10815b53b04ba0cbd51cb`

Complex · Level, Gameplay, Network, Physics, Rendering, Audio and UI · Lightweight Task-Centric Orchestration V2. One Codex carried out the Worker roles sequentially.

| Subtask | State | Scope and exit |
| --- | --- | --- |
| TRAP07-A | `COMPLETED` | Verified live main and the TRAP-06 publication receipt. All 452 prior hashes matched, including 449 PNGs. Isolated baseline schedule A/C/D and the instrumented legacy Windows performance sample passed. |
| TRAP07-B/C | `COMPLETED` | Assigned the palette and saved Castle Collider references, isolated the former Return, and verified the new checkpoint and both production routes. Saved capsule, sewer and map checks passed. |
| TRAP07-D | `COMPLETED` | The future reservation restored approved density. Isolated A/C/D schedule and final A/C/D damage passed. Owner D hit and stamina results match the approved revisions. Recorded support timing, the loaded A outlier and snapshot-only warning observations. |
| TRAP07-E/F | `COMPLETED` | Actual Castle puzzle through first gem and both production routes passed. Mixed and both-hall A runs reached the upstream dock through the saved gate. Both actual approved bridge checkpoints stopped the corridor in a separate approach fixture. |
| TRAP07-G | `COMPLETED` | Recorded actual D3D11 frame, GPU, CPU, GC and network samples, visible warnings in both views, in-game audio and mixer reference. Stored unsupported counters, visual coverage limits and human evaluation separately. |
| TRAP07-H | `COMPLETED` | Verified ordinary Player UI, controls, map and F3 exclusion. Final normal Windows Player booted and quit. Scoped rejoin, rematch and graceful Host closure passed, including C/D retries. |
| TRAP07-I | `IN_PROGRESS` | Review exact diff and live main, commit and push. Then publish official captures from the verified clean source and recheck archive hashes. |

Optional ignored evidence is under `Docs/Development/TrapCorridorRenewal/V1/Integration/`. See [validation results](../Playtest/ValidationSummary.md#v3-trap-07--집중-통합-검증) for passing and failed runs, scope and limits. Final builds are identified in `owner-hud-build-20261130-010901234` and `normal-owner-build-20261130-010432746`. The pre-existing design PDF remains untracked. Full world, full match, full E2E Relay, distribution and human playtest are deferred to their separately authorized stages.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, record the actual hash and remote and publication outcomes in ignored evidence and the task report. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
