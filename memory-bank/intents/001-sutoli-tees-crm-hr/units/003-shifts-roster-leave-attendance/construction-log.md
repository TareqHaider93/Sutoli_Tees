---
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-22T00:00:00Z'
---

# Construction Log: 003-shifts-roster-leave-attendance

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 003-shifts-roster-leave-attendance | 010, 011, 012, 013, 014 | Vertical slice |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | None | No bolt was split, appended, reordered or rescoped | Construction has not started; the plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 003-shifts-roster-leave-attendance | 010, 011, 012, 013, 014 | planned | - |

## Execution History

No bolt has started. Construction for this unit has not begun, so there is no execution to record.

## Notes

- **Unit 001 must land first.** This unit's records belong to `employees` and use the per-user and
  per-manager-team scope and the typed error contract that 001 establishes.
- **Ten open questions sit on this unit's paths** — BRD OQ-30, OQ-31, OQ-32, OQ-33 and SRS OQ-09,
  OQ-12, OQ-16, OQ-19, OQ-25, OQ-31, OQ-32, OQ-34, plus SRS OQ-05 on the shift times. They are
  carried as `Blocked:` markers on the criteria that need them; none is a developer's call.
- **Unit 004-lead-assignment cannot start until this unit lands.** Eligibility reads rostered,
  checked in and not on approved leave, and all three live here.
