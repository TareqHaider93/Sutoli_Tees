# Tech Stack

## Overview

A .NET 10 minimal API on EF Core and SQL Server, an Angular front end served by nginx from the
same origin, and Playwright browser tests. Every choice below is a human ruling recorded in an
ADR — none is a default, and none was picked by an agent.

## Languages

C# on .NET 10 with nullable reference types enabled and warnings treated as errors; TypeScript
on Angular 22.3.4 with `strict` and `strictTemplates`.

**Rationale.** `dotnet` and `angular` are both permitted stack names in `instructions.md`
§Hand in item 3. `TreatWarningsAsErrors` makes the compiler the first reviewer, which is what
§Code and Git item 4 demands — a warning is never hidden by switching a rule off.
See [ADR 0008](../../../docs/adr/0008-stack-and-database.md).

## Framework

ASP.NET Core minimal API.

**Rationale.** A minimal API maps endpoints straight to resources with the fewest layers, and
Swashbuckle generates the committed OpenAPI document from the same code that serves the
requests, so the contract cannot drift. Model binding produces the typed `422` that §Build item
8 requires — naming the bad fields — without a hand-written validation layer.

## Authentication

ASP.NET Core Identity with JWT bearer tokens — **set up but not connected**.

**Rationale.** The human ruled the scheme and deferred the wiring, so all four developers can
build every endpoint without waiting on GR-010, GR-011 or GR-012. The packages, `Auth/`,
`JwtOptions`, `JwtTokenService`, `Roles`, `TokenClaims` and the `.env.example` keys are
committed. `UseAuthentication`, `UseAuthorization`, `[Authorize]` and the sign-in endpoint are
**not**. Every route is open and answers without a token, and no code may read a caller identity
from a token claim until the connecting commit lands.
See [ADR 0011](../../../docs/adr/0011-auth-deferred.md).

**The scheme is JWT bearer for this project's own reason.** The sibling project chose bearer
tokens because a mobile API must hold a token. This project has no mobile API; the scheme was
ruled, and the reason is not borrowed.

## Database

SQL Server 2022 in Docker, reached through Entity Framework Core 10.

**Rationale.** It is the database this stack supports best — EF Core's first-party provider.
`date` is a first-class type, which the roster, the leave counting and the report month
boundaries all depend on. And the assignment lock is a SQL Server isolation level, so the
database and the lock are answered together. The full reason `instructions.md` §Build item 3
demands is written under **SRS-078** in `aidlc-docs/srs.md` §9.
See [ADR 0008](../../../docs/adr/0008-stack-and-database.md).

## Front end

Angular 22.3.4, built to static files and served by nginx.

**Rationale.** Six authenticated surfaces with paged, sortable, filterable lists and a notice
area are the shape Angular's typed forms and router handle without hand-rolled plumbing. One
framework for the whole front end keeps §Code and Git item 6 — one style, readable on a phone,
usable with the keyboard — achievable by one developer.

**Single origin.** nginx serves the SPA and proxies the API's own paths to the back end, so
there is no CORS and no token handling in JavaScript. That is also why every screen route lives
under `/app`: the API owns `/leads`, `/leave-requests`, `/attendance`, `/roster`,
`/roster-entries`, `/targets`, `/reports`, `/health` and `/swagger` with no version prefix, and a
screen route must never collide with one.

## Testing

| Layer | Tool | Where |
|---|---|---|
| Unit | xUnit 2.9.2, FluentAssertions 6.12.1, NSubstitute 5.3.0 | `src/tests/SutoliTees.Tests` |
| API | the same, plus `WebApplicationFactory<Program>` | `src/tests/SutoliTees.Api.Tests` |
| Front end | Karma + Jasmine, headless Chromium | `src/web` |
| Browser | Playwright | `e2e` |
| Coverage | coverlet.collector 6.0.2 (Cobertura **and** OpenCover) | written to `./coverage` |

**Rationale.** xUnit and Playwright are the tools the stack supports without ceremony, and
`playwright` is a permitted QA-automation name. Two API fixtures exist because SQLite serialises
writes — see `memory-bank/standards/coding-standards.md` §The SQLite trap.

## Analysis

SonarQube Community, in a container, behind a compose profile.

**Rationale.** §Code and Git item 3 sets two measurable gates — each function's complexity 15 or
less, under 5% duplication — and §Deploy item 1 requires a CI pipeline that runs the linter and
the tests on every push. SonarQube measures the first pair; the pre-commit hook and CI enforce
the second. SonarQube is **not** part of `docker compose up`: §Build item 5's one command must
start the product, not a 2 GB analysis server. `make sonar` starts it on demand.

## What this stack is not

- **No tenant scoping.** The sibling project scopes every row by `ClientCompanyId` because it has
  client companies. This project has none; scope is per-user and per-manager-team, which
  [ADR 0003](../../../docs/adr/0003-ownership-scope-and-404.md) already decided.
- **No idempotency key and unique index.** Not a requirement of this brief.
- **No mailer.** No email is in scope; every notice is in-app.
- **No background-job framework.** The sibling project has no background job at all — a search
  of its `src/api` for `BackgroundService`, `IHostedService`, `PeriodicTimer`, `Hangfire` or
  `Quartz` returns only a `Task.Delay` test seam. Requirement 11's per-minute job is new work
  here: an in-process `BackgroundService` on a `PeriodicTimer`, one API instance in compose.
  **GR-009 and GR-008 are still open** — that shape is intended, not ruled.
