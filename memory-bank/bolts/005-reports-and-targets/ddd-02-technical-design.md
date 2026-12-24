---
id: ddd-02-technical-design
bolt: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T14:15:26Z'
---

# Technical design — bolt 005-reports-and-targets

**Stage 2 of 5: design.** Documentation only — no source code was read, analysed or modified, and
no story file was edited. Follows the approved model (`ddd-01-domain-model.md`). Every value below
is transcribed from a cited source; where the sources leave a value open it is marked **WAITING**
or **proposal** and no value is invented. Component names are the model's proposed names plus the
task's names (`LeadReportService`, `FirstContactSpeed`, `WonRevenue`, `TargetService`,
`MoneyFormatter`, `MonthParser`).

**Stack** (ADR 0008): .NET 10 minimal API, EF Core 10, SQL Server 2022.
**Sign-in** (ADR 0014, superseded ADR 0011): connected — the caller is the `employee_id` claim on
the cookie-borne principal (ADR 0023). The `X-Employee-Id` header is retired (ADR 0023
Consequences).
**Sources:** unit brief 005; stories 022–024 (QA-125 … QA-141); ADRs 0001, 0002, 0003, 0006,
0007, 0012, 0013, 0015, 0016, 0018, 0019, 0021, 0023; bolt 001's pass-4 design (sign-in, route
policies); bolt 002's design (pass 2/5: `leads`, `lead_owner_history`, `created_at`,
`ScopeQueries.VisibleTo`); bolt 003's design (`GET /roster?week=`, `WorkingDayCalendar`); bolt
004's design (`WorkClock`, shift intervals; `Ranking`'s open definition); `docs/work-distribution.md`
§2a; `memory-bank/bolts/006-web-and-e2e/ddd-01-domain-model.md`; `aidlc-docs/gap-register.md`.

## Architecture Pattern

Domain-driven layout (`coding-standards.md` §File Organization): rules in `Domain/Reports/` and
`Domain/Targets/`, persistence configuration in `Data/`, endpoints map routes only. **Both routes
are reads** — plain `AsNoTracking` queries, no write transaction, and never bolt 004's
`SERIALIZABLE` lock (which belongs to the assignment path alone; ADR 0010). One definition of
"open" (`new`, `contacted`, `quotation` — GR-035 / ADR 0017), one working-hour clock (ADR 0006's,
shared with bolt 004's `WorkClock`), one month boundary (ADR 0016, ADR 0019), one money formatter
(ADR 0007, ADR 0019) — shared, never copied.

**Blocking gap, carried from the model (WAITING item 1):** ADR 0019 (GR-029) attributes a lead to
the Dhaka calendar month in which **its stage last changed**, but no designed `leads` column
records that moment (bolt 002 pass 2/5 columns: `stage`, `lost_reason`, `first_contacted_at`,
`amount`, `next_follow_up_date` — none; `lead_owner_history` records ownership changes, not stage
changes; the presentation's own `leads` entity has no such column). **This design records the
moment as WAITING and invents no column.** The report's month filter, the target's won-revenue
filter and the seed's "month of leads in each stage" all read that moment; until it is ruled, the
month-attribution filter cannot be implemented. Everything else in this design is unaffected.

## Layer Structure

| Layer | Content | Path | Owner |
|---|---|---|---|
| Report read | `LeadReportService`, `LeadReportReader`, `FirstContactSpeed` | `src/api/SutoliTees/Domain/Reports/` | Rakibul |
| Target read | `Target`, `TargetService`, `TargetReader`, `WonRevenue` | `src/api/SutoliTees/Domain/Targets/` | Rakibul |
| Shared money | `MoneyFormatter` (`৳` + figure, two decimals, banker's rounding) | `src/api/SutoliTees/Common/MoneyFormatter.cs` | Rakibul — shared, like `ApiError` |
| Shared month | `MonthParser` (`month=` `yyyy-MM`, default now in Dhaka, 422) | `src/api/SutoliTees/Common/MonthParser.cs` | Rakibul — shared, like `WeekParser` in bolt 003 |
| Endpoints | `ReportEndpoints.cs`, `TargetEndpoints.cs` — map the routes only | `src/api/SutoliTees/Endpoints/` | Rakibul |
| Configuration | `TargetConfiguration.cs` | `src/api/SutoliTees/Data/Configurations/` | Rakibul |
| Migration | `Data/Migrations/<stamp>_AddTargets.cs` | `src/api/SutoliTees/Data/Migrations/` | Rakibul |
| Seed | `SeedTargets.cs` — partial-class seed method (never edits `Seeder.cs`) | `src/api/SutoliTees/Data/Seed/` | Rakibul |
| Reused, not changed | `IClock` (`Common/Clock.cs`), `CallerResolver` (reads `employee_id` claim — bolt 001 pass 4), `ApiErrorField` / `ApiErrorResponse` / `ApiException`, `PageQuery` / `PageResult<T>`, `ScopeQueries.VisibleTo` (bolt 002), `WorkingDayCalendar` and the shift intervals of `WorkClock` (bolt 003/004, `Common/`), route policies (bolt 001 pass 4) | `Common/`, `Domain/Access/`, `Domain/Leads/`, `Domain/Shifts/`, `Domain/Assignment/` | bolt 001 / 002 / 003 / 004 |

`docs/work-distribution.md` §2a names these paths for unit 005:
`Domain/Reports/`, `Domain/Targets/`, `Endpoints/ReportEndpoints.cs`,
`Endpoints/TargetEndpoints.cs`, `Data/Configurations/TargetConfiguration.cs`,
`Data/Seed/SeedTargets.cs`.

## API Design

The ten-endpoint surface is closed (ADR 0021 GR-066: ten endpoints plus `GET /health`; no other
route, no version prefix). **This bolt owns two** — the exact routes the brief, the SRS and the
unit brief name: `GET /reports/leads?month=` (brief L46; SRS-055) and `GET /targets/me` (SRS-054).

| Endpoint | owner | sales manager | salesperson | operator | Source |
|---|---|---|---|---|---|
| `GET /reports/leads?month=` | allow | allow (own team) | deny → 403 | deny → 403 | ADR 0013; ADR 0018 |
| `GET /targets/me` | deny → 403 | allow (own record) | allow (own record) | deny → 403 | ADR 0013; ADR 0018 |

**Caller identity — the `employee_id` claim from the cookie-borne JWT** (ADR 0014; ADR 0023;
bolt 001 pass 4). Read by the shared `CallerResolver`, which loads the `Employee` and builds the
`Caller` from the record. No query or body parameter names a caller or an employee. No cookie,
expired or invalid token → **401** (ADR 0023; ADR 0018).

**Authorisation — one named policy per route, before any query** (bolt 001 pass 4 design):
`GET /reports/leads` carries the owner + manager policy; `GET /targets/me` carries the sales
manager + salesperson policy. A role not in the route's row answers **403** from the
authorization middleware (ADR 0018; ADR 0013) — the operator and a salesperson on the report, the
owner and operator on the target view. `allow (own …)` is not in the policy: the scope filter
narrows the records (ADR 0013).

### `GET /reports/leads?month=`

- **Roles**: owner allow; sales manager allow (own team); salesperson deny → 403; operator deny
  → 403 (ADR 0013; ADR 0018; GR-012 — closed).
- **`month=`** (ADR 0016 GR-030; SRS OQ-16): optional; **`yyyy-MM`**; missing → **the current
  month, judged in `Asia/Dhaka`**, computed **once at the start of the request** from `IClock`
  (`now` converted to Dhaka, UTC+6, no DST — ADR 0002, ADR 0016 GR-027) so a request crossing
  midnight cannot see two months. A malformed value → **422 naming the field `month`** with the
  `ApiErrorField` shape. The code word for "malformed month" is not ruled by a source; it comes
  from the existing `Common/` vocabulary — **proposal** (bolt 003's precedent: existing
  vocabulary, confirmed at checkpoint). No code word is invented.
- **The month window**: the Dhaka calendar month — `[first instant of the month 00:00 Dhaka, first
  instant of the next month 00:00 Dhaka)` converted to UTC instants, half-open. Dhaka is UTC+6, so
  00:00 Dhaka on the 1st is 18:00 UTC on the last day of the previous month (ADR 0002, ADR 0016).
  Both the report and the target read this one window, from one helper in `Common/`.
- **Rows**: every **salesperson** (`employees.role = 'salesperson'`) in the caller's scope (ADR
  0012 branch, §Scope checks) — a **left join** from salespeople to leads, never an inner join, so
  a salesperson with no leads in the month returns a row with **zero** for won, open and lost
  (AC22.2). Each row: `employeeId`, `name`, `won`, `open`, `lost`. **Open** = `new`, `contacted`
  or `quotation`; **won** = `won`; **lost** = `lost` (GR-035 — ADR 0017; ADR 0021 GR-087 — the
  same definition bolt 004's ranking reads; AC22.6).
- **Per-lead list**: one entry per lead attributed to the month in the caller's scope — `{ leadId,
  ownerEmployeeId, firstContactSpeedHours }` — where `firstContactSpeedHours` is the first-contact
  speed in working hours or **null** for a lead never moved to `contacted` (AC23.1, AC23.2; a
  never-contacted lead stays in the list, not dropped). The list can grow with a month's leads →
  bounded by the shared `PageQuery` / `PageResult<T>` (ADR 0016's `PageQuery`: default 20, max
  100, clamped — ruled at bolt 002's checkpoint); on the report this is the growing list (GR-079 —
  whether it is paged is a proposal here, see Waiting item 3). Order: **proposal** — by employee
  name, then lead id (stable pages; mirrors bolt 002 pass 4's customer-search proposal); GR-079's
  default sort is not ruled.
- **The month attribution of a lead** is the Dhaka month its stage last changed (GR-029 — ADR
  0019). **That moment is WAITING** — the filter is written against it and cannot run until a
  column exists (§"The stage-last-changed moment").
- **WAITING**: a lead with no owner (a waiting lead, GR-049 — ADR 0017) belongs to no salesperson
  and so counts under no row; whether the report shows it at all is not stated by any source (see
  Waiting item 2). Recorded, not chosen.
- **Answers**: 200 with

  ```json
  {
    "month": "2026-12",
    "salespeople": [
      { "employeeId": "<guid>", "name": "…", "won": 2, "open": 5, "lost": 1 }
    ],
    "leads": "<PageResult of { leadId, ownerEmployeeId, firstContactSpeedHours } — shared type>"
  }
  ```

  — a **shape proposal** reviewed at this checkpoint; the field names are design's, the facts
  (counts per salesperson, speed per lead or none) are SRS-005, SRS-006, SRS-055. The report shows
  no money amount (stories 022–023 carry counts and speed only). 403 denied role; 401 no cookie;
  422 on `month`.

### `GET /targets/me`

- **Roles**: sales manager allow (own record); salesperson allow (own record); owner deny → 403;
  operator deny → 403 (ADR 0013; ADR 0018; GR-012). **The owner is denied**: requirement 12 puts
  the target on a *salesperson's* record and the endpoint would answer 404 for the owner (ADR 0013
  "cells that carry a reason").
- **Identity**: the caller only — `employee_id` claim (ADR 0014, ADR 0023). **The route takes no
  id and no employee parameter**: SRS-054 says it returns *the caller's* target, and ADR 0013's
  row is `own record`. There is no route that reads another person's target (ADR 0021 GR-066).
  A colleague's target or revenue is therefore never returned; any path outside the ten endpoints
  does not exist and answers **404**, never 403 (ADR 0018 GR-015; ADR 0003; AC24.4).
- **Month**: the **current month in Dhaka** (ADR 0016; ADR 0002), computed once from `IClock` —
  the same window the report reads (AC24.7). No `month=` parameter is named on this route by any
  source; none is added.
- **Behaviour**: read the caller's `targets` row for that month — one row per salesperson per
  calendar month (GR-060 — ADR 0019). **No row → "no target set"**: a stated absence, never a
  zero (AC24.3). The absence is carried as `"target": null`; the screen renders its ruled English
  label "No target set for this month" (bolt 006 model §6; ADR 0021 GR-070 — labels are the exact
  English wording). **The absence is a 200, not a 404** — a 404 would say the record exists
  elsewhere.
- **Won revenue**: the sum of `leads.amount` of the caller's `won` leads attributed to the month
  by stage last change (GR-072 — **won leads**, not orders; GR-056 — `leads.amount`; GR-059 —
  no orders exist; ADR 0024). A caller with no won leads has won revenue **৳0.00** — a real zero
  sum, distinct from "no target set".
- **Amounts**: every amount on this view is rendered by `MoneyFormatter` — `৳` + figure with two
  decimals, e.g. `৳5,00,000.00` (GR-058 — ADR 0019; ADR 0007; AC24.5). **Proposal at checkpoint:**
  the JSON carries the formatted string only (`"৳5,00,000.00"`), not a bare numeric field, so no
  client can render an amount without its sign or as a float (GR-057, GR-058; MR-7).
- **Answers**: 200 with

  ```json
  { "month": "2026-12", "target": "৳5,00,000.00", "wonRevenue": "৳1,20,000.00" }
  ```

  (`"target": null` when no target is set) — a **shape proposal**; field names are design's,
  the facts are SRS-029, SRS-030, SRS-054. 403 denied role; 401 no cookie; no `month=` on this
  route, so no 422 input path except the token itself.

## The stage-last-changed moment (WAITING — blocking)

**What the ruling says.** GR-029 (answer 2026-12-23) — *a lead counts in the calendar month, in
Asia/Dhaka, in which its stage last changed* — recorded in ADR 0019 (GR-029 and GR-071). ADR 0019
Consequences adds *"a closed lead is never reopened, so the month a lead counts in is written
once"* — a **written** moment is implied, but **no source names the column**, its type, or which
bolt's table design owns it.

**What exists in the designed schema.** Bolt 002's approved design (`leads`: `stage`, `lost_reason`,
`first_contacted_at`, `amount`, `next_follow_up_date`, plus `created_at` read by ADR 0017's
ranking) has **no stage-last-changed column**. `first_contacted_at` marks only the first move to
`contacted`; `lead_owner_history.changed_at` marks ownership changes, not stage changes; a stage
move writes **no** history row (bolt 002 pass 5). The presentation's own `leads` entity lists no
such column either.

**Design decision: none is made here.** No column is added by this bolt; `leads` is bolt 002's
table and no source names a column for this moment. The design writes the query as a function of
a **`StageChangedAt`** accessor (an assumed UTC instant per lead) and leaves the accessor
**WAITING**. What a ruling would have to decide (options recorded, none chosen):

1. a new `leads` column — e.g. a UTC instant set on every `MoveTo` inside bolt 002's domain, with a
   migration on bolt 002's table and a backfill rule for existing rows (no source names the name,
   nullability, or the backfill);
2. or another derivation a human names from a source — none is stated today;
3. the owner of the schema change (bolt 002's table; this bolt reads it).

Until ruled, the report's `month` filter, the target's won-revenue filter, and the seed clause
"a month of leads in each stage" (unit brief Scope) **cannot be completed**. This is the one item
that blocks the implement stage; everything else in this design is implementable.

## Data Model

### Table `targets` — the one table this bolt owns

Ruled by GR-060 (ADR 0019): one row per salesperson per calendar month — `employee_id`,
`month` (`yyyy-MM`), `amount` (`decimal(18,2)`). Key shape ruled by ADR 0015 (GUID). Columns and
constraints beyond that are the **GR-054 remainder** — the design's, confirmed at this checkpoint.

| Column | Type (proposal) | Null | Notes | Source |
|---|---|---|---|---|
| `id` | `uniqueidentifier` | no | primary key, GUID | ADR 0015; ADR 0019 Consequences |
| `employee_id` | `uniqueidentifier` | no | FK → `employees.id`, GUID, **no cascade** (as `leads`), one row per employee per month | ADR 0019 GR-060; ADR 0015; ADR 0019 Consequences |
| `month` | `nvarchar(7)` | no | `yyyy-MM` — 7 characters, the Dhaka calendar month | ADR 0019 GR-060; ADR 0016 GR-030; **type is proposal** |
| `amount` | `decimal(18,2)` | no | taka, **never a float** | ADR 0019 GR-057; ADR 0007 |

- **Unique index `ux_targets_employee_id_month` on (`employee_id`, `month`)** — the database
  backstop for "one row per salesperson per calendar month" (GR-060; invariant T-A1), the way bolt
  003's unique index on (`employee_id`, `day`) backs its one-shift-per-day rule.
- **Check constraint `ck_targets_month` (proposal):** `month` matches `yyyy-MM` shape — the
  database refuses what the domain refuses, as `ck_leads_stage` / `ck_employees_role` do. No
  amount constraint is added: no source states one.
- **Index on `employee_id`** for the FK and the `/targets/me` lookup is covered by the unique
  index's leading column.
- **Migration** `Data/Migrations/<stamp>_AddTargets.cs` — EF Core 10 against SQL Server 2022 (ADR
  0008); committed with the model change that needs it (unit brief Data Storage).
- **No trigger, no default amount, no target column on `employees`** (ADR 0019 GR-060: "There is
  no target column on `employees`").

### Seed (ADR 0022; GR-073; unit brief Scope)

- **`Data/Seed/SeedTargets.cs`**, a partial-class seed method under `Data/Seed/` — `Seeder.cs`
  itself is not edited (`docs/work-distribution.md` §2a).
- **One `targets` row per seeded salesperson (5, ADR 0022 GR-078) at ৳5,00,000** (`500000.00`),
  **marked in the seed file as seed data** (GR-073 — ADR 0019: "seed data, not a business rule: no
  code reads `5,00,000` as a default").
- **The seeded month is WAITING** — no source names which calendar month the seed's target rows
  carry. A **proposal**: the month the seed runs in (current Dhaka month from the clock), so
  `GET /targets/me` shows a target in the demo; confirm at the checkpoint.
- **"The seed's month of leads in each stage"** is in unit 005's Scope (unit brief). Those rows
  live in bolt 002's `SeedLeads.cs`, and which month a stage lead counts in depends on the
  stage-last-changed moment (§ above, WAITING). Recorded; not invented here.

## Query computations

### Report counts per salesperson

In the data-access layer, scoped by the one scope branch (ADR 0003, ADR 0012):

```text
salespeople = employees
              where role = 'salesperson'
              and  (caller is owner  OR  employees.manager == caller.employeeId)   -- ADR 0012

rows = salespeople
       LEFT JOIN leads ON leads.owner_id == salespeople.id
                      AND StageChangedAt(lead) in [monthStartUtc, monthEndUtc)   -- WAITING §
       GROUP BY salespeople.id
       → won  = COUNT(stage == 'won')
         open = COUNT(stage in 'new','contacted','quotation')                   -- GR-035 / ADR 0017
         lost = COUNT(stage == 'lost')
```

- **Left join, never inner** — a salesperson with no leads in the month returns `0, 0, 0`
  (AC22.2). EF Core: `from e in salespeople join l in leads on e.Id equals l.OwnerEmployeeId into g
  from l in g.DefaultIfEmpty()`, grouped by employee; the counts are conditional aggregates.
- **One definition of open** (`new`, `contacted`, `quotation` — GR-035 — ADR 0017): the same one
  bolt 004's `Ranking` reads; not re-derived.
- **Order** (proposal, GR-079 not ruled): by `name`, then `employeeId`, so the list is stable.
- **Bounds**: one row per salesperson in scope — bounded by headcount, and **must not be paged**
  (a page could drop a person, breaking AC22.2). The per-lead list is the growing list and is
  paged with the shared `PageQuery` / `PageResult<T>`.

### First-contact speed per lead

**Rule** (GR-071 — ADR 0019): from **assignment** to `first_contacted_at`, **in working hours**.

- **Assignment instant** — the `changed_at` of the `lead_owner_history` row that gave the lead to
  its current owner (ADR 0019 GR-071; GR-036 — ADR 0017: the clock starts at assignment). History
  is read ordered by `id`; the sequence is its order (ADR 0015 amended), so the row that made the
  current owner the owner is the **last row for that lead** (`owner_id == lead.owner_id`).
- **Working hours** — **ADR 0006's clock**, never re-derived: shift hours only, on working days
  only, judged in `Asia/Dhaka`: the two shifts 10:00–16:00 and 16:00–22:00 Dhaka (04:00–10:00 and
  10:00–16:00 UTC instants — ADR 0016 GR-027), working days Sunday–Thursday, **Friday and Saturday
  the weekend** (ADR 0001, ADR 0006). The elapsed measure is the overlap of
  `[assignment, first_contacted_at)` with the shift intervals of working days — the inverse of
  bolt 004's `WorkClock.DueAt`, built on the **same** `WorkingDayCalendar` and shift intervals in
  `Common/` (proposal: a shared `WorkingHours.Elapsed(from, to)` beside `WorkClock`).
- A lead that waited before assignment starts its measure at assignment (ADR 0017 GR-036; ADR
  0019): waiting time before the current assignment is never counted.
- **Never contacted** → `first_contacted_at` is null → **no figure** (`null`), the lead stays in
  the list (AC23.2; bolt 002 pass 2 invariant L-R2).
- **Ordering property** (AC23.3): a sooner-contacted lead has the smaller elapsed working hours,
  so the figure orders leads correctly.
- **The 16:00 Dhaka boundary instant** is **WAITING** (ADR 0017 "Left open"; bolt 003/004 waiting
  item 1): the half-open interval `start_at <= t < end_at` is the existing proposal, not a new
  ruling.
- **Precision** (proposal — no source fixes one): a decimal number of working hours with two
  decimals, rounded with `MidpointRounding.ToEven` (the same rounding helper as money); higher
  precision never disturbs AC23.3's ordering. Confirm at checkpoint.

### Won revenue and the monthly target

- **Won revenue** = `SUM(leads.amount)` over the caller's leads with `stage == 'won'` and
  `StageChangedAt` in the month window (GR-072 — won leads; GR-056, GR-057 — ADR 0019; GR-029).
  `decimal(18,2)`; SQL `SUM` of `decimal(18,2)` stays exact; any rounding of a computed money
  value uses **banker's rounding** (`MidpointRounding.ToEven`) — no float or double anywhere
  (GR-057 — ADR 0019). No won leads → `৳0.00`.
- **Monthly target** = the caller's `targets` row for the current Dhaka month, or none (GR-060 —
  ADR 0019). **None → "no target set"** (AC24.3), never zero. The target figure and the won
  revenue sit side by side on `GET /targets/me`; both read the **same month window** the report
  reads, from one helper (AC24.7).
- **Money formatting** — `MoneyFormatter.Format(decimal)`: `৳` followed by the figure with two
  decimals, e.g. `৳5,00,000.00` — the ADR's own example shows the South-Asian grouping
  (`5,00,000`), so the formatter groups that way (proposal to pin the culture at implement, e.g.
  the invariant decimal point with the lakh grouping of the example); **no amount is rendered
  without its sign and none as a float** (GR-058 — ADR 0019; ADR 0007; MR-7; AC24.5).

## Scope checks (ADR 0012, ADR 0013, ADR 0018)

- **Role check first, before any query** — the route policy from bolt 001 pass 4 (ADR 0013
  matrix): salesperson/operator on `GET /reports/leads` → **403**; owner/operator on
  `GET /targets/me` → **403**; no cookie → **401** (ADR 0018, ADR 0023).
- **The one scope branch, in the data-access layer, never in an endpoint** (ADR 0003, ADR 0012):
  - **owner** — no filter: the report covers **every** salesperson (ADR 0012: the owner sees every
    record);
  - **sales manager** — salespeople whose `employees.manager` names the caller (the nullable
    self-referencing FK; an employee with no manager is in no team) — AC22.3 (GR-014 — ADR 0012);
  - **everyone else** — the caller's own `employee_id`. On the report that path is denied by the
    policy (403) before the scope branch is reached; on `/targets/me` it is the only branch that
    can occur (the salesperson's own record).
- **Reuse `ScopeQueries.VisibleTo`** (bolt 002), never a copy. For the report the row set is
  salespeople (`employees`), so the same three-case branch is applied to `employees` with
  `role = 'salesperson'` — the scope branch lives in the data-access layer, one place.
- **`GET /targets/me` reads only the caller's own row** (`targets.employee_id ==
  caller.employeeId`). A colleague's target or revenue is **404, never 403** (ADR 0003; ADR 0018
  GR-015; AC24.4): the route addresses nobody but the caller, and any path that tries to name
  another person is not one of the ten routes and answers the framework's 404 (ADR 0021 GR-066).
  **No target set is a 200 with `target: null`**, not a 404 (AC24.3).
- **WAITING**: a manager's view of a lead with no owner (a waiting lead) — ADR 0013 "Left open";
  recorded in Waiting item 2.

## Error Contract

The typed body bolt 001 delivered — `{"errors":[{ "field": "...", "code": "...", "message": "..." }]}`
(`Common/ApiError.cs`) — built with `ApiErrorResponse.Of(...)`, mapped by `ApiExceptionHandler`.

| Situation | Status | Field | Code | Source |
|---|---|---|---|---|
| no cookie / expired / invalid token | **401** | — | — | ADR 0023; ADR 0018 |
| role may not call the route (salesperson/operator on report; owner/operator on `/targets/me`) | **403** | — | — | ADR 0013; ADR 0018 |
| `month=` malformed (not `yyyy-MM`) | **422** | `month` | existing `Common/` vocabulary — **proposal** | ADR 0016 GR-030 |
| path outside the ten routes (e.g. another person's target by id) | **404** | — | one body, indistinguishable | ADR 0018 GR-015; ADR 0021 GR-066 |
| no target set for the month | **200**, `target: null` | — | — | AC24.3 |

No status code or code word is invented; 404/403/401/422 are the ruled codes (ADR 0018).

## The clock and the Dhaka/UTC boundary

- `IClock` (`Common/Clock.cs`) injected everywhere; nothing calls `DateTime.UtcNow` (unit brief;
  ADR 0002) — the guard's rule 5 refuses wall-clock `now`.
- Stored UTC; judged `Asia/Dhaka` (UTC+6, no DST) (ADR 0002; ADR 0016 GR-027). Every timestamp
  read (`first_contacted_at`, `lead_owner_history.changed_at`, the stage-last-changed moment) is a
  UTC instant; every month decision is Dhaka.
- **One conversion helper** for the month window and "current Dhaka month" — computed once per
  request from the single `now` (ADR 0016 GR-030: "a request crossing midnight cannot return two
  different weeks/months"). The report and the target call the same helper, so they agree on the
  month (AC24.7).

## Transactions

- **Both paths are reads.** No write transaction is opened, no `SaveChanges`, no `SERIALIZABLE`
  lock — the assignment lock (ADR 0010) belongs to bolt 004's path alone. A read that took the
  assignment lock would make the report contend with assignment for no reason.
- Queries use `AsNoTracking()`. The only write in this bolt is the seed's `targets` rows, which
  belong to the seed run, not to a request path.

## Security Design

| Concern | Approach |
|---|---|
| Authentication | `employee_id` claim from the cookie-borne JWT (ADR 0014, ADR 0023); no cookie → 401 |
| Authorisation | Route policy first (ADR 0013 matrix) → 403; scope branch in the data-access layer (ADR 0012) → the report's rows; `/targets/me` reads only the caller's own row; never in an endpoint |
| Existence leak | A colleague's target or revenue is 404 for any path outside the ten routes, one body (ADR 0018 GR-015) |
| Personal data | No employee name or login in logs (SRS-096); the routes log business reads only at `info` |
| Money | Server-side `MoneyFormatter`; response strings carry `৳` and two decimals; no float anywhere (GR-057, GR-058) |

## NFR Implementation

| Requirement | Approach |
|---|---|
| Dhaka month and first-contact speed provable at a fixed instant | `IClock` injected; fixed-instant tests |
| UTC stored, Dhaka judged | `datetimeoffset` offset zero; `date`/month helper; one conversion helper |
| Scope in the data-access layer | `ScopeQueries.VisibleTo` shared with bolt 002, not copied |
| Working-hour correct (Friday/Saturday) | `WorkingDayCalendar` + `WorkClock` shift intervals in `Common/`, shared with bolt 003/004 |
| Money never a float; always with its sign | `decimal(18,2)`, banker's rounding, `MoneyFormatter` |
| Report and target queries bounded | salespeople rows bounded by headcount and never paged (AC22.2); the per-lead list paged by `PageQuery` (default 20, max 100, clamped); `/targets/me` returns one row |
| Caller identity never from a query parameter | `employee_id` claim (ADR 0014, ADR 0023) |
| Input validated on the server | `MonthParser`; 422 naming `month` |

## Sequences

### `GET /reports/leads?month=`

```mermaid
sequenceDiagram
    autonumber
    participant C as Caller (owner / sales manager)
    participant API as API GET /reports/leads?month=
    participant DB as Database (SQL Server)
    participant P as LeadReportService

    C->>API: cookie (employee_id claim), month=
    alt not authenticated
        API-->>C: 401
    else salesperson or operator
        API-->>C: 403 (policy, before any query)
    else month= malformed
        API-->>C: 422 naming month
    else valid
        API->>P: report(month = given or current Dhaka month, caller)
        P->>DB: salespeople in scope LEFT JOIN leads attributed to month
        Note over DB: attribution = StageChangedAt in Dhaka month window — WAITING
        DB-->>P: per-salesperson counts (zero row kept) + per-lead first-contact inputs
        P->>P: FirstContactSpeed in working hours (ADR 0006 clock); null when never contacted
        P-->>API: rows + paged per-lead list
        API-->>C: 200 { month, salespeople, leads }
    end
```

### `GET /targets/me`

```mermaid
sequenceDiagram
    autonumber
    participant C as Caller (salesperson / sales manager)
    participant API as API GET /targets/me
    participant DB as Database (SQL Server)
    participant T as TargetService

    C->>API: cookie (employee_id claim)
    alt not authenticated
        API-->>C: 401
    else owner or operator
        API-->>C: 403 (policy, before any query)
    else valid
        API->>T: me(caller, month = current Dhaka month)
        T->>DB: targets row for (caller.employeeId, month)
        DB-->>T: the row, or none
        T->>DB: SUM(leads.amount) for caller's won leads in the month window
        T->>T: MoneyFormatter: target (or null), wonRevenue
        T-->>API: { month, target | null, wonRevenue }
        API-->>C: 200 (target null → "No target set for this month" on the screen)
    end
```

## Tests (fewest that prove the rules, planned for the test stage)

**Unit, `SutoliTees.Tests`:**

| Rule | Test |
|---|---|
| AC22.1, AC22.6 | `a_salespersons_month_is_counted_won_open_and_lost`: open is `new`/`contacted`/`quotation`, won and lost their own bucket |
| AC22.2 | `a_salesperson_with_no_leads_appears_with_zero_for_all_three` |
| AC23.3 | `the_sooner_contacted_lead_shows_the_smaller_speed` |
| AC23.4, GR-071 | `first_contact_speed_counts_working_hours_from_assignment`: Friday/Saturday and off-shift time excluded; a wait before assignment is not counted |
| AC23.2 | `a_lead_never_contacted_has_no_speed_figure_and_is_not_dropped` |
| AC24.6 | `won_revenue_sums_only_won_leads_in_the_month` |
| AC24.5, GR-057, GR-058 | `money_carries_the_taka_sign_two_decimals_and_bankers_rounding` (`৳5,00,000.00`; ToEven on a midpoint) |
| GR-030 | `a_missing_month_is_the_current_dhaka_month_and_a_month_parses_yyyy_mm` |

**HTTP, `SutoliTees.Api.Tests` (SQLite through the API factory; SQL Server where the constraint is the rule):**

| Rule | Test |
|---|---|
| AC22.1, AC22.6 | `the_report_for_a_month_gives_won_open_and_lost_per_salesperson` |
| AC22.2 | `a_salesperson_with_no_leads_still_appears_with_zeros` |
| AC22.3, ADR 0012 | `a_manager_reads_only_their_teams_report_and_the_owner_reads_every_salesperson` |
| AC22.4, ADR 0013, ADR 0018 | `a_salesperson_asked_for_the_report_gets_403`; `an_operator_asked_for_the_report_gets_403` |
| AC22.5, GR-030 | `a_malformed_month_answers_422_naming_month` |
| AC23.1 | `a_contacted_lead_shows_its_first_contact_speed_in_the_report` |
| AC23.2 | `a_never_contacted_lead_appears_with_no_speed_in_the_report` |
| AC24.1, GR-060 | `a_salesperson_reads_their_target_for_the_current_month` |
| AC24.2 | `won_revenue_is_returned_against_the_target` |
| AC24.3 | `no_target_set_is_stated_and_not_a_zero` (200, `target: null`) |
| AC24.4, ADR 0018 GR-015 | `another_persons_target_answers_404_never_403` |
| AC24.5, MR-7 | `every_amount_in_the_target_view_carries_the_taka_sign` |
| AC24.7 | `the_target_view_and_the_report_agree_on_the_month` |
| ADR 0013 | `the_owner_asked_for_the_target_view_gets_403`; `an_unsign_in_caller_gets_401` |

**Database:**

| Rule | Test | Where |
|---|---|---|
| GR-060 (T-A1) | `the_database_refuses_a_second_target_for_one_salesperson_and_month` | SQLite / SQL Server (unique index) |
| GR-054 `ck_targets_month` (proposal) | `the_database_refuses_a_month_outside_yyyy_mm` | SQLite |

Each test is named after the criterion it proves (QA-125 … QA-141); a test that would still pass
with the rule deleted is deleted.

## Waiting on ruling

Carried from the model, unchanged — **not** decided here:

1. **Stage-last-changed moment** — no `leads` column records it while ADR 0019 (GR-029) attributes
   a lead to the month its stage last changed. **BLOCKS** the month filter of the report and the
   target's won-revenue filter, and the seed's "month of leads in each stage". No column invented;
   options in §"The stage-last-changed moment".
2. **Ownerless waiting lead in the report** — a lead with no owner (GR-049 — ADR 0017) counts under
   no salesperson; whether the report shows it is not stated. Recorded, not chosen.
3. **GR-079 remainder** — default sort and default filters of the report's lists; whether the
   per-lead list is paged (proposal: it is, via `PageQuery`; salespeople rows are not) and which
   other lists are paged. Page size ruled 20/100, clamped (bolt 002).
4. **GR-054 remainder** — `targets` column types, unique index, check constraint proposed above;
   confirm at this checkpoint.
5. **GR-088** (OKR target bands) — still open; not this unit's code. **GR-080** — still open;
   neither touches this unit.

Raised by this stage, to confirm or rule:

6. **Seeded target month** — no source names which calendar month the seed's `targets` rows carry;
   proposal: the current Dhaka month at seed time.
7. **AC24.4 test approach** — `/targets/me` takes no employee parameter, so a "colleague's target"
   is addressed only through a path outside the ten routes (404). Confirm the test reads it that
   way.
8. **Response shapes and money strings** — the two JSON shapes above (proposal); money carried as
   the formatted `৳…` string only, no bare numeric field (proposal).
9. **First-contact speed precision** — decimal working hours, two decimals, banker's rounding
   (proposal).
10. **16:00 Dhaka shift boundary** — carried from bolt 003/004 (ADR 0017 "Left open"): the
    half-open interval is the existing proposal, not a new ruling.

No other gap row touches this unit: the register's only open rows are GR-080 and GR-088, neither
in this area (`aidlc-docs/gap-register.md`). The design stage stops here at the human checkpoint.
