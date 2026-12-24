---
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-24T00:00:00Z'
---

# Construction Log: 003-shifts-roster-leave-attendance

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 003-shifts-roster-leave-attendance | 010, 011, 012, 013, 014 | Vertical slice |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | None | No bolt was split, appended, reordered or rescoped | The plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 003-shifts-roster-leave-attendance | 010, 011, 012, 013, 014 | in-progress | 2026-12-23 |

## Execution History

- **2026-12-23T13:43:27Z**: 003-shifts-roster-leave-attendance started — Stage 1: model.
- **2026-12-23T13:51:16Z**: 003-shifts-roster-leave-attendance stage-complete — model → design → adr (skipped, no ADR-worthy decision) → implement. Design records the six routes, four tables (GR-054 remainder proposed for confirmation), validation codes, scope checks, working-day calendar, IClock Dhaka/UTC handling, error contract and sequences; the model's waiting-on-ruling values stay waiting (16:00 shift boundary, manager's roster write outside their team, refused/cancelled leave routes), plus four design-stage questions raised for confirmation. Human checkpoint reached; stopped.
- **2026-12-23T14:06:21Z**: 003-shifts-roster-leave-attendance stage-complete — implement → test. API code: four tables (shifts, roster_entries, leave_requests, attendance) with EF configurations, one migration and SeedRoster shifts; six routes with .RequireAuthorization() (POST /leave-requests, POST /leave-requests/{id}/approve, POST /attendance/check-in, POST /attendance/check-out, GET /roster?week=, POST /roster-entries); WorkingDayCalendar, RosterWeek, AtWorkRule, RosterRefusalCheck, RoleGate; Dhaka/UTC via IClock and CompanyTimeZone; 422/403/404/409 split per ADR 0018. PENDING comments left for waiting-on-ruling items (16:00 boundary proposal, check-out with no open record, approve non-pending, checked-in literal, manager roster write outside team, leave end-before-start code word); bolt 004 release seam left as comment. Guard passed, no drift. Human checkpoint reached; stopped before test stage.
- **2026-12-23T17:54:20Z**: 003-shifts-roster-leave-attendance stage-complete — test → model (next pass). Tests written, not run by the agent (human runs the suite): 19 methods, 23 cases across unit (working days, end-before-start), SQLite repository (only approved leave absent; away mid-shift; shift-end close idempotent) and HTTP (leave request/approve, check-in/out, roster week and refusals, 403s, two-shift seed); 29 of 30 ACs named, AC12.6 has no route; waiting-on-ruling values unasserted. Fixed FixedClock.Set. Human checkpoint reached; stopped.

## Notes

- **Unit 001 must land first.** This unit's records belong to `employees` and use the per-user and
  per-manager-team scope and the typed error contract that 001 establishes.
- **The questions this unit's paths sat on are answered.** BRD OQ-30, OQ-31, OQ-32, OQ-33 and SRS
  OQ-05, OQ-09, OQ-12, OQ-16, OQ-19, OQ-25, OQ-31, OQ-32, OQ-34 were all ruled on 2026-12-23; the
  rulings are held in ADR 0013 (who approves), ADR 0016 (zones, the roster week, `week=` and
  `month=`), ADR 0017 (what "two shifts at the same time" means) and ADR 0018 (status codes, the
  leave states, the check-in rules). The `Blocked:` markers written before the rulings stay where
  they are; only a human lifts one.
- **Unit 004-lead-assignment cannot start until this unit lands.** Eligibility reads rostered,
  checked in and not on approved leave, and all three live here.
