---
id: ddd-01-domain-model
bolt: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Domain model — bolt 006-web-and-e2e

**Planned, not written.** The six surfaces are committed under `src/web/src/app/`, but this file
carries the headings the model stage
will fill and, under each, what that stage must produce. No entity, attribute, table, endpoint,
test name or number below is invented; where a value is open it names its `GR-nnn` / `SRS OQ-nn`.

## Purpose

State what the front end models — which is **nothing the server decides**. The browser holds no
business rule, no store of its own and no token; it renders what the five bolts' endpoints answer.
This stage therefore models the surfaces and their four states, and says explicitly which rules it
must not re-derive. The sources are `aidlc-docs/inception/application-design/use-cases.md` (the actor
table with its **"cannot"** column, and §The six surfaces), `architecture.md` and
`aidlc-docs/srs.md`.

## Bounded Contexts

The table will name the contexts this bolt touches. The source does not draw bounded contexts, and
this bolt owns **none** of the ten tables — it is stateless and owns no data store at all. The stage
must say so rather than invent a client-side model.

| Context | Responsibility | In this bolt |
|---|---|---|
| — to be written at the model stage | — | — |

Blocked on: GR-012 (which actions each role may take, so no route can be guarded yet — `app.routes.ts`
already records that no route is guarded because `use-cases.md` leaves it PENDING).

## Entities

**None.** This bolt owns no entity and adds no table. The entities it renders belong to the five
bolts behind it — `employees` and `customers` to 001, `leads` and `lead_owner_history` to 002,
`shifts`, `roster_entries`, `leave_requests` and `attendance` to 003, the assignment and the waiting
lead to 004, `targets` to 005, and `notifications` to the notice mechanism that is still GR-053.

The stage will instead enumerate the **six surfaces** and, for each, the four states it must show:

- **Lead list** — req 4, paged, sortable, filterable
- **Lead detail** — req 3, stage, owner, history
- **Quotation and lead editor** — req 2, quantity, sizes, colours, deadline
- **Roster view** — req 8, the week, with both refusals surfaced as errors
- **Check-in and check-out** — req 7, including the 409 when already checked in
- **Target view** — req 12, own target against own won revenue, in taka with its sign

## Value Objects

The stage will name the view-model types a screen needs and the shape of each — a page of records,
the typed error body `{"errors":[{field,code,message}]}`, and the rendered money amount. The money
value must never be a float: the numeric type is GR-057 / SRS OQ-24 and the sign form is GR-058 /
BRD OQ-38. The page's size and default sort are GR-079.

Blocked on: GR-018 (where a lead's money amount comes from at all), GR-057, GR-058.

## Domain Services

**There are none, and that is the point.** A screen must not decide a business rule: eligibility,
the seniority gate, the ranking, the roster refusals, the working-day count and the report arithmetic
all belong to the server. The stage will list the rules a screen must **not** re-derive, so a
reviewer can fail a screen that tries — the server checks the route, not only the UI.

The one thing the front end does decide is how to show a 404: as the not-found state, identical to a
record that does not exist, hinting nothing.

## Domain Events

`erd.md` names no event and `architecture.md` adds none. The in-app notice is named by requirements
9, 10 and 11, but **how it is surfaced — badge, panel, toast — and whether it is pulled, polled or
pushed is PENDING** (`architecture.md` §What this diagram does not decide). The stage will state that
**no notice surface is designed here**, and will not invent one.

Blocked on: GR-053 / SRS OQ-07.

## Repository Interfaces

There are no repositories here. The stage will write the **HTTP client surface** instead — the ten
paths of `architecture.md` §Endpoints this architecture carries, with no version prefix — and will
record which surface reads which:

- Roster view → `GET /roster?week=`, with the refusals coming back from `POST /roster-entries`
- Check-in and check-out → `POST /attendance/check-in`, `POST /attendance/check-out`
- Target view → `GET /targets/me`
- Lead list → `GET /reports/leads?month=` is the only read path the ten name that serves req 4's
  numbers; the list read itself (`use-cases.md` UC6) has **no named path**
- Lead detail → `PATCH /leads/{id}/stage` is the only lead path with an identifier; **no read path is
  named** for a lead by identifier
- Quotation and lead editor → `POST /leads` creates; **no path is named** for editing an existing
  lead's quantity, sizes, colours or deadline

Where a surface needs a path the brief does not name, the stage records the gap and does not invent
a path. The `week=` and `month=` formats are ERD open question 7 / GR-029, GR-030.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| — to be written at the model stage | — | — |

The stage fills this from `use-cases.md`, `instructions.md` and the six surfaces. Every row's "Not"
column exists to stop a near-miss word being used as if it were the same thing — for example
"permission-denied" is **not** a distinct screen state here: it is the not-found state, because the
server answers 404 and a screen that says otherwise has leaked the record.

## Invariants Carried Forward

The stage will list the invariants that must survive into design and implementation:

- Every surface states all four states — empty, loading, error, permission-denied.
- A record outside scope shows the **same** not-found state as a record that does not exist, and the
  screen hints nothing about the record or its owner — ADR 0003.
- Every screen route lives under `/app`, so no screen path collides with an API root path.
- No token is handled in JavaScript — ADR 0011. Sign-in is set up but not connected; every route is
  open until the connecting commit lands.
- Money is rendered in taka (BDT) **with its sign**, never as a float — MR-7, ADR 0007.
- A name written in Bangla saves, searches and prints unchanged — MR-4; `src/web/src/styles.css`
  already carries a `'Noto Sans Bengali'` font stack.
- Every list that can grow is paged and sortable or filterable — SRS-092, SRS-093.
- Real labels, one style, readable on a phone, usable by keyboard. No filler text, no random
  gradients, no emoji as icons — §Code and Git item 6.
- A refusal is an error, not a warning: the roster's two refusals are surfaced as errors.

Blocked on: GR-012 (which actions each role may take), GR-045 (the roster refusal's status code),
GR-049 (the status code when nobody eligible is checked in), GR-052 (whether a duplicate submission
answers 409 or 422), GR-057 (the money numeric type), GR-058 (the sign form), GR-069 (how far Bangla
reaches), GR-070 (label wording in both languages), GR-079 (page size and default sort).
