---
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
phase: inception
status: stories-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Unit Brief: Lead Assignment

## Purpose

**The project's key rule.** A new lead reaches a salesperson who is genuinely at work and able to take
it, and never sits uncontacted: eligible-only assignment, the 100-piece seniority gate, fewest open
leads with the longest-wait tie-break, a waiting lead when nobody is eligible, a 2-working-hour clock
that counts only shift hours on working days, a per-minute job that moves a stale lead on, and one
`SERIALIZABLE` lock that makes the whole decision safe under concurrency.

This is the epic the project was written for, and its justification is the brief's own sentence:

> Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and
> ordered elsewhere.

Three rules each stop a different way that sentence could repeat. **Requirement 9** stops the first
half — the lead went to someone on leave — by making eligibility three conditions that must all hold
and by gating 100 pieces or more to a senior salesperson. **Requirement 10** stops the quiet failure —
a lead parked on someone who is not there — by making the lead wait, telling the manager, and handing
it out at the next check-in. **Requirement 11** stops the second half — the client waited six days —
by putting a 2-working-hour clock on first contact and moving the lead on.

This unit covers epic **E04**, stories 015–021. Owner **Tareq**. It is the **critical path**.

## Scope

### In Scope

- The eligibility rule: rostered for the current shift, checked in, and not on approved leave — all
  three must hold
- The seniority gate: a lead of 100 pieces or more goes only to a senior salesperson — a filter, not a
  preference
- The ranking: fewest open leads first, then the longest wait since the last lead
- The waiting lead when nobody eligible is checked in, the manager notice, and the release at the next
  check-in
- The one assignment service, the one `SERIALIZABLE` transaction and the one lock, shared by
  `POST /leads`, the per-minute job and the check-in release
- The 2-working-hour deadline clock, counting shift hours on working days only, judged in Dhaka
- The per-minute background job that moves a lead past its deadline
- The in-app notices of requirements 9, 10 and 11 — all three originate here
- The writes to `leads.owner` and `lead_owner_history` that every ownership change makes

### Out of Scope

- The lead's own fields, the five stages, the lost reason and the Bangla round-trip — unit
  002-leads-and-lifecycle, which this unit **reads**
- The roster, the shifts, the leave records and the attendance the eligibility query reads — unit
  003-shifts-roster-leave-attendance, which this unit **reads**
- The `employees` rows, the roles, the seniority value and the scope rule — unit
  001-access-and-reference
- The reports and the targets that read what this unit produces — unit 005-reports-and-targets
- The screens that show a lead, its owner, its waiting state and its history — unit 006-web-and-e2e

## Assigned Requirements

| BR | Requirement | Priority |
|---|---|---|
| BR-9 | A new lead goes only to an eligible salesperson; 100 pieces or more only to a senior; fewest open leads, then the longest wait | Must |
| BR-10 | With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in | Must |
| BR-11 | A lead not moved to `contacted` within 2 working hours goes to the next eligible salesperson, and the manager is told | Must |
| MR-1 | Working days only — Friday and Saturday are the weekend | Must |
| MR-2 | The 2-working-hour deadline counts only shift hours on working days | Should |
| MR-5 | Only approved leave makes a person absent; a checked-out salesperson is away mid-shift | Must |
| MR-6 | Every open lead has exactly one owner; every ownership change is kept in history | Must |

## Domain Concepts

### Key Entities

| Entity | Description | Attributes |
|---|---|---|
| `leads` | Read from unit 002 — the object being routed; this unit writes its owner | `stage`, `quantity`, `deadline`, `next_follow_up_date`, `first_contacted_at` |
| `lead_owner_history` | Read from unit 002 — one row per ownership change, written inside the same transaction as the owner change | `changed_at` (stored in UTC, shown in Dhaka time) |
| `roster_entries` | Read from unit 003 — who works which day and which shift | `day` — shape open: a calendar date or a weekday plus week |
| `attendance` | Read from unit 003 — the evidence of who is at work right now | `checked_in_at` (stored in UTC), `checked_out_at` (absent until check-out) |
| `leave_requests` | Read from unit 003 — only the approved state makes a person absent | `status` (pending, approved, refused, cancelled), `working_days` |
| `shifts` | Read from unit 003 — the two shifts the clock and the roster use | `name` — 10:00-16:00 and 16:00-22:00 |
| `employees` | Read from unit 001 — the candidates, their role and their seniority | `name`, `role`, `seniority`, `login` |

**This unit owns none of these tables.** It reads unit 003's `roster_entries`, `attendance`,
`leave_requests` and `shifts` and unit 002's `leads`, and writes `leads.owner` and
`lead_owner_history`. Its own new artifacts are the assignment service, the 2-working-hour clock and
the per-minute job. No eleventh table is added.

### Key Operations

| Operation | Description | Inputs | Outputs |
|---|---|---|---|
| Assign a new lead | Read eligibility, apply the seniority gate, rank, write the owner and the history row — inside one `SERIALIZABLE` transaction | the stored lead, the injected clock | the lead with one owner, or the lead waiting with none; 409 on a deadlock victim |
| Release a waiting lead | Give a waiting lead to an eligible salesperson at a check-in, through the same path and the same lock | the checking-in person, the waiting leads | the released lead with one owner; 409 on a deadlock victim |
| Count open leads | Count each eligible salesperson's open leads for the ranking | the candidate set | a count per candidate |
| Compute a deadline | Walk forward through shift hours on working days, judged in Dhaka, to 2 working hours | the start instant, the shift hours, the weekend rule | the due instant |
| Run the per-minute job | Find leads past their deadline and move each to the next eligible salesperson, idempotently per run | the injected clock | the moved leads, each with a `lead_owner_history` row and a manager notice |
| Write a notice | Tell the salesperson, or the sales manager, that a lead moved | the recipient, the lead | an in-app notice — mechanism unresolved, `SRS OQ-07` / GR-053 |

## Story Summary

| Metric | Count |
|---|---|
| Total stories | 7 |
| Must | 7 |
| Should | 0 |
| Could | 0 |
| Draft | 7 |
| Ready | 0 |
| In progress | 0 |
| Done | 0 |

### Stories

| Story ID | Title | Priority | Status |
|---|---|---|---|
| 015-a-new-lead-goes-only-to-an-eligible-salesperson | A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave | Must | Draft |
| 016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson | A lead of 100 pieces or more goes only to a senior salesperson | Must | Draft |
| 017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie | The fewest open leads wins, and on a tie the longest wait since the last lead | Must | Draft |
| 018-the-lead-waits-the-manager-is-told-and-it-is-given-out | With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in | Must | Draft |
| 019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule | Two leads arriving at the same moment never break the fewest-open rule | Must | Draft |
| 020-the-two-working-hour-clock-counts-shift-hours-on-working-days | The 2-working-hour clock counts only shift hours on working days | Must | Draft |
| 021-the-per-minute-job-moves-a-lead-past-its-deadline | The per-minute job moves a lead past its deadline and tells the manager | Must | Draft |

## Dependencies

### Depends On

- **002-leads-and-lifecycle** — the `leads` row being routed, its `stage` and `quantity`, and the
  `lead_owner_history` row every ownership change appends. This unit owns the transaction around that
  write; unit 002 owns the table
- **003-shifts-roster-leave-attendance** — **this unit cannot start until unit 003 lands.** Eligibility
  is three conditions at once and all three are read here: rostered for the current shift, checked in,
  and not on approved leave

### Depended By

- **005-reports-and-targets** — reads the owners, the reassignments and the first-contact speed this
  unit produces
- **006-web-and-e2e** — the lead surfaces that show an owner, a waiting lead and an ownership history

### External Dependencies

- **The injected clock** — nothing in a rule calls `DateTime.UtcNow`, so the Dhaka-time judging and the
  21:30 Thursday → 11:30 Sunday deadline are provable at a fixed instant — ADR 0002 and ADR 0006
- **SQL Server 2022** — the `SERIALIZABLE` isolation level the lock needs, and the range locks that
  make it correct even when the API runs as more than one instance — ADR 0008 and ADR 0010

## Technical Context

### Suggested Technology

.NET 10 minimal API on EF Core 10 over SQL Server 2022, xUnit with FluentAssertions and NSubstitute,
`WebApplicationFactory<Program>` for the API tests — all ruled by a human on 2026-12-22, see
[ADR 0008](../../../../docs/adr/0008-stack-and-database.md) and
[ADR 0009](../../../../docs/adr/0009-repo-layout.md). The per-minute job's intended shape is an
in-process `BackgroundService` on a `PeriodicTimer` with one API instance in compose — **pending a
ruling**, GR-009 and GR-008.

### Integration Points

| Integration | Type | Protocol |
|---|---|---|
| `POST /leads` | API | REST — creates the lead and runs this unit's assignment; SRS-046 |
| `POST /attendance/check-in` | API | REST — unit 003's endpoint, which releases a waiting lead through this unit's lock |
| The per-minute job | Worker | In-process background work — trigger unresolved, GR-009 |
| `SutoliTeesDbContext` | DB | EF Core 10 over SQL Server 2022, one transaction at `SERIALIZABLE` |
| The in-app notice | In-app | Mechanism unresolved — `SRS OQ-07` / GR-053 |

### Data Storage

**This unit adds no table.** It reads `leads`, `roster_entries`, `attendance`, `leave_requests`,
`shifts` and `employees`, and writes `leads.owner` and `lead_owner_history`. `aidlc-docs/inception/
application-design/erd.md` draws table names and attribute names only and states no column type
anywhere; column design is SRS OQ-34 / GR-054. `lead_owner_history.changed_at` is stored in UTC and
shown in Dhaka time — ADR 0002.

## Constraints

- **The lock is one `SERIALIZABLE` transaction** — ADR 0010, human ruling 2026-12-22, closing GR-048
  and ADR 0004's "Left open" section. It covers read eligibility → count open leads → rank → write
  owner → write `lead_owner_history`, **and nothing else**. No HTTP call, no notice write and no
  unrelated query inside it. **The notice is written after the commit, never inside the transaction** —
  a failing notice must never roll back an assignment that already succeeded.
- **A deadlock victim answers 409.** SQL Server raises error 1205; the assignment path catches it,
  writes nothing, and answers 409 so the caller may retry. A `500` is not the answer.
- **Three callers take the one path and the one lock** — `POST /leads`, the per-minute job, and the
  check-in that releases a waiting lead. **No second implementation of the fewest-open rule.**
- **The lock's tests must run against real SQL Server.** SQLite serialises writes at the file level,
  so a concurrency test on SQLite passes with no lock at all. The test must **fail** when the isolation
  level is dropped. `SqlServerApiFactory` is skipped unless `ConnectionStrings__Sutoli` is set;
  `SqliteApiFactory` serves the fast CRUD majority.
- **Eligibility is three conditions that must all hold** — rostered for the current shift, checked in,
  not on approved leave — ADR 0005. A checked-out salesperson counts as away even mid-shift. **No
  fallback to a checked-out person — the lead waits.**
- **Only approved leave makes a person absent.** Pending, refused and cancelled never do — SRS-066.
- **The seniority gate is a filter, not a preference**: 100 pieces or more goes *only* to a senior
  salesperson. Two of the five sales staff are senior.
- **Ranking order is fixed**: fewest open leads, then the longest wait since the last lead — ADR 0005.
- **The 2-working-hour clock counts shift hours on working days only**, judged in Dhaka — ADR 0006.
  **Friday and Saturday are the weekend** — ADR 0001. A lead arriving **21:30 Thursday is due 11:30
  Sunday**.
- **Timestamps are stored UTC and judged `Asia/Dhaka`** — ADR 0002. **The clock is injected — nothing
  in a rule calls `DateTime.UtcNow`.**
- **Sign-in is set up but not connected** — ADR 0011. Every route is open, and no code reads a caller
  identity from a token claim; the caller identity is an explicit parameter.
- **Scope is per-user and per-manager-team; a record outside scope answers 404, never 403** — ADR 0003.
- **The error body is `{"errors":[{field,code,message}]}`**; a bad input answers 422 naming the bad
  fields. Never a crash or a stack trace.
- **Logs carry no password, no token and no personal data.** Every ownership change writes a
  `lead_owner_history` row — §Build item 11.
- **This unit is the critical path and is blocked on GR-027, GR-036, GR-037, GR-038, GR-049 and
  GR-053.** No developer resolves one; each waits for a human ruling.
- **Never invent a threshold, status code, role, enum or time value.** Every open answer is written as
  an id with "unresolved" — see the story files' edge-case tables and `aidlc-docs/gap-register.md`.

## Success Criteria

### Functional

- [ ] A new lead goes only to a salesperson who is rostered for the current shift, checked in and not
      on approved leave
- [ ] A lead of 100 pieces or more goes only to a senior salesperson, and a 99-piece lead may go to a
      junior
- [ ] Among eligible salespeople, fewest open leads wins; on a tie, the longest wait since the last
      lead wins
- [ ] With nobody eligible checked in the lead waits with no owner, the manager is told, and it is
      never assigned to a checked-out salesperson
- [ ] A waiting lead is given out at the next check-in by an eligible salesperson, and a check-in by an
      ineligible person does not release it
- [ ] Two leads arriving at the same moment never both pick the same salesperson on the same counts,
      and each has exactly one owner
- [ ] A lead not moved to `contacted` within 2 working hours of shift time on working days is moved to
      the next eligible salesperson and the manager is told
- [ ] A lead arriving 21:30 Thursday is due 11:30 Sunday
- [ ] The per-minute job runs every minute, is idempotent per run, and leaves a lead already moved to
      `contacted` alone
- [ ] Every ownership change writes exactly one `lead_owner_history` row, inside the same transaction
      as the owner change

### Non-Functional

- [ ] The whole assignment decision runs inside one `SERIALIZABLE` transaction, with no HTTP call, no
      notice write and no unrelated query inside it
- [ ] A deadlock victim (SQL Server error 1205) answers 409 with nothing written, never a `500`
- [ ] The notice is written after the commit, so a failing notice never rolls back an assignment
- [ ] The deadline and the eligibility reads are provable at a fixed instant through the injected
      clock; nothing in a rule calls `DateTime.UtcNow`
- [ ] Every timestamp column stores UTC and every judged date is a Dhaka date
- [ ] The scope filter runs in the data-access layer, never in an endpoint, and a record outside scope
      answers 404
- [ ] No route reads a caller identity from a token claim while auth is unconnected
- [ ] Logs hold no password, token or personal data

### Quality

- [ ] The lock's concurrency tests run against real SQL Server and fail when the isolation level is
      dropped
- [ ] Every acceptance criterion and edge case has at least one test named after it
- [ ] Every test proves a business rule — a test that would still pass with the rule deleted is deleted
- [ ] Each function's complexity is 15 or less, and duplication is under 5%
- [ ] Comments explain why, never what; no `// TODO` without a `GR-nnn`

## Bolt Suggestions

| Bolt | Type | Stories | Objective |
|---|---|---|---|
| 004-lead-assignment | Vertical slice | 015, 016, 017, 018, 019, 020, 021 | Deliver the project's key rule from the database up to the HTTP response and back down through a test: eligibility with the seniority gate, the fewest-open ranking with the longest-wait tie-break, the waiting lead released at the next check-in, the one `SERIALIZABLE` transaction the three callers share, the 2-working-hour clock judged in Dhaka, and the per-minute job that moves a stale lead on and tells the manager |

## Notes

- **This unit is the critical path, and it is blocked.** GR-027 (whether the shift times are Dhaka
  wall-clock or UTC instants), GR-036 (whether the clock starts at creation or at assignment), GR-037
  (what "next eligible" means when the next candidate is also unavailable), GR-038 (whether
  reassignment repeats indefinitely), GR-049 (the status code when nobody eligible is checked in) and
  GR-053 (the notice mechanism) all sit on its paths. No developer resolves one.
- **SRS OQ-14 / GR-048, the lock mechanism, is answered.** ADR 0010 ruled the `SERIALIZABLE`
  transaction on 2026-12-22, and story 019's criteria were corrected at source to say so. The
  mechanism is no longer open.
- **The per-minute job's trigger is still a ruling.** GR-009 names no scheduler and GR-008 leaves the
  container shape open; the intended shape is an in-process `BackgroundService` on a `PeriodicTimer`
  with one API instance in compose.
- **This unit reads two others and owns no table.** Unit 002's `leads` and unit 003's `roster_entries`,
  `attendance`, `leave_requests` and `shifts` are consumed; `leads.owner` and `lead_owner_history` are
  written. The new artifacts are the assignment service, the clock and the job.
- **Further open questions ride on this unit's criteria:** GR-023 (what makes a salesperson senior),
  GR-035 (which stages count as open), GR-039 (the tie-break for a salesperson who has never held a
  lead), GR-041 (the window the open-lead count covers), GR-047 (whether `leads.quantity` is read whole
  or per-size), GR-022 (who "the sales manager" is), GR-050 (two check-ins racing for one waiting
  lead), GR-051 (the order several waiting leads are released in), GR-028 (the roster week boundary)
  and GR-034 (whether a check-in needs a running shift's roster entry).
