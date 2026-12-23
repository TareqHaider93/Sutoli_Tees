---
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-23T08:57:25Z'
---

# Construction Log: Access and Reference

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 001-access-and-reference | 001, 002, 003, 004 | feature |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | Plan recorded | No bolt was split, appended, reordered or rescoped | Construction has not started — the unit is at `stories-defined` and every bolt is `planned` | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 001-access-and-reference | 001, 002, 003, 004 | in-progress | 2026-12-23 |

## Execution History

- **2026-12-23T07:22:38Z**: 001-access-and-reference started - Stage 1: model. This pass covers story 001 only; stories 003, 004 and 002 follow in that order. Option 1 was chosen: no HTTP endpoint for employees (GR-066 is open), so story 001 is proven at the service and data level.
- **2026-12-23T07:34:49Z**: 001-access-and-reference stage-complete - model → design. GR-023 first half ruled by
  Kashfia: seniority is a yes/no senior flag.
- **2026-12-23T07:56:23Z**: 001-access-and-reference stage-complete - design → adr. The `employees` column design
  was approved, and the GR-023 ruling was recorded in `aidlc-docs/gap-register.md`.
- **2026-12-23T08:04:00Z**: 001-access-and-reference stage-complete - adr → implement. No ADRs were created: the
  GR-023 ruling and the column design are already recorded with their reasons.
- **2026-12-23T08:54:42Z**: 001-access-and-reference stage-complete - implement → test (story 001).
- **2026-12-23T08:57:25Z**: 001-access-and-reference pass 1 complete (story 001): all five stages done. The bolt
  stays in-progress, and pass 2 (story 003) restarts at model. bolt-complete.cjs is not run until
  all four stories are done.

## Notes

- **Six acceptance criteria carry a `Blocked:` marker** — SRS OQ-30 (AC1.5), SRS OQ-06 (AC2.1,
  AC2.2), SRS OQ-25 (AC2.4), BRD OQ-37 (AC3.2), BRD OQ-27 (AC4.3) and SRS OQ-26 (AC4.5). Each waits
  on a human ruling; no agent resolves one.
- **Sign-in is set up but not connected** — ADR 0011. Every route answers without a token and no
  code may read a caller identity from a token claim, so the unit's route checks and scope filters
  take the caller identity from an explicit parameter until the connecting commit lands. §Build
  item 7 is unsatisfied in that state.
- **The scope boundary cannot be drawn yet** — what defines a manager's team is GR-014, whether the
  owner is inside the scope is GR-013, and the 404-versus-403 question is still recorded as GR-015
  even though ADR 0003 decides 404.
