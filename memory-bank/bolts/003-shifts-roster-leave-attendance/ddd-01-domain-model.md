---
id: ddd-01-domain-model
bolt: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Domain model — bolt 003-shifts-roster-leave-attendance

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
This file carries the headings the model stage
will fill and, under each, what that stage must produce. No entity, attribute, table, endpoint,
test name or number below is invented; where a value is open it names its `GR-nnn` / `SRS OQ-nn`.

## Purpose

State the evidence model: the two shifts, the roster entry, the leave request with its states, and
the attendance record — and state **one** meaning of "at work" that bolt 004 reads. The sources are
`aidlc-docs/inception/application-design/erd.md` and `aidlc-docs/srs.md`; the ERD names tables and
attribute names only and states no type anywhere, so **no column type, key, index, nullability or
constraint is decided by the sources** — GR-054 owns the column design.

## Bounded Contexts

The table will name the contexts this bolt touches and what each is responsible for. The source does
not draw bounded contexts, so the stage must argue them from `erd.md`'s ten tables and state which
of them this bolt owns.

| Context | Responsibility | In this bolt |
|---|---|---|
| — to be written at the model stage | — | — |

Blocked on: GR-012 (which actions each role may take), GR-014 (what defines a manager's team).

## Entities

`shifts`, `roster_entries`, `leave_requests` and `attendance` — four of the ten tables the brief
names, and the only four this bolt owns. A subsection per entity, carrying only the attributes
`erd.md` states:

- **`shifts`** — `name` (`~` 10:00-16:00 and 16:00-22:00). Exactly the two shifts exist.
- **`roster_entries`** — `day` (`~` a date or a weekday; not stated). The ERD draws the shift it is
  named by and the employee rostered in it.
- **`leave_requests`** — `status` (`pending`, `approved`, `refused`, `cancelled`), `working_days`
  (counted in working days). The ERD draws the employee who requests it.
- **`attendance`** — `checked_in_at` (`~` stored in UTC), `checked_out_at` (`~` absent until
  check-out). The ERD draws the employee it records.

No attribute beyond those is added. Whether `roster_entries` stores a calendar date or a weekday plus
week is ERD open question 8; whether a leave state exists beyond the four the module rules name is
BRD OQ-31.

## Value Objects

The stage will name the value objects the model needs — the leave status and the working-day count,
at minimum, since only approved leave makes a person absent and a pending, refused or cancelled
request leaves the person present. The working-day count is where the weekend rule lives: Friday and
Saturday are the weekend — ADR 0001 — so neither day is counted.

## Domain Services

The stage will name the services that hold a rule which is not an entity's own: the absence
decision, the working-day count, and the two roster refusals. **The "at work" decision must exist
once**, because bolt 004 reads it for eligibility; a second copy would drift.

Blocked on: GR-044 (what "two shifts at the same time" means), GR-027 (whether shift times are
wall-clock or UTC instants).

## Domain Events

`erd.md` names no event and `architecture.md` adds none. The stage will state whether this bolt
raises any at all. The in-app notice belongs to requirements 9, 10 and 11 and its mechanism is
GR-053 — not this bolt's.

## Repository Interfaces

The stage will write the read and write interfaces this bolt needs, with bolt 001's scope filter
applied. The brief names four paths here — `POST /leave-requests`,
`POST /leave-requests/{id}/approve`, `GET /roster?week=` and `POST /roster-entries` — plus
`POST /attendance/check-in` and `POST /attendance/check-out`. The **format of `week=`** is ERD open
question 7 and the week boundary is SRS OQ-09; neither is invented here.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| — to be written at the model stage | — | — |

The stage fills this from the brief, `instructions.md` and the five stories. Every row's "Not"
column exists to stop a near-miss word being used as if it were the same thing — for example
"absent" is not "on leave requested", and "away" is not "checked out of the building for lunch".

## Invariants Carried Forward

The stage will list the invariants that must survive into design and implementation:

- Exactly the two shifts exist: 10:00–16:00 and 16:00–22:00.
- **Only approved leave makes a person absent.** A pending, refused or cancelled leave request leaves
  the person present.
- A person who has checked out counts as away **even while the shift is still running** — MR-5.
- A person who has not checked in counts as away.
- A second check-in while already checked in is refused and no second attendance record is stored.
- A leave request whose end is earlier than its start answers 422 naming the end field, and nothing
  is stored.
- A roster entry for a person with approved leave covering that day is refused; a pending request is
  accepted, because pending leave never makes a person absent.
- A second roster entry conflicting with an existing one is refused, and the existing entry is
  unchanged. An entry on a different day is accepted.
- A refused roster entry is a rejection, not a warning: no partial entry is left behind and the
  roster is unchanged.
- Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002.

Blocked on: GR-012 (which actions each role may take), GR-027 (shift times wall-clock or UTC
instants), GR-044 (what "two shifts at the same time" means), GR-045 (the roster refusal's status
code), GR-052 (whether a duplicate submission answers 409 or 422), GR-029/GR-030 (the month boundary
and `month=` format, which the report and target read rather than this bolt), SRS OQ-09 (the roster
week boundary).
