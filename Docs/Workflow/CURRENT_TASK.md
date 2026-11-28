# Current task

**V3-TRAP-01** · Trap corridor renewal design and technical investigation

**Checkpoint** `READY_TO_COMMIT` · **Base** `e6c15c045af0cef63eb296a315c8179944548be6`

Complex · Level, Gameplay, Network, Rendering and Audio. Lightweight Task-Centric Orchestration V2 uses the same session for all Worker roles. Shared scope comprises the design, architecture, two entry-point links and workflow state. The pre-existing untracked design PDF stays local. V3-AUDIO-SETTINGS and V3-CAMERA-01 receipts match their recorded source commits and 42 published file hashes. ROADMAP carries the camera publication and the preserved 302 official images.

| Subtask | State | Worker, dependency and result |
| --- | --- | --- |
| TRAP01-A | `COMPLETED` | Explore · Level and Gameplay. Verified active scene references, saved world bounds, current runtime-only route and checkpoint values. |
| TRAP01-B | `COMPLETED` | Implement · Design. Approved geometry, effects, mechanics, damage, safety and lifecycle documented. Interim timing values use one-third and two-thirds interpolation. |
| TRAP01-C | `COMPLETED` | Explore and Plan · Level and Rendering, after A. Existing overlapping layout ruled out for a simple retrofit. East hall and sewer bodies pass saved Collider screening. Candidate connections and rights were recorded. |
| TRAP01-D/E | `COMPLETED` | Explore and Plan · Gameplay and Network, after A/B. Captured owner movement and server approval boundaries, re-entry/rematch, damage and the gem drop/respawn ordering risk. |
| TRAP01-F/G | `COMPLETED` | Explore and Plan · Level, Gameplay, Audio and Rendering, after A/C. Documented current sewer, bare travel times, focused camera/audio checks and future CPU/GPU/GC/network measurements. |
| TRAP01-H | `IN_PROGRESS` | Review, Validate and Finalize, after B–G. L0 links, values, latest visual receipts and docs-only scope passed. Stage the exact shared paths, check remote ancestry and publish to main. |

Optional ignored evidence is in `Docs/Development/TrapCorridorRenewal/V1/Planning/`, including the spatial script/output, L0 validation and artifact preservation manifests. A receipt checker initially expected the camera CSV schema for audio. The separate audio source receipt supplied the commit and all 20 image hashes then passed. Connector clearance, load-bearing support, runtime and performance checks belong to later stages. L5, playtest 04 and release stay deferred. Official capture is skipped for this documentation change. Finalize this request and wait for a new user request before implementing any successor.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, record the actual hash and remote and publication outcomes in ignored evidence and the task report. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
