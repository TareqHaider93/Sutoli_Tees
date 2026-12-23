---
last_updated: 2026-12-22T00:00:00Z
total_decisions: 11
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

### ADR-0011: Sign-in is set up but not connected
- **Status**: Decided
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
| **0011** | Auth is set up and not connected. Every endpoint is written open, and no code reads a caller identity from a claim. |

## What no ADR decides

`aidlc-docs/gap-register.md` holds every open question, 88 rows, 7 of them answered by the
2026-12-22 rulings and **81 still open**. A `Decided` ADR is a human ruling or a value the brief
states; an open `GR-nnn` is a blank. A blank is not permission to pick a value.
