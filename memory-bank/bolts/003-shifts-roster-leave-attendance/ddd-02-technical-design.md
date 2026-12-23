---
id: ddd-02-technical-design
bolt: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Technical design — bolt 003-shifts-roster-leave-attendance

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
Each section states what the design stage will
produce and which open id blocks it. No endpoint shape, column type, status code or table beyond
the sources is asserted here.

## Purpose

Turn the evidence model into a design that can be implemented: which paths exist, how the "at work"
decision is computed once and read by bolt 004, how the working-day count excludes Friday and
Saturday, and how each refusal leaves the store unchanged. The stack is fixed by ADR 0008 — .NET 10
minimal API, EF Core 10, SQL Server 2022 in Docker — and ADR 0011 leaves sign-in set up but not
connected.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns six of the ten.**

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | 002-leads-and-lifecycle |
| `PATCH /leads/{id}/stage` | 002-leads-and-lifecycle |
| `POST /leave-requests` | **003-shifts-roster-leave-attendance** — this bolt |
| `POST /leave-requests/{id}/approve` | **003-shifts-roster-leave-attendance** — this bolt |
| `POST /attendance/check-in` | **003-shifts-roster-leave-attendance** — this bolt |
| `POST /attendance/check-out` | **003-shifts-roster-leave-attendance** — this bolt |
| `GET /roster?week=` | **003-shifts-roster-leave-attendance** — this bolt |
| `POST /roster-entries` | **003-shifts-roster-leave-attendance** — this bolt |
| `GET /targets/me` | 005-reports-and-targets |
| `GET /reports/leads?month=` | 005-reports-and-targets |

No version prefix on any of them. `POST /attendance/check-in` is also where a waiting lead is given
out (requirement 10) — **that release is bolt 004's rule**, and the design must route it through
bolt 004's single assignment path rather than write a second one. **No path is named by the brief for
reading a leave request, for reading an attendance record, or for cancelling or refusing leave**
(`use-cases.md` §What this does not decide) — the design records that as a question and does not
invent a path.

## Data Access

The stage will design the reads and writes against `shifts`, `roster_entries`, `leave_requests` and
`attendance` with bolt 001's scope filter applied in the data-access layer. Column types, keys,
indexes and constraints are GR-054. The migration is EF Core 10 against SQL Server 2022 — ADR 0008;
`date` is a first-class type in SQL Server, which the roster and the leave counting depend on.

Blocked on: GR-044 (what "two shifts at the same time" means, so the conflict check can be written),
SRS OQ-09 (which day a roster week starts on), ERD open question 8 (whether `roster_entries` stores
a calendar date or a weekday plus week).

## Transactions

The stage will state the transaction boundary for each write. A refused roster entry must leave the
store unchanged — no partial entry — and a second check-in must store no second attendance record, so
the design must say how each refusal is a whole-transaction rejection. This bolt holds no lock; the
`SERIALIZABLE` assignment transaction is bolt 004's (ADR 0010). The check-in that releases a waiting
lead takes that same lock, so the design must call bolt 004's path rather than open a transaction of
its own around the release.

The notice, when there is one, is written **after** the commit, never inside the transaction. The
notice mechanism itself is GR-053.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. The design must inject the clock
so no rule calls `DateTime.UtcNow` directly, which is what makes a shift boundary provable at a
fixed instant. The weekend is Friday and Saturday — ADR 0001 — and the working-day count excludes
both.

Blocked on: GR-027 (whether shift times are wall-clock or UTC instants, and what the display zone
is). This is the single most consequential open id here: the 21:30 Thursday → 11:30 Sunday worked
example silently stops reproducing under the wrong reading, and every deadline test then fails in a
way that looks like an off-by-one.

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`. The design stage will say how
a 422 names the bad field for a leave request whose end precedes its start, and how a refusal
answers. **The status codes are not decided**: with what status the roster refuses an entry is
GR-045, and whether a duplicate submission — a second check-in, a second identical roster entry —
answers 409 or 422 is GR-052. §Build item 8 permits both and does not say which applies.

A record outside the caller's scope answers 404 with a body indistinguishable from a record that
does not exist — ADR 0003.

## Open Questions Blocking This Stage

- **GR-012 / SRS OQ-25** — which actions each of the four roles may take, so the route checks and the
  roster's read scope cannot be written. Whether a salesperson or an operator may read the whole
  roster is PENDING in `use-cases.md`.
- **GR-027** — the display zone, and whether shift times are wall-clock or UTC instants.
- **GR-044 / SRS OQ-11** — what "two shifts at the same time" means, so the conflict rule can be
  written.
- **GR-045 / BRD OQ-33** — with what status the roster refuses an entry — 422, 409 or 403.
- **GR-052 / SRS OQ-12** — whether a duplicate submission answers 409 or 422.
- **GR-054** — every column type, key, index, nullability and constraint.
- **GR-079 / SRS OQ-30** — the page size and default sort, if any list here can grow.
- **SRS OQ-09** — which day a roster week starts on, given Friday and Saturday are the weekend.
- **SRS OQ-31** — whether approving leave reassigns that person's open leads.
- **BRD OQ-30** — who approves a leave request, and whether a person may approve their own.
- **BRD OQ-31** — which leave states exist beyond the four the module rules name.
- **BRD OQ-32** — whether an employee may check in when not rostered for a shift that is running now.
- **BRD OQ-33** — the roster refusal's status code (same question as GR-045).
- **ERD open question 7** — the format and default of `GET /roster?week=`.
- **ERD open question 8** — whether `roster_entries` stores a calendar date or a weekday plus week.
