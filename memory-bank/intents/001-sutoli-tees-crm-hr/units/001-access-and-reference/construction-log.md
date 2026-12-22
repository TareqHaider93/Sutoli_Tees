---
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-22T00:00:00Z'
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
| 001-access-and-reference | 001, 002, 003, 004 | planned | - |

## Execution History

No bolt has started.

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
