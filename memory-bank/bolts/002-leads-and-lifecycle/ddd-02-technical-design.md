---
id: ddd-02-technical-design
bolt: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T09:45:58Z'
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

1. **`Caller` holds the employee identity only, not the role.** Nothing reads the role until GR-013
   or GR-014 is ruled. It is still built only by `Caller.Of(employee)`, so a bare `Guid` can't pose
   as a caller.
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
  It's still required: a non-null column with a foreign key.
- Text is stored exactly as given: no trimming (invariant 3).
- **Assumption, checked at implement:** `ApiException` can carry more than one error, because the
  contract body is `{"errors":[...]}`. If it carries one, implement adds a many-error form there.
  That's the only change to it.

### Table `leads`

| Column | Type | Null | Notes |
|---|---|---|---|
| `id` | `uniqueidentifier` | no | primary key |
| `customer_id` | `uniqueidentifier` | no | FK → `customers.id`, **no cascade delete** |
| `owner_id` | `uniqueidentifier` | no | FK → `employees.id`, no cascade delete. Property `OwnerEmployeeId`, so code never says a bare "owner" |
| `quantity` | `int` | no | no check constraint (GR-046 open) |
| `sizes` | `nvarchar(max)` | no | Unicode: free text may be Bangla |
| `colours` | `nvarchar(max)` | no | Unicode |
| `deadline` | `date` | no | `DateOnly`. GR-031 ruling |

- **Index:** `ix_leads_owner_id_deadline` on (`owner_id`, `deadline`, `id`). It serves the scope
  filter and the list order in one index.
- **No cascade:** deleting a customer or an employee must never silently delete leads. No delete
  path exists anyway.
- This is the third of the ten tables in use. The guard counts them.

### Scope and the 404

- `VisibleTo(this IQueryable<Lead> q, Caller caller)` is
  `q.Where(l => l.OwnerEmployeeId == caller.EmployeeId)`. It's the same rule for every role, failing
  closed.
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

Blocked on: GR-018 (where a lead's money amount is recorded), GR-057 (the money numeric type),
GR-079 (the page size and default sort for the lead list).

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

Blocked on: GR-016 (who may create a lead), GR-049 (the status code `POST /leads` answers when
nobody eligible is checked in), GR-087 (which stage transitions are legal).

## Open Questions Blocking This Stage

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
