# Current task

**V3-AUDIO-SETTINGS** · Expanded audio settings

**Checkpoint** `READY_TO_COMMIT` · **Base** `6abac7700150a0bf69c1e42475d861442b50d0ba`

Standard · Audio, UI and Testing. Local HEAD, origin/main and live main matched at the start. V3-PRES-FOLLOWUP was pushed and officially published from that hash. Its receipt records 14 map and six runtime images and verification of the 240 prior images. The 260 images have been hashed for this task. Preserve the untracked design PDF, playtest distribution and prior evidence.

L0 source and serialized routing review passed. The verified D3D11 Development Player is under `Builds/V3Development/AudioSettingsVerified`. Unity and WASAPI passed all six gain steps and the local Player passed display confirmation, restart, reset and layout checks. Scoped Relay `settings` and `rematch` passed on both peers. Optional ignored evidence is under `Docs/Development/AudioSettings/V1/Verified/` and includes build hashes, measurements, four-size captures and peer receipts. The first build exposed a missing import and then the builder's direct-child constraint. The first layout review identified vertically stretched rows. The first Relay run identified shared Windows PlayerPrefs reads. The corrected build passed the affected checks.

Finalize scope is the audio service and mixer, shared settings, affected Development fixtures and contracts. Commit and push the reviewed source, verify live main and record official capture publication independently from a clean checkout. Full world, full match, full E2E, trap corridor work and distribution remain deferred.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, record the actual hash and remote and publication outcomes in ignored evidence and the task report. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
