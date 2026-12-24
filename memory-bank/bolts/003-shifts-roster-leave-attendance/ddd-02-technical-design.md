---
id: ddd-02-technical-design
bolt: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T13:51:16Z'
---

# Technical design — bolt 003-shifts-roster-leave-attendance

**Stage 2 of 5: design.** Documentation only — no source code was read, analysed or modified.
Follows the approved model (`ddd-01-domain-model.md`). Every value below is transcribed from a cited
source; where the sources leave a value open it is marked **WAITING** and no value is invented.
Column types and indexes are the design's own proposal under **GR-054** (partially answered — GUID
keys by ADR 0015; calendar date for `roster_entries.day` by ADR 0020 GR-064; UTC instants for shifts
by ADR 0016 GR-027) — **confirm or change them at this checkpoint**, as bolt 001 and bolt 002 did
for their tables.

**Stack** (ADR 0008): .NET 10 minimal API, EF Core 10, SQL Server 2022.
**Sign-in** (ADR 0011): set up, not connected — the caller identity is an explicit parameter.
**Sources:** `aidlc-docs/inception/application-design/erd.md`, `uml.md` §2–§3, `architecture.md`;
stories 010–014; the unit brief; ADRs 0001, 0002, 0003, 0008, 0009, 0012, 0013, 0015, 0016, 0017,
0018, 0020, 0021, 0022; bolt 001 and bolt 002's approved designs; `docs/work-distribution.md` §2a.

## Architecture Pattern

Domain-driven layout, one folder per domain area (`coding-standards.md` §File Organization).
- Rules live in `Domain/`; persistence configuration in `Data/`; endpoints map routes only.
- Scope is a data-access rule, never an endpoint rule (ADR 0003, ADR 0012).
- The "at work" decision exists **once** and is read by bolt 004 (ADR 0005, ADR 0017, model §Domain
  Services).

## Layer Structure

| Layer | Content | Path | Owner |
|---|---|---|---|
| Presentation | `MapLeaveRequestEndpoints()`, `MapAttendanceEndpoints()`, `MapRosterEndpoints()` — routes only, no business logic, no direct database access | `src/api/SutoliTees/Endpoints/LeaveRequestEndpoints.cs`, `AttendanceEndpoints.cs`, `RosterEndpoints.cs` | Rakibul |
| Domain | `Shift`, `RosterEntry`, `LeaveRequest`, `Attendance`; status vocabulary; `WorkingDayCalendar`, `RosterRefusalCheck`, `AttendanceTransition`, `AtWorkRule` | `src/api/SutoliTees/Domain/Shifts/`, `Roster/`, `Leave/`, `Attendance/` | Rakibul |
| Infrastructure (data) | `ShiftConfiguration`, `RosterEntryConfiguration`, `LeaveRequestConfiguration`, `AttendanceConfiguration`; four `DbSet`s; one migration; `SeedRoster.cs` | `Data/Configurations/`; `Data/SutoliTeesDbContext.cs` (Kashfia); `Data/Migrations/`; `Data/Seed/SeedRoster.cs` | Rakibul (DbContext edits in his own commit) |
| Reused, not changed | `IClock` (`Common/Clock.cs`), `ApiErrorField` / `ApiErrorResponse` / `ApiException` / `ApiExceptionHandler`, `CallerResolver` (`X-Employee-Id`), `PageQuery` / `PageResult<T>` | `Common/` — Tareq's; ask through `aidlc-docs/aidlc-state.md` | Tareq |

**The seam to bolt 004.** `POST /attendance/check-in` writes the attendance row and then calls
`ILeadAssignmentService`'s release path (Tareq, `Domain/Assignment/`) — same method, same
`SERIALIZABLE` transaction; this bolt implements no assignment rule (`docs/work-distribution.md`
§"The three cross-unit seams"; ADR 0017 GR-050, GR-051).

## API Design

The ten-endpoint surface is closed (ADR 0021 GR-066: ten endpoints plus `GET /health`; no other
route is added, no version prefix). **This bolt owns six** — the exact routes and verbs the brief
and the ADRs name:

| Endpoint | owner | sales manager | salesperson | operator | Source |
|---|---|---|---|---|---|
| `POST /leave-requests` | allow | allow | allow | allow | ADR 0013 |
| `POST /leave-requests/{id}/approve` | allow | allow (own team, not their own) | deny → 403 | deny → 403 | ADR 0013; ADR 0018 |
| `POST /attendance/check-in` | allow | allow | allow | allow | ADR 0013 |
| `POST /attendance/check-out` | allow | allow | allow | allow | ADR 0013 |
| `GET /roster?week=` | allow | allow | allow (own entries) | allow (own entries) | ADR 0013 |
| `POST /roster-entries` | allow | allow | deny → 403 | deny → 403 | ADR 0013 |

**Caller parameter — the `X-Employee-Id` header** (ADR 0011's explicit parameter), decoded by the
shared `CallerResolver` bolt 002 introduced. It is trusted as given until sign-in connects; when it
connects the `employee_id` claim replaces the header and only the resolver changes. A missing or
non-GUID header is 422 naming `X-Employee-Id` with code `required` (as bolt 002's endpoint does).
An unknown employee id answers 404, not 401 (bolt 002's ruling: a 401 would claim sign-in is
connected).

**Order of checks on every route**: caller header (422), role (403 — ADR 0018: a role that may not
call the route at all), then the record lookup in the caller's scope (404 — ADR 0018: a record
outside scope and a missing record are indistinguishable), then input and rule checks (422), then
the duplicate check (409).

**Status vocabulary the sources rule** — 422 for bad input and for the two roster refusals and the
check-in roster rule; 409 for a duplicate submission; 404 for out-of-scope or missing records; 403
for a role that may not call the route; 401 only once sign-in connects (ADR 0018). Success status
codes are not ruled; **201 with the created record** on the four `POST`s that create rows and
**200 with the record** on approve, check-out and the roster read is the design's proposal for
approval at this checkpoint (mirrors `POST /leads` → 201, GR-049, and `PATCH /leads/{id}/stage` →
200, bolt 002 design).

### `POST /leave-requests`

- **Roles**: all four (ADR 0013). The request is always for the caller themselves — the employee
  comes from the header, never from the body.
- **Request**: `{ "start": "yyyy-MM-dd", "end": "yyyy-MM-dd" }` — the dates the employee names
  (`erd.md` `leave_requests`; unit brief).
- **Validation (422, `ApiErrorField`)**: `start` blank → field `start`, code `required`; `end` blank
  → field `end`, code `required`; a well-formed `end` earlier than `start` → **field `end`**
  (AC10.4) and nothing stored. The code for "end earlier than start" is not ruled by a source; the
  existing contract vocabulary (`required`, `out_of_range` — bolt 001/002) is what a code word comes
  from, never a new word invented here — the proposal is a precondition failure on `end`, to be
  confirmed at the checkpoint.
- **Behaviour**: computes `working_days` through `WorkingDayCalendar`, then stores the request with
  `status = pending`. A pending request never makes the person absent (AC10.3, AC11.3).
- **Answers**: 201 with the stored request
  `{ id, employeeId, start, end, status, workingDays }` — a proposal; 422 as above; 404 for an
  unknown caller.

### `POST /leave-requests/{id}/approve`

- **Roles**: owner allow; sales manager allow (own team, not their own); salesperson and operator
  deny → 403 (ADR 0013, GR-017; ADR 0018).
- **Scope**: the record is looked up through the scope branch (ADR 0012) — owner any request; a
  manager only a request of an employee whose `manager` column names them; a manager's **own**
  request is therefore outside their scope → 404 (ADR 0018: role may call the route, record outside
  scope). A missing id answers the same 404, same body (AC10.6; ADR 0003, ADR 0018 GR-015).
- **Behaviour**: sets `status = approved` on a `pending` request (uml §2). **Moves no lead** — the
  approval touches `leave_requests` alone (AC11.7; ADR 0017 GR-040). Once approved, the person is
  absent for the working days the request covers (AC10.5, AC11.6).
- **Answers**: 200 with the request in the approved state; 403 denied role; 404 missing or out of
  scope.
- **WAITING**: what approving a request that is not `pending` answers (already approved) is not
  ruled — the lifecycle diagram draws `pending → approved` only. Left marked waiting; no status code
  is invented.

### `GET /roster?week=`

- **Roles**: all four; **scope narrows the read** (ADR 0013, GR-020): owner all entries; sales
  manager their team's (`employees.manager`, ADR 0012); salesperson and operator only their own
  entries (another person's entry answers 404 — ADR 0013 GR-020 note; the roster view must render a
  partial week for them).
- **`week=`** (ADR 0016 GR-028, GR-030): optional; `yyyy-MM-dd`; **names the Monday of the ISO week
  to return**; missing means the **current week in Dhaka**, computed once at the start of the request
  from `IClock` so a request crossing midnight cannot return two weeks. The week is **Monday 00:00
  to Sunday 23:59 Dhaka time**; Friday and Saturday sit inside it. A malformed value → **422**
  naming the field `week`; a well-formed date that is **not a Monday** → **422** naming the field
  `week` with code **`not_a_monday`** (AC13.2; GR-030).
- **Read**: `roster_entries` whose `day` (a Dhaka calendar date) falls inside that Monday–Sunday
  range, narrowed by the scope branch in the data-access layer. Reuses the shared `PageQuery` /
  `PageResult<T>` (default 20, max 100, out-of-range clamped — ruled at bolt 002's checkpoint) since
  the week is a list that can grow with headcount; ordered by `day`, then by shift start as a
  proposal (GR-079's default sort for a list).
- **Answers**: 200 with `{ week: "yyyy-MM-dd" (the Monday), entries: [ { id, employeeId, day,
  shiftId } ] }` — a shape proposal; 422 on `week`; 404 for an unknown caller.

### `POST /roster-entries`

- **Roles**: owner allow; sales manager allow; salesperson and operator deny → 403 (ADR 0013;
  personas §5–§8).
- **Request**: `{ "employeeId": guid, "day": "yyyy-MM-dd", "shiftId": guid }` — the person, the day,
  the shift the brief names (unit brief §Key Operations).
- **Validation (422, `ApiErrorField`)**: `employeeId`, `day`, `shiftId` each missing/blank → named
  field, code `required`; `shiftId` not one of the two stored shifts → named field `shiftId`
  (`out_of_range` from the existing vocabulary, proposal); `day` malformed → field `day`.
- **Rule refusals (422, ADR 0018 GR-045)** — each evaluated before any write, so **nothing is
  stored and the roster is unchanged** (AC13.5, AC14.2):
  1. approved leave covering that person on that day → **field `employeeId`, code
     `on_approved_leave`** (AC13.3). A pending, refused or cancelled request does **not** refuse the
     entry (AC13.4).
  2. the person already has a roster entry on that day, whatever the shift → **field `employeeId`,
     code `already_rostered_that_day`** (AC14.1, AC14.2). One shift per person per day (ADR 0017
     GR-044). An entry for that person on a different day is accepted (AC14.3).
- **Duplicate**: resubmission of an identical stored entry (same employee, day and shift) answers
  **409** (ADR 0018 GR-052).
- **Scope check** — the target person: a manager's write for a person **outside the caller's team**
  is **WAITING** (the model's waiting item 2; ADR 0018 "Left open" — ADR 0013 rules the roles, ADR
  0012 what a manager sees, which record a manager's roster write targets is not stated). The
  design does **not** choose between 403 and 404 here; the owner branch is unaffected (owner sees
  every record, ADR 0012). Recorded, not invented.
- **Answers**: 201 with the stored entry `{ id, employeeId, day, shiftId }` (proposal); 403; 404;
  422 as above; 409.

### `POST /attendance/check-in`

- **Roles**: all four (ADR 0013). The caller checks **themselves** in — employee from the header,
  no body.
- **Rule (ADR 0018 GR-034)**: requires a `roster_entries` row for the caller whose day is today's
  Dhaka date and whose shift's UTC interval contains the moment of the call. Without one → **422
  field `employeeId`, code `not_rostered_now`** (AC12.7), and nothing is stored.
- **Duplicate (ADR 0018 GR-052)**: a second check-in while already checked in → **409**, **no
  second attendance record is stored** (AC12.5).
- **Behaviour**: stores an attendance row with `checked_in_at` (the UTC instant from `IClock`).
  Then — in the same transaction — calls bolt 004's `ILeadAssignmentService` release path
  (requirement 10; ADR 0017 GR-050/GR-051; seam). This bolt writes no assignment rule and no notice.
- **Answers**: 201 with the attendance record `{ id, employeeId, checkedInAt, state }` (proposal);
  422 `not_rostered_now`; 409; 404 unknown caller.
- **WAITING**: at exactly **16:00 Dhaka (10:00 UTC)** one shift ends and the next begins; which
  shift is "current" for the roster condition is not stated (ADR 0017 "Left open"; the model's
  waiting item 1). Marked waiting — no boundary inclusion rule is chosen here.

### `POST /attendance/check-out`

- **Roles**: all four (ADR 0013). The caller checks **themselves** out.
- **Behaviour**: finds the caller's open attendance record (not checked out, not `out`), writes
  `checked_out_at` (UTC, from `IClock`) on the **same** record (AC12.2) and the state **`out`**
  (ADR 0016 GR-033: `POST /attendance/check-out` writes `out`, as does the per-minute job at shift
  end). A checked-out person counts as **away even while the shift is still running** (AC12.3;
  MR-5) — that is the `AtWorkRule`'s reading, not a second rule here.
- **Answers**: 200 with the attendance record (proposal).
- **WAITING**: what check-out answers when the caller has no open attendance record is not ruled;
  recorded, not invented.

## Data Model

Four of the ten tables; no eleventh. All keys GUID (ADR 0015); timestamps UTC instants stored as
`datetimeoffset` with offset zero, as bolt 002's `first_contacted_at` already is (ADR 0002, ADR
0016); dates judged in Dhaka are `date` (`DateOnly`; ADR 0008 — `date` is a first-class SQL Server
type). **GR-054's remainder is proposed here and confirmed at the checkpoint.**

### Table `shifts`

| Column | Type | Null | Notes |
|---|---|---|---|
| `id` | `uniqueidentifier` | no | primary key (ADR 0015) |
| `name` | `nvarchar(11)` | no | the two names the brief gives: `10:00-16:00` and `16:00-22:00` (11 = length of the longer) |
| `start_at` | `datetimeoffset` | no | UTC instant: 04:00 UTC for the first shift, 10:00 UTC for the second (ADR 0016 GR-027) |
| `end_at` | `datetimeoffset` | no | UTC instant: 10:00 UTC for the first shift, 16:00 UTC for the second |

- **Check**: `ck_shifts_name` limits `name` to the two values (a second guard behind invariant S1).
- **Seed**: exactly these two rows (AC13.1; ADR 0022 seed; `SeedRoster.cs`). No third row.

### Table `roster_entries`

| Column | Type | Null | Notes |
|---|---|---|---|
| `id` | `uniqueidentifier` | no | primary key |
| `employee_id` | `uniqueidentifier` | no | FK → `employees.id`, no cascade delete |
| `shift_id` | `uniqueidentifier` | no | FK → `shifts.id`, no cascade delete |
| `day` | `date` | no | **a calendar date**, judged in Dhaka (ADR 0020 GR-064; ADR 0002). `DateOnly` |

- **Indexes**:
  - `ux_roster_entries_employee_id_day` — **unique** on (`employee_id`, `day`). One shift per person
    per day (ADR 0017 GR-044): the database refuses a second entry the domain also refuses.
  - `ix_roster_entries_day_employee_id` on (`day`, `employee_id`) — serves the week read and the
    scope filter in one index.
- **No cascade**: deleting an employee or a shift must never silently delete the roster.

### Table `leave_requests`

| Column | Type | Null | Notes |
|---|---|---|---|
| `id` | `uniqueidentifier` | no | primary key |
| `employee_id` | `uniqueidentifier` | no | FK → `employees.id`, no cascade delete |
| `start_date` | `date` | no | the start the employee names; Dhaka date |
| `end_date` | `date` | no | the end the employee names; Dhaka date |
| `status` | `nvarchar(9)` | no | default `'pending'`; **exactly four values**: `pending`, `approved`, `refused`, `cancelled` (9 = length of the longest, ADR 0018 GR-018). Check constraint `ck_leave_requests_status` built from the four |
| `working_days` | `int` | no | counted in working days (ERD; ADR 0001); computed at creation by `WorkingDayCalendar` |

- **Check**: `ck_leave_requests_dates` — `end_date >= start_date` (second guard behind AC10.4).
- **Index**: `ix_leave_requests_employee_id_status_start_date_end_date` on (`employee_id`, `status`,
  `start_date`, `end_date`) — serves the absence lookup (`HasApprovedLeaveCovering`) and the roster
  refusal 1.
- **No route sets `refused` or `cancelled`** (ADR 0018 GR-018); those values exist so AC11.4 and
  AC11.5 are provable (a test fixture or SQL insert is the only writer).

### Table `attendance`

| Column | Type | Null | Notes |
|---|---|---|---|
| `id` | `uniqueidentifier` | no | primary key |
| `employee_id` | `uniqueidentifier` | no | FK → `employees.id`, no cascade delete |
| `checked_in_at` | `datetimeoffset` | no | UTC instant from `IClock` (ERD; ADR 0002) |
| `checked_out_at` | `datetimeoffset` | **yes** | absent until check-out; set on the **same** record (ERD; AC12.2) |
| `state` | `nvarchar` | no | the attendance state. The words the sources name are **`away`** and **`out`** (ADR 0016 GR-033) and the checked-in state drawn by `uml.md` §3 as "Checked in". **WAITING**: the literal spelling of the checked-in value is not ruled — no literal is invented here; until ruled the "checked in" predicate reads `checked_out_at IS NULL AND state <> 'out'` |

- **Index**: `ix_attendance_employee_id_checked_in_at` on (`employee_id`, `checked_in_at`) — serves
  the caller's open-record lookup and the per-minute job's scan.
- **No correction**: no endpoint updates an attendance row after the fact (ADR 0018 GR-034).

### Migration and seed

- **One migration** for the four tables, `AddShiftsRosterLeaveAttendance` (name proposal),
  committed with the model change (unit brief §Data Storage; bolt 001/002 pattern).
- **Seed** in `Data/Seed/SeedRoster.cs` partial class (ADR 0022 GR-024/025/026/078): the two shifts;
  a roster covering **Sunday–Thursday** (the working days, ADR 0001); a senior salesperson on
  approved leave — fictional, `example.com` addresses; the six operators split three and three
  across the two shifts.

## Scope checks (ADR 0012, ADR 0013, ADR 0018)

- **The one scope branch** lives in the data-access layer, never in an endpoint (ADR 0003, ADR
  0012; `coding-standards.md` §"Scope lives in the data-access layer"):
  - **owner** — no filter (ADR 0012: the owner sees every record);
  - **sales manager** — employees whose `employees.manager` names the caller (the nullable
    self-referencing FK; an employee with no manager is in no team);
  - **everyone else** — the caller's own `employee_id` only.
- Reuse bolt 002's `Caller` and `ScopeQueries.VisibleTo`; bolt 002's design already says `VisibleTo`
  becomes generic when leave or attendance needs it — this is that point, one shared piece, not a
  copy.
- **404, never 403**, for a record outside the caller's scope; the body is indistinguishable from a
  missing record (ADR 0018 GR-015; AC10.6, AC12.6, AC13.6).
- **403** only when the role may not call the route at all (ADR 0018; ADR 0013 matrix) —
  `POST /leave-requests/{id}/approve` for salesperson/operator and `POST /roster-entries` for
  salesperson/operator. **WAITING**: the manager's `POST /roster-entries` target outside their team
  (see the endpoint).
- Per-endpoint scope read: `GET /roster` narrows to own entries for salesperson/operator (ADR 0013);
  `POST /leave-requests/{id}/approve` narrows to team for a manager, and their own request is
  outside it; `GET /roster` and the leave approval answer 404 out of scope.

## Working-day counting rule

`WorkingDayCalendar.CountWorkingDays(startDate, endDate)` — value object `WorkingDays`:

1. Both dates are Dhaka calendar dates (`DateOnly`); the range is **inclusive** of start and end.
2. **Friday and Saturday are the weekend and are not counted; Sunday is a working day** (ADR 0001).
3. Each working day covered is counted once (AC11.1, AC11.2).
4. The count is stored on the request as `leave_requests.working_days` at creation and never
   recomputed at read time.
5. The same calendar is the one the 2-working-hour clock of bolt 004 shares — it belongs in
   `Common/` per `coding-standards.md` §File Organization (Tareq's; requested through
   `aidlc-docs/aidlc-state.md`), not copied.

Example transcribed from ADR 0001: a request covering a Friday and a Saturday counts neither;
Sunday–Thursday each count once.

## The clock and the Dhaka/UTC boundary

- **`IClock`** (`Common/Clock.cs`, injected; `coding-standards.md` §"The clock is injected"): every
  rule takes its "now" from it — `DateTimeOffset` (bolt 002 design). Nothing calls `DateTime.UtcNow`
  or `Now`; the guard's rule 5 refuses wall-clock `now`.
- **Stored UTC, judged Dhaka** (ADR 0002): every timestamp column (`checked_in_at`,
  `checked_out_at`, `start_at`, `end_at`) is stored with offset zero; every date decision is Dhaka
  (`Asia/Dhaka`, UTC+6, no DST — ADR 0016).
- **Two conversions, in one helper**: (a) the Dhaka date of an instant — used for "today's Dhaka
  date" in check-in and in the `AtWorkRule`; (b) the Monday of the ISO week of a Dhaka date —
  used by `GET /roster` default and validation. Computed once per request (ADR 0016 GR-030) from the
  single `now` the endpoint takes from `IClock` — a request crossing midnight cannot see two days.
- **Shift interval containment**: a shift's `start_at`/`end_at` are UTC instants; "running now" is
  `start_at <= now < end_at` in UTC — the **exact boundary at 16:00 Dhaka / 10:00 UTC is WAITING**
  (ADR 0017 "Left open"); the half-open shape is shown as the proposal, not a ruling.
- **The per-minute job** (bolt 004's `LeadDeadlineJob`, Tareq): closes a missed check-out at shift
  end — `away → out`, idempotent, a `PeriodicTimer` with a one-minute period (ADR 0016 GR-033; ADR
  0022 GR-009). This bolt provides the repository write it calls (`CloseAtShiftEnd`), nothing more.

## The "at work" decision — one place

`AtWorkRule` (domain name from the model) is the single implementation of the three conditions of
requirement 9, read by bolt 004's eligibility query:

```
AtWork(employeeId, now):
  1. rostered  — a roster_entries row for employeeId on the Dhaka date of `now`, naming the shift
                 whose UTC interval contains `now`  (boundary instant: WAITING)
  2. checked in — an attendance record for employeeId with checked_out_at IS NULL and state <> 'out'
  3. not on approved leave — no leave_requests row for employeeId with status = 'approved'
                 covering the Dhaka date of `now`
```

Absence is **approved leave only**; pending, refused and cancelled leave never make a person absent
(AC10.3, AC11.3–AC11.6; MR-5). Away is not-checked-in, or checked in then checked out, even
mid-shift (AC12.3, AC12.4). Bolt 004 reads this one rule; it is not written a second time (ADR 0005,
ADR 0017; `bolt.md` Notes).

## Error Contract

The typed body bolt 001 delivered — `ApiErrorResponse`/`ApiErrorField` in `Common/ApiError.cs`:
`{"errors":[{ "field": "...", "code": "...", "message": "..." }]}` — one `ApiException` per refusal
built with `ApiErrorResponse.Of(...)`, mapped to the status by `ApiExceptionHandler`. Screen
displays the errors verbatim (`instructions.md` §Build item 8).

| Situation | Status | Field | Code |
|---|---|---|---|
| `X-Employee-Id` missing or not a GUID | 422 | `X-Employee-Id` | `required` |
| `start` / `end` missing on a leave request | 422 | the field | `required` |
| leave `end` earlier than `start` (AC10.4) | 422 | `end` | precondition on `end` — **not ruled by a source**; the contract's existing vocabulary only (proposal, confirm at checkpoint) |
| roster entry: person on approved leave that day (AC13.3) | 422 | `employeeId` | **`on_approved_leave`** (ADR 0018 GR-045) |
| roster entry: person already rostered that day (AC14.1) | 422 | `employeeId` | **`already_rostered_that_day`** (ADR 0018 GR-045) |
| check-in: no roster entry for a running shift (AC12.7) | 422 | `employeeId` | **`not_rostered_now`** (ADR 0018 GR-034) |
| `week=` malformed | 422 | `week` | existing vocabulary (proposal) |
| `week=` a well-formed non-Monday date | 422 | `week` | **`not_a_monday`** (ADR 0016 GR-030) |
| roster entry: `shiftId` not one of the two shifts | 422 | `shiftId` | `out_of_range` (existing vocabulary, proposal) |
| duplicate check-in / identical roster entry (AC12.5; GR-052) | **409** | — | the duplicate error, same shape |
| record missing or outside scope (AC10.6, AC12.6, AC13.6) | **404** | — | one body, indistinguishable (ADR 0018 GR-015) |
| role may not call the route (ADR 0018) | **403** | — | the denied-role error |

The word list in `Common/` is the only source of code words: `on_approved_leave`,
`already_rostered_that_day`, `not_rostered_now`, `not_a_monday` are the ruled literals; everything
else comes from the existing vocabulary (`required`, `out_of_range`) — no new word invented.

## Sequences

### Roster entry (`POST /roster-entries`)

```mermaid
sequenceDiagram
    autonumber
    participant C as Caller (owner / sales manager)
    participant API as API<br/>POST /roster-entries
    participant R as RosterRefusalCheck
    participant DB as Database

    C->>API: X-Employee-Id, { employeeId, day, shiftId }
    alt role is salesperson or operator
        API-->>C: 403
    else input missing or shiftId not one of the two
        API-->>C: 422 naming the field — nothing stored
    else approved leave covers that person on that day
        API-->>C: 422 employeeId / on_approved_leave — nothing stored
    else person already rostered that day (any shift)
        API-->>C: 422 employeeId / already_rostered_that_day — existing entry unchanged
    else identical entry already stored
        API-->>C: 409
    else clear
        API->>R: both refusals pass
        API->>DB: INSERT roster_entries (one SaveChanges)
        API-->>C: 201 the stored entry
    end
```

### Check-in (`POST /attendance/check-in`)

```mermaid
sequenceDiagram
    autonumber
    participant C as Caller
    participant API as API<br/>POST /attendance/check-in
    participant DB as Database<br/>SERIALIZABLE transaction
    participant A as ILeadAssignmentService<br/>(bolt 004)

    C->>API: X-Employee-Id
    Note over API,DB: BEGIN TRANSACTION at SERIALIZABLE (ADR 0010)
    alt already checked in
        API-->>C: 409 — no second attendance record
    else no roster entry for a running shift (now in UTC interval)
        API-->>C: 422 employeeId / not_rostered_now
    else rostered and not checked in
        API->>DB: INSERT attendance (checked_in_at = now UTC, state = checked in)
        API->>A: release waiting leads (same transaction, same lock)
        A->>DB: bolt 004 assigns — this bolt writes no rule
        API->>DB: COMMIT
        API-->>C: 201 the attendance record
    end
```

### Leave request and approval

```mermaid
sequenceDiagram
    autonumber
    participant C as Caller
    participant API as API
    participant Cal as WorkingDayCalendar
    participant DB as Database

    C->>API: POST /leave-requests (X-Employee-Id, start, end)
    alt start or end missing, or end earlier than start
        API-->>C: 422 naming end — nothing stored
    else valid
        API->>Cal: count working days (Dhaka; Friday & Saturday excluded)
        API->>DB: INSERT leave_requests (status = pending, working_days = count)
        API-->>C: 201 the stored request
    end

    C->>API: POST /leave-requests/{id}/approve (X-Employee-Id)
    alt role is salesperson or operator
        API-->>C: 403
    else request missing, or outside the caller's scope (incl. manager's own)
        API-->>C: 404
    else pending and in scope
        API->>DB: UPDATE status = approved (one SaveChanges)
        API-->>C: 200 the approved request — no lead moved (GR-040)
    end
```

## Transactions

- Each write is one ordinary `SaveChanges` — except check-in, below. No lock is taken by the roster,
  leave or check-out paths; the `SERIALIZABLE` assignment lock is bolt 004's (ADR 0010).
- **A refused roster entry stores nothing** (AC13.5, AC14.2): both refusals and the duplicate check
  run before any `INSERT`, so the transaction is a rejection with no partial row. The unique index
  on (`employee_id`, `day`) is the database backstop for the race between two concurrent inserts —
  the loser gets the same `already_rostered_that_day` refusal, never a second row.
- **Check-in** writes the attendance row and then calls bolt 004's release path **in the same
  `SERIALIZABLE` transaction** — it does not open a transaction of its own around the release
  (`docs/work-distribution.md` §"The three cross-unit seams"; ADR 0017 GR-050/051). Two check-ins
  racing for one waiting lead are serialised by that transaction.
- **No notice** is written by this bolt; bolt 004 originates all three notices (ADR 0020 GR-053).

## Security Design

| Concern | Approach |
|---|---|
| Authentication | None connected (ADR 0011); `X-Employee-Id` is the explicit parameter, trusted as given, carrying ADR 0011's comment |
| Authorisation | Role check first (ADR 0013 matrix) → 403; scope branch in the data-access layer (ADR 0012) → 404; never in an endpoint |
| Existence leak | One scoped query, one 404 body for missing and out-of-scope (ADR 0018 GR-015) |
| Personal data | No employee name or login in logs (SRS-096); the routes log business events only (leave approved, roster refusal, check-in) at `info`/`warn` |
| Seed | Fictional, `example.com` addresses, no real personal data (ADR 0022) |

## NFR Implementation

| Requirement | Approach |
|---|---|
| Dhaka judgement provable at a fixed instant | `IClock` injected; the boundary tests run at fixed instants (unit brief §Success Criteria) |
| UTC stored, Dhaka judged | `datetimeoffset` offset zero; `date` for Dhaka dates; one conversion helper |
| Scope in the data-access layer | `VisibleTo` shared with bolt 002, not copied |
| Working-day correct (Friday/Saturday) | `WorkingDayCalendar` in `Common/`, shared with bolt 004's clock, never a date library's default |
| Input validated on the server | domain factory/check per rule; refusals as `ApiException` with `ApiErrorField` |
| Paging | `PageQuery`/`PageResult<T>` for the roster read (20/100, clamped) |

## Tests (fewest that prove the rules, planned for the test stage)

**Unit, `SutoliTees.Tests`:**

| Rule | Test |
|---|---|
| AC11.1 | `a_leave_request_covering_a_friday_and_a_saturday_counts_neither` |
| AC11.2 | `a_leave_request_covering_only_working_days_counts_each_once` |
| AC10.4 | `a_leave_request_ending_before_it_starts_is_refused_naming_end` |
| AC11.3–AC11.6 | `only_approved_leave_makes_a_person_absent` (theory over the four statuses) |
| AC12.3, AC12.4 | `a_checked_out_or_not_checked_in_person_is_away_mid_shift` |
| AC13.3, AC13.4 | `an_approved_leave_refuses_the_roster_entry_and_a_pending_request_does_not` |
| AC14.1, AC14.3 | `a_second_shift_on_the_same_day_is_refused_and_a_different_day_is_accepted` |

**HTTP, `SutoliTees.Api.Tests` (SQLite where the rule is a `WHERE`/validation; SQL Server where the
constraint or the job is the rule):**

| Rule | Test |
|---|---|
| AC10.1, AC10.2 | `an_employee_requests_leave_and_an_approver_approves_it` |
| AC10.6 | `a_leave_request_outside_scope_answers_404` |
| AC12.1, AC12.2 | `an_employee_checks_in_and_checks_out_on_the_same_record` |
| AC12.5 | `a_second_check_in_answers_409_and_stores_no_second_record` |
| AC12.7 | `a_check_in_without_a_roster_entry_for_a_running_shift_answers_not_rostered_now` |
| AC13.2 | `the_roster_for_a_week_lists_who_works_which_day_and_shift`; `a_non_monday_week_answers_not_a_monday` |
| AC13.3, AC14.1 | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` |
| AC13.6 | `a_salesperson_reads_only_their_own_roster_entries` |
| ADR 0013 | `a_denied_role_answers_403` (approve as salesperson; roster entry as salesperson) |
| ADR 0016 GR-033 | `the_per_minute_job_closes_a_missed_check_out_idempotently` (SQL Server) |

## Waiting on ruling

Carried from the model, unchanged — **not** decided here:

1. **Shift-boundary instant** — at exactly 16:00 Dhaka (10:00 UTC) which shift is "current" for a
   check-in and for the `AtWorkRule` (ADR 0017 "Left open"). The half-open interval is shown as a
   proposal only.
2. **`POST /roster-entries` for a person outside the caller's team** — the manager's branch target
   (ADR 0018 "Left open").
3. **Refused/cancelled leave through the API** — the states exist, no route sets them (ADR 0018).

Raised by this stage, to confirm or rule:

4. **Literal spelling of the attendance checked-in state value** (the sources name `away` and `out`
   only; `uml.md` §3 draws "Checked in").
5. **Code word and status for leave `end` earlier than `start`** — field `end` is ruled (AC10.4);
   the code word is not.
6. **What approving a non-pending request, and checking out with no open record, answer.**
7. **GR-054 remainder** — the columns, types, indexes, nullability and constraints proposed above
   for the four tables, confirmed at this checkpoint.

No other gap row touches this unit: the register's only open rows are GR-080 and GR-088, neither in
this area (`aidlc-docs/gap-register.md`).
