# Software Requirements Specification — Sutoli Tees

BMAD agent: Architect

Project: Sutoli Tees (project-2, HR and CRM module). Document status: **draft for human review**.
Authoritative sources: `project-2-sutoli-tees.md` (the brief) and `instructions.md` (the module ruleset).

---

## 1. Purpose and scope

This SRS specifies the software requirements for the Sutoli Tees HR and CRM system. It covers the 12 requirements of the
brief, the elements of the brief's tech-spec table, the module's binding domain rules, and the module's build rules.

**Decision status of this document.** Human rulings were given on 2026-12-22 and 2026-12-23 and are held in
`docs/adr/0008` … `docs/adr/0025`. Every one of the 41 questions in §12 now carries its ruling in the Answer column,
transcribed from `aidlc-docs/gap-register.md`; OQ-06 is answered in part and the remainder of that row stays open.
`aidlc-docs/a2-answers.md` does not exist and is not created here. This document still chooses nothing on its own: where
a clause would need a value the brief and `instructions.md` do not state, the clause points at its ruling or at its open
question.

## 2. How to read a clause

Each clause carries:

- **Source** — the brief requirement number, or the `instructions.md` section and item that states it.
- **Verification** — one of `unit`, `integration`, `concurrency`, `manual`, `static`.

Clause identifiers `SRS-nnn` are stable; a clause is never renumbered, only superseded.

## 3. Business context (numbers taken verbatim from the brief)

| Fact | Value | Source |
|---|---|---|
| Largest orders | 100 to 500 tees, mixed sizes and colours | brief, opening |
| Sales staff | 5, of whom 2 are senior | brief, opening |
| Print operators | 6 | brief, opening |
| Shifts | 10:00–16:00 and 16:00–22:00 | brief, opening; brief req 8 |
| The incident | a 300-piece lead went to a salesperson on leave; the client waited six days and ordered elsewhere | brief, opening |
| Seniority threshold | a lead of 100 pieces or more | brief req 9 |
| Deadline clock | 2 working hours | brief req 11 |
| Worked clock example | 21:30 Thursday is due 11:30 Sunday | brief req 11 |
| Background job period | every minute | brief, tech specs |

No other quantity appears in this document.

---

## 4. Requirements — CRM (brief 1–4)

**SRS-001** The system stores customers and shows each customer's history.
Source: brief req 1. Verification: integration.

**SRS-002** A lead records its quantity, its sizes, its colours and its deadline.
Source: brief req 2. Verification: integration.

**SRS-003** A lead has exactly one stage at a time, from: new, contacted, quotation, won, lost.
Source: brief req 3. Verification: unit.

**SRS-004** A lead in stage `lost` carries a reason. A lead cannot be set to `lost` without one.
Source: brief req 3; `instructions.md` §Every HR and CRM project item 6. Verification: integration.

**SRS-005** A report gives, per salesperson, the count of won leads, open leads and lost leads.
Source: brief req 4. Verification: integration.

**SRS-006** The same report gives, per lead, how fast it was first contacted.
Source: brief req 4. Verification: unit.
Open: the unit and the start point of "how fast" are undefined — see OQ-33.

---

## 5. Requirements — HR (brief 5–8)

**SRS-007** The system stores employees with their role, their seniority and their login.
Source: brief req 5. Verification: integration.

**SRS-008** An employee can request leave, and leave can be approved.
Source: brief req 6. Verification: integration.

**SRS-009** Leave is counted in working days. Friday and Saturday are not working days.
Source: brief req 6; `instructions.md` §Every HR and CRM project item 1. Verification: unit.

**SRS-010** An employee can check in.
Source: brief req 7. Verification: integration.

**SRS-011** An employee can check out.
Source: brief req 7. Verification: integration.

**SRS-012** The system knows the two shifts, 10:00–16:00 and 16:00–22:00.
Source: brief req 8; brief opening. Verification: unit.

**SRS-013** The system holds a weekly roster stating who works which day and which shift.
Source: brief req 8. Verification: integration.

**SRS-014** The roster refuses a person who is on approved leave. The refusal is a rejection, not a warning.
Source: brief req 8. Verification: integration.

**SRS-015** The roster refuses a person placed in two shifts at the same time. The refusal is a rejection, not a warning.
Source: brief req 8. Verification: integration.
Open: the two shifts do not overlap in the brief's times, so the exact meaning of "two shifts at the same time" is
undefined — see OQ-19.

---

## 6. Requirements — HR and CRM together (brief 9–12)

**SRS-016** A new lead is assigned only to a salesperson who is rostered for the current shift, is checked in, and is
not on approved leave. All three conditions must hold.
Source: brief req 9. Verification: integration.

**SRS-017** A lead of 100 pieces or more is assigned only to a senior salesperson.
Source: brief req 9. Verification: unit.

**SRS-018** Among the eligible salespeople, the one with the fewest open leads receives the lead.
Source: brief req 9. Verification: unit.

**SRS-019** On a tie in open-lead count, the one who has waited longest since their last lead receives it.
Source: brief req 9. Verification: unit.

**SRS-020** The salesperson who receives a lead gets an in-app notice.
Source: brief req 9. Verification: manual.
Open: the notice mechanism is unchosen — see OQ-07.

**SRS-021** If nobody eligible is checked in, the lead waits. It is not assigned to an ineligible person.
Source: brief req 10. Verification: integration.

**SRS-022** When a lead waits, the sales manager gets an in-app notice.
Source: brief req 10. Verification: manual.
Open: the notice mechanism is unchosen — see OQ-07. Whether "the sales manager" is the `sales manager` role — see OQ-17.

**SRS-023** A waiting lead is given out at the next check-in.
Source: brief req 10. Verification: integration.
Open: what happens when two check-ins race for one waiting lead — see OQ-22.

**SRS-024** A salesperson who has checked out counts as away, even if their shift has not ended.
Source: brief req 10. Verification: unit.

**SRS-025** A lead not moved to `contacted` within 2 working hours goes to the next eligible salesperson.
Source: brief req 11. Verification: integration.
Open: whether the clock starts at lead creation or at assignment — see OQ-15. What "next eligible" means when the next
person is also unavailable — see OQ-21.

**SRS-026** When a lead moves on past its deadline, the manager is told.
Source: brief req 11. Verification: integration.

**SRS-027** The deadline clock counts only shift hours on working days.
Source: brief req 11. Verification: unit.

**SRS-028** Worked example: a lead arriving at 21:30 on a Thursday is due at 11:30 on Sunday.
Source: brief req 11. Verification: unit.

**SRS-029** Each salesperson has a monthly target held on their employee record.
Source: brief req 12. Verification: integration.

**SRS-030** A salesperson can see their won revenue against their target at any time.
Source: brief req 12. Verification: integration.
Open: where a lead's money amount is recorded — brief req 2 lists quantity, sizes, colours and deadline, and no amount;
see OQ-18. Whether the target counts won leads or confirmed orders — see §11.

---

## 7. Tech-spec elements (brief, tech specs table)

The brief states the table is "a starting point: change them if your design needs to, and say why in the SRS". No design
exists yet, so **this SRS changes nothing in the table**. Any later change must be recorded here with its reason.

### 7.1 Roles (4)

**SRS-031** The system has the role `owner`.
Source: brief, tech specs. Verification: integration.

**SRS-032** The system has the role `sales manager`.
Source: brief, tech specs. Verification: integration.

**SRS-033** The system has the role `salesperson`.
Source: brief, tech specs. Verification: integration.

**SRS-034** The system has the role `operator`.
Source: brief, tech specs. Verification: integration.

**SRS-035** Each role is allowed only its own actions, and every route is checked on the server.
Source: `instructions.md` §Build item 7. Verification: integration.
Open: which actions each role may take is not enumerated in the brief — see OQ-25 and OQ-26.

### 7.2 Main tables (10)

**SRS-036** Table `customers` holds the customer records of SRS-001.
Source: brief, tech specs. Verification: static.

**SRS-037** Table `leads` holds the leads of SRS-002 and SRS-003.
Source: brief, tech specs. Verification: static.

**SRS-038** Table `lead_owner_history` holds the record of who owned a lead and when it changed.
Source: brief, tech specs; `instructions.md` §Build item 11. Verification: static.

**SRS-039** Table `employees` holds the employee records of SRS-007.
Source: brief, tech specs. Verification: static.

**SRS-040** Table `shifts` holds the shifts of SRS-012.
Source: brief, tech specs. Verification: static.

**SRS-041** Table `roster_entries` holds the roster of SRS-013.
Source: brief, tech specs. Verification: static.

**SRS-042** Table `leave_requests` holds the leave of SRS-008.
Source: brief, tech specs. Verification: static.

**SRS-043** Table `attendance` holds the check-in and check-out records of SRS-010 and SRS-011.
Source: brief, tech specs. Verification: static.

**SRS-044** Table `targets` holds the monthly targets of SRS-029.
Source: brief, tech specs. Verification: static.
Note: brief req 12 says the target sits on the employee record, while the tech-spec table names a `targets` table. Both
are stated; how they reconcile is open — see OQ-20.

**SRS-045** Table `notifications` holds the in-app notices of SRS-020 and SRS-022.
Source: brief, tech specs. Verification: static.

No column, key or index is named in this SRS. Column design is open — see OQ-34.

### 7.3 Key endpoints

The brief lists **ten** key endpoints. They are specified here exactly as written, with no version prefix and no base
path added.

**SRS-046** `POST /leads` creates a lead and runs the assignment of SRS-016 to SRS-021.
Source: brief, tech specs. Verification: integration.

**SRS-047** `PATCH /leads/{id}/stage` moves a lead to a stage of SRS-003.
Source: brief, tech specs. Verification: integration.

**SRS-048** `POST /leave-requests` creates a leave request.
Source: brief, tech specs. Verification: integration.

**SRS-049** `POST /leave-requests/{id}/approve` approves a leave request.
Source: brief, tech specs. Verification: integration.

**SRS-050** `POST /attendance/check-in` records a check-in.
Source: brief, tech specs. Verification: integration.

**SRS-051** `POST /attendance/check-out` records a check-out.
Source: brief, tech specs. Verification: integration.

**SRS-052** `GET /roster?week=` returns the roster for a week.
Source: brief, tech specs. Verification: integration.
Open: the value format and the default of `week=` — see OQ-16.

**SRS-053** `POST /roster-entries` adds a roster entry, subject to SRS-014 and SRS-015.
Source: brief, tech specs. Verification: integration.

**SRS-054** `GET /targets/me` returns the caller's target and their won revenue against it.
Source: brief, tech specs; brief req 12. Verification: integration.

**SRS-055** `GET /reports/leads?month=` returns the report of SRS-005 and SRS-006 for a month.
Source: brief, tech specs. Verification: integration.
Open: the value format and the default of `month=` — see OQ-16.

Open: the brief's table lists no endpoint for customers, employees or notifications. Whether more endpoints are needed
is a design decision — see OQ-35.

### 7.4 Background job

**SRS-056** A background job runs every minute.
Source: brief, tech specs. Verification: integration.

**SRS-057** The job moves leads that are past their 2-working-hour deadline, per SRS-025 and SRS-026. The job, not a
request handler, is what clears a stale lead.
Source: brief, tech specs; brief req 11. Verification: integration.
Open: the scheduling mechanism is unchosen — see OQ-27.

### 7.5 Key checks

**SRS-058** A lead is assigned inside a lock.
Source: brief, tech specs, key checks. Verification: concurrency.

**SRS-059** Two leads arriving at the same moment never break the fewest-open rule of SRS-018.
Source: brief, tech specs, key checks. Verification: concurrency.

**SRS-060** Every open lead has exactly one owner.
Source: brief, tech specs, key checks. Verification: concurrency.
The lock is a `SERIALIZABLE` transaction — `docs/adr/0010-serializable-assignment-lock.md`, ruled by a human on 2026-12-22, closing OQ-14 and GR-048.

---

## 8. Binding domain rules (`instructions.md` §Every HR and CRM project, items 1–7)

These hold in every project of the module. They are not choices.

**SRS-061** Working days are counted only. Friday and Saturday are the weekend.
Source: `instructions.md` §Every HR and CRM project item 1. Verification: unit. ADR 0001.

**SRS-062** Dates and deadlines are judged in Dhaka time (UTC+6).
Source: `instructions.md` §Every HR and CRM project item 2. Verification: unit. ADR 0002.

**SRS-063** Each user sees only their own records; a manager sees only their team's.
Source: `instructions.md` §Every HR and CRM project item 3. Verification: integration. ADR 0003.

**SRS-064** A request for anyone else's record is answered 404.
Source: `instructions.md` §Every HR and CRM project item 3. Verification: integration. ADR 0003.
Open: 404 is stated here, while §Build item 8 also lists 403 among the valid codes — see OQ-23.

**SRS-065** Names, letters and searches work in Bangla as well as English, from saving to printing.
Source: `instructions.md` §Every HR and CRM project item 4. Verification: manual.
Open: the scope of Bangla support — see OQ-29.

**SRS-066** Only approved leave counts.
Source: `instructions.md` §Every HR and CRM project item 5. Verification: unit.

**SRS-067** Leave that is pending, refused or cancelled never makes a person absent.
Source: `instructions.md` §Every HR and CRM project item 5. Verification: unit.

**SRS-068** Every open lead has one owner and a next follow-up date.
Source: `instructions.md` §Every HR and CRM project item 6. Verification: integration.
Open: the definition of "next follow-up date" and who sets it — see OQ-08.

**SRS-069** A lost lead has a reason.
Source: `instructions.md` §Every HR and CRM project item 6. Verification: integration.

**SRS-070** Money is in taka (BDT) and is shown with its sign.
Source: `instructions.md` §Every HR and CRM project item 7. Verification: manual. ADR 0007.
Open: the numeric type and the rounding rule — see OQ-24.

---

## 9. Build rules (`instructions.md` §Build, items 1–12)

**SRS-071** A back end exposes a REST API.
Source: `instructions.md` §Build item 1. Verification: static.

**SRS-072** The back end commits its OpenAPI file, named `openapi`, `swagger` or `api-docs`, with extension `.yaml`,
`.yml` or `.json`, at most four folders deep, matching every endpoint the code has.
Source: `instructions.md` §Build item 1. Verification: static.

**SRS-073** The API docs are served from the running app.
Source: `instructions.md` §Build item 2. Verification: manual.

**SRS-074** An API-client collection is committed. It is a Bruno collection at `docs/api/bruno/`, not a Postman one: the trainer's ruleset names Postman, and the user ruled on 2026-12-24 to use Bruno instead. The 26 requests and three environment files carry the same content the Postman collection would.
Source: `instructions.md` §Build item 2. Verification: static.

**SRS-075** One environment file is committed each for local, staging and production.
Source: `instructions.md` §Build item 2. Verification: static.

**SRS-076** The Bruno files use variables for the base URL and the tokens, and hold no real secret.
Source: `instructions.md` §Build item 2. Verification: static.

**SRS-077** The README explains all of them.
Source: `instructions.md` §Build item 2. Verification: static.

**SRS-078** The database is chosen from what the stack supports well, and the reason is written in this SRS.
Source: `instructions.md` §Build item 3. Verification: static.

**Status: satisfied 2026-12-22, by human ruling.** The choice is **SQL Server 2022 in Docker**, ruled in
`docs/adr/0008-stack-and-database.md`, which closes OQ-02 and GR-003. The reason §Build item 3 asks for, written here
because this clause is the one that requires it:

1. **It is the database this stack supports best.** EF Core's SQL Server provider is the reference provider — the
   first-party one, tested against every EF Core release, and the one whose migrations, `date` and `datetimeoffset`
   mappings, and concurrency behaviour are documented as supported rather than as best-effort.
2. **`date` is a first-class type.** The roster is a week of dates, leave is counted in whole days, and the report and
   target months are month boundaries. A database with a real `date` type stores those as dates; one without invites
   the off-by-one that the worked example of requirement 11 — 21:30 Thursday due 11:30 Sunday — exists to expose.
3. **The assignment lock is a SQL Server isolation level.** [ADR 0010](../docs/adr/0010-serializable-assignment-lock.md)
   rules the lock to be one `SERIALIZABLE` transaction, whose range locks and deadlock behaviour are SQL Server's. A
   database that serialises writes at the file level, such as SQLite, would let that lock's own test pass with the
   isolation level dropped — the database choice and the lock mechanism are therefore answered together.
4. **It runs in Docker with one command.** `mcr.microsoft.com/mssql/server:2022-latest` is the compose `db` service,
   health-checked, so §Build item 5's single `docker compose up` starts the database with no install on the host.

This clause is the record §Build item 3 demands. `docs/adr/0008-stack-and-database.md` carries the same choice with the
alternatives that were rejected.

**SRS-079** The database schema is created with migrations.
Source: `instructions.md` §Build item 4. Verification: static.

**SRS-080** Invented seed data is loaded so the app can be tried at once.
Source: `instructions.md` §Build item 4. Verification: integration.
Open: the seed volumes — see OQ-11.

**SRS-081** The whole system starts with one command: `docker compose up`.
Source: `instructions.md` §Build item 5. Verification: manual.

**SRS-082** The Dockerfile and the compose file build and start the back end, the front end, the database and any
worker.
Source: `instructions.md` §Build item 5. Verification: manual.

**SRS-083** `.env.example` is committed with every setting.
Source: `instructions.md` §Build item 6. Verification: static.

**SRS-084** `.env`, a password, a key or a token is never committed. Old commits are scanned too.
Source: `instructions.md` §Build item 6. Verification: static.

**SRS-085** There is sign-in for every role.
Source: `instructions.md` §Build item 7. Verification: integration.
Open: the authentication mechanism — see OQ-06.

**SRS-086** Passwords are stored hashed.
Source: `instructions.md` §Build item 7. Verification: static.
Open: the hashing algorithm — see OQ-06.

**SRS-087** Every route is checked on the server.
Source: `instructions.md` §Build item 7. Verification: integration.

**SRS-088** Every input is checked on the server.
Source: `instructions.md` §Build item 8. Verification: integration.

**SRS-089** A bad input is answered 422, naming the bad fields.
Source: `instructions.md` §Build item 8. Verification: integration.

**SRS-090** The other valid answers are 401, 403, 404 and 409.
Source: `instructions.md` §Build item 8. Verification: integration.

**SRS-091** The API never answers with a crash or a stack trace.
Source: `instructions.md` §Build item 8. Verification: integration.

**SRS-092** Lists that can grow are paged.
Source: `instructions.md` §Build item 9. Verification: integration.
Open: the page size and its default — see OQ-30.

**SRS-093** Lists can be sorted or filtered as the brief asks.
Source: `instructions.md` §Build item 9. Verification: integration.

**SRS-094** Times are stored in UTC.
Source: `instructions.md` §Build item 10. Verification: static. ADR 0002.

**SRS-095** Times are shown in the company's time zone.
Source: `instructions.md` §Build item 10. Verification: manual. ADR 0002.
Open: whether "the company's time zone" is Dhaka — see OQ-05.

**SRS-096** Logs never hold passwords, tokens or personal data.
Source: `instructions.md` §Build item 11. Verification: static.

**SRS-097** Key changes — who moved a lead, who overrode a warning — are kept in a history.
Source: `instructions.md` §Build item 11. Verification: integration.

**SRS-098** The starter's `.gitignore` is kept and covers `.env` and every AI tool folder.
Source: `instructions.md` §Build item 12. Verification: static.

**SRS-099** A `.dockerignore` sits beside each Dockerfile and covers `.git` and `.env`.
Source: `instructions.md` §Build item 12. Verification: static.

---

## 10. Verification standards (`instructions.md` §Test, §Code and Git, §Hand in)

These are the standards the verification methods above are held to.

**SRS-100** Every acceptance criterion and edge case has at least one test, named after it.
Source: `instructions.md` §Test item 1. Verification: static.

**SRS-101** Unit tests cover each business rule in the code, away from the database and the network.
Source: `instructions.md` §Test item 2. Verification: static.

**SRS-102** API tests call each endpoint once with good input and once with bad, and check the status code and the body.
Source: `instructions.md` §Test item 3. Verification: static.

**SRS-103** The test command writes a coverage report for each part. Targets: API 80%, web 65%.
Source: `instructions.md` §Test item 8. Verification: static.

**SRS-104** Before hand-in every test passes and the linter reports no errors.
Source: `instructions.md` §Test item 8. Verification: static.

**SRS-105** Each function's complexity is 15 or less, and under 5% of the code is duplicated.
Source: `instructions.md` §Code and Git item 3. Verification: static.

**SRS-106** No linter rule is switched off to hide a warning.
Source: `instructions.md` §Code and Git item 4. Verification: static.

**SRS-107** Packages with no known high or critical security hole are used, and the lock file is committed.
Source: `instructions.md` §Code and Git item 7. Verification: static.

**SRS-108** The README has at least 150 words and three headings — Setup, Usage (or Run) and Test — each with its exact
commands, and names the seeded users per role and where the API docs and the Bruno files are.
Source: `instructions.md` §Hand in item 1. Verification: static.

**SRS-109** There are at least 8 user stories, each with a Given / When / Then criterion.
Source: `instructions.md` §Plan before code item 2. Verification: static.

---

## 11. `You decide` — the brief's one item

**The item.** "Whether the target counts won leads or confirmed orders." Source: brief, §You decide.

**Required by.** `instructions.md` §Plan before code item 6: "Where the paper says 'You decide', choose, then write the
choice and the reason in your SRS."

**Status: DECIDED on 2026-12-22, by a human ruling.** This closes GR-072.

### The choice

**The monthly target counts won leads — not confirmed orders.** It measures the money amount of leads in the `won`
stage, in taka (BDT) per MR-7, counted within the target month.

### The reason

`instructions.md` §Plan before code item 6 requires the choice **and its reason** in this document. The reason is
threefold, and each part is drawn from the two sources rather than from preference:

1. **The brief names no order concept.** Requirement 12 says each salesperson "sees their **won revenue** against it" —
   the only sentence in the brief that describes what a target is compared against, and it says *won revenue*, not
   *confirmed orders*.
2. **A confirmed order would need a table the brief does not name.** The tech-spec table lists exactly ten tables:
   `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`, `roster_entries`, `leave_requests`,
   `attendance`, `targets`, `notifications`. There is no orders table and no order endpoint among the ten key endpoints.
   "Confirmed orders" therefore has nowhere to live in the starting design without adding an eleventh table.
3. **The brief excludes the machinery an order implies.** §Not in this project lists point of sale, stock, online shop,
   accounting and commissions. A confirmed order is a commitment to deliver and to be paid — the domain object those
   five excluded areas exist to manage. Building one would pull excluded scope into the project.

Choosing won leads keeps the target on the five stages the brief already fixes (`new`, `contacted`, `quotation`, `won`,
`lost`) and adds no table, no endpoint and no excluded scope.

### What this unblocks

SRS-030 can now be implemented, and `GET /targets/me` (SRS-054) has a defined measure.

### What this choice does not settle

Two questions survive it, and both are still open:

- **Which month a lead is counted in** — the month it was won, or the month of its deadline. This is **GR-029** /
  **GR-030**, the report and target month boundary. The choice above settles *what* is counted, not *when*.
- **What a lead's money amount is.** Brief requirement 2 lists quantity, sizes, colours and deadline and no amount.
  This is **OQ-18**, and it is unanswered. `GET /targets/me` cannot return a number until it is.

---

## 12. Open questions

Every question below is answered in the Answer column from a human ruling, or from a ruling the agent made under the
user authorisation of 2026-12-23; each cell names the date and the document that holds it. `aidlc-docs/a2-answers.md` is
not created here and remains the human's record. OQ-06 is answered in part — the lockout duration, the hashing algorithm
and the token lifetime are still open.

| ID | Question | Answer |
|---|---|---|
| OQ-01 | Which permitted back-end stack? Permitted names: node (express, nestjs), dotnet (asp.net, c#), php (laravel, symfony), go, rust, python (django, flask, fastapi), java (spring-boot), kotlin. Source: `instructions.md` §Hand in. ADR 0008. | **.NET 10 minimal API with Entity Framework Core.** `docs/adr/0008-stack-and-database.md`. Closes GR-001. |
| OQ-02 | Which database, and why? Source: `instructions.md` §Build item 3. | **SQL Server 2022 in Docker.** The reason §Build item 3 demands is written under SRS-078 in §9 of this SRS. `docs/adr/0008-stack-and-database.md`. Closes GR-003. |
| OQ-03 | Which permitted web front end? Permitted names: react (nextjs), vue (nuxt), angular, static (html). Source: `instructions.md` §Hand in. | **Angular.** `docs/adr/0008-stack-and-database.md`. Closes GR-002. |
| OQ-04 | One app at the repo root, or several apps each in its own folder? Source: `instructions.md` §Before you start item 3, §Hand in. ADR 0009. | **Several apps, each in its own folder** — `src/api` (dotnet), `src/web` (angular), `e2e` (playwright). `docs/adr/0009-repo-layout.md`. Closes GR-004. |
| OQ-05 | Storage and display zones. §Build item 10 fixes UTC storage and display in "the company's time zone"; §Every HR and CRM project item 2 fixes Dhaka (UTC+6) for judging dates and deadlines. Open: (a) is the company's display zone Dhaka? (b) are the shift times 10:00–16:00 and 16:00–22:00 stored as local wall-clock times or as UTC instants? (c) is any column stored outside UTC? | **Answered 2026-12-23.** The display zone is Asia/Dhaka and a shift is stored as a UTC instant (10:00–16:00 Dhaka is 04:00–10:00 UTC). `docs/adr/0016-time-zones-and-the-calendar.md` Closes GR-027. |
| OQ-06 | Authentication: the mechanism, the session or token shape, the hashing algorithm, the password policy, and the lockout rule. §Build item 7 fixes only "sign-in for every role, passwords hashed, server-side route checks". | **Answered in part 2026-12-23.** The password policy and the failed-attempt count already in `Program.cs` are ratified; the mechanism stays JWT bearer. The lockout duration, the hashing algorithm and the token lifetime are still open. `docs/adr/0014-sign-in-connected.md` Closes GR-010 in part; the remainder stays open. |
| OQ-07 | The in-app notification mechanism: how a notice is stored, delivered and read, and whether it is polled or pushed. The brief says "in-app notice" and names a `notifications` table, nothing more. | **Answered 2026-12-23.** One `notifications` row per recipient: `id`, `employee_id`, `lead_id` nullable, `kind`, `body`, `created_at`, `read_at` nullable. A manager notice writes one row per sales manager. The client pulls on load; no push, no polling. Marking read sets `read_at`; no delete. `docs/adr/0020-notices-history-and-follow-up.md` Closes GR-053. |
| OQ-08 | The definition of "next follow-up date": what it means, who sets it, whether it is required on every open lead, and what happens when it passes. Source: `instructions.md` §Every HR and CRM project item 6. | **Answered 2026-12-23.** `leads.next_follow_up_date` is a nullable calendar date set by the salesperson, not required, no default. When it passes with the lead still open a manager notice is written (GR-053). `docs/adr/0020-notices-history-and-follow-up.md` Closes GR-067. |
| OQ-09 | The roster week boundary: which day a roster week starts on, and how `week=` maps onto it. | **Answered 2026-12-23.** The roster week is the ISO week, Monday 00:00 to Sunday 23:59 Dhaka, identified by its ISO week number. `docs/adr/0016-time-zones-and-the-calendar.md` Closes GR-028. |
| OQ-10 | The report and target month boundary: which zone decides the month, and whether a lead is counted in the month it was won or the month of its deadline. | **Answered 2026-12-23.** A lead counts in the calendar month, in Asia/Dhaka, in which its stage last changed. `docs/adr/0019-money-targets-and-reports.md` Closes GR-029. |
| OQ-11 | The seed data volumes: how many users per role, customers, leads, roster entries, leave requests and attendance records. §Build item 4 asks for invented seed data and gives no volume. | **Answered 2026-12-23.** Demo-shaped fictional seed: 1 owner, 1 sales manager, 5 salespeople (2 senior), 6 operators, and a lead/roster/leave/attendance set that replays the demo. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-078. |
| OQ-12 | A duplicate submission — for example a second check-in, or a second identical roster entry — is answered 409 or 422? §Build item 8 lists both as valid and does not say which applies to a duplicate. | **Answered 2026-12-23.** 409. A second check-in while already checked in, and a second identical roster entry, are duplicates of something the server already has. A rule violation is 422 instead, so the two stay distinguishable. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-052. |
| OQ-13 | When a lead cannot be assigned because nobody is eligible, what does `POST /leads` answer? The brief says the lead waits (SRS-021); it does not give the status code. | **Answered 2026-12-23.** 201 Created. The lead is stored with no owner, the body says it is waiting, and the manager's notice is written in the same transaction. `docs/adr/0017-the-assignment-engine.md` Closes GR-049. |
| OQ-14 | The concurrency-token shape for the assignment lock of SRS-058: `rowversion`, `UPDLOCK`, serializable isolation, or another mechanism. The brief names the requirement, not the mechanism. ADR 0004. | **Answered 2026-12-22 by a human ruling.** The lock is a `SERIALIZABLE` transaction covering the whole decision — read eligibility, count open leads, rank, write the owner, write the history row — and nothing else. A deadlock victim (error 1205) answers 409. `docs/adr/0010-serializable-assignment-lock.md`; closes GR-048. |
| OQ-15 | Does the 2-working-hour clock of SRS-025 start at lead creation or at assignment? | **Answered 2026-12-23.** The clock starts at assignment and restarts from zero on every reassignment; a waiting lead consumes nobody's two hours. `docs/adr/0017-the-assignment-engine.md` Closes GR-036. |
| OQ-16 | The value format and the default of the `week=` and `month=` query parameters of SRS-052 and SRS-055. | **Answered 2026-12-23.** `week=` is `yyyy-MM-dd` and must be a Monday, `month=` is `yyyy-MM`; both default to now in Dhaka, and a malformed or non-Monday value is 422 naming the field. `docs/adr/0016-time-zones-and-the-calendar.md` Closes GR-030. |
| OQ-17 | Is "the sales manager" of brief req 10 and 11 the `sales manager` role of the tech-spec table, and is there exactly one such person? | **Answered 2026-12-23.** Exactly one `owner` role holder and any number of `sales manager` role holders. "The sales manager" of requirements 10 and 11 means every holder of the role, and a manager notice is addressed to all of them. ADR 0012's nullable `manager` column already supports this. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-022. |
| OQ-18 | Where is a lead's money amount recorded? Brief req 2 lists quantity, sizes, colours and deadline; brief req 12 needs won revenue; the tech-spec table names no amount column. | **Answered 2026-12-23.** `leads.amount` is nullable while the lead is open and must be present before the stage becomes `won`; a move to `won` with no amount is 422 naming `amount`. A `lost` lead carries no amount requirement. `docs/adr/0019-money-targets-and-reports.md` Closes GR-056. |
| OQ-19 | What does "a person in two shifts at the same time" (SRS-015) mean, given that 10:00–16:00 and 16:00–22:00 do not overlap? Same day in both shifts, or overlapping shift definitions? | **Answered 2026-12-23.** The roster refuses a second entry for the same person on the same day, whatever the shift: one shift per person per day. An instant-overlap test could never fire with the two shifts the brief defines. `docs/adr/0017-the-assignment-engine.md` Closes GR-044. |
| OQ-20 | How do brief req 12 ("a monthly target on their employee record") and the tech-spec table's `targets` table reconcile — a column on `employees`, a row in `targets`, or both? | **Answered 2026-12-23.** The `targets` table, one row per salesperson per calendar month: `employee_id`, `month` (`yyyy-MM`), `amount`. No target column on `employees`. `docs/adr/0019-money-targets-and-reports.md` Closes GR-060. |
| OQ-21 | What does "next eligible" (SRS-025) mean when the next person is also unavailable, and does the lead wait, escalate, or repeat the cycle? | **Answered 2026-12-23.** The same eligibility and fewest-open ordering, minus the person who just lost the lead, who is told; if nobody else is eligible the lead waits with no owner and the manager is told. `docs/adr/0017-the-assignment-engine.md` Closes GR-037. |
| OQ-22 | What happens when two check-ins race for one waiting lead (SRS-023)? | **Answered 2026-12-23.** ADR 0010's SERIALIZABLE transaction serialises the two check-ins; one runs to completion, then the other. No separate rule. `docs/adr/0017-the-assignment-engine.md` Closes GR-050. |
| OQ-23 | For a record that exists but belongs to another user, is the answer 404 (§Every HR and CRM project item 3) or 403 (§Build item 8 lists it as valid)? ADR 0003. | **Answered 2026-12-23.** **404**. A record outside the caller's scope and a record that does not exist answer identically. `instructions.md` §Every HR and CRM project item 3 states it for this case; §Build item 8's list is the set of valid codes, not a ruling that 403 applies. A role that may not call the route at all answers 403, and a caller with no credential answers 401. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-015. |
| OQ-24 | The numeric type for money and the rounding rule. The brief and `instructions.md` state only "taka (BDT), shown with its sign". ADR 0007. | **Answered 2026-12-23.** Every money column is `decimal(18,2)`, and any rounding of a computed money value uses banker's rounding (`MidpointRounding.ToEven`). No float. `docs/adr/0019-money-targets-and-reports.md` Closes GR-057. |
| OQ-25 | Which actions may each of the four roles take? The brief names the roles and §Build item 7 requires per-role restriction, but no role-to-action matrix is given. | **Answered 2026-12-23.** A forty-cell role-to-action matrix over the ten endpoints. `docs/adr/0013-role-to-action-matrix.md` Closes GR-012. |
| OQ-26 | Does the `owner` role see every record, or is the ownership scope of SRS-063 applied to the owner too? | **Answered 2026-12-23.** The `owner` role sees every record; the scope filter exempts the owner. `docs/adr/0012-ownership-scope-owner-and-team.md` Closes GR-013. |
| OQ-27 | The scheduling mechanism for the per-minute background job of SRS-056. | **Answered 2026-12-23.** A .NET `PeriodicTimer` with a one-minute period; everything runs under one `docker compose up`. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-009. |
| OQ-28 | What makes a salesperson senior — a flag, a role, a seniority field? Brief req 5 names "seniority"; nothing defines its values. | **Answered 2026-12-23.** A boolean seniority flag on `employees`, meaningful only for salespeople; the 100-piece gate reads `role = salesperson AND isSenior`. `docs/adr/0015-keys-seniority-and-customer-notes.md` Closes GR-023. |
| OQ-29 | The scope of Bangla support (SRS-065): which fields accept Bangla, how search matches across scripts, and what "printing" covers in this system. | **Answered 2026-12-23.** Every free-text field accepts Bangla and English; search follows bolt 002's collation; printing is the browser's print of a page. `docs/adr/0021-the-api-surface-stage-transitions-and-language.md` Closes GR-068. |
| OQ-30 | The page size, its default and its maximum for the paged lists of SRS-092. | **Answered 2026-12-23.** Page size answered by Kashfia: **default 20, maximum 100**, clamped (the shared `PageQuery`, `memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md`); the default sort (leads: earliest deadline first; `quantity` largest first is the other option), the default filters (none) and which lists are paged (`GET /leads` paged; the report's `firstContacts` and the roster's week are not) are in `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md`, decided by the agent under the user authorisation of 2026-12-23. Closes GR-079. |
| OQ-31 | Does approving leave reassign that person's open leads? The brief does not say. The worked example in `instructions.md` §Plan before code item 1 is an illustration for another project and is not a rule here. | **Answered 2026-12-23.** No. Approving leave reassigns nothing; the eligibility query simply stops picking the person while the approved leave covers the current shift. `docs/adr/0017-the-assignment-engine.md` Closes GR-040. |
| OQ-32 | Does a check-in require a roster entry for a shift that is currently running, and what happens at a shift boundary? | **Answered 2026-12-23.** Check-in requires a roster entry for a shift whose UTC interval contains the moment of the call; without one, 422 naming the employee field with code `not_rostered_now`. A missed check-out is closed by the per-minute job at shift end (ADR 0016). Attendance is never corrected after the fact. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-034. |
| OQ-33 | The unit and the start point of "how fast each lead was first contacted" (SRS-006): from creation or from assignment, to first move to `contacted`, in hours or in working hours? | **Answered 2026-12-23.** From assignment to `first_contacted_at`, in working hours (ADR 0006's clock). A lead that waited before assignment starts at assignment. `docs/adr/0019-money-targets-and-reports.md` Closes GR-071. |
| OQ-34 | The column, key and index design of the ten main tables. This SRS names tables only, because the brief names tables only. | **Answered 2026-12-23.** Every table's primary key and every foreign key is a GUID, and the columns of `customer_notes` are named (`docs/adr/0015-keys-seniority-and-customer-notes.md`); the remaining column, index, nullability and constraint design — the lead's moment columns, the two `leads` indexes, the `notifications` table and the `targets` table — is in `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md`, decided by the agent under the user authorisation of 2026-12-23. Closes GR-054. |
| OQ-35 | Are the ten key endpoints of §7.3 the complete API, or does the design add endpoints for customers, employees and notifications? The brief says the table is a starting point. | **Answered 2026-12-23.** The ten endpoints the brief lists, plus `GET /health`. No customer, employee or notification endpoint. Guard rule 2 is unchanged. `docs/adr/0021-the-api-surface-stage-transitions-and-language.md` Closes GR-066. |
| OQ-36 | Is the lead `deadline` of SRS-002 a date or a date-time, and in which zone is it judged? | **Answered 2026-12-23 by Kashfia.** The deadline is a **calendar date** (`leads.deadline` `date`), judged in Asia/Dhaka. `memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md` Closes GR-031. |
| OQ-37 | Which lead stages count as "open" for the fewest-open-leads comparison of SRS-018 and for the one-owner rule of SRS-060? | **Answered 2026-12-23.** A lead is open while its stage is `new`, `contacted` or `quotation`, and closed at `won` or `lost`. `docs/adr/0017-the-assignment-engine.md` Closes GR-035. |
| OQ-38 | Does `lead_owner_history` record the reason for each ownership change, and is the reason required? | **Answered 2026-12-23.** `lead_owner_history` stores the new owner and the moment only — what bolt 002's `OwnershipChange` already stores. No reason column, no previous-owner column. `docs/adr/0020-notices-history-and-follow-up.md` Closes GR-061. |
| OQ-39 | Is there a maximum or a validation rule on a lead's quantity? The brief states 100 to 500 pieces as the typical order and 100 pieces as the seniority threshold, and no bound. | **Answered 2026-12-23.** A whole number of 1 or more, with no maximum. The brief's 100–500 is a typical order and 100 is a threshold, not a bound. `docs/adr/0017-the-assignment-engine.md` Closes GR-046. |
| OQ-40 | Who may create a lead, and may a salesperson create a lead that is then assigned to someone else? | **Answered 2026-12-23.** Owner, sales manager and salesperson may create a lead; an operator may not. Creating a lead does not make the creator its owner. `docs/adr/0013-role-to-action-matrix.md` Closes GR-016. |
| OQ-41 | The tie-break "waited longest since their last lead" (SRS-019): what is the wait measured from when a salesperson has never held a lead, and does it read the lead's arrival time or its assignment time? | **Answered 2026-12-23.** Measured from the `created_at` of the lead that salesperson most recently received; a salesperson who has never held a lead is treated as having waited longest. `docs/adr/0017-the-assignment-engine.md` Closes GR-039. |

---

## 13. Traceability chain

`instructions.md` §Plan before code item 3: "Every business need traces through to a test, and the SRS shows the chain:
business need → feature → requirement → story → acceptance criterion → test."

The story and acceptance-criterion columns are `—` because user stories are written in a later stage by another agent.
The test column names the verification method each story's test must use; per §Test item 1 the test is named after
the criterion it covers.

### Business needs

| ID | Business need | Source |
|---|---|---|
| N1 | An open lead is never owned by someone who is not at work. | brief opening (the 300-piece lead, six days) |
| N2 | Leads, customers and their history are held in one system, not a group chat. | brief opening; req 1–3 |
| N3 | Management can see sales performance and speed of first contact. | brief req 4, 12 |
| N4 | Staff, leave, attendance and the roster are recorded, so eligibility can be computed. | brief req 5–8 |
| N5 | The module's shared HR and CRM rules hold in this project. | `instructions.md` §Every HR and CRM project |
| N6 | The system is runnable, documented, secure and testable as the module requires. | `instructions.md` §Build, §Test, §Code and Git, §Hand in |

### Features

| ID | Feature |
|---|---|
| F1 | Customers and their history |
| F2 | Lead capture |
| F3 | Lead stages and the lost reason |
| F4 | Sales reporting |
| F5 | Employees and roles |
| F6 | Leave |
| F7 | Attendance |
| F8 | Shifts and the weekly roster |
| F9 | Eligibility-based lead assignment |
| F10 | Waiting leads and notices |
| F11 | The 2-working-hour deadline clock and the background job |
| F12 | Targets |
| F13 | Roles, tables, endpoints and key checks |
| F14 | Module-wide domain rules |
| F15 | Build, security and operations rules |
| F16 | Verification standards |

### The chain

| Business need | Feature | Requirement | Story | Acceptance criterion | Test |
|---|---|---|---|---|---|
| N2 | F1 | SRS-001 | — | — | integration |
| N2 | F2 | SRS-002 | — | — | integration |
| N2 | F3 | SRS-003 | — | — | unit |
| N2 | F3 | SRS-004 | — | — | integration |
| N3 | F4 | SRS-005 | — | — | integration |
| N3 | F4 | SRS-006 | — | — | unit |
| N4 | F5 | SRS-007 | — | — | integration |
| N4 | F6 | SRS-008 | — | — | integration |
| N5 | F6 | SRS-009 | — | — | unit |
| N4 | F7 | SRS-010 | — | — | integration |
| N4 | F7 | SRS-011 | — | — | integration |
| N4 | F8 | SRS-012 | — | — | unit |
| N4 | F8 | SRS-013 | — | — | integration |
| N4 | F8 | SRS-014 | — | — | integration |
| N4 | F8 | SRS-015 | — | — | integration |
| N1 | F9 | SRS-016 | — | — | integration |
| N1 | F9 | SRS-017 | — | — | unit |
| N1 | F9 | SRS-018 | — | — | unit |
| N1 | F9 | SRS-019 | — | — | unit |
| N1 | F10 | SRS-020 | — | — | manual |
| N1 | F10 | SRS-021 | — | — | integration |
| N1 | F10 | SRS-022 | — | — | manual |
| N1 | F10 | SRS-023 | — | — | integration |
| N1 | F9 | SRS-024 | — | — | unit |
| N1 | F11 | SRS-025 | — | — | integration |
| N1 | F11 | SRS-026 | — | — | integration |
| N1 | F11 | SRS-027 | — | — | unit |
| N1 | F11 | SRS-028 | — | — | unit |
| N3 | F12 | SRS-029 | — | — | integration |
| N3 | F12 | SRS-030 | — | — | integration |
| N4 | F13 | SRS-031 | — | — | integration |
| N4 | F13 | SRS-032 | — | — | integration |
| N4 | F13 | SRS-033 | — | — | integration |
| N4 | F13 | SRS-034 | — | — | integration |
| N6 | F13 | SRS-035 | — | — | integration |
| N2 | F13 | SRS-036 | — | — | static |
| N2 | F13 | SRS-037 | — | — | static |
| N1 | F13 | SRS-038 | — | — | static |
| N4 | F13 | SRS-039 | — | — | static |
| N4 | F13 | SRS-040 | — | — | static |
| N4 | F13 | SRS-041 | — | — | static |
| N4 | F13 | SRS-042 | — | — | static |
| N4 | F13 | SRS-043 | — | — | static |
| N3 | F13 | SRS-044 | — | — | static |
| N1 | F13 | SRS-045 | — | — | static |
| N2 | F13 | SRS-046 | — | — | integration |
| N2 | F13 | SRS-047 | — | — | integration |
| N4 | F13 | SRS-048 | — | — | integration |
| N4 | F13 | SRS-049 | — | — | integration |
| N4 | F13 | SRS-050 | — | — | integration |
| N4 | F13 | SRS-051 | — | — | integration |
| N4 | F13 | SRS-052 | — | — | integration |
| N4 | F13 | SRS-053 | — | — | integration |
| N3 | F13 | SRS-054 | — | — | integration |
| N3 | F13 | SRS-055 | — | — | integration |
| N1 | F11 | SRS-056 | — | — | integration |
| N1 | F11 | SRS-057 | — | — | integration |
| N1 | F13 | SRS-058 | — | — | concurrency |
| N1 | F13 | SRS-059 | — | — | concurrency |
| N1 | F13 | SRS-060 | — | — | concurrency |
| N5 | F14 | SRS-061 | — | — | unit |
| N5 | F14 | SRS-062 | — | — | unit |
| N5 | F14 | SRS-063 | — | — | integration |
| N5 | F14 | SRS-064 | — | — | integration |
| N5 | F14 | SRS-065 | — | — | manual |
| N5 | F14 | SRS-066 | — | — | unit |
| N5 | F14 | SRS-067 | — | — | unit |
| N5 | F14 | SRS-068 | — | — | integration |
| N5 | F14 | SRS-069 | — | — | integration |
| N5 | F14 | SRS-070 | — | — | manual |
| N6 | F15 | SRS-071 | — | — | static |
| N6 | F15 | SRS-072 | — | — | static |
| N6 | F15 | SRS-073 | — | — | manual |
| N6 | F15 | SRS-074 | — | — | static |
| N6 | F15 | SRS-075 | — | — | static |
| N6 | F15 | SRS-076 | — | — | static |
| N6 | F15 | SRS-077 | — | — | static |
| N6 | F15 | SRS-078 | — | — | static |
| N6 | F15 | SRS-079 | — | — | static |
| N6 | F15 | SRS-080 | — | — | integration |
| N6 | F15 | SRS-081 | — | — | manual |
| N6 | F15 | SRS-082 | — | — | manual |
| N6 | F15 | SRS-083 | — | — | static |
| N6 | F15 | SRS-084 | — | — | static |
| N6 | F15 | SRS-085 | — | — | integration |
| N6 | F15 | SRS-086 | — | — | static |
| N6 | F15 | SRS-087 | — | — | integration |
| N6 | F15 | SRS-088 | — | — | integration |
| N6 | F15 | SRS-089 | — | — | integration |
| N6 | F15 | SRS-090 | — | — | integration |
| N6 | F15 | SRS-091 | — | — | integration |
| N6 | F15 | SRS-092 | — | — | integration |
| N6 | F15 | SRS-093 | — | — | integration |
| N6 | F15 | SRS-094 | — | — | static |
| N6 | F15 | SRS-095 | — | — | manual |
| N6 | F15 | SRS-096 | — | — | static |
| N6 | F15 | SRS-097 | — | — | integration |
| N6 | F15 | SRS-098 | — | — | static |
| N6 | F15 | SRS-099 | — | — | static |
| N6 | F16 | SRS-100 | — | — | static |
| N6 | F16 | SRS-101 | — | — | static |
| N6 | F16 | SRS-102 | — | — | static |
| N6 | F16 | SRS-103 | — | — | static |
| N6 | F16 | SRS-104 | — | — | static |
| N6 | F16 | SRS-105 | — | — | static |
| N6 | F16 | SRS-106 | — | — | static |
| N6 | F16 | SRS-107 | — | — | static |
| N6 | F16 | SRS-108 | — | — | static |
| N6 | F16 | SRS-109 | — | — | static |

**Gaps in the chain.** SRS-078 (database choice) has no test until a human rules on OQ-02. SRS-030 and SRS-054 depend on
§11, which is undecided. Every other clause traces to a verification method.

---

## 14. Non-goals

Verbatim from the brief, §Not in this project:

> Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions.

Nothing in this SRS specifies any of these.

---

## 15. Related decision records

| ADR | Subject | Status |
|---|---|---|
| [0001](../docs/adr/0001-working-days-and-weekend.md) | Working days and the weekend | Decided |
| [0002](../docs/adr/0002-dhaka-time-for-judging.md) | Dhaka time for judging, UTC for storage | Decided |
| [0003](../docs/adr/0003-ownership-scope-and-404.md) | Ownership scope and 404 | Decided |
| [0004](../docs/adr/0004-lead-assignment-inside-a-lock.md) | Lead assignment inside a lock | Decided |
| [0005](../docs/adr/0005-assignment-eligibility-and-tie-break.md) | Assignment eligibility and tie-break | Decided |
| [0006](../docs/adr/0006-two-working-hour-deadline-clock.md) | The 2-working-hour deadline clock | Decided |
| [0007](../docs/adr/0007-money-in-taka.md) | Money in taka | Decided |
| [0008](../docs/adr/0008-stack-and-database.md) | Stack and database | Decided 2026-12-22 |
| [0009](../docs/adr/0009-repo-layout.md) | Repo layout | Decided 2026-12-22 |
| [0010](../docs/adr/0010-serializable-assignment-lock.md) | The assignment lock is a `SERIALIZABLE` transaction | Decided 2026-12-22 |
| [0011](../docs/adr/0011-auth-deferred.md) | Sign-in is set up but not connected | Decided 2026-12-22 |
