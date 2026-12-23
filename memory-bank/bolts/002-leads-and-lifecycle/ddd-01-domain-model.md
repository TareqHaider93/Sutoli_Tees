---
id: ddd-01-domain-model
bolt: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Domain model — bolt 002-leads-and-lifecycle

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
This file carries the headings the model stage
will fill and, under each, what that stage must produce. No entity, attribute, table, endpoint,
test name or number below is invented; where a value is open it names its `GR-nnn` / `SRS OQ-nn`.

## Purpose

State the lead and its lifecycle as a model: what a lead carries, which stages exist, when a reason
is required, and what an ownership change leaves behind. The sources are
`aidlc-docs/inception/application-design/erd.md` and `aidlc-docs/srs.md`; the ERD names tables and
attribute names only and states no type anywhere, so **no column type, key, index, nullability or
constraint is decided by the sources** — GR-054 owns the column design.

## Bounded Contexts

The table will name the contexts this bolt touches and what each is responsible for. The source does
not draw bounded contexts, so the stage must argue them from `erd.md`'s ten tables and state which
of them this bolt owns — and say plainly that the ownership-change transaction is bolt 004's.

| Context | Responsibility | In this bolt |
|---|---|---|
| — to be written at the model stage | — | — |

Blocked on: GR-016 (who may create a lead, so the model's entry rule can be drawn), GR-013 (owner
scope).

## Entities

`leads` and `lead_owner_history` — two of the ten tables the brief names, and the only two this bolt
owns. A subsection per entity, carrying only the attributes `erd.md` states:

- **`leads`** — `stage` (`new`, `contacted`, `quotation`, `won`, `lost`), `lost_reason` (required
  only when the stage is lost), `quantity` (pieces), `sizes` (`~` shape not stated), `colours`
  (`~` shape not stated), `deadline` (`~` date or date-time not stated), `next_follow_up_date`,
  `first_contacted_at`, `value` (`~` amount in BDT, not stated in the brief). The lead also names a
  customer and carries one owner — the relationships `erd.md` draws.
- **`lead_owner_history`** — `changed_at` (stored in UTC, shown in Dhaka time). The ERD draws the
  lead and the employee on each side of a change; whether the row records a **reason** for the move
  and which of the two parties it names is ERD open question 15 / SRS OQ-38.

No attribute beyond those is added. The money attribute's placement is GR-018 (ERD open question 11),
its numeric type is GR-057 and its sign form is GR-058 — none of them is this stage's to decide.

## Value Objects

The stage will name the value objects the model needs — the stage, at minimum, since a stage outside
the five answers 422 naming the stage field and leaves the stage unchanged. The stage must also say
what `sizes` and `colours` are **not**: a single text blob cannot be validated on the server, which
is why the ERD leaves their shape open (ERD open question 1, SRS OQ-34).

## Domain Services

The stage will name the services that hold a rule which is not an entity's own: the stage move, the
lost-reason requirement, and the ownership-history append. It must state that the assignment
decision, the open-lead count and the transaction around them belong to bolt 004 — this bolt writes
the history row and does not choose the next owner.

Blocked on: GR-087 (which stage transitions are legal), GR-035 (which stages count as open, which
bolt 004's ranking reads and bolt 005's report counts).

## Domain Events

`erd.md` names no event and `architecture.md` adds none. The stage will state whether this bolt
raises any at all. The in-app notice belongs to requirements 9, 10 and 11 and its mechanism is
GR-053 — not this bolt's.

## Repository Interfaces

The stage will write the read and write interfaces this bolt needs, with bolt 001's scope filter
applied. The brief names two lead paths — `POST /leads` and `PATCH /leads/{id}/stage` — and **no
read path for a lead by identifier and no path for editing quantity, sizes, colours or deadline**,
so the interfaces for those are named by behaviour and their paths stay open.

Blocked on: GR-079 (page size and default sort for the lead list).

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| — to be written at the model stage | — | — |

The stage fills this from the brief, `instructions.md` and the five stories. Every row's "Not"
column exists to stop a near-miss word being used as if it were the same thing — for example
"lost reason" is not "a note", and "open lead" is not yet a term with a definition (GR-035).

## Invariants Carried Forward

The stage will list the invariants that must survive into design and implementation:

- A lead holds exactly one stage and never two.
- A lead moved to `lost` without a reason answers 422 naming the reason field, and the stage is
  unchanged. The reason is required **only** for `lost`.
- The moment a lead is first moved to `contacted` is recorded, so requirement 4's speed figure can
  be measured.
- Every ownership change appends a row to `lead_owner_history`, and the rows read back in the order
  the changes happened. A lead keeps every owner it has had, not only the current one.
- An ownership-change moment is stored in UTC — ADR 0002.
- A name written in Bangla round-trips unchanged through saving, searching and printing — MR-4.

Blocked on: GR-016 (who may create a lead), GR-018 (where the money amount lives), GR-035 (which
stages count as open), GR-047 (whether the 100-piece threshold reads `quantity` as a whole or a
per-size total), GR-087 (legal stage transitions).
