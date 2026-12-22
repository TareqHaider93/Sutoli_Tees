# Data Stack

## The database

SQL Server 2022 in Docker, reached through Entity Framework Core 10.0.16. The provider is
`Microsoft.EntityFrameworkCore.SqlServer`.

**Why SQL Server and not the alternatives.** It is the database this stack supports best — EF
Core's first-party provider. `date` is a first-class type, which the roster, the leave counting
and the report month boundaries all depend on. And the assignment lock is a SQL Server isolation
level, so the database and the lock are answered together. The full reason `instructions.md`
§Build item 3 demands is written under **SRS-078** in `aidlc-docs/srs.md` §9.
See [ADR 0008](../../../docs/adr/0008-stack-and-database.md).

## The tables

The brief's tech-spec table names exactly ten. The SRS may add a column to one of them; it may
not add an eleventh without saying why.

| Table | Carries |
|---|---|
| `customers` | The client, with their name in Bangla or English |
| `leads` | The enquiry — quantity, sizes, colours, deadline, stage, owner, next follow-up date |
| `lead_owner_history` | Every ownership change: the lead, the new owner, the moment, the reason |
| `employees` | Role, seniority, login, and the monthly target |
| `shifts` | The two shifts — 10:00–16:00 and 16:00–22:00 |
| `roster_entries` | Who works which day and which shift |
| `leave_requests` | The request, its state, and the working days it covers |
| `attendance` | Check-in and check-out moments |
| `targets` | The monthly target per salesperson |
| `notifications` | The in-app notice — **mechanism PENDING, GR-053** |

There is **no orders table**. The brief's `You decide` item asked whether the target counts won
leads or confirmed orders; a human ruled **won leads** on 2026-12-22, and one reason was that a
confirmed order has nowhere to live in this design. See `aidlc-docs/srs.md` §11.

## Time

- **Stored in UTC.** Every timestamp column is UTC.
- **Judged in Dhaka (UTC+6).** A deadline, a working day, a month boundary and a roster date are
  all decided against the Dhaka date, not the server's.
- **Displayed in the company's zone.** The front end shows Dhaka.
- **The clock is injected.** Nothing in the domain calls `DateTime.UtcNow`. The 21:30 Thursday →
  11:30 Sunday case is provable at a fixed instant, not at "now".

See [ADR 0002](../../../docs/adr/0002-dhaka-time-for-judging.md).

## Dates and the working-day calendar

**Friday and Saturday are the weekend.** Sunday is a working day. This is not a library default
and it is not configurable — it is the brief's own rule, and the leave count and the 2-working-hour
deadline both depend on it. Counting a leave request's days, or advancing the deadline clock, uses
the project's own calendar. See [ADR 0001](../../../docs/adr/0001-working-days-and-weekend.md).

## Migrations

- Migrations live in `src/api/SutoliTees/Data/Migrations/`, generated from the model.
- The container applies them at start. `make migrate` runs `dotnet ef database update` for a
  developer who wants it by hand.
- `dotnet-ef` 10.0.16 is pinned in `.config/dotnet-tools.json`, so a fresh clone needs
  `dotnet tool restore` — which the `sdk` Dockerfile stage already runs — and nothing else.
- **A migration is committed with the model change that needs it**, never separately.
- The design-time factory and the migrations are excluded from coverage by
  `coverlet.runsettings`. They are machine-written from the model and are proven by running them
  against a real database; counting them would report a number that says nothing about the code
  a reviewer reads.

## Seed data

The seed lives in `src/api/SutoliTees/Data/Seed/` and must make the brief's demo replayable from
a fresh clone: 5 sales staff (2 senior), 6 print operators, the two shifts, a roster week, a
senior salesperson on approved leave, and a 300-piece lead.

**The seed is the demo's evidence.** If the demo cannot replay on a fresh clone, the seed is
wrong, not the demo.

## The assignment lock

The lock is a **`SERIALIZABLE` transaction**, ruled by a human on 2026-12-22 and recorded in
[ADR 0010](../../../docs/adr/0010-serializable-assignment-lock.md). It covers the whole decision
as one unit of work — read eligibility, count open leads, rank, write the owner, write the
history row — and nothing else.

- **No HTTP call and no unrelated query runs inside it.** SQL Server's range locks can escalate
  and deadlock when two writers touch overlapping ranges, so the body stays short and touches
  only the rows it ranks.
- **The notice is written after the commit**, never inside the transaction. A failed notice must
  never roll back an assignment that already succeeded.
- **A deadlock victim (error 1205) answers 409**, so the caller may retry. Nothing is written.
- **Three callers take this one path**: `POST /leads`, the per-minute job, and the check-in that
  releases a waiting lead. There is no second implementation of the fewest-open rule to drift.

## The SQLite trap

**SQLite serialises writes at the file level, so a concurrency test on SQLite passes even with
no lock at all.** Story 019 and the per-minute job's tests must run against real SQL Server.

`src/tests/SutoliTees.Api.Tests/` therefore carries two fixtures:

| Fixture | Used for | Skipped when |
|---|---|---|
| `SqliteApiFactory` | CRUD, validation, the 422 and 404 contracts — the fast majority | never |
| `SqlServerApiFactory` | The lock, the job, and any concurrency test | `ConnectionStrings__Sutoli` is unset |

The schema under SQLite is built from the model with `EnsureCreated()`, not from the migrations —
the migrations are SQL Server's and SQLite does not read them. Both are built from the same model,
so they cannot describe different tables.

## What this data stack is not

- **No tenant column.** The sibling project scopes every row by `ClientCompanyId` because it has
  client companies. This project has none; scope is per-user and per-manager-team, applied in
  the data-access layer. See [ADR 0003](../../../docs/adr/0003-ownership-scope-and-404.md).
- **No idempotency key and no unique index for one.** Not a requirement of this brief.
- **No money type yet.** `ADR 0007` fixes the currency and the sign and explicitly leaves the
  numeric type undecided — **GR-057**.

## Source

`aidlc-docs/srs.md` §9 for the table and column clauses, `aidlc-docs/inception/application-design/erd.md`
for the diagram, `docs/adr/0001`, `0002`, `0003`, `0007`, `0008` and `0010`, and
`project-2-sutoli-tees.md` §Tech specs for the ten table names.
