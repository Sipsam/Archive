# Twin Edge V3-TRAILER-02

**Complex** | **Checkpoint** `READY_TO_COMMIT` | **Intake base** `5fb3c4a8457274d2e91010c99cf3a604f915f879`

| Work | Worker and domains | State | Evidence |
| --- | --- | --- | --- |
| Saved anchors, actor and capture implementation | Explore, Plan, Implement · Cinematics, Rendering, Animation | `COMPLETED` | Editor-only camera, actual saved world and production rig, High D3D11 and per-take receipts. R01 resolved and R02 uses fixed Idle on supported terrain. |
| Short D3D11 capture and comparison | Validate, Diagnose · Rendering, Animation | `COMPLETED` | SH01 and SH02 each passed 18 frames, same-pose still comparison and AsyncGPUReadback RGB equality. `Marketing/Working/short-gate.json`. |
| Four source clips and review | Validate, Review · Marketing | `COMPLETED` | SH01 180f/30, SH02 240f/60, SH10 150f/30, SH12 150f/30. Original canyon and castle frames rejected for framing, targeted retakes passed. Entire decode, image sequence, CFR grid and media/receipt hashes passed. |
| Shared record and publication | Finalize · Workflow | `IN_PROGRESS` | Actual remote, HEAD and tracking ref verified at the intake base. Stage exact scope, commit, push, and compare full HEAD with actual remote. Treat this checkpoint as closed when that commit matches actual remote main. |

- [Capture system and verified takes](../Marketing/TrailerCaptureSystem.md), [shared validation](../Playtest/ValidationSummary.md#v3-trailer-02--오프라인-시네마틱), and [timeline](../../Tools/Marketing/TrailerManifest.json). The 41 shots, 3,300 master frames, approved copy and f2016 remain intact.
- Ignored evidence in `Docs/Development/Trailer/V2/` includes the 545-file before/after SHA-256 snapshots, capture review and final validation. The PowerShell before/after comparison initially reported a type mismatch; both saved maps compared equal by path and hash. Marketing takes, raw frames, review files and failures are local and ignored. All four manifests are technically accepted for internal work with team playback review still pending.
- Official screenshot publication skipped by request. Production assets/settings, normal and Developer releases, two ZIPs, official screenshots, the untracked design PDF and replay log are preserved. V3-TRAILER-03–05, new gameplay runs and external release are deferred.
- Staged diff checks required trimming generator whitespace in new metadata and final blank lines. Both 18-frame short gates passed again with the final source hashes and matching sampled poses.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
