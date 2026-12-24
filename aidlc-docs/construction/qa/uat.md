# User acceptance testing — Sutoli Tees

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Written:** 2026-12-24
**Written from:** `project-2-sutoli-tees.md` (the brief, 63 lines) and nothing else for the scenario wording; `instructions.md` §Test item 10,
`aidlc-docs/personas.md` §4 for the owner persona, `aidlc-docs/qa-checkpoints.md` §8, `aidlc-docs/gap-register.md`,
`aidlc-docs/construction/qa/test-plan.md` §7 and §9, and the ADRs named beside each row for the mechanism a scenario runs on.
**Document status:** written before any execution, and before any session with the owner. Nothing in this repository has been built, run,
linted or tested, so this file states which scenarios exist and what the brief says about each; it does not report a result and it does not
claim that anything was walked with the owner.

---

## 0. How to read this file

### 0.1 What is required

`instructions.md` §Test item 10: "User acceptance testing, in aidlc-docs/construction/qa/uat.md: the owner's scenarios, written in the owner's
words, with the result of each" (`instructions.md:122`).

### 0.2 Where the owner's words come from

**The brief is the only source of the scenario wording.** `project-2-sutoli-tees.md` is a brief written to the team, not a transcript of the
owner speaking, and no other document in this repository carries the owner's own words. `aidlc-docs/qa-checkpoints.md:575` says the same
thing about what may be written here: the owner's scenarios "begin with the brief's own demo, in the brief's own words", and "the remaining
owner scenarios are written with the owner, not invented here."

So every scenario below is quoted from the brief. Where the brief does not state something — an acceptance threshold, a timing, who watches,
whether a past month may be read — this file says so and names who must rule it. No gap is filled.

### 0.3 The result sentence

Every Result cell in this file reads:

> Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

Four independent records say so: `docs/getting-started.md:18` and `docs/getting-started.md:446`, `docs/run-full-flow.md:277`,
`aidlc-docs/qa-checkpoints.md:541` and `memory-bank/bolts/006-web-and-e2e/ddd-03-test-report.md:5`. No scenario has been walked with the
owner, no pass, no fail, no percentage and no defect count appears anywhere in this file.

### 0.4 The owner persona

`aidlc-docs/personas.md` §4 is the owner persona (`aidlc-docs/personas.md:47`). **The section number is 4, not 5** — §5 is the sales
manager (`aidlc-docs/personas.md:67`); a request to read "§5 for the owner persona" points one section past it.

What the persona records about the owner:

- **Who they are.** "The owner of Sutoli Tees, which sells plain and printed T-shirts in its shop and online, and whose biggest orders are
  from companies wanting 100 to 500 tees in mixed sizes and colours. The brief names the role in its tech-spec role list and says nothing else
  about it" (`aidlc-docs/personas.md:49`).
- **What they are trying to get done.** "Know how the sales floor is actually doing — who is winning, who is losing, and how fast leads are
  answered (requirement 4) — and know that a lead is never sitting with someone who is not there (requirements 9 to 11)"
  (`aidlc-docs/personas.md:51`).
- **What hurts today.** "Leads live in a group chat, attendance on a paper register, targets in a spreadsheet. Nothing joins those three, so
  a 300-piece lead went to a salesperson on leave and the client waited six days and ordered elsewhere. Nothing in the brief tells the owner
  it happened" (`aidlc-docs/personas.md:53`).
- **What they must never be able to do.** Three rows: see another person's record by asking for it directly — "the answer is 404, never 403";
  have a target or a lead changed by a route that is not checked on the server; hold a password, token or personal data of anyone in a log
  (`aidlc-docs/personas.md:57` to `aidlc-docs/personas.md:61`).

Two of the persona's open questions are stale against the rulings, and one of its "cannot" rows disagrees with an ADR:

| Persona says | The ADR says | Which governs |
|---|---|---|
| "whether the owner sees every record or only their own is undecided — the brief grants the owner nothing beyond the role name (OQ-28)" (`aidlc-docs/personas.md:63`) | "The `owner` role sees every record. The scope filter exempts the owner" (`docs/adr/0012-ownership-scope-owner-and-team.md:35`) | The ADR. `aidlc-docs/construction/qa/test-cases.md:103` already records the owner's answer as "The owner sees every record and receives it (ADR 0012)" |
| "Whether an owner override endpoint exists at all is undecided (OQ-25)" (`aidlc-docs/personas.md:63`) | "No override endpoint and no override rule exist" (`docs/adr/0018-status-codes-leave-and-attendance.md:121`) | The ADR |
| The owner cannot "See another person's record by asking for it directly — the answer is 404, never 403" (`aidlc-docs/personas.md:59`) | The owner is outside the ownership scope and sees every record (`docs/adr/0012-ownership-scope-owner-and-team.md:35`) | The ADR. The disagreement is for `bugs.md` to record; this file writes no bug row |

### 0.5 What this file does not decide

- **No gap-register row is closed here.** GR-080 stays `open` (`aidlc-docs/gap-register.md:285`), GR-088 stays `open`
  (`aidlc-docs/gap-register.md:303`), and GR-010 stays answered in part only (`aidlc-docs/gap-register.md:33`).
- **No acceptance threshold is written.** GR-088 — the OKR target bands — is `open`, and the register records that it blocks "the UAT exit
  criteria" (`aidlc-docs/gap-register.md:303`). No scenario below carries a pass mark, a percentage or a time limit.
- **No owner is named.** The brief "gives the owner no name, no count and no contact" (`aidlc-docs/personas.md:63`). The seeded account
  `owner@example.com` / Tareq Rahman (`docs/run-full-flow.md:62`) is fictional seed data ruled by ADR 0022
  (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:57`; `aidlc-docs/personas.md:168`) and is **not** the owner.
- **No scenario has been walked.** A scenario whose expected answer is not ruled cannot be recorded as a pass or a fail; it is recorded as
  blocked and raised through `aidlc-docs/aidlc-state.md` (`aidlc-docs/construction/qa/test-plan.md:211`).

---

## 1. The owner's own words, from the brief

**The problem, in the brief's opening** (`project-2-sutoli-tees.md:7` to `project-2-sutoli-tees.md:10`):

> Sutoli Tees sells plain and printed T-shirts in its shop and online. Its biggest orders are from companies that want 100 to 500 tees in
> mixed sizes and colours. It has 5 sales staff (2 of them senior) and 6 print operators, who work two shifts: 10:00–16:00 and 16:00–22:00.
> Leads are shared in a group chat, attendance is a paper register, and targets are in a spreadsheet.

**The incident that started the project** (`project-2-sutoli-tees.md:12`):

> Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and ordered elsewhere.

**The demo the owner asks for** (`project-2-sutoli-tees.md:62` to `project-2-sutoli-tees.md:63`):

> Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the one at work. Then a
> lead left uncontacted moves on after 2 working hours.

**The owner's standing instruction about the tech specs** (`project-2-sutoli-tees.md:50`):

> These are a starting point: change them if your design needs to, and say why in the SRS.

**The owner's single decision** (`project-2-sutoli-tees.md:54`):

> Whether the target counts won leads or confirmed orders.

**What the owner excludes** (`project-2-sutoli-tees.md:58`):

> Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions.

That last list is out of scope for the whole project (`aidlc-docs/construction/qa/test-plan.md:34`), so it carries no scenario here.

---

## 2. The scenarios

### 2.1 UAT-00 — the demo, in the brief's own words

`aidlc-docs/qa-checkpoints.md:575` records that this scenario "is the acceptance demonstration for stories 015, 016, 018 and 021 together, and
the reason stories 010, 012 and 013 exist."

| Field | Content |
|---|---|
| **Scenario** | UAT-00 |
| **The owner's words** | "Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the one at work. Then a lead left uncontacted moves on after 2 working hours." (`project-2-sutoli-tees.md:62`) |
| **What the brief states** | Two beats. First: a senior salesperson is on leave, the other senior checks in, and the 300-piece lead goes to the one at work. Second: a lead left uncontacted moves on after 2 working hours. The brief states no timing, no watcher, no threshold and no pass mark. |
| **What rules the mechanism** | The seniority gate reads `leads.quantity` as a whole and a lead of 100 pieces or more goes only to a senior salesperson (`docs/adr/0017-the-assignment-engine.md:177`; `project-2-sutoli-tees.md:31`). Approving leave moves no lead, so the ineligible senior keeps their leads and is simply not picked (`docs/adr/0017-the-assignment-engine.md:116`). The 2-working-hour clock counts shift hours on working days and starts at assignment (`docs/adr/0006-two-working-hour-deadline-clock.md:30`; `docs/adr/0017-the-assignment-engine.md:70`). The job runs on a `PeriodicTimer` with a one-minute period (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:46`). The seed is ruled to replay this story: one approved leave row for a senior salesperson who is not checked in, a 300-piece lead, and an uncontacted `new` lead created more than two working hours before seed time (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:64`; `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:158`). |
| **What the brief does not state** | Whether the owner watches the replay or a team member does; what counts as the demo having succeeded; how long the second beat may take to appear. **A human ruling, and the owner, must fix these** before the scenario can be recorded as a pass or a fail. |
| **A condition the walk depends on** | The seed is time-dependent: a stack seeded outside a running shift has nobody checked in, so a new lead waits and a check-in is refused (`aidlc-docs/construction/qa/test-plan.md:183`; `docs/run-full-flow.md:219`). |
| **Result** | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### 2.2 UAT-01 to UAT-12 — the twelve requirements, in the brief's own words

These twelve rows quote the brief's requirement list (`project-2-sutoli-tees.md:14` to `project-2-sutoli-tees.md:38`). **They are the brief's
requirement statements, not owner-authored acceptance scenarios.** `aidlc-docs/qa-checkpoints.md:575` requires the remaining owner scenarios
to be written with the owner; no such session has happened, so each row below records what the brief says and what rules the mechanism, and
leaves the owner's acceptance wording to the owner.

| Scenario | The owner's words, quoted from the brief | What rules the mechanism, and what is not stated | Result |
|---|---|---|---|
| UAT-01 | "Customers, with their history." (`project-2-sutoli-tees.md:17`) | There is no separate customer screen and no customer endpoint: a customer's history is read from the lead screens (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:40`; `aidlc-docs/construction/qa/test-plan.md:53`). ADR 0015 rules a contact log in `customer_notes`, and the tree has neither the code nor the migration, so a customer's history is leads only (`aidlc-docs/construction/qa/test-plan.md:273`). **The owner has not stated what "history" must contain**; Kashfia owns `customer_notes` (`aidlc-docs/construction/qa/test-plan.md:273`) and the owner must say whether leads alone are accepted | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-02 | "Leads with the quantity, sizes, colours and deadline." (`project-2-sutoli-tees.md:18`) | `POST /leads` takes `{ customerName, quantity, sizes, colours, deadline }` (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:74`). Quantity is a whole number of 1 or more with no maximum (`docs/adr/0017-the-assignment-engine.md:168`). The brief states no maximum and no unit for sizes and colours; sizes and colours are free text (`docs/adr/0017-the-assignment-engine.md:179`) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-03 | "Stages: new, contacted, quotation, won, lost. A lost one has a reason." (`project-2-sutoli-tees.md:19`) | A lead moves forward only — `new → contacted → quotation → won`, and any open stage to `lost` — and a `won` or `lost` lead never moves again (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:50`). A move to `won` needs an amount (`docs/adr/0019-money-targets-and-reports.md:31`). The brief states the five stages and the reason; it states no amount, and the amount rule is the ADR's | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-04 | "A report of won, open and lost leads per salesperson, with how fast each lead was first contacted." (`project-2-sutoli-tees.md:20`) | A lead counts in the Dhaka month its stage last changed, and "how fast" is working time from assignment to first contact (`docs/adr/0019-money-targets-and-reports.md:69`; `docs/adr/0019-money-targets-and-reports.md:74`). `month=` is `yyyy-MM` and defaults to the current Dhaka month (`docs/adr/0016-time-zones-and-the-calendar.md:67`). The owner and the sales manager may read it; a salesperson may not (`docs/adr/0013-role-to-action-matrix.md:62`). **The brief states no month boundary and no format**; the ADR rules both | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-05 | "Employees, with their role, seniority and login." (`project-2-sutoli-tees.md:23`) | Seniority is a boolean on `employees` (`aidlc-docs/construction/qa/test-cases.md:60`) and the login identifier is the employee's email address (`docs/adr/0014-sign-in-connected.md:40`). **No employee endpoint exists**, so the owner cannot read an employee record through the API; the committed tests prove the rule through `EmployeeRepository` and `Employee.Create` (`aidlc-docs/construction/qa/test-plan.md:52`). Whether the owner accepts a repository-level proof is for the owner to rule | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-06 | "Leave requests and approval, counted in working days." (`project-2-sutoli-tees.md:24`) | A request is created `pending` and becomes `approved` through the approve route; `refused` and `cancelled` exist as states and no endpoint sets them (`docs/adr/0018-status-codes-leave-and-attendance.md:90`; `docs/adr/0018-status-codes-leave-and-attendance.md:93`). Approving leave moves no lead (`docs/adr/0017-the-assignment-engine.md:116`). Working days are Sunday to Thursday, with Friday and Saturday the weekend (`aidlc-docs/construction/qa/test-plan.md:102`). **The brief names no way to refuse or cancel a request**; whether the owner needs one is for the owner to rule | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-07 | "Check-in and check-out." (`project-2-sutoli-tees.md:25`) | Check-in requires a roster entry for a shift running now and otherwise answers 422 (`docs/adr/0018-status-codes-leave-and-attendance.md:104`); a second check-in is 409 (`docs/adr/0018-status-codes-leave-and-attendance.md:82`); a missed check-out is closed by the per-minute job at shift end (`docs/adr/0016-time-zones-and-the-calendar.md:83`). **No attendance read endpoint exists**, so the owner cannot read today's record through the API (`aidlc-docs/construction/qa/test-plan.md:55`; `docs/run-full-flow.md:265`) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-08 | "The two shifts and a weekly roster: who works which day and shift. It refuses a person on approved leave and a person in two shifts at the same time." (`project-2-sutoli-tees.md:26`) | A person on approved leave is refused with 422 `on_approved_leave` and a second entry the same day with 422 `already_rostered_that_day` (`docs/adr/0018-status-codes-leave-and-attendance.md:78`); one shift per person per day is the reading that makes the requirement testable (`docs/adr/0017-the-assignment-engine.md:155`). The week runs Monday 00:00 to Sunday 23:59 Dhaka and `week=` must name the Monday (`docs/adr/0016-time-zones-and-the-calendar.md:58`; `docs/adr/0016-time-zones-and-the-calendar.md:67`). **The brief says "at the same time" and the two shifts do not overlap**, so the ruling is one shift per person per day; whether the owner accepts that reading is for the owner to rule | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-09 | "A new lead goes only to a salesperson who is rostered for the current shift, checked in and not on approved leave. A lead of 100 pieces or more goes only to a senior salesperson. Among those, the one with the fewest open leads gets it; on a tie, the one who has waited longest since their last lead. The salesperson gets an in-app notice." (`project-2-sutoli-tees.md:30`) | An open lead is `new`, `contacted` or `quotation`, with no date limit on the count (`docs/adr/0017-the-assignment-engine.md:46`; `docs/adr/0017-the-assignment-engine.md:58`); the tie-break reads the `created_at` of the lead that salesperson most recently received, and a salesperson who has never held a lead is treated as having waited longer than anyone (`docs/adr/0017-the-assignment-engine.md:104`). The assignment runs inside one lock so two leads at the same moment never break the fewest-open rule (`project-2-sutoli-tees.md:48`; `aidlc-docs/construction/qa/test-plan.md:24`). **The notice has no read path**: no notification route exists and the table is written with the read path a waiting item (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:140`; `aidlc-docs/construction/qa/test-plan.md:37`), so "the salesperson gets an in-app notice" cannot be shown on a screen. A human ruling must say how the owner accepts it | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-10 | "If nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice; it is given out at the next check-in. A salesperson who has checked out counts as away, even if their shift has not ended." (`project-2-sutoli-tees.md:33`) | A lead that cannot be assigned is stored with no owner and `POST /leads` still answers 201 (`docs/adr/0017-the-assignment-engine.md:139`); every waiting lead is retried on every check-in, longest waiting first (`docs/adr/0017-the-assignment-engine.md:151`); a person becomes `out` when they check out or when the job finds their shift ended (`docs/adr/0016-time-zones-and-the-calendar.md:83`). **The manager's notice has the same missing read path as UAT-09** (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:140`) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-11 | "A lead not moved to \"contacted\" within 2 working hours goes to the next eligible salesperson, and the manager is told. The clock counts only shift hours on working days: a lead that arrives at 21:30 on a Thursday is due at 11:30 on Sunday." (`project-2-sutoli-tees.md:35`) | The clock counts only shift hours on working days and the brief's worked example is unchanged (`docs/adr/0006-two-working-hour-deadline-clock.md:30`; `docs/adr/0006-two-working-hour-deadline-clock.md:33`); the clock starts at assignment and restarts on every move (`docs/adr/0017-the-assignment-engine.md:70`); the next eligible salesperson is the same ordering minus the person who just lost the lead, and if nobody else is eligible the lead waits and the manager is told (`docs/adr/0017-the-assignment-engine.md:79`); a lead may move without limit (`docs/adr/0017-the-assignment-engine.md:91`); the job runs every minute (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:46`). **"The manager is told" has no read path** (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:140`) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| UAT-12 | "Each salesperson has a monthly target on their employee record, and sees their won revenue against it at any time." (`project-2-sutoli-tees.md:38`) | The target lives in the `targets` table, one row per salesperson per month, and ADR 0019 reconciles the brief's "on their employee record" as where a manager reads it rather than where it is stored (`docs/adr/0019-money-targets-and-reports.md:54`; `docs/adr/0019-money-targets-and-reports.md:60`). Money is `decimal(18,2)` with banker's rounding and is shown with the `৳` sign (`docs/adr/0019-money-targets-and-reports.md:42`; `docs/adr/0019-money-targets-and-reports.md:50`). **"At any time" is not fully served**: the route answers the current Dhaka month only and takes no `month=` parameter (`src/api/SutoliTees/Endpoints/TargetEndpoints.cs:35`), so a past month cannot be read. Whether "at any time" includes a past month is for the owner to rule | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### 2.3 UAT-13 — the owner's own decision

| Field | Content |
|---|---|
| **Scenario** | UAT-13 |
| **The owner's words** | "Whether the target counts won leads or confirmed orders." (`project-2-sutoli-tees.md:54`) |
| **What the brief states** | The brief hands this decision to the team and states no answer. |
| **What rules it** | "There are no confirmed orders in this system. The target counts **won leads**" (`docs/adr/0024-deliverables-and-paths.md:33`), decided by a human ruling on 2026-12-23 (`docs/adr/0024-deliverables-and-paths.md:8`); the first half was ruled on 2026-12-22 (`docs/adr/0024-deliverables-and-paths.md:16`). |
| **What is not stated** | Whether the owner has been told the decision, and whether the owner accepts it. **The owner must confirm it in the acceptance session**; no session has happened. |
| **Result** | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

---

## 3. What the brief does not state, and who must rule it

Every row below is a gap this file refuses to fill. A scenario whose expected answer is not ruled cannot be recorded as a pass or a fail
(`aidlc-docs/construction/qa/test-plan.md:211`).

| # | What is not stated | Where it surfaces | Who must rule it |
|---|---|---|---|
| 1 | Who the owner is — no name, no count, no contact | §0.5; the person who walks and signs | A human. The seeded `owner@example.com` is fictional seed data and is not the owner (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:57`) |
| 2 | The acceptance threshold for any scenario, and the UAT exit criteria | Every row in §2 | A sponsor at the A3 HITL. GR-088 is `open` and the register records that it blocks the UAT exit criteria (`aidlc-docs/gap-register.md:303`) |
| 3 | The remaining owner scenarios, in the owner's words | §2.2 | The owner, in a session. `aidlc-docs/qa-checkpoints.md:575` says they "are written with the owner, not invented here" |
| 4 | Whether the owner watches the demo, and what counts as its having succeeded | UAT-00 | The owner |
| 5 | What "history" must contain for a customer | UAT-01 | The owner, with Kashfia, who owns `customer_notes` (`aidlc-docs/construction/qa/test-plan.md:273`) |
| 6 | Whether the owner accepts a repository-level proof for the employee criteria, since no employee endpoint exists | UAT-05 | The owner; the route list is closed by ADR 0021 GR-066 (`docs/adr/0021-the-api-surface-stage-transitions-and-language.md:34`) |
| 7 | Whether the owner needs a way to refuse or cancel leave | UAT-06 | The owner; no endpoint sets `refused` or `cancelled` (`docs/adr/0018-status-codes-leave-and-attendance.md:93`) |
| 8 | How the owner accepts the three notices of requirements 9, 10 and 11, since no route reads `notifications` | UAT-09, UAT-10, UAT-11 | A human ruling; the route list is closed by ADR 0021 GR-066 and the read path is a waiting item (`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:140`; `aidlc-docs/construction/qa/test-plan.md:270`) |
| 9 | Whether "at any time" in requirement 12 includes a past month | UAT-12 | The owner; the route answers the current Dhaka month only (`src/api/SutoliTees/Endpoints/TargetEndpoints.cs:35`) |
| 10 | Whether the owner accepts "one shift per person per day" for "a person in two shifts at the same time" | UAT-08 | The owner; the reading is ADR 0017's (`docs/adr/0017-the-assignment-engine.md:155`) |
| 11 | Whether the owner has been told the target decision, and accepts it | UAT-13 | The owner |
| 12 | The submission deadline, which bounds when a session can happen | The whole file | A human. GR-080 is `open` (`aidlc-docs/gap-register.md:285`) |

---

## 4. Counts

| Kind | Count | Ids |
|---|---|---|
| Scenarios, the brief's own demo | 1 | UAT-00 |
| Scenarios, the brief's twelve requirements | 12 | UAT-01 to UAT-12 |
| Scenarios, the brief's own decision item | 1 | UAT-13 |
| Scenarios walked with the owner | 0 | none |
| Scenarios recorded as passed | 0 | none |
| Scenarios recorded as failed | 0 | none |
| Gaps left unruled | 12 | §3 rows 1 to 12 |

**No scenario in this file has been walked with the owner, and none has been executed.** No pass, no fail, no percentage and no defect
count is written anywhere in it. The reason is stated in §0.3 and is the same reason `qa-signoff.md` records: nothing in this repository has
been built, run, linted or tested.
