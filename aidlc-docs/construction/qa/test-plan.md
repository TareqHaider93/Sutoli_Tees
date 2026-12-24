# Test plan — Sutoli Tees

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Written:** 2026-12-24
**Written from:** `project-2-sutoli-tees.md`, `instructions.md` §Test and §Code and Git, `aidlc-docs/qa-checkpoints.md`,
`aidlc-docs/stories/001…024`, `docs/adr/0001…0026`, `docs/getting-started.md`, `docs/run-full-flow.md`,
`docs/work-distribution.md`, and the source under `src/api`, `src/tests`, `src/web` and `e2e`.
**Document status:** written before any execution. Nothing in this repository has been built, run, linted or tested,
so this plan states what must be run; it does not report a result.

---

## 1. Scope

### 1.1 In scope

| Area | What is tested | Authority |
|---|---|---|
| The twelve requirements | Requirements 1 to 12 of the brief, through the 24 stories | `project-2-sutoli-tees.md` |
| The 141 acceptance criteria | One checkpoint each, QA-01 to QA-141 | `aidlc-docs/qa-checkpoints.md` §2 |
| The ten business endpoints | `POST /leads`, `GET /leads`, `PATCH /leads/{id}/stage`, `POST /leave-requests`, `POST /leave-requests/{id}/approve`, `POST /attendance/check-in`, `POST /attendance/check-out`, `GET /roster`, `POST /roster-entries`, `GET /targets/me`, `GET /reports/leads` | ADR 0013, ADR 0021 GR-066, ADR 0025 |
| The four routes the brief does not name | `GET /health`, `POST /auth/login` and `POST /auth/logout` are anonymous infrastructure; `GET /auth/me` carries the `all_roles` policy and answers the caller's own identity | ADR 0021 GR-066, ADR 0023 GR-089, ADR 0026 |
| The per-minute job | The three idempotent duties: move a due lead, close a missed check-out at shift end, notice a missed follow-up once per lead-date pair | ADR 0006, ADR 0016 GR-033, ADR 0020 GR-067, ADR 0022 GR-008/GR-009 |
| The assignment engine | Eligibility, the 100-piece seniority gate, fewest open leads, the tie-break, the waiting lead, the release at check-in, the reassignment | ADR 0005, ADR 0017, ADR 0010 |
| The four roles | owner, sales manager, salesperson, operator — each against every route | ADR 0013, ADR 0012, ADR 0018 |
| The five stages | new, contacted, quotation, won, lost, and the legal transitions between them | ADR 0021 GR-087 |
| The six front-end surfaces | Sign in, lead list, lead detail, lead editor, roster, check-in and check-out, monthly target | `src/web/src/app/features/` |
| The two browser projects | `chromium` and `phone` (Pixel 7) | `e2e/playwright.config.ts` |

### 1.2 Out of scope

| Not tested | Why |
|---|---|
| Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting, commissions | The brief's "Not in this project" list |
| A mobile application | ADR 0022 GR-005: no mobile surface is built |
| A separate customer screen | ADR 0021 GR-065: a customer's history is read from the lead screens |
| A notification read path | ADR 0021 GR-066 and ADR 0025: no notification route exists; the table is written and the read path is a waiting item |
| Confirmed orders | ADR 0024 GR-059: the concept does not exist; the target counts won leads |
| Revoking a token server-side on sign-out | ADR 0026: `POST /auth/logout` clears the cookie, and the stateless JWT stays valid until its 60 minutes run out |
| An owner override | ADR 0018 GR-019: no override endpoint and no override rule exist |
| Refusing or cancelling leave through the API | ADR 0018 GR-018: four states are stored and only `approve` has a route |
| Attendance correction after the fact | ADR 0018 GR-034: no endpoint exists and none is added |

### 1.3 Paths the ruled surface does not have

These are inside the scope of the criteria but have no server path to call, because ADR 0021 GR-066 closes the route
list to the ten endpoints plus `GET /health`; ADR 0026 adds `POST /auth/logout` and `GET /auth/me` and no other route.
Each is recorded as a finding, not as a pass.

| Criterion | What it needs | What exists |
|---|---|---|
| AC1.1, AC1.2, AC1.3, AC1.4, AC1.5 | An employee endpoint | No employee route. The committed tests prove the rule through `EmployeeRepository` and `Employee.Create` |
| AC3.1, AC3.3, AC9.3, AC9.4 | A customer endpoint | No customer route. The committed tests prove the rule through `CustomerRepository` |
| AC10.6 | A leave-request read | `GET /leave-requests` is named by guard rule 2's `ALLOWED_ROUTES` but no route is mapped; the committed test proves the 404 on the approve route instead |
| AC12.6 | An attendance read | No attendance read route exists; only check-in and check-out |
| AC24.4 | A way to ask for a colleague's target | `GET /targets/me` takes no employee parameter and answers only the caller's own record |

---

## 2. Approach

### 2.1 The four test types

`instructions.md` §Test fixes four types. The type is an obligation, not a preference.

| Type | What it must do | Where it lives | Count of checkpoints |
|---|---|---|---|
| unit | Cover each business rule in the code, away from the database and the network (§Test item 2) | `src/tests/SutoliTees.Tests` | 54 |
| API | Call each endpoint once with good input and once with bad, and check the status code and the body (§Test item 3) | `src/tests/SutoliTees.Api.Tests` | 76 |
| UI | Run the main flows in a real browser, in their own folder, with a config that starts the app they tests (§Test item 4) | `e2e/` | 5 |
| manual | A check a person performs and records (§Test items 9 and 10) | `aidlc-docs/construction/qa/` | 6 |

The six manual checkpoints are QA-08 (a password is never stored in plain text), QA-46 (a Bangla name prints
unchanged), QA-105 (the open-lead read and the owner write happen inside one lock), QA-117 (the job runs every
minute), QA-122 (the job takes the assignment lock) and QA-124 (the scheduler is the one the team chose).

### 2.2 The regression suite

`instructions.md` §Test item 6: the QA checkpoints become the regression suite, and one command runs every test
before each push. Every checkpoint in `aidlc-docs/qa-checkpoints.md` §2 must end up as a test named after the
checkpoint, and every bug fixed gets a test that would have caught it. A checkpoint with no test is an unfinished
checkpoint.

### 2.3 The lock needs SQL Server

ADR 0010: the assignment decision runs inside one `SERIALIZABLE` transaction, and a test that proves the lock must
run against SQL Server and must fail when the isolation level is dropped. SQLite serialises writes at the file
level, so a concurrency test on SQLite passes whether or not the isolation level is raised.
`SqlServerApiFactory.IsAvailable` reads `ConnectionStrings__Sutoli` and the fixture is **skipped**, not failed, when
it is unset, so a green run with skips is not evidence. The output must be read for `Skipped` before the lock is
claimed (`docs/getting-started.md` §5.2; `docs/work-distribution.md` §7).

### 2.4 Money, time and language

| Rule | Value | Authority |
|---|---|---|
| Money type | `decimal(18,2)`, banker's rounding (`MidpointRounding.ToEven`) | ADR 0019 GR-057 |
| Money sign | the `৳` symbol, e.g. `৳5,00,000.00` | ADR 0019 GR-058 |
| Judging zone | Asia/Dhaka (UTC+6) | ADR 0002, ADR 0016 GR-027 |
| Storage | every time column is a UTC instant, shifts included | ADR 0002, ADR 0016 GR-027 |
| Shifts | 10:00–16:00 and 16:00–22:00 Dhaka, stored as 04:00–10:00 and 10:00–16:00 UTC | ADR 0016 GR-027 |
| Working days | Sunday to Thursday; Friday and Saturday are the weekend | ADR 0001 |
| Roster week | Monday 00:00 to Sunday 23:59 Dhaka; `week` must name the Monday | ADR 0016 GR-028, GR-030 |
| Month | `month` is `yyyy-MM`, defaulting to now in Dhaka | ADR 0016 GR-030 |
| Language | every free-text field accepts Bangla and English; the interface is English only | ADR 0021 GR-068, GR-069, GR-070 |
| Error shape | `{"errors":[{"field","code","message"}]}` | `src/api/SutoliTees/Common/ApiError.cs` |

### 2.5 The status codes every case asserts

| Situation | Code | Authority |
|---|---|---|
| No credential, or an invalid one | 401 | ADR 0018 |
| The role may not call the route at all | 403 | ADR 0013, ADR 0018 |
| The role may call the route and the record is outside the caller's scope — or does not exist | 404, with the two bodies identical | ADR 0003, ADR 0018 GR-015 |
| A submission duplicates something already stored | 409 | ADR 0018 GR-052 |
| The input is bad | 422, naming the fields | ADR 0018, `instructions.md` §Build item 8 |
| A SQL Server deadlock (error 1205) on the assignment path | 409, nothing written | ADR 0010 |
| A sign-out, whether or not anyone was signed in | 204, no body; the cookie is deleted with the flags it was set with | ADR 0026 |

The order of checks on a business route is caller identity, then the role check, then the lookup, then the input
(`src/api/SutoliTees/Endpoints/LeadEndpoints.cs`), so a bad input value cannot reveal whether a record exists.

---

## 3. What is automated and what is manual

### 3.1 Automated, as committed

| Layer | Location | Committed files | Runner |
|---|---|---|---|
| Unit | `src/tests/SutoliTees.Tests` | 17 test files | xUnit |
| API | `src/tests/SutoliTees.Api.Tests` | 26 test classes in 33 files, including the two fixtures; `SigningOutAndReadingTheCallerTests` is on disk and not yet committed | xUnit |
| Front end | `src/web/src/app` | 14 `*.spec.ts` files | Karma + Jasmine |
| Browser | `e2e/tests` | 5 specs: `smoke`, `sign-in`, `lead-list`, `lead-detail`, `lead-editor` | Playwright 1.66.1 |

The two API fixtures are `SqliteApiFactory` (the fast majority: CRUD, validation, the 422 and 404 contracts) and
`SqlServerApiFactory` (the only fixture allowed to prove the lock). Both are committed.

### 3.2 Manual, and why

| Manual work | Why a machine cannot do it |
|---|---|
| QA-08 — a password is never stored in plain text | The rule is about what the store holds; a person reads the stored value. The hashing algorithm's name is still open (GR-010, partially answered) |
| QA-46 — a Bangla name prints unchanged | ADR 0021 GR-068: printing is the browser's print of a page; no server document is generated |
| QA-105 — the read of the counts and the write of the owner are inside one lock | ADR 0010 requires the transaction to be examined as one unit of work and requires the test to fail when the isolation level is dropped |
| QA-117 — the job runs every minute | The period is observed over time on a running stack |
| QA-122 — the job takes the assignment lock | The same examination as QA-105, on the job's path |
| QA-124 — the scheduling mechanism is the one the team chose | ADR 0022 GR-009 rules a `PeriodicTimer` with a one-minute period; a person confirms the mechanism |
| The roster flow | Walked by `e2e/demo/walkthrough.spec.ts` under `E2E_DEMO=1`; no spec in `e2e/tests/` asserts it on its own |
| The check-in and check-out flow | The same walkthrough covers the check-in, the check-out and the 422 for a person on the other shift; no spec in `e2e/tests/` |
| The monthly target flow | The same walkthrough reads a salesperson's own target and won revenue; no spec in `e2e/tests/` |
| The Bangla flow end to end | The same walkthrough creates a Bangla-named lead, moves it to won and finds it by part of its name; no spec in `e2e/tests/` |
| The role-based access walk | Every cell of ADR 0013's matrix against every route, recorded by hand in `exploratory-and-role-based-access.md` |
| The owner's acceptance scenarios | `instructions.md` §Test item 10; recorded in `uat.md` |

### 3.3 Gaps in the automated inventory

Found while writing this plan; each is evidenced in the tree.

| Gap | Evidence |
|---|---|
| No test class uses `SqlServerApiFactory`, so story 019's lock has no test at all | No `IClassFixture` or constructor parameter names the fixture in `src/tests/SutoliTees.Api.Tests` |
| 18 of the 141 criteria are named by no test file | No `ACn.m` reference in `src/tests`, `e2e` or `src/web/src` for AC3.3, AC8.5, AC9.5, AC12.6, AC17.7, AC19.1, AC19.2, AC19.3, AC19.4, AC19.5, AC19.6, AC20.7, AC21.1, AC21.6, AC21.8, AC22.4, AC24.4, AC24.5 |
| Nine API-typed checkpoints have no endpoint to call | QA-01, QA-02, QA-03, QA-04, QA-05, QA-13, QA-15, QA-44, QA-45 — ADR 0021 GR-066 closes the route list |
| The e2e test named for QA-05 pages `GET /leads`, not employees | `e2e/tests/lead-list.spec.ts` |
| The committed OpenAPI document does not describe the two routes ADR 0026 added | `docs/api/openapi.yaml` carries 12 paths and 13 operations; `AuthEndpoints.cs` maps `POST /auth/logout` and `GET /auth/me`, so the code maps 15 routes |

---

## 4. Environments

| Environment | What it is | Notes |
|---|---|---|
| Local stack | `docker compose up -d --wait` — exactly three services: `db`, `api`, `web` | Ports come from `.env`: `Sutoli_Api_Port=8080`, `Sutoli_Web_Port=4200`, `Sutoli_Db_Host_Port=1433` |
| Front end | `http://localhost:4200`, served by nginx on the same origin as the API | ADR 0022 GR-006; ADR 0023: no CORS, no token in JavaScript |
| API | `http://localhost:8080/health` and `http://localhost:8080/swagger` | `instructions.md` §Build item 2 requires the document served, not only committed |
| Database | SQL Server 2022 in the `db` service | ADR 0008 |
| Seed | Applied at start when `Seed__Enabled` is true; migrations applied unless the environment is `Testing` | `Program.cs` |
| Test profile | Compose `test` profile: `test`, `web-test`, `e2e` | `make test`, `make test-api`, `make lint`, `make openapi` |
| Browser projects | `chromium` (Desktop Chrome) and `phone` (Pixel 7) | Retries are 0 locally and 1 on CI |
| Sonar profile | `sonarqube`, started on demand | Not part of "one command starts the app" |

The seed is time-dependent: it seeds today's roster, leave and attendance in Dhaka, and it seeds check-ins only when
a shift is running at seed time. A stack seeded outside working hours has nobody eligible, so a new lead waits and a
check-in is refused (`docs/run-full-flow.md` §7). `node scripts/stack.mjs reset` rebuilds the seed's "today".

Seeded accounts are listed in `docs/run-full-flow.md` §3; one password is shared by all of them
(`src/api/SutoliTees/Data/Seed/Seeder.cs`).

---

## 5. Entry criteria

Testing may begin only when every line below is true. A line that is false is a blocker, not a waiver.

1. `docs/api/openapi.yaml` exists, is committed and matches the routes. It exists and is tracked, and it carries 12
   paths and 13 operations. **It does not match the code**: `AuthEndpoints.cs` maps `POST /auth/logout` and
   `GET /auth/me` (ADR 0026) and the document describes neither, so the code maps 15 routes and the document 13
   operations. The drift test `the_committed_document_matches_the_generated_one` compares `paths`
   (`src/tests/SutoliTees.Api.Tests/OpenApiDocumentTests.cs:63`) and has never been run, so the drift is expected and
   unproven; `make openapi` regenerates the file from the running application. Without the file
   `OpenApiDocumentTests.CommittedDocumentPath()` throws `FileNotFoundException`
   (`src/tests/SutoliTees.Api.Tests/OpenApiDocumentTests.cs:23`).
   `docs/getting-started.md` §3 blocker 0.11 and `docs/run-full-flow.md` §1 and §9 item 1 still say the file is absent;
   that statement is stale and is logged as BUG-001 in `bugs.md`.
2. `make install` has built every image and activated the pre-commit hook.
3. The stack is up and `GET /health` answers `"status":"ok"`, which happens after the migrations and the seed land.
4. The seed was applied inside a running shift when a case needs an eligible salesperson.
5. `ConnectionStrings__Sutoli` is set for any case that proves the lock, and the run's output is read for `Skipped`.
6. `e2e/node_modules` exists and the chromium download is present, or the suite runs in its container.
7. Every case's expected answer is ruled. A case whose expected answer is not ruled cannot be recorded as a pass or
   a fail; it is recorded as blocked and raised through `aidlc-docs/aidlc-state.md`.
8. The two background documents the checker reads are current: `aidlc-docs/qa-checkpoints.md` §2's "Blocked on"
   column still names questions the 2026-12-23 ADRs have ruled, so the ADR is the authority for any case that
   disagrees with it.

## 6. Exit criteria

The release may be signed off only when every line below is true. `qa-signoff.md` records which are true today; today
none of them is.

1. Every one of the 141 checkpoints has a named test, or a recorded manual case, and each has been executed.
2. Every test passes and the linter reports no errors (`instructions.md` §Test item 8).
3. A coverage report exists for each part. The targets are API 80% and web 65%; ADR 0022 GR-076 and GR-077 rule that
   the coverage figures, the complexity limit of 15 and the under-5% duplication figure are illustrative, not gates.
4. The lock suite ran against SQL Server with no `Skipped` on `SqlServerApiFactory`, and it fails when the isolation
   level is dropped (ADR 0010).
5. Both Playwright projects, `chromium` and `phone`, ran every spec.
6. Every manual case in `test-cases.md`, the exploratory charter and the role-based access walk in
   `exploratory-and-role-based-access.md` has been executed and recorded.
7. Every owner's scenario in `uat.md` has been walked with the owner and its result recorded.
8. No defect in `bugs.md` is open at a severity that blocks the release, and every fixed defect has a test that would
   have caught it (§Test item 6).
9. The scope guard passes on the full tree (`node scripts/guard-scope.mjs`, or `make guard`).
10. `qa-signoff.md` is signed by the people named in it. No agent signs it.

---

## 7. What has and has not been executed

**Nothing has been executed.** No build, no test suite, no lint, no install, no browser run, no seed, no migration,
no coverage run and no docker command has been performed in this repository. Four independent records say so:

| Source | Statement |
|---|---|
| `docs/getting-started.md` §0 and §11 | "No build, test, install, lint or coverage run has been performed in this repository." |
| `docs/run-full-flow.md` §10 | "No build, no test suite, no lint, no browser run, no seed was executed while writing this file." |
| `aidlc-docs/qa-checkpoints.md` §6 | "They are still targets, not measurements — no coverage report has been produced, because no build, test suite, lint or coverage run has been performed." |
| `memory-bank/bolts/006-web-and-e2e/ddd-03-test-report.md` | "Not run — no build, test suite, lint or coverage run has been performed." |

Therefore:

- Every result field in `test-cases.md`, `exploratory-and-role-based-access.md` and `uat.md` reads
  **Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.**
- No coverage percentage, no defect count, no pass count and no sign-off appears anywhere in these six files.
- `qa-signoff.md` records the release as **not signed off**.

`docs/run-full-flow.md` §1 also records that Docker was not running and `make` was not installed on the machine that
wrote it, so even the environment's prerequisites were unverified there.

---

## 8. Blockers and risks

| # | Blocker or risk | Effect | Owner |
|---|---|---|---|
| 1 | `docs/api/openapi.yaml` does not describe `POST /auth/logout` or `GET /auth/me` | The code maps 15 routes and the committed document 13 operations, so the drift test `the_committed_document_matches_the_generated_one` is expected to fail until `make openapi` runs. `docs/getting-started.md` §3 blocker 0.11 and `docs/run-full-flow.md` §1 and §9 item 1 still name the file as missing (BUG-001, BUG-002) | Tareq, with authorisation (`docs/work-distribution.md` §2a) |
| 2 | Story 019's lock tests do not exist | The brief's key check has no evidence; `SqlServerApiFactory` has no consumer | Tareq (E04, the assignment engine) |
| 3 | 18 criteria are named by no test file | Those criteria are unproven | The story owners in `docs/work-distribution.md` §1 |
| 4 | Nine API-typed checkpoints have no endpoint | They can only be proven at repository or domain level, which is not what §Test item 3 asks for | A human ruling; the route list is closed by ADR 0021 GR-066 |
| 5 | Unruled paths inside scope | A manager's roster write for a person outside their team; what a manager sees for a lead with no owner; the 16:00 Dhaka shift boundary; check-out with no open record; the lockout duration, the hashing algorithm's name and the token lifetime | A human ruling through `aidlc-docs/aidlc-state.md` |
| 6 | AC5.5 and AC8.5 read against the rulings | AC5.5 says an open lead carries a next follow-up date; ADR 0020 GR-067 rules it optional with no default. AC8.5 says a history row carries a reason; ADR 0020 GR-061 rules there is no reason column | A human ruling; the ADR is the authority and the criterion wording is stale |
| 7 | `customer_notes` has no code and no migration | ADR 0015 rules the eleventh table and the contact log; the tree has neither, so a customer's history is leads only | Kashfia (unit 001 owns `customer_notes`) |
| 8 | The seed is time-dependent | A stack seeded outside a shift has nobody eligible, and half the assignment cases cannot run | Whoever runs the suite |
| 9 | The command policy | No build, test, lint, install, migration, docker command or commit runs without explicit authorisation (`docs/getting-started.md` §0) | The person who authorises |

---

## 9. Conventions

- A case's expected answer is quoted from the ADR or the document that rules it. Where two documents disagree, the
  ADR is the authority and the disagreement is recorded in `bugs.md`.
- No value in these six files is invented: no threshold, no status code, no role, no enum, no time value and no
  route. Where a value is not ruled, the case says so and names who must rule it.
- No gap-register row is closed by these files. GR-080 and GR-088 stay `open`; GR-010 stays partially answered.
- Every result field carries the date and the reason it is empty.
- These files are markdown with LF line endings and no emoji.
