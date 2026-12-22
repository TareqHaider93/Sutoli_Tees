---
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
phase: inception
status: stories-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Unit Brief: Access and Reference

## Purpose

Every person who works at Sutoli Tees gets a record carrying their role, their seniority and
their login, a customer record exists to hang a lead on, and the scope rule decides whose records
a caller may see at all. This unit delivers epic **E01** — the reference data and the boundary
every later unit builds on.

The unit exists because every downstream rule asks two questions about a person — *what may they
do at all?* and *are they senior?* — and because the scope rule protects the very number the
assignment rule ranks on: a salesperson who could read a colleague's lead list could see how many
open leads each colleague holds. Sign-in itself is **deferred by ADR 0011** — the setup is
committed, the wiring is not — so this unit delivers the scope boundary and the error contract
without a caller identity from a token claim.

**Owner**: Kashfia.

## Scope

### In Scope

- The `employees` table with `name`, `role`, `seniority` and `login`
- The `customers` table with `name`, and the customer's history alongside the customer
- The four roles `owner`, `sales manager`, `salesperson` and `operator` — no fifth exists
- The per-user and per-manager-team scope, applied in the data-access layer
- The 404 answer for a record outside scope, with a body indistinguishable from a record that
  does not exist
- The typed error contract `{"errors":[{field,code,message}]}`, used by every later unit
- The migration and the seed: the four roles, 5 salespeople of whom 2 are senior, 6 operators
- Bangla and English round-trip of employee and customer names

### Out of Scope

- **Sign-in wiring** — `UseAuthentication`, `UseAuthorization`, `[Authorize]` and the sign-in
  endpoint do not land now; ADR 0011 defers them to one connecting commit, and story 002 records
  the criteria the wiring must satisfy.
- **The lead** — quantity, sizes, colours, deadline, stage, lost reason and ownership history
  belong to unit 002-leads-and-lifecycle.
- **Shifts, roster, leave and attendance** — unit 003-shifts-roster-leave-attendance.
- **The assignment decision and the lock** — unit 004-lead-assignment.
- **The six authenticated surfaces and the browser tests** — unit 006-web-and-e2e.

## Assigned Requirements

| BR | Requirement | Priority |
|---|---|---|
| BR-1 | Customers, with their history | must |
| BR-5 | Employees with role, seniority and login | must |
| MR-3 | Each user sees only their own records; a manager only their team's. Another person's record answers 404, never 403. | must |
| MR-4 | Names, letters and searches work in Bangla as well as English, saving through printing. | must |

## Domain Concepts

### Key Entities

| Entity | Description | Attributes |
|---|---|---|
| `employees` | Every person who works here, with the role, seniority and login every later rule reads | `name`, `role`, `seniority`, `login` |
| `customers` | The company a lead is hung on; reference data, held once and read by many leads | `name` |

No eleventh table is added. `employees` and `customers` are two of the ten the brief's tech-spec
table names; the other eight are owned by units 002, 003, 004 and 005.

### Key Operations

| Operation | Description | Inputs | Outputs |
|---|---|---|---|
| Store an employee | Persist an employee carrying a role, a seniority and a login | `name`, `role`, `seniority`, `login` | the stored employee record |
| Read an employee | Return the role, seniority and login identifier exactly as stored | employee identifier, caller identity | the employee record |
| List employees | A paged list of employees | page parameters, caller identity | a page of employees |
| Store a customer | Persist a customer record and read it back | `name`, caller identity | the stored customer record |
| Read a customer with its history | Return the customer with every lead of that customer alongside it | customer identifier, caller identity | the customer and its history |
| Read a record by identifier | Answer a record inside the caller's scope; answer 404 for a record outside it, or one that does not exist | record identifier, caller identity | the record, or 404 |
| List a caller's records | Return only the caller's own records | caller identity, page and filter parameters | a page of the caller's records |

No endpoint is named by the brief for employees or customers; whether the design adds them is
`SRS OQ-35` / GR-066, so the operations above are named by behaviour and not by path.

## Story Summary

| | Count |
|---|---|
| Stories | 4 |
| Acceptance criteria | 21 |
| QA checkpoints | 21 |
| Criteria carrying a `Blocked:` marker | 6 |

### Stories

| Story ID | Title | Priority | Status |
|---|---|---|---|
| 001-employee-records-with-role-seniority-and-login | An owner keeps employee records with role, seniority and login | must | Draft |
| 002-every-role-signs-in-and-every-route-is-checked | Every role signs in and every route is checked on the server | must | Draft |
| 003-a-salesperson-reads-a-customers-history | A salesperson reads a customer's history before calling | must | Draft |
| 004-a-record-that-is-not-yours-answers-404 | A record that is not yours answers the same as one that does not exist | must | Draft |

## Dependencies

### Depends On

- — none. This unit is the first in the dependency order and needs no other unit.

### Depended By

- 002-leads-and-lifecycle — a lead names a customer and belongs to an owner
- 003-shifts-roster-leave-attendance — the roster, leave and attendance rows all hang on an employee
- 004-lead-assignment — eligibility and the seniority gate read the employee record
- 005-reports-and-targets — the report is per salesperson and the target sits on the employee record
- 006-web-and-e2e — every surface is authenticated and scoped

### External Dependencies

- **The connecting auth commit.** ADR 0011 keeps every route open until it lands; no code may read
  a caller identity from a token claim. Until then the caller identity is an explicit parameter.
- **The migration toolchain.** EF Core 10 migrations against SQL Server 2022 in Docker — ADR 0008.
- **Human rulings** the criteria carry as `Blocked:` — none is a developer's call.

## Technical Context

### Suggested Technology

- **.NET 10 minimal API** with nullable reference types and warnings as errors — ADR 0008
- **Entity Framework Core 10** against **SQL Server 2022 in Docker** — ADR 0008
- **ASP.NET Core Identity with JWT bearer** — packages, `Auth/`, `JwtOptions`, `JwtTokenService`,
  `Roles` and `TokenClaims` are committed; the wiring is not — ADR 0011
- **xUnit, FluentAssertions, NSubstitute**, and `WebApplicationFactory<Program>` for the API tests

### Integration Points

- The `employees` and `customers` tables, read by every later unit's queries
- The scope filter, applied in the data-access layer so a query cannot be written outside it
- The typed error contract, consumed by every later unit and by the Angular front end
- The `Auth/` folder and the identity tables in the migrations, which the connecting commit wires up

### Data Storage

- Two of the ten main tables: `employees` and `customers`
- **No column, key, index, nullability or constraint is decided by the sources.** The ERD draws
  table names and attribute names only, and states no type anywhere. GR-054 owns the column design.
- `employees.seniority`'s values are not enumerated — `SRS OQ-28` / GR-023
- Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002
- Logs carry no password, token or personal data — SRS-096

## Constraints

- **A record outside scope answers 404, never 403**, and the body must be indistinguishable from
  a record that does not exist — ADR 0003, MR-3, SRS-064.
- **Every route is open and answers without a token** until the connecting commit lands, and no
  code may read a caller identity from a token claim — ADR 0011, `AGENTS.md` §Known pitfalls.
- **The four roles are exactly `owner`, `sales manager`, `salesperson`, `operator`** — SRS-031 to
  SRS-034. A role outside them answers 422 naming the role field.
- **Validate every input on the server** and answer 422 naming the bad fields, or 401, 403, 404 or
  409. Never a crash or a stack trace — SRS-088, SRS-089, SRS-090, SRS-091.
- **Lists that can grow are paged and sortable or filterable** — SRS-092, SRS-093. The page size,
  its default and its maximum are unresolved — `SRS OQ-30` / GR-079.
- **Timestamps are stored in UTC and judged in `Asia/Dhaka`** — ADR 0002. The weekend is Friday and
  Saturday — ADR 0001; this unit does no working-day arithmetic.
- **Never invent a threshold, status code, role, enum or time value.** Where the paper is silent,
  the story carries a `Blocked:` marker and the gap register holds the question.
- **Every acceptance criterion and edge case has at least one test named after it**, and every test
  proves a business rule — SRS-100, `AGENTS.md` §Policy.

## Success Criteria

### Functional

- [ ] An employee record stores a role, a seniority and a login, and returns all three exactly as
      stored
- [ ] A role outside `owner`, `sales manager`, `salesperson` and `operator` is refused with 422
      naming the role field, and no record is stored
- [ ] A customer record is stored and read back, and its history shows every lead of that customer,
      not only the most recent one
- [ ] A record outside the caller's scope answers 404 with a body indistinguishable from a record
      that does not exist
- [ ] A salesperson's list contains only that salesperson's own records
- [ ] A name written in Bangla round-trips unchanged through saving, reading, searching and printing
- [ ] The migration and the seed produce the four roles, 5 salespeople of whom 2 are senior, and
      6 operators

### Non-Functional

- [ ] The API never answers with a crash or a stack trace
- [ ] Logs hold no password, token or personal data
- [ ] Lists that can grow are paged and sortable or filterable
- [ ] Every endpoint appears in the committed OpenAPI file, at most four folders deep
- [ ] Each function's complexity is 15 or less, and under 5% of the code is duplicated

### Quality

- [ ] One test per acceptance criterion and per edge case, named after it
- [ ] No test exists that would still pass with the business rule deleted
- [ ] The API tests call each endpoint once with good input and once with bad, checking the status
      code and the body
- [ ] The 401 path is added back in the commit that connects auth — ADR 0011
- [ ] The pre-commit hook and CI run lint and tests clean

## Bolt Suggestions

| Bolt | Type | Stories | Objective |
|---|---|---|---|
| 001-access-and-reference | feature | 001, 002, 003, 004 | Deliver the employee and customer reference data, the per-user and per-manager-team scope with the 404 rule, and the typed error contract every later unit uses — with sign-in wired only where ADR 0011 allows it. |

## Notes

- **Auth is the unit's biggest risk and it is deliberately deferred.** ADR 0011 defers the wiring
  so four developers can build in parallel; §Build item 7 stays unsatisfied until the connecting
  commit lands, and `SUBMISSION.md` is not written until it is.
- **Six acceptance criteria carry a `Blocked:` marker** — SRS OQ-30, SRS OQ-06 twice, SRS OQ-25,
  BRD OQ-37, BRD OQ-27 and SRS OQ-26. No agent resolves one; each waits for a human ruling.
- **Where the unit's scope cannot be drawn yet:** what defines a manager's team (BRD OQ-27 /
  GR-014), whether the owner sees every record (SRS OQ-26 / GR-013), and whether an out-of-scope
  record answers 404 or 403 (SRS OQ-23 / GR-015 — ADR 0003 decides 404 and the register still
  records the question).
