# Current task

**V3-DEVTOOLS-01** · Integrated developer tools and performance overlay

**Checkpoint** `READY_TO_COMMIT` · **Base** `dbda71a504aac09ab938884200b792f41e2525f8`

Complex · Gameplay, UI, Network, Performance and Workflow. The isolated D3D11 Developer Tools Relay run passed on both peers, and the separate ordinary Windows Player build and assembly review passed. [Validation Summary](../Playtest/ValidationSummary.md#v3-devtools-01) records the four overhead samples, both build identities, coverage and limits.

| Scope | Worker | State |
| --- | --- | --- |
| Session boundary, input, server operations | Explore → Implement → Review | COMPLETED |
| On-demand measurement, recording and debug views | Implement → Validate | COMPLETED |
| Scoped D3D11 builds, Relay and ordinary edition audit | Diagnose → Validate | COMPLETED |

The ignored evidence root is `Docs/Development/DeveloperTools/V1/`. Retain the ignored `Builds/V3Developer-20261130-dbda71a/` for continuous developer testing. Playtest 04 and its ZIP passed preservation checks. The pre-existing untracked design PDF is preserved. The initial feature is pushed at `b6bd455bf1922629038fa6f92d0c1d43d0ba1832`. Post-push review found F3/F4 layout and manual trap rest issues. The fixed candidate passed the complete scoped two-peer case in `devtools-09` and the local visual review. Commit the correction, verify live main and capture the two current development views before replacing the retained Player. Whole-world and full E2E are deferred. V3-PERF-CLIENT-01 remains planned for explicit start.

## State and handoff

Use `PLANNED` for queued work, `IN_PROGRESS` for implementation, `VALIDATING` for scoped checks, `BLOCKED` for a prerequisite or unresolved failure, and `AWAITING_APPROVAL` for an explicit user gate. Once required checks and review pass, use `READY_TO_COMMIT`. Use `COMPLETED` after verifying commit and push, and `DEFERRED` for intentionally postponed work.

Track implementation, test, commit, push and official screenshot status independently. A capture failure leaves publication pending with its verified source hash. Record the next unresolved action. Before committing, record the checkpoint, scope, base, validation targets and evidence, failure or gate, and related paths. After committing, report the actual hash and remote and publication outcomes. Record any required publication and scoped results in the shared docs and apply the local retention policy to temporary evidence. Reconcile the committed checkpoint with Git on resume. When the next authorized task starts, carry the closed result to ROADMAP and replace the active checkpoint as part of that task. Avoid a status-only follow-up commit for the current commit's hash.

For Complex work, record only the subtask rows needed for recovery. Use `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `BLOCKED` or `DEFERRED` for each row. A completed row means its own criteria passed. Its dependents and the top-level task retain their own status. Update rows at meaningful checkpoints, including a failure that changes the next action. On resume, compare the relevant files and evidence inputs against Git. Reopen affected rows if their inputs changed and continue at the first unfinished row whose dependencies are satisfied. Keep the [packet and result fields](WORKERS.md#task-packet-and-result) inline only where those fields add recovery information.
