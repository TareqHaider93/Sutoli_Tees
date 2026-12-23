---
id: ddd-02-technical-design
bolt: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Technical design — bolt 005-reports-and-targets

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
Each section states what the design stage will
produce and which open id blocks it. No endpoint shape, column type, status code or table beyond
the sources is asserted here.

## Purpose

Turn the two reads into a design that can be implemented: how a per-salesperson count includes a
person with no leads, how a first-contact speed leaves a never-contacted lead visible with no
figure, how a money amount is carried and rendered, and how the scope rule applies to both paths.
The stack is fixed by ADR 0008 — .NET 10 minimal API, EF Core 10, SQL Server 2022 in Docker — and
ADR 0011 leaves sign-in set up but not connected.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns two of the ten.**

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | 002-leads-and-lifecycle |
| `PATCH /leads/{id}/stage` | 002-leads-and-lifecycle |
| `POST /leave-requests` | 003-shifts-roster-leave-attendance |
| `POST /leave-requests/{id}/approve` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-in` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-out` | 003-shifts-roster-leave-attendance |
| `GET /roster?week=` | 003-shifts-roster-leave-attendance |
| `POST /roster-entries` | 003-shifts-roster-leave-attendance |
| `GET /targets/me` | **005-reports-and-targets** — this bolt |
| `GET /reports/leads?month=` | **005-reports-and-targets** — this bolt |

No version prefix on either. The **format and default of `month=`** is ERD open question 7 — the
design records it as a question and does not invent a format. The design must also state that no
path exists for reading another person's target: `GET /targets/me` reads only the caller's own, and a
colleague's target or revenue answers 404.

## Data Access

The stage will design the reads against `targets`, `leads` and `employees`, with bolt 001's scope
filter applied in the data-access layer. Column types, keys, indexes and constraints are GR-054. The
migration is EF Core 10 against SQL Server 2022 — ADR 0008; `date` is a first-class type in SQL
Server, which the month boundary depends on.

The design must state that a **left join, not an inner join**, produces the report: a salesperson
with no leads in the month must appear with zeros, and a lead never moved to `contacted` must appear
with no speed figure.

Blocked on: GR-018 (where a lead's money amount is recorded), GR-035 (which stages count as open),
GR-079 (the page size and default sort, if the report's rows can grow).

## Transactions

The stage will state the transaction boundary for each operation. **Both paths here are reads**, so
the design must say so plainly and must not open a write transaction — and must not take bolt 004's
`SERIALIZABLE` lock, which belongs to the assignment path alone. A read that took the assignment lock
would make the report contend with assignment for no reason.

The one write this bolt may need is the seed's target rows, which are part of the migration and seed
commit rather than a request path.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. The design must inject the clock
so no rule calls `DateTime.UtcNow` directly, which is what makes the month boundary provable at a
fixed instant. "The current month" is what `GET /targets/me` returns, so the boundary decides which
target row is read.

Blocked on: GR-027 (the display zone, and whether shift times are wall-clock or UTC instants),
GR-029/GR-030 (the month boundary and the `month=` format — SRS OQ-10, ERD open question 9). **The
report and the target must use the same boundary**, or the two screens disagree about which month it
is. Also blocked on GR-071 (the first-contact speed's unit and start point).

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`. The design stage will say how
a malformed `month=` answers — as a 422 naming the field — and how a record outside the caller's
scope answers 404 with a body indistinguishable from a record that does not exist (ADR 0003).

Blocked on: GR-012 (which roles may read the report), GR-014 (what defines a manager's team).

## Open Questions Blocking This Stage

- **GR-012 / SRS OQ-25** — which roles may read the report, so the route check cannot be written.
- **GR-014 / BRD OQ-27** — what defines a "team", so the manager-scoped report cannot be drawn.
- **GR-018 / SRS OQ-18** — where a lead's money amount is recorded; the brief names no money column.
- **GR-027** — the display zone, and whether shift times are wall-clock or UTC instants.
- **GR-029 / GR-030** — the month boundary for the report and for the target, and the `month=` format
  (SRS OQ-10, ERD open questions 7 and 9).
- **GR-035 / SRS OQ-37** — which of the five stages count as an open lead.
- **GR-054** — every column type, key, index, nullability and constraint.
- **GR-057 / SRS OQ-24** — the money numeric type; ADR 0007 fixes the currency and the sign and
  explicitly does not state the type.
- **GR-058 / BRD OQ-38** — which sign form is shown.
- **GR-071 / SRS OQ-33** — the first-contact speed's unit and start point: from creation or from
  assignment.
- **GR-072** — whether won revenue counts won leads or confirmed orders. **The brief's single
  "You decide" item, and a human answers it with its reason in the SRS. Do not build against either
  reading.**
- **GR-079 / SRS OQ-30** — the page size and default sort, if any list here can grow.
- **SRS OQ-20 / ERD open question 6** — how "a monthly target on the employee record" is shaped: one
  row per employee per month, or one row holding the current month.
- **ERD open question 11** — where the won-revenue amount lives, on `leads` as a value or on a
  separate line.
