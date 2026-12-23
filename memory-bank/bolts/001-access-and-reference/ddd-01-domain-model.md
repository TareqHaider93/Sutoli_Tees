---
id: ddd-01-domain-model
bolt: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Domain model — bolt 001-access-and-reference

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
This file carries the headings the model stage
will fill and, under each, what that stage must produce. No entity, attribute, table, endpoint,
test name or number below is invented; where a value is open it names its `GR-nnn` / `SRS OQ-nn`.

## Purpose

State the reference model every later bolt reads — the person with their role, seniority and login,
the customer a lead hangs on — and state the scope boundary as a model rule rather than as a query
habit. The sources are `aidlc-docs/inception/application-design/erd.md` and `aidlc-docs/srs.md`;
the ERD names tables and attribute names only and states no type anywhere, so **no column type,
key, index, nullability or constraint is decided by the sources** — GR-054 owns the column design.

## Bounded Contexts

The table will name the contexts this bolt touches and what each is responsible for. The source does
not draw bounded contexts, so the stage must argue them from `erd.md`'s ten tables and state which
of them this bolt owns.

| Context | Responsibility | In this bolt |
|---|---|---|
| — to be written at the model stage | — | — |

Blocked on: GR-014 (what defines a manager's team, so a team boundary can be drawn at all).

## Entities

`employees` and `customers` — two of the ten tables the brief names, and the only two this bolt owns.
A subsection per entity, carrying only the attributes `erd.md` states:

- **`employees`** — `name`, `role`, `seniority`, `login`. The role values are exactly `owner`,
  `sales manager`, `salesperson`, `operator` (SRS-031 to SRS-034); `seniority`'s values are **not
  enumerated** — SRS OQ-28 / GR-023. `login` holds a hashed password, and the hashing algorithm and
  password policy are SRS OQ-06.
- **`customers`** — `name`. Nothing else is stated; whether a customer record needs more to make
  "their history" useful is ERD open question 12.

No attribute beyond those is added. A team link on `employees`, if the design wants one, is a
**proposal needing human confirmation** — ERD open question 16, GR-014.

## Value Objects

The stage will name the value objects the model needs — the role, at minimum, since a role outside
the four must answer 422 naming the role field. Each must state its source and its open ids rather
than invent a shape.

## Domain Services

The stage will name the services that hold a rule which is not an entity's own — the scope decision
is the obvious one, because it answers whether a caller may see a record at all. Which actions each
of the four roles may take is not enumerated anywhere: GR-012 / SRS OQ-25.

## Domain Events

`erd.md` names no event and `architecture.md` adds none. The stage will state whether this bolt
raises any at all; the in-app notice belongs to requirements 9, 10 and 11 and is not this bolt's.
The notice mechanism itself is GR-053.

## Repository Interfaces

The stage will write the read and write interfaces this bolt needs, with the scope filter applied so
a query cannot be written outside it. **No endpoint is named by the brief for employees or
customers** — whether the design adds any is SRS OQ-35 / GR-066 — so the interfaces are named by
behaviour, not by path.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| — to be written at the model stage | — | — |

The stage fills this from the brief, `instructions.md` and the four stories. Every row's "Not"
column exists to stop a near-miss word being used as if it were the same thing — for example the
four roles are exactly four, and "team" is not yet a term with a definition (GR-014).

## Invariants Carried Forward

The stage will list the invariants that must survive into design and implementation:

- A record outside the caller's scope answers 404, never 403, and its body is indistinguishable
  from a record that does not exist — ADR 0003, MR-3, SRS-064.
- The four roles are exactly `owner`, `sales manager`, `salesperson`, `operator`; a role outside
  them answers 422 naming the role field.
- A password is never held in plain text.
- A name written in Bangla round-trips unchanged — MR-4.

Blocked on: GR-012 (which actions each role may take), GR-013 (whether the owner sees every
record), GR-014 (what defines a team), GR-023 (what makes a salesperson senior), GR-079 (the page
size for the employee list).
