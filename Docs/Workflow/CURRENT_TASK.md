# Twin Edge V3-TRAILER-CINEMATIC-01

**Complex** | **Checkpoint** `READY_TO_COMMIT` | **Intake base** `14f9346d1cc09a5106373b3caf49a1caf4d4d450`

| Work | Worker and domains | State | Evidence and next action |
| --- | --- | --- | --- |
| Source and media audit | Explore · Cinematic Direction, Animation, Rendering, Gameplay, Audio | `COMPLETED` | Both local masters fully decoded. Compared ordered frame samples and event windows against approved source takes and PCM receipts. R1 SHA-256 matched. |
| Direction and capture design | Plan, Implement · Cinematic Direction, Art Direction, Animation, Rendering, Gameplay, Audio | `COMPLETED` | Four Marketing docs and concept manifest specify 110-second story, isolated production design, and seven-shot 18-second test. New actor and camera marks and new observation timing remain unresolved for 02. |
| Verify and close | Validate, Review, Finalize | `COMPLETED` | L0 local links, source and package bindings, 540f and 864,000 samples/channel, source trims/approval timing, 608 protected files and two pre-existing untracked files checked. Stage exact seven paths, check staged diff and remote ancestry, commit and compare live main after push. |

[V3-TRAILER-CINEMATIC-01 direction](../Marketing/CinematicCreativeDirection.md) records the audit coverage and limits. Local evidence under Git-ignored `Docs/Development/Trailer/V4/` includes the two probe JSONs, review sheets, `intake.json` and validation scripts. Protected media, both v1.0.0 distributions and ZIPs, and the official images remain in their ignored locations. Production Assets, Packages and ProjectSettings are untouched. V3-TRAILER-04-R1 closed at the verified base.

Validation scope is documentation and existing media. New Unity rendering, Relay tests, music audition and concept authoring belong to 02. Official screenshot publication is skipped for the design task. This checkpoint closes when the staged design commit matches live main. No automatic resume into 02. The full trailer requires explicit user approval after viewing the actual concept MP4.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
