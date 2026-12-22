# ADR 0008 — Stack and database

**Status:** Decided

**Read when:** choosing the back end, the front end or the database; writing `SUBMISSION.md`; or deciding where the OpenAPI file, the migrations and the worker live.

**Decided on:** 2026-12-22, by a human ruling. This closes GR-001, GR-002 and GR-003.

## Context

The brief states no stack. `instructions.md` requires the team to pick one from a permitted list before any code, and
requires the database choice and its reason to be written in the SRS. Nothing in the project had made that pick: there
was no decision record, no `SUBMISSION.md` answer, and no code.

A sibling project on the same machine, `FleetManagement`, runs the same module rules on a stack the team already knows.
Its ADRs 0001–0004 record a .NET 10 minimal API on EF Core and SQL Server in Docker. The ruling here adopts what
aligns with this project and rejects what does not; the rejections are listed below and are not silent.

## Source

- `instructions.md` §Before you start, item 3: "Pick your stack from the permitted stack names in the SUBMISSION.md
  sample under Hand in."
- `instructions.md` §Hand in, item 2: the `stack` field — "One app at the repo root: one permitted stack name".
- `instructions.md` §Hand in, item 3: the permitted stack names table.
- `instructions.md` §Build, item 1: a back end exposes a REST API and commits its OpenAPI file.
- `instructions.md` §Build, item 3: "Use any database your stack supports well, and write why in the SRS."
- `instructions.md` §Hand in, item 3: "Back-end stacks must commit an OpenAPI document, for example
  `docs/api/openapi.yaml`."
- `instructions.md` §Plan before code, item 5: the architecture diagram must show "the back end and the front end".

## Permitted names

Only these names may be written in `SUBMISSION.md`. Every other accepted spelling is in `SUBMISSION-FORMAT.md`, which
is not present in this repository, so the full list of alternative spellings is unknown.

| Kind | Names |
|---|---|
| Back end | node (express, nestjs), dotnet (asp.net, c#), php (laravel, symfony), go, rust, python (django, flask, fastapi), java (spring-boot), kotlin |
| Web | react (nextjs), vue (nuxt), angular, static (html) |
| Mobile | react-native (expo), flutter, android, ios (swift) |
| QA automation | playwright, cypress |

Source: `instructions.md` §Hand in, item 3.

## Decision

**Back end: .NET 10 minimal API with Entity Framework Core. Database: SQL Server 2022 in Docker. Front end: Angular.
QA automation: Playwright.**

`dotnet`, `angular` and `playwright` are each a permitted name in the table above.

### Why this back end and database

- `dotnet` is a permitted stack name.
- The team's existing work is in .NET, so the conventions are proven rather than invented: a minimal API maps
  endpoints straight to resources, Swashbuckle generates the committed OpenAPI document from the same code that serves
  the requests, and model binding produces the typed `422` errors the module rules require.
- SQL Server is the database the stack supports best, and `date` is a first-class type, which the roster, the leave
  counting and the report month boundaries all depend on.
- The lock of [ADR 0010](0010-serializable-assignment-lock.md) is a SQL Server transaction isolation level, so the
  database choice and the lock mechanism are answered together rather than twice.
- Migrations and seed data are applied at container start, so `docker compose up` leaves a tryable system
  (§Build item 4, item 5).

**The reason the SRS is required to carry is written at `aidlc-docs/srs.md` §9, under SRS-078**, which is the clause
§Build item 3 is transcribed into. That satisfies §Build item 3 and closes SRS-078.

### Why Angular

- `angular` is a permitted web name.
- Six authenticated surfaces with paged, sortable, filterable lists and a notice area are exactly the shape Angular's
  typed forms and router handle without hand-rolled plumbing.
- One style and one framework for the whole front end keeps §Code and Git item 6 — "one style, readable on a phone,
  usable with the keyboard" — achievable by one developer.

### Why Playwright

- `playwright` is a permitted QA-automation name.
- §Test item 4 requires UI tests that "run the main flows in a real browser" in their own folder, with a config that
  starts the app they test. Playwright's config does that directly.

## What was rejected, and why

| Rejected | Why |
|---|---|
| Node, PHP, Go, Rust, Python, Java, Kotlin back ends | Each is permitted and each would work. None is the team's existing stack, so each would discard the proven conventions and the tooling this record adopts. |
| React, Vue, static front ends | Each is permitted. Angular was ruled on; a second framework would be a second style. |
| MongoDB, PostgreSQL, SQLite | The domain is genuinely relational — a lead references a customer and an owner, a roster entry references an employee and a shift — and the brief's key check needs a database that enforces "one owner per open lead" under concurrency. SQLite's file-level write serialisation would make the concurrency test pass for the wrong reason. |
| **FleetManagement's absence of a front end** | This project needs one. §Plan before code item 5 requires the architecture diagram to show the front end, §Build item 5 requires compose to start it, and §Test item 4 requires browser tests. |
| **FleetManagement's tenant scoping** | `FleetManagement` scopes every row by `ClientCompanyId`. This project has no tenants; scope is per-user and per-manager-team, which [ADR 0003](0003-ownership-scope-and-404.md) already decided. |
| **FleetManagement's reason for JWT** | `FleetManagement` chose bearer tokens because a mobile API must hold a token. This project has no mobile API. Bearer tokens are still ruled on — see [ADR 0011](0011-auth-deferred.md) — but the reason is this project's own, not a borrowed one. |
| **FleetManagement's idempotency key** | Not a requirement of this brief. |

## What the choice unblocks

| Item | Now |
|---|---|
| The `parts` line of `SUBMISSION.md` | `- { path: src/api, stack: dotnet }`, `- { path: src/web, stack: angular }`, `- { path: e2e, stack: playwright }` |
| The OpenAPI file | `docs/api/openapi.yaml`, generated by Swashbuckle from the running application and written by `dotnet run -- openapi`; three folders deep, inside the four-folder limit (§Build item 1) |
| The database and its reason in the SRS | Written; SRS-078 is satisfied |
| The migration tool and the seed loader | EF Core migrations, applied and seeded at container start (§Build item 4) |
| The Dockerfile, compose file and worker | One `Dockerfile` with four stages; compose starts the back end, the front end, the database and the worker (§Build item 5) |
| The test runner and coverage command | xUnit with the XPlat collector; API 80% and web 65% are the targets (§Test item 8) |
| The UI test folder | `e2e/`, its own part in `SUBMISSION.md` (§Test item 4) |
| The linter | `dotnet format --verify-no-changes` plus `TreatWarningsAsErrors`; complexity 15 and under 5% duplication are measured by SonarQube (§Code and Git item 3) |
| The `.env.example` settings list | Written |
| The password hashing algorithm | ASP.NET Core Identity's; see [ADR 0011](0011-auth-deferred.md) for why it is not yet connected |

## Consequences

- Every stack-dependent clause in the SRS that was written as a rule, not an implementation, survives unchanged.
- The lock mechanism of ADR 0010 is a SQL Server isolation level. **A test that proves the lock must run against SQL
  Server, not SQLite** — SQLite serialises writes at the file level, so the concurrency test would pass even with no
  lock at all.
- The front end is a separate part with its own folder, so it has its own lint and its own coverage report (§Test
  item 8 asks for a report per part).
- The team must be able to explain every line it commits (§Code and Git item 1). Adopting a familiar stack is a reason
  to move fast, not a licence to paste code from `FleetManagement` — §Code and Git item 5 forbids copying another
  team's repo or documents.

## Left open

- **GR-005** — whether a mobile surface is in scope at all. The brief names none, so no mobile part is declared. Still
  open.
- **GR-006, GR-007** — the deployment target, host and topology. The stack is chosen; where it runs is not.
- **GR-008, GR-009** — whether the per-minute worker is its own container or a process inside the back end, and the
  scheduling mechanism. ADR 0010 records the intended shape; the mechanism is still a ruling.
- **GR-010, GR-011** — the authentication mechanism's details and the login identifier. See ADR 0011.
