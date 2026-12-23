---
id: ddd-02-technical-design
bolt: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Technical design — bolt 002-leads-and-lifecycle

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
Each section states what the design stage will
produce and which open id blocks it. No endpoint shape, column type, status code or table beyond
the sources is asserted here.

## Purpose

Turn the lead model into a design that can be implemented: which paths exist, how a stage move is
validated and recorded, how the lost reason is enforced, how the history row is appended, and how
the Bangla round-trip is preserved from saving through printing. The stack is fixed by ADR 0008 —
.NET 10 minimal API, EF Core 10, SQL Server 2022 in Docker — and ADR 0011 leaves sign-in set up but
not connected.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns two of the ten.**

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | **002-leads-and-lifecycle** — this bolt |
| `PATCH /leads/{id}/stage` | **002-leads-and-lifecycle** — this bolt |
| `POST /leave-requests` | 003-shifts-roster-leave-attendance |
| `POST /leave-requests/{id}/approve` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-in` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-out` | 003-shifts-roster-leave-attendance |
| `GET /roster?week=` | 003-shifts-roster-leave-attendance |
| `POST /roster-entries` | 003-shifts-roster-leave-attendance |
| `GET /targets/me` | 005-reports-and-targets |
| `GET /reports/leads?month=` | 005-reports-and-targets |

No version prefix on any of them. `POST /leads` runs the assignment of SRS-016 to SRS-021, which is
bolt 004's rule; the design must route the assignment through bolt 004's single path rather than
write a second one. **No read path for a lead by identifier and no path for editing quantity, sizes,
colours or deadline is named by the brief** — the design stage records that as a question and does
not invent a path.

## Data Access

The stage will design the reads and writes against `leads` and `lead_owner_history` with bolt 001's
scope filter applied in the data-access layer. Column types, keys, indexes and constraints are
GR-054. The migration is EF Core 10 against SQL Server 2022 — ADR 0008.

Blocked on: GR-018 (where a lead's money amount is recorded), GR-057 (the money numeric type),
GR-079 (the page size and default sort for the lead list).

## Transactions

The stage will state the transaction boundary for each write. **The ownership change and the history
row are written inside bolt 004's `SERIALIZABLE` assignment transaction — ADR 0004 and ADR 0010 —
and this bolt does not open a second one around them.** A stage move that does not change the owner
is an ordinary transaction; the design must say so rather than leave it implied.

The notice, when there is one, is written **after** the commit, never inside the transaction — a
failed notice must never roll back a change that already succeeded. The notice mechanism itself is
GR-053.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. The design must inject the clock
so no rule calls `DateTime.UtcNow` directly, which is what makes a boundary provable at a fixed
instant. `first_contacted_at` and `changed_at` are both UTC.

Blocked on: GR-027 (whether the display zone is Dhaka, and whether shift times are wall-clock or
UTC instants), GR-036 (whether the 2-working-hour clock starts at creation or at assignment — it
changes when a lead is due).

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`. The design stage will say how
a 422 names the bad field for a missing quantity, a missing deadline, a stage outside the five, and
a lost move with no reason — and how a record outside the caller's scope answers 404 with a body
indistinguishable from a record that does not exist.

Blocked on: GR-016 (who may create a lead), GR-049 (the status code `POST /leads` answers when
nobody eligible is checked in), GR-087 (which stage transitions are legal).

## Open Questions Blocking This Stage

- **GR-016 / SRS OQ-40** — who may create a lead is not stated, so `POST /leads`'s route check
  cannot be written.
- **GR-018 / SRS OQ-18** — where a lead's money amount is recorded; the brief names no money column.
- **GR-027** — the display zone, and whether shift times are wall-clock or UTC instants.
- **GR-035 / SRS OQ-37** — which of the five stages count as an open lead.
- **GR-036 / SRS OQ-15** — whether the 2-working-hour clock starts at lead creation or at assignment.
- **GR-047 / SRS OQ-05** — whether the 100-piece threshold reads `quantity` as a whole or a per-size
  total.
- **GR-049 / SRS OQ-13** — what `POST /leads` answers when a lead cannot be assigned.
- **GR-053 / SRS OQ-07** — how an in-app notice is stored, delivered and read.
- **GR-054** — every column type, key, index, nullability and constraint.
- **GR-057 / SRS OQ-24** — the money numeric type; ADR 0007 fixes the currency and the sign and
  explicitly does not state the type.
- **GR-058 / BRD OQ-38** — which sign form is shown.
- **GR-079 / SRS OQ-30** — the page size, its default and its maximum, and the default sort.
- **GR-087** — which stage transitions are legal.
- **SRS OQ-08** — what a next follow-up date means, who sets it, its default, and what happens when
  it passes.
- **SRS OQ-34** — the shape of the sizes and colours fields, so the server can validate them.
- **SRS OQ-38** — whether `lead_owner_history` records a reason for the change, and whether it is
  required.
- **SRS OQ-29 / GR-069** — what "printing" covers in this system, and how far Bangla reaches.
