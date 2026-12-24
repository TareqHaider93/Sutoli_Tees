---
last_updated: 2026-12-24T00:00:00Z
total_decisions: 26
---

# Decision Index

The architecture decisions taken before Construction begins. Each has its own file in `docs/adr/`
with the context, the alternatives that were rejected, and the consequences. New decisions taken
during a Construction bolt are appended here, newest first.

**For agents**: before implementing anything, scan the "Read when" fields for a decision that
constrains your approach, and read the full ADR. The four marked **shapes every slice** below are
the ones that decide how code is written at all.

**An agent never changes a `Decided` value.** Write it in `aidlc-docs/aidlc-state.md` and ask.
That is the only way a decision changes.

---

## Decisions

### ADR-0026: Sign-out and the signed-in identity
- **Status**: Decided (decided by agent under user authorisation 2026-12-23)
- **Date**: 2026-12-24
- **Path**: `docs/adr/0026-sign-out-and-the-signed-in-identity.md`
- **Summary**: `POST /auth/logout` clears the HttpOnly cookie and answers 204 whether or not anyone was signed
  in; `GET /auth/me` answers `{ employeeId, name, role }` and carries the `all_roles` policy. The shell reads
  `/auth/me` at start-up, so a reload keeps the identity, shows `name, role` and a **Sign out** button, and the
  nav items the matrix denies stay hidden. Guard rule 2 gains both routes at source with self-test cases.
  Amends ADR-0023's "no logout route".
- **Read when**: changing the sign-in routes, the shell's account area, `SessionService`, the 401 interceptor, or
  guard rule 2.

### ADR-0025: The demo happy path — lead moments, web-aligned shapes, notices and seed values
- **Status**: Decided (decided by agent under user authorisation 2026-12-23)
- **Date**: 2026-12-23
- **Path**: `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md`
- **Summary**: `leads.created_at` and `leads.stage_changed_at` UTC `datetimeoffset` with two indexes;
  API shapes adopt unit 006's contract names (lead item with `customerName`/`ownerName`/`owners`/`nextFollowUp`,
  `POST /leads` with `customerName` find-or-create, `GET /leads` filters and sort, `LeadReport.firstContacts`
  with ready-made `speed` text, `MonthlyTarget` decimal text, `RosterWeek` shifts+days, `NewRosterEntry.date`);
  `notifications` and `targets` SQL design; demo seed accounts (`@example.com`, password `Sutoli-Tees1!`) and rows.
  Answers **GR-054** in part and **GR-079**.
- **Read when**: adding the lead's moment columns, writing `POST /leads` or `GET /leads`, reconciling API shapes
  with unit 006's contracts, creating the `notifications`/`targets` tables, or writing the seed.

### ADR-0024: Deliverable paths, orders, the team name and the missing starter files
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0024-deliverables-and-paths.md`
- **Summary**: No confirmed orders exist — the target counts won leads (GR-059). `SUBMISSION.md` names the repo
  `TareqHaider93/Sutoli_Tees`. `_bmad/config.toml`'s `output_folder` is ratified as set. Business documents stay
  flat `.md`; no `.xlsx` twins; no `.aidlc/`. Closes **GR-059, GR-081, GR-083, GR-084, GR-085, GR-086**.
- **Read when**: placing a business document, writing `SUBMISSION.md`, or touching `_bmad/config.toml`.

### ADR-0023: The sign-in route and the HttpOnly cookie
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0023-sign-in-route-and-cookie.md`
- **Summary**: The sign-in route is `POST /auth/login`, infrastructure like `/health`; guard rule 2 gains it at
  source with a self-test case. The JWT is set in an HttpOnly, SameSite=Strict cookie; no JavaScript reads the
  token; the JWT bearer scheme stays and reads the token from the cookie. Closes **GR-089, GR-090**.
- **Read when**: wiring sign-in, the Angular interceptor, `Program.cs`'s pipeline, or guard rule 2.

### ADR-0022: The seed, the deployment and the test tooling
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md`
- **Summary**: No mobile surface. One Linux host with nginx (TLS, static, `/api` proxy to Kestrel).
  The per-minute worker is an in-process `BackgroundService` on a .NET `PeriodicTimer`, all under
  one `docker compose up`. The seed is fictional and demo-shaped: 1 owner, 1 sales manager,
  5 salespeople (2 senior — first two by name order), 6 operators split 3-and-3 across the shifts,
  rostered Sunday–Thursday, `example.com` addresses. Playwright pinned at 1.66.1. Coverage figures,
  story count, complexity-15 and duplication are illustrative, not gates. Closes **GR-005 … GR-009,
  GR-024 … GR-026, GR-075 … GR-078**.
- **Read when**: writing the seed, the compose file, the deployment plan, the worker, or the e2e suite.

### ADR-0021: The API surface, legal stage transitions and language
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0021-the-api-surface-stage-transitions-and-language.md`
- **Summary**: The ten endpoints of the brief plus `GET /health`; no customer, employee or
  notification endpoint, and no customer screen. Stages move **forward only** — `new → contacted →
  quotation → won`, any open stage → `lost`; `won` and `lost` are terminal. That rewrites the
  committed `a_lead_that_is_not_lost_carries_no_reason` test and deletes `MoveTo`'s reason-dropping
  path. Free-text fields accept Bangla and English; the interface is English only for now. Closes
  **GR-065, GR-066, GR-068, GR-069, GR-070, GR-087**.
- **Read when**: adding or removing an endpoint, changing `Lead.MoveTo`, writing a screen or a
  label, or asserting on label text.

### ADR-0020: Notices, ownership history, the follow-up date and the roster date
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0020-notices-history-and-follow-up.md`
- **Summary**: A notice is one `notifications` row per recipient, pulled on load; marking read sets
  `read_at`; no delete, no push. `lead_owner_history` stores the new owner and the moment only, and
  is kept forever. `leads.next_follow_up_date` is an optional calendar date set by the salesperson;
  a manager notice is written when it passes. `roster_entries` stores a calendar date. Closes
  **GR-053, GR-061, GR-062, GR-064, GR-067**.
- **Read when**: writing the `notifications` table, a notice on assignment or a missed deadline, a
  `lead_owner_history` row, or the `roster_entries`/`next_follow_up_date` columns.

### ADR-0019: Money, monthly targets and the report
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0019-money-targets-and-reports.md`
- **Summary**: `leads.amount` is nullable while open and required before the stage becomes `won`.
  Money is `decimal(18,2)`, banker's rounding, shown with the `৳` symbol. The `targets` table holds
  one row per salesperson per month; the seed figure is ৳5,00,000 (seed data only). A lead counts in
  the Dhaka month its stage last changed; first-contact speed is measured from assignment in working
  hours; the lead list opens on all open leads. Closes **GR-029, GR-056, GR-057, GR-058, GR-060,
  GR-071, GR-073, GR-074**.
- **Read when**: adding an amount column, formatting money, building the target screen, or writing
  the report query.

### ADR-0018: Status codes, leave and attendance
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0018-status-codes-leave-and-attendance.md`
- **Summary**: 404 for a record outside scope, 403 for a denied route, 401 with no credential, 422
  for bad input, 409 for a duplicate. Four leave states are stored (`pending`, `approved`,
  `refused`, `cancelled`) and only `approve` has a route. Check-in requires a roster entry covering a
  running shift (else 422 `not_rostered_now`); the job closes a missed check-out. No owner override.
  Exactly one owner, any number of sales managers; a manager notice goes to all of them. Closes
  **GR-015, GR-018, GR-019, GR-022, GR-032, GR-034, GR-045, GR-052**.
- **Read when**: choosing an HTTP status code, writing a leave or attendance route, or addressing a
  manager notice.

### ADR-0017: The assignment engine
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0017-the-assignment-engine.md`
- **Summary**: Open is `new`, `contacted` or `quotation`. The 2-working-hour clock starts at
  assignment and restarts on every move; a lead may move without limit; the next owner is the same
  ordering minus the person who just lost it, computed at move time — and if nobody else is
  eligible the lead waits with no owner and the manager is told. The tie-break reads the
  `created_at` of the lead most recently received; never-held waits longest. Approving leave moves
  nothing. The lead row is written first, then assignment, inside one `SERIALIZABLE` transaction;
  `POST /leads` answers 201 when nobody is eligible. One shift per person per day; quantity is a
  positive whole number; the 100-piece gate reads `leads.quantity` whole. Closes **GR-035 … GR-044,
  GR-046, GR-047, GR-049 … GR-051**.
- **Read when**: writing the eligibility query, the fewest-open count, the tie-break, `POST /leads`,
  the per-minute reassignment, or the check-in that releases a waiting lead.

### ADR-0016: Time zones and the calendar
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0016-time-zones-and-the-calendar.md`
- **Summary**: Display zone is Asia/Dhaka; shift times are UTC instants (10:00–16:00 Dhaka is
  04:00–10:00 UTC). The roster week is the ISO week, Monday 00:00–Sunday 23:59 Dhaka. `week=`
  (`yyyy-MM-dd`, must be a Monday else 422 `not_a_monday`) and `month=` (`yyyy-MM`), both optional,
  default to now in Dhaka. The per-minute job closes attendance at shift end (`away → out`),
  idempotently, alongside `POST /attendance/check-out`. Closes **GR-027, GR-028, GR-030, GR-033**.
- **Read when**: converting a timestamp, writing a `week=`/`month=` query, or closing attendance at
  shift end.

### ADR-0015: Keys, seniority and `customer_notes`
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0015-keys-seniority-and-customer-notes.md`
- **Summary**: Every primary and foreign key is a GUID — the one exception being
  `lead_owner_history`, whose key is an `int` sequence (amended 2026-12-23). `employees.is_senior`
  is a boolean, meaningful for salespeople; the 100-piece gate reads `role = salesperson AND
  isSenior`. The brief's ten tables become eleven with `customer_notes`. Closes (in part)
  **GR-023, GR-054, GR-063**.
- **Read when**: adding a table or key, writing the seniority gate, or reading a customer's history.

### ADR-0014: Sign-in is connected
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0014-sign-in-connected.md`
- **Summary**: Supersedes **ADR-0011**. Sign-in is connected and the login identifier is the
  employee's email address, unique across employees. The mechanism stays JWT bearer, with the
  password policy and failed-attempt count already in `Program.cs` ratified. Closes **GR-011** and
  **GR-010** in part.
- **Read when**: wiring sign-in, adding `UseAuthentication`/`[Authorize]`, or reading a caller
  identity from a token claim.

### ADR-0013: The role-to-action matrix
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0013-role-to-action-matrix.md`
- **Summary**: The forty-cell role-to-action matrix over the ten endpoints: owner, sales manager
  and salesperson may create a lead and an operator may not; a sales manager may move a stage for
  their own team but not their own request; a salesperson and an operator read only their own
  roster entries. Closes **GR-012, GR-016, GR-017, GR-020, GR-021**.
- **Read when**: checking whether a role may call a route.

### ADR-0012: Ownership scope — the owner and the team
- **Status**: Decided
- **Date**: 2026-12-23
- **Path**: `docs/adr/0012-ownership-scope-owner-and-team.md`
- **Summary**: The `owner` sees every record; a manager's team is every employee whose nullable
  self-referencing `manager` column names that manager. Closes **GR-013, GR-014**.
- **Read when**: writing a scope query.

### ADR-0011: Sign-in is set up but not connected — **Superseded by ADR-0014**
- **Status**: Superseded by ADR-0014
- **Date**: 2026-12-22
- **Path**: `docs/adr/0011-auth-deferred.md`
- **Summary**: ASP.NET Core Identity and JWT bearer packages, `Auth/`, `JwtOptions`,
  `JwtTokenService`, `Roles`, `TokenClaims` and the `.env.example` keys are committed.
  `UseAuthentication`, `UseAuthorization`, `[Authorize]` and the sign-in endpoint are **not**.
  Every route is open and answers without a token, so all four developers can build every
  endpoint without waiting on GR-010, GR-011 or GR-012. No code may read a caller identity from a
  token claim until the connecting commit lands. §Build item 7 is unsatisfied until then — that
  is recorded, not hidden.
- **Read when**: adding an endpoint, writing an API test, or wiring the sign-in flow.

### ADR-0010: The assignment lock is a SERIALIZABLE transaction
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0010-serializable-assignment-lock.md`
- **Summary**: The transaction covers the whole assignment decision as one unit of work — read
  eligibility, count open leads, rank, write the owner, write the history row — and nothing else.
  No HTTP call and no unrelated query runs inside it, because SQL Server's range locks can
  escalate and deadlock when two writers touch overlapping ranges. A deadlock victim (error
  1205) answers `409` and nothing is written. The notice is written **after** the commit. Closes
  **GR-048**. **Its tests must run against SQL Server** — SQLite serialises writes, so a
  concurrency test on SQLite passes with no lock at all, and the test must fail when the
  isolation level is dropped.
- **Read when**: writing the lead-assignment transaction, the per-minute job's reassignment, or
  the concurrency tests.

### ADR-0009: Repository layout
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0009-repo-layout.md`
- **Summary**: Several apps each in its own folder — `src/api`, `src/web`, `e2e` — with tests in
  `src/tests/`. One API project, two test projects, one Angular app, one `e2e/` folder. Closes
  **GR-004**.
- **Read when**: creating the first folder of the application, writing `SUBMISSION.md`, or
  deciding where the Dockerfile and the compose file sit.

### ADR-0008: Stack and database
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0008-stack-and-database.md`
- **Summary**: .NET 10 minimal API, EF Core 10, SQL Server 2022 in Docker, Angular 22.3.4 front end
  served by nginx from the same origin, Playwright for browser tests. The database is SQL Server
  because it is EF Core's first-party provider, because `date` is a first-class type the roster,
  the leave counting and the report month boundaries depend on, and because the assignment lock
  is a SQL Server isolation level — so the database and the lock are answered together. The full
  reason is under **SRS-078** in `aidlc-docs/srs.md` §9. Closes **GR-001, GR-002, GR-003**.
- **Read when**: choosing the back end, the front end or the database; writing `SUBMISSION.md`;
  or deciding where the OpenAPI file, the migrations and the worker live.

### ADR-0007: Money is in taka (BDT) and shown with its sign
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0007-money-in-taka.md`
- **Summary**: Every amount is in taka and carries its sign; no amount is rendered without one.
  The ADR fixes the currency and the sign and **explicitly does not fix the numeric type or the
  rounding rule** — those stay open under **GR-057** and **GR-058**. The monthly target counts
  **won leads**, ruled 2026-12-22; the choice and its reason are in `aidlc-docs/srs.md` §11.
- **Read when**: storing or rendering a money amount, writing the targets screen, or summing won
  revenue.

### ADR-0006: The 2-working-hour deadline clock and the per-minute background job
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0006-two-working-hour-deadline-clock.md`
- **Summary**: The clock counts **shift hours on working days only**, judged in Dhaka time. A
  lead arriving 21:30 Thursday is due 11:30 Sunday, because Friday and Saturday are the weekend
  and only 10:00–16:00 and 16:00–22:00 on working days count. A per-minute job moves a lead past
  its deadline to the next eligible salesperson and tells the manager. **The scheduler mechanism
  is not decided — GR-009, GR-008.** The job takes the same lock as `POST /leads`.
- **Read when**: writing the deadline calculation, the per-minute background job, or the test
  that proves a lead moves on after 2 working hours.

### ADR-0005: Assignment eligibility, seniority gate, tie-break, and the waiting lead
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0005-assignment-eligibility-and-tie-break.md`
- **Summary**: Eligibility is three conditions that must **all** hold: rostered for the current
  shift, checked in, and not on approved leave. A lead of 100 pieces or more goes **only** to a
  senior salesperson — a filter, not a preference. Among eligible staff, fewest open leads wins;
  on a tie, the longest wait since the last lead. With nobody eligible the lead **waits**, the
  sales manager is told, and it is given out at the next check-in. There is no fallback to a
  checked-out person.
- **Read when**: writing the eligibility query, the assignee selection, the check-in handler that
  releases a waiting lead, or the notification on assignment.

### ADR-0004: A lead is assigned inside a lock; one owner per open lead
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0004-lead-assignment-inside-a-lock.md`
- **Summary**: Two leads arriving at the same moment must never both pick the fewest-open
  salesperson, and every open lead has exactly one owner. The ADR fixes the **rule**; its
  "Left open" section, which asked for the mechanism, was closed by **ADR-0010**. Read ADR-0010
  for the mechanism and ADR-0004 for the invariant.
- **Read when**: writing the lead-assignment transaction or the eligibility query.

### ADR-0003: Each user sees only their own records; a manager only their team's; anyone else's answer is 404
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0003-ownership-scope-and-404.md`
- **Summary**: Scope is per-user and per-manager-team, applied in the data-access layer and never
  in an endpoint, so a query that forgot its scope cannot be written outside it. A record outside
  scope answers **404, never 403** — the response must not reveal that the record exists.
  **What defines a manager's team is GR-014; whether the owner sees everything is GR-013.**
- **Read when**: writing a query that returns leads, customers, leave, attendance or targets, or
  writing the authorization check on any route.

### ADR-0002: Judge dates and deadlines in Dhaka time; store UTC, show in the company's zone
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0002-dhaka-time-for-judging.md`
- **Summary**: Every timestamp is stored in UTC. Every date decision — a deadline, a working
  day, a month boundary, a roster date — is judged against `Asia/Dhaka` (UTC+6). Display is in
  the company's zone. **Whether the shift times are Dhaka wall-clock or UTC instants is GR-027,
  still open.**
- **Read when**: storing a timestamp, choosing a column type, formatting a date on screen, or
  deciding which day a deadline falls on.

### ADR-0001: Working days only; Friday and Saturday are the weekend
- **Status**: Decided
- **Date**: 2026-12-22
- **Path**: `docs/adr/0001-working-days-and-weekend.md`
- **Summary**: Friday and Saturday are not working days; Sunday is. Leave is counted in working
  days, and the 2-working-hour deadline advances only through shift hours on working days. This
  is the project's own calendar, never a date library's default.
- **Read when**: counting leave days, computing the 2-working-hour lead deadline, or deciding
  whether a given date is a working day.

---

## The four that shape every slice

If a developer reads only four before writing code, these are they:

| ADR | Why it shapes everything |
|---|---|
| **0003** | Scope in the data-access layer, and 404 rather than 403. Every query, every endpoint, every test with two users. |
| **0002** + **0001** | UTC storage, Dhaka judging, Friday–Saturday weekend. Every timestamp, every date arithmetic, the deadline and the leave count. |
| **0010** | The lock. The key rule's transaction, the job, and the tests that must run on SQL Server. |
| **0014** | Auth is connected. The login identifier is the email address, and a caller identity comes from a token claim. (Replaces 0011, now superseded.) |

## What no ADR decides

`aidlc-docs/gap-register.md` holds every open question, 90 rows, **85 answered, 3 partially
answered, 2 still open** (GR-080, GR-088 — neither blocks code). A `Decided` ADR is a human ruling or a value the
brief states; an open `GR-nnn` is a blank. A blank is not permission to pick a value.
