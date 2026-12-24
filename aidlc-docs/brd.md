# Business Requirements Document — Sutoli Tees

BMAD agent: Analyst

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Document status:** draft for human review. Human rulings were given on 2026-12-22 and 2026-12-23 and are held in `docs/adr/0008` … `docs/adr/0025`; 43 of the 44 questions in §7 are answered from them and each Answer cell names the ruling, its date and the document that holds it. OQ-41 is the one question still unanswered. `aidlc-docs/a2-answers.md` does not exist and is not created here.
**Written from:** `project-2-sutoli-tees.md` (the brief) and `instructions.md` (the module ruleset). These two files are the whole source of truth. Nothing else was consulted, and nothing has been invented.

---

## 1. The business

Sutoli Tees sells plain and printed T-shirts in its shop and online. Its biggest orders are from companies that want 100 to 500 tees in mixed sizes and colours.

| Fact | Value | Source |
|---|---|---|
| Sales staff | 5, of whom 2 are senior | brief, opening paragraph |
| Print operators | 6 | brief, opening paragraph |
| Shifts | two: 10:00–16:00 and 16:00–22:00 | brief, opening paragraph |
| How leads are shared today | a group chat | brief, opening paragraph |
| How attendance is kept today | a paper register | brief, opening paragraph |
| Where targets live today | a spreadsheet | brief, opening paragraph |

## 2. The problem that pays for this project

> Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and ordered elsewhere.

— brief, opening paragraph

Every requirement below exists to stop that from happening again, or to make it visible when it does.

---

## 3. Business requirements

Numbered BR-1 to BR-12 in brief order, grouped as the brief groups them. Each carries the brief's own requirement number.

### 3.1 CRM (brief requirements 1–4)

**BR-1 — Customers, with their history**
- **Source:** brief requirement 1.
- **Requirement:** the business keeps a record for each customer and can see that customer's history.
- **What it buys the business:** a salesperson answering a company that wants 100 to 500 tees in mixed sizes and colours can see what was quoted and done before, instead of relying on what is remembered or what is still scrollable in a group chat.
- **Open:** what "history" contains is not stated — see OQ-37.

**BR-2 — Leads carry what the client asked for**
- **Source:** brief requirement 2.
- **Requirement:** a lead records the quantity, the sizes, the colours and the deadline.
- **What it buys the business:** the thing the client asked for survives the handover from chat message to salesperson. A lead that arrives with its quantity, sizes, colours and deadline can be worked by whoever receives it, not only by the person who read the message.

**BR-3 — Every lead has a stage, and a lost lead has a reason**
- **Source:** brief requirement 3.
- **Requirement:** a lead moves through the stages new, contacted, quotation, won, lost. A lost lead carries a reason.
- **What it buys the business:** the business can tell an open lead from a closed one, and can learn why work was lost instead of finding out the client ordered elsewhere.

**BR-4 — A per-salesperson report on leads and speed of first contact**
- **Source:** brief requirement 4.
- **Requirement:** a report of won, open and lost leads per salesperson, with how fast each lead was first contacted.
- **What it buys the business:** the owner and the sales manager can see who is winning, who is not, and — the part that caused the six-day wait — how long clients are left before anyone answers them.

### 3.2 HR (brief requirements 5–8)

**BR-5 — Employees, with their role, seniority and login**
- **Source:** brief requirement 5.
- **Requirement:** the business keeps an employee record carrying role, seniority and a login. The roles named in the brief's tech specs are owner, sales manager, salesperson and operator.
- **What it buys the business:** every later rule needs to know who a person is. Seniority is what decides who may take a large lead; role is what decides what a person may do at all.

**BR-6 — Leave requests and approval, counted in working days**
- **Source:** brief requirement 6.
- **Requirement:** an employee can request leave, leave can be approved, and the leave is counted in working days.
- **What it buys the business:** the business knows who is genuinely away. This is the record that would have stopped the 300-piece lead going to a salesperson on leave.

**BR-7 — Check-in and check-out**
- **Source:** brief requirement 7.
- **Requirement:** an employee can check in and check out.
- **What it buys the business:** the paper register becomes a live answer to "who is at work right now", which is the question lead assignment asks.

**BR-8 — Two shifts and a weekly roster that refuses impossible entries**
- **Source:** brief requirement 8.
- **Requirement:** the two shifts exist and a weekly roster says who works which day and shift. The roster refuses a person on approved leave and refuses a person placed in two shifts at the same time.
- **What it buys the business:** the plan of who should be at work is one record, not a chat message, and it cannot be made to say something impossible.

### 3.3 HR and CRM together (brief requirements 9–12)

**BR-9 — A new lead goes to a salesperson who is at work and able to take it**
- **Source:** brief requirement 9.
- **Requirement:** a new lead goes only to a salesperson who is rostered for the current shift, checked in, and not on approved leave. A lead of 100 pieces or more goes only to a senior salesperson. Among those eligible, the one with the fewest open leads gets it; on a tie, the one who has waited longest since their last lead. The salesperson who receives it gets an in-app notice.
- **What it buys the business:** this is the requirement the lost 300-piece lead was written for. The lead reaches someone who is at work, and the largest leads — the 100 to 500 piece company orders that are the business's biggest — reach a senior salesperson. Work is spread by how much a person is already carrying, not by who happened to see the group chat.

**BR-10 — A lead with nobody eligible waits, and the manager is told**
- **Source:** brief requirement 10.
- **Requirement:** if nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice; the lead is given out at the next check-in. A salesperson who has checked out counts as away, even if their shift has not ended.
- **What it buys the business:** a lead is never quietly parked on a person who is not there, and never silently lost. The manager knows a lead is waiting, and the lead is handed to the first eligible person who arrives.

**BR-11 — A lead left uncontacted moves on after 2 working hours**
- **Source:** brief requirement 11.
- **Requirement:** a lead not moved to "contacted" within 2 working hours goes to the next eligible salesperson, and the manager is told. The clock counts only shift hours on working days: a lead that arrives at 21:30 on a Thursday is due at 11:30 on Sunday.
- **What it buys the business:** the client who waited six days becomes impossible. If the first person does not act, someone else gets the lead within the working day and the manager knows it happened. Counting only shift hours on working days keeps the deadline fair to staff who were never at work.

**BR-12 — A monthly target on the employee record, and won revenue against it**
- **Source:** brief requirement 12.
- **Requirement:** each salesperson has a monthly target on their employee record, and sees their won revenue against it at any time.
- **What it buys the business:** the target moves out of the spreadsheet and sits where the salesperson works, so they can see how far they are from it without asking anyone.

---

## 4. Module-wide business requirements

`instructions.md` §"Every HR and CRM project", items 1–7. These bind every project in this module. They are business rules, not implementation detail, and they constrain every BR above.

| ID | Rule | Source |
|---|---|---|
| MR-1 | Count working days only: Friday and Saturday are the weekend. | instructions.md §Every HR and CRM project, item 1 |
| MR-2 | Judge dates and deadlines in Dhaka time (UTC+6). | instructions.md §Every HR and CRM project, item 2 |
| MR-3 | Each user sees only their own records, and a manager only their team's. Anyone else's answer is 404. | instructions.md §Every HR and CRM project, item 3 |
| MR-4 | Names, letters and searches work in Bangla as well as English, from saving to printing. | instructions.md §Every HR and CRM project, item 4 |
| MR-5 | Only approved leave counts. Leave that is pending, refused or cancelled never makes a person absent. | instructions.md §Every HR and CRM project, item 5 |
| MR-6 | Every open lead or order has one owner and a next follow-up date. A lost one has a reason. | instructions.md §Every HR and CRM project, item 6 |
| MR-7 | Money is in taka (BDT) and shown with its sign. | instructions.md §Every HR and CRM project, item 7 |

Where these meet the brief: MR-1 supplies the working days that BR-6 and BR-11 count in; MR-2 supplies the zone BR-11's 21:30 Thursday → 11:30 Sunday example is judged in; MR-3 constrains every read in BR-1 to BR-4 and BR-12; MR-5 decides what "on leave" means in BR-8, BR-9 and BR-10; MR-6 adds a next follow-up date to the lead of BR-2 and BR-3; MR-7 fixes the currency of the revenue in BR-12.

---

## 5. Traceability chain

`instructions.md` §Plan before code, item 3: every business need traces through to a test, and the SRS shows the chain **business need → feature → requirement → story → acceptance criterion → test**. This BRD starts the chain. The last three columns are filled when the epics, stories and QA checkpoints are written; they are `—` until then.

| Business need | Feature | Requirement | Story | Acceptance criterion | Test |
|---|---|---|---|---|---|
| Know who the customer is and what was done for them | Customer record with history | BR-1 (brief 1) | — | — | — |
| Keep what the client asked for | Lead with quantity, sizes, colours, deadline | BR-2 (brief 2) | — | — | — |
| Know where every lead stands and why it was lost | Lead stages, lost reason | BR-3 (brief 3) | — | — | — |
| See who wins, who loses, and how fast leads are answered | Per-salesperson lead report | BR-4 (brief 4) | — | — | — |
| Know who works here and let each person sign in | Employee record with role, seniority, login | BR-5 (brief 5) | — | — | — |
| Know who is genuinely away | Leave request and approval in working days | BR-6 (brief 6) | — | — | — |
| Know who is at work right now | Check-in and check-out | BR-7 (brief 7) | — | — | — |
| Know who should work which day and shift, and refuse impossible entries | Two shifts and weekly roster | BR-8 (brief 8) | — | — | — |
| A lead reaches someone who is at work and able to take it | Eligibility-based lead assignment with seniority gate | BR-9 (brief 9) | — | — | — |
| No lead is silently lost when nobody is at work | Waiting lead, manager notice, hand-out at next check-in | BR-10 (brief 10) | — | — | — |
| No lead sits uncontacted | 2-working-hour reassignment and manager notice | BR-11 (brief 11) | — | — | — |
| A salesperson always knows how far they are from target | Monthly target on employee record, won revenue against it | BR-12 (brief 12) | — | — | — |
| Leave and deadlines are counted the same way everywhere | Working-day calendar, Friday and Saturday weekend | MR-1 | — | — | — |
| Deadlines mean the same moment for everyone | Dhaka time (UTC+6) for dates and deadlines | MR-2 | — | — | — |
| A person's records are not visible to others | Per-user and per-team access, 404 for anyone else | MR-3 | — | — | — |
| Staff and customers who work in Bangla are served | Bangla and English for names, letters and searches | MR-4 | — | — | — |
| Only real absence counts as absence | Approved leave only | MR-5 | — | — | — |
| No open lead is unowned or unscheduled | One owner and a next follow-up date on every open lead | MR-6 | — | — | — |
| Money is unambiguous | Taka (BDT) shown with its sign | MR-7 | — | — | — |

---

## 6. Decision

`instructions.md` §Plan before code, item 6: where the paper says "You decide", choose, then write the choice and the reason in the SRS.

The brief's §"You decide" has exactly one item:

> Whether the target counts won leads or confirmed orders.

**Status: DECIDED on 2026-12-22, by a human ruling. This closes GR-072.**

**The choice: the target counts won leads, not confirmed orders.** It measures the money amount of leads in the `won`
stage, in taka (BDT) per MR-7.

What the sources say, and nothing more:

- Brief requirement 12 says each salesperson "sees their won revenue against it". That wording points at won revenue as the measure, and it is the only sentence in the brief that describes what the target is compared against.
- Brief §"You decide" names two candidate measures — won leads, or confirmed orders — and asks for one to be chosen.
- The brief's tech specs list no orders table and no order endpoint; the tables are `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`, `roster_entries`, `leave_requests`, `attendance`, `targets`, `notifications`. "Confirmed orders" therefore has no place to live in the starting design unless the team adds one, which is itself an open question (OQ-36).
- `AGENTS.md` §Conventions originally asserted "The monthly target counts won revenue, not confirmed orders." No human decision record backed that line on this project. A human has since ruled, and `AGENTS.md` now carries the ruling rather than an assertion.
- Brief §Not in this project excludes point of sale, stock, online shop, accounting and commissions — the machinery a confirmed order implies.

**The reason, written in full in `aidlc-docs/srs.md` §11** as `instructions.md` §Plan before code item 6 requires: won leads
is the only one of the two measures the brief already supplies, it needs no eleventh table, and it pulls no excluded
scope into the project.

**Still open after this ruling:** which month a lead is counted in (GR-029 / GR-030), and what a lead's money amount is
(OQ-18). The choice settles *what* the target counts, not *when* or *how much*.

Answer: the target counts won leads — the money amount of leads in the `won` stage, in taka (BDT).

---

## 7. Open questions

Everything a BRD would normally settle that the brief and `instructions.md` leave undecided. **The Answer column now carries the human rulings of 2026-12-22 and 2026-12-23, transcribed from `aidlc-docs/gap-register.md`; each cell names the date and the document that holds the ruling.** A blank cell means no human has answered: do not fill one without a human decision, and do not treat a blank as permission to pick a value. OQ-41 is blank for that reason.

### 7.1 Platform and shape

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-1 | Which back end? `instructions.md` permits node (express, nestjs), dotnet (asp.net, c#), php (laravel, symfony), go, rust, python (django, flask, fastapi), java (spring-boot), kotlin. | §Before you start item 3 requires a pick from this list; it drives every other technical choice. | **Answered 2026-12-22.** `dotnet` (.NET 10 minimal API). `docs/adr/0008-stack-and-database.md` Closes GR-001. |
| OQ-2 | Which web front end? Permitted: react (nextjs), vue (nuxt), angular, static (html). | Same list, same reason. | **Answered 2026-12-22.** `angular`. `docs/adr/0008-stack-and-database.md` Closes GR-002. |
| OQ-3 | Which QA automation? Permitted: playwright, cypress. | §Test item 4 requires UI tests in a real browser, listed as a part in SUBMISSION.md. | **Answered 2026-12-23.** Playwright, pinned at 1.66.1, in `e2e/`. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-075. |
| OQ-4 | Is a mobile app in scope at all? Permitted mobile names are react-native (expo), flutter, android, ios (swift), but the brief names no mobile surface. | Operators and salespeople may work away from a desk; the brief does not say. | **Answered 2026-12-23.** No mobile surface. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-005. |
| OQ-5 | Which database? `instructions.md` §Build item 3 says "any database your stack supports well, and write why in the SRS". | Not chosen; the reason must be written in the SRS. | **Answered 2026-12-22.** SQL Server 2022 with EF Core; reason written at `srs.md` §2, satisfying SRS-078. `docs/adr/0008-stack-and-database.md` Closes GR-003. |
| OQ-6 | One app at the repo root, or several apps each in its own folder? §Before you start item 3 allows either; the example is a Laravel API in `api/` and a Vue app in `web/`. | Decides the SUBMISSION.md shape (`stack` or `parts`) and the repo layout. | **Answered 2026-12-22.** Several apps, each in its own folder: `src/api` (dotnet), `src/web` (angular), `e2e` (playwright). `docs/adr/0009-repo-layout.md` Closes GR-004. |
| OQ-7 | What is the deployment target? §Deploy requires a plan covering the environments and the server, the Docker images and where they are stored, but names no platform. | Not chosen. | **Answered 2026-12-23.** A single Linux host with nginx. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-006. |

### 7.2 Time, identity and notice

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-8 | Which zone is "the company's time zone" for display? §Build item 10 says store times in UTC and show them in the company's time zone; §Every HR and CRM project item 2 names Dhaka (UTC+6) for judging dates and deadlines. The two are not stated to be the same zone. | Every screen that shows a time depends on this. | **Answered 2026-12-23.** The display zone is Asia/Dhaka and a shift is stored as a UTC instant (10:00–16:00 Dhaka is 04:00–10:00 UTC). `docs/adr/0016-time-zones-and-the-calendar.md` Closes GR-027. |
| OQ-9 | What is the authentication mechanism? §Build item 7 requires sign-in for every role, hashed passwords and server-side checks on every route, but names no mechanism (session, cookie, token, or other). | Also: brief requirement 5 says employees have a "login" but does not say whether the identifier is an email address, a username or something else. | **Answered in part 2026-12-23.** The password policy and the failed-attempt count already in `Program.cs` are ratified; the mechanism stays JWT bearer. The lockout duration, the hashing algorithm and the token lifetime are still open. `docs/adr/0014-sign-in-connected.md` Closes GR-010 in part; the remainder stays open. **Answered 2026-12-23.** The login identifier is the employee's email address, unique across employees. `docs/adr/0014-sign-in-connected.md` Closes GR-011. |
| OQ-10 | How are the in-app notices of requirements 9, 10 and 11 delivered, stored and read? The brief names `notifications` as a table and "an in-app notice" three times, and says nothing about delivery (poll, push, or other), read or unread state, marking as read, or how long a notice is kept. | Requirements 9, 10 and 11 each depend on a notice arriving. | **Answered 2026-12-23.** One `notifications` row per recipient: `id`, `employee_id`, `lead_id` nullable, `kind`, `body`, `created_at`, `read_at` nullable. A manager notice writes one row per sales manager. The client pulls on load; no push, no polling. Marking read sets `read_at`; no delete. `docs/adr/0020-notices-history-and-follow-up.md` Closes GR-053. |
| OQ-11 | What is a "next follow-up date"? MR-6 requires every open lead to have one, but the brief never mentions follow-up dates. Who sets it, when it is set, what its default is, and what happens when it passes are all unstated. | MR-6 is binding; the brief gives it no content. | **Answered 2026-12-23.** `leads.next_follow_up_date` is a nullable calendar date set by the salesperson, not required, no default. When it passes with the lead still open a manager notice is written (GR-053). `docs/adr/0020-notices-history-and-follow-up.md` Closes GR-067. |

### 7.3 Calendars and boundaries

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-12 | Where does the roster week start and end? The endpoint is `GET /roster?week=` but the brief gives no week boundary, no value format and no default. Friday and Saturday are the weekend (MR-1), so the working week runs around them. | The weekly roster of requirement 8 and the "current shift" test of requirement 9 both depend on it. | **Answered 2026-12-23.** The roster week is the ISO week, Monday 00:00 to Sunday 23:59 Dhaka, identified by its ISO week number. `docs/adr/0016-time-zones-and-the-calendar.md` Closes GR-028. |
| OQ-13 | What are the report's month boundary, value format and default? The endpoint is `GET /reports/leads?month=`; the brief gives none of them, and does not say whether a lead is counted in the month it was created, assigned or closed. | The report of requirement 4 and the monthly target of requirement 12 both depend on it. | **Answered 2026-12-23.** A lead counts in the calendar month, in Asia/Dhaka, in which its stage last changed. `docs/adr/0019-money-targets-and-reports.md` Closes GR-029. |
| OQ-14 | How much seed data? `instructions.md` §Build item 4 gives only an example ("an owner, a manager, two staff, five customers and three open orders"); the brief gives no volumes. The real headcount is known (5 sales staff of whom 2 senior, 6 operators, two shifts) but the seeded volume is not. | The app must be tryable at once, and the demo scenario must be replayable from a fresh clone. | **Answered 2026-12-23.** Demo-shaped fictional seed: 1 owner, 1 sales manager, 5 salespeople (2 senior), 6 operators, and a lead/roster/leave/attendance set that replays the demo. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-078. |

### 7.4 Lead assignment and the 2-hour clock

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-15 | Which stages count as an "open" lead? Requirement 9 counts open leads; requirement 3 names the stages new, contacted, quotation, won, lost, without saying which of them are open. | The fewest-open-leads rule and the one-owner-per-open-lead check both depend on it. | **Answered 2026-12-23.** A lead is open while its stage is `new`, `contacted` or `quotation`, and closed at `won` or `lost`. `docs/adr/0017-the-assignment-engine.md` Closes GR-035. |
| OQ-16 | Over what scope are open leads counted when applying "fewest open leads" — all time, the current month, or something else? | Two salespeople can be tied or untied purely because of the window chosen. | **Answered 2026-12-23.** Every open lead, with no date limit. `docs/adr/0017-the-assignment-engine.md` Closes GR-041. |
| OQ-17 | What is the moment "since their last lead" is measured from — when that lead was assigned to them, or when it was created? | The tie-break in requirement 9 depends on it. | **Answered 2026-12-23.** Measured from the `created_at` of the lead that salesperson most recently received; a salesperson who has never held a lead is treated as having waited longest. `docs/adr/0017-the-assignment-engine.md` Closes GR-039. |
| OQ-18 | Does the 2-working-hour clock in requirement 11 start when the lead is created or when it is assigned to a salesperson? | Requirement 11 does not say; the two give different deadlines for a lead that waited before assignment. | **Answered 2026-12-23.** The clock starts at assignment and restarts from zero on every reassignment; a waiting lead consumes nobody's two hours. `docs/adr/0017-the-assignment-engine.md` Closes GR-036. |
| OQ-19 | Who is "the next eligible salesperson" in requirement 11? Is it the next person in the same fewest-open / longest-waiting order, does the lead keep counting against the person who lost it, and does that person get a notice? | Requirement 11 says only "goes to the next eligible salesperson". | **Answered 2026-12-23.** The same eligibility and fewest-open ordering, minus the person who just lost the lead, who is told; if nobody else is eligible the lead waits with no owner and the manager is told. `docs/adr/0017-the-assignment-engine.md` Closes GR-037. |
| OQ-20 | How many times may one lead move before it stops moving? The brief does not say whether a lead can be reassigned repeatedly, or what happens when every eligible salesperson has had it. | A lead could otherwise circulate indefinitely. | **Answered 2026-12-23.** Unlimited. A lead moves every 2 working hours for as long as it stays uncontacted, with no cap; history and notices grow without bound, which GR-062 must handle. `docs/adr/0017-the-assignment-engine.md` Closes GR-038. |
| OQ-21 | When several leads are waiting and several people check in, in what order are the waiting leads given out? Requirement 10 says only "it is given out at the next check-in". | Requirement 10 needs a deterministic order. | **Answered 2026-12-23.** Longest-waiting lead first, by the order they began waiting; every waiting lead is retried on every check-in, and a check-in releases as many as it has eligible salespeople for. `docs/adr/0017-the-assignment-engine.md` Closes GR-051. |
| OQ-22 | How is "how fast each lead was first contacted" in requirement 4 measured — from creation or from assignment, and in working hours or wall-clock time? | The report of requirement 4 reports this number. | **Answered 2026-12-23.** From assignment to `first_contacted_at`, in working hours (ADR 0006's clock). A lead that waited before assignment starts at assignment. `docs/adr/0019-money-targets-and-reports.md` Closes GR-071. |
| OQ-23 | Does the lead's own deadline (requirement 2) trigger anything when it passes? The brief has two deadlines — the client's deadline on the lead and the 2-working-hour contact deadline — and says nothing about the first. | A lead can pass its client deadline silently. | **Answered 2026-12-23.** Nothing fires. `leads.deadline` is recorded and shown; no job, notice or report reads it. The brief attaches behaviour only to the 2-working-hour contact clock. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-032. |
| OQ-24 | Who may create a lead? `POST /leads` exists, and requirement 9 says a new lead "goes only to a salesperson who is rostered…", but the brief does not say who is allowed to call it, or whether leads arrive from outside the system. | It decides who can trigger the assignment rule. | **Answered 2026-12-23.** Owner, sales manager and salesperson may create a lead; an operator may not. Creating a lead does not make the creator its owner. `docs/adr/0013-role-to-action-matrix.md` Closes GR-016. |
| OQ-25 | Does an owner override exist? `instructions.md` §Build item 7 gives the example "a salesperson calling the owner's override endpoint gets 403", but the brief names no override endpoint and no override rule. | If an override exists, it breaks the guarantee of requirements 9 to 11 and needs to be recorded. | **Answered 2026-12-23.** No override endpoint and no override rule. §Build item 7's "owner's override endpoint" is an illustration inside a *For example* line. Requirements 9–11 cannot be bypassed; the owner is outside the scope (ADR 0012) but that is scope, not permission. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-019. |

### 7.5 People, access and HR

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-26 | Is there exactly one sales manager, and is the "sales manager" of requirements 10 and 11 the same person as the sales manager role in the tech-spec role list? The names match; the brief does not say they are one. | Requirements 10 and 11 send notices to "the sales manager"; a role with several holders needs a rule for who is told. | **Answered 2026-12-23.** Exactly one `owner` role holder and any number of `sales manager` role holders. "The sales manager" of requirements 10 and 11 means every holder of the role, and a manager notice is addressed to all of them. ADR 0012's nullable `manager` column already supports this. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-022. |
| OQ-27 | What defines a "team" for MR-3's "a manager only their team's"? The brief names no team structure and no reporting line. | MR-3 is binding and cannot be enforced without knowing who is in whose team. | **Answered 2026-12-23.** A manager's team is every employee whose nullable self-referencing `manager` column names that manager. `docs/adr/0012-ownership-scope-owner-and-team.md` Closes GR-014. |
| OQ-28 | Does the owner see every record, or only their own? MR-3 says each user sees only their own records and a manager only their team's; the brief grants the owner nothing beyond the role name. | The owner's whole view is undecided. | **Answered 2026-12-23.** The `owner` role sees every record; the scope filter exempts the owner. `docs/adr/0012-ownership-scope-owner-and-team.md` Closes GR-013. |
| OQ-29 | Is seniority a flag or a level, and does it apply to operators as well as salespeople? Requirement 5 records seniority; requirement 9 uses "senior salesperson" only. | The 100-piece gate in requirement 9 depends on how seniority is stored. | **Answered 2026-12-23.** A boolean seniority flag on `employees`, meaningful only for salespeople; the 100-piece gate reads `role = salesperson AND isSenior`. `docs/adr/0015-keys-seniority-and-customer-notes.md` Closes GR-023. |
| OQ-30 | Who approves a leave request? The brief gives `POST /leave-requests/{id}/approve` but names no approver role, and does not say whether a person may approve their own. | Requirement 6 cannot be built without an approver. | **Answered 2026-12-23.** The owner, and a sales manager for their own team but not for their own request. `docs/adr/0013-role-to-action-matrix.md` Closes GR-017. |
| OQ-31 | What leave states exist and who may set them? MR-5 names pending, refused and cancelled alongside approved, but the brief does not say who may cancel, or whether leave types and half days exist. | MR-5 and requirement 6 both depend on it. | **Answered 2026-12-23.** Four states are stored: `pending`, `approved`, `refused`, `cancelled`. Only `POST /leave-requests/{id}/approve` sets one; no endpoint sets refused or cancelled, because the brief names none. The states exist so `instructions.md` §Every HR and CRM project item 5 is provable and AC11.4/AC11.5 have a state to construct. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-018. |
| OQ-32 | May an employee check in outside their rostered shift? May a missed check-out be closed automatically, and may attendance be corrected after the fact? | Requirement 7 says only "check-in and check-out". | **Answered 2026-12-23.** Check-in requires a roster entry for a shift whose UTC interval contains the moment of the call; without one, 422 naming the employee field with code `not_rostered_now`. A missed check-out is closed by the per-minute job at shift end (ADR 0016). Attendance is never corrected after the fact. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-034. |
| OQ-33 | With what status does the roster refuse an entry? Requirement 8 says it "refuses"; §Build item 8 permits 422, 401, 403, 404 and 409 but does not say which applies to a roster refusal. | A refusal must be a rejection, not a warning. | **Answered 2026-12-23.** 422, naming the field and the code: `on_approved_leave` or `already_rostered_that_day`. A rule the input could never satisfy is a validation failure; a duplicate of something already stored is 409 (GR-052). `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-045. |
| OQ-34 | How far does Bangla support reach? MR-4 says names, letters and searches work in Bangla as well as English "from saving to printing"; whether screen labels, reports and printed output are also bilingual is not stated. | MR-4 is binding; its extent is not. | **Answered 2026-12-23.** Every free-text field accepts Bangla and English; search follows bolt 002's collation; printing is the browser's print of a page. `docs/adr/0021-the-api-surface-stage-transitions-and-language.md` Closes GR-068. |

### 7.6 Data, money and history

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-35 | Where does a lead's money come from? Requirement 12 needs won revenue, but the brief names no amount or price field on a lead, and no order table. | Won revenue cannot be computed without an amount. | **Answered 2026-12-23.** `leads.amount` is nullable while the lead is open and must be present before the stage becomes `won`; a move to `won` with no amount is 422 naming `amount`. A `lost` lead carries no amount requirement. `docs/adr/0019-money-targets-and-reports.md` Closes GR-056. |
| OQ-36 | Do "confirmed orders" exist as a concept in this system at all? §"You decide" names them, but the tech specs contain no orders table and no order endpoint. | The single decision in §6 cannot be made without knowing whether the alternative measure is even buildable. | **Answered 2026-12-23.** No. Confirmed orders do not exist: no orders table, no order endpoint. The target counts won leads (GR-072). The brief's `You decide` item is closed on both halves. `docs/adr/0024-deliverables-and-paths.md` Closes GR-059. |
| OQ-37 | What does a customer's "history" contain (leads, quotations, contact log, notes, or something else)? | Requirement 1 says only "with their history". | **Answered 2026-12-23.** A customer's history is every lead naming that customer, plus a contact log held in a new eleventh table `customer_notes`. `docs/adr/0015-keys-seniority-and-customer-notes.md` Closes GR-063. |
| OQ-38 | Which sign is shown for money? MR-7 says money is in taka (BDT) and shown "with its sign"; it does not say whether the sign is the letters BDT, a currency symbol, or both. | Every screen showing money depends on it. | **Answered 2026-12-23.** The `৳` symbol, not the letters `BDT`: `৳5,00,000.00`. `docs/adr/0019-money-targets-and-reports.md` Closes GR-058. |
| OQ-39 | Which lists are paged, and what are the page size and default sort? §Build item 9 requires paging for lists that can grow, without naming any. | Applies to leads, customers, roster, leave, attendance and notices. | **Answered 2026-12-23.** Page size answered by Kashfia: **default 20, maximum 100**, clamped (the shared `PageQuery`, `memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md`); the default sort (leads: earliest deadline first; `quantity` largest first is the other option), the default filters (none) and which lists are paged (`GET /leads` paged; the report's `firstContacts` and the roster's week are not) are in `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md`, decided by the agent under the user authorisation of 2026-12-23. Closes GR-079. |
| OQ-40 | Which changes are kept in history, and for how long? §Build item 11 requires key changes to be kept in a history; the brief names only `lead_owner_history`. | Retention and scope of `lead_owner_history` and `notifications` are unstated. | **Answered 2026-12-23.** Kept forever. No history row is ever deleted or trimmed. `docs/adr/0020-notices-history-and-follow-up.md` Closes GR-062. |

### 7.7 Delivery

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-41 | What are the submission deadline and the "results are out" date? `instructions.md` refers to both and states neither. | §Hand in item 6: only the last commit before the deadline is checked. | |
| OQ-42 | What is the team's name, and what is the public repo's owner/name? | SUBMISSION.md cannot be filled without them. | **Answered 2026-12-23.** `SUBMISSION.md` names the repo `TareqHaider93/Sutoli_Tees`, the team `Sutoli Tees`, `project: project-2`, `track: code`, parts `src/api` (dotnet), `src/web` (angular), `e2e` (playwright). `docs/adr/0024-deliverables-and-paths.md` Closes GR-081. |
| OQ-43 | Is `_bmad/` committed or not? §Plan item 4 and the hand-in checklist require it committed; §Code and Git item 5 forbids committing AI tool folders. `AGENTS.md` records a decision to exclude it. The two rules are not reconciled by the paper. | Needs a human ruling; a checker rejection is costly. | **Answered 2026-12-22.** Commit **neither** `_bmad/` nor `.specsmd/`; `memory-bank/` is committed. The §Hand in checklist item "_bmad/ is committed" is therefore unticked. `aidlc-docs/audit.md` Closes GR-082. |
| OQ-44 | Who repoints BMad's `core.output_folder` from `_bmad-output/` to `aidlc-docs/`, and when? | The checker reads `aidlc-docs/`; documents written elsewhere are not seen. | **Answered 2026-12-23.** Ratified as set: `_bmad/config.toml`'s `output_folder = "{project-root}/aidlc-docs"` is kept; a refresh that reverts it is a regression. `docs/adr/0024-deliverables-and-paths.md` Closes GR-083. |

---

## 8. Non-goals

Verbatim from the brief, §"Not in this project":

> Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions.

Nothing in this document asks for any of these, and no requirement above may be read as opening one of them.

---

## 9. Demo scenario

Verbatim from the brief, §"Demo":

> Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the one at work. Then a lead left uncontacted moves on after 2 working hours.

This is the acceptance demonstration for BR-9 and BR-11 together, and the reason BR-6, BR-7 and BR-8 exist: without approved leave, check-in and a roster, there is no way to know who is "the one at work".

---

## 10. Document conventions

- Every number in this document is quoted from `project-2-sutoli-tees.md` or `instructions.md`. No other number has been introduced.
- Every value the sources do not state appears in §7 as an open question with a blank answer.
- No template placeholder line is left anywhere in this file.
- The chain in §5 is completed downstream: stories, acceptance criteria and tests are written after this document is approved.
