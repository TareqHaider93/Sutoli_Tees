---
id: ddd-01-domain-model
bolt: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T00:00:00Z'
---

# Domain model — bolt 003-shifts-roster-leave-attendance

**Written 2026-12-23, against the rulings of 2026-12-23.** Every entity, attribute and invariant below
is in the code under `src/api/SutoliTees/Domain/{Shifts,Roster,Leave,Attendance}/`. Where a value is
still open it names its `GR-nnn`; nothing here answers one.

## Purpose

The evidence layer: who is at work and who is not. It holds the two shifts, the weekly roster, the
leave request with its four states, and the attendance record — and it states **one** meaning of "at
work" that bolt 004 reads. The sources are `aidlc-docs/inception/application-design/erd.md` and
`aidlc-docs/srs.md`. The ERD names tables and attribute names only and states no type anywhere, so
every column type, key, index and constraint comes from GR-054's eight conventions.

## Bounded Contexts

`erd.md` draws no bounded contexts, so they are argued from the ten tables it does draw.

| Context | Responsibility | In this bolt |
|---|---|---|
| Roster | which person is planned to work which day in which shift | `shifts`, `roster_entries` |
| Leave | which person is away, and on whose authority | `leave_requests` |
| Attendance | which person is checked in right now | `attendance` |
| Assignment | who may hold a lead | nothing — bolt 004's, and it reads all three contexts above |

The first three are this bolt's. The fourth is named because the "at work" decision this bolt owns is
the input it needs, and because the seam between them is one-directional.

## Entities

Four of the ten tables the brief names, and the only four this bolt owns.

- **`shifts`** — `Shift`. `Id`, `Name`, `StartTime`, `EndTime`. Exactly the two shifts exist:
  10:00–16:00 and 16:00–22:00. Times are `TimeOnly` wall-clock values in the company's zone, never
  instants — GR-027.
- **`roster_entries`** — `RosterEntry`. `Id`, `EmployeeId`, `ShiftId`, `Weekday`, `WeekStart`, and the
  derived `Date`. GR-064 rules a weekday plus the week it belongs to, so the roster repeats week to
  week and a one-off change is an edit to that week's entry. GR-028 rules the week: Sunday 00:00 to
  Thursday 23:59 Dhaka, so Friday and Saturday lie outside every roster week.
- **`leave_requests`** — `LeaveRequest`. `Id`, `EmployeeId`, `StartDate`, `EndDate`,
  `WorkingDayCount`, `Status`. The count is computed once, when the request is made.
- **`attendance`** — `AttendanceRecord`. `Id`, `EmployeeId`, `CheckedInAt`, `CheckedOutAt`. Both
  instants are UTC. `CheckedOutAt` is absent until the person checks out and is never closed for them
  — GR-034.

No attribute beyond those is added. `erd.md` draws `roster_entries.day` as "a date or a weekday; not
stated"; GR-064 answers it, and `WeekStart` is what makes the weekday resolvable to one calendar date.

## Value Objects

- **`LeaveStatus`** — the four states GR-018 rules, spelled as the module rules spell them:
  `pending`, `approved`, `refused`, `cancelled`. Only `approved` makes a person absent.
- **`WorkingDays`** — the count of working days a span covers. ADR 0001: Friday and Saturday are the
  weekend, so neither is counted.
- **`RosterWeek`** — the Sunday that starts a week, the five days a week contains, and the date a
  weekday resolves to inside its week.

## Domain Services

The rules that are not an entity's own:

- **The absence decision** — `LeaveRequestRepository.IsAbsentAsync`. Only an `approved` request
  covering the date makes a person absent; a pending, refused or cancelled one never does.
- **The working-day count** — `WorkingDays.Count`.
- **The two roster refusals** — in `RosterEndpoints.AddEntryAsync`: approved leave covering the day,
  and the same person in a second shift on the same calendar date (GR-044).
- **"At work"** — `AttendanceRecord.IsOpen`, derived from `CheckedOutAt` and never written as a
  transition (GR-033). A checked-out person is away even while their shift runs.

**The "at work" decision exists once.** Bolt 004 reads these three; a second copy would drift.

## Domain Events

None. `erd.md` names no event and `architecture.md` adds none. The in-app notice belongs to
requirements 9, 10 and 11 and its mechanism is GR-053 — not this bolt's.

## Repository Interfaces

The implementation uses concrete repositories rather than interfaces, matching bolt 001 and 002:

- `RosterRepository` — the two shifts, one shift by id, one page of a week, the entries a person
  holds on one date, and the write.
- `LeaveRequestRepository` — the write, the scoped read for update, the approver's read, one page of
  the caller's own requests, and the absence decision.
- `AttendanceRepository` — the write, the open record for a person, and the one not-found answer.

The brief names six paths here — `POST /leave-requests`, `POST /leave-requests/{id}/approve`,
`GET /roster?week=`, `POST /roster-entries`, `POST /attendance/check-in` and
`POST /attendance/check-out`. `GET /leave-requests` is the paged read GR-079 rules for every list
endpoint, and the scope guard's `ALLOWED_ROUTES` carries it.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| absent | on approved leave covering the date | having asked for leave |
| away | not checked in, or checked out | absent — the two are separate facts |
| at work | checked in and not checked out | rostered — a roster entry is a plan, not a fact |
| roster week | Sunday 00:00 to Thursday 23:59 Dhaka | a calendar week, which would include the weekend |
| working day | Sunday to Thursday | any day the person happens to work |
| shift | a wall-clock definition of part of the company's day | an instant, and not a UTC value |
| refused entry | a rejection that stores nothing | a warning that stores a partial row |

## Invariants Carried Forward

- Exactly the two shifts exist: 10:00–16:00 and 16:00–22:00.
- **Only approved leave makes a person absent.** A pending, refused or cancelled request leaves the
  person present.
- A person who has checked out counts as away **even while the shift is still running** — MR-5.
- A person who has not checked in counts as away.
- A second check-in while already checked in is refused and no second record is stored.
- A leave request whose end is earlier than its start answers 422 naming the end field, and nothing
  is stored.
- A roster entry for a person with approved leave covering that day is refused; a pending request is
  accepted.
- A second roster entry for the same person on the same date is refused, and the existing entry is
  unchanged. An entry on a different day is accepted.
- A refused roster entry is a rejection, not a warning: no partial entry is left behind.
- Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002.

## What this model does not decide

- **The `weekday` column's storage type.** GR-054 convention 5 says enums are stored as their source
  spelling and never as an integer; `RosterEntry.Weekday` is a `DayOfWeek` and the migration stores
  `int`. GR-064 rules the shape, not the type. A human chooses.
- **The primary key type.** GR-054 convention 1 says a surrogate integer key; bolt 001's dated design
  and this bolt's migration use `Guid`. A human chooses.
- **The status for a self-approval attempt.** GR-017 forbids it and names no status.
- **The status for a check-out with no open check-in.** No ruling.
- **The status for a roster write by a role that may not write.** GR-020 restricts writing to the
  owner and the sales manager; no status is ruled, so the endpoint does not enforce it.
- **Whether approving leave reassigns open leads.** GR-040 says yes and is blocked on GR-037 and
  GR-053, so nothing is reassigned.
- **GR-054's dated human sign-off on this bolt's four tables.** Not given.
