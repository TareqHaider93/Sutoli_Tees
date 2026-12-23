---
id: ddd-02-technical-design
bolt: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T07:34:49Z'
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
| `id` | `int`, identity, primary key | no | Every later table (leads, roster entries, leave, attendance, targets) references an employee. A small integer key is the SQL Server default and needs no generator |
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

## Later passes

- **Pass 2, story 003:** the `customers` table (`name`, `nvarchar`), the customer repository, and
  the history read (GR-063).
- **Pass 3, story 004:** the scope filter in the data-access layer, and one shared not-found answer
  so a missing record and an out-of-scope record produce identical bodies (ADR 0003; GR-013,
  GR-014, GR-015).
- **Pass 4, story 002:** the credential, sign-in and the 401 and route checks, in ADR 0011's
  connecting commit (GR-010, GR-011, GR-012).
