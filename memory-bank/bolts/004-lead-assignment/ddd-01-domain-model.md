---
id: ddd-01-domain-model
bolt: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Domain model — bolt 004-lead-assignment

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
This file carries the headings the model stage
will fill and, under each, what that stage must produce. No entity, attribute, table, endpoint,
test name or number below is invented; where a value is open it names its `GR-nnn` / `SRS OQ-nn`.

## Purpose

State the assignment decision as a model: who is eligible, what the seniority gate does, how the
ranking and the tie-break order two eligible people, what a waiting lead is, and what the
2-working-hour clock measures. The sources are `aidlc-docs/inception/application-design/erd.md`,
`aidlc-docs/srs.md` and `aidlc-docs/inception/application-design/uml.md`; the ERD names tables and
attribute names only and states no type anywhere, so **no column type, key, index, nullability or
constraint is decided by the sources** — GR-054 owns the column design.

**This bolt adds no table.** It reads `employees`, `shifts`, `roster_entries`, `leave_requests` and
`attendance` from bolts 001 and 003, reads and writes `leads` and appends `lead_owner_history` from
bolt 002, and writes `notifications` — one of the ten. There is no eleventh table.

## Bounded Contexts

The table will name the contexts this bolt touches and what each is responsible for. The source does
not draw bounded contexts, so the stage must argue them from `erd.md`'s ten tables and state that
the assignment decision belongs to exactly one of them — three callers must reach one implementation.

| Context | Responsibility | In this bolt |
|---|---|---|
| — to be written at the model stage | — | — |

Blocked on: GR-037 (what "next eligible" means), GR-035 (which stages count as open).

## Entities

A subsection per entity this bolt touches, carrying only the attributes `erd.md` states:

- **`leads`** — read `stage`, `quantity`; write the owner. The owner is a relationship the ERD
  draws (`employees` — `leads`, one owner per lead). Whether the lead carries a **next owner**
  column, or the next eligible salesperson is computed each time, is ERD open question 3 — this
  stage must not invent the column.
- **`lead_owner_history`** — append `changed_at` (stored in UTC, shown in Dhaka time). Exactly one
  row is written per assignment, never two.
- **`employees`** — read `role` and `seniority`. The seniority values are not enumerated — SRS OQ-28
  / GR-023.
- **`notifications`** — `in_app_notice` (in-app only, no other channel), `read_at` (`~` not stated in
  the brief). Whether the row needs a read or seen state at all is ERD open question 13.

No attribute beyond those is added.

## Value Objects

The stage will name the value objects the model needs — the eligibility verdict, the open-lead count
and the "wait since last lead" figure, at minimum. Each is a value the rule ranks on, so each must
state its source and its open id rather than invent a definition:

- **Open-lead count** — which of the five stages count as open is GR-035 / SRS OQ-37.
- **Wait since last lead** — whether it is the last assignment time or the last lead closed time is
  ERD open question 4, and what it means for someone who has never held a lead is GR-039 / SRS OQ-41.
- **The 100-piece threshold** — whether it reads `leads.quantity` as a whole or a per-size total is
  GR-047 / SRS OQ-05.
- **The 2-working-hour deadline** — where the clock starts is GR-036 / SRS OQ-15.

## Domain Services

The stage will name the services that hold a rule which is not an entity's own: the eligibility
check, the seniority gate, the ranking, the waiting-lead release, and the deadline clock. The
eligibility check **reads bolt 003's single "at work" decision** rather than re-deriving it — rostered
for the current shift, checked in, and not on approved leave.

Blocked on: GR-037 (what "next eligible" means), GR-038 (whether reassignment repeats), GR-023
(what makes a salesperson senior), GR-035 (which stages count as open), GR-039 (the tie-break for
someone who never held a lead), GR-047 (the 100-piece threshold's shape).

## Domain Events

This is the one bolt where an event is named by the sources: requirements 9, 10 and 11 each say an
**in-app notice** — to the salesperson who receives a lead, and to the sales manager when a lead
waits or passes its deadline. `erd.md` names `notifications.in_app_notice` and `architecture.md`
adds no channel.

Blocked on: GR-053 / SRS OQ-07 — how a notice is stored, delivered and read, and whether it is
pulled, polled or pushed. Whether "the sales manager" is a role or a specific person is SRS OQ-17 /
GR-017. **The notice is written after the commit, never inside the transaction.**

## Repository Interfaces

The stage will write the read and write interfaces this bolt needs, with bolt 001's scope filter
applied. The brief names no path for assignment itself: the rule runs inside `POST /leads`
(bolt 002's path), inside `POST /attendance/check-in` (bolt 003's path) when a waiting lead is
released, and inside the per-minute job. The interfaces must make the single implementation reachable
from all three, so there is no second copy of the fewest-open rule to drift.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| — to be written at the model stage | — | — |

The stage fills this from the brief, `instructions.md` and the seven stories. Every row's "Not"
column exists to stop a near-miss word being used as if it were the same thing — for example
"eligible" is not "available", "waiting" is not "unassigned", and "open lead" is not yet a term with
a definition (GR-035).

## Invariants Carried Forward

The stage will list the invariants that must survive into design and implementation:

- A lead has exactly one owner and never two.
- A lead is never given to an ineligible person, and never to a salesperson who has checked out —
  a checked-out salesperson counts as away even mid-shift.
- A lead of 100 pieces or more goes only to a senior salesperson; if the only eligible salesperson is
  junior, the lead **waits** rather than being assigned to an ineligible person.
- A lead of 99 pieces may go to a junior salesperson, because the gate applies from 100.
- Among eligible salespeople, the fewest open leads wins; on a tie, the longest wait since the last
  lead wins.
- A salesperson who receives a lead has that lead included in their open-lead count afterwards, so
  the next lead sees the updated figure.
- Only approved leave disqualifies — a pending, refused or cancelled leave request does not.
- A waiting lead is given out when an **eligible** salesperson checks in; a check-in by someone
  ineligible does not release it.
- More than one waiting lead and more than one eligible check-in gives the leads out in a
  deterministic order — BRD OQ-21 leaves the order open.
- Exactly one `lead_owner_history` row is written per assignment, never two.
- The 2-working-hour clock counts **only shift hours on working days**: nothing outside 10:00–16:00
  and 16:00–22:00 counts, and Friday and Saturday contribute no shift hours — ADR 0001, ADR 0006.
- Dates and deadlines are judged in Dhaka time (UTC+6) — ADR 0002.
- A lead moved to `contacted` before its deadline is left alone by the job; a lead already moved by
  an earlier run is not moved a second time, so the job is idempotent per run.

Blocked on: GR-023 (what makes a salesperson senior), GR-027 (shift times wall-clock or UTC
instants), GR-035 (which stages count as open), GR-036 (where the clock starts), GR-037 (what "next
eligible" means), GR-038 (whether reassignment repeats), GR-039 (the tie-break for someone who never
held a lead), GR-047 (the 100-piece threshold's shape), GR-049 (the status code when nobody eligible
is checked in), GR-053 (the notice mechanism).
