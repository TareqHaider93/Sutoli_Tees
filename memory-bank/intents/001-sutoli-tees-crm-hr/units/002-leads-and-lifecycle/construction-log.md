---
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-22T00:00:00Z'
---

# Construction Log: Leads and Lifecycle

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 002-leads-and-lifecycle | 005, 006, 007, 008, 009 | feature |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | Plan recorded | No bolt was split, appended, reordered or rescoped | Construction has not started — the unit is at `stories-defined` and every bolt is `planned` | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 002-leads-and-lifecycle | 005, 006, 007, 008, 009 | planned | - |

## Execution History

No bolt has started.

## Notes

- **Unit 001-access-and-reference must land first.** A lead names a customer and belongs to an
  owner, and the scope filter, the 404 rule and the typed error contract all come from that unit.
- **Five acceptance criteria carry a `Blocked:` marker** — SRS OQ-40 and SRS OQ-34 (AC5.1), SRS
  OQ-08 (AC5.5), SRS OQ-38 (AC8.5) and SRS OQ-29 (AC9.5). Each waits on a human ruling; no agent
  resolves one. The shape of `sizes` and `colours` in particular blocks server-side validation.
- **The assignment transaction belongs to unit 004-lead-assignment.** `POST /leads` runs the
  assignment of SRS-016 to SRS-021 and every ownership change appends its `lead_owner_history` row
  inside the same `SERIALIZABLE` transaction — ADR 0004, ADR 0010. This unit writes the row and
  does not own the lock, and unit 004 is itself blocked on GR-027, GR-036, GR-037, GR-038, GR-049
  and GR-053.
