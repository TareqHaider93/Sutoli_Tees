---
id: ddd-02-technical-design
bolt: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-24T00:00:00Z'
---

# Technical design — bolt 005-reports-and-targets

**Written 2026-12-24, against the model of 2026-12-24 and the rulings of 2026-12-22 and
2026-12-23.** Every path, column, index and status below is traced to a ruling or to a source.
Where a shape is the design stage's own to choose, it says so and gives the reason. Where a value
is not ruled, it is named and left open. **Nothing here is built.**

## Purpose

Turn the two reads into paths, data access, a transaction boundary and an error contract. The stack
is ADR 0008 — .NET 10 minimal API, EF Core 10, SQL Server 2022 in Docker — and ADR 0011 leaves
sign-in set up but not connected, so every route is open and the caller is named by the
`X-Employee-Id` header.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns two of the ten.**

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | 002-leads-and-lifecycle |
| `PATCH /leads/{id}/stage` | 002-leads-and-lifecycle |
| `POST /leave-requests` | 003-shifts-roster-leave-attendance |
| `POST /leave-requests/{id}/approve` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-in` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-out` | 003-shifts-roster-leave-attendance |
| `GET /roster?week=` | 003-shifts-roster-leave-attendance |
| `POST /roster-entries` | 003-shifts-roster-leave-attendance |
| `GET /targets/me` | **this bolt** |
| `GET /reports/leads?month=` | **this bolt** |

No version prefix on either, and neither adds a route: `scripts/guard-scope.mjs` rule 2 already
carries both in `ALLOWED_ROUTES`, so **no guard-source change is needed and none is proposed**.

There is no path for reading another person's target. `GET /targets/me` reads only the caller's own,
which is what makes AC24.4 a statement about the absence of a route rather than a check on one.

### `GET /reports/leads?month=`

`month=YYYY-MM` — GR-030. Omitted, it defaults to the current Dhaka month, read from
`CompanyTimeZone.CompanyDate(clock.UtcNow)` exactly as `GET /roster` reads its week. A `month` that is
not `YYYY-MM` answers 422 naming the field.

The response carries two things, because the story asks for both and one page cannot be both:

- **per salesperson** — `employeeId`, `name`, `won`, `open`, `lost`, all counts. A salesperson with no
  leads in the month appears with zero for all three — AC22.2.
- **per lead** — `leadId`, `ownerEmployeeId`, `stage`, `firstContactedAt`, and
  `firstContactHours`: the working hours from creation to first contact, or **null** when the lead was
  never moved into `contacted` — AC23.1, AC23.2.

The per-lead rows are paged — GR-079 rules `GET /reports/leads` paged, default 20, maximum 100,
clamped by the shared `PageQuery`. The per-salesperson counts are a fixed set bounded by the
headcount and are not paged. **This split is the design stage's choice**: the two shapes have
different cardinalities, and paging a five-row headcount table would make AC22.2's "appears with
zeros" depend on which page a caller asked for.

### `GET /targets/me`

No parameters. The month is the current Dhaka month — GR-029, GR-030. The response carries `month`,
`wonRevenue` and the target: either an `amount`, or an explicit statement that none is set. A
salesperson with no target row must never read a zero — AC24.3 — so the response names the absence
rather than defaulting it.

`GET /targets/me` returns one view and is **not** paged — GR-079 says so in as many words.

## Data Access

One configuration file, `Data/Configurations/TargetConfiguration.cs`, applied from the assembly.

| Table | Key and columns | Constraints and indexes |
|---|---|---|
| `targets` | `id`, `employee_id`, `month`, `amount` `decimal(18,2)` | restricted foreign key to `employees`; unique `(employee_id, month)`; `(month)` |

GR-054's eight conventions bind the table: a surrogate key, a required non-nullable foreign key
named `employee_singular_id` — here `employee_id` — with `ON DELETE` restricted so a target is never
dropped by a cascade, money as `decimal(18,2)` and never a float, `nvarchar` throughout, one index
per foreign key plus one per column the brief filters or sorts on. GR-060 rules the shape — one row
per employee per month — and the unique `(employee_id, month)` is what makes that shape true in the
database rather than only in the code.

Three points are not settled and are listed under "What this design does not decide": the storage
type of `month`, the primary key type, and GR-054's dated human sign-off on this table.

The migration is EF Core 10 against SQL Server 2022, committed with the model change. The reads
against `leads`, `employees` and `lead_owner_history` take no lock and open no transaction.

### The report's two joins

- **The per-salesperson counts are a left join from `employees` to the month's leads**, never an
  inner join. An inner join drops a salesperson with no leads, which is the failure AC22.2 names.
- **The per-lead rows include every lead of the month, contacted or not.** A lead with no
  `first_contacted_at` is a row with a null speed, not a missing row — AC23.2.

Both are silent failures: a report that drops a row looks like a correct report.

### What the reads cannot compute today

Two of the three numbers this bolt exists to produce have no input in the schema.

| Number | Ruling | Input it needs | Where it would live |
|---|---|---|---|
| which month a lead belongs to | GR-029 — the month it was **won** | the instant the stage moved into `won` | `leads`, Kashfia's file |
| first-contact speed | GR-071 — working hours from **creation** | the instant the lead was created | `leads`, Kashfia's file |
| won revenue | GR-056, GR-072 — sum of `Value` over `won` leads | `leads.value` | `leads`, Kashfia's file |

`Lead.MoveTo` sets `Stage` and nothing else, and `Lead` carries no creation instant; the only
candidate in the schema is the first `lead_owner_history.ChangedAt`, and reading that as "creation"
is an inference no ruling makes. `leads.value` is ruled and absent.

**So the implement stage cannot write the month filter or the speed.** It can write the target
read, the per-salesperson count over an explicit instant the caller supplies, and the error
contract — but a report that cannot decide which leads belong to the month is not the report the
brief asks for. This is recorded, not worked around.

### The working-hours arithmetic

GR-071 measures speed in working hours: shift hours on working days only, judged in `Asia/Dhaka`.
`Domain/Leave/WorkingDays.IsWorkingDay` already holds the weekend rule — Friday and Saturday — and
this bolt reads it rather than restating it. The shift hours come from the `shifts` table, bolt
003's, read-only.

**No shift rows exist in a fresh clone.** `Data/Seed/Seeder.cs` loads nothing, so a report run
against a freshly migrated database has no shift to measure hours against. The seed is a
prerequisite of the speed figure, not only of the demo.

## Transactions

Both paths are reads. Neither opens a write transaction and neither takes bolt 004's `SERIALIZABLE`
lock — ADR 0010 — which belongs to the assignment path alone. A report that took the assignment lock
would contend with assignment for no reason.

The one write this bolt may need is the seed's target rows, which belong to the migration-and-seed
commit and not to a request path.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. Both endpoints take `IClock`, so
no rule calls the wall clock and the month boundary is provable at a fixed instant. `GET /targets/me`
reads the current Dhaka month from `CompanyTimeZone.CompanyDate(clock.UtcNow)`, which is why an
omitted `month` is the current Dhaka month.

## Scope

GR-013 rules the `owner` role unscoped. GR-012 gives `read reports` to the `owner` and the `sales
manager`, and gives the `salesperson` their own target and the `operator` neither. GR-014 defines no
team, so the sales manager's report cannot be drawn — AC22.3 stays blocked.

`GET /targets/me` reads only the caller's own row, and a caller who is not an employee answers 404
through `CallerResolver` and the repository's single not-found answer, so an unknown caller, a
missing target and a colleague's target cannot be told apart — ADR 0003, GR-015.

The scope filter runs in the data-access layer, never in an endpoint. `Caller` carries only
`EmployeeId` today, so a role check loads the employee as `POST /leave-requests/{id}/approve`
already does.

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`.

| Situation | Status | Source |
|---|---|---|
| A `month` that is not `YYYY-MM` | 422 naming `month` | GR-030, §Build item 8 |
| A missing or unparseable `X-Employee-Id` | 422 naming `X-Employee-Id` | `CallerResolver`, ADR 0011 |
| A caller who is not an employee | 404 | ADR 0003, GR-015 |
| A target or revenue outside the caller's scope | 404, indistinguishable from a missing one | ADR 0003, GR-015 |
| **A role that may not read the report asking for it** | **not ruled — see below** | GR-012 gives the action to two roles and names no status for the other two |

A record outside the caller's scope answers 404 with a body indistinguishable from a record that does
not exist. The last row is a gap, not a choice: §Build item 8 lists both 403 and 404 as valid, GR-015
rules 404 for *a record that belongs to another user*, and a route a role may not call at all is
neither. No status is written until a human rules.

## What this design does not decide

- **The storage type of `targets.month`.** GR-030 fixes the wire format `YYYY-MM` and GR-029 fixes
  the zone; neither says how the column stores it. A `date` holding the first day of the month and an
  `nvarchar(7)` holding the source spelling both satisfy the rulings, and GR-054's convention 5 —
  enums stored as their source spelling — speaks to enums, not to a month.
- **The primary key type.** GR-054 convention 1 says a surrogate integer key; bolt 001's dated design
  and every existing migration use `Guid`. The same question is open on bolt 003's four tables.
- **GR-054's dated human sign-off on `targets`.**
- **The status for a role that may not read the report** — see the error contract.
- **GR-079's default sort for the per-lead page.** Two rulings of 2026-12-23 disagree: Rakibul rules
  newest first with no default filter, Kashfia records the sort as still open and proposes earliest
  deadline first for leads. A human chooses.
- **GR-014's team**, which blocks AC22.3 and every manager-scoped query.
- **The two instants and the money column** in §"What the reads cannot compute today".
- **Where the money is formatted.** GR-058 rules the rendered form `৳1,250.00 BDT`; whether the API
  returns a formatted string or a decimal the client formats is a shape this design leaves open,
  because QA-139 is a UI checkpoint and the rendering surface is bolt 006's.

## Requests this design makes on other owners

| # | File | Owner | What is asked | What it blocks |
|---|---|---|---|---|
| 1 | `Domain/Leads/Lead.cs`, `Data/Configurations/LeadConfiguration.cs` | Kashfia | `leads.value` (GR-056), the creation instant (GR-071), the won instant (GR-029) | the month filter, the speed, the won-revenue sum |
| 2 | `Data/SutoliTeesDbContext.cs` | Kashfia | one `DbSet<Target>` in a commit of this bolt's own | the `targets` table |
| 3 | `Data/Seed/Seeder.cs` | Kashfia | `Seeder` is `public sealed class`, **not `partial`**, so the per-unit partial files `docs/work-distribution.md:153` asks for cannot compile against it. It must become `public sealed partial class` | `SeedTargets.cs` and bolt 003's `SeedRoster.cs` |
| 4 | `Program.cs`, `OpenApiWriter.cs`, `docs/api/openapi.yaml` | Tareq | `AddReportEndpoints`/`AddTargetEndpoints` and the two `Map…` calls; the regenerated document | the routes existing, and the two OpenAPI tests that already fail |
| 5 | — | a human | GR-054 sign-off, GR-014, GR-079's sort, the report-denial status, the `month` column type | the rows above |

## Open Questions Blocking the Implement Stage

- **The creation instant and the won instant** on `leads` — without them the report's month filter
  and its headline speed figure have no input.
- **`leads.value`** — without it `GET /targets/me` has no won revenue to return.
- **GR-014** — the manager's team, so AC22.3 cannot be written.
- **The report-denial status** — so the route's role check cannot be written.
- **GR-079's default sort** — so the per-lead page's order and its test cannot be written.
- **The `targets.month` storage type and the primary key type** — so the migration cannot be written.
