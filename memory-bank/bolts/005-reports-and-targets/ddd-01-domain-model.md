---
id: ddd-01-domain-model
bolt: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Domain model — bolt 005-reports-and-targets

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
This file carries the headings the model stage
will fill and, under each, what that stage must produce. No entity, attribute, table, endpoint,
test name or number below is invented; where a value is open it names its `GR-nnn` / `SRS OQ-nn`.

## Purpose

State the two reads as a model: what a per-salesperson count is, what a first-contact speed is, and
what a target against won revenue is — including the cases where a person has no leads, a lead was
never contacted, and no target is set. The sources are
`aidlc-docs/inception/application-design/erd.md` and `aidlc-docs/srs.md`; the ERD names tables and
attribute names only and states no type anywhere, so **no column type, key, index, nullability or
constraint is decided by the sources** — GR-054 owns the column design.

## Bounded Contexts

The table will name the contexts this bolt touches and what each is responsible for. The source does
not draw bounded contexts, so the stage must argue them from `erd.md`'s ten tables and state which
of them this bolt owns — and that the assignment it reads belongs to bolt 004.

| Context | Responsibility | In this bolt |
|---|---|---|
| — to be written at the model stage | — | — |

Blocked on: GR-014 (what defines a manager's team, so the report's scope can be drawn), GR-012
(which roles may read the report).

## Entities

`targets` — one of the ten tables the brief names, and the only one this bolt owns. A subsection per
entity this bolt touches, carrying only the attributes `erd.md` states:

- **`targets`** — `month` (`~` boundary not stated), `amount` (`~` BDT, never a float). The ERD
  draws the employee who carries it. Whether `targets` is one row per employee per month, or one row
  per employee holding the current month, is ERD open question 6 / SRS OQ-20 — this stage must not
  pick one.
- **`leads`** — read `stage`, `first_contacted_at`, `value` (`~` amount in BDT, not stated in the
  brief) and the owner. Where the money amount is recorded is ERD open question 11 / GR-018.
- **`employees`** — the people the report covers, read from bolt 001.

No attribute beyond those is added.

## Value Objects

The stage will name the value objects the model needs — the month, the open-lead count, the
first-contact speed and the money amount, at minimum. Each must state its source and its open id:

- **Month** — the boundary and the `month=` format are GR-029 / GR-030, SRS OQ-10, ERD open
  question 9. Both the report and the target read the same boundary, so they must agree.
- **Open-lead count** — which of the five stages count as open is GR-035 / SRS OQ-37. The report and
  bolt 004's ranking must use the same definition, or the two numbers on screen disagree.
- **First-contact speed** — the unit and the start point are GR-071 / SRS OQ-33: whether the speed is
  measured from creation or from assignment, and in what unit.
- **Money amount** — the numeric type is GR-057 / SRS OQ-24 and the sign form is GR-058 / BRD OQ-38.
  ADR 0007 fixes the currency and the sign and explicitly does not state the type. **Never a float.**

## Domain Services

The stage will name the services that hold a rule which is not an entity's own: the per-salesperson
count, the speed computation, and the won-revenue sum. The stage must also state plainly that the
**owner comes from bolt 004** — an owner that was never written makes the report wrong, and the
report cannot repair it.

Blocked on: GR-018 (where a lead's money amount is recorded), GR-071 (the speed's unit and start),
GR-072 (whether won revenue counts won leads or confirmed orders — the brief's single "You decide"
item, which a human answers with its reason in the SRS).

## Domain Events

`erd.md` names no event and `architecture.md` adds none. The stage will state whether this bolt
raises any at all. The in-app notice belongs to requirements 9, 10 and 11 and its mechanism is
GR-053 — not this bolt's.

## Repository Interfaces

The stage will write the read interfaces this bolt needs, with bolt 001's scope filter applied. The
brief names both paths: `GET /reports/leads?month=` and `GET /targets/me`. The **format of `month=`**
is ERD open question 7 / GR-030 — the interfaces take a month value whose shape is open and do not
invent a format.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| — to be written at the model stage | — | — |

The stage fills this from the brief, `instructions.md` and the three stories. Every row's "Not"
column exists to stop a near-miss word being used as if it were the same thing — for example "won
revenue" is not "the value of all leads", and "no target set" is not "a target of zero".

## Invariants Carried Forward

The stage will list the invariants that must survive into design and implementation:

- A salesperson with no leads in the month appears in the report **with zero** for won, open and
  lost, rather than being missing.
- A lead that was never moved to `contacted` appears with **no** first-contact speed, and is not
  silently dropped.
- A lead contacted sooner shows a smaller speed than one contacted later, so the figure orders the
  leads correctly.
- A salesperson with no target set sees a statement that none is set, **not a misleading zero**.
- `GET /targets/me` reads only the caller's own target; a colleague's target or revenue answers 404,
  never 403 — ADR 0003.
- A manager's report covers only that manager's team.
- Every amount anywhere is in taka (BDT) and carries its sign; no amount is rendered without one and
  none is rendered as a float — MR-7, ADR 0007.
- Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002.

Blocked on: GR-012 (which roles may read the report), GR-014 (what defines a team), GR-018 (where
the money amount lives), GR-029/GR-030 (the month boundary and `month=` format), GR-035 (which
stages count as open), GR-057 (the money numeric type), GR-058 (the sign form), GR-071 (the speed's
unit and start), GR-072 (won leads or confirmed orders).
