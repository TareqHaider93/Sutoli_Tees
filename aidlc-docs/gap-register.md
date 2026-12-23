---
title: Gap register — Sutoli Tees
description: Every point the brief and the module instructions leave unsettled, consolidated from the BRD, the SRS, the personas and the design diagrams into one numbering scheme. Nothing here is decided.
ingested: 2026-12-22
source: ../project-2-sutoli-tees.md
---

# Gap register — Sutoli Tees

**Status: 20 rows are answered, 3 are partially answered, the rest are `open`.** Every answered row names the date of
the ruling and the document that holds it. There is no `aidlc-docs/a2-answers.md`, and this register does not create
one.

The rulings of 2026-12-22 are GR-001, GR-002, GR-003, GR-004, GR-048, GR-072 and GR-082. The rulings of 2026-12-23
fall into two sets, and **where both exist for one row, the ADR is the authority and the bolt design document is the
implementation record of it.**

| Set | Rows | Held in |
|---|---|---|
| Ruled by a human into an ADR | GR-011, GR-012, GR-013, GR-014, GR-016, GR-017, GR-020, GR-021, GR-023, GR-063 | `docs/adr/0012` … `0015` |
| Ruled at a bolt checkpoint | GR-031, GR-055 | `memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md` |
| Answered in part only | GR-010, GR-054, GR-079 | the remainder of each row stays open |

`AGENTS.md` Policy: *"Never invent a threshold, status code, role, enum or time value the brief does not supply. Where
the paper says 'You decide', make the choice and write it with its reason in the SRS."*

**A blank is not permission to pick a value.** A recommendation is an analyst's reading of the evidence, not a decision.
Where a row has no recommendation, that is deliberate: there is no evidence behind it, and a plausible-sounding guess is
the exact failure this register exists to prevent.

Line references are to `project-2-sutoli-tees.md` (63 lines, the brief) and `instructions.md` (247 lines, the module
ruleset). These two files are the whole source of truth for this project.

---

## 0. How this register was built

Three documents each raised their own open questions with their own numbering. This register merges them.

| Source | Its ids | Rows | Where |
|---|---|---|---|
| `aidlc-docs/brd.md` §7 | OQ-1 … OQ-44 | 44 | `brd.md:184`–`brd.md:257` |
| `aidlc-docs/srs.md` §12 | OQ-01 … OQ-41 | 41 | `srs.md:494`–`srs.md:534` |
| `aidlc-docs/personas.md` §9 | OQ-45 … OQ-52 | 8 | `personas.md:166`–`personas.md:173` |
| `aidlc-docs/prd.md` §4 | `Blocked:` markers citing the three registers, no new ids | — | `prd.md:49`–`prd.md:183` |
| `aidlc-docs/epics.md` §7 | `Blocked on` column, no new ids | — | `epics.md:171`–`epics.md:194` |
| `aidlc-docs/stories/001` … `024` | `Blocked:` markers, no new ids | — | each story's acceptance criteria |
| `aidlc-docs/qa-checkpoints.md` §9 | open-question column, no new ids | — | `qa-checkpoints.md:572`–`qa-checkpoints.md:616` |
| `aidlc-docs/inception/application-design/erd.md` | unnumbered 1 … 16 | 16 | `erd.md:137`–`erd.md:152` |
| `aidlc-docs/inception/application-design/uml.md` | unnumbered `PENDING` rows | 14 | `uml.md:148`–`uml.md:161` |
| `aidlc-docs/inception/application-design/use-cases.md` | unnumbered `PENDING` rows | 13 | `use-cases.md:166`–`use-cases.md:178` |
| `aidlc-docs/inception/application-design/architecture.md` | unnumbered `PENDING` list | 8 | `architecture.md:106`–`architecture.md:122` |
| `docs/adr/0001` … `0015` | "Left open" sections | — | each ADR's closing section |

**93 numbered source rows, merged into 90 questions.** The 90 carry a new `GR-nnn` id. Every source id is preserved in
the **Original ids** column so a reader can find the question in the document that raised it. Where three documents asked
the same question, all three ids appear on one row.

**The PRD, the epics, the 24 stories and the QA checkpoints added no new ids.** All four cite the BRD, SRS and personas
registers rather than opening their own. The PRD contributed two questions that no earlier document raised — GR-087 and
GR-088 — and both are recorded in §11a.

**Two more questions were raised by a ruling rather than by a document.** ADR 0014 connected sign-in and left two things
unnamed — the sign-in route's path and how the browser holds the credential. Those are GR-089 and GR-090, and both are
recorded in §3 beside the identity rows they belong with.

**The three numberings are not compatible with each other.** `brd.md` OQ-15 and `srs.md` OQ-15 are different questions;
`brd.md` OQ-7 and `srs.md` OQ-07 are different questions; `personas.md` OQ-50 and the CRM sibling project's OQ-50 are
unrelated. Quote the `GR-nnn` id, not the source id. §11a.1 records one citation that resolves to nothing.

### 0.1 The brief's tech-spec table is a starting point, not a decision

`project-2-sutoli-tees.md:50`:

> These are a starting point: change them if your design needs to, and say why in the SRS.

So **extending the table is allowed** — a team may add a table, an endpoint, a role or a column. But each extension is a
**question**, not a decision: it has to be asked here, answered by a human, and recorded with its reason in
`aidlc-docs/srs.md` §7. This register treats every proposed extension as an open row (GR-054 … GR-066, GR-082).

### 0.2 What is settled and must not be reopened

| Settled | Evidence |
|---|---|
| Roles are exactly `owner`, `sales manager`, `salesperson`, `operator` | brief L44 |
| The 10 main tables are `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`, `roster_entries`, `leave_requests`, `attendance`, `targets`, `notifications` | brief L45 |
| The 10 key endpoints, exactly as written, no version prefix, no base path | brief L46 |
| A background job runs **every minute** and moves leads past their 2-hour deadline | brief L47 |
| A lead is assigned inside a lock; one owner per open lead | brief L48 |
| Stages are `new`, `contacted`, `quotation`, `won`, `lost`; a lost lead has a reason | brief L19 |
| The seniority gate is **100 pieces or more** | brief L31 |
| The deadline is **2 working hours**, counting shift hours on working days only | brief L35–L37 |
| The worked example: 21:30 Thursday is due 11:30 Sunday | brief L37 |
| Shifts are 10:00–16:00 and 16:00–22:00 | brief L8–L9, L26 |
| Headcount: 5 sales staff (2 senior), 6 print operators | brief L8 |
| Friday and Saturday are the weekend; count working days only | `instructions.md` §Every HR and CRM project item 1 |
| Judge dates and deadlines in Dhaka time (UTC+6) | `instructions.md` §Every HR and CRM project item 2 |
| Store times in UTC, show them in the company's time zone | `instructions.md` §Build item 10 |
| Each user sees only their own records; a manager only their team's; anyone else's answer is 404 | `instructions.md` §Every HR and CRM project item 3 |
| Only approved leave makes a person absent | `instructions.md` §Every HR and CRM project item 5 |
| Every open lead has one owner and a next follow-up date | `instructions.md` §Every HR and CRM project item 6 |
| Money is in taka (BDT), shown with its sign | `instructions.md` §Every HR and CRM project item 7 |
| Valid error answers are 422 (naming the bad fields), 401, 403, 404, 409 — never a crash | `instructions.md` §Build item 8 |
| `docker compose up` starts back end, front end, database and any worker | `instructions.md` §Build item 5 |
| Out of scope: hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting, commissions | brief L58 |

---

## 1. The seven highest-cost questions

These are the rows to answer first. Each one blocks work that cannot be written at all until it is answered, and each one
has a plausible-looking wrong answer that is expensive to unpick.

| Rank | ID | Question | What it blocks | What guessing costs |
|---|---|---|---|---|
| 1 | **GR-001 … GR-004** | The stack: back end, front end, database, and one app or several. | Everything technical. `SUBMISSION.md`, the OpenAPI file, the migrations, the Dockerfile and compose file, the test runner, the coverage command, the linter, `.env.example`, the password hashing algorithm. | Two agents pick two stacks and the whole `src/` tree, `docs/api/`, `Makefile` and `docker-compose.yml` are written twice or discarded. ADR-0008 is `Proposed` and recommends nothing, so there is no tiebreaker. |
| 2 | **GR-027** | Storage and display zones: is the company's display zone Dhaka, and are the shift times wall-clock or UTC instants? | Every timestamp column, the deadline arithmetic, every screen that shows a time, the roster and report boundaries. | The 21:30 Thursday → 11:30 Sunday worked example (brief L37) silently stops reproducing, and every deadline test fails in a way that looks like an off-by-one. ADR-0002 fixes the *judging* zone and leaves the display zone open on purpose. |
| 3 | **GR-048** | The concurrency-token shape for the assignment lock — `rowversion`, `UPDLOCK`, serializable isolation, advisory lock, application mutex or queue. | The assignment transaction, the per-minute job's reassignment, and both concurrency tests (SRS-059, SRS-060). | The brief's single most-cited invariant — "two leads at the same moment never break the fewest-open rule" (brief L48) — is written against a mechanism the database does not honour, so the concurrency test passes on a laptop and fails under load. |
| 4 | **GR-049** | The status code `POST /leads` returns when nobody eligible is checked in. | The lead-creation error path, the API test for it, and the story's acceptance criterion. | The API test asserts a code nobody ruled on. A wrong code here is a visible contract break, and the checker's API tests check status codes and bodies. |
| 5 | **GR-037** | Who "the next eligible salesperson" is — and what happens when the next candidate is also unavailable. | The per-minute job, the reassignment rule, `lead_owner_history`, the manager notice, and the second half of the demo. | A lead either stalls forever or circulates forever. Both are the exact failure the brief was written to stop. |
| 6 | **GR-036** | Whether the 2-working-hour clock starts at lead creation or at assignment. | The deadline calculation, what the job must store, the deadline test, the demo's second half. | A lead that waited before assignment gets a deadline nobody intended, and the demo scenario (brief L62–L63) does not replay. |
| 7 | **GR-053** | The in-app notice mechanism: how a notice is stored, delivered (pull, poll or push), surfaced, read and retained. | Requirements 9, 10 and 11 each end in a notice. The `notifications` table, the front-end notification surface, and three acceptance criteria. | Requirements 9, 10 and 11 are specified and the delivery half is silently dropped, so the demo shows a lead moving with nobody being told. |

---

## 2. Stack and layout

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-001 | Which permitted back-end stack? `node` (express, nestjs), `dotnet` (asp.net, c#), `php` (laravel, symfony), `go`, `rust`, `python` (django, flask, fastapi), `java` (spring-boot), `kotlin`. | brd OQ-1; srs OQ-01 | Nothing. The brief names no stack. | `brd.md:184`; `srs.md:494`; `docs/adr/0008-stack-and-database.md:42` | The `stack` line of `SUBMISSION.md`, the OpenAPI generator, the migration tool, the test runner, the Dockerfile, `.env.example`, the hashing algorithm. | Two agents pick two stacks; `src/`, `docs/api/`, `Makefile` and `docker-compose.yml` are written twice or thrown away. | answered 2026-12-22 — `dotnet` (.NET 10 minimal API). `docs/adr/0008-stack-and-database.md` |
| GR-002 | Which permitted web front end? `react` (nextjs), `vue` (nuxt), `angular`, `static` (html). | brd OQ-2; srs OQ-03 | Nothing. | `brd.md:185`; `srs.md:496` | Every screen, the `parts` line of `SUBMISSION.md`, the web coverage target, the UI test config. | The UI is rebuilt against a second framework; the demo does not run. | answered 2026-12-22 — `angular`. `docs/adr/0008-stack-and-database.md` |
| GR-003 | Which database, and why? `instructions.md` §Build item 3 requires the reason to be written in the SRS. | brd OQ-5; srs OQ-02 | Nothing. | `brd.md:188`; `srs.md:495`; `srs.md:349` (SRS-078 unsatisfied); `docs/adr/0008:53` | SRS-078 stays unsatisfied; the migrations, the lock mechanism (GR-048), the seed loader. | The lock is designed for a database feature the chosen engine does not have, so GR-048 is answered twice. | answered 2026-12-22 — SQL Server 2022 with EF Core; reason written at `srs.md` §2, satisfying SRS-078. `docs/adr/0008-stack-and-database.md` |
| GR-004 | One app at the repo root, or several apps each in its own folder? | brd OQ-6; srs OQ-04 | Nothing. | `brd.md:189`; `srs.md:497`; `docs/adr/0009-repo-layout.md:38` | `SUBMISSION.md` (`stack` and `parts` are mutually exclusive), where the Dockerfile and compose file sit, whether the test command is `make test` at the root or per part, where migrations and the worker live, the OpenAPI file's relative path. | `SUBMISSION.md` is filled in one shape and the repo is built in the other; the checker's install and test commands fail on a fresh clone. | answered 2026-12-22 — several apps, each in its own folder: `src/api` (dotnet), `src/web` (angular), `e2e` (playwright). `docs/adr/0009-repo-layout.md` |
| GR-005 | Is a mobile surface in scope at all? Permitted mobile names are `react-native` (expo), `flutter`, `android`, `ios` (swift), and the brief names no mobile surface. | brd OQ-4; personas OQ-52 | Nothing. | `brd.md:187`; `personas.md:173` | Whether a `parts` entry for mobile exists at all. | A mobile app is built and listed in `SUBMISSION.md` with no requirement behind it, or a needed one is skipped. | open |
| GR-006 | What is the deployment target and host? §Deploy item 1 asks for the environments and the server; no platform is named. | brd OQ-7 | Nothing. | `brd.md:190`; `aidlc-docs/inception/application-design/architecture.md:108` | `aidlc-docs/operations/deployment-plan.md` in full. | The deployment plan names a platform nobody chose, and the CI pipeline targets the wrong runner. | open |
| GR-007 | The hosting topology: single host or reverse proxy, TLS termination, static asset serving. | architecture `PENDING` | Nothing. | `architecture.md:120` | The compose file's port and proxy layout; the deployment plan. | The compose file exposes a port the front end then cannot reach, or ships without TLS and the deployment plan says otherwise. | open |
| GR-008 | Is the per-minute worker its own container, or a second process inside the back-end container? §Build item 5 says "any worker", which allows either. | architecture `PENDING` | Nothing. | `architecture.md:117`; `architecture.md:110` | The compose file's service list; the `parts` entries. | The worker is declared and never started, so requirement 11 never fires and the demo's second half does not replay. | open |
| GR-009 | The scheduling mechanism for the per-minute background job. | srs OQ-27 | "runs every minute" (brief L47) — the period, not the mechanism. | `srs.md:520`; `docs/adr/0006-two-working-hour-deadline-clock.md:53` | The worker's scheduler and its container. | A cron that never fires in the container, or a scheduler that runs two instances and moves a lead twice. | open |

---

## 3. Identity and access

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-010 | The authentication mechanism: session or token, its shape and lifetime, the hashing algorithm, the password policy and the lockout rule. | brd OQ-9; srs OQ-06; architecture `PENDING` | "Employees, with their role, seniority and login" (brief L23). | `brd.md:197`; `srs.md:499`; `architecture.md:121` | Sign-in for every role (SRS-085, SRS-086), every route check, the Postman token variables, the seed users. | A token shape that the Postman environment cannot carry, or a hash the stack's library does not produce; every API test's auth setup is rewritten. | partially answered 2026-12-23 — the password policy and the failed-attempt count already in `Program.cs` are ratified; the mechanism stays JWT bearer. The lockout duration, the hashing algorithm and the token lifetime are still open. `docs/adr/0014-sign-in-connected.md` |
| GR-011 | Is the login identifier an email address, a username or something else? | brd OQ-9 (second half); personas OQ-50 | "login" (brief L23), nothing more. | `brd.md:197`; `personas.md:171` | The `employees.login` column, the seed data, the sign-in screen, the README's seeded-users list. | The seed data and the README disagree with the sign-in screen, and the demo cannot be signed into from a fresh clone. | answered 2026-12-23 — the login identifier is the employee's email address, unique across employees. `docs/adr/0014-sign-in-connected.md` |
| GR-012 | Which actions may each of the four roles take? The brief names the roles; §Build item 7 requires per-role restriction; no role-to-action matrix is given. | srs OQ-25; ADR-0003 | Roles only (brief L44). | `srs.md:518`; `docs/adr/0003-ownership-scope-and-404.md:49` | Every route's authorization check, every role-based access test, the exploratory access testing in `aidlc-docs/construction/qa/`. | A role gets an action it should not have — or loses one it needs — and the role-based access tests assert the wrong matrix. | answered 2026-12-23 — a forty-cell role-to-action matrix over the ten endpoints. `docs/adr/0013-role-to-action-matrix.md` |
| GR-013 | Does the `owner` role see every record, or is the ownership scope applied to the owner too? | brd OQ-28; srs OQ-26; personas §4 | Nothing beyond the role name. | `brd.md:231`; `srs.md:519`; `personas.md:63`; `use-cases.md:171` | The owner's entire view; the report and target screens. | The owner's screens are built scoped and the demo's manager view is unreachable, or the owner sees another person's record and MR-3 is broken. | answered 2026-12-23 — the `owner` role sees every record; the scope filter exempts the owner. `docs/adr/0012-ownership-scope-owner-and-team.md` |
| GR-014 | What defines a manager's "team"? No team structure and no reporting line is named. | brd OQ-27; erd open q 16 | Nothing. | `brd.md:230`; `erd.md:152` | MR-3's manager scope, every manager query, whether a `team` link on `employees` exists at all. | Manager scope is enforced against a team definition nobody gave, and the manager sees 404 for their own team's records. | answered 2026-12-23 — a manager's team is every employee whose nullable self-referencing `manager` column names that manager. `docs/adr/0012-ownership-scope-owner-and-team.md` |
| GR-015 | For a record that exists but belongs to another user, is the answer 404 (§Every HR and CRM project item 3) or 403 (§Build item 8 lists it as valid)? | srs OQ-23; ADR-0003 | Nothing. | `srs.md:516`; `docs/adr/0003-ownership-scope-and-404.md:47`; `erd.md` "What this diagram does not decide" | Every out-of-scope error path; the API tests for them. | The API answers 403 and reveals that a record exists, which MR-3 forbids; or answers 404 where the checker's test expects 403. | open |
| GR-016 | Who may create a lead (`POST /leads`), and may a salesperson create a lead that is then assigned to someone else? | brd OQ-24; srs OQ-40; use-cases `PENDING` | "A new lead goes only to a salesperson who is rostered…" (brief L30) — the destination, not the creator. | `brd.md:222`; `srs.md:533`; `use-cases.md:50`; `use-cases.md:166` | The `POST /leads` authorization check; the demo's first step. | A lead is created by a role that should not be able to, or the demo cannot create the 300-piece lead at all. | answered 2026-12-23 — owner, sales manager and salesperson may create a lead; an operator may not. Creating a lead does not make the creator its owner. `docs/adr/0013-role-to-action-matrix.md` |
| GR-017 | Who approves a leave request (`POST /leave-requests/{id}/approve`), and may a person approve their own? | brd OQ-30; personas §7; use-cases `PENDING` | "Leave requests and approval" (brief L24) — no approver named. | `brd.md:233`; `personas.md:132`; `use-cases.md:49`; `use-cases.md:167` | Requirement 6's approval path; the demo's "a senior salesperson is on leave" step. | The demo cannot put a salesperson on approved leave, so the whole scenario collapses; or an employee approves their own leave. | answered 2026-12-23 — the owner, and a sales manager for their own team but not for their own request. `docs/adr/0013-role-to-action-matrix.md` |
| GR-018 | What leave states exist, who may set each, and through which endpoint? The brief names only `approve`; MR-5 names pending, refused and cancelled. | brd OQ-31; uml `PENDING` | "Leave requests and approval" (brief L24). | `brd.md:234`; `uml.md:71`–`uml.md:72`; `uml.md:156` | The `leave_requests.status` values, the refuse and cancel endpoints, the leave lifecycle diagram. | A refused or cancelled leave is written through an invented endpoint, or MR-5's states are dropped and a pending leave makes a person absent. | open |
| GR-019 | Does an owner override exist? §Build item 7's example mentions "the owner's override endpoint", but the brief names no override endpoint and no override rule. | brd OQ-25; personas §4; use-cases `PENDING` | Nothing. | `brd.md:223`; `personas.md:63`; `use-cases.md:172` | Whether requirements 9–11 can be bypassed at all; the audit history for it. | An override is built that silently breaks the guarantee of requirements 9 to 11, or a required one is missing and the checker's 403 example has no endpoint. | open |
| GR-020 | May a salesperson or an operator read the whole roster, or only their own entries? | use-cases `PENDING` | "a weekly roster: who works which day and shift" (brief L26) — no reader named. | `use-cases.md:71`; `use-cases.md:78`; `use-cases.md:169` | `GET /roster?week=`'s scope; the roster screen. | The roster screen is built scoped and an operator cannot see their own week, or unscoped and MR-3 is broken. | answered 2026-12-23 — a salesperson and an operator read only their own roster entries; another person's entry answers 404. `docs/adr/0013-role-to-action-matrix.md` |
| GR-021 | May a sales manager move a lead's stage, or only read it? | use-cases `PENDING` | Nothing. | `use-cases.md:170` | `PATCH /leads/{id}/stage`'s authorization; the manager's role in the demo. | The manager is blocked from an action the report implies, or allowed an action that breaks the 2-hour rule's meaning. | answered 2026-12-23 — a sales manager may move a lead's stage, narrowed to their own team. `docs/adr/0013-role-to-action-matrix.md` |
| GR-022 | How many owners and how many sales managers are there, and is "the sales manager" of requirements 10 and 11 the `sales manager` role holder? | brd OQ-26; srs OQ-17; personas OQ-49 | The role is named in the tech specs (brief L44) and in requirements 10 and 11; no count is given. | `brd.md:229`; `srs.md:510`; `personas.md:170`; `docs/adr/0005-assignment-eligibility-and-tie-break.md:71` | Who receives the waiting-lead notice and the reassignment notice; the seed data; the manager's persona. | A notice goes to a role with several holders and nobody in particular reads it, or to a person who does not exist in the seed data. | open |
| GR-023 | What makes a salesperson senior — a flag, a level, a role? Does seniority apply to operators as well? | brd OQ-29; srs OQ-28 | "seniority" (brief L23); "a senior salesperson" (brief L31). | `brd.md:232`; `srs.md:521` | `employees.seniority`'s shape; the 100-piece gate query; the seed data. | The 100-piece gate is written against a shape nobody chose, and the demo's "the other senior checks in" cannot be set up. | answered 2026-12-23 — a boolean seniority flag on `employees`, meaningful only for salespeople; the 100-piece gate reads `role = salesperson AND isSenior`. `docs/adr/0015-keys-seniority-and-customer-notes.md` |
| GR-024 | Which 2 of the 5 salespeople are senior? | personas OQ-47 | "5 sales staff (2 of them senior)" (brief L8) — the count, not the people. | `personas.md:168` | The seed data; the demo scenario. | The seed data has no senior salesperson and the 300-piece lead cannot be assigned at all. | open |
| GR-025 | Names, email addresses, ages, photographs, tenure, devices and locations for the seeded people. None is given for any role. | personas OQ-45 | Headcount only (brief L8). | `personas.md:166` | The seed data; the README's seeded-users list; the UAT scenarios. | Invented personal data is committed to a public repo, or the seed data has no usable identities. | open |
| GR-026 | Which of the two shifts (10:00–16:00, 16:00–22:00) each of the 6 operators works, and on which days? | personas OQ-46 | Shift times and headcount (brief L8–L9); no assignment. | `personas.md:167` | The seed roster; the roster screen's demo state. | The seeded roster is empty or arbitrary, and requirement 9's "rostered for the current shift" test has nothing to run against. | open |
| GR-089 | What path does the sign-in route live at? `docs/adr/0014-sign-in-connected.md` connects sign-in and names no path, and `scripts/guard-scope.mjs` rule 2 refuses any route the brief does not name — the brief names no sign-in endpoint. Is the route infrastructure like `/health`, or is it a named route? | — (raised by `docs/adr/0014-sign-in-connected.md` "Left open") | Nothing. The brief names ten endpoints and none of them signs a user in. | `docs/adr/0014-sign-in-connected.md:84`–`docs/adr/0014-sign-in-connected.md:89`; `scripts/guard-scope.mjs` rule 2 | The connecting commit itself; `Program.cs`'s pipeline; the sign-in screen; the Postman collection. | The connecting commit cannot land at all, or a path is invented and rule 2 is given an exception it must never have. | open |
| GR-090 | How does the browser hold and send the credential? ADR 0011 and unit 006's brief both state that no JavaScript handles a token, and the deployment is single-origin nginx with no CORS — a bearer token held in JavaScript contradicts that, and a cookie would satisfy it. No source states which. | — (raised by `docs/adr/0014-sign-in-connected.md` "Left open") | Nothing. | `docs/adr/0014-sign-in-connected.md:90`–`docs/adr/0014-sign-in-connected.md:93` | The sign-in screen; the front end's HTTP layer; the API tests' auth setup; whether the JWT bearer scheme stays. | The front end holds a token it was told never to hold, or the API answers a credential it was never given and every authenticated call returns 401. | open |

---

## 4. Time and calendar

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-027 | Storage and display zones. (a) Is the company's display zone Dhaka? (b) Are the shift times 10:00–16:00 and 16:00–22:00 stored as local wall-clock definitions or as UTC instants? (c) Is any column stored outside UTC? | brd OQ-8; srs OQ-05; ADR-0002; ADR-0006; uml `PENDING` | Shifts are 10:00–16:00 and 16:00–22:00 (brief L8–L9); "21:30 Thursday is due 11:30 Sunday" (brief L37). | `brd.md:196`; `srs.md:498`; `docs/adr/0002-dhaka-time-for-judging.md:37`–`:48`; `docs/adr/0006:62`; `uml.md:151` | Every timestamp column, the deadline arithmetic, the roster and report boundaries, every screen that shows a time. | The 21:30 Thursday → 11:30 Sunday example stops reproducing, and every deadline test fails in a way that reads as an off-by-one. | open |
| GR-028 | Where does the roster week start and end? Friday and Saturday are the weekend, so the working week runs around them. | brd OQ-12; srs OQ-09; ADR-0001; erd open q 10; uml `PENDING`; use-cases `PENDING` | `GET /roster?week=` (brief L46) — no boundary, no format, no default. | `brd.md:205`; `srs.md:502`; `docs/adr/0001-working-days-and-weekend.md:42`; `erd.md:146`; `uml.md:151`; `use-cases.md:178` | Requirement 8's weekly roster; requirement 9's "rostered for the current shift" test; the roster screen. | The roster and the eligibility test disagree about which week a shift belongs to, and a salesperson is ineligible on a day they are rostered. | open |
| GR-029 | The report and target month boundary: which zone decides the month, and is a lead counted in the month it was created, assigned, won, or by its deadline? | brd OQ-13; srs OQ-10; erd open q 9; uml `PENDING` | `GET /reports/leads?month=` (brief L46); "a monthly target" (brief L38). | `brd.md:206`; `srs.md:503`; `erd.md:145`; `uml.md:152` | Requirement 4's report, requirement 12's target, `GET /targets/me`. | The report and the target count a lead in different months, so a salesperson's won revenue never matches their target screen. | open |
| GR-030 | The value format and the default of the `week=` and `month=` query parameters. | srs OQ-16; erd open q 7 | The parameters exist; no format and no default. | `srs.md:509`; `erd.md:143`; `srs.md:244`; `srs.md:254` | `GET /roster?week=` and `GET /reports/leads?month=`; their API tests. | An API test passes `2026-12` and the endpoint expects an ISO week; the checker's fresh-clone run fails on the first report call. | open |
| GR-031 | Is the lead `deadline` a date or a date-time, and in which zone is it judged? | srs OQ-36 | "Leads with the quantity, sizes, colours and deadline" (brief L18). | `srs.md:529` | `leads.deadline`'s type; the lead form; any deadline-based test. | A date-only deadline is compared against a timestamp and a lead is flagged overdue a day early or a day late. | answered 2026-12-23 by Kashfia: the deadline is a **calendar date** (`leads.deadline` `date`), judged in Asia/Dhaka. `memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md` |
| GR-032 | Does the lead's own client deadline trigger anything when it passes? The brief has two deadlines — the client's and the 2-working-hour contact deadline — and says nothing about the first. | brd OQ-23 | Requirement 2 records the deadline; no behaviour is attached to it. | `brd.md:221` | Whether any job, notice or report reads `leads.deadline`. | A lead passes its client deadline silently, which is the failure the brief opens with, or an invented alert is built with no requirement behind it. | open |
| GR-033 | Is `away → out` at shift end an automatic transition or a derived state? No endpoint is named for it. | uml `PENDING` | "A salesperson who has checked out counts as away, even if their shift has not ended" (brief L34). | `uml.md:103`; `uml.md:157` | The attendance state machine; whether a job writes the transition. | An attendance row is written by a job nobody specified, or the state is never written and stale attendance makes a person eligible forever. | open |
| GR-034 | May an employee check in outside their rostered shift? Does a check-in require a roster entry for a shift that is currently running? What happens at a shift boundary? May a missed check-out be closed automatically, and may attendance be corrected after the fact? | brd OQ-32; srs OQ-32 | "Check-in and check-out" (brief L25) — nothing more. | `brd.md:235`; `srs.md:525`; `personas.md:134` | `POST /attendance/check-in` and `/check-out`; the eligibility test; the attendance history. | A salesperson checks in off-shift and becomes eligible for a lead they should not receive, breaking requirement 9. | open |

---

## 5. Lead lifecycle

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-035 | Which stages count as an "open" lead? Requirement 3 names five stages and does not say which of them are open. | brd OQ-15; srs OQ-37; ADR-0005; ADR-0006; erd open q 14; uml `PENDING` | "the one with the fewest open leads gets it" (brief L31–L32); "one owner per open lead" (brief L48). | `brd.md:213`; `srs.md:530`; `docs/adr/0005-assignment-eligibility-and-tie-break.md:69`; `docs/adr/0006:60`; `erd.md:150`; `uml.md:158` | The fewest-open-leads query (SRS-018), the one-owner invariant (SRS-060), whether the 2-hour job exempts stages past `contacted`. | Two agents count "open" differently, so the assignment rule and the report disagree, and the tie-break never triggers. | open |
| GR-036 | Does the 2-working-hour clock start at lead creation or at assignment to a salesperson? | brd OQ-18; srs OQ-15; ADR-0006; erd open q 2; uml `PENDING` | "A lead not moved to 'contacted' within 2 working hours" (brief L35) — no start point. | `brd.md:216`; `srs.md:508`; `docs/adr/0006:55`; `erd.md:138`; `uml.md:154` | The deadline calculation, what the per-minute job stores, the deadline test, the demo's second half. | A lead that waited before assignment gets a deadline nobody intended, and the demo does not replay. | open |
| GR-037 | Who is "the next eligible salesperson"? Is it the next person in the same fewest-open / longest-waiting order, does the lead keep counting against the person who lost it, does that person get a notice, and what happens when the next candidate is also unavailable — wait, escalate or repeat? | brd OQ-19; srs OQ-21; ADR-0006; uml `PENDING` | "goes to the next eligible salesperson" (brief L35) — nothing more. | `brd.md:217`; `srs.md:514`; `docs/adr/0006:58`; `uml.md:153` | The per-minute job, the reassignment rule, `lead_owner_history`, the manager notice, the demo's second half. | A lead stalls forever or circulates forever — both are the failure the brief was written to stop. | open |
| GR-038 | How many times may one lead move before it stops moving? | brd OQ-20; uml `PENDING` | Nothing. | `brd.md:218`; `uml.md:155` | The per-minute job's loop condition; `lead_owner_history`'s shape. | A lead circulates indefinitely between the same two salespeople, and `lead_owner_history` grows without bound. | open |
| GR-039 | The tie-break "waited longest since their last lead": measured from when that lead was assigned or when it was created, or from when it was closed? And what does it read for a salesperson who has never held a lead? | brd OQ-17; srs OQ-41; ADR-0005; erd open q 4; uml `PENDING` | "on a tie, the one who has waited longest since their last lead" (brief L32). | `brd.md:215`; `srs.md:534`; `docs/adr/0005:73`; `erd.md:140`; `uml.md:160` | The assignee selection's second sort key (SRS-019); its unit test. | The tie-break is non-deterministic, or a new salesperson never wins a tie and the fairness rule is inverted. | open |
| GR-040 | Does approving leave reassign that person's open leads? | srs OQ-31 | Nothing. The worked example in `instructions.md` §Plan before code item 1 is an illustration for another project, not a rule here. | `srs.md:524` | `POST /leave-requests/{id}/approve`'s side effects; the demo's "a senior salesperson is on leave" step. | Approving leave leaves open leads with a person who is away — the exact 300-piece failure — or reassigns them by an invented rule. | open |
| GR-041 | Over what scope are open leads counted for "fewest open leads" — all time, the current month, or something else? | brd OQ-16 | "the one with the fewest open leads gets it" (brief L31–L32) — no window. | `brd.md:214` | The eligibility query's count; its unit test. | Two salespeople are tied or untied purely because of the window chosen, and the fairness rule is silently wrong. | open |
| GR-042 | Does a lead have a stored "next owner" column, or is the next eligible salesperson computed at the moment of the move? | erd open q 3 | "goes to the next eligible salesperson" (brief L35). | `erd.md:139` | The `leads` table's shape; the per-minute job's query. | A stale next-owner column points at a salesperson who has since checked out, and the job assigns to someone unavailable. | open |
| GR-043 | Does the whole assignment run before or after the lead row is written? | uml `PENDING` | Nothing. | `uml.md:161` | The assignment transaction's shape; what happens when no one is eligible. | A lead row is written with a null owner and the "one owner per open lead" invariant is broken for the window between the two writes. | open |
| GR-044 | What does "a person in two shifts at the same time" mean, given that 10:00–16:00 and 16:00–22:00 do not overlap? Same day in both shifts, or overlapping shift definitions? | srs OQ-19 | "refuses … a person in two shifts at the same time" (brief L27). | `srs.md:512`; `srs.md:98` | `POST /roster-entries`'s second refusal (SRS-015); its API test. | The refusal is written against a condition that can never occur, so requirement 8's second refusal is untested and untrue. | open |
| GR-045 | With what status does the roster refuse an entry — 422, 409 or 403? §Build item 8 permits all of them and does not say which applies to a roster refusal. | brd OQ-33 | "It refuses" (brief L27) — a rejection, not a warning. | `brd.md:236`; `srs.md:93`–`srs.md:96` | `POST /roster-entries`'s error path; its API test. | The API test asserts a code nobody ruled on, and the checker's status-code check fails. | open |
| GR-046 | Is there a maximum or a validation rule on a lead's quantity? The brief states 100 to 500 pieces as the typical order and 100 as the seniority threshold, and no bound. | srs OQ-39 | "100 to 500 tees" (brief L7–L8); "100 pieces or more" (brief L31). | `srs.md:532` | `leads.quantity`'s validation; the 422 test for it. | A quantity of 0 or negative is accepted, or a legitimate 600-piece order is rejected by an invented cap. | open |
| GR-047 | Is the 100-piece seniority threshold applied to `leads.quantity` as a whole, or to a per-size or per-colour total? | erd open q 5 | "A lead of 100 pieces or more" (brief L31). | `erd.md:141` | The seniority gate query (SRS-017); its unit test. | A 300-piece order split into three 100-piece size lines passes the gate for a junior salesperson — the demo's own scenario. | open |

---

## 6. Assignment and the lock

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-048 | The concurrency-token shape for the assignment lock: `rowversion`, `UPDLOCK`, serializable isolation, advisory lock, application mutex or queue. | srs OQ-14; ADR-0004; uml `PENDING`; architecture `PENDING` | "a lead is assigned inside a lock, so two leads at the same moment never break the fewest-open rule; one owner per open lead" (brief L48) — the requirement, not the mechanism. | `srs.md:507`; `docs/adr/0004-lead-assignment-inside-a-lock.md:51`; `uml.md:148`; `architecture.md:118` | The assignment transaction, the per-minute job's reassignment, SRS-059 and SRS-060. | The lock is written against a mechanism the chosen database does not honour; the concurrency test passes on a laptop and fails under load. | answered 2026-12-22 — a `SERIALIZABLE` transaction. `docs/adr/0010-serializable-assignment-lock.md` |
| GR-049 | What does `POST /leads` answer when a lead cannot be assigned because nobody is eligible? | srs OQ-13; uml `PENDING`; architecture `PENDING` | "the lead waits and the sales manager gets an in-app notice" (brief L33) — no status code. | `srs.md:506`; `uml.md:150`; `architecture.md:119` | The lead-creation error path, its API test, the story's acceptance criterion. | The API test asserts a code nobody ruled on; a wrong code here is a visible contract break. | open |
| GR-050 | What happens when two check-ins race for one waiting lead? | srs OQ-22; ADR-0005 | "it is given out at the next check-in" (brief L33–L34). | `srs.md:515`; `docs/adr/0005:66` | The check-in handler's transaction; SRS-023's concurrency test. | Two check-ins both claim the same waiting lead, or one waiting lead is given to nobody and silently lost. | open |
| GR-051 | When several leads are waiting and several people check in, in what order are the waiting leads given out? And is a waiting lead retried on every check-in, or only on the next one that produces an eligible candidate? | brd OQ-21; uml `PENDING` | "it is given out at the next check-in" (brief L33–L34). | `brd.md:219`; `uml.md:159` | The check-in handler's queue order; its test. | Waiting leads are handed out in an arbitrary order, so an older lead waits behind a newer one — the six-day wait, in miniature. | open |
| GR-052 | A duplicate submission — a second check-in, a second identical roster entry — is answered 409 or 422? §Build item 8 lists both as valid and does not say which applies to a duplicate. | srs OQ-12 | Nothing. | `srs.md:505` | The duplicate error paths; their API tests. | Two endpoints answer the same event with two different codes, and the API tests assert whichever the agent happened to pick. | open |

---

## 7. Notifications

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-053 | The in-app notice mechanism: how a notice is stored, delivered (pull on load, poll, or a pushed channel), surfaced (badge, panel, toast), read or seen state, marking as read, and how long a notice is kept. | brd OQ-10; srs OQ-07; ADR-0005; erd open q 13; uml `PENDING`; use-cases `PENDING`; architecture `PENDING` | "an in-app notice" three times (brief L32, L33, L36) and a `notifications` table (brief L45). Nothing else. | `brd.md:198`; `srs.md:500`; `docs/adr/0005:62`; `erd.md:149`; `uml.md:149`; `use-cases.md:174`; `architecture.md:116` | Requirements 9, 10 and 11 each end in a notice. The `notifications` table, the front-end notice surface, three acceptance criteria, the demo. | The delivery half of requirements 9, 10 and 11 is silently dropped, and the demo shows a lead moving with nobody being told. | open |

---

## 8. Data model

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-054 | The column, key and index design of the ten main tables. | srs OQ-34; erd "What this diagram does not decide" | Table names only (brief L45). | `srs.md:527`; `srs.md:217`; `erd.md` closing section | Every migration; every query; every API response body. | Two agents write two schemas for the same table, and the migrations cannot be merged. | partially answered 2026-12-23 — every table's primary key and every foreign key is a GUID, and the columns of `customer_notes` are named. The columns, indexes, nullability and constraints of the other ten tables are still open. `docs/adr/0015-keys-seniority-and-customer-notes.md` |
| GR-055 | The shape of `leads.sizes` and `leads.colours` — one free-text field each, or a list of size-colour pairs with a count per pair? | erd open q 1 | "the quantity, sizes, colours and deadline" (brief L18); "mixed sizes and colours" (brief L7–L8). | `erd.md:137` | The lead form, the lead detail screen, server-side validation of a lead. | A text blob cannot be validated on the server (§Build item 8), so a malformed order is accepted and the 422 rule is unmet. | answered 2026-12-23 by Kashfia: **free text, one required field each** (`leads.sizes`, `leads.colours`, `nvarchar`). The server checks presence only. `memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md` |
| GR-056 | Where is a lead's money amount recorded? Requirement 2 lists quantity, sizes, colours and deadline and no amount; requirement 12 needs won revenue; the tech-spec table names no amount column. | brd OQ-35; srs OQ-18; ADR-0007; erd open q 11 | "sees their won revenue against it" (brief L38). | `brd.md:243`; `srs.md:511`; `docs/adr/0007-money-in-taka.md:41`; `erd.md:147` | Requirement 12 entirely; `GET /targets/me`; the report; the target screen. | Won revenue cannot be computed at all, so requirement 12 and `GET /targets/me` have no defined body. | open |
| GR-057 | The numeric type for money and the rounding rule. The sources state only "taka (BDT), shown with its sign". | srs OQ-24; ADR-0007 | Nothing. | `srs.md:517`; `docs/adr/0007:45`; `srs.md:319` | The money column type; every sum; the report and target figures. | A float is used for money and the totals drift; or two agents pick two types and the migration conflicts. | open |
| GR-058 | Which sign is shown for money — the letters `BDT`, a currency symbol `৳`, or both? | brd OQ-38 | "Money is in taka (BDT) and shown with its sign" (`instructions.md` §Every HR and CRM project item 7). | `brd.md:246`; `srs.md:317` | Every screen that shows money; the report; the target screen. | The target screen and the report show money differently, and the checker's screenshots disagree with the README. | open |
| GR-059 | Do "confirmed orders" exist as a concept in this system at all? §You decide names them; the tech specs contain no orders table and no order endpoint. | brd OQ-36; srs §11 | "Whether the target counts won leads or confirmed orders" (brief L54). | `brd.md:244`; `srs.md:459`–`srs.md:483` | The brief's single `You decide` item (GR-069). | The team picks "confirmed orders" and then has to invent an entire entity, table and endpoint with no requirement behind it. | open |
| GR-060 | How do "a monthly target on their employee record" (brief L38) and the tech-spec `targets` table (brief L45) reconcile — a column on `employees`, a row in `targets`, or both? And is `targets` one row per employee per month, or one row per employee holding the current month? | srs OQ-20; erd open q 6 | Both are stated, in two places. | `srs.md:513`; `srs.md:211`; `erd.md:142` | The `targets` table's shape; `GET /targets/me`; the target screen. | The target is written twice, in two places, and the two drift apart. | open |
| GR-061 | Does `lead_owner_history` record the reason for each ownership change, and is the reason required? Which parties (from, to) does it record? | srs OQ-38; erd open q 15 | "Key changes (who moved an order, who overrode a warning) are kept in a history" (`instructions.md` §Build item 11). | `srs.md:531`; `erd.md:151` | The `lead_owner_history` table; the history screen. | A reassignment is recorded with no reason, and the audit trail cannot answer why a lead moved — the question the incident raised. | open |
| GR-062 | Which changes are kept in a history, and for how long? §Build item 11 requires key changes to be kept; the brief names only `lead_owner_history`. | brd OQ-40 | Nothing about retention. | `brd.md:248` | The history tables; the retention rule; the deployment plan's backup section. | Retention is invented, or history grows without bound and the backup window is wrong. | open |
| GR-063 | What does a customer's "history" contain — leads, quotations, a contact log, notes, or something else? Does a customer record need anything beyond a name? | brd OQ-37; erd open q 12 | "Customers, with their history" (brief L17). | `brd.md:245`; `erd.md:148` | The `customers` table; the customer screen; requirement 1. | The customer screen is built with no content and requirement 1 is met on paper only. | answered 2026-12-23 — a customer's history is every lead naming that customer, plus a contact log held in a new eleventh table `customer_notes`. `docs/adr/0015-keys-seniority-and-customer-notes.md` |
| GR-064 | Does `roster_entries` store a calendar date, or a weekday plus a week? | erd open q 8 | "a weekly roster: who works which day and shift" (brief L26). | `erd.md:144` | The `roster_entries` table; whether the roster repeats across weeks. | A weekday-plus-week roster cannot express a one-off change, and the roster screen cannot show a specific date. | open |
| GR-065 | Is there a separate customer screen, or do customers appear only inside a lead? | use-cases `PENDING` | "Customers, with their history" (brief L17). | `use-cases.md:173` | The front-end screen list; the `parts` entry. | A customer screen is built that nothing requires, or requirement 1 has no screen at all. | open |
| GR-066 | Are the ten key endpoints the complete API, or does the design add endpoints for customers, employees and notifications? | srs OQ-35; ADR-0008; use-cases | "Key endpoints" (brief L46) — the word "key", and the table is a starting point (brief L50). | `srs.md:528`; `srs.md:256`; `brd.md:167` | The OpenAPI document; the Postman collection; the route list. | The OpenAPI file omits an endpoint the code has, which §Build item 1 forbids, or adds one no requirement backs. | open |
| GR-067 | What is a "next follow-up date"? Who sets it, when, what its default is, and what happens when it passes. | brd OQ-11; srs OQ-08 | Nothing. MR-6 requires it; the brief never mentions it. | `brd.md:199`; `srs.md:501`; `srs.md:312` | `leads.next_follow_up_date`; the lead form; MR-6's enforcement. | A required field with no default blocks lead creation, or MR-6 is dropped and open leads have no follow-up at all. | open |
| GR-068 | The scope of Bangla support: which fields accept Bangla, how search matches across scripts, and what "printing" covers in this system. | brd OQ-34; srs OQ-29 | "Names, letters and searches work in Bangla as well as English, from saving to printing" (`instructions.md` §Every HR and CRM project item 4). | `brd.md:237`; `srs.md:522`; `srs.md:302` | Collation and search; every input; any printed output; MR-4. | A Bangla name is saved and then not findable, so MR-4 is broken in a way no English test catches. | open |
| GR-069 | Which language does each persona work in, and is the interface itself bilingual? | personas OQ-51 | Nothing. | `personas.md:172` | The interface language; the label set; the UAT scenarios. | The UI ships in English only and the Bangla requirement is met for data but not for people. | open |
| GR-070 | The exact wording of every label, in English and in Bangla. | use-cases `PENDING` | "Screens look made for the job: real labels" (`instructions.md` §Code and Git item 6). | `use-cases.md:177` | Every screen; the UI tests that assert on text. | Two agents write two label sets and the UI tests assert on strings that no longer exist. | open |

---

## 9. Reporting and targets

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-071 | How is "how fast each lead was first contacted" measured — from creation or from assignment, in wall-clock hours or working hours, and to what event? | brd OQ-22; srs OQ-33 | "with how fast each lead was first contacted" (brief L20). | `brd.md:220`; `srs.md:526`; `srs.md:66` | Requirement 4's report column (SRS-006); `leads.first_contacted_at`; the report test. | The report's headline number — the one that measures the six-day wait — is computed two different ways in the report and the test. | open |
| GR-072 | **The brief's single `You decide` item: does the target count won leads or confirmed orders?** | brd §6; srs §11; architecture `PENDING` | "Whether the target counts won leads or confirmed orders" (brief L54); "sees their won revenue against it" (brief L38). | `brd.md:153`–`brd.md:172`; `srs.md:459`–`srs.md:483`; `architecture.md:122` | Requirement 12; `GET /targets/me`; the target screen; the SRS's required "choice and its reason". | The SRS records a choice no human made. `instructions.md` §Plan before code item 6 requires the choice **and its reason** in the SRS; an agent's choice has no reason to give. | answered 2026-12-22 — the target counts **won leads**, with the reason. `aidlc-docs/srs.md` §11, `brd.md` §6, `prd.md` §7 |
| GR-073 | Each salesperson's monthly target figure. | personas OQ-48 | "Each salesperson has a monthly target on their employee record" (brief L38) — no amount. | `personas.md:169` | The seed data; the target screen; the demo. | Invented taka amounts are committed to a public repo, or the target screen has nothing to show. | open |
| GR-074 | Does the lead list default to the current month or to all open leads? | use-cases `PENDING` | Nothing. | `use-cases.md:176` | The lead list screen; its UI test. | The list shows a month with no leads and the demo appears empty. | open |

---

## 10. Testing and QA

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-075 | Which QA automation tool — `playwright` or `cypress`? | brd OQ-3 | Nothing. | `brd.md:186`; `instructions.md` §Test item 4; §Hand in item 3 | The `e2e/` folder, its `parts` entry, its config, its CI step. | The UI tests are written for one runner and the `parts` line names the other; the checker's fresh-clone run fails. | open |
| GR-076 | Are the coverage percentages binding or illustrative? §Test item 8 requires a coverage report per part; its *For example* line says "API 80%, web 65%". | — (raised here; `srs.md:435` states them as targets) | Nothing. | `instructions.md` §Test item 8; `srs.md:435` (SRS-103); `AGENTS.md` §Running and verifying | The coverage gate; the CI pipeline's pass condition. | A CI gate fails the build on a threshold that was only ever an example, or a required threshold is never enforced. | open |
| GR-077 | Are "at least 8 stories", "each function's complexity 15 or less" and "under 5% of the code duplicated" binding rules or illustrations? All three appear in *For example* lines. | — (raised here; `srs.md:453`, `srs.md:459` state them as clauses) | Nothing. | `instructions.md` §Plan before code item 2; §Code and Git item 3; `srs.md:453`; `srs.md:459` | The linter configuration; the story count; the complexity gate. | A linter rule is written to a number that was only an example, and a build fails on invented criteria. | open |
| GR-078 | The seed data volumes — how many users per role, customers, leads, roster entries, leave requests and attendance records. And must the seed replay the brief's demo scenario? | brd OQ-14; srs OQ-11; SRS-080 | Headcount only (brief L8). §Build item 4 gives an example volume for another project. | `brd.md:207`; `srs.md:504`; `srs.md:356` | The seed loader; the demo from a fresh clone; the UAT scenarios. | The demo cannot be replayed from a fresh clone — brief L62–L63 — which is the acceptance demonstration. | open |
| GR-079 | Paging: which lists are paged, and what are the page size, its default and maximum, the default sort and the default filters? | brd OQ-39; srs OQ-30; use-cases `PENDING` | "Lists that can grow are paged, and can be sorted or filtered as the brief asks" (`instructions.md` §Build item 9). | `brd.md:247`; `srs.md:523`; `use-cases.md:175` | Every list endpoint; every list screen; their API and UI tests. | Two endpoints page differently, and an API test asserting a page size fails against the implementation. | open (sort and filters) — page size answered 2026-12-23 by Kashfia: **default 20, maximum 100**; an out-of-range value is clamped (the shared `PageQuery`). `memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md`. Still open: the default sort (leads proposed earliest deadline first), the default filters, and which other lists are paged |

---

## 11. Delivery and submission

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-080 | What are the submission deadline and the "results are out" date? `instructions.md` refers to both and states neither. | brd OQ-41 | Nothing. | `brd.md:254`; `instructions.md` §Hand in item 6; §Before you start item 2 | The whole schedule; when the repo may go private. | Work is planned against an invented date, and the last commit lands after the real deadline. | open |
| GR-081 | What is the team's name, and what is the public repo's owner/name? | brd OQ-42 | Nothing. | `brd.md:255`; `instructions.md` §Hand in item 2 | `SUBMISSION.md`'s `name` and `repo` fields. | `SUBMISSION.md` carries a name nobody chose, and the trainer's learner list is wrong. | open |
| GR-082 | Is `_bmad/` committed or not? §Plan before code item 4 and the hand-in checklist require it committed; §Code and Git item 5 forbids committing AI tool folders. | brd OQ-43; `AGENTS.md` §Known pitfalls | Nothing. The paper contradicts itself. | `brd.md:256`; `instructions.md` §Plan before code item 4; §Code and Git item 5; §Hand in checklist; `AGENTS.md:77` | The hand-in checklist; the repo's contents. | A checker rejection on the `_bmad/` rule costs the submission, and the two rules cannot both be satisfied. | answered 2026-12-22 — commit **neither** `_bmad/` nor `.specsmd/`; `memory-bank/` is committed. The §Hand in checklist item "_bmad/ is committed" is therefore unticked. `aidlc-docs/audit.md` |
| GR-083 | Who repoints BMad's `core.output_folder`, and when? **Observed on disk 2026-12-22: `_bmad/config.toml` already reads `output_folder = "{project-root}/aidlc-docs"`, and `_bmad-output/` exists and is empty.** No human ruling records the change. | brd OQ-44 | Nothing. | `brd.md:257`; `_bmad/config.toml`; `_bmad-output/` | Where BMad writes every business document. | A later refresh reverts the path and the documents land where the checker does not read them. | open |
| GR-084 | Where does the checker read the BRD and its siblings, and are the Excel twins mandatory? §Plan before code item 2's example names `aidlc-docs/inception/requirements/brd.md` and `aidlc-docs/brd.xlsx`; the actual file is `aidlc-docs/brd.md`, and no `.xlsx` file exists anywhere in `aidlc-docs/`. | — (raised here) | Nothing. | `instructions.md` §Plan before code item 2; `aidlc-docs/brd.md` (actual path); `AGENTS.md:13` | Where every business document is written; whether `.xlsx` twins must be produced. | The documents are written at the wrong path or the Excel twins are skipped, and the checker finds neither. | open |
| GR-085 | The AI-DLC rules are absent. §Before you start item 5 says to point the assistant at `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md` and that "the starter has it". **No `.aidlc/` directory exists in this repository.** | — (raised here) | Nothing. | `instructions.md` §Before you start item 5; `AGENTS.md:33`; repository root listing | The AI-DLC workflow itself, and the approval gates it runs. | The workflow is run from a reconstructed or borrowed copy — `AGENTS.md:33` explicitly forbids copying FleetManagement's — and the gates are not the real ones. | open |
| GR-086 | The starter's own files are absent. §Build item 12 says "Keep the starter's .gitignore"; §Test item 5 says "the starter has Makefile.example"; §Hand in item 2 says the starter has `SUBMISSION.md`; ADR-0008 notes `SUBMISSION-FORMAT.md` "is not present in this repository". **None of `.gitignore`, `.gitattributes`, `Makefile.example`, `SUBMISSION.md` or `SUBMISSION-FORMAT.md` exists on disk.** | — (raised here); ADR-0008 | Nothing. | `instructions.md` §Build item 12; §Test item 5; §Hand in item 2; `docs/adr/0008-stack-and-database.md:29`; repository root listing | The `.gitignore` that must cover `.env` and every AI tool folder; the permitted-spelling list; the submission template. | A `.gitignore` is invented and misses an AI tool folder, or `.env` is committed — and old commits are scanned too. | open |

---

## 11a. Raised by the PRD and the epics

Neither document opened its own register. Both cite `BRD OQ-nn`, `SRS OQ-nn` and `personas OQ-nn` on every blocked
value. Two questions, however, appear in their text with no source id behind them.

| ID | Question | Original ids | Brief says | Evidence | Blocks | Cost of guessing | Status |
|---|---|---|---|---|---|---|---|
| GR-087 | Which stage transitions are legal? May a lead move backwards — `quotation` to `contacted`, `won` to `quotation`? And is a lead that reached `contacted` allowed to return to `new`? | — (raised by `prd.md:63`; the register below carries no id for it) | "Stages: new, contacted, quotation, won, lost" (brief L19) — the set, not the transitions. | `prd.md:63`: "whether a stage may move backwards, and which moves are legal — `Blocked: BRD OQ-15` is about which stages are open; **the legal transitions themselves are not stated anywhere and are not chosen here**" | `PATCH /leads/{id}/stage`'s validation; the lead lifecycle state machine; its unit test; story 006. | The state machine accepts a backwards move, so a lead that was already contacted goes back to `new` and the 2-hour clock restarts — the deadline becomes meaningless. Note that `uml.md:24`–`uml.md:33` draws only forward transitions and `won`/`lost` as terminal, which is a drawing, not a rule. | open |
| GR-088 | The OKR target bands. All seven are unset. | — (raised by `prd.md` §8) | Nothing. The brief supplies no revenue figure, no lead count, no response time and no adoption number. | `prd.md:230`–`prd.md:240`: every band reads `[set at the A3 HITL — sponsor owns the band]` | The PRD's §8 objectives; the acceptance thresholds a release is judged against; the UAT exit criteria. | An agent invents a percentage and the whole release is judged against a number no sponsor set. | open |

**Note on `uml.md:50`.** The reassignment diagram draws `ownB --> ownA : 2 working hours pass again`. Read literally, that
is a lead cycling back to the salesperson who already lost it — which is one of the readings GR-038 asks about, not a
ruling on it. The diagram is labelled "the owner, not the stage" and its closing table lists the same question as
`PENDING` (`uml.md:155`). GR-037 and GR-038 stay open.

### 11a.1 A cross-reference defect found while consolidating

`aidlc-docs/qa-checkpoints.md:37` cites **`SRS OQ-50`** on QA-01 ("stores an employee carrying a role, a seniority and a
login"). **`aidlc-docs/srs.md` §12 has no OQ-50** — it ends at OQ-41. The id that does exist is **`personas OQ-50`**,
"Whether the login identifier is an email address, a username or something else" (`personas.md:171`), which is exactly
what QA-01 is blocked on. The correct citation is `personas OQ-50`, i.e. **GR-011**.

This is recorded, not fixed: `qa-checkpoints.md` belongs to another writer. It is the only out-of-range id across the
PRD, the epics, the 24 stories and the QA checkpoints — every other citation resolves to a real row.

**`SRS OQ-11` — the seed data volumes — is cited by no document at all.** `srs.md:504` raises it and `srs.md:356`
(SRS-080) points at it, but no story, epic, capability or checkpoint names it. It is GR-078 below, and it blocks the
seed loader and the demo from a fresh clone.

---

## 12. What this register does not contain

- **No decision.** Every row was `open` when this register was written, and no row may be closed by an agent. Seven rows
  have since been closed by human rulings on 2026-12-22 and are marked `answered` in their own `Status` cell:
  **GR-001, GR-002, GR-003, GR-004, GR-048, GR-072, GR-082**. The other 81 rows are still `open`.
- **No recommendation where the evidence is thin.** Where a row offered a reading — GR-072 and GR-059 both note that
  requirement 12 says "won revenue" — that reading was a proposal for a human to confirm or reject. GR-072 has since
  been ruled on; GR-059 has not, and its reading is still only a proposal.
- **No value copied from a sibling project.** The sibling project on this machine has its own rulings and its own OQ numbers; neither is used here.
- **No number that the brief and `instructions.md` do not supply.** Every figure quoted in this register appears in one of those two files.

---

## 13. How to answer

Reply with the `GR-nnn` id and the choice, or the rule in your own words. Do not answer a source id: `brd.md` OQ-15,
`srs.md` OQ-15 and `personas.md` OQ-45 are three different questions.

Two shortcuts:

1. **Answer §1 first.** GR-001 … GR-004, GR-027, GR-048, GR-049, GR-037, GR-036 and GR-053 unblock the largest amount
   of work per answer.
2. **Park a row** — say "park GR-nnn" and the affected story is marked `Blocked: GR-nnn` rather than guessed. The
   marker is visible, so nothing is silently decided.

**Note on the existing markers.** `aidlc-docs/prd.md` and `aidlc-docs/epics.md` already carry `Blocked: BRD OQ-nn`,
`Blocked: SRS OQ-nn` and `Blocked: personas OQ-nn` markers. Those ids are the three source registers, not this one. The
`GR-nnn` id is the authoritative handle from now on; the source id stays valid for finding the original wording.

Every answer belongs in the `[Answer]:` line of the AI-DLC question that covers it, per `instructions.md` §Before you
start item 6. **No agent may write an answer on the human's behalf.**
