---
id: ddd-01-domain-model
bolt: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T13:45:00Z'
---

# Domain model — bolt 003-shifts-roster-leave-attendance

**Stage 1 of 5: model.** Documentation only. Every value below is transcribed from a cited source —
never invented. The `Blocked:` markers that stories 010–014 carried are now covered by rulings: the
gap register records 85 of 90 rows answered, 3 partially answered and only **GR-080** (submission
deadline) and **GR-088** (OKR bands) open — neither touches this unit (`aidlc-docs/gap-register.md`
lines 10–13). No story's `status`/`implemented` field is touched here.

**Sources:** `aidlc-docs/inception/application-design/erd.md`; `aidlc-docs/stories/` 010–014;
`memory-bank/intents/001-sutoli-tees-crm-hr/units/003-shifts-roster-leave-attendance/unit-brief.md`;
`docs/adr/0001`, `0002`, `0003`, `0011`, `0012`, `0013`, `0015`, `0016`, `0017`, `0018`, `0020`,
`0021`, `0022`. The ERD names tables and attribute names only and states no type; **GR-054** owns the
column design and is **partially answered** (`aidlc-docs/gap-register.md` line 32) — the parts a
ruling fixed (GUID keys, ADR 0015; calendar date for `roster_entries.day`, ADR 0020 GR-064; UTC
instants for shifts, ADR 0016 GR-027) are cited below; the remainder is left to the design stage.

## Purpose

The **evidence layer**: the two shifts, the weekly roster, the leave request and its approval, and
the attendance record. The single meaning of **"at work"** that bolt 004 reads is stated here once.

## Bounded Contexts

Argued from `erd.md`'s ten tables; the ERD draws no contexts of its own.

| Context | Responsibility | In this bolt |
|---|---|---|
| **People** (bolt 001) | The `employees` rows every record here belongs to | Read only — `employees` is not written here |
| **Workforce** (this bolt) | Shifts, the roster, leave, attendance: who is expected at work, who is on approved leave, who is checked in | **Owned here** — `shifts`, `roster_entries`, `leave_requests`, `attendance` (unit brief; `bolt.md` "Four of the ten tables") |
| **Access** (bolt 001; ADR 0003, 0012, 0013) | Scope filter (owner all; manager team via `employees.manager`; others own) and the role-to-action matrix | Read only — applied in this bolt's repository layer, never in an endpoint |
| **Assignment** (bolt 004) | Eligibility, seniority gate, fewest-open, the lock | Not here — it **reads** this bolt's rules (ADR 0005, ADR 0017) |

## Entities

Four tables: `shifts`, `roster_entries`, `leave_requests`, `attendance`. Attributes below are only
those the ERD draws plus the ones a cited ruling or story criterion requires; nothing is added.

### Shift (`shifts`) — reference data, aggregate root

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| identity | The shift's key | GUID primary key | ADR 0015 |
| `name` | The shift's name | **Exactly two shifts exist: 10:00–16:00 and 16:00–22:00** | ERD `shifts.name`; unit brief; AC13.1 |
| start / end | The shift's interval | **Stored as UTC instants**: 10:00–16:00 Dhaka is 04:00–10:00 UTC; 16:00–22:00 Dhaka is 10:00–16:00 UTC. Dhaka observes no DST | ADR 0016 GR-027 |

No attribute beyond `name`, start and end is added. No third shift is permitted (AC13.1).

### RosterEntry (`roster_entries`) — aggregate root

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| identity | The entry's key | GUID primary key; `shift_id` and `employee_id` are GUID foreign keys | ADR 0015 |
| `day` | The rostered day | **A calendar date**, judged in `Asia/Dhaka` — not a weekday plus week | ADR 0020 GR-064 (closes ERD OQ 8); ADR 0002 |
| shift | The shift the entry names | One of the two `shifts` rows — `shifts \|\|--o{ roster_entries` "is named by" | ERD |
| employee | The person rostered | `employees \|\|--o{ roster_entries` "is rostered in" | ERD |

### LeaveRequest (`leave_requests`) — aggregate root

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| identity | The request's key | GUID primary key; `employee_id` is a GUID foreign key | ADR 0015 |
| start, end | The dates the employee names when requesting | **Required**; an end earlier than the start answers **422 naming the end field** and stores nothing | AC10.1, AC10.4; unit brief `/leave-requests` |
| `status` | The request's state | **Exactly `pending`, `approved`, `refused`, `cancelled`**. Created `pending` by `POST /leave-requests`; becomes `approved` through `POST /leave-requests/{id}/approve`. **No endpoint sets `refused` or `cancelled`** | ADR 0018 GR-018; ERD `leave_requests.status`; AC11.3–AC11.6 |
| `working_days` | The count of working days the request covers | Counted in working days only; Friday and Saturday are not counted | ERD `leave_requests.working_days`; ADR 0001; AC11.1, AC11.2 |
| employee | The person who requests | `employees \|\|--o{ leave_requests` "requests" | ERD |

### Attendance (`attendance`) — aggregate root

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| identity | The record's key | GUID primary key; `employee_id` is a GUID foreign key | ADR 0015 |
| employee | The person recorded | `employees \|\|--o{ attendance` "records" | ERD |
| `checked_in_at` | The moment of check-in | **Stored in UTC**; set when the employee checks in | ERD; ADR 0002; AC12.1 |
| `checked_out_at` | The moment of check-out | **Stored in UTC**; absent until check-out; written on the **same** record | ERD "absent until check-out"; ADR 0002; AC12.2 |
| state | The attendance state | `away → out` is written by two existing callers — the per-minute job at shift end and `POST /attendance/check-out`; the job's transition is idempotent | ADR 0016 GR-033; `uml.md` §3; AC12.3, AC12.4 |

No attendance record is ever corrected after the fact — no endpoint exists for it (ADR 0018 GR-034).

## Value Objects

- **LeaveStatus** — exactly `pending`, `approved`, `refused`, `cancelled` (ADR 0018 GR-018). Equality
  is exact. **Only `approved` makes a person absent**; `pending`, `refused` and `cancelled` each
  leave the person counted as present (AC10.3, AC11.3–AC11.6; `instructions.md` §Every HR and CRM
  item 5).
- **WorkingDays** — a whole count of working days covered by an inclusive start and end, judged in
  `Asia/Dhaka` (ADR 0002). **Friday and Saturday are the weekend and are not counted; Sunday is a
  working day** (ADR 0001). Each working day covered is counted once (AC11.2).
- **ShiftSlot** — one of the two shifts as a UTC interval: 04:00–10:00 UTC or 10:00–16:00 UTC
  (ADR 0016 GR-027).
- **RosterWeek** — an ISO week, **Monday 00:00 to Sunday 23:59 Dhaka time**, identified by its
  ISO-8601 week number; Friday and Saturday sit inside the week (ADR 0016 GR-028). The `week=`
  parameter names the **Monday** of the week (ADR 0016 GR-030).
- **UtcInstant** — every timestamp is stored in UTC; every date decision is judged in `Asia/Dhaka`
  (UTC+6) (ADR 0002, ADR 0016).
- **RosterDay** — a calendar date, judged in Dhaka (ADR 0020 GR-064; ADR 0008: SQL Server `date` is a
  first-class type the roster depends on).

## Aggregates

### Shift — invariant

- **Invariant S1:** exactly the two shifts exist, 10:00–16:00 and 16:00–22:00 Dhaka, as UTC
  instants, and no others (AC13.1; ADR 0016).

### RosterEntry — invariants

- **Invariant R1 (refusal 1):** a roster entry for a person with **approved** leave covering that
  day is refused — **422 naming the employee field with code `on_approved_leave`** — and **no roster
  entry is stored** (AC13.3, AC13.5; ADR 0018 GR-045).
- **Invariant R2 (refusal 2):** **one shift per person per day** — a second roster entry for the same
  person on the same day, whatever the shift, is refused with **422 naming the employee field with
  code `already_rostered_that_day`**, and no second entry is stored; the existing entry is unchanged
  (AC14.1, AC14.2; ADR 0017 GR-044; ADR 0018 GR-045). GR-044 reads "two shifts at the same time" as
  one shift per person per day, because the two defined shifts do not overlap.
- **Invariant R3:** a **pending**, refused or cancelled leave request covering that day does **not**
  refuse the entry — the entry is accepted (AC13.4).
- **Invariant R4:** an entry for that person on a **different day** is accepted — the refusal
  applies only to the conflict (AC14.3).
- **Invariant R5:** a refusal is a rejection, not a warning: nothing is stored, no partial entry is
  left behind, and the roster is unchanged (AC13.5, AC14.2).
- **Invariant R6:** a resubmission duplicating a stored entry answers **409** (ADR 0018 GR-052).
- **Invariant R7:** the roster week is an ISO week (Monday–Sunday, Dhaka); `GET /roster?week=` takes
  `yyyy-MM-dd` naming the Monday and defaults to the current week in Dhaka; a malformed value or a
  well-formed non-Monday date answers **422 naming the field** (code `not_a_monday`) (ADR 0016
  GR-028, GR-030; AC13.2).
- **Invariant R8:** reading the roster answers only entries within the caller's scope — owner sees
  every entry; manager sees their team's (`employees.manager`); salesperson or operator sees only
  their own entries; a record outside scope answers **404, never 403**; a role that may not call a
  route at all answers **403** (ADR 0012, ADR 0013, ADR 0018 GR-015).

### LeaveRequest — invariants

- **Invariant L1:** `POST /leave-requests` creates the request in `pending`; all four roles are
  allowed to call it (AC10.1; ADR 0018 GR-018; ADR 0013 matrix).
- **Invariant L2:** `status = pending` never makes the person absent (AC10.3, AC11.3).
- **Invariant L3:** `status = refused` and `status = cancelled` never make the person absent
  (AC11.4, AC11.5) — the values exist and the rule reads them, though no route sets them
  (ADR 0018 GR-018).
- **Invariant L4:** `status = approved` makes the person **absent for the working days the request
  covers** (AC10.5, AC11.6).
- **Invariant L5:** approving does **not** move the person's open leads — approval touches
  `leave_requests` alone (AC11.7; ADR 0017 GR-040).
- **Invariant L6:** an end earlier than the start answers **422 naming the end field** and stores
  nothing (AC10.4).
- **Invariant L7:** who may approve: owner `allow`; sales manager `allow (own team, not their own)`;
  salesperson and operator `deny` → **403** (AC10.2; ADR 0013 matrix, GR-017; ADR 0018).
- **Invariant L8:** a request outside the caller's scope answers **404** (AC10.6; ADR 0003, ADR 0012,
  ADR 0018 GR-015).
- **Invariant L9:** a leave request is counted in working days; a request covering a Friday and a
  Saturday counts neither day (AC11.1); each working day covered is counted once (AC11.2); dates are
  judged in Dhaka (ADR 0002).

### Attendance — invariants

- **Invariant A1:** a signed-in employee who is not checked in checks in → an attendance record is
  stored with `checked_in_at` (AC12.1; ADR 0011: caller identity comes from an explicit parameter,
  never a token claim, while sign-in is unconnected).
- **Invariant A2:** **a check-in requires a roster entry for the caller covering a shift whose UTC
  interval contains the moment of the call**; without one it answers **422 naming the employee field
  with code `not_rostered_now`** (AC12.7; ADR 0018 GR-034).
- **Invariant A3:** a second check-in while already checked in is refused with **409** and **no
  second attendance record is stored** (AC12.5; ADR 0018 GR-052).
- **Invariant A4:** check-out stores `checked_out_at` on the **same** attendance record (AC12.2).
- **Invariant A5:** a checked-out employee counts as **away even while their shift is still
  running** (AC12.3; MR-5; `uml.md` §3).
- **Invariant A6:** an employee who has not checked in counts as **away** (AC12.4).
- **Invariant A7:** a missed check-out is closed by the per-minute job at shift end (`away → out`),
  idempotently; no endpoint and no correction exists (ADR 0016 GR-033; ADR 0018 GR-034; ADR 0022
  GR-009 — the job is an in-process `BackgroundService` on a one-minute `PeriodicTimer`).
- **Invariant A8:** another person's attendance record answers **404** (AC12.6; ADR 0003, ADR 0012).
- **Invariant A9:** a check-in is the release trigger for a waiting lead — the seam to unit 004's
  `ILeadAssignmentService` is called after the attendance row is written, same `SERIALIZABLE`
  transaction; this bolt writes no assignment rule (`docs/work-distribution.md` §2a; ADR 0017
  GR-050, GR-051; ADR 0005).

## Domain Services

Proposed names; the sources fix the rules and the boundaries, not the class names.

- **AtWorkRule** (the single "at work" decision) — the one place the three conditions of
  requirement 9 live:
  1. **Rostered** for the current shift — a `roster_entries` row for this employee on today's Dhaka
     date naming the shift whose UTC interval contains now;
  2. **Checked in** — an attendance state of checked in, not checked out or `out`;
  3. **Not on approved leave** — no `leave_requests` row with `status = approved` covering today's
     Dhaka date.

  Absence is **approved leave only**; away is **not checked in or checked in-then-out, even
  mid-shift**. Bolt 004 reads this one rule for eligibility — it must not be written twice
  (`bolt.md` Notes; unit brief; ADR 0005; ADR 0017).
- **WorkingDayCalendar** — counts working days between two dates (inclusive), judged in Dhaka;
  Friday and Saturday are not working days, Sunday is (ADR 0001, ADR 0002). One calendar, shared
  with the 2-working-hour clock (`docs/work-distribution.md` §2: the common layer is shared
  infrastructure).
- **RosterRefusalCheck** — decides the two refusals before a `RosterEntry` is stored: approved
  leave covering that day (`on_approved_leave`) and a person already rostered that day
  (`already_rostered_that_day`); a refusal stores nothing (AC13.3, AC13.5, AC14.1, AC14.2;
  ADR 0018 GR-045; ADR 0017 GR-044).
- **AttendanceTransition** — applies check-in, check-out and the job-driven shift-end close
  (`away → out`, idempotent); refuses a check-in with no roster entry covering a running shift
  (`not_rostered_now`) and a duplicate check-in (409) (ADR 0016 GR-033; ADR 0018 GR-034, GR-052).

## Domain Events

**None raised by this bolt's domain.** `erd.md` names no event and `architecture.md` adds none.
The only cross-unit trigger here is the **call** from `POST /attendance/check-in` into unit 004's
`ILeadAssignmentService` release path (a seam, not a domain event) — `docs/work-distribution.md`
§2a. Notices are GR-053, ruled by ADR 0020 (one `notifications` row per recipient, pulled on load);
bolt 004 originates all three notices, not this bolt.

## Repository Interfaces

Named by behaviour. Scope is applied **in the data-access layer, never in an endpoint** (ADR 0003,
ADR 0012); a record outside scope answers 404. All keys are GUIDs (ADR 0015).

- **ShiftRepository**: `ListAll()` — returns the two shifts; the seed stores exactly two (AC13.1;
  ADR 0022 seed).
- **RosterEntryRepository**:
  - `Add(entry)` — stores an entry that passed `RosterRefusalCheck`; refuses `on_approved_leave`
    (422) and `already_rostered_that_day` (422) before any write; a duplicate resubmission is 409.
  - `ListVisibleForWeek(caller, weekMonday)` — entries in the ISO week, narrowed by scope: owner
    all, manager team via `employees.manager`, salesperson/operator own entries only.
  - `ExistsFor(employee, day)` — reads for refusal 2 and for the check-in roster condition.
- **LeaveRequestRepository**:
  - `Add(request)` — stores a `pending` request from a named start and end; end before start is
    422 naming the end field.
  - `FindVisible(caller, id)` — the request, or nothing when missing or out of scope (→ 404).
  - `Approve(id)` — sets `status = approved`; owner all, sales manager own team and not their own;
    salesperson/operator 403. Moves no lead.
  - `HasApprovedLeaveCovering(employee, day)` — reads for absence and for refusal 1.
- **AttendanceRepository**:
  - `Add(attendance)` — stores `checked_in_at`; requires a roster entry covering a running shift
    (`not_rostered_now` 422); a second check-in while checked in is 409.
  - `FindOpen(caller)` — the caller's current (not checked-out, not `out`) record.
  - `RecordCheckOut(record, at)` — sets `checked_out_at` on the same record.
  - `FindVisible(caller, id)` — another person's record answers 404.
  - `CloseAtShiftEnd()` — job-driven idempotent `away → out` (ADR 0016 GR-033).

Role-to-action matrix that governs these calls (ADR 0013): `POST /leave-requests` allow all four;
`POST /leave-requests/{id}/approve` owner allow / manager allow (own team, not their own) /
salesperson deny / operator deny; `POST /attendance/check-in` and `POST /attendance/check-out` allow
all four; `GET /roster` owner allow / manager allow / salesperson and operator allow (own entries);
`POST /roster-entries` owner allow / manager allow / salesperson and operator deny.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Shift** | One of the two: 10:00–16:00 or 16:00–22:00 Dhaka (04:00–10:00 or 10:00–16:00 UTC) | Not a schedule, not a third shift |
| **Roster entry** | One person, one calendar date, one shift | Not a repeating weekday pattern — the date is stored (GR-064) |
| **Roster week** | An ISO week, Monday to Sunday, Dhaka time; Friday/Saturday sit inside it | Not a Sunday-start week; not the working week |
| **Leave request** | A named start and end, in one of four statuses | Not an absence until approved |
| **Absent** | On an **approved** leave request covering a day it covers | Not a pending/refused/cancelled request; not checked out (that is *away*) |
| **Away** | Not at work: not checked in, or checked in then checked out — even mid-shift | Not "absent" |
| **At work** | Rostered for the current shift **and** checked in **and** not on approved leave | Not merely rostered; not merely checked in |
| **Working day** | Sunday–Thursday; Friday and Saturday are the weekend (ADR 0001) | Not a Western Mon–Fri calendar |
| **Refusal** | A rejection that stores nothing and leaves the roster unchanged | Not a warning, not a partial entry |
| **Check-in / Check-out** | Stored UTC moments on one attendance record | Not a manual correction — attendance is never corrected after the fact |

## Invariants Carried Forward

1. Exactly the two shifts exist: 10:00–16:00 and 16:00–22:00 Dhaka, stored as UTC instants
   (AC13.1; ADR 0016).
2. **Only approved leave makes a person absent.** Pending, refused and cancelled leave leave the
   person present (AC10.3, AC11.3–AC11.6; MR-5).
3. A checked-out person counts as away **even while the shift is still running** (AC12.3; MR-5).
   A person who has not checked in counts as away (AC12.4).
4. A check-in requires a roster entry for a running shift (`not_rostered_now`, 422) (AC12.7;
   ADR 0018 GR-034).
5. A second check-in while checked in is **409** and stores no second record (AC12.5; ADR 0018
   GR-052).
6. A leave request with end earlier than start answers **422 naming the end field** and stores
   nothing (AC10.4).
7. A roster entry for a person on approved leave covering that day is refused — 422
   `on_approved_leave` — and stores nothing (AC13.3, AC13.5; ADR 0018 GR-045).
8. One shift per person per day: a second entry for the same person on the same day is refused —
   422 `already_rostered_that_day` — and the existing entry is unchanged (AC14.1, AC14.2;
   ADR 0017 GR-044; ADR 0018 GR-045).
9. A pending leave request covering that day does not refuse the entry (AC13.4); an entry on a
   different day is accepted (AC14.3).
10. A duplicate resubmission of a stored roster entry is **409** (ADR 0018 GR-052).
11. A refused roster entry is a rejection, not a warning — nothing is stored, no partial entry
    remains (AC13.5, AC14.2).
12. Working-day count: Friday and Saturday are not counted, each working day covered counted once,
    judged in Dhaka (AC11.1, AC11.2; ADR 0001, ADR 0002).
13. Approving leave moves no open lead (AC11.7; ADR 0017 GR-040).
14. Timestamps stored UTC, dates judged in `Asia/Dhaka`; `roster_entries.day` is a calendar date;
    the roster week is ISO Monday–Sunday; `week=` is `yyyy-MM-dd` naming the Monday, default now
    (ADR 0002, ADR 0016, ADR 0020).
15. Scope in the data-access layer; out-of-scope record **404**; role-denied route **403**
    (ADR 0003, ADR 0012, ADR 0013, ADR 0018).
16. The per-minute job closes a missed check-out at shift end (`away → out`), idempotently
    (ADR 0016 GR-033; ADR 0022 GR-009). Attendance is never corrected after the fact (ADR 0018
    GR-034).
17. **"At work" exists once** and bolt 004 reads it (ADR 0005; ADR 0017).

## Story Coverage

Every `Blocked:` marker on stories 010–014 is now **covered by a ruling**:

| Criterion | Marker in story | Covered by |
|---|---|---|
| AC10.2 who approves leave | `Blocked: BRD OQ-30` | GR-017 ruled — ADR 0013 matrix (owner allow; manager allow own team, not their own; salesperson/operator deny → 403) |
| AC11.5 extra leave states / who sets them | `Blocked: BRD OQ-31` | GR-018 ruled — ADR 0018 (four states stored; only approve has a route) |
| AC11.7 approving leave reassigns leads? | `Blocked: SRS OQ-31` | GR-040 ruled — ADR 0017 (approving moves nothing) |
| AC12.5 duplicate check-in 409 or 422 | `Blocked: SRS OQ-12` | GR-052 ruled — ADR 0018 (409) |
| AC12.7 check-in off-shift / at boundary | `Blocked: BRD OQ-32`, `Blocked: SRS OQ-32` | GR-034 ruled — ADR 0018 (roster entry for a running shift required; `not_rostered_now` 422). Boundary instant still open — see below |
| AC13.2 week boundary / `week=` format+default | `Blocked: SRS OQ-09`, `Blocked: SRS OQ-16` | GR-028, GR-030 ruled — ADR 0016 (ISO Mon–Sun; `yyyy-MM-dd` Monday; default now; `not_a_monday` 422) |
| AC13.3 refusal status code | `Blocked: BRD OQ-33` | GR-045 ruled — ADR 0018 (422 `on_approved_leave`) |
| AC13.6 roster read scope | `Blocked: SRS OQ-25` | GR-020 ruled — ADR 0013 (salesperson/operator own entries; owner/manager wider) |
| AC14.4 refusal status code | `Blocked: BRD OQ-33` | GR-045 ruled — ADR 0018 (422 `already_rostered_that_day`) |
| AC14.1 meaning of "two shifts at the same time" | (story body; was GR-044) | GR-044 ruled — ADR 0017 (one shift per person per day) |

## Waiting on a ruling (left open by ADRs)

1. **Shift-boundary instant** — at exactly 16:00 Dhaka (10:00 UTC), when the 10:00–16:00 shift ends
   and 16:00–22:00 begins, which shift is "current" for a check-in is not stated (ADR 0017 "Left
   open"). Recorded, not chosen here.
2. **`POST /roster-entries` for a person outside the caller's team** — ADR 0013 rules which roles
   may call it; ADR 0012 rules what a manager may see; which record a manager's roster write targets
   is not stated (ADR 0018 "Left open"). Recorded, not chosen here.
3. **Refused/cancelled leave through the API** — the states exist and no route sets them; whether a
   future ruling adds those routes is open (ADR 0018 "Left open"). Not invented here.
4. **GR-054 — column, key and index design** — partially answered (GUID keys by ADR 0015); the
   remaining column types, indexes, nullability and constraints are the design stage's, not this
   stage's.

No other gap row touches this unit. GR-080 and GR-088 are the only open rows in the register and
neither names this area (`aidlc-docs/gap-register.md` lines 12–13, 284, 302).
