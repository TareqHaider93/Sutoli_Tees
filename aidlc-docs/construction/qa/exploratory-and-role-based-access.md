# Exploratory testing and role-based access — Sutoli Tees

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Written:** 2026-12-24
**Written from:** `aidlc-docs/construction/qa/test-plan.md` §2.5, §3.2, §3.3, §7 and §9, `docs/adr/0013-role-to-action-matrix.md`,
`docs/adr/0018-status-codes-leave-and-attendance.md`, `docs/adr/0026-sign-out-and-the-signed-in-identity.md`, `docs/adr/0003-ownership-scope-and-404.md`,
`docs/adr/0012-ownership-scope-owner-and-team.md`, `docs/adr/0016-time-zones-and-the-calendar.md`, `docs/adr/0017-the-assignment-engine.md`,
`docs/adr/0019-money-targets-and-reports.md`, `docs/adr/0021-the-api-surface-stage-transitions-and-language.md`,
`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md`, `src/api/SutoliTees/Endpoints/RoutePolicies.cs` and the eight endpoint files beside it,
`src/api/SutoliTees/Domain/Access/ScopeQueries.cs`, `src/api/SutoliTees/Common/ApiExceptionHandler.cs`, `docs/run-full-flow.md`,
`aidlc-docs/qa-checkpoints.md` and `aidlc-docs/gap-register.md`.
**Document status:** written before any execution. Nothing in this repository has been built, run, linted or tested, so this file states what a
person must walk and what the answer must be; it does not report a result.

---

## 0. How to read this file

### 0.1 The two parts

`instructions.md` §Test item 9 asks for "exploratory testing and role-based access testing" in one document
(`instructions.md:119`). Part 1 is the exploratory charter; Part 2 is the role-based access walk that `test-plan.md` §3.2 records as
"Every cell of ADR 0013's matrix against every route, recorded by hand in `exploratory-and-role-based-access.md`"
(`aidlc-docs/construction/qa/test-plan.md:153`).

### 0.2 The result sentence

Every Result cell in this file reads:

> Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

Four independent records say so: `docs/getting-started.md:18` and `docs/getting-started.md:446`, `docs/run-full-flow.md:277`,
`aidlc-docs/qa-checkpoints.md:541` and `memory-bank/bolts/006-web-and-e2e/ddd-03-test-report.md:5`. No pass, no fail, no percentage and
no defect count appears anywhere in this file.

### 0.3 The status codes every row asserts

| Situation | Code | Authority |
|---|---|---|
| No credential, or an invalid one | 401 | `docs/adr/0018-status-codes-leave-and-attendance.md:69`; `test-plan.md:112` |
| The role may not call the route at all | 403 | `docs/adr/0018-status-codes-leave-and-attendance.md:60`; `test-plan.md:113` |
| The role may call the route and the record is outside the caller's scope — or does not exist | 404, the two bodies identical | `docs/adr/0018-status-codes-leave-and-attendance.md:50`; `test-plan.md:114` |
| A submission duplicates something already stored | 409 | `docs/adr/0018-status-codes-leave-and-attendance.md:82`; `test-plan.md:115` |
| The input is bad | 422, naming the fields | `docs/adr/0018-status-codes-leave-and-attendance.md:70`; `test-plan.md:116` |

The order of checks on a business route is caller identity, then the role check, then the lookup, then the input
(`src/api/SutoliTees/Endpoints/LeadEndpoints.cs:120`; `test-plan.md:120`), so a bad input value cannot reveal whether a record exists.

The error body is `{"errors":[{"field","code","message"}]}` (`src/api/SutoliTees/Common/ApiError.cs`). The two refusals this walk reads most
often are `authorization` / `unauthenticated` / "Sign in to continue." for 401 and `authorization` / `forbidden` / "This action is not allowed
for your role." for 403 (`src/api/SutoliTees/Common/ApiExceptionHandler.cs:64`, `src/api/SutoliTees/Common/ApiExceptionHandler.cs:65`;
`aidlc-docs/construction/qa/test-cases.md:75`, `aidlc-docs/construction/qa/test-cases.md:76`).

### 0.4 What this file does not decide

- **No gap-register row is closed here.** GR-080 stays `open` (`aidlc-docs/gap-register.md:285`), GR-088 stays `open`
  (`aidlc-docs/gap-register.md:303`), and GR-010 stays answered in part only (`aidlc-docs/gap-register.md:33`).
- **A row whose expected answer is not ruled cannot be recorded as a pass or a fail.** It is recorded as blocked and raised through
  `aidlc-docs/aidlc-state.md` (`test-plan.md:211`).
- **Where two documents disagree the ADR is the authority**, and the disagreement is for `bugs.md` to record. This file names the
  disagreement and writes no bug row; `bugs.md` belongs to another writer.
- **No value here is invented**: no threshold, no status code, no role, no enum, no time value and no route.

### 0.5 Counts

| Kind | Count | Ids |
|---|---|---|
| Exploratory charters | 9 | EX-01 to EX-09 |
| Role rows against ADR 0013's matrix | 40 | ten endpoints × four roles |
| Role rows for the two business routes the matrix does not cover | 8 | `GET /leads`, `GET /auth/me` |
| Rows for the routes that carry no role check | 3 | `GET /health`, `POST /auth/login`, `POST /auth/logout` |
| Rows executed | 0 | none |

---

## 1. Part 1 — the exploratory charter

### 1.1 Why these charters exist

`test-plan.md` §3.2 records four flows with no browser spec: the roster flow, the check-in and check-out flow, the monthly target flow and
the Bangla flow end to end (`test-plan.md:149` to `test-plan.md:152`). `docs/run-full-flow.md:246` names the same four — "`roster`,
`attendance`, `target`, `bangla` — those four flows are manual until they are written". The `e2e/tests` directory holds five specs and none
of them is one of the four (`test-plan.md:134`).

`test-plan.md` §3.3 records three further gaps in the automated inventory (`test-plan.md:162` to `test-plan.md:164`): eighteen of the 141
criteria are named by no test file, nine API-typed checkpoints have no endpoint to call, and no test class uses `SqlServerApiFactory`.

Two further rows of §3.3 are already recorded elsewhere and are not chartered here: the e2e test named for QA-05 pages `GET /leads`, not
employees (`test-plan.md:165`), and the committed OpenAPI document does not describe the two routes ADR 0026 added
(`test-plan.md:166`; `test-plan.md:205` logs it as BUG-001 and `test-plan.md:267` as BUG-001/BUG-002 in `bugs.md`).

One thing every charter below should watch: several routes declare fewer error codes in `.Produces(...)` than the rulings assign them.
`GET /roster` declares only 422 (`src/api/SutoliTees/Endpoints/RosterEndpoints.cs:32`) and `GET /targets/me` declares only 403
(`src/api/SutoliTees/Endpoints/TargetEndpoints.cs:23`), although ADR 0018 assigns 401 to every business route called without a credential
(`docs/adr/0018-status-codes-leave-and-attendance.md:69`). `instructions.md` §Build item 1 requires the API to be fully described in the
OpenAPI document (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:14`), so this is a finding for the walk to record and for
`bugs.md` to hold.

### 1.2 EX-01 — the roster flow

**Why it is manual.** No browser spec exists for it (`test-plan.md:149`; `docs/run-full-flow.md:246`).

**What to explore.** Open `/app/roster` as each of the four roles. The week is Monday to Sunday, Dhaka, with both shifts as columns, and
**Previous week** / **Next week** move it (`docs/run-full-flow.md:178`; `docs/adr/0016-time-zones-and-the-calendar.md:58`). `week=` takes
`yyyy-MM-dd` and must name the Monday; a malformed value is 422 `out_of_range` and a well-formed date that is not a Monday is 422
`not_a_monday` (`docs/adr/0016-time-zones-and-the-calendar.md:70`; `aidlc-docs/construction/qa/test-cases.md:408`,
`aidlc-docs/construction/qa/test-cases.md:409`). A missing `week=` is never an error and means the current Dhaka week
(`docs/adr/0016-time-zones-and-the-calendar.md:68`). As owner or sales manager, add an entry and collect the three refusals: a person on
approved leave that day is 422 `on_approved_leave`; a byte-identical entry already stored is 409; a second shift the same day is 422
`already_rostered_that_day` (`docs/adr/0018-status-codes-leave-and-attendance.md:78`,
`docs/adr/0018-status-codes-leave-and-attendance.md:82`; `docs/run-full-flow.md:182`). As salesperson or operator the surface is read-only
and shows only the caller's own entries (`docs/run-full-flow.md:185`; `src/api/SutoliTees/Domain/Access/ScopeQueries.cs:70`). Walk the empty
state, the loading state and the error state (`memory-bank/bolts/006-web-and-e2e/ddd-03-test-report.md:64`). The known defect is already
recorded: typing a date into **Week containing** sends that exact date and the server requires a Monday
(`docs/run-full-flow.md:179`; `docs/run-full-flow.md:261`) — whether it carries a BUG id is for `bugs.md` to record.

**What would count as a defect.** A refusal rendered as a warning rather than an error; a roster that changes after a refusal; a colleague's
entry visible to a salesperson or an operator; a week that is not Monday to Sunday; a 500 or a stack trace where the ruled answer is 422,
409 or 404; the add form offering a person the caller may not see.

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.3 EX-02 — the check-in and check-out flow

**Why it is manual.** No browser spec exists for it (`test-plan.md:150`; `docs/run-full-flow.md:246`).

**What to explore.** Open `/app/attendance`. Before any check-in the surface reads "Not checked in" and offers both buttons
(`docs/run-full-flow.md:188`). **Check in** needs a roster entry for a shift running now; without one the server answers 422 naming
`employeeId` with code `not_rostered_now` (`docs/adr/0018-status-codes-leave-and-attendance.md:104`;
`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:65`). A second check-in while already checked in is 409
(`docs/adr/0018-status-codes-leave-and-attendance.md:82`; `src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:57`). **Check out** writes the
moment and the state `out` on the same record (`docs/adr/0016-time-zones-and-the-calendar.md:83`;
`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:88`). Both routes take no employee parameter, so a person can only check themselves in
and out (`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:41`,
`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:75`). A reload shows both buttons again because no endpoint reads today's record
(`docs/run-full-flow.md:193`; `test-plan.md:55`). A check-in retries every waiting lead, longest waiting first
(`docs/adr/0017-the-assignment-engine.md:151`). The per-minute job closes a missed check-out at shift end
(`docs/adr/0016-time-zones-and-the-calendar.md:83`). The seed is time-dependent: a stack seeded outside a running shift has nobody eligible
and a check-in is refused (`test-plan.md:183`; `docs/run-full-flow.md:219`).

**What would count as a defect.** A crash or a 500 where the ruled answer is 422, 409 or 404; a second attendance row for one check-in; the
check-out moment written on a record other than the open one; a button that offers an action the server refuses without saying why; a person
checked in or out on another person's behalf.

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.4 EX-03 — the monthly target flow

**Why it is manual.** No browser spec exists for it (`test-plan.md:151`; `docs/run-full-flow.md:246`).

**What to explore.** Open `/app/target` as sales manager and as salesperson: the month, the won revenue, the target and the percent reached
(`docs/run-full-flow.md:198`). The server answers plain decimal text with the invariant dot and two decimals, no sign and no grouping, and the
client's taka pipe adds the sign and the grouping (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:110`). Money is displayed with the
`৳` symbol, for example `৳5,00,000.00` (`docs/adr/0019-money-targets-and-reports.md:50`). `target` is `null` when no row exists, and the
surface must say "No target set for this month", never a misleading zero (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:112`;
`docs/run-full-flow.md:199`). As owner or operator the server answers 403 (`docs/run-full-flow.md:200`). The route reads only the current
Dhaka month and takes no `month=` parameter (`src/api/SutoliTees/Endpoints/TargetEndpoints.cs:35`). Every money column is `decimal(18,2)` with
banker's rounding and no float or double anywhere (`docs/adr/0019-money-targets-and-reports.md:42`). The seeded figure of `500000.00` is seed
data, not a business rule (`docs/adr/0019-money-targets-and-reports.md:67`).

**What would count as a defect.** A `৳0.00` where no target row exists; money rendered without its sign, or as a float; a percentage that
claims the target is reached before it is; an owner or an operator shown a target; a target read for a month other than the current Dhaka
month.

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.5 EX-04 — the Bangla flow end to end

**Why it is manual.** No browser spec exists for it (`test-plan.md:152`; `docs/run-full-flow.md:246`), and the print check is the manual
checkpoint QA-46 (`aidlc-docs/qa-checkpoints.md:124`; `aidlc-docs/qa-checkpoints.md:398`).

**What to explore.** Create a lead whose customer name is written in Bangla; it saves, appears in the list, and a part of the name finds it
(`docs/run-full-flow.md:206`). Every free-text field accepts Bangla and English, and search matches case-insensitively with the database
collation (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:69`). Values are rendered as stored. Printing is the browser's
print of a page — no server-side document is generated (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:70`), so QA-46 is a
person reading the printed page against the screen. The interface itself is English only for now and Bangla labels are deferred, not designed
(`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:72`). Walk the same path for a lost reason written in Bangla, which is the
second free-text field the criteria name (`aidlc-docs/stories/009-a-bangla-name-saves-searches-and-prints.md:12`).

**What would count as a defect.** A character changed between save, list, detail and print; a search on part of a Bangla name that misses the
record; a printed page that differs from the screen; a name that saves but does not survive a reload. A Bangla label in the interface would
contradict ADR 0021 GR-069's English-only bootstrap (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:75`) — whether that is
a defect or a deliberate later change is for a human to rule.

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.6 EX-05 — `POST /auth/logout`

**Why it is manual.** ADR 0026 added the route on 2026-12-24 and the committed OpenAPI document does not describe it
(`test-plan.md:166`; `docs/adr/0026-sign-out-and-the-signed-in-identity.md:95`).

**What to explore.** The route is infrastructure like `/health` and `POST /auth/login`: anonymous, because a caller with an expired cookie
must still be able to clear it, and it answers 204 whether or not anyone was signed in
(`docs/adr/0026-sign-out-and-the-signed-in-identity.md:44`; `src/api/SutoliTees/Endpoints/AuthEndpoints.cs:35`). The response deletes
`sutoli_tees_auth` (`src/api/SutoliTees/Auth/AuthCookie.cs:13`) with `AuthCookie.Options(...)`, so the delete carries the same `HttpOnly`,
`SameSite=Strict`, `Secure` and `Path=/` flags the cookie was set with (`docs/adr/0026-sign-out-and-the-signed-in-identity.md:48`;
`src/api/SutoliTees/Auth/AuthCookie.cs:15`). No token is revoked server-side: the JWT is stateless and expires by itself, so clearing the
cookie is what ends the session (`docs/adr/0026-sign-out-and-the-signed-in-identity.md:50`; `docs/run-full-flow.md:263`). Walk four states:
signed in, no cookie at all, an expired cookie, and a cookie whose `employee_id` claim names no stored employee. After each, confirm the next
business call answers 401 and the shell shows the `Sign in` link rather than the account group
(`docs/adr/0026-sign-out-and-the-signed-in-identity.md:70`).

**What would count as a defect.** A 401 or any non-204 answer when nobody was signed in; a delete naming another path or another SameSite,
which leaves the original cookie in place (`docs/adr/0026-sign-out-and-the-signed-in-identity.md:49`); a body on the 204; the shell still
showing the caller after sign-out; a token readable from JavaScript, which ADR 0023 GR-090 forbids
(`docs/adr/0023-sign-in-route-and-cookie.md:50`).

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.7 EX-06 — `GET /auth/me`

**Why it is manual.** ADR 0026 added the route on 2026-12-24 and the committed OpenAPI document does not describe it
(`test-plan.md:166`).

**What to explore.** The route carries `.RequireAuthorization(RoutePolicies.AllRoles)`
(`src/api/SutoliTees/Endpoints/AuthEndpoints.cs:43`), because it is a read of a business fact about the caller and every business route is
checked on the server (`docs/adr/0026-sign-out-and-the-signed-in-identity.md:59`). It answers the same body `POST /auth/login` returns —
`{ employeeId, name, role }` — with no token, no email and no password
(`docs/adr/0026-sign-out-and-the-signed-in-identity.md:56`; `src/api/SutoliTees/Endpoints/AuthEndpoints.cs:73`). The token's `employee_id`
claim names the employee and the stored record supplies the name and the role; the role never comes from the claim alone
(`docs/adr/0026-sign-out-and-the-signed-in-identity.md:62`; `src/api/SutoliTees/Domain/Access/CallerResolver.cs:20`). No credential answers
401 with the same body as every other route (`docs/adr/0026-sign-out-and-the-signed-in-identity.md:60`). The shell calls it once at start-up,
a 401 means nobody is signed in, and the `signInOn401Interceptor` does not redirect `/auth/me` to the sign-in screen
(`docs/adr/0026-sign-out-and-the-signed-in-identity.md:66`). Walk all four roles, no cookie, an expired cookie, and a token naming no stored
employee; then reload the page and read the account group.

**What would count as a defect.** A token, an email or a password anywhere in the body; the role taken from the claim rather than the stored
record; a 403 for a role the `all_roles` policy admits (`src/api/SutoliTees/Endpoints/RoutePolicies.cs:30`); a redirect loop on the 401; a
shell that still hides the nav items the matrix allows after a reload
(`docs/adr/0026-sign-out-and-the-signed-in-identity.md:73`).

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.8 EX-07 — the nine API-typed checkpoints with no endpoint

**Why it is manual.** ADR 0021 GR-066 closes the route list to the ten endpoints the brief lists plus `GET /health`
(`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:34`), so nine checkpoints typed API have nothing to call
(`test-plan.md:164`).

**What to explore.** The nine are QA-01 / AC1.1, QA-02 / AC1.2, QA-03 / AC1.3, QA-04 / AC1.4 and QA-05 / AC1.5
(`aidlc-docs/qa-checkpoints.md:37` to `aidlc-docs/qa-checkpoints.md:41`), QA-13 / AC3.1 and QA-15 / AC3.3
(`aidlc-docs/qa-checkpoints.md:59`, `aidlc-docs/qa-checkpoints.md:61`), and QA-44 / AC9.3 and QA-45 / AC9.4
(`aidlc-docs/qa-checkpoints.md:122`, `aidlc-docs/qa-checkpoints.md:123`). For each, read what the committed proof actually reaches: the
employee criteria are proved through `EmployeeRepository` and `Employee.Create`, and the customer criteria through `CustomerRepository`
(`test-plan.md:52`, `test-plan.md:53`). QA-05's own browser test pages `GET /leads`, not employees (`test-plan.md:165`). QA-15 asks for every
lead of a customer, and the only customer-name read the API serves is `GET /leads?search=`
(`aidlc-docs/construction/qa/test-cases.md:89`). `instructions.md` §Test item 3 asks for the endpoint to be called once with good input and
once with bad, so a repository-level proof is not the same evidence (`test-plan.md:68`).

**What would count as a defect.** Any of the nine recorded as a pass on a path that is not an endpoint; a criterion's own words met by a
different route and reported as if they were met by the one it names; a checkpoint closed without naming who ruled that the route list stays
closed.

**Who must rule it.** A human ruling; the route list is closed by ADR 0021 GR-066 and no agent reopens it (`test-plan.md:270`).

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.9 EX-08 — the eighteen criteria named by no test file

**Why it is manual.** `test-plan.md` §3.3 records that no `ACn.m` reference exists in `src/tests`, `e2e` or `src/web/src` for eighteen of
the 141 criteria (`test-plan.md:163`).

**What to explore.** The eighteen are AC3.3, AC8.5, AC9.5, AC12.6, AC17.7, AC19.1, AC19.2, AC19.3, AC19.4, AC19.5, AC19.6, AC20.7, AC21.1,
AC21.6, AC21.8, AC22.4, AC24.4 and AC24.5 (`test-plan.md:163`). Six of them already carry a **Manual.** row in `test-cases.md` §3.1 —
TC-046, TC-105, TC-117, TC-122, TC-124 and TC-139 (`aidlc-docs/construction/qa/test-cases.md:454`) — and those rows prove QA-46 / AC9.5,
QA-105 / AC19.3, QA-117 / AC21.1, QA-122 / AC21.6, QA-124 / AC21.8 and QA-139 / AC24.5 (`aidlc-docs/qa-checkpoints.md:398`,
`aidlc-docs/qa-checkpoints.md:457`, `aidlc-docs/qa-checkpoints.md:469`, `aidlc-docs/qa-checkpoints.md:474`, `aidlc-docs/qa-checkpoints.md:476`,
`aidlc-docs/qa-checkpoints.md:491`). The other twelve have a case row in `test-cases.md` and no committed test naming them. Three of the
eighteen read against the rulings and must be walked with the ADR in hand: AC8.5 says a history row carries a reason and ADR 0020 GR-061 rules
there is no reason column (`test-plan.md:272`; `docs/adr/0020-notices-history-and-follow-up.md:49`); AC22.4 says a salesperson's report
request follows the scope rule and ADR 0013 denies the salesperson the route outright
(`aidlc-docs/stories/022-the-report-gives-won-open-and-lost-per-salesperson.md:14`; `docs/adr/0013-role-to-action-matrix.md:62`); AC24.4
asks for a colleague's target and `GET /targets/me` takes no employee parameter (`test-plan.md:56`).

**What would count as a defect.** A criterion recorded as proven with no test naming it; a criterion's stale wording reported as the ruling;
a manual row closed without the person having done the check.

**Who must rule it.** The story owners in `docs/work-distribution.md` §1 (`test-plan.md:269`).

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

### 1.10 EX-09 — story 019's lock has no `SqlServerApiFactory` consumer

**Why it is manual.** No `IClassFixture` or constructor parameter names the fixture in `src/tests/SutoliTees.Api.Tests`, so story 019's lock
has no test at all (`test-plan.md:162`). QA-105 and QA-122 are typed manual for the same reason
(`aidlc-docs/qa-checkpoints.md:237`, `aidlc-docs/qa-checkpoints.md:264`).

**What to explore.** ADR 0010 requires the assignment decision to run inside one `SERIALIZABLE` transaction, and requires the test to fail
when the isolation level is dropped (`test-plan.md:86`; `test-plan.md:145`). SQLite serialises writes at the file level, so a concurrency test
on SQLite passes whether or not the isolation level is raised (`test-plan.md:88`). `SqlServerApiFactory.IsAvailable` reads
`ConnectionStrings__Sutoli` and the fixture is **skipped**, not failed, when it is unset, so a green run with skips is not evidence
(`test-plan.md:89`). The scheduler is a `PeriodicTimer` with a one-minute period (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:46`),
which is what QA-117 and QA-124 examine over time (`aidlc-docs/qa-checkpoints.md:259`, `aidlc-docs/qa-checkpoints.md:266`). Until a test exists,
the walk confirms the gap itself: read the API test tree for any reference to the fixture, and read any future run's output for `Skipped`
before the lock is claimed (`test-plan.md:91`).

**What would count as a defect.** A lock claimed on a run whose output contains `Skipped`; a lock test that passes on SQLite; a test that
still passes with the isolation level dropped; the per-minute job observed at a period other than one minute.

**Who must rule it.** Tareq, who owns E04, the assignment engine (`test-plan.md:268`).

**Result.** Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

---

## 2. Part 2 — the role-based access walk

### 2.1 What the walk covers

ADR 0013's matrix is a ten-endpoint by four-role table with three readings — `allow`, `allow (own …)` and `deny`
(`docs/adr/0013-role-to-action-matrix.md:44` to `docs/adr/0013-role-to-action-matrix.md:62`). `allow` is a permission to call, not a
permission to see everything: ADR 0003 and ADR 0012 decide which records the call may see
(`docs/adr/0013-role-to-action-matrix.md:45`). The four roles are spelled as the brief spells them — owner, sales manager, salesperson,
operator (`src/api/SutoliTees/Auth/Roles.cs:13` to `src/api/SutoliTees/Auth/Roles.cs:16`; `project-2-sutoli-tees.md:44`).

The code enforces the matrix with four named policies, one per distinct allowed-role set
(`src/api/SutoliTees/Endpoints/RoutePolicies.cs:14` to `src/api/SutoliTees/Endpoints/RoutePolicies.cs:23`):

| Policy | Roles admitted | Routes |
|---|---|---|
| `owner_manager_salesperson` | owner, sales manager, salesperson | `POST /leads`, `GET /leads`, `PATCH /leads/{id}/stage` |
| `all_roles` | owner, sales manager, salesperson, operator | `POST /leave-requests`, `POST /attendance/check-in`, `POST /attendance/check-out`, `GET /roster`, `GET /auth/me` |
| `owner_manager` | owner, sales manager | `POST /leave-requests/{id}/approve`, `POST /roster-entries`, `GET /reports/leads` |
| `sales_manager_salesperson` | sales manager, salesperson | `GET /targets/me` |

The policy decides only allow versus deny, and a deny answers 403; scope is the query's job and a record outside it answers 404
(`src/api/SutoliTees/Endpoints/RoutePolicies.cs:7` to `src/api/SutoliTees/Endpoints/RoutePolicies.cs:9`). Every role row below therefore
carries two answers where the matrix narrows the call: the code the route allows, and the code the scope rule produces for a record outside
the caller's scope.

### 2.2 The forty matrix rows

#### `POST /leads` — policy `owner_manager_salesperson` (`src/api/SutoliTees/Endpoints/LeadEndpoints.cs:23`)

The lead is stored with no owner and 201 answers whether it was assigned or is waiting
(`docs/adr/0017-the-assignment-engine.md:139`; `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:80`). Creating a lead does not make
the creator its owner (`docs/adr/0013-role-to-action-matrix.md:77`).

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 201 with the lead stored, assigned or waiting | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow | 201 with the lead stored, assigned or waiting | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | allow | 201 with the lead stored, assigned or waiting | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

#### `PATCH /leads/{id}/stage` — policy `owner_manager_salesperson` (`src/api/SutoliTees/Endpoints/LeadEndpoints.cs:42`)

The scope filter has three branches: the owner sees every lead, a sales manager sees leads owned by an employee whose `manager` column names
them, everyone else sees their own (`src/api/SutoliTees/Domain/Access/ScopeQueries.cs:26` to
`src/api/SutoliTees/Domain/Access/ScopeQueries.cs:32`). A lead may move only forward, and a `won` or `lost` lead never moves again
(`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:50`).

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 200 for any stored lead; 404 for an id that does not exist, with the same body; 422 for an illegal move | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow (own team) | 200 for a lead owned by a member of their team; 404 for a lead outside the team. **Not ruled:** what a manager sees for a lead with no owner | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | allow (own leads) | 200 for their own lead; 404 for a colleague's lead, identical to the answer for an id that does not exist | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Not ruled.** ADR 0013 records that what a manager sees for a lead with no owner is not stated, and ADR 0017 makes ownerless leads a normal
state (`docs/adr/0013-role-to-action-matrix.md:98`; `docs/adr/0017-the-assignment-engine.md:189`). A human ruling through
`aidlc-docs/aidlc-state.md` must fix the answer before that cell can be recorded (`aidlc-docs/construction/qa/test-cases.md:421`).

#### `POST /leave-requests` — policy `all_roles` (`src/api/SutoliTees/Endpoints/LeaveRequestEndpoints.cs:23`)

The request is created for the caller and is `pending` (`docs/adr/0018-status-codes-leave-and-attendance.md:90`;
`src/api/SutoliTees/Endpoints/LeaveRequestEndpoints.cs:51`). The route takes no employee parameter, so a person may request leave only for
themselves.

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 201, created `pending`; 422 naming `start` or `end` for a missing or malformed date | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow | 201, created `pending`; 422 for a missing or malformed date | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | allow | 201, created `pending`; 422 for a missing or malformed date | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | allow | 201, created `pending`; 422 for a missing or malformed date | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

#### `POST /leave-requests/{id}/approve` — policy `owner_manager` (`src/api/SutoliTees/Endpoints/LeaveRequestEndpoints.cs:32`)

A sales manager may not approve their own leave; the scope branch excludes their own request and answers 404
(`docs/adr/0013-role-to-action-matrix.md:75`; `src/api/SutoliTees/Endpoints/LeaveRequestEndpoints.cs:65`). Approving leave moves no lead
(`docs/adr/0017-the-assignment-engine.md:116`). No endpoint sets `refused` or `cancelled`
(`docs/adr/0018-status-codes-leave-and-attendance.md:93`).

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 200 for any pending request; 404 for an id that does not exist, with the same body a request outside scope answers | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow (own team, not their own) | 200 for a team member's pending request; 404 for their own request and for one outside the team | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Not ruled.** What a second approval of an already-approved request answers is marked PENDING in the code
(`aidlc-docs/construction/qa/test-cases.md:417`).

#### `POST /attendance/check-in` — policy `all_roles` (`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:23`)

The route takes no employee parameter, so the caller checks only themselves in
(`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:41`).

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 201; 409 when already checked in; 422 `not_rostered_now` when no roster entry covers a shift running now | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow | 201; 409 when already checked in; 422 `not_rostered_now` when not rostered now | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | allow | 201; 409 when already checked in; 422 `not_rostered_now` when not rostered now | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | allow | 201; 409 when already checked in; 422 `not_rostered_now` when not rostered now | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Not ruled.** Which shift is current at the boundary instant — 16:00 Dhaka exactly — is not stated; the half-open interval
`start_at <= t < end_at` is the implementation's proposal, not a ruling (`docs/adr/0017-the-assignment-engine.md:214`;
`aidlc-docs/construction/qa/test-cases.md:419`).

#### `POST /attendance/check-out` — policy `all_roles` (`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:33`)

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 200, writing the check-out moment and the state `out` on the same record. **Not ruled:** the answer when the caller has no open record | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow | 200 on the caller's own open record. **Not ruled:** the answer with no open record | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | allow | 200 on the caller's own open record. **Not ruled:** the answer with no open record | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | allow | 200 on the caller's own open record. **Not ruled:** the answer with no open record | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Not ruled.** The endpoint marks its own answer PENDING: what check-out answers when the caller has no open record is not ruled, and a 404 is
the not-found answer used elsewhere (`src/api/SutoliTees/Endpoints/AttendanceEndpoints.cs:83`). A human ruling must confirm it
(`aidlc-docs/construction/qa/test-cases.md:418`).

#### `GET /roster` — policy `all_roles` (`src/api/SutoliTees/Endpoints/RosterEndpoints.cs:27`)

The week is not paged; every day Monday to Sunday is present in order with empty entries kept
(`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:116`).

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 200 with the whole week, every entry | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow | 200, narrowed by the scope filter to entries whose employee names this manager (`src/api/SutoliTees/Domain/Access/ScopeQueries.cs:77`) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | allow (own entries) | 200 holding only that person's own entries; a colleague's entry is not in the list | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | allow (own entries) | 200 holding only that person's own entries; a colleague's entry is not in the list | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**A path the ruled surface does not have.** ADR 0013's reason for the two `own entries` cells says "a person sees their own shift, and
another person's entry answers 404" (`docs/adr/0013-role-to-action-matrix.md:69`). No route reads a single roster entry — the route list is
closed by ADR 0021 GR-066 and `GET /roster` is a week list
(`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:34`; `src/api/SutoliTees/Endpoints/RosterEndpoints.cs:26`) — so the ruled
404 has no server path. Recorded as a finding, not as a pass (`test-plan.md:48`).

**A wording difference between two documents.** ADR 0013's cell for the sales manager reads `allow`
(`docs/adr/0013-role-to-action-matrix.md:59`), and `docs/run-full-flow.md:132` writes the same cell as "yes (own team)". Both are consistent
once `allow` is read as permission to call plus the ADR 0012 scope, and the ADR is the authority; if the difference is judged a contradiction
it is for `bugs.md` to record.

#### `POST /roster-entries` — policy `owner_manager` (`src/api/SutoliTees/Endpoints/RosterEndpoints.cs:35`)

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 201; 422 `on_approved_leave` for a person on approved leave that day; 422 `already_rostered_that_day` for a second shift the same day; 409 for a byte-identical duplicate; 404 "No such employee." for an unknown employee; 422 `shiftId` `out_of_range` for a shift that is not one of the two stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow | 201 for a person the route accepts. **Not ruled:** whether a manager's write for a person outside their team is allowed, and whether it answers 403 or 404 | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Not ruled.** ADR 0018 records that which record a manager's roster write targets is not stated, and the endpoint applies no scope branch to
the target (`docs/adr/0018-status-codes-leave-and-attendance.md:168`;
`src/api/SutoliTees/Endpoints/RosterEndpoints.cs:112`). A human ruling through `aidlc-docs/aidlc-state.md` must fix the expected answer
(`aidlc-docs/construction/qa/test-cases.md:420`).

#### `GET /targets/me` — policy `sales_manager_salesperson` (`src/api/SutoliTees/Endpoints/TargetEndpoints.cs:18`)

The route answers the caller's own record for the current Dhaka month and takes no employee parameter and no `month=`
(`src/api/SutoliTees/Endpoints/TargetEndpoints.cs:35`).

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow (own record) | 200 with the caller's own `month`, `target` and `wonRevenue`; `target` is `null` when no row exists | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | allow (own record) | 200 with the caller's own `month`, `target` and `wonRevenue`; `target` is `null` when no row exists | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**The cell and its reason read differently.** The matrix cell is `deny` and ADR 0018 rules a denied call 403
(`docs/adr/0013-role-to-action-matrix.md:61`; `docs/adr/0018-status-codes-leave-and-attendance.md:60`), while the reason sentence says the
owner "has none and the endpoint would answer 404 for them" (`docs/adr/0013-role-to-action-matrix.md:71`). The cell and ADR 0018 are the
authority, so the expected answer is 403; if the owner should be ruled 404 instead, a human must rule it.

**A path the ruled surface does not have.** AC24.4 and QA-138 ask for a 404 when a salesperson asks for a colleague's target
(`aidlc-docs/qa-checkpoints.md:297`), and no route takes an employee parameter, so there is nothing to ask (`test-plan.md:56`).

#### `GET /reports/leads` — policy `owner_manager` (`src/api/SutoliTees/Endpoints/ReportEndpoints.cs:19`)

`month=` is `yyyy-MM` and defaults to the current Dhaka month; a malformed value is 422 naming `month`
(`docs/adr/0016-time-zones-and-the-calendar.md:67`; `src/api/SutoliTees/Common/MonthParser.cs:42`).

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | allow | 200 covering every salesperson | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | allow (own team) | 200 covering only that manager's team (`src/api/SutoliTees/Domain/Access/ScopeQueries.cs:62`) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | deny | 403, refused before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**The criterion and the ruling disagree.** AC22.4 says a salesperson's request "follows the scope rule for the report"
(`aidlc-docs/stories/022-the-report-gives-won-open-and-lost-per-salesperson.md:14`) and QA-128 types it API
(`aidlc-docs/qa-checkpoints.md:277`), while ADR 0013 denies the salesperson the route outright
(`docs/adr/0013-role-to-action-matrix.md:74`). The ADR is the authority, so the expected answer is 403 and not a narrowed 200; the
disagreement is for `bugs.md` to record.

### 2.3 The routes ADR 0013's matrix does not cover

ADR 0013 states that its matrix covers the ten endpoints the brief names and does not cover the sign-in route
(`docs/adr/0013-role-to-action-matrix.md:90`). The code maps fifteen routes (`test-plan.md:166`). The five the matrix does not cover are
recorded here so the walk is complete against the code, and each row says plainly that no matrix cell exists.

#### `GET /leads` — policy `owner_manager_salesperson` (`src/api/SutoliTees/Endpoints/LeadEndpoints.cs:33`)

ADR 0025 rules the policy and the shape (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:83`); ADR 0013 has no cell for the route.
`test-plan.md:21` lists eleven paths under the heading "The ten business endpoints"; the brief's own key-endpoint list names ten and does not
name `GET /leads` (`project-2-sutoli-tees.md:46`). The miscount in `test-plan.md:21` is for `bugs.md` to record.

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | no cell — the matrix covers the ten endpoints the brief names | 200, a paged list of every lead | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | no cell | 200, narrowed to leads owned by their team | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | no cell | 200, narrowed to their own leads | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | no cell | 403, refused by the route's policy before any data is read | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Not ruled.** Whether ADR 0013 gains an eleventh row for `GET /leads` is a human ruling. The code's policy is ruled by ADR 0025, so the
status codes above are the code's, not the matrix's.

#### `GET /auth/me` — policy `all_roles` (`src/api/SutoliTees/Endpoints/AuthEndpoints.cs:43`)

ADR 0026 rules the route, the policy and the body (`docs/adr/0026-sign-out-and-the-signed-in-identity.md:54`); ADR 0013 has no cell for it.

| Role | ADR 0013 says | Expected answer | Result |
|---|---|---|---|
| owner | no cell | 200 with `{ employeeId, name, role }` and no token, email or password | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| sales manager | no cell | 200 with `{ employeeId, name, role }` and nothing else | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| salesperson | no cell | 200 with `{ employeeId, name, role }` and nothing else | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| operator | no cell | 200 with `{ employeeId, name, role }` and nothing else | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

#### The routes that carry no role check

These three are infrastructure and carry `.AllowAnonymous()`, so no role row exists for them
(`src/api/SutoliTees/Endpoints/HealthEndpoints.cs:15`; `src/api/SutoliTees/Endpoints/AuthEndpoints.cs:27`;
`src/api/SutoliTees/Endpoints/AuthEndpoints.cs:36`). They are listed so the walk against the code is complete.

| Route | Ruling | Expected answer | Result |
|---|---|---|---|
| `GET /health` | ADR 0021 GR-066 keeps `/health` open beside the ten endpoints (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:34`); `test-plan.md:75` records that it stays open when every business route answers 401 | 200 with `{"status":"ok"}` for any caller, signed in or not | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| `POST /auth/login` | ADR 0023 GR-089 names the route and GR-090 the cookie (`docs/adr/0023-sign-in-route-and-cookie.md:34`, `docs/adr/0023-sign-in-route-and-cookie.md:44`) | 200 with `{ employeeId, name, role }` and the JWT in an HttpOnly, SameSite=Strict cookie, never in the body; 401 for a wrong password and for an unknown email, with the same body; 422 naming `email` and `password` when either is missing | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| `POST /auth/logout` | ADR 0026 (`docs/adr/0026-sign-out-and-the-signed-in-identity.md:42`); chartered as EX-05 in §1.6 | 204 with no body, whether or not anyone was signed in; the `sutoli_tees_auth` cookie is deleted with the flags it was set with | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### 2.4 What the walk must also record

- **The 401 row.** Every business route called with no cookie answers 401 with `authorization` / `unauthenticated` / "Sign in to continue."
  and no data, and `GET /health` stays open (`aidlc-docs/construction/qa/test-cases.md:75`). A token whose `employee_id` claim names no
  stored employee is no valid credential and answers 401 (`src/api/SutoliTees/Domain/Access/CallerResolver.cs:20`).
- **A non-GUID id on `PATCH /leads/{id}/stage`.** The route constrains the id to `{id:guid}` (`src/api/SutoliTees/Endpoints/LeadEndpoints.cs:41`),
  so a non-GUID does not match the route and reaches no endpoint. Whether that answers the `path` / `not_found` body of
  `src/api/SutoliTees/Common/ApiExceptionHandler.cs:66` is what the walk must observe; no ADR rules it.
- **The shell's guard is visibility, not enforcement.** A null role leaves the guard open and the server answers 401 or 403
  (`src/web/src/app/core/visibility.ts:22`). A surface that hides a link the matrix allows, or shows one it denies, is a finding; a server
  that refuses a call the matrix allows is a defect.

### 2.5 Counts

| Kind | Count | Ids |
|---|---|---|
| Matrix rows | 40 | ten endpoints × four roles |
| Rows for routes the matrix does not cover | 8 | `GET /leads` ×4, `GET /auth/me` ×4 |
| Rows for routes with no role check | 3 | `GET /health`, `POST /auth/login`, `POST /auth/logout` |
| Rows executed | 0 | none |

**No row in this file has been executed.** No pass, no fail, no percentage and no defect count is written anywhere in it. The reason is
stated in §0.2 and is the same reason `qa-signoff.md` records: nothing in this repository has been built, run, linted or tested.
