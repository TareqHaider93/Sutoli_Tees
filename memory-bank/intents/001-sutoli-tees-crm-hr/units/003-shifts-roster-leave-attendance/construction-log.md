---
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-23T00:00:00Z'
---

# Construction Log: 003-shifts-roster-leave-attendance

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 003-shifts-roster-leave-attendance | 010, 011, 012, 013, 014 | Vertical slice |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | None | No bolt was split, appended, reordered or rescoped | Construction had not started; the plan was the inception decomposition and no evidence had contradicted it | — |
| 2026-12-23 | None | No bolt was split, appended, reordered or rescoped | The implementation followed the plan as written; the only addition is `GET /leave-requests`, the paged read GR-079 rules for every list endpoint, which the scope guard's `ALLOWED_ROUTES` already carries | Rakibul, developer, 2026-12-23 |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 003-shifts-roster-leave-attendance | 010, 011, 012, 013, 014 | see `bolt.md` | — |

The bolt's `status`, `started`, `current_stage`, `stages_completed` and its stories' `status` and
`implemented` are written by `node .specsmd/aidlc/scripts/bolt-complete.cjs` and by no hand. `.specsmd/`
is gitignored and is not in this repository, so the script cannot be run here and those fields still
read `planned`. The work below is what exists; the status fields do not yet say so.

## Execution History

| Date | Stage | What happened |
|---|---|---|
| 2026-12-23 | model | `ddd-01-domain-model.md` written from the ERD and the rulings of 2026-12-23, naming every open point rather than answering one |
| 2026-12-23 | design | `ddd-02-technical-design.md` written: the seven routes, the four tables against GR-054's eight conventions, the error contract with each proposed status marked as a proposal |
| 2026-12-23 | implement | `Domain/{Shifts,Roster,Leave,Attendance}`, the four configurations, `Contracts/E03Contracts.cs`, the three endpoint files, the migration `20261223125108_AddShiftsRosterLeaveAttendance` and the model snapshot. `SutoliTeesDbContext.cs` and `Program.cs` carry this bolt's `DbSet`s and registrations |
| 2026-12-23 | test | Five unit files and three API files written, one test per acceptance criterion and per edge case the criteria depend on. `ddd-03-test-report.md` records the measurements |

Bolt 003 started before bolt 001 was complete, by the ruling of 2026-12-23 in `aidlc-docs/audit.md`,
which supersedes `docs/work-distribution.md:56` for this bolt.

## Notes

- **The unit 001 dependency is real in the code and was met by what already existed.** This bolt's
  records belong to `employees`, and it reads `EmployeeRepository`, `CallerResolver` and the typed
  error contract from bolt 001 without editing any of them. The one rule it needed that lives outside
  bolt 001's files — a leave request belongs to the person who made it — is written inside
  `LeaveRequestRepository`, with a comment saying why.
- **The ten questions that sat on this unit's paths are answered** — BRD OQ-30, OQ-31, OQ-32, OQ-33
  and SRS OQ-09, OQ-12, OQ-16, OQ-19, OQ-25, OQ-32, OQ-34 — each by a ruling of 2026-12-23 recorded
  in `aidlc-docs/gap-register.md`. Two of them are answered and not buildable: GR-018's refuse and
  cancel routes, which the scope guard refuses, and GR-040's reassignment on approval, which is
  blocked on GR-037 and GR-053.
- **Unit 004 cannot start until this unit lands.** Eligibility reads rostered, checked in and not on
  approved leave, and all three live here. The reverse seam is also true: `POST /attendance/check-in`
  must call Tareq's release path, and `Domain/Assignment/` does not exist, so the handler stores the
  attendance row and stops.
- **The code is not committed.** These records are; the working tree still holds this bolt's source,
  tests and migration on `feature/employee-management`, because the commit gate's .NET step cannot run
  on this machine — see `aidlc-docs/aidlc-state.md` §"Awaiting Tareq".
