# Current task

**V3-CAMERA-01** · First-person and third-person camera

**Checkpoint** `READY_TO_COMMIT` · **Base** `e7c220fbea023db101d11eef8bd551b6980da806`

Complex · Gameplay, Rendering, UI and Animation. Local HEAD, origin/main and live main matched. V3-AUDIO-SETTINGS published 14 warmed map and six settings views with all 260 previous views verified. Preserve the untracked design PDF, all 280 published captures and prior playtest distributions. Optional ignored evidence is under `Docs/Development/CameraSystem/V1/`.

| Subtask | State | Scope and next check |
| --- | --- | --- |
| CAMERA01-A | `COMPLETED` | The owner uses the standby rig. Movement and pole read planar camera axes, and Return launch reads camera yaw. V is unused. The Generic body has mixed skin/head triangles with separate face and helmet material slots. Rig audit and preservation hashes are in ignored evidence. |
| CAMERA01-B/C/D | `COMPLETED` | The derived mesh keeps 2,010 of 2,994 triangles and closes the neck with six triangles. D3D11 owner body, transition, input gating, view settings and direction checks passed. |
| CAMERA01-E/F | `COMPLETED` | Focused D3D11 Relay movement, pole exchange, Return launch, timber, rafts, keypad, two non-default rematches and Seal/Return passed. Capped-20261129-030525362 passed settings and PvP on both peers. Normal-Capped verified physical V, settings, map protection, Host close and a replacement room. |
| CAMERA01-G | `IN_PROGRESS` | Commit and push the reviewed camera, assets, focused fixtures and contracts. Verify actual remote main and publish warmed map and runtime views from the pushed source. Record the hash and publication outcome in ignored evidence. |

Full world, full match and full E2E are deferred. Trap corridor development is outside this task.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, record the actual hash and remote and publication outcomes in ignored evidence and the task report. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
