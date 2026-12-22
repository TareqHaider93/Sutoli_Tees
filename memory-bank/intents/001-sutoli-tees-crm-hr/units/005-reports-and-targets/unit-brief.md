---
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
phase: inception
status: stories-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Unit Brief: Reports and Targets

## Purpose

What management and each salesperson can see. Management can see who is winning, who is not, and
how fast leads are answered; each salesperson can see their own won revenue against their own
monthly target at any time; and every amount shown is in taka with its sign.

The brief's incident had a second half that no rule in E04 addresses: nothing told anyone it was
happening. The client waited six days while the business had no record that a lead was unowned and
no number showing how long clients are left before anyone answers them. Requirement 4 supplies that
number — won, open and lost per salesperson, with how fast each lead was first contacted.
Requirement 12 moves the target out of the spreadsheet and onto the employee record, so a
salesperson can see how far they are from it without asking anyone.

This unit covers epic **E05**, stories 022–024. Owner **Rakibul**.

## Scope

### In Scope

- Won, open and lost lead counts per salesperson for a month
- How fast each lead was first contacted, and a lead with no first contact shown as such rather
  than dropped
- Each salesperson's own won revenue against their own monthly target
- Money rendered in taka (BDT) with its sign, everywhere an amount appears
- `GET /reports/leads?month=` and `GET /targets/me`
- The `Target` entity and the month boundary
- The seed's month of leads in each stage

### Out of Scope

- The lead's stages, its lost reason and its ownership history — unit 002-leads-and-lifecycle
- Who is eligible for a lead, the seniority gate, the fewest-open ranking, the lock and the
  per-minute job — unit 004-lead-assignment
- Employees, roles, seniority, login and the scope rule itself — unit 001-access-and-reference
- The lead list, the lead detail and the target screen — unit 006-web-and-e2e
- **An orders table or an order concept** — the brief's tech-spec names exactly ten tables and no
  order endpoint; the target counts **won leads**

## Assigned Requirements

| BR | Requirement | Priority |
|---|---|---|
| BR-4 | Won, open and lost per salesperson, with first-contact speed | Must |
| BR-12 | Monthly target on the employee record, won revenue against it | Must |
| MR-3 | Each user sees only their own records; a manager only their team's; 404 not 403 | Must |
| MR-7 | Money is in taka (BDT), shown with its sign | Must |

## Domain Concepts

### Key Entities

| Entity | Description | Attributes |
|---|---|---|
| `targets` | The monthly target per salesperson | `month` (boundary not stated), `amount` (BDT, never a float) |
| `leads` | The rows the report counts and sums | `stage` (new, contacted, quotation, won, lost), `lost_reason`, `quantity`, `sizes`, `colours`, `deadline`, `next_follow_up_date`, `first_contacted_at`, `value` (shape open — SRS OQ-18) |
| `employees` | The salesperson the report and the target belong to | `name`, `role`, `seniority`, `login` |
| `lead_owner_history` | Who held a lead and when — the audit the report's month boundary may read | `changed_at` (stored in UTC, shown in Dhaka time) |
| `customers` | The client a lead came from | `name` (Bangla and English, both accepted) |

### Key Operations

| Operation | Description | Inputs | Outputs |
|---|---|---|---|
| `GET /reports/leads?month=` | Won, open and lost per salesperson, plus first-contact speed per lead | `month=` — format and default **open**, SRS OQ-16 | Per salesperson: won, open, lost counts; per lead: first-contact speed or none |
| `GET /targets/me` | The caller's own target and their won revenue against it | The caller's identity — an explicit parameter while auth is unconnected | The target for the current month and the won revenue against it, in taka with its sign |

## Story Summary

| Metric | Count |
|---|---|
| Total stories | 3 |
| Must | 3 |
| Should | 0 |
| Could | 0 |
| Draft | 3 |
| Ready | 0 |
| In progress | 0 |
| Done | 0 |

### Stories

| Story ID | Title | Priority | Status |
|---|---|---|---|
| 022-the-report-gives-won-open-and-lost-per-salesperson | The report gives won, open and lost leads per salesperson for a month | Must | Draft |
| 023-the-report-gives-how-fast-each-lead-was-first-contacted | The report gives how fast each lead was first contacted | Must | Draft |
| 024-won-revenue-against-the-monthly-target-in-taka | A salesperson sees their own won revenue against their monthly target, in taka with its sign | Must | Draft |

## Dependencies

### Depends On

- **004-lead-assignment** — the owner every lead carries, written inside the lock; the report counts
  leads by owner, so an owner that was never written makes the report wrong
- **002-leads-and-lifecycle** — the `leads` rows, the five stages, and the stage move that sets
  `first_contacted_at`

### Depended By

- **006-web-and-e2e** — the lead list and the target view read these endpoints

### External Dependencies

- **SQL Server 2022** — `date` is a first-class type, which the report month boundary depends on.
  No external service: no email, no SMS, no payment, no accounting, no stock
- **The injected clock** — nothing in a rule calls `DateTime.UtcNow`, so the month boundary is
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
| `GET /reports/leads?month=` | API | REST |
| `GET /targets/me` | API | REST |
| `SutoliTeesDbContext` | DB | EF Core 10 over SQL Server 2022 |

### Data Storage

`targets` is this unit's own table; `leads`, `lead_owner_history`, `employees` and `customers` are
read. **There is no orders table.** Migrations live in
`src/api/SutoliTees/Data/Migrations/` and are committed with the model change that needs them. The
seed lives in `src/api/SutoliTees/Data/Seed/` and must carry a month of leads in each stage.

## Constraints

- **The monthly target counts won leads** — the money amount of leads in the `won` stage, in taka.
  Ruled by a human on 2026-12-22; the choice and its reason are in `aidlc-docs/srs.md` §11, which
  closes GR-072. A confirmed order has nowhere to live: the ten tables have no orders table.
- **Money is taka (BDT) shown with its sign, and no amount is rendered without one** —
  [ADR 0007](../../../../docs/adr/0007-money-in-taka.md). **The numeric type is open (SRS OQ-24 /
  GR-057)** and so is the rounding rule; which sign is shown is **open (BRD OQ-38)**.
- **Timestamps are stored in UTC and judged in `Asia/Dhaka` (UTC+6)** —
  [ADR 0002](../../../../docs/adr/0002-dhaka-time-for-judging.md).
- **Scope is per-user and per-manager-team, and a record outside scope answers 404, never 403** —
  [ADR 0003](../../../../docs/adr/0003-ownership-scope-and-404.md). A colleague's target or revenue
  answers 404.
- **The error body is `{"errors":[{field,code,message}]}`**; a bad input answers 422 naming the bad
  fields. Lists that can grow are paged and sortable or filterable.
- **Sign-in is set up but not connected** —
  [ADR 0011](../../../../docs/adr/0011-auth-deferred.md). Every route answers without a token, so
  "my own target" comes from an explicit caller-identity parameter, never a token claim.
- **Logs carry no password, no token and no personal data.**
- **Never invent a threshold, status code, role, enum or time value the sources do not supply.** The
  month boundary and the `month=` format are **open (SRS OQ-10, OQ-16, BRD OQ-13 / GR-029,
  GR-030)**; the first-contact-speed unit and start point are **open (SRS OQ-33 / GR-071)**; where a
  lead's money amount is recorded is **open (SRS OQ-18 / GR-056)**; which stages count as open is
  **open (SRS OQ-37 / GR-035)**; what defines a team is **open (BRD OQ-27 / GR-014)**; how the
  employee-record target and the `targets` table reconcile is **open (SRS OQ-20 / GR-060)**.

## Success Criteria

### Functional

- [ ] The report gives, per salesperson, the count of won, open and lost leads for the month
- [ ] A salesperson with no leads in the month appears with zero for all three, never missing
- [ ] A lead never moved to `contacted` appears with no first-contact speed and is not dropped
- [ ] The sooner-contacted of two leads shows the smaller speed, so the figure orders them
- [ ] A salesperson with no target sees a statement that no target is set, never a misleading zero
- [ ] A request for a colleague's target or revenue answers 404, never 403
- [ ] Every amount anywhere in the app or the report is in taka (BDT) and carries its sign

### Non-Functional

- [ ] The month boundary and the first-contact speed are provable at a fixed instant through the
      injected clock
- [ ] The scope filter runs in the data-access layer, never in an endpoint
- [ ] No route reads a caller identity from a token claim while auth is unconnected
- [ ] Report and target queries are paged or bounded, so a growing month cannot return an unbounded
      list

### Quality

- [ ] Every acceptance criterion and edge case has at least one test named after it
- [ ] Every test proves a business rule — a test that would still pass with the rule deleted is
      deleted
- [ ] Each function's complexity is 15 or less, and duplication is under 5%
- [ ] Comments explain why, never what; no `// TODO` without a `GR-nnn`

## Bolt Suggestions

| Bolt | Type | Stories | Objective |
|---|---|---|---|
| 005-reports-and-targets | Vertical slice | 022, 023, 024 | Deliver `GET /reports/leads?month=` and `GET /targets/me` from the database up to the HTTP response and back down through a test: won, open and lost per salesperson with a zero row for a salesperson who had none, first-contact speed that orders leads correctly and leaves an uncontacted lead in the report, and each salesperson's own won revenue against their own monthly target rendered in taka with its sign |

## Notes

- **This unit comes last** because it reads what E02 and E04 produced. A lead with no owner, or a
  month boundary the report and the target disagree about, makes the numbers wrong in ways no
  screen can hide.
- **Story 024 is the target screen the brief's requirement 12 asks for.** `memory-bank/intents/001-sutoli-tees-crm-hr/units.md`
  names it as not free to drop if the deadline forces a cut.
- **Every open question on this unit's paths sits on a number a human reads.** The month boundary,
  the speed's unit and start point, and where a lead's money amount lives each change a figure the
  owner acts on; none is a developer's call.
