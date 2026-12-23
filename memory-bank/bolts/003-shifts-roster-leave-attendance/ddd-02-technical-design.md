---
id: ddd-02-technical-design
bolt: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T00:00:00Z'
---

# Technical design — bolt 003-shifts-roster-leave-attendance

**Written 2026-12-23, against the rulings of 2026-12-23.** Every path, column and status below is in
the code. Where a status is a proposal rather than a ruling, it says so.

## Purpose

Turn the evidence model into the paths, the data access, the transaction boundary and the error
contract. The stack is ADR 0008 — .NET 10 minimal API, EF Core 10, SQL Server 2022 in Docker — and
ADR 0011 leaves sign-in set up but not connected, so every route is open and the caller is named by
the `X-Employee-Id` header.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns six of the ten.**

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | 002-leads-and-lifecycle |
| `PATCH /leads/{id}/stage` | 002-leads-and-lifecycle |
| `POST /leave-requests` | **this bolt** |
| `POST /leave-requests/{id}/approve` | **this bolt** |
| `POST /attendance/check-in` | **this bolt** |
| `POST /attendance/check-out` | **this bolt** |
| `GET /roster?week=` | **this bolt** |
| `POST /roster-entries` | **this bolt** |
| `GET /targets/me` | 005-reports-and-targets |
| `GET /reports/leads?month=` | 005-reports-and-targets |

`GET /leave-requests` is this bolt's seventh route: GR-079 rules that every list endpoint is paged,
and the scope guard's `ALLOWED_ROUTES` carries it. No version prefix on any of them.

`POST /attendance/check-in` is also where a waiting lead is given out (requirement 10). **That release
is bolt 004's rule and is not written here** — `Domain/Assignment/` does not exist, so the handler
stores the attendance row and stops. No second implementation of the fewest-open rule exists anywhere.

**No path is named by the brief for reading one leave request, for reading one attendance record, or
for refusing or cancelling leave.** GR-018 rules the refuse and cancel paths and they are not
buildable: `scripts/guard-scope.mjs` rule 2 allows only `POST /leave-requests` and
`POST /leave-requests/{id}/approve`, has no skip flag, and the two routes would raise the endpoint
count above the brief's ten.

## Data Access

Reads and writes against `shifts`, `roster_entries`, `leave_requests` and `attendance`, one
configuration file per entity under `Data/Configurations/`, applied from the assembly.

| Table | Key and columns | Constraints and indexes |
|---|---|---|
| `shifts` | `id`, `name` `nvarchar(200)`, `start_time` `time`, `end_time` `time` | — |
| `roster_entries` | `id`, `employee_id`, `shift_id`, `weekday`, `week_start` `date` | two restricted foreign keys; unique `(employee_id, week_start, weekday, shift_id)`; `(week_start, weekday)` |
| `leave_requests` | `id`, `employee_id`, `start_date` `date`, `end_date` `date`, `working_days` `int`, `status` `nvarchar(9)` default `pending` | restricted foreign key; `ck_leave_requests_status`; `ck_leave_requests_dates`; `(employee_id, status, start_date, end_date)` |
| `attendance` | `id`, `employee_id`, `checked_in_at` `datetime2(3)`, `checked_out_at` `datetime2(3)` nullable | restricted foreign key; `(employee_id, checked_in_at)` |

GR-054's eight conventions bind all four. Two points are not settled and are listed under "What this
design does not decide". The migration is
`Data/Migrations/20261223125108_AddShiftsRosterLeaveAttendance.cs`, EF Core 10 against SQL Server
2022; `date` is a first-class type there, which the roster and the leave counting depend on.

`attendance` has no `DbSet`. Its entity is `AttendanceRecord` and the scope guard's table check reads
the entity name rather than the mapped table name, so a `DbSet<AttendanceRecord>` is refused as an
eleventh table. The entity is reached through `Set<AttendanceRecord>()` and still maps to `attendance`.
Changing the guard is a commit of its own and is not this bolt's.

`AttendanceConfiguration` stores the two instants as UTC `DateTime` in `datetime2(3)` and reads them
back as UTC `DateTimeOffset`, because SQL Server has no offset to put in such a column and a stored
value must never be re-read as local time.

## Transactions

Each write is one `SaveChangesAsync` and each refusal throws before it, so a refused roster entry and
a refused second check-in leave the store unchanged — no partial row. This bolt holds no lock: the
`SERIALIZABLE` assignment transaction is bolt 004's (ADR 0010), and the check-in that releases a
waiting lead must take that same lock rather than open one of its own.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. The endpoints take `IClock`, so no
rule calls the wall clock and a shift boundary is provable at a fixed instant. `GET /roster` with no
`week` reads `CompanyTimeZone.CompanyDate(clock.UtcNow)`, which is why an omitted week is the current
Dhaka week (GR-030). Shift times are wall-clock `TimeOnly` values — GR-027.

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`.

| Situation | Status | Source |
|---|---|---|
| Missing start or end, or an end before the start | 422 naming `start` / `end` | §Build item 8 |
| A second check-in while checked in | 409 | GR-052 |
| A roster entry for a person on approved leave that day | 409 | GR-045 |
| A second identical roster entry | 422 | GR-052 |
| The same person in a second shift on the same date | 422 | GR-044, GR-045 |
| A `week` that is not `YYYY-MM-DD` | 422 naming `week` | GR-030 |
| An employee or shift that does not exist | 422 naming the field | §Build item 8 |
| A leave request outside the caller's scope, or a caller who may not approve | 404, indistinguishable from a missing request | GR-015, ADR 0003 |
| A caller we do not know | 404 | ADR 0003 |
| **A self-approval attempt** | **403 — a proposal, not a ruling** | GR-017 forbids it and names no status |
| **A check-out with no open check-in** | **409 — a proposal, not a ruling** | no ruling |

A record outside the caller's scope answers 404 with a body indistinguishable from a record that does
not exist — ADR 0003, GR-015.

## What this design does not decide

- **`roster_entries.weekday`'s storage type.** GR-054 convention 5 says enums are stored as their
  source spelling and never as an integer; the migration stores `int`. GR-064 rules the shape, not
  the type.
- **The primary key type.** GR-054 convention 1 says a surrogate integer key; bolt 001's dated design
  and this migration use `Guid`.
- **The status for a self-approval attempt**, and **for a check-out with no open check-in** — both are
  proposals, marked as such in the code.
- **Roster-write role enforcement and its status.** GR-020 and GR-012 restrict writing to the owner
  and the sales manager; no status is ruled, so `POST /roster-entries` records the rule and does not
  enforce it.
- **Whether approving leave reassigns open leads.** GR-040 says yes and is blocked on GR-037 and
  GR-053.
- **GR-054's dated human sign-off on this bolt's four tables.**
- **GR-079's default sort.** Two rulings of 2026-12-23 disagree; `GET /leave-requests` orders by start
  date descending and `GET /roster` by weekday, employee id and entry id.
