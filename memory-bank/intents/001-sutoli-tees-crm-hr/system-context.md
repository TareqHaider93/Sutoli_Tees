---
intent: 001-sutoli-tees-crm-hr
phase: inception
status: context-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Sutoli Tees CRM and HR — System Context

## System Overview

The HR and CRM back end and front end for Sutoli Tees, a T-shirt manufacturer. It is one API
container, one Angular front end served by nginx from the same origin, and one SQL Server
container — plus a per-minute background job that runs in the API process.

The system does four things. It **captures the enquiry** — quantity, sizes, colours and deadline —
and moves it through five stages, so a lead no longer lives in a group chat. It **knows who is at
work** — the two shifts, a weekly roster, leave in working days, check-in and check-out — so
eligibility is evidence rather than a guess. It **assigns each new lead inside a lock** to a
salesperson who is rostered, checked in and not on approved leave, with a seniority gate for
orders of 100 pieces or more, and never lets one sit uncontacted past 2 working hours. And it
**reports what happened** — won, open and lost per salesperson with first-contact speed, and each
salesperson's own won revenue against their own monthly target, in taka.

## Actors

| Actor | Role | What they do | What they cannot |
|---|---|---|---|
| **Owner** | `owner` | Keeps employee records with role, seniority and login; creates customers | Whether they see every record or are scoped like everyone else — **GR-013** |
| **Sales manager** | `sales manager` | Reads the roster and the report for their team; is told when a lead waits or moves | What defines their "team" — **GR-014** |
| **Salesperson** | `salesperson` | Works their own leads through the stages; checks in and out; reads their own target | Read a colleague's lead — the server answers 404 |
| **Operator** | `operator` | Checks in and out; reads the roster for their own shifts | Which actions the role may take at all — **GR-012** |
| **Per-minute job** | system | Finds leads past their 2-working-hour deadline, moves each to the next eligible salesperson, tells the manager | Its scheduling mechanism — **GR-009, GR-008** |

**Sign-in is set up but not connected** ([ADR 0011](../../../../docs/adr/0011-auth-deferred.md)).
Every route is open and answers without a token, so all four developers can build every endpoint.
No code may read a caller identity from a token claim until the connecting commit lands.

## External systems

| System | Direction | Purpose | Risk |
|---|---|---|---|
| **Browser** | in | The six surfaces. Same origin, so no CORS and no token handling in JavaScript | Low |
| **SQL Server 2022** | both | The ten tables. The assignment lock is a SQL Server isolation level | The lock's tests must run here, not on SQLite |
| **Clock** | in | Injected. Nothing in a rule calls the system time directly | The 21:30 Thursday case is provable only at a fixed instant |

**No external integration exists.** No email, no SMS, no payment, no accounting, no stock — the
brief excludes point of sale, stock, online shop, accounting and commissions, and every notice is
in-app.

## Bounded contexts

| Context | Responsibility | Unit |
|---|---|---|
| **Access & Reference** | Employees with role, seniority and login; customers and their history; the per-user scope and the 404 rule | 001 |
| **Leads** | The enquiry, its five stages, the lost reason, the ownership history, Bangla round-trip | 002 |
| **Workforce** | Shifts, the weekly roster and its two refusals, leave in working days, check-in and check-out | 003 |
| **Assignment** | Eligibility, the seniority gate, fewest-open with the tie-break, the waiting lead, the lock, the 2-hour clock, the per-minute job | 004 |
| **Reporting** | Won/open/lost per salesperson, first-contact speed, the monthly target against won revenue in taka | 005 |
| **Surfaces** | The six screens and the browser tests | 006 |

Assignment is a separate context from Leads and from Workforce, but it **reads both and owns
neither**. It reads Workforce for eligibility — rostered, checked in, not on approved leave — and
it reads Leads for the open-lead counts and writes the owner back. It does not own a shift, a
leave request or a lead's stage.

## Integration points

| Integration | Type | Protocol |
|---|---|---|
| `POST /leads` | API | REST — assigns inside the lock, or leaves the lead waiting |
| `PATCH /leads/{id}/stage` | API | REST |
| `POST /leave-requests`, `POST /leave-requests/{id}/approve` | API | REST |
| `POST /attendance/check-in`, `POST /attendance/check-out` | API | REST — check-in releases a waiting lead through the same lock |
| `GET /roster?week=`, `POST /roster-entries` | API | REST |
| `GET /targets/me`, `GET /reports/leads?month=` | API | REST |
| `GET /health`, `/swagger` | API | REST |
| The per-minute job | in-process | `BackgroundService` on a `PeriodicTimer`, one API instance in compose — **trigger PENDING, GR-009** |
| `SutoliTeesDbContext` | DB | EF Core 10 over SQL Server 2022 |

**No version prefix.** The API owns the root paths, so every screen route lives under `/app` to
avoid colliding with them.

## The request flow that matters

`aidlc-docs/inception/application-design/sequence.md` draws requirement 9 from the click to the
database and the notification. The shape, in one paragraph:

The browser posts a lead. The API hands it to the assignment service, which opens a
`SERIALIZABLE` transaction and, in one unit of work, reads who is eligible, counts their open
leads, ranks them, writes the owner and writes a `lead_owner_history` row. If the quantity is 100
pieces or more, only senior salespeople remain. If nobody is eligible, the lead is left waiting
and the manager is told. **The notice is written after the commit, never inside it** — a notice
that fails must never roll back an assignment that already succeeded. A deadlock victim answers
409 and nothing is written.

## Constraints

- **The lock is real, and SQLite would hide it.** The concurrency tests must run against SQL
  Server, and must fail when the isolation level is dropped.
- **Scope is applied in the data-access layer**, never in an endpoint, so a query that forgot its
  scope cannot be written outside it.
- **A record outside scope answers 404, never 403.** The response must not reveal that it exists.
- **Time is UTC in storage and Dhaka in judgement.** Friday and Saturday are the weekend.
- **The clock is injected.** Nothing in a rule calls `DateTime.UtcNow`.
- **One origin.** nginx serves the SPA and proxies the API's own paths.
- **Logs carry no password, no token and no personal data.**
- **The brief's demo must replay on a fresh clone.** The seed is the demo's evidence.

## What this context does not decide

Every row is a `GR-nnn` in `aidlc-docs/gap-register.md`. The seven that block the key rule are
listed in `requirements.md`; the full 81 open rows are in the register. A blank is not permission
to pick a value.
