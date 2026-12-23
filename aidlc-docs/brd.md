# Business Requirements Document — Sutoli Tees

BMAD agent: Analyst

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Document status:** draft for human review. No human has answered any question on this project yet, so every value the brief and the module instructions do not state is recorded below as an open question with a blank answer.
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

Everything a BRD would normally settle that the brief and `instructions.md` leave undecided. **The Answer column is deliberately blank: no human has answered any of these.** Do not fill a cell without a human decision, and do not treat a blank as permission to pick a value.

### 7.1 Platform and shape

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-1 | Which back end? `instructions.md` permits node (express, nestjs), dotnet (asp.net, c#), php (laravel, symfony), go, rust, python (django, flask, fastapi), java (spring-boot), kotlin. | §Before you start item 3 requires a pick from this list; it drives every other technical choice. | |
| OQ-2 | Which web front end? Permitted: react (nextjs), vue (nuxt), angular, static (html). | Same list, same reason. | |
| OQ-3 | Which QA automation? Permitted: playwright, cypress. | §Test item 4 requires UI tests in a real browser, listed as a part in SUBMISSION.md. | |
| OQ-4 | Is a mobile app in scope at all? Permitted mobile names are react-native (expo), flutter, android, ios (swift), but the brief names no mobile surface. | Operators and salespeople may work away from a desk; the brief does not say. | |
| OQ-5 | Which database? `instructions.md` §Build item 3 says "any database your stack supports well, and write why in the SRS". | Not chosen; the reason must be written in the SRS. | |
| OQ-6 | One app at the repo root, or several apps each in its own folder? §Before you start item 3 allows either; the example is a Laravel API in `api/` and a Vue app in `web/`. | Decides the SUBMISSION.md shape (`stack` or `parts`) and the repo layout. | |
| OQ-7 | What is the deployment target? §Deploy requires a plan covering the environments and the server, the Docker images and where they are stored, but names no platform. | Not chosen. | |

### 7.2 Time, identity and notice

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-8 | Which zone is "the company's time zone" for display? §Build item 10 says store times in UTC and show them in the company's time zone; §Every HR and CRM project item 2 names Dhaka (UTC+6) for judging dates and deadlines. The two are not stated to be the same zone. | Every screen that shows a time depends on this. | **Answered 2026-12-23, ruling by Rakibul.** `Asia/Dhaka` — the same zone that judges dates and deadlines. Every instant is stored in UTC; no column is stored outside UTC. Closes GR-027. |
| OQ-9 | What is the authentication mechanism? §Build item 7 requires sign-in for every role, hashed passwords and server-side checks on every route, but names no mechanism (session, cookie, token, or other). | Also: brief requirement 5 says employees have a "login" but does not say whether the identifier is an email address, a username or something else. | |
| OQ-10 | How are the in-app notices of requirements 9, 10 and 11 delivered, stored and read? The brief names `notifications` as a table and "an in-app notice" three times, and says nothing about delivery (poll, push, or other), read or unread state, marking as read, or how long a notice is kept. | Requirements 9, 10 and 11 each depend on a notice arriving. | |
| OQ-11 | What is a "next follow-up date"? MR-6 requires every open lead to have one, but the brief never mentions follow-up dates. Who sets it, when it is set, what its default is, and what happens when it passes are all unstated. | MR-6 is binding; the brief gives it no content. | |

### 7.3 Calendars and boundaries

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-12 | Where does the roster week start and end? The endpoint is `GET /roster?week=` but the brief gives no week boundary, no value format and no default. Friday and Saturday are the weekend (MR-1), so the working week runs around them. | The weekly roster of requirement 8 and the "current shift" test of requirement 9 both depend on it. | **Answered 2026-12-23, ruling by Rakibul.** The roster week is the working week only: Sunday 00:00 to Thursday 23:59 Dhaka. `week=YYYY-MM-DD`, any date inside the week, defaulting to the current Dhaka week. Closes GR-028 and GR-030. |
| OQ-13 | What are the report's month boundary, value format and default? The endpoint is `GET /reports/leads?month=`; the brief gives none of them, and does not say whether a lead is counted in the month it was created, assigned or closed. | The report of requirement 4 and the monthly target of requirement 12 both depend on it. | **Answered 2026-12-23, ruling by Rakibul.** `Asia/Dhaka` decides the month; a lead counts in the month it was **won**. `month=YYYY-MM`, defaulting to the current Dhaka month. Closes GR-029 and GR-030. |
| OQ-14 | How much seed data? `instructions.md` §Build item 4 gives only an example ("an owner, a manager, two staff, five customers and three open orders"); the brief gives no volumes. The real headcount is known (5 sales staff of whom 2 senior, 6 operators, two shifts) but the seeded volume is not. | The app must be tryable at once, and the demo scenario must be replayable from a fresh clone. | **Answered 2026-12-23, ruling by Rakibul.** 11 employees, 6 customers, 12 leads, one week of roster entries, 4 leave requests, two weeks of attendance. The seed must replay the brief's demo scenario. Closes GR-078. |

### 7.4 Lead assignment and the 2-hour clock

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-15 | Which stages count as an "open" lead? Requirement 9 counts open leads; requirement 3 names the stages new, contacted, quotation, won, lost, without saying which of them are open. | The fewest-open-leads rule and the one-owner-per-open-lead check both depend on it. | **Answered 2026-12-23, ruling by Rakibul.** `new`, `contacted` and `quotation` are open; `won` and `lost` are closed. The same three stages count everywhere "open" is used. Closes GR-035. |
| OQ-16 | Over what scope are open leads counted when applying "fewest open leads" — all time, the current month, or something else? | Two salespeople can be tied or untied purely because of the window chosen. | |
| OQ-17 | What is the moment "since their last lead" is measured from — when that lead was assigned to them, or when it was created? | The tie-break in requirement 9 depends on it. | |
| OQ-18 | Does the 2-working-hour clock in requirement 11 start when the lead is created or when it is assigned to a salesperson? | Requirement 11 does not say; the two give different deadlines for a lead that waited before assignment. | |
| OQ-19 | Who is "the next eligible salesperson" in requirement 11? Is it the next person in the same fewest-open / longest-waiting order, does the lead keep counting against the person who lost it, and does that person get a notice? | Requirement 11 says only "goes to the next eligible salesperson". | |
| OQ-20 | How many times may one lead move before it stops moving? The brief does not say whether a lead can be reassigned repeatedly, or what happens when every eligible salesperson has had it. | A lead could otherwise circulate indefinitely. | |
| OQ-21 | When several leads are waiting and several people check in, in what order are the waiting leads given out? Requirement 10 says only "it is given out at the next check-in". | Requirement 10 needs a deterministic order. | **Answered 2026-12-23, ruling by Rakibul.** Oldest waiting lead first; a waiting lead is retried only on the next check-in, not on every check-in. Closes GR-051. |
| OQ-22 | How is "how fast each lead was first contacted" in requirement 4 measured — from creation or from assignment, and in working hours or wall-clock time? | The report of requirement 4 reports this number. | **Answered 2026-12-23, ruling by Rakibul.** From the lead's creation to the first move into `contacted`, in working hours — shift hours on working days only, judged in `Asia/Dhaka`. A lead never moved into `contacted` shows no figure. Closes GR-071. |
| OQ-23 | Does the lead's own deadline (requirement 2) trigger anything when it passes? The brief has two deadlines — the client's deadline on the lead and the 2-working-hour contact deadline — and says nothing about the first. | A lead can pass its client deadline silently. | |
| OQ-24 | Who may create a lead? `POST /leads` exists, and requirement 9 says a new lead "goes only to a salesperson who is rostered…", but the brief does not say who is allowed to call it, or whether leads arrive from outside the system. | It decides who can trigger the assignment rule. | |
| OQ-25 | Does an owner override exist? `instructions.md` §Build item 7 gives the example "a salesperson calling the owner's override endpoint gets 403", but the brief names no override endpoint and no override rule. | If an override exists, it breaks the guarantee of requirements 9 to 11 and needs to be recorded. | |

### 7.5 People, access and HR

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-26 | Is there exactly one sales manager, and is the "sales manager" of requirements 10 and 11 the same person as the sales manager role in the tech-spec role list? The names match; the brief does not say they are one. | Requirements 10 and 11 send notices to "the sales manager"; a role with several holders needs a rule for who is told. | |
| OQ-27 | What defines a "team" for MR-3's "a manager only their team's"? The brief names no team structure and no reporting line. | MR-3 is binding and cannot be enforced without knowing who is in whose team. | |
| OQ-28 | Does the owner see every record, or only their own? MR-3 says each user sees only their own records and a manager only their team's; the brief grants the owner nothing beyond the role name. | The owner's whole view is undecided. | **Answered 2026-12-23, ruling by Rakibul.** The `owner` role is unscoped and sees every record; MR-3's scope applies to the other three roles. Closes GR-013. |
| OQ-29 | Is seniority a flag or a level, and does it apply to operators as well as salespeople? Requirement 5 records seniority; requirement 9 uses "senior salesperson" only. | The 100-piece gate in requirement 9 depends on how seniority is stored. | **Answered 2026-12-23, ruling by Rakibul.** A boolean flag, applying to the `salesperson` role only; an operator is never senior. Closes GR-023. |
| OQ-30 | Who approves a leave request? The brief gives `POST /leave-requests/{id}/approve` but names no approver role, and does not say whether a person may approve their own. | Requirement 6 cannot be built without an approver. | **Answered 2026-12-23, ruling by Rakibul.** The `owner` role or the `sales manager` role approves. A person may never approve their own request, and an attempt to do so is refused. Closes GR-017. |
| OQ-31 | What leave states exist and who may set them? MR-5 names pending, refused and cancelled alongside approved, but the brief does not say who may cancel, or whether leave types and half days exist. | MR-5 and requirement 6 both depend on it. | **Answered 2026-12-23, ruling by Rakibul.** Four states: `pending`, `approved`, `refused`, `cancelled`. `POST /leave-requests/{id}/approve` and `POST /leave-requests/{id}/refuse` are the `sales manager`'s and the `owner`'s; `POST /leave-requests/{id}/cancel` is the requester's, and only while `pending`. Only `approved` makes a person absent. **Not yet buildable: the two new routes are not in `scripts/guard-scope.mjs`'s allowed list, and the guard has no skip flag.** Closes GR-018. |
| OQ-32 | May an employee check in outside their rostered shift? May a missed check-out be closed automatically, and may attendance be corrected after the fact? | Requirement 7 says only "check-in and check-out". | **Answered 2026-12-23, ruling by Rakibul.** Yes, an employee may check in outside their rostered shift; no roster entry is required. A missed check-out is never closed automatically, and attendance is never corrected after the fact in this release. Closes GR-034. |
| OQ-33 | With what status does the roster refuse an entry? Requirement 8 says it "refuses"; §Build item 8 permits 422, 401, 403, 404 and 409 but does not say which applies to a roster refusal. | A refusal must be a rejection, not a warning. | **Answered 2026-12-23, ruling by Rakibul.** `409` when the person is on approved leave; `422` when the person is already in another shift on that date. Both are rejections: no partial entry is written and the roster is unchanged. Closes GR-045. |
| OQ-34 | How far does Bangla support reach? MR-4 says names, letters and searches work in Bangla as well as English "from saving to printing"; whether screen labels, reports and printed output are also bilingual is not stated. | MR-4 is binding; its extent is not. | |

### 7.6 Data, money and history

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-35 | Where does a lead's money come from? Requirement 12 needs won revenue, but the brief names no amount or price field on a lead, and no order table. | Won revenue cannot be computed without an amount. | **Answered 2026-12-23, ruling by Rakibul.** A money amount sits on the lead (`leads.value`), optional in `new` and `contacted` and required before the lead may move into `won`. Won revenue is the sum of the amounts of leads in `won`. Closes GR-056. |
| OQ-36 | Do "confirmed orders" exist as a concept in this system at all? §"You decide" names them, but the tech specs contain no orders table and no order endpoint. | The single decision in §6 cannot be made without knowing whether the alternative measure is even buildable. | |
| OQ-37 | What does a customer's "history" contain (leads, quotations, contact log, notes, or something else)? | Requirement 1 says only "with their history". | |
| OQ-38 | Which sign is shown for money? MR-7 says money is in taka (BDT) and shown "with its sign"; it does not say whether the sign is the letters BDT, a currency symbol, or both. | Every screen showing money depends on it. | **Answered 2026-12-23, ruling by Rakibul.** Both, in the form `৳1,250.00 BDT` — the taka sign before the figure and the letters `BDT` after it, comma thousands separator, two decimal places. Closes GR-058. |
| OQ-39 | Which lists are paged, and what are the page size and default sort? §Build item 9 requires paging for lists that can grow, without naming any. | Applies to leads, customers, roster, leave, attendance and notices. | **Answered 2026-12-23, ruling by Rakibul.** Every list endpoint is paged. Page size defaults to 20 and is capped at 100; the default sort is newest first; no default filter is applied. Closes GR-079. |
| OQ-40 | Which changes are kept in history, and for how long? §Build item 11 requires key changes to be kept in a history; the brief names only `lead_owner_history`. | Retention and scope of `lead_owner_history` and `notifications` are unstated. | |

### 7.7 Delivery

| ID | Question | Why it matters | Answer |
|---|---|---|---|
| OQ-41 | What are the submission deadline and the "results are out" date? `instructions.md` refers to both and states neither. | §Hand in item 6: only the last commit before the deadline is checked. | |
| OQ-42 | What is the team's name, and what is the public repo's owner/name? | SUBMISSION.md cannot be filled without them. | |
| OQ-43 | Is `_bmad/` committed or not? §Plan item 4 and the hand-in checklist require it committed; §Code and Git item 5 forbids committing AI tool folders. `AGENTS.md` records a decision to exclude it. The two rules are not reconciled by the paper. | Needs a human ruling; a checker rejection is costly. | |
| OQ-44 | Who repoints BMad's `core.output_folder` from `_bmad-output/` to `aidlc-docs/`, and when? | The checker reads `aidlc-docs/`; documents written elsewhere are not seen. | |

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
