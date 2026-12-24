---
id: ddd-02-technical-design
bolt: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T14:05:00Z'
---

# Technical design — bolt 004-lead-assignment

**Stage 2 of 5: design.** Documentation only — no source code was read, analysed or modified.
Follows the approved model (`ddd-01-domain-model.md`). Every value below is transcribed from a cited
source; where the sources leave a value open it is marked **WAITING** and no value is invented.
Component names are the model's proposed names plus the task's names (`AssignmentService`,
`EligibilityQuery`, `Ranking`, `WorkClock`, `AssignmentJob`); the seam `ILeadAssignmentService` in
`Domain/Assignment/` is named by `docs/work-distribution.md` §"The three cross-unit seams".

**Stack** (ADR 0008): .NET 10 minimal API, EF Core 10, SQL Server 2022.
**Sign-in** (ADR 0011): set up, not connected — the caller identity is an explicit parameter.
**Sources:** the unit brief; stories 015–021; ADRs 0001, 0002, 0003, 0005, 0006, 0008, 0010, 0011,
0012, 0013, 0015, 0016, 0017, 0018, 0020, 0021, 0022; bolt 003's approved design
(`ddd-02-technical-design.md`); bolt 002's approved design (pass 5); `docs/work-distribution.md`
§2a and §"The three cross-unit seams"; `memory-bank/standards/coding-standards.md`.

## Architecture Pattern

Domain-driven layout (`coding-standards.md` §File Organization): rules in `Domain/Assignment/`,
persistence configuration in `Data/`, endpoints map routes only. **One implementation of the
assignment decision, reached by three callers** — `POST /leads` (bolt 002's endpoint), the check-in
release (bolt 003's endpoint), and the per-minute job — so there is no second copy of the
fewest-open rule to drift (ADR 0010; `bolt.md` Notes; `docs/work-distribution.md` §"The three
cross-unit seams").

## Layer Structure

| Layer | Content | Path | Owner |
|---|---|---|---|
| Seam contract | `ILeadAssignmentService` — `AssignAsync(lead, callerId, ct)` and the release path; written first so bolts 002 and 003 code against it | `src/api/SutoliTees/Domain/Assignment/ILeadAssignmentService.cs` | Tareq |
| Domain | `AssignmentService`, `EligibilityQuery`, `Ranking`, `WorkClock`, `NoticeWriter` | `src/api/SutoliTees/Domain/Assignment/` | Tareq |
| Assignment reads | Eligibility reads bolt 003's `AtWorkRule` (never re-derived) plus `employees.role` / `isSenior`; open-lead count and last-received lead read `leads` / `lead_owner_history` | `Domain/Assignment/` | Tareq |
| Worker | `AssignmentJob` — in-process `BackgroundService` on a one-minute `PeriodicTimer` | `src/api/SutoliTees/Jobs/LeadDeadlineJob.cs` | Tareq |
| Reused, not changed | `IClock` (`Common/Clock.cs`), `WorkingDayCalendar` (`Common/`, shared with bolt 003), `ApiErrorField` / `ApiErrorResponse` / `ApiException` / `ApiExceptionHandler`, `CallerResolver` (`X-Employee-Id`), `PageQuery` / `PageResult<T>`, `ScopeQueries.VisibleTo`, `Lead.AssignTo` / `OwnershipChange` (bolt 002), `AtWorkRule` (bolt 003) | `Common/`, `Domain/Leads/`, `Domain/Access/`, `Domain/Shifts/` | Tareq / bolt 002 / bolt 003 |

**Seams (write the interface, not the implementation, first).** `POST /leads` stores the lead and
then calls `ILeadAssignmentService.AssignAsync(lead, callerId, ct)`; `POST /attendance/check-in`
writes the attendance row and then calls the same service's release path **inside the same
`SERIALIZABLE` transaction**; `AssignmentJob` calls the same service per due lead
(`docs/work-distribution.md` §"The three cross-unit seams"; ADR 0010; ADR 0017 GR-050/GR-051).

## Assignment engine components

Proposed names; the rules and boundaries are fixed by the cited ADRs.

### `EligibilityQuery`

Reads the candidate set at `now` (from `IClock`): every `employees` row whose `role = salesperson`
(ADR 0015 GR-023 — an operator is never a candidate) for whom bolt 003's **`AtWorkRule`** holds
(ADR 0005; bolt 003 design §"The 'at work' decision — one place"):

1. **rostered** — a `roster_entries` row for the employee on the Dhaka date of `now`, naming the
   shift whose UTC interval contains `now` (ADR 0016 GR-027; ADR 0020 GR-064; the exact 16:00
   Dhaka boundary instant is **WAITING** — ADR 0017 "Left open");
2. **checked in** — an `attendance` record with `checked_out_at IS NULL AND state <> 'out'` (bolt
   003's predicate; the literal checked-in value is bolt 003's waiting item); a checked-out
   person counts as away even mid-shift (MR-5; AC15.5);
3. **not on approved leave** — no `leave_requests` row with `status = approved` covering the Dhaka
   date of `now`; pending, refused and cancelled never disqualify (ADR 0018 GR-018; AC15.6).

Then the **seniority gate** — a filter, not a preference (ADR 0005; ADR 0015 GR-023; ADR 0017
GR-047): when `lead.quantity >= 100`, the candidate set is narrowed to `isSenior` salespeople; a
99-piece lead may go to a junior (AC16.3); if no senior is eligible the lead waits (AC16.4). The
gate reads `leads.quantity` **as a whole** (GR-047).

On reassignment the query excludes the previous owner (ADR 0017 GR-037) and is re-run **at the
moment of the move** — there is no stored next-owner column (GR-042). Eligibility is global across
salespeople; ADR 0012 scope governs what a caller may *see*, not who may receive a lead.

### `Ranking`

Orders the eligible candidates once (ADR 0017 GR-035, GR-039, GR-041):

1. **fewest open leads** — a lead is **open** while its stage is `new`, `contacted` or `quotation`
   (GR-035); the count is every open lead currently held by the salesperson, **all-time, no window**
   (GR-041);
2. **wait since last lead** — the earliest `created_at` of the lead that salesperson **most recently
   received**, whether or not they still hold it (GR-039);
3. **never-held ranks first** — a salesperson who has never held a lead is treated as having waited
   longer than anyone (GR-039; AC17.6).

One definition of "open" is read by the count, the one-owner-per-open-lead check and (minus
`contacted`) the job's scan (ADR 0017 Consequences). ADR 0017 Consequences names two indexes this
needs on `leads`: **`(owner_id, stage)`** and **`(owner_id, created_at)`**; bolt 002's
`ix_leads_owner_id_deadline` serves neither.

### `WorkClock`

The 2-working-hour deadline, **computed, never stored as a fixed offset** (ADR 0006;
ADR 0017 GR-036). Its rules:

- **starts at assignment and restarts from zero on every reassignment**; a waiting lead consumes
  nobody's two hours (ADR 0017 GR-036; AC20.7);
- counts **only shift hours on working days**: the two shifts 10:00–16:00 and 16:00–22:00 Dhaka
  (stored as 04:00–10:00 and 10:00–16:00 UTC instants, ADR 0016 GR-027) count; **Friday and
  Saturday are the weekend and contribute no shift hours** (ADR 0001; AC20.3); time outside the
  shift hours does not count (AC20.4);
- judged in **`Asia/Dhaka`** (UTC+6, no DST) (ADR 0002; ADR 0016; AC20.5);
- takes its "now" and the assignment instant from the injected **`IClock`**; nothing calls
  `DateTime.UtcNow`. The working-day calendar is bolt 003's shared `WorkingDayCalendar` in
  `Common/`, never copied (bolt 003 design §"Working-day counting rule");
- **worked example (acceptance): 21:30 Thursday → 11:30 Sunday** (AC20.2; ADR 0006): 21:30 is
  outside both shifts, Friday and Saturday are the weekend, the clock resumes at 10:00 Sunday and
  runs two hours to 11:30.

`WorkClock.DueAt(assignedAt)` walks forward from `assignedAt` through shift intervals of working
days until two hours of shift time accumulate. Signature is a proposal.

### `AssignmentService`

The one implementation behind `ILeadAssignmentService`:

- `AssignAsync(lead, callerId, ct)` — the entry for `POST /leads`;
- the release path called by `POST /attendance/check-in` in bolt 003's transaction;
- the move path called by `AssignmentJob` for each due lead.

Each call runs **one `SERIALIZABLE` transaction** (see below), catches SQL Server error **1205**
as a deadlock victim → nothing written → **409**, never 500 (ADR 0010), and writes notices
**after the commit** (ADR 0010; AC17.3, AC18.3).

Waiting-lead release (ADR 0017 GR-049, GR-050, GR-051; AC18.4–AC18.6): open leads with a null
owner, **longest-waiting first** by the order they began waiting; **every waiting lead is retried
on every check-in**; a check-in releases as many leads as it has eligible salespeople for; two
check-ins racing are serialised by the `SERIALIZABLE` transaction (GR-050); a check-in by someone
ineligible releases nothing (AC18.5).

### `NoticeWriter`

One `notifications` row **per recipient**, written **after the commit, never inside the
transaction** (ADR 0020 GR-053; ADR 0010). Recipients:

| Notice | Trigger | Recipient | Source |
|---|---|---|---|
| Assignment | salesperson receives a lead | that salesperson | requirement 9; AC17.3 |
| Reassignment | lead moves on | previous owner (GR-037) and the manager (requirement 11) | ADR 0017 GR-037; AC20.6, AC21.3 |
| Waiting | nobody eligible — lead stored ownerless | **every holder of the `sales_manager` role** | requirement 10; ADR 0018 GR-022; AC18.3 |
| Deadline move | job moves a lead past its deadline | every holder of the `sales_manager` role | requirement 11; AC21.3 |
| Missed follow-up | `next_follow_up_date` passed while open, once per lead-date pair | every holder of the `sales_manager` role | ADR 0020 GR-067 |

A manager notice to several managers writes **one row per manager** (ADR 0020 GR-053; ADR 0018
GR-022). `kind` is a short discriminator the code defines; `body` is written by the server at the
moment of the event — **the wording is WAITING** (ADR 0020 "Left open": "the text of each notice
body is written by the implementer"). The client pulls notices on load; marking read sets
`read_at`; there is no delete (GR-053) — see the API surface note below on the absent read route.

### `AssignmentJob` (`Jobs/LeadDeadlineJob.cs`)

In-process `BackgroundService` on a .NET **`PeriodicTimer` with a one-minute period**, one API
instance in compose (ADR 0022 GR-008, GR-009; AC21.1, AC21.8). Three duties, each **idempotent per
run**:

1. **Move due leads** (ADR 0006; ADR 0017 GR-035, GR-037, GR-038, GR-042; AC21.2–AC21.7): scan is
   the brief's own test — "not moved to `contacted` within 2 working hours" — i.e. open leads
   **minus those already contacted** (GR-035; a `quotation` lead reached `contacted` first and
   `first_contacted_at` is always set, ADR 0021 GR-087 — the measurement the job reads is the
   assignment instant / `first_contacted_at`, bolt 002). A lead already at `contacted` is left
   alone (AC21.5); a lead already moved by an earlier run is not moved again (AC21.4). Each due
   lead is moved through
   `AssignmentService` — the same path and the same lock (AC21.6) — re-running eligibility at the
   moment of the move, excluding the current owner (GR-037, GR-042), writing one
   `lead_owner_history` row (AC21.7) and a manager notice after commit (AC21.3). **A lead may move
   without limit** (GR-038): no cap, each move writes a history row and a notice (growth accepted,
   GR-062). If nobody else is eligible the lead **waits with no owner** and the manager is told;
   it never returns to the person who just lost it (GR-037);
2. **Close missed check-outs at shift end** — `away → out`, idempotent (ADR 0016 GR-033; bolt 003
   design §"Transactions" — bolt 003 provides the repository write `CloseAtShiftEnd`);
3. **Missed follow-up notice** — a lead whose `next_follow_up_date` passed while open is noticed
   once per lead-date pair (ADR 0020 GR-067).

Idempotency per run: a lead moved this run has its deadline restarted from the new assignment
(GR-036), so a re-scan in the same minute does not find it due; the attendance close skips rows
already `out`; the follow-up notice is once per pair. Scheduling mechanism is no longer pending
(ADR 0022 GR-009; GR-008).

## API surface

The surface is closed: **the ten endpoints the brief lists plus `GET /health`** — no customer, no
employee and **no notification endpoint** (ADR 0021 GR-066; `scripts/guard-scope.mjs`
`ALLOWED_ROUTES`). **This bolt owns no path of its own**; its rule runs inside bolt 002's `POST
/leads`, bolt 003's `POST /attendance/check-in`, and the job.

| Route | Owner | Bolt 004's change |
|---|---|---|
| `POST /leads` | bolt 002 | body inside the `SERIALIZABLE` transaction: lead stored, then assignment runs; **201 Created** whether assigned or waiting (GR-049); deadlock → **409** (ADR 0010); operator deny → **403** (ADR 0013, ADR 0018); a lead that cannot be assigned is stored with **no owner** and the body says it is waiting; notices after commit |
| `GET /leads` | bolt 002 | permitted as the paged read `AGENTS.md:69`/`instructions.md:78` names (guard rule 2; GR-066 keeps the closed list) — the list shows an owner or the waiting (ownerless) state; scope unchanged (`VisibleTo`, ADR 0012); paging 20/100 clamped (bolt 002 checkpoint) |
| `PATCH /leads/{id}/stage` | bolt 002 | forward only, `won`/`lost` terminal (ADR 0021 GR-087); a move to `contacted` sets `first_contacted_at` and takes the lead out of the job's scan (AC21.5; GR-087 closes ADR 0006's quotation case); **no owner change → no `lead_owner_history` row** (bolt 002 pass 5); roles per ADR 0013: owner allow, manager own team, salesperson own leads, operator deny → 403 |
| `GET /notifications` | — | **not a route**: ADR 0021 GR-066 says "no notification endpoint" and guard rule 2's `ALLOWED_ROUTES` has none. ADR 0020 GR-053 says the client pulls notices on load — but no route to read or mark them read is named. **Recorded, not invented**: the read path is a waiting item, no route is added |

No version prefix on any route. Roles transcribed from ADR 0013's matrix: `POST /leads` — owner
allow, sales manager allow, salesperson allow, operator **deny**; **creating a lead does not make
the creator its owner** (ADR 0013). Caller from `X-Employee-Id` (ADR 0011) through
`CallerResolver`; missing/non-GUID header → 422 naming `X-Employee-Id` (bolt 002/003 pattern);
unknown employee id → 404. Order of checks: caller header (422), role (403), scope/record lookup
(404), input (422), then the assignment.

## Scope checks (ADR 0012, ADR 0013, ADR 0018)

- **One scope branch, in the data-access layer, never in an endpoint**: owner — no filter; sales
  manager — employees whose `employees.manager` names the caller (nullable self-referencing FK);
  everyone else — the caller's own `employee_id` (ADR 0012). Reuses bolt 002's
  `ScopeQueries.VisibleTo`; nothing new is written here.
- **404, never 403**, for a record outside scope, indistinguishable from missing (ADR 0018 GR-015).
- **403** only when the role may not call the route at all (ADR 0013; ADR 0018) — the operator on
  `POST /leads` and `PATCH /leads/{id}/stage`.
- **Scope does not select the owner**: eligibility and ranking are over all eligible salespeople
  (requirement 9); the caller's scope only decides which leads they can see.
- **WAITING**: what a sales manager sees of an ownerless (waiting) lead is not stated by ADR 0013
  ("Left open"; bolt 002 pass 5 records it too). Not decided here.

## The assignment transaction (exact boundary)

ADR 0010's transaction, with GR-043's write order: **the lead row is written first, then
assignment runs**; one unit of work, nothing else inside.

```text
BEGIN TRANSACTION at SERIALIZABLE            (EF Core: db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct))
  1. POST /leads only: INSERT the lead row with owner = NULL   (GR-043; GR-049)
  2. READ eligibility  -> EligibilityQuery: employees + bolt 003 AtWorkRule + seniority gate   (ADR 0005; ADR 0015; ADR 0017)
  3. READ open-lead counts per eligible salesperson            -> Ranking step 1 (GR-035, GR-041)
  4. READ each candidate's most recent received lead created_at -> Ranking step 2/3 (GR-039)
  5. WRITE the owner via Lead.AssignTo(owner, now)             -> owner column
  6. WRITE exactly one lead_owner_history row (same SaveChanges as the owner; new owner + UTC changed_at) (AC19.6; GR-061)
COMMIT (releases the range locks)
--- after commit, outside the transaction ---
  7. NoticeWriter writes notifications rows (one per recipient) (ADR 0010; ADR 0020)
```

- **What is read inside**: `employees` (`role`, `isSenior`), `shifts`, `roster_entries`,
  `attendance`, `leave_requests` (via `AtWorkRule`), `leads` (stage/owner for counts),
  `lead_owner_history` (last received lead).
- **What is written inside**: the `leads` row (insert on `POST /leads`, owner on assignment) and
  the single `lead_owner_history` row. **Nothing else** — no HTTP call, no notice write, no
  unrelated query (ADR 0010 Consequences; AC19.3).
- **Notice after commit**: a failing notice must never roll back a succeeded assignment (ADR 0010).
- **The lead is stored with owner NULL and 201 when nobody is eligible** (GR-049; AC18.1, AC18.7).
  A waiting lead with `stage = new` and a null owner is waiting, not a violation of "one owner per
  open lead" (ADR 0017 Consequences).
- **Deadlock**: SQL Server error **1205** is caught on the transaction, the transaction rolls back,
  nothing is written, and the answer is **409** — never a 500 (ADR 0010; AC19.x).
- **Callers**:
  - `POST /leads` — opens the transaction around the insert + assignment + commit; callers 002's
    endpoint does not open its own.
  - `POST /attendance/check-in` — bolt 003 opens the `SERIALIZABLE` transaction, writes the
    attendance row and calls the release path **in that same transaction** (bolt 003 design
    §Transactions; `docs/work-distribution.md`); the waiting leads released are processed
    longest-waiting first, every waiting lead retried on every check-in (GR-051).
  - `AssignmentJob` — one transaction per due lead (eligibility re-read at the move, GR-042).
- **Drop-isolation test**: the lock test must **fail** when the isolation level is dropped to the
  default, or it guards nothing (ADR 0010; `bolt.md` Notes).
- **No table is added by this bolt.** Reads `employees` (001), `shifts`/`roster_entries`/
  `leave_requests`/`attendance` (003), reads and writes `leads` and appends `lead_owner_history`
  (002), writes `notifications` (row shape fixed by ADR 0020 GR-053; ownership of the table is an
  open hole, ADR 0015). Eleven tables total, counting `customer_notes` (ADR 0015).

## Notice row shape (ADR 0020 GR-053)

| Column | Rule | Source |
|---|---|---|
| `id` | GUID primary key | ADR 0020 GR-053; ADR 0015 |
| `employee_id` | GUID FK → `employees.id`; one row per recipient | ADR 0020 GR-053 |
| `lead_id` | nullable GUID FK → `leads.id` | ADR 0020 GR-053 |
| `kind` | short discriminator defined in code | ADR 0020 GR-053 |
| `body` | written by the server at the moment of the event | ADR 0020 GR-053 |
| `created_at` | UTC instant | ADR 0020 GR-053; ADR 0002 |
| `read_at` | nullable; set on marking read; no delete | ADR 0020 GR-053 |

SQL types, indexes, nullability constraints beyond the table above are **GR-054 — WAITING**.

## The clock, UTC and Dhaka

- `IClock` (`Common/Clock.cs`) injected everywhere; nothing calls `DateTime.UtcNow` (unit brief;
  ADR 0002, ADR 0006).
- Every timestamp stored in UTC (offset zero); every date decision judged in `Asia/Dhaka` (UTC+6,
  no DST) — ADR 0002, ADR 0016 GR-027.
- "Today" for roster/leave checks is the Dhaka date of `now`; "current shift" is the shift whose
  UTC interval contains `now` — **the exact 16:00 Dhaka (10:00 UTC) boundary is WAITING** (ADR
  0017 "Left open"; bolt 003's waiting item 1).
- `lead_owner_history.changed_at` is stored UTC, shown Dhaka (AC8.4; ADR 0002).

## Error contract

Typed body `{"errors":[{field,code,message}]}` (`Common/ApiError.cs`, bolt 001/002/003 pattern).

| Situation | Status | Source |
|---|---|---|
| nobody eligible → lead stored with no owner | **201** | ADR 0017 GR-049 |
| deadlock victim (error 1205), nothing written | **409** | ADR 0010 |
| role may not call the route (operator on lead routes) | **403** | ADR 0013; ADR 0018 |
| `X-Employee-Id` missing / not a GUID | **422** naming `X-Employee-Id` | bolt 002/003 pattern |
| record missing or outside scope | **404**, one indistinguishable body | ADR 0018 GR-015 |
| no/invalid credential | **401** — only once sign-in connects | ADR 0011; ADR 0018 |

No new status code or code word is invented.

## Tests (planned for the test stage)

**Unit, `SutoliTees.Tests`** — pure rules with a fixed `IClock`:

| Rule | Planned test |
|---|---|
| AC16.1–AC16.4, GR-023, GR-047 | seniority gate: 100 to a senior, 99 may go to a junior, 100 with juniors only waits, gate reads `quantity` whole |
| AC17.1, AC17.2, AC17.6, GR-035, GR-039, GR-041 | fewest open (new/contacted/quotation, all-time), then earliest last-received `created_at`, never-held first |
| AC20.2 | `a_lead_arriving_at_21_30_thursday_is_due_at_11_30_sunday` |
| AC20.3–AC20.5 | Friday/Saturday contribute no shift hours; outside-shift time does not count; judged Dhaka |
| AC20.7, GR-036 | the clock starts at assignment and restarts on reassignment |
| GR-037 | reassignment excludes the previous owner; nobody else eligible → waits |

**HTTP, `SutoliTees.Api.Tests`** — **SQLite (`SqliteApiFactory`) for the CRUD and rule majority**:
`POST /leads` 201 assigned/waiting, 403 operator, 404/422 contracts; `GET /leads` scope and
waiting state; `PATCH /leads/{id}/stage` move to contacted leaves history unchanged; waiting-lead
release at an eligible check-in and not at an ineligible one; one history row per assignment.
**SQL Server (`SqlServerApiFactory`, skipped unless `ConnectionStrings__Sutoli` is set) for the
lock and the job**: two concurrent leads never both pick the same salesperson on the same counts
(AC19.1–AC19.3), job vs `POST /leads` (AC19.4), check-in vs `POST /leads` (AC19.5), the job's
tick/idempotency (AC21.1–AC21.7), the shift-end attendance close. **The lock test must fail when
the isolation level is dropped** (ADR 0010). One test per criterion, named after the criterion it
proves (AC15.1–AC21.8).

## Sequences

### `POST /leads` — assignment

```mermaid
sequenceDiagram
    autonumber
    participant C as Caller (owner / manager / salesperson)
    participant API as API POST /leads
    participant DB as Database SERIALIZABLE transaction
    participant S as AssignmentService
    participant N as NoticeWriter

    C->>API: X-Employee-Id, lead input
    alt operator / bad header
        API-->>C: 403 / 422
    else valid
        API->>DB: BEGIN SERIALIZABLE
        API->>DB: INSERT lead (owner NULL)          GR-043
        API->>S: assign(lead, now)
        S->>DB: eligibility + counts + ranking
        alt an eligible salesperson exists
            S->>DB: write owner + one history row
        else nobody eligible
            Note over DB: lead stays ownerless (waiting)
        end
        DB-->>API: COMMIT
        API->>N: notices after commit (assignee / managers)
        API-->>C: 201 (assigned or waiting)
    end
    Note over API: deadlock 1205 -> rollback, nothing written -> 409
```

### Per-minute tick (`AssignmentJob`)

```mermaid
sequenceDiagram
    autonumber
    participant T as PeriodicTimer (1 min)
    participant J as AssignmentJob
    participant S as AssignmentService
    participant DB as Database (SQL Server)

    T->>J: tick(now from IClock)
    J->>DB: scan open leads minus contacted (stage = new) past deadline
    loop each due lead
        J->>S: move(lead, now)
        S->>DB: BEGIN SERIALIZABLE; eligibility (excl. previous owner) + rank; write owner + one history row; COMMIT
        S-->>J: assigned / waiting
        J->>DB: notice after commit (previous owner, every sales manager)
    end
    J->>DB: close missed check-outs at shift end (away -> out, idempotent)
    J->>DB: missed follow-up notices (once per lead-date pair)
```

## Waiting on ruling

Carried from the model, unchanged — **not** decided here:

1. **16:00 Dhaka shift boundary** — at exactly 16:00 Dhaka (10:00 UTC) which shift is "current"
   for eligibility is not stated (ADR 0017 "Left open"; ADR 0016 GR-034). The half-open interval
   is bolt 003's proposal only.
2. **GR-054 remainder** — SQL types, indexes, nullability and constraints of `notifications` and
   the two new `leads` indexes ADR 0017 Consequences names (`(owner_id, stage)`,
   `(owner_id, created_at)`); column design of the other tables stays with their bolts (ADR 0015
   "Left open").
3. **Notice wording** — GR-053 fixes the row shape and delivery model; the text of each `body`
   and the `kind` discriminator values are the implementer's (ADR 0020 "Left open").

Raised by this stage, to confirm or rule:

4. **Notification read path** — ADR 0020 GR-053 says the client pulls notices on load and marking
   read sets `read_at`, but ADR 0021 GR-066 closes the API ("no notification endpoint") and guard
   rule 2 has no notifications route. No route is invented; recorded here.
5. **Ownerless (waiting) lead visibility for a sales manager** — ADR 0013 "Left open"; not
   decided here.
6. **Attendance checked-in state literal** — bolt 003's waiting item; eligibility uses bolt 003's
   predicate `checked_out_at IS NULL AND state <> 'out'` until ruled.
7. **`next_follow_up_date` write path** — bolt 002 pass 5 records that no route sets it (GR-066);
   the job's follow-up notice is planned against the column as it stands.

No other gap row touches this unit: the register's only open rows are GR-080 and GR-088, neither
in this area (`aidlc-docs/gap-register.md`). The design stage stops at the human checkpoint.
