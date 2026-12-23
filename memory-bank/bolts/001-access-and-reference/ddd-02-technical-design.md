---
id: ddd-02-technical-design
bolt: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T09:33:55Z'
---

# Technical design — bolt 001-access-and-reference

**Pass 1 of 4: story 001 only.** This designs the employee record from `ddd-01-domain-model.md`.
Stories 003, 004 and 002 are designed in later passes. Their sections are kept at the end,
unchanged in intent.

**Stack** (ADR 0008): .NET 10 minimal API, EF Core 10.0.16, SQL Server 2022.
**Sign-in** (ADR 0011): set up but not connected.

## Architecture Pattern

Domain-driven layout, one folder per domain area (`coding-standards.md` §File Organization).
- Rules live in `Domain/`.
- Persistence configuration lives in `Data/`.
- Endpoints map routes only.

**Pass 1 adds no endpoint** (option 1; GR-066 open). So there is no presentation layer in this pass,
and nothing registers in `Program.cs`, which is Tareq's. The repository is reached directly by the
tests and, later, by the stories that read employees.

## Layer Structure

| Layer | Pass 1 content | Path | Owner |
|---|---|---|---|
| Presentation | none | — | — |
| Application | none | — | — |
| Domain | `Employee` (aggregate root, built only through a factory that enforces the role rule), `EmployeeRepository` | `src/api/SutoliTees/Domain/Employees/` | Kashfia |
| Infrastructure | `EmployeeConfiguration` (table `employees`), `DbSet<Employee> Employees`, one migration | `Data/Configurations/EmployeeConfiguration.cs`; `Data/SutoliTeesDbContext.cs`; `Data/Migrations/` | Kashfia (custodian of the DbContext) |

**Reused, not changed:**
- **The four roles:** `Roles.All` in `Auth/`.
- **The typed error contract:** in `Common/` (Tareq's).

If `Common/` has no way to express "this field is invalid" for a domain refusal, that is raised to
Tareq through `aidlc-docs/aidlc-state.md`. `Common/` is not edited.

## API Design

**None in pass 1.** The brief's ten endpoints include no employee route, and GR-066 is open. The
OpenAPI document is unchanged by this pass.

**Consequence for AC1.3 and AC1.4.** Each says "the server answers 422 naming the role field". With
no route, pass 1 proves the refusal as far as the domain can:
- The refusal names the `role` field.
- It is expressed in the error contract's terms, which the shared handler maps to 422 (SRS-089).
- No record is stored.

The HTTP status itself is asserted when an employee route exists. That needs a ruling on GR-066,
so these two criteria are recorded as **partly proven** in the test report.

## Domain rules

`Employee.Create(name, role, isSenior, loginIdentifier)` returns either an employee or a refusal.
It never returns a half-built object.

| Input | Rule | Refusal |
|---|---|---|
| `role` absent or blank | AC1.3, SRS-089 | field `role`, code `required` |
| `role` not exactly one of `Roles.All` | AC1.4, SRS-031–034 | field `role`. The code word comes from the error contract's existing vocabulary in `Common/`. **None is invented here** |
| `name` | Stored as given, Unicode, never normalised (AC1.6) | no rule beyond what the stories state |
| `isSenior` | A yes/no value, required (ruling 2026-12-23) | — |
| `loginIdentifier` | Stored as given. **No format check** (GR-011) | — |

- **Role comparison is exact, ordinal and case-sensitive.** `Sales Manager` is refused, because the
  brief spells it `sales manager`.
- **Missing values for name, flag and login.** A missing name, flag or login is a binding concern
  once a route exists. In pass 1 the factory's parameter types make "missing" unrepresentable for the
  flag. For name and login, no criterion states a rule, so none is added.

## Data Model

The `employees` table, one of the brief's ten. This is the table owner's proposed column design for
this one table. GR-054 (column design for all ten tables) stays open for the other nine.
**Confirm or change it at this checkpoint.**

| Column | Type | Null | Why |
|---|---|---|---|
| `id` | `uniqueidentifier` (`Guid`), primary key | no | Every later table references an employee. **Changed from `int` at the implement checkpoint (approved 2026-12-23):** `ApplicationUser.EmployeeId` is already a `Guid`, and the key must match it. EF Core generates the value |
| `name` | `nvarchar(max)` | no | **`nvarchar`, not `varchar`, is what makes AC1.6 true on SQL Server.** `varchar` would turn Bangla into `?`. No length is stated anywhere, so none is imposed |
| `role` | `nvarchar(13)` with a `CHECK` constraint limiting it to the four values | no | 13 is the length of the longest role, `sales manager`. The check is a second guard behind the domain rule, so a row with a fifth role can't exist even via SQL |
| `is_senior` | `bit` | no | Ruling 2026-12-23: a yes/no flag |
| `login` | `nvarchar(256)` | no | The login *identifier*. 256 matches ASP.NET Core Identity's user-name length, the scheme ADR 0011 rules, so story 002 can link to it without a resize. **No unique index:** whether two employees may share a login is open, carried to story 002 |

- **Naming:** column and table names follow the convention the existing DbContext already uses; that
  is confirmed at implement. The table name `employees` is fixed by the brief.
- **Not added:** no `created_at` and no audit column, because no source asks for one. No team column
  (GR-014). No target column; that's unit 005.
- **Migration:** one migration, `AddEmployees`, committed with the model change (`data-stack.md`
  §Migrations).
- **Seed:** none in pass 1. Which two salespeople are senior is GR-024, and the login identifiers
  are GR-011. The seed stays empty rather than invented.

## Transactions

One ordinary transaction per write (a single `SaveChanges`). Nothing here takes a lock. The
`SERIALIZABLE` assignment transaction is bolt 004's (ADR 0010).

## Security Design

| Concern | Approach |
|---|---|
| Authentication | None. ADR 0011 keeps sign-in disconnected, and the guard refuses wiring it |
| Authorisation | No role check on storing an employee. Who may create one is GR-012, story 002 |
| Personal data | An employee's name and login identifier are never logged (SRS-096, `coding-standards.md` §Logging). Pass 1 writes no log line |
| Password | Not stored in pass 1. The hashing and the credential are story 002 (SRS OQ-06) |

## NFR Implementation

| Requirement | Approach |
|---|---|
| Bangla round-trip (SRS-065, AC1.6) | `nvarchar`, and no trimming, casing or normalisation in code |
| Validation on the server (SRS-088) | The factory is the only way to make an `Employee` |
| Paging (SRS-092, AC1.5) | `Blocked: SRS OQ-30` / GR-079. Not built |
| Time (ADR 0002) | No time attribute in pass 1, so the clock is not used |

## Tests (pass 1)

Five tests, one per buildable criterion, named after it (`coding-standards.md` §Testing):

| AC | Test | Project, fixture | Why there |
|---|---|---|---|
| AC1.3 | `an_employee_with_no_role_is_refused_naming_the_role_field` | `SutoliTees.Tests` (no database) | A domain rule |
| AC1.4 | `an_employee_with_a_role_outside_the_four_is_refused_naming_the_role_field` | `SutoliTees.Tests` | A domain rule; includes the near-misses `manager` and `Sales Manager` |
| AC1.1 | `a_stored_employee_carries_its_role_seniority_and_login` | `SutoliTees.Api.Tests`, **SQL Server** fixture | Persistence against the real column types |
| AC1.2 | `an_employee_is_read_back_exactly_as_stored` | `SutoliTees.Api.Tests`, **SQL Server** fixture | Same |
| AC1.6 | `a_bangla_name_is_read_back_unchanged` | `SutoliTees.Api.Tests`, **SQL Server** fixture | **SQLite stores all text as Unicode, so this test passes on SQLite even with a `varchar` column. Only SQL Server can make it fail.** That's the same trap the data stack warns about for the lock |

- "No employee record is stored" (AC1.3, AC1.4) follows from the factory never producing an
  employee. No database test is needed for it.
- **Locally**, the three SQL Server tests are **skipped**, because Docker isn't available. **They
  run in CI**, on the PR's `api` job, against SQL Server 2022.

## Integration points

- **Unit 002:** a lead's owner references `employees.id`.
- **Unit 003:** roster, leave and attendance reference `employees.id`.
- **Unit 004:** the 100-piece gate reads `is_senior`.
- **Unit 005:** a target sits on the employee.

All are later. Pass 1 exposes `EmployeeRepository.FindAsync` for them and nothing else.

## Open questions (pass 1)

- **GR-066:** whether an employee endpoint exists. It decides whether AC1.3 and AC1.4 can be proven
  as HTTP 422.
- **GR-011:** the login identifier's format.
- **GR-023, second half:** whether seniority means anything for operators.
- **GR-024:** which two salespeople are senior (seed).
- **GR-079:** paging (AC1.5).
- **GR-054:** confirmed for `employees` only, if you approve the table above.

## Pass 2: story 003, the customer

Designs the pass 2 section of `ddd-01-domain-model.md`. Like pass 1, it adds **no endpoint**
(GR-066 is open), registers nothing in `Program.cs`, and leaves the OpenAPI document unchanged.

### Layer Structure

| Layer | Pass 2 content | Path | Owner |
|---|---|---|---|
| Domain | `Customer`, built only through `Customer.Create`; `CustomerRepository` | `src/api/SutoliTees/Domain/Customers/` | Kashfia |
| Infrastructure | `CustomerConfiguration` (table `customers`), `DbSet<Customer> Customers`, one migration | `Data/Configurations/CustomerConfiguration.cs`; `Data/SutoliTeesDbContext.cs`; `Data/Migrations/` | Kashfia |

### Domain rules

`Customer.Create(name)` returns a customer or refuses it.

| Input | Rule | Refusal |
|---|---|---|
| `name` missing, empty or whitespace only | Ruling, Kashfia, 2026-12-23 | 422, field `name`, code `required`. This is the same code `Employee.Create` uses for a missing role |
| `name` present | Stored exactly as given: no trimming, casing or normalisation (AC3.4, SRS-065) | — |

**The shared Bangla rule.** For both names, it comes down to two things: an `nvarchar` column, and
code that never alters the text. In code that's one `IsUnicode()` call per column. A shared helper
would be more code than the copy it replaces, so none is added. The rule is stated once, in a
comment on each column.

### Data Model

The `customers` table, one of the brief's ten.

| Column | Type | Null | Why |
|---|---|---|---|
| `id` | `uniqueidentifier` (`Guid`), primary key | no | Same key type as `employees`, so every key in the schema is one kind. Unit 002's `leads` will reference it |
| `name` | `nvarchar(max)` | no | `nvarchar` for Bangla (AC3.4). No length is stated anywhere. **No unique index:** two customers may share a name |

- **Not added:** no contact, phone, address or notes columns (GR-063 second half), no owner column
  (scope goes to pass 3), and no timestamps.
- **Migration:** one migration, `AddCustomers`, which creates only `customers`. The Identity tables
  already exist from pass 1. EF's generated `#pragma warning disable 612, 618` lines are removed, as
  in pass 1, and the build must still pass with warnings as errors.
- **Seed:** none. No source names a customer.

### Repository

`CustomerRepository`, with `AddAsync(customer)` and `FindAsync(id)`. `FindAsync` doesn't track,
so a read-back comes from the database, not EF's cache.

It's the same shape as `EmployeeRepository` today. They're kept as two classes, not one generic
repository, because they diverge from pass 3: scope applies differently to employees and
customers, and bolt 002 adds the customer's history read.

### Transactions, security, NFRs

Same as pass 1:
- **Transactions:** one ordinary `SaveChanges` per write, no lock.
- **Auth:** none. No role check (GR-012).
- **Logging:** pass 2 writes no log line. A customer's name counts as personal data
  (`coding-standards.md` §Logging), so it would never be logged.

### Tests (pass 2)

| AC | Test | Project, fixture | Why there |
|---|---|---|---|
| Ruling 2026-12-23 | `a_customer_with_no_name_is_refused_naming_the_name_field` (null, empty, blank) | `SutoliTees.Tests` | A domain rule |
| AC3.1 | `a_stored_customer_is_read_back` | `SutoliTees.Api.Tests`, **SQL Server** | Persistence through the real migration |
| AC3.4 | `a_customer_name_is_read_back_exactly_as_saved` (one Bangla name, one English name) | `SutoliTees.Api.Tests`, **SQL Server** | Only SQL Server can catch a `varchar` column |

That's three tests. AC3.3's test lands with bolt 002, and AC3.2 stays blocked (GR-063). As in pass
1, the SQL Server tests are **skipped locally** and **run in CI**.

### Open questions (pass 2)

- **GR-063:** what history contains (AC3.2), and whether a customer needs more than a name.
- **GR-066:** no customer endpoint.
- **GR-012:** who may create a customer.
- **GR-054:** confirmed for `customers` only, if you approve the table above.
- **Customer scope:** goes to pass 3 (see the model).

## Pass 3: story 004, scope and the 404 rule

**Designed now, built with bolt 002.** Nothing in this pass adds a table, a column, a migration or
an endpoint. The pieces below are written in the same commit as the first scoped repository
(`LeadRepository`), because a scope filter with no record to filter would be dead code.

### Layer placement

| Piece | Where | Why there |
|---|---|---|
| `Caller` | `Domain/Access/Caller.cs` | Domain value; every scoped repository takes one |
| `IOwnedRecord` | `Domain/Access/IOwnedRecord.cs` | Lets one filter serve leads, leave, attendance and targets |
| `VisibleTo(caller)` | `Domain/Access/ScopeQueries.cs`, an `IQueryable` extension | **The only implementation of the scope rule.** `coding-standards.md`: scope lives in the data-access layer, never in an endpoint |
| `OrNotFound()` | the same file | **The only place** a scoped *nothing* becomes the existing `ApiException.NotFound` |

### Design decisions

1. **`Caller` is built from a stored `Employee`, never from client-supplied fields.** It holds the
   employee's `Id` and `Role`. Under ADR 0011 the endpoint receives an employee identity as an
   explicit parameter (with the comment ADR 0011 requires), loads that employee, and builds
   `Caller` from the record. So the role always comes from the database, and the connecting commit
   only changes where the identity comes from.
2. **One filter, applied inside the query.** Every scoped read is
   `db.<Set>.VisibleTo(caller)` followed by the identity or list condition, then
   `SingleOrDefaultAsync` or the page query. The filter runs in SQL, so a record outside scope is
   never loaded. "Missing" and "not yours" are the same `null`.
3. **Base rule only, failing closed.** `VisibleTo` is
   `Where(r => r.OwnerEmployeeId == caller.EmployeeId)` for **every role**. The sales manager's
   team (GR-014) and the owner role's view (GR-013) are added inside `VisibleTo` when ruled, and
   nowhere else.
4. **A uniform property, the ERD's column names.** Each owned entity exposes `OwnerEmployeeId` and
   maps it to its own column: the lead's owner column (its name is bolt 002's, the ERD doesn't fix
   it), and `employee_id` on leave, attendance and targets. The filter is written once. The tables
   keep their ERD names.
5. **One not-found answer.** `OrNotFound()` turns `null` into `ApiException.NotFound`. The existing
   error handler writes the body. No endpoint builds its own 404, so the two bodies cannot drift
   (AC4.2). The body names neither the owner nor whether the record exists.
6. **A list is the same filter plus paging.** `ListVisible` uses `VisibleTo`, then the paging of
   SRS-092. Page size waits on `SRS OQ-30` / GR-079. Bolt 002 builds the list with whatever
   ruling exists by then.

### If GR-015 is ruled 403

This design depends on "missing" and "not yours" being the same lookup. A 403 for an existing
record of another user needs **two** lookups: does it exist, then is it in scope. That changes
`FindVisible` in every repository, and the identical-body test of AC4.2 becomes a test that they
**differ**. So a ruling is cheapest before bolt 002 builds its first scoped read.

### Data Model

No change. Pass 3 adds no table, column or index. The index on the lead's owner column belongs to
bolt 002, where the column is created.

### Security Design

| Concern | Approach |
|---|---|
| Who is asking | An explicit parameter until ADR 0011's connecting commit. **Trusted as given, so it proves nothing about the real caller.** ADR 0011 accepts this, and the scope logic doesn't change when the token replaces it |
| Existence leak | One lookup, one `null`, one 404 (decisions 2 and 5) |
| Role-to-action check | Not here. GR-012 / story 002 |
| Logging | The not-found path logs no record id, no employee id and no name (SRS-096) |

### Tests (planned, written in bolt 002)

All in `SutoliTees.Api.Tests` through `SqliteApiFactory`. **SQLite is safe here:** the rule is
a `WHERE` clause, with no Unicode column or lock involved, so the SQLite trap doesn't apply.

| Criterion | Test | Fails if |
|---|---|---|
| AC4.1 | `another_salespersons_lead_answers_404` | `VisibleTo` is removed |
| AC4.2 | `a_missing_lead_and_another_salespersons_lead_answer_identically`: same status, same body bytes | an endpoint writes its own not-found answer, or the scope check moves after the lookup |
| AC4.4 | `a_salespersons_list_holds_only_their_own_leads` | `VisibleTo` is removed from the list |

That's three tests. **No test is written for the interim "owner and manager see only their own".**
That's the fail-closed default, not a ruled business rule. AC4.3 and AC4.5 get their tests when
GR-014 and GR-013 are ruled.

### Open questions (pass 3)

- **GR-015 / SRS OQ-23:** 404 or 403. Built as 404. A late 403 ruling costs the redesign above.
- **GR-014 / BRD OQ-27:** what a team is (AC4.3).
- **GR-013 / SRS OQ-26:** the owner role's scope (AC4.5).
- **GR-079 / SRS OQ-30:** page size for `ListVisible`.
- **Bolt 002:** which HTTP parameter carries the caller's identity until sign-in connects. ADR 0011
  requires an explicit parameter, but doesn't say which.
- **Customer scope:** `customers` has no owner column.

## Later passes

- **Bolt 002:** `CustomerHistoryReader` and AC3.3's test, once `leads` exists. Pass 3's `Caller`,
  `VisibleTo`, `OrNotFound` and the three story 004 tests, with `LeadRepository`.
- **Pass 4, story 002:** the credential, sign-in and the 401 and route checks, in ADR 0011's
  connecting commit (GR-010, GR-011, GR-012).
