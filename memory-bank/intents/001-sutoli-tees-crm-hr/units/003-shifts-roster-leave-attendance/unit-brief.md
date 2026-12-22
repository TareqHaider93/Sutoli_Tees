---
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
phase: inception
status: stories-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Unit Brief: Shifts, Roster, Leave and Attendance

## Purpose

The **evidence layer**. The system knows the two shifts, knows who is rostered for which day and
shift, knows who is on approved leave, and knows who is checked in right now — and the roster
refuses the two entries that would make it lie.

Today attendance is a paper register and leave exists as a conversation, so nothing in the
business's records could have said that a salesperson was not there. That is the failure the
brief's incident names: a 300-piece lead went to a salesperson who was on leave. The two roster
refusals exist because a roster that can be made to say something impossible is not evidence — a
person on approved leave cannot be working, and a person cannot be in two shifts at the same time.

This unit covers epic **E03**, stories 010–014. Owner **Rakibul**.

## Scope

### In Scope

- The two shifts, 10:00–16:00 and 16:00–22:00
- The weekly roster, stating who works which day and which shift
- The two roster refusals, both as rejections and not warnings: a person on approved leave, and a
  person placed in two shifts at the same time
- Leave requests and approval, counted in working days
- Check-in and check-out, and the rule that a checked-out person is away even mid-shift
- The working-day calendar — Friday and Saturday are the weekend, Sunday is a working day
- `POST /leave-requests`, `POST /leave-requests/{id}/approve`, `POST /attendance/check-in`,
  `POST /attendance/check-out`, `GET /roster?week=`, `POST /roster-entries`
- The seed: the two shifts, a roster week, a senior salesperson on approved leave

### Out of Scope

- Lead assignment, which **reads** this unit — unit 004-lead-assignment owns eligibility, the
  seniority gate, fewest-open and the lock
- The 2-working-hour deadline clock, which also counts working days — unit 004-lead-assignment,
  story 020
- The roster, check-in and check-out screens — unit 006-web-and-e2e
- Employees, roles, seniority, login and the scope rule itself — unit 001-access-and-reference
- Any notice channel other than in-app — the brief excludes email, SMS and push

## Assigned Requirements

| BR | Requirement | Priority |
|---|---|---|
| BR-6 | Leave requests and approval, counted in working days | Must |
| BR-7 | Check-in and check-out | Must |
| BR-8 | Two shifts and a weekly roster, with two refusals | Must |
| MR-1 | Working days only — Friday and Saturday are the weekend | Must |
| MR-2 | The 2-working-hour deadline counts only shift hours on working days | Should |
| MR-3 | Each user sees only their own records; a manager only their team's; 404 not 403 | Must |
| MR-5 | Only approved leave makes a person absent; a checked-out salesperson is away mid-shift | Must |

## Domain Concepts

### Key Entities

| Entity | Description | Attributes |
|---|---|---|
| `shifts` | The two shifts the system knows | `name` — 10:00-16:00 and 16:00-22:00 |
| `roster_entries` | Who works which day and which shift | `day` — shape open: a calendar date or a weekday plus week |
| `leave_requests` | The request, its state and the working days it covers | `status` (pending, approved, refused, cancelled), `working_days` |
| `attendance` | Check-in and check-out moments | `checked_in_at` (stored in UTC), `checked_out_at` (absent until check-out) |
| `employees` | The person every record above belongs to | `name`, `role`, `seniority`, `login` |

### Key Operations

| Operation | Description | Inputs | Outputs |
|---|---|---|---|
| `POST /leave-requests` | Creates a leave request in the pending state | The start and the end the employee names | The stored request; 422 naming the end field when the end is earlier than the start |
| `POST /leave-requests/{id}/approve` | Approves a pending leave request | The request id | The request in the approved state; 404 for a record outside scope |
| `POST /attendance/check-in` | Records a check-in moment | The caller's identity | An attendance record with `checked_in_at`; the second check-in is refused |
| `POST /attendance/check-out` | Records a check-out on the same record | The caller's identity | `checked_out_at` on the same attendance record |
| `GET /roster?week=` | Returns the roster for a week | `week=` — format and default **open**, SRS OQ-16 | Who works which day and which shift |
| `POST /roster-entries` | Adds a roster entry, subject to both refusals | The person, the day, the shift | The stored entry; a rejection and no entry when either refusal fires |

## Story Summary

| Metric | Count |
|---|---|
| Total stories | 5 |
| Must | 5 |
| Should | 0 |
| Could | 0 |
| Draft | 5 |
| Ready | 0 |
| In progress | 0 |
| Done | 0 |

### Stories

| Story ID | Title | Priority | Status |
|---|---|---|---|
| 010-an-employee-requests-leave-and-it-is-approved | An employee requests leave and an approver approves it | Must | Draft |
| 011-leave-is-counted-in-working-days | Leave is counted in working days, and only approved leave makes a person absent | Must | Draft |
| 012-check-in-and-check-out-and-away-after-check-out | An employee checks in and checks out, and a checked-out person is away | Must | Draft |
| 013-the-roster-refuses-a-person-on-approved-leave | The roster refuses a person on approved leave | Must | Draft |
| 014-the-roster-refuses-two-shifts-at-the-same-time | The roster refuses a person placed in two shifts at the same time | Must | Draft |

## Dependencies

### Depends On

- **001-access-and-reference** — the `employees` rows every record here belongs to, the per-user
  and per-manager-team scope applied in the data-access layer, and the typed error contract this
  unit answers with

### Depended By

- **004-lead-assignment** — **cannot start until this unit lands.** Eligibility is three
  conditions at once: rostered for the current shift, checked in, and not on approved leave. All
  three are read from this unit
- **005-reports-and-targets** — reads the month boundary and the people the report covers
- **006-web-and-e2e** — the roster view and the check-in and check-out surface

### External Dependencies

- **SQL Server 2022** — `date` is a first-class type, which the roster and the leave counting
  depend on. No external service: no email, no SMS, no payment, no stock
- **The injected clock** — nothing in a rule calls `DateTime.UtcNow`, so the Dhaka-time judging is
  provable at a fixed instant

## Technical Context

### Suggested Technology

.NET 10 minimal API on EF Core 10 over SQL Server 2022, xUnit with FluentAssertions and
NSubstitute, `WebApplicationFactory<Program>` for the API tests. All ruled by a human on
2026-12-22 — see [ADR 0008](../../../../docs/adr/0008-stack-and-database.md) and
[ADR 0009](../../../../docs/adr/0009-repo-layout.md).

### Integration Points

| Integration | Type | Protocol |
|---|---|---|
| `POST /leave-requests`, `POST /leave-requests/{id}/approve` | API | REST |
| `POST /attendance/check-in`, `POST /attendance/check-out` | API | REST — check-in later releases a waiting lead through unit 004's lock |
| `GET /roster?week=`, `POST /roster-entries` | API | REST |
| `SutoliTeesDbContext` | DB | EF Core 10 over SQL Server 2022 |

### Data Storage

Four of the ten tables: `shifts`, `roster_entries`, `leave_requests`, `attendance`. No eleventh
table. Migrations live in `src/api/SutoliTees/Data/Migrations/` and are committed with the model
change that needs them. The seed lives in `src/api/SutoliTees/Data/Seed/` and must make the brief's
demo replayable from a fresh clone.

## Constraints

- **Friday and Saturday are the weekend; Sunday is a working day.** Leave counts working days only
  — [ADR 0001](../../../../docs/adr/0001-working-days-and-weekend.md).
- **Timestamps are stored in UTC and judged in `Asia/Dhaka` (UTC+6)** —
  [ADR 0002](../../../../docs/adr/0002-dhaka-time-for-judging.md). Whether the shift times are
  local wall-clock or UTC instants is **open — SRS OQ-05 / GR-027**.
- **Only approved leave makes a person absent.** Pending, refused and cancelled never do.
- **A checked-out salesperson counts as away even while their shift is still running.**
- **Scope is per-user and per-manager-team, and a record outside scope answers 404, never 403** —
  [ADR 0003](../../../../docs/adr/0003-ownership-scope-and-404.md).
- **The error body is `{"errors":[{field,code,message}]}`**; a bad input answers 422 naming the bad
  fields. A refusal is a rejection, never a warning, and writes nothing.
- **Sign-in is set up but not connected** —
  [ADR 0011](../../../../docs/adr/0011-auth-deferred.md). Every route answers without a token, so
  the caller identity comes from an explicit parameter, never a token claim.
- **Logs carry no password, no token and no personal data.**
- **Never invent a threshold, status code, role, enum or time value the sources do not supply.**
  The roster refusal's status code is **open (BRD OQ-33 / GR-045)**; a duplicate submission's 409
  or 422 is **open (SRS OQ-12 / GR-052)**; what "two shifts at the same time" means is **open
  (SRS OQ-19 / GR-044)**; the roster week boundary and the `week=` format are **open (SRS OQ-09,
  OQ-16 / GR-028, GR-030)**; whether `roster_entries.day` is a calendar date or a weekday plus
  week is **open (SRS OQ-34)**.

## Success Criteria

### Functional

- [ ] Exactly the two shifts exist, 10:00–16:00 and 16:00–22:00, and no others
- [ ] A roster entry states who works which day and which shift, and a week can be read
- [ ] The roster refuses an entry for a person on approved leave, and stores nothing
- [ ] The roster refuses an entry that puts one person in two shifts at the same time, and leaves
      the existing entry unchanged
- [ ] A pending, refused or cancelled leave request never makes a person absent
- [ ] Leave is counted in working days; Friday and Saturday are not counted
- [ ] A checked-out employee counts as away even while their shift is still running

### Non-Functional

- [ ] The leave-day count and the absence check are unit-testable at a fixed instant through the
      injected clock
- [ ] Every timestamp column stores UTC; every judged date is a Dhaka date
- [ ] The scope filter runs in the data-access layer, never in an endpoint
- [ ] No route reads a caller identity from a token claim while auth is unconnected

### Quality

- [ ] Every acceptance criterion and edge case has at least one test named after it
- [ ] Every test proves a business rule — a test that would still pass with the rule deleted is
      deleted
- [ ] Each function's complexity is 15 or less, and duplication is under 5%
- [ ] Comments explain why, never what; no `// TODO` without a `GR-nnn`

## Bolt Suggestions

| Bolt | Type | Stories | Objective |
|---|---|---|---|
| 003-shifts-roster-leave-attendance | Vertical slice | 010, 011, 012, 013, 014 | Deliver the evidence layer from the database up to the HTTP response and back down through a test: the two shifts, the weekly roster with both refusals as rejections, leave counted in working days with only approved leave making a person absent, and check-in and check-out with a checked-out person away mid-shift — so unit 004 can read who is at work |

## Notes

- **Unit 004 is blocked on this unit, not the other way round.** Requirement 9's eligibility is
  rostered + checked in + not on approved leave, and all three live here.
- **The two refusals are the reason the roster counts as evidence.** Both are rejections, never
  warnings, and neither leaves a partial entry behind.
- **Ten open questions sit on this unit's paths.** They are recorded as `Blocked:` markers on the
  criteria that need them and tracked in `aidlc-docs/gap-register.md`; none is a developer's call.
