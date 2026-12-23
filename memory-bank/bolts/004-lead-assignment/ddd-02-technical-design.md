---
id: ddd-02-technical-design
bolt: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Technical design — bolt 004-lead-assignment

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
Each section states what the design stage will
produce and which open id blocks it. No endpoint shape, column type, status code or table beyond
the sources is asserted here.

## Purpose

Turn the assignment model into a design that can be implemented: one path that three callers reach,
one `SERIALIZABLE` transaction that holds the ranking and the write together, a deadline clock that
reproduces the 21:30 Thursday → 11:30 Sunday example, and a per-minute job whose trigger is still
open. The stack is fixed by ADR 0008 — .NET 10 minimal API, EF Core 10, SQL Server 2022 in Docker —
and ADR 0011 leaves sign-in set up but not connected.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns no path of its
own** — the rule runs inside paths other bolts own, and inside the job.

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | 002-leads-and-lifecycle — **this bolt's rule runs inside it** |
| `PATCH /leads/{id}/stage` | 002-leads-and-lifecycle |
| `POST /leave-requests` | 003-shifts-roster-leave-attendance |
| `POST /leave-requests/{id}/approve` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-in` | 003-shifts-roster-leave-attendance — **this bolt's rule runs inside it** when a waiting lead is released |
| `POST /attendance/check-out` | 003-shifts-roster-leave-attendance |
| `GET /roster?week=` | 003-shifts-roster-leave-attendance |
| `POST /roster-entries` | 003-shifts-roster-leave-attendance |
| `GET /targets/me` | 005-reports-and-targets |
| `GET /reports/leads?month=` | 005-reports-and-targets |

No version prefix on any of them. **The brief names no endpoint for assignment and no override
endpoint** — `use-cases.md` §What this does not decide records that whether the owner may override an
assignment, and through which endpoint, is PENDING. The design must not invent one.

## Data Access

The stage will design the reads and writes the decision needs, with bolt 001's scope filter applied
in the data-access layer. Column types, keys, indexes and constraints are GR-054.

The design must state the **one** path that all three callers reach — `POST /leads`, the per-minute
job, and the check-in that releases a waiting lead — so there is no second implementation of the
fewest-open rule to drift. It must also keep the transaction body **short and touching only the rows
it ranks**: `SERIALIZABLE` takes range locks and deadlocks when two writers touch overlapping ranges.

## Transactions

**This is the section that decides whether the bolt is correct.**

- The assignment runs in **one `SERIALIZABLE` transaction** — ADR 0010. The read of the open-lead
  counts and the write of the new owner happen inside one lock, not as two separate steps, so a
  second transaction cannot read the same counts and act on them.
- **All three callers take this one path**: `POST /leads`, the per-minute job, and the check-in that
  releases a waiting lead. ADR 0004 requires all three to take the same lock.
- **Exactly one `lead_owner_history` row is written per assignment**, inside that transaction.
- **The notice is written after the commit**, never inside the transaction. A failed notice must
  never roll back an assignment that already succeeded.
- **A deadlock victim (error 1205) answers 409** so the caller may retry, and nothing is written.
- **The tests must run against real SQL Server.** SQLite serialises writes at the file level, so a
  concurrency test on SQLite passes with no lock at all. `SqlServerApiFactory` is skipped unless
  `ConnectionStrings__Sutoli` is set; `SqliteApiFactory` serves the fast CRUD majority. **The lock
  test must fail when the isolation level is dropped to the default** — a test that passes under both
  readings proves nothing.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. The design must inject the clock
so no rule calls `DateTime.UtcNow` directly, which is what makes the deadline provable at a fixed
instant. The weekend is Friday and Saturday — ADR 0001 — and neither day contributes any shift hours.
The two shifts are 10:00–16:00 and 16:00–22:00.

The **21:30 Thursday → 11:30 Sunday** worked example from the brief is the acceptance test of the
reading: 21:30 Thursday is outside both shifts, Friday and Saturday are the weekend, so the clock
resumes at 10:00 Sunday and the lead is due at 11:30.

Blocked on: GR-027 (whether shift times are wall-clock or UTC instants, and what the display zone
is) — under the wrong reading the worked example silently stops reproducing and every deadline test
fails in a way that looks like an off-by-one. Also blocked on GR-036 (whether the clock starts at
lead creation or at assignment) and GR-037 (what "next eligible" means).

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`. The design stage will say how
each refusal answers. **The status codes are not decided**: what `POST /leads` answers when a lead
cannot be assigned because nobody is eligible is GR-049 / SRS OQ-13, and whether a duplicate
submission answers 409 or 422 is GR-052. §Build item 8 permits both and does not say which applies.

A record outside the caller's scope answers 404 with a body indistinguishable from a record that
does not exist — ADR 0003.

## Open Questions Blocking This Stage

- **GR-008** — whether the per-minute worker is its own container or a second process inside the
  back-end container.
- **GR-009 / SRS OQ-27** — the scheduling mechanism for the per-minute job. The intended shape is an
  in-process `BackgroundService` on a `PeriodicTimer`, with one API instance in compose, but the
  trigger is **PENDING**.
- **GR-023 / SRS OQ-28** — what makes a salesperson senior; `employees.seniority`'s values are not
  enumerated.
- **GR-027** — the display zone, and whether shift times are wall-clock or UTC instants.
- **GR-035 / SRS OQ-37** — which of the five stages count as an open lead.
- **GR-036 / SRS OQ-15** — whether the 2 working hours run from lead creation or from assignment.
- **GR-037 / SRS OQ-21** — what "next eligible" means when the next person is also ineligible.
- **GR-038** — whether reassignment repeats.
- **GR-039 / SRS OQ-41** — the tie-break for someone who has never held a lead.
- **GR-047 / SRS OQ-05** — whether the 100-piece threshold reads `quantity` as a whole or per size.
- **GR-049 / SRS OQ-13** — what `POST /leads` answers when nobody eligible is checked in.
- **GR-052 / SRS OQ-12** — whether a duplicate submission answers 409 or 422.
- **GR-053 / SRS OQ-07** — the notice mechanism: stored, delivered and read, and whether it is pulled,
  polled or pushed.
- **GR-054** — every column type, key, index, nullability and constraint.
- **GR-017 / SRS OQ-17** — whether "the sales manager" is a role or a specific person.
- **SRS OQ-09** — which day a roster week starts on, which the current-shift read depends on.
- **SRS OQ-14** — the lock mechanism; ADR 0010 answers it with `SERIALIZABLE`.
- **SRS OQ-32** — whether a check-in requires a roster entry for the running shift.
- **BRD OQ-21** — in what order several waiting leads are given out when several eligible people
  check in.
- **ERD open question 3** — whether a lead has a next-owner column or the next eligible salesperson is
  computed each time.
- **ERD open question 4** — what exactly the "wait since last lead" timestamp is.
- **ERD open question 13** — whether `notifications` needs a read or seen state.
