# Coding Standards

## Overview

Plain C# with the compiler as the first reviewer. Nullable reference types on, warnings treated
as errors, short single-purpose functions, and comments that explain *why* rather than *what*.
The rules that matter most are the ones the module grades: no linter rule switched off to hide a
warning, no dead code, a test named after every acceptance criterion, and an error contract a
screen can display verbatim.

Two rules below are **the ones a developer is most likely to break by trying to be thorough** —
the test rule and the comment rule. Read them before writing the first test.

## Code Formatting

**Tool**: `dotnet format` (the .NET SDK's own formatter)

**Key Settings**:
- Indentation: 4 spaces
- Line length: 120 characters
- File-scoped namespaces
- `var` where the type is obvious from the right-hand side

**Enforcement**: the compiler, with `TreatWarningsAsErrors=true`. Formatting is not the point;
the point is that the build is clean with zero warnings.

## Linting

**Tool**: the C# compiler plus `TreatWarningsAsErrors`; ESLint for `src/web`; `tsc --noEmit` for
`e2e`

**Base Config**: `.NET 10` SDK defaults, with nullable reference types enabled; Angular 22.3.4 with
`strict` and `strictTemplates`

**Strictness**: strict

**Key Rules**:
- Warnings are errors — a build with a warning does not pass
- A NuGet security advisory (NU1902/NU1903) is a build error, which is how "no known high or
  critical security holes" is enforced rather than asserted
- No linter rule is ever switched off to hide a warning — the code is fixed instead
- `dotnet format --verify-no-changes` must report no changes
- `npm --prefix src/web run lint` must report no errors

**Where it runs**: `.githooks/pre-commit`, activated by `make hooks` (which `make install` calls),
and `.github/workflows/ci.yml` on every push. There is no `--no-verify` escape hatch —
`instructions.md` §Code and Git item 4 forbids switching a rule off to hide a warning.

**Before the linters, the scope guard runs.** `scripts/guard-scope.mjs` is step 0 of the hook, the
`make guard` target, and the `scope` job that gates `api` and `web` in CI. It refuses a staged line
that drifts from `project-2-sutoli-tees.md`, `instructions.md` or a human ruling: an eleventh table,
an eleventh endpoint, a fifth role, a sixth lead stage, wall-clock `now`, connected sign-in, a
disabled linter rule, or a gap row closed without a ruling and a date. It has no skip flag.

`node scripts/guard-scope.mjs --selftest` proves each rule still fires, and runs first in CI — a rule
that has quietly stopped working is worse than no rule. The rules, their sources and the procedure
for when the guard is wrong are in `docs/guard-rails.md`.

## Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| Types, classes, records | PascalCase | `Lead`, `RosterEntry`, `LeadOwnerHistory` |
| Methods, properties, parameters | PascalCase | `IsEligibleFor`, `Quantity` |
| Local variables, parameters | camelCase | `dhakaToday`, `openLeadCount` |
| Constants | PascalCase | `SeniorityThresholdPieces` |
| Interfaces | `I` prefix | `IClock`, `IAssignmentService` |
| Async methods | `Async` suffix | `AssignAsync`, `ListAsync` |
| EF Core entity collections | plural | `Leads`, `RosterEntries` |
| Angular components | `app-` prefix, kebab-case | `app-lead-list` |

**File Naming**:
- One type per file, named after the type: `RosterEntry.cs`
- Test classes named after the case they prove: `FewestOpenLeadsWinsTests`

## File Organization

**Pattern**: domain-driven, one folder per domain area

**Structure**:
```text
src/api/SutoliTees/
  Program.cs          ← composition root
  Auth/               ← JWT options, token service, roles, claims — SET UP, NOT CONNECTED
  Common/             ← the clock, the error contract, paging, the working-day calendar
  Contracts/          ← request and response DTOs
  Data/               ← DbContext, EF configurations, migrations, seed
  Domain/             ← entities, value objects, policies
  Endpoints/          ← minimal API endpoint groups, one per resource
src/tests/
  SutoliTees.Tests/     ← business rules, no database, no network
  SutoliTees.Api.Tests/ ← each endpoint once with good input, once with bad
src/web/                ← Angular 22.3.4, six surfaces
e2e/                    ← Playwright, its own config that starts the app it tests
```

**Conventions**:
- **Tests**: their own projects under `src/tests/`, never inside the API project
- **Contracts**: DTOs live in `Contracts/`, never in `Domain/`
- **Index files**: none — no barrel exports in a C# project
- **Endpoints**: map routes only. No business logic, no direct database access

## Testing — minimal, and business rules only

**Framework**: xUnit 2.9.2 with FluentAssertions 6.12.1 and NSubstitute 5.3.0; Karma + Jasmine for
`src/web`; Playwright 1.66.1 for `e2e`

**Coverage Target**: API 80%, web 65% — targets from `aidlc-docs/qa-checkpoints.md` §6, **not
measurements**, and not a licence to write a test that proves nothing.

### The rule

**A test exists to prove a business rule.** A business rule is something the brief,
`instructions.md`, an ADR or an acceptance criterion states. Nothing else is a test subject.

### Write a test when

- An acceptance criterion names a behaviour — one test per criterion, named after it
- An edge case the criteria depend on would fail silently — the 21:30 Thursday deadline, the
  checked-out-but-shift-still-running salesperson, a lead of exactly 100 pieces
- A rule the brief calls out by name — "only approved leave makes a person absent"
- A past bug would have survived — every bug fixed gets the test that would have caught it

### Do not write a test when

- It proves the framework, not the domain. EF Core persists an entity; Angular renders a
  binding; `int.Parse` parses. None of that is this project's rule.
- It asserts a property getter, a constructor, a record's `Equals`, a DTO mapping or a
  `ToString`. These are language guarantees.
- It exists to move a coverage number. A getter covered is not a rule proven.
- It would still pass if the business rule were deleted. **That is the test to delete.** If the
  assertion cannot fail when the rule is removed, it is not testing the rule.
- It duplicates a test one layer down. The API test asserts the status code and the body; the
  unit test asserts the rule. A third test asserting the same thing through a different route is
  a copy, not a proof.

### Conventions

- **Test naming**: named after the case it proves, in the snake case the QA checkpoints use —
  `a_lead_of_100_pieces_goes_only_to_a_senior_salesperson`,
  `a_checked_out_salesperson_is_away_mid_shift`. The name is the trace from the acceptance
  criterion to the test that proves it
- **Test structure**: Arrange, Act, Assert — with the acceptance criterion id in a comment above
  the test (`// AC16.1`). That id is the only comment a test needs
- **Mock strategy**: minimal, and only at a boundary. The clock is injected, so a Dhaka-time
  boundary is tested at a fixed instant rather than by mocking the system time
- **The count**: one test per acceptance criterion, plus one per edge case the criteria depend
  on. Stories 001–024 carry 141 criteria. A test suite far larger than the rule count is a
  signal that tests are being written for the wrong reason

### The SQLite trap — read before writing an API test

**SQLite serialises writes at the file level, so a concurrency test on SQLite passes with no lock
at all.** Story 019 — two leads at the same moment never break the fewest-open rule — and the
per-minute job's tests **must** run against real SQL Server, through `SqlServerApiFactory`, which
is skipped unless `ConnectionStrings__Sutoli` is set. `SqliteApiFactory` serves the fast majority:
CRUD, validation, the 422 and 404 contracts. `make test-api` runs both inside compose.

The lock test must also **fail** when the isolation level is dropped to the default. A test that
passes under both readings proves nothing — see [ADR 0010](../../../docs/adr/0010-serializable-assignment-lock.md).

## Comments — only the necessary ones

**A comment exists to say *why*.** It carries a constraint, a source, or a reason the code cannot
show. Everything else is deleted.

### Write a comment when

- The reason is not in the code — a rule from the brief, an ADR's constraint, a SQL Server
  behaviour, a deliberate order of two statements
- A reader would otherwise "fix" something that is correct — `// insert-then-catch: check-then-insert has a race window`
- A value traces to a source the code cannot name — `// 2 working hours, brief requirement 11`
- A `GR-nnn` blocks the line — `// GR-027: wall-clock or UTC instants, unresolved`

### Do not write a comment when

- It restates the code. `// increment the counter` above `count++` is noise, not help
- It narrates a change or a decision that belongs in the commit message — `// changed to fix bug`
- It is a banner, a divider, a TODO with no `GR-nnn`, a commented-out block, or a debug line
- The code needs it to be understood. **Then rewrite the code** — name the thing, extract the
  function, replace the flag with a named policy

### The test for a comment

Delete it. If the code still reads correctly and no constraint was lost, it should not have been
written. If a constraint was lost, keep the comment and say the constraint, not the mechanism.

`AGENTS.md` carries the same two rules at project level: *"Write the fewest tests that prove the
business rules"* and *"Write only the comments that are necessary."*

## Error Handling

**Pattern**: errors are values, not exceptions that escape. Validation failures become the
structured error shape; no exception reaches the client as a stack trace

**Custom Errors**: yes — a typed error contract, one shape for the whole API, so a screen can
display it as it arrives

**API Errors**:

| Situation | Status | Body |
|---|---|---|
| A missing or invalid field | 422 | the bad field named, with a code and a message |
| No or bad token | 401 | the same error shape |
| A record of another user, or outside the manager's team | **404** | never 403 — the response must not reveal that the record exists |
| A conflicting write | 409 | the same error shape — including a deadlock victim, which may be retried |

The contract:

```json
{
  "errors": [
    { "field": "quantity", "code": "required", "message": "Quantity is required." }
  ]
}
```

Model binding produces the `422` that names the bad fields, so no hand-written validation layer
exists to drift from the contract.

## Logging

**Tool**: the built-in `Microsoft.Extensions.Logging`, structured

**Format**: structured, with the request id so a screen error can be traced to a server log

**Levels**:

| Level | Usage |
|---|---|
| `error` | Something failed and needs attention — a deadlock, an unhandled fault |
| `warn` | Something unexpected but handled — a validation failure, a lead left waiting |
| `info` | A business event — a lead assigned, a leave request approved, a lead moved on |
| `debug` | Technical detail, development only |

**Rules**:
- **Always log**: the request id, the method, the path, the status and the duration; business
  events a manager would ask about
- **Never log**: passwords, tokens, or personal data — an employee's name, a phone number and a
  customer's contact details are personal data and stay out of the logs

## Conventions that differ from the defaults

These come from the module rules and the brief, and they override a stock .NET habit:

- **The clock is injected.** Nothing calls `DateTime.UtcNow` directly. One abstraction owns UTC
  storage and the Dhaka conversion, so the 21:30 Thursday case is provable at a fixed instant
- **Timestamps are stored in UTC** and converted to `Asia/Dhaka` only for judging and display
- **The weekend is Friday and Saturday**, not Saturday and Sunday. Counting leave days or
  deadline hours uses the working-day calendar, never a date library's default
- **Scope lives in the data-access layer**, never in an endpoint, so a query that forgot its
  scope cannot be written outside it
- **A record outside scope answers 404, never 403.** The response must not reveal that it exists
- **The assignment lock is a `SERIALIZABLE` transaction** covering the whole decision — read
  eligibility, count, rank, write the owner, write the history — and nothing else. The notice is
  written after the commit, so a failed notice never rolls back an assignment
- **The notice is written after the commit.** A lead with an owner and no notice is
  recoverable; a notice with no lead is not
- **Only approved leave makes a person absent.** Pending, refused and cancelled never do
- **A checked-out salesperson counts as away**, even while their shift is still running
- **Comments explain *why*.** A comment that says what the code does means the code is wrong
- **No dead code, no debug lines, no commented-out blocks** in committed code

## Source

`instructions.md` §Build, §Test, §Code and Git, and §Every HR and CRM project;
`aidlc-docs/qa-checkpoints.md` for the names the tests must carry; `docs/adr/0010` for the lock;
`AGENTS.md` for the two project-level rules on tests and comments.
