---
id: ddd-02-technical-design
bolt: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T13:50:00Z'
---

# Technical design — bolt 002-leads-and-lifecycle

**Pass 1 designed (story 005, with story 004's scope).** The sections after "The plan for later
passes" are still the plan for stories 006 to 009: they state what a later design pass must produce
and which open id blocks it.

## Purpose

Turn the lead model into a design that can be implemented: which paths exist, how a stage move is
validated and recorded, how the lost reason is enforced, how the history row is appended, and how
the Bangla round-trip is preserved from saving through printing. The stack is fixed by ADR 0008 —
.NET 10 minimal API, EF Core 10, SQL Server 2022 in Docker — and ADR 0011 leaves sign-in set up but
not connected.

## Pass 1: story 005, with story 004's scope

Follows the approved model (`ddd-01-domain-model.md` pass 1) and bolt 001 pass 3's approved design.
**No endpoint.**

### Files

| File | Holds |
|---|---|
| `Domain/Leads/Lead.cs` | The entity and its factory |
| `Domain/Leads/LeadRepository.cs` | `AddAsync`, `GetVisibleAsync`, `ListVisibleAsync` |
| `Domain/Access/Caller.cs` | Who is asking, built from a stored `Employee` |
| `Domain/Access/ScopeQueries.cs` | `VisibleTo(caller)`, the only implementation of the scope rule |
| `Data/Configurations/LeadConfiguration.cs` | The `leads` table |
| `Data/SutoliTeesDbContext.cs` | `DbSet<Lead> Leads` |
| `Data/Migrations/<stamp>_AddLeads.cs` | The migration |

### Three changes from bolt 001 pass 3's design

These keep to AGENTS.md's no-dead-code rule. Each part is added back when something needs it.

1. **`Caller` holds the employee identity and the role** (pass 5: GR-013 and GR-014 are ruled —
   ADR 0012; GR-021 — ADR 0013). The scope rule and the route check read the role. It is still
   built only by `Caller.Of(employee)`, so a bare `Guid` can't pose as a caller.
2. **No `IOwnedRecord` interface yet.** Leads are its only user. `VisibleTo` is written for leads,
   and becomes generic when leave or attendance (unit 003) needs it. It's one shared piece then, not
   a copy.
3. **No separate `OrNotFound()`.** With no endpoint, it would have no caller. `GetVisibleAsync`
   returns the lead or throws `ApiException.NotFound` itself. That makes it the one place a scoped
   *nothing* becomes a 404. When unit 003 needs the same thing, it moves to `ScopeQueries`.

### Lead factory

`Lead.Create(Guid customerId, Guid ownerEmployeeId, int? quantity, string? sizes, string? colours,
DateOnly? deadline)`

- A nullable input means "not supplied", so the future `POST /leads` maps JSON straight onto it.
- **One 422 naming every missing field.** It collects the errors, then throws once:

| Field | Missing when | Code |
|---|---|---|
| `customerId` | `Guid.Empty` | `required` |
| `quantity` | `null` | `required` |
| `sizes` | null, empty or whitespace | `required` |
| `colours` | null, empty or whitespace | `required` |
| `deadline` | `null` | `required` |

- **The record owner is not validated here.** Bolt 004's assignment supplies it, never the client.
  Pass 5: the column is **nullable** — a lead nobody eligible can take is stored with no owner
  (GR-049, ADR 0017).
- Text is stored exactly as given: no trimming (invariant 3).
- **Assumption, checked at implement:** `ApiException` can carry more than one error, because the
  contract body is `{"errors":[...]}`. If it carries one, implement adds a many-error form there.
  That's the only change to it.

### Table `leads`

| Column | Type | Null | Notes |
|---|---|---|---|
| `id` | `uniqueidentifier` | no | primary key |
| `customer_id` | `uniqueidentifier` | no | FK → `customers.id`, **no cascade delete** |
| `owner_id` | `uniqueidentifier` | yes (pass 5) | FK → `employees.id`, no cascade delete. Nullable for the waiting lead (GR-049, ADR 0017). Property `OwnerEmployeeId`, so code never says a bare "owner" |
| `quantity` | `int` | no | check constraint `quantity >= 1`, no maximum (GR-046, ADR 0017) |
| `sizes` | `nvarchar(max)` | no | Unicode: free text may be Bangla |
| `colours` | `nvarchar(max)` | no | Unicode |
| `deadline` | `date` | no | `DateOnly`. GR-031 ruling |

- **Index:** `ix_leads_owner_id_deadline` on (`owner_id`, `deadline`, `id`). It serves the scope
  filter and the list order in one index.
- **No cascade:** deleting a customer or an employee must never silently delete leads. No delete
  path exists anyway.
- This is the third of the ten tables in use. The guard counts them.

### Scope and the 404

- `VisibleTo(this IQueryable<Lead> q, Caller caller)` has **three branches** (pass 5; GR-013 and
  GR-014 — ADR 0012): the `owner` role is not filtered; a `sales manager` is filtered to leads whose
  owner is an employee whose `manager` column names the caller; everyone else to
  `OwnerEmployeeId == caller.EmployeeId`. What a manager sees of an ownerless lead is left open by
  ADR 0013.
- `GetVisibleAsync(Guid id, Caller caller)` is
  `db.Leads.AsNoTracking().VisibleTo(caller).SingleOrDefaultAsync(l => l.Id == id)`, then
  `?? throw ApiException.NotFound(...)`. It throws one message for both cases. **The message names
  neither the lead nor its owner.**

### Paging

**Reuses the shared `PageQuery` and `PageResult<T>`** (`Common/PageResult.cs`, from the scaffold).
They already hold the ruled default of 20 and maximum of 100. Changed at implement (Kashfia,
2026-12-23): **out-of-range values are clamped, not refused.** One paging rule serves every list,
and no second type is written.

- `ListVisibleAsync(Caller caller, PageQuery page)`:
  - query: `VisibleTo(caller)`, then `OrderBy(deadline).ThenBy(id)`, `Skip`/`Take`;
  - returns `PageResult<Lead>`, which carries the items, page, size and total;
  - the sort is the model's proposal, still open under GR-079.

### Transactions

Each write is one ordinary `SaveChanges`. The `SERIALIZABLE` assignment transaction (ADR 0010)
wraps `POST /leads` when bolt 004 builds it. `AddAsync` doesn't open its own transaction, so it can
run inside that one.

### Security

| Concern | Approach |
|---|---|
| Existence leak | One scoped query, one 404, one message |
| Caller | Built from a stored employee. No HTTP parameter yet, since there's no endpoint |
| Logging | No log line in this pass. Free-text fields are never logged (SRS-096) |

### Tests (fewest that prove the rules)

**Unit, `SutoliTees.Tests`:**

| Rule | Test |
|---|---|
| AC5.3 | `a_lead_without_a_quantity_is_refused_naming_quantity` |
| AC5.4 | `a_lead_without_a_deadline_is_refused_naming_deadline` |
| GR-055 ruling: sizes and colours are required | `a_lead_without_sizes_or_colours_is_refused_naming_the_field`, a theory over a blank size and a blank colour |

"No lead is stored" (AC5.3, AC5.4) holds by construction, because storing needs a `Lead` and the
factory throws before one exists. No separate test.

**Repository, `SutoliTees.Api.Tests`:**

| Rule | Test | Database |
|---|---|---|
| AC5.2 | `a_leads_quantity_sizes_colours_and_deadline_read_back_exactly`, with Bangla colours | **SQL Server**: the Unicode trap |
| AC4.1 | `another_salespersons_lead_answers_404` | SQLite if the existing test setup allows, otherwise SQL Server |
| AC4.2 | `a_missing_lead_and_another_salespersons_lead_answer_identically`: same status, same errors | as AC4.1 |
| AC4.4 | `a_salespersons_list_holds_only_their_own_leads` | as AC4.1 |

That's seven test methods. The default and maximum are already proven by the scaffold's
`PageQueryTests`. The scope tests run on SQLite if they can, so they also prove something
on this machine. The rule is a `WHERE` clause, so SQLite doesn't hide anything here.

### Open after pass 1

GR-013, GR-014, GR-015 (built as 404), GR-016, GR-046, GR-067 / SRS OQ-08 (AC5.5), GR-079's default
sort, and GR-066 (no read endpoint by identifier).

## Pass 2: stories 006 and 007, stages and the lost reason

Follows the approved model (`ddd-01-domain-model.md` pass 2). **The first endpoint:**
`PATCH /leads/{id}/stage`, the brief's own (SRS-047).

### Files

| File | Change |
|---|---|
| `Domain/Leads/Stages.cs` | New. The five values as `const string`, plus `All`, written the way `Auth/Roles.cs` writes the roles |
| `Domain/Leads/Lead.cs` | `Stage`, `LostReason`, `FirstContactedAt`. `Create` starts at `new`. New `MoveTo(stage, reason, now)` |
| `Domain/Leads/LeadRepository.cs` | `GetVisibleForUpdateAsync` (tracked, same scope and the same 404) and `SaveAsync` |
| `Domain/Access/CallerResolver.cs` | New. Turns the explicit caller parameter into a `Caller` (ADR 0011) |
| `Endpoints/LeadEndpoints.cs` | New. `MapLeadEndpoints()`. Where the scaffold maps routes is checked at implement |
| `Data/Configurations/LeadConfiguration.cs` | Three columns, two check constraints |
| `Data/Migrations/<stamp>_AddLeadStages.cs` | The migration |

### Endpoint: `PATCH /leads/{id}/stage`

**Request (pass 5 shape):**

```
PATCH /leads/{id}/stage
X-Employee-Id: <the caller's employee id>
{ "stage": "lost", "reason": "Chose a cheaper printer" }
{ "stage": "won", "amount": 500000.00 }
```

**Caller parameter: the `X-Employee-Id` header** (ADR 0011's explicit parameter).
- A header keeps the id **out of the URL**, so it doesn't land in access logs or browser history
  (SRS-096).
- When sign-in connects, the `employee_id` claim (`Auth/TokenClaims.cs`) replaces it, and only the
  resolver changes.
- **It's trusted as given.** Anyone can claim any employee. ADR 0011 accepts that until sign-in
  connects, and the endpoint carries the comment ADR 0011 requires.

**Answers (pass 5):**

| Case | Status | Body |
|---|---|---|
| Moved | **200** | The lead: `id`, `customerId`, `quantity`, `sizes`, `colours`, `deadline`, `stage`, `lostReason`, `firstContactedAt`, `amount`, `nextFollowUpDate` |
| Caller's role may not call the route — an `operator` (GR-012, GR-021 — ADR 0013; ADR 0018) | **403** | Typed error body |
| Header missing or not a GUID | 422 | `X-Employee-Id`, `required` |
| `stage` missing | 422 | `stage`, `required` |
| `stage` not one of the five (AC6.4) | 422 | `stage`, `out_of_range` |
| `stage` is behind the current stage, or from `won`/`lost` (GR-087 — ADR 0021) | 422 | `stage`, `not_allowed` (code proposed: no ruling names one) |
| `lost` without a reason (AC7.2) | 422 | `reason`, `required` |
| `won` without an amount (GR-056 — ADR 0019) | 422 | `amount`, `required` (code proposed: the ruling names the field, not the code) |
| No such lead, **or outside the caller's scope, or no such caller** | **404** | One body (AC4.1, AC4.2; GR-015 — ADR 0018) |

- **200 with the lead, not 204.** The brief names no read-by-id endpoint, so the PATCH answer is how
  a client sees the stored stage and reason (AC7.3).
- **An unknown caller gets the lead's 404**, not a 401: someone who doesn't exist can see no lead,
  and a 401 would say sign-in is connected when it isn't.
- **Route check and scope are two different answers** (ADR 0018): the role-to-action matrix
  (ADR 0013) denies the route to an `operator` (403), and the scope filter (ADR 0012) answers 404
  for a lead outside the caller's scope — a sales manager moving a lead outside their team gets
  404, not 403. The route check lives in the endpoint; the scope filter lives in the data-access
  layer (coding-standards).
- **Order of checks:** caller header (422), then the role check (403), then the lead lookup (404),
  then the move (422). So a caller can't learn whether a lead exists by sending a bad stage.

### `Lead.MoveTo(stage, reason, amount, now)` (pass 5)

1. `stage` blank → 422 `required`. Not in `Stages.All`, ordinal → 422 `out_of_range`.
2. **Forward only (GR-087 — ADR 0021):** `new → contacted → quotation → won`, and any open stage →
   `lost`. A closed lead (`won` or `lost`) refuses every move; a move to the same stage or an
   earlier one is refused 422 `stage`. No exception.
3. `stage` is `lost` and `reason` is blank → 422 `reason` `required`.
4. `stage` is `won` and neither the request nor the lead carries an amount → 422 `amount`
   `required` (GR-056 — ADR 0019). A `lost` move needs no amount.
5. Set `Stage`. `LostReason` = `reason` when the move is to `lost` (the only way into `lost` is
   from an open stage, whose `LostReason` is null). **The reason-dropping path — clearing
   `LostReason` on a move back out of `lost` — is deleted** (ADR 0021): `lost` is terminal, so
   that branch is unreachable. `Amount` is set when the request carries one; a `won` lead keeps it.
6. `stage` is `contacted` and `FirstContactedAt` is null → `FirstContactedAt = now`.

All checks happen before anything is set, so a refusal changes nothing (invariant 2). `now` comes
from the scaffold's `IClock` (`Common/Clock.cs`), passed in by the endpoint.

### Table `leads`: new columns from pass 2 and pass 5

| Column | Type | Null | Notes |
|---|---|---|---|
| `stage` | `nvarchar(9)` | no | default `'new'` for rows already stored. Length is the longest of the five |
| `lost_reason` | `nvarchar(max)` | yes | Unicode: may be Bangla (story 009 proves it) |
| `first_contacted_at` | `datetime2` | yes | UTC by convention (ADR 0002) |
| `amount` | `decimal(18,2)` | yes | pass 5. Nullable while the lead is open; required before `won` (GR-056, GR-057 — ADR 0019). No float |
| `next_follow_up_date` | `date` | yes | pass 5. A calendar date, no default (GR-067 — ADR 0020). `DateOnly` |

**Check constraints**, so the database refuses what the model refuses:
- `ck_leads_stage`: `stage` is one of the five, built from `Stages.All` as `ck_employees_role` is
  built from `Roles.All`.
- `ck_leads_lost_reason`: (`stage = 'lost'` and `lost_reason` is not null) **or** (`stage <> 'lost'`
  and `lost_reason` is null).
- `ck_leads_quantity`: `quantity >= 1`, no maximum (GR-046 — ADR 0017). Added at pass 5.
- `ck_leads_amount`: `stage <> 'won'` or `amount is not null` (GR-056 — ADR 0019). Added at pass 5.

**No endpoint sets `next_follow_up_date`.** ADR 0021 closes the API at the ten endpoints plus
`/health`, and none of the ten edits a lead's follow-up date. The column exists and the ruling says
the salesperson sets it; **the design records that no ruled route writes it and does not invent
one.** Recorded as an open question against this bolt.

### Transactions

Load the lead tracked and in scope, `MoveTo`, then one `SaveChanges`. Two moves of the same lead at
once: the last write wins. No source names a conflict rule, and an ordinary update is enough.

### Logging

None. The reason is free text and may name people, so it's never logged (SRS-096).

### OpenAPI

AGENTS.md wants `docs/api/openapi.yaml` to match every endpoint. That file and its generator are
Tareq's (scaffold blocker 0.11), and the docs tests fail locally (B4). **This pass doesn't write the
YAML.** The endpoint carries the metadata the generator reads, and the gap is reported to Tareq.

### Tests (fewest that prove the rules)

**Unit, `SutoliTees.Tests`, `ALeadMovesThroughTheFiveStagesTests`:**

| Rule | Test |
|---|---|
| AC6.2, AC6.3 | `a_lead_moves_forward_to_the_next_stage`: a theory, contacted → quotation, quotation → won |
| AC6.4 | `a_stage_outside_the_five_is_refused_and_the_lead_is_unchanged`: a theory, `Contacted`, `closed`, blank |
| AC6.5 | `the_first_move_to_contacted_records_the_moment_and_a_later_one_keeps_it` |
| AC7.1 | `a_lead_moved_to_lost_with_a_reason_is_lost_and_keeps_the_reason` |
| AC7.2 | `a_move_to_lost_without_a_reason_is_refused_and_the_lead_is_unchanged`: a theory, null and blank |
| AC7.4 | `a_move_to_another_stage_needs_no_reason` |
| Model ruling | `a_lead_leaving_lost_drops_its_reason` |

**HTTP, `SutoliTees.Api.Tests` through `SqliteApiFactory`, `MovingALeadsStageTests`:**

| Rule | Test |
|---|---|
| AC6.1 | `the_owner_moves_a_new_lead_to_contacted` |
| AC7.3 | `a_lead_moved_to_lost_answers_with_its_reason` |
| AC4.1 | `another_salesperson_moving_a_lead_gets_404` |
| AC4.2 | `a_missing_lead_and_another_salespersons_lead_answer_with_the_same_body`: same status, same bytes |

**Database:**

| Rule | Test | Where |
|---|---|---|
| AC6.6 | `the_database_refuses_a_stage_outside_the_five` | SQLite. The check constraint is ours, so it's a rule, not the framework |

That's 12 test methods. Pass 1's repository-level AC4.1 and AC4.2 tests stay: they prove the list,
and the HTTP tests prove the endpoint.

### Changes made at implement

1. **`first_contacted_at` is `datetimeoffset`, not `datetime2`.** The scaffold's `IClock` gives a
   `DateTimeOffset`, and the value is stored with offset zero, so it is still UTC (ADR 0002).
2. **The scaffold's `SqliteApiFactory` is fixed** (Tareq's test file). It never created the schema,
   and its shared in-memory database disappeared whenever the last connection closed. Now it keeps one
   connection open for its lifetime and creates the schema from the model. No HTTP test touched the
   database before this pass.
3. **The unit tests are in two files**, one per story: `ALeadMovesThroughTheFiveStagesTests` and
   `ALeadCannotBeLostWithoutAReasonTests`.
4. **`a_lead_leaving_lost_drops_its_reason` became `a_lead_that_is_not_lost_carries_no_reason`.** The
   first version still passed with the rule broken, so it now sends a reason as it leaves `lost`, and
   it proves both model decisions.
5. **Stage assertions are written as `BeEquivalentTo(new { Stage = ... })`** (Kashfia, 2026-12-23).
   The guard's stage rule reads `lead.Stage.Should()` as a sixth stage. The guard bug is reported to
   Tareq, not fixed here.
6. **`docs/api/openapi.yaml` is not generated** (Kashfia, 2026-12-23). The guard asks for it with the
   new route; it stays Tareq's (blocker 0.11).

### Open after pass 2

GR-021, GR-035, GR-071, GR-087, plus the OpenAPI document (Tareq's).

## Pass 3: story 008, the ownership history

Follows the approved model (`ddd-01-domain-model.md` pass 3). **No endpoint.**

### Files

| File | Change |
|---|---|
| `Domain/Leads/OwnershipChange.cs` | New. One row: `Sequence`, `LeadId`, `OwnerEmployeeId`, `ChangedAt`. Its constructor is internal, so only `Lead` makes one |
| `Domain/Leads/Lead.cs` | A private `_history` list exposed as `History`. `Create` gains `now` and records the first row. New `AssignTo(newOwner, now)` |
| `Domain/Leads/LeadRepository.cs` | New `GetHistoryAsync(id, caller)` |
| `Data/Configurations/LeadConfiguration.cs` | The `History` navigation, mapped to `lead_owner_history` |
| `Data/Migrations/<stamp>_AddLeadOwnerHistory.cs` | The migration |

**No `DbSet` for the history.** It is reached only through its lead, so nothing can write a row
except `Lead` (model: the lead is the aggregate root).

### Table `lead_owner_history`

| Column | Type | Null | Notes |
|---|---|---|---|
| `id` | `int` identity | no | primary key. **Also the order the rows were written** |
| `lead_id` | `uniqueidentifier` | no | FK → `leads.id`, no cascade delete |
| `owner_id` | `uniqueidentifier` | no | FK → `employees.id`, no cascade. The new owner |
| `changed_at` | `datetimeoffset` | no | always offset zero: UTC (AC8.4) |

- **Index:** `ix_lead_owner_history_lead_id` on (`lead_id`, `id`). It serves the one read.
- The fourth of the ten tables in use.

### Order: by `id`, the order written

**History reads back ordered by `id`, not by `changed_at`.**
- Rows are only ever added, and each is written when its change happens. Bolt 004 writes them
  inside its `SERIALIZABLE` transaction (ADR 0010), so two changes to one lead can't interleave. The
  order written is the order the changes happened (AC8.3).
- `changed_at` comes from a clock, and two app instances could disagree by a few milliseconds. The
  write order can't disagree with itself.
- **A practical reason too:** EF Core can't sort by a `DateTimeOffset` on SQLite. Sorting by
  `changed_at` would make the order test SQL Server only, so it couldn't run on this machine.

### Behaviour

- **`Lead.Create(customerId, owner, quantity, sizes, colours, deadline, now)`:** validates as
  before, then records the first row (AC8.1).
- **`Lead.AssignTo(newOwner, now)`:**
  - the same owner → nothing happens;
  - otherwise it sets `OwnerEmployeeId` and appends a row with `now.ToUniversalTime()` (AC8.4).
  - The owner itself isn't validated here. Bolt 004 chooses it, and the foreign key refuses an
    unknown employee.
- **`GetHistoryAsync(id, caller)`:** one query, `VisibleTo(caller)` → this lead → its history rows
  by `id`.
  - **No rows means `NoSuchLead()`**, the same 404. A visible lead always has at least one row
    (invariant 1), so "no rows" can only mean missing or out of scope.
- **Saving:** a tracked lead's new rows are inserted by the same `SaveChanges` that changes the
  owner, so the two always commit together.

### Changes to code already committed

- **Every `Lead.Create` call gains a `now`:** in the pass 1 and pass 2 tests. A mechanical change
  only.
- **Leads stored before this migration have no history row.** None exist outside tests, since
  nothing has been deployed. So the migration doesn't backfill, and invariant 1 holds from here on.

### Tests (fewest that prove the rules)

**Unit, `SutoliTees.Tests`, `EveryOwnershipChangeIsKeptInHistoryTests`:**

| Rule | Test |
|---|---|
| AC8.1 | `a_new_lead_records_its_first_owner_and_the_moment` |
| AC8.2 | `a_move_to_another_salesperson_adds_a_row_and_keeps_the_first` |
| AC8.4 | `the_moment_of_a_change_is_stored_in_utc`: a Dhaka-offset time goes in, offset zero comes out |
| Model ruling: same owner | `assigning_a_lead_to_its_current_owner_adds_no_row` |

**Repository, `SutoliTees.Api.Tests` on SQLite, `ReadingALeadsHistoryTests`:**

| Rule | Test |
|---|---|
| AC8.3 | `a_leads_history_reads_back_in_the_order_the_changes_happened`: three owners, stored and read back |
| Story 008 edge case: outside scope → 404 | `someone_outside_scope_reading_a_leads_history_gets_404`: the previous owner asks |

That's six test methods. The second repository test also proves model point 3: a previous owner
loses sight of the lead.

### Changes made at implement (pass 3)

1. **The history table has its own configuration file,** `Data/Configurations/OwnershipChangeConfiguration.cs`,
   one file per entity as the scaffold keeps them. `LeadConfiguration` maps only the navigation.
2. **EF added `IX_lead_owner_history_owner_id`,** as it does for every foreign key. Kept.

### Open after pass 3

GR-049 (a lead with no owner), GR-061 (from or to, and the reason: AC8.5), GR-062, GR-066 (no history
endpoint).

## Pass 4: story 009, Bangla from saving to searching

Follows the approved model (`ddd-01-domain-model.md` pass 4) and its two rulings: customers are seen
through the leads a person owns, and English search ignores case. **No endpoint.**

### Files

| File | Change |
|---|---|
| `Domain/Access/ScopeQueries.cs` | A second `VisibleTo`, for customers, built on the lead one |
| `Domain/Customers/CustomerRepository.cs` | New `SearchAsync(text, caller, page)` |
| `Data/Migrations/<stamp>_CollateCustomerNames.cs` | **Hand-written:** sets the collation of `customers.name` |
| `src/tests/SutoliTees.Api.Tests/ACustomerIsStoredAsGivenTests.cs` | Its AC3.4 test gains an `// AC9.1` label |

### Customer scope: one rule, through the lead rule

```
customers.Where(c => visibleLeads.Any(l => l.CustomerId == c.Id))
```

where `visibleLeads` is `db.Leads.VisibleTo(caller)`. **The customer scope is written on top of the
lead scope, not beside it.** When GR-013 or GR-014 widens what a person sees of leads, their
customers widen with it, and nothing else changes.

### The search

- **`SearchAsync(string? text, Caller caller, PageQuery page)`** returns `PageResult<Customer>`.
- A blank `text` → 422, field `search`, code `required`.
- Matching: `EF.Functions.Like(name, "%" + escaped + "%")`.
  - `%`, `_`, `[` and the escape character in the input are escaped, so a name with a `%` in it is
    searched for literally.
  - **Why `Like` and not `Contains`:** on SQLite, `Contains` becomes `instr()`, which is
    case-sensitive, so the English case ruling would fail there. `LIKE` ignores ASCII case on SQLite,
    and on SQL Server it follows the column's collation. One expression behaves the same on both.
- Order: by name, then by `id`, so pages are stable. Not ruled (GR-079 covers the default sort), and
  a proposal like the lead list's.

### Collation of `customers.name`

**`Latin1_General_100_CI_AS`**, set by a hand-written migration step on SQL Server.
- **`100`:** the version-100 collations carry Unicode 5.0 weights, which include the Bengali
  script. The older `SQL_Latin1_General_CP1_*` collations, the SQL Server default, give many Indic
  characters no weight, so they're ignored when comparing. That's the "matches everything" fault the
  model names.
- **`CI`:** case is ignored, per the ruling. **`AS`:** accents still count.
- **Hand-written, not in the EF model:** a model collation is written into SQLite's schema too, and
  SQLite has no such collation, so every SQLite test would fail at schema creation. The migration
  runs only on SQL Server. The EF model doesn't track the collation, so no later generated migration
  will undo it.
- **Not verifiable here.** Whether this collation really separates Bangla words is what the AC9.3
  SQL Server test proves, in CI. If it fails there, the collation is changed (`Bengali_100_CI_AS` is
  the next candidate) and the test reruns.

### Tests (fewest that prove the rules)

**SQL Server, `SutoliTees.Api.Tests`, `ANameInBanglaSavesAndSearchesTests`** (skipped locally, run in
CI):

| Rule | Test |
|---|---|
| AC9.2 | `a_bangla_lost_reason_is_read_back_unchanged` |
| AC9.3 | `part_of_a_bangla_name_finds_the_customer_and_no_other`: one Bangla customer that must match, one that must not |
| AC9.4 | `part_of_an_english_name_finds_the_customer_whatever_the_case`: `garments` finds `Dhaka Garments Ltd`, and not `Chittagong Prints` |

Each test creates its own salesperson and leads, so customers left by earlier runs in the shared CI
database are outside its scope. **The scope rule keeps the tests apart.**

**SQLite, repository, `SearchingCustomersTests`:**

| Rule | Test |
|---|---|
| Customer scope ruling | `a_search_finds_only_customers_of_the_callers_own_leads`: a matching customer of someone else's lead is not returned |
| Model: a blank search | `a_blank_search_is_refused` |

**AC9.1:** the existing AC3.4 test gains the label. That's five new test methods.

### Open after pass 4

GR-066 (no customer endpoint), GR-068 (cross-script search, printing: AC9.5), GR-079 (default sort).

## Pass 5: design reconciliation after the 2026-12-23 rulings

Documentation only — no source code was read or modified. Follows the pass 5 reconciliation in
`ddd-01-domain-model.md`. Where a design statement earlier in this file contradicts a ruling, the
ruling governs; the contradicting statements are listed here so the implement stage of this pass
knows what to change.

### Design statements a ruling now supersedes

| Section | Earlier design statement | Ruling | Design now |
|---|---|---|---|
| Pass 2, `MoveTo` step 3 | `LostReason` cleared on leaving `lost` | **GR-087** — ADR 0021 | Forward only; `won` and `lost` are terminal, so a lead never leaves `lost`. The reason-dropping path is deleted. The committed `a_lead_that_is_not_lost_carries_no_reason` test is rewritten to assert the terminal rule |
| Pass 2, "Open" table | Any of the five stages to any of the five | **GR-087** — ADR 0021 | `new → contacted → quotation → won`, and any open stage → `lost`; a backward move or a move from `won`/`lost` is refused 422 naming `stage` |
| Pass 2, "Who may move a lead" | A sales manager moving another's lead fails closed (404) | **GR-021** — ADR 0013 | `PATCH /leads/{id}/stage` is allowed to `owner`, `sales manager` (own team) and `salesperson` (own leads); an `operator` is denied 403 (ADR 0018). Scope is ADR 0012: owner all, manager their `manager` column team, else own |
| Pass 1, scope | "The base rule applies to every role until GR-013 and GR-014 are ruled" | **GR-013, GR-014** — ADR 0012 | `VisibleTo` carries the three ADR 0012 branches |
| Pass 1, `Lead.Create` | No `amount` parameter | **GR-056** — ADR 0019 | `leads.amount` is a nullable `decimal(18,2)` column while the lead is open; a move to `won` with no amount answers 422 naming `amount`; a `lost` lead carries no amount requirement |
| Pass 1, `next_follow_up_date` | Blocked on SRS OQ-08 | **GR-067** — ADR 0020 | A nullable calendar date column set by the salesperson; when it passes with the lead open a manager notice is written (GR-053, one row per sales manager) |
| Pass 3, `lead_owner_history` | Reason not stored; AC8.5 blocked | **GR-061** — ADR 0020 | Confirmed: new owner and moment only. The table needs no schema change. History is kept forever (GR-062) |
| Pass 1, quantity | `int`, no check constraint (GR-046 open) | **GR-046 / GR-047** — ADR 0017 | A whole number of 1 or more, no maximum; the 100-piece gate reads `leads.quantity` as a whole |
| Pass 4, `SearchAsync` / printing | Cross-script search and printing open (GR-068) | **GR-068 / GR-069** — ADR 0021 | Every free-text field accepts Bangla and English; search follows the existing collation; printing is the browser's print of a page; the interface is English only for now |
| Pass 3, waiting lead | A lead with no owner not modelled | **GR-049** — ADR 0017 | A waiting lead is stored with no owner; `POST /leads` answers 201; the owner column becomes nullable for the waiting state |
| Pass 2, endpoint set | No customer or notification endpoint yet | **GR-066** — ADR 0021 | Ten endpoints plus `GET /health`, nothing else; no customer, employee or notification endpoint |

### Scope enforcement points (pass 5)

ADR 0012's three branches live in one place — `ScopeQueries.VisibleTo(caller)` in the data-access
layer — and every read and every scoped write goes through it. Nothing checks scope in an endpoint.

| Point | Query | Branch that widens it |
|---|---|---|
| Lead by id, read or move | `db.Leads.VisibleTo(caller).SingleOrDefaultAsync(l => l.Id == id)` | owner: no filter; manager: owner in the team; else own |
| Lead list | `db.Leads.VisibleTo(caller)` then `OrderBy(deadline).ThenBy(id)` | same |
| Lead history | `db.Leads.VisibleTo(caller)` → this lead → `lead_owner_history` by `id` | same |
| Customer search | `customers.Where(c => db.Leads.VisibleTo(caller).Any(l => l.CustomerId == c.Id))` | same, through the lead rule |

- **A manager's team is the `manager` column on `employees`** (GR-014), nullable. A query must not
  assume every employee has a manager.
- **A record outside scope answers 404**, never 403 (GR-015, ADR 0018); a role that may not call the
  route answers 403 (GR-012, ADR 0013).
- **The `operator` role is denied both lead routes** (`POST /leads` and `PATCH /leads/{id}/stage`),
  and every report and target path (ADR 0013).
- **An ownerless (waiting) lead is nobody's** until bolt 004 assigns it; what a manager sees of one
  is left open by ADR 0013 and not decided here.

### The two new columns (pass 5)

- **`leads.amount`** — nullable `decimal(18,2)` (GR-056, GR-057 — ADR 0019). Set on the move to
  `won`; a `won` move with no amount is 422 naming `amount`; a `lost` lead carries no amount
  requirement. `Lead.Create` has no `amount` parameter and keeps none: requiring it at creation
  would refuse a real lead whose price is not yet known. No float or double.
- **`leads.next_follow_up_date`** — nullable `date`, `DateOnly`, no default (GR-067 — ADR 0020).
  Not required at creation. Set by the salesperson.
- **`leads.owner_id` becomes nullable** — the waiting lead (GR-049 — ADR 0017): a lead nobody
  eligible can take is stored with no owner, `POST /leads` answers 201. It is the one exception to
  "one owner per open lead".
- **`leads.quantity` gains `ck_leads_quantity` (`>= 1`)** (GR-046 — ADR 0017); no maximum.

### The notice and the history writes (pass 5)

- **`lead_owner_history` is unchanged** (GR-061 — ADR 0020): `id`, `lead_id`, `owner_id`,
  `changed_at` — the new owner and the moment only. No reason column, no previous-owner column (the
  previous owner is the preceding row). Kept forever (GR-062). Written by `Lead.AssignTo` inside
  bolt 004's `SERIALIZABLE` transaction; this bolt writes the row, bolt 004 owns the transaction.
- **No history row on a stage move.** A stage move changes no owner, so `MoveTo` writes none.
- **`notifications` (GR-053 — ADR 0020):** one row per recipient — `id`, `employee_id`, `lead_id`
  (nullable), `kind`, `body`, `created_at`, `read_at` (nullable). The client pulls on load;
  marking read sets `read_at`; no delete. A manager notice to several managers writes one row per
  manager (GR-022 — ADR 0018).
- **No notice is written by this bolt's two endpoints.** The notices of requirements 9, 10 and 11
  originate in bolt 004's assignment path. This bolt's follow-up notice (a manager notice when
  `next_follow_up_date` passes with the lead open, once per lead-date pair) belongs to the
  per-minute job (ADR 0006, ADR 0020) — not to `PATCH /leads/{id}/stage`.
- **Notice writes follow the same rule the plan states:** after the change commits, never inside a
  transaction that could roll the change back; bolt 004 writes its manager notice in the same
  transaction as the stored waiting lead (GR-049).

### What the implement stage of pass 5 changes

| File / area | Change |
|---|---|
| `Domain/Leads/Lead.cs` | `MoveTo(stage, reason, amount, now)`: forward-only check, terminal refusal, `won` amount check; reason-dropping branch deleted. `Amount`, `NextFollowUpDate` properties |
| `Domain/Access/Caller.cs` | holds the role; `Caller.Of(employee)` unchanged in shape |
| `Domain/Access/ScopeQueries.cs` | `VisibleTo` three ADR 0012 branches |
| `Domain/Leads/LeadRepository.cs` | ownerless-lead handling if the snapshot query needs it |
| `Endpoints/LeadEndpoints.cs` | route check: `operator` 403; amount in the request; amount/nextFollowUpDate in the 200 body |
| `Data/Configurations/LeadConfiguration.cs` | `amount` `decimal(18,2)`, `next_follow_up_date` `date`, `owner_id` nullable, two check constraints |
| `Data/Migrations/<stamp>_AddLeadAmountAndFollowUp.cs` | The migration |
| `src/tests/SutoliTees.Tests/ALeadCannotBeLostWithoutAReasonTests.cs` | `a_lead_that_is_not_lost_carries_no_reason` rewritten to the terminal rule (ADR 0021) |

### Tests (fewest that prove the rules, pass 5)

**Unit, `SutoliTees.Tests`:**

| Rule | Test |
|---|---|
| GR-087 forward only | `a_lead_cannot_skip_a_stage_or_move_back` — a theory over `new → quotation`, `quotation → contacted`, `won → quotation`, `lost → contact` |
| GR-087 terminal | `a_closed_lead_refuses_every_move` (replaces `a_lead_that_is_not_lost_carries_no_reason`) |
| GR-056 | `a_move_to_won_without_an_amount_is_refused_naming_amount` |
| GR-056 | `a_move_to_won_with_an_amount_is_won` |
| GR-056 | `a_move_to_lost_needs_no_amount` |
| GR-067 | `a_new_lead_carries_no_follow_up_date_by_default` |

**HTTP, `SutoliTees.Api.Tests`:**

| Rule | Test |
|---|---|
| GR-021 / ADR 0013 | `a_manager_moves_a_teams_lead_and_a_lead_outside_the_team_answers_404` |
| ADR 0012 | `an_owner_moves_any_lead` |
| GR-012 / ADR 0018 | `an_operator_moving_a_leads_stage_gets_403` |
| GR-056 | `a_move_to_won_without_an_amount_answers_422_naming_amount` |
| AC5.1 | `a_salesperson_sees_every_lead_and_a_manager_sees_the_team` (scope, through the list) |

**Database:** `ck_leads_amount` and `ck_leads_quantity` are the constraints; the existing
`the_database_refuses_a_stage_outside_the_five` pattern covers them — one test each.

### Notices, follow-up and the seed (cited by ruling)

- **Notices (GR-053, ADR 0020):** one `notifications` row per recipient — `id`, `employee_id`,
  `lead_id` (nullable), `kind`, `body`, `created_at`, `read_at` (nullable); the client pulls on
  load; marking read sets `read_at`; no delete. Written in the same transaction as the event; the
  existing "notice is written after the commit" plan note for non-transactional callers stays as
  it is.
- **Seed (ADR 0022):** fictional and demo-shaped — one owner, one sales manager, five salespeople
  (the first two by name order are senior), six operators split three and three across the shifts;
  `example.com` addresses; the seeded leads, roster, leave and attendance replay the demo; each
  seeded salesperson's target is ৳5,00,000 (ADR 0019, GR-073).

### Open after pass 5

GR-079 (default sort; page size ruled 20/100), GR-059 (closed by ADR 0024), GR-088. The blocked
criteria AC5.1, AC5.5, AC8.5 and AC9.5 are closed by ADR 0013, ADR 0020 and ADR 0021 as recorded
in the model.

- **Open question, recorded not invented:** `next_follow_up_date` is set by the salesperson
  (GR-067), yet ADR 0021 closes the API at ten endpoints plus `/health` and none of the ten writes
  it. This design adds no route. A ruling is needed on how the date is written (the brief names no
  edit endpoint); until then the column exists and no path sets it.
- **GR-088** (OKR target bands) is not this bolt's row; left open by ADR 0019 and ADR 0022.

## The plan for later passes

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns two of the ten.**

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | **002-leads-and-lifecycle** — this bolt |
| `PATCH /leads/{id}/stage` | **002-leads-and-lifecycle** — this bolt |
| `POST /leave-requests` | 003-shifts-roster-leave-attendance |
| `POST /leave-requests/{id}/approve` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-in` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-out` | 003-shifts-roster-leave-attendance |
| `GET /roster?week=` | 003-shifts-roster-leave-attendance |
| `POST /roster-entries` | 003-shifts-roster-leave-attendance |
| `GET /targets/me` | 005-reports-and-targets |
| `GET /reports/leads?month=` | 005-reports-and-targets |

No version prefix on any of them. `POST /leads` runs the assignment of SRS-016 to SRS-021, which is
bolt 004's rule; the design must route the assignment through bolt 004's single path rather than
write a second one. **No read path for a lead by identifier and no path for editing quantity, sizes,
colours or deadline is named by the brief** — the design stage records that as a question and does
not invent a path.

## Data Access

The stage will design the reads and writes against `leads` and `lead_owner_history` with bolt 001's
scope filter applied in the data-access layer. Column types, keys, indexes and constraints are
GR-054. The migration is EF Core 10 against SQL Server 2022 — ADR 0008.

Blocked on: GR-079 (the default sort for the lead list). **Closed at pass 5:** the money amount is
`leads.amount`, `decimal(18,2)` (GR-056, GR-057 — ADR 0019); the page size 20/100 is ruled. The
money question is GR-056, not GR-018 (see the pass 5 table).

## Transactions

The stage will state the transaction boundary for each write. **The ownership change and the history
row are written inside bolt 004's `SERIALIZABLE` assignment transaction — ADR 0004 and ADR 0010 —
and this bolt does not open a second one around them.** A stage move that does not change the owner
is an ordinary transaction; the design must say so rather than leave it implied.

The notice, when there is one, is written **after** the commit, never inside the transaction — a
failed notice must never roll back a change that already succeeded. The notice mechanism itself is
GR-053.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. The design must inject the clock
so no rule calls `DateTime.UtcNow` directly, which is what makes a boundary provable at a fixed
instant. `first_contacted_at` and `changed_at` are both UTC.

Blocked on: GR-027 (whether the display zone is Dhaka, and whether shift times are wall-clock or
UTC instants), GR-036 (whether the 2-working-hour clock starts at creation or at assignment — it
changes when a lead is due).

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`. The design stage will say how
a 422 names the bad field for a missing quantity, a missing deadline, a stage outside the five, and
a lost move with no reason — and how a record outside the caller's scope answers 404 with a body
indistinguishable from a record that does not exist.

Closed at pass 5: GR-016 (ADR 0013), GR-049 (ADR 0017: `POST /leads` answers 201 for a waiting
lead), GR-087 (ADR 0021: forward only, `won` and `lost` terminal). The 422 field names are the
pass 2 and pass 5 tables above.

## Open Questions Blocking This Stage

*The pass 1 list, kept as written. The pass 5 section above records which rows the 2026-12-23
rulings closed (GR-013, GR-014, GR-016, GR-021, GR-027, GR-035, GR-036, GR-046, GR-047, GR-049,
GR-053, GR-056, GR-057, GR-058, GR-061, GR-062, GR-067, GR-087 and SRS OQ-08, OQ-29, OQ-34,
OQ-38). GR-054 (in part) and GR-079 (default sort) remain open.*

- **GR-016 / SRS OQ-40** — who may create a lead is not stated, so `POST /leads`'s route check
  cannot be written.
- **GR-018 / SRS OQ-18** — where a lead's money amount is recorded; the brief names no money column.
- **GR-027** — the display zone, and whether shift times are wall-clock or UTC instants.
- **GR-035 / SRS OQ-37** — which of the five stages count as an open lead.
- **GR-036 / SRS OQ-15** — whether the 2-working-hour clock starts at lead creation or at assignment.
- **GR-047 / SRS OQ-05** — whether the 100-piece threshold reads `quantity` as a whole or a per-size
  total.
- **GR-049 / SRS OQ-13** — what `POST /leads` answers when a lead cannot be assigned.
- **GR-053 / SRS OQ-07** — how an in-app notice is stored, delivered and read.
- **GR-054** — every column type, key, index, nullability and constraint.
- **GR-057 / SRS OQ-24** — the money numeric type; ADR 0007 fixes the currency and the sign and
  explicitly does not state the type.
- **GR-058 / BRD OQ-38** — which sign form is shown.
- **GR-079 / SRS OQ-30** — the page size, its default and its maximum, and the default sort.
- **GR-087** — which stage transitions are legal.
- **SRS OQ-08** — what a next follow-up date means, who sets it, its default, and what happens when
  it passes.
- **SRS OQ-34** — the shape of the sizes and colours fields, so the server can validate them.
- **SRS OQ-38** — whether `lead_owner_history` records a reason for the change, and whether it is
  required.
- **SRS OQ-29 / GR-069** — what "printing" covers in this system, and how far Bangla reaches.
