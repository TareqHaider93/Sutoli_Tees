# Personas — Sutoli Tees

BMAD agent: Analyst

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Document status:** draft for human review. The brief names roles and headcounts and nothing else, so every personal detail is blank and marked as an open question.
**Written from:** `project-2-sutoli-tees.md` (the brief) and `instructions.md` (the module ruleset). No other source was consulted.

---

## 1. What this document may and may not say

The brief gives roles, headcount and shift times. It gives no names, no email addresses, no ages, no photographs, no shift assignments and no target figures. It says nothing about where any of these people sit, what device they use, or how long they have worked at Sutoli Tees.

So:

- Every persona below is described only by what the brief states about the role and the numbers of people in it.
- No name, email address, target amount, shift assignment or date appears anywhere. Each missing detail is listed in §9 as an open question with a blank answer.
- The "cannot" column is not a design suggestion. Each entry is a rule the sources state, quoted with its source in §8.

## 2. Roles in the brief

| Role | Source | How many | Notes |
|---|---|---|---|
| owner | brief, tech specs — Roles | not stated | |
| sales manager | brief, tech specs — Roles; also named in requirements 10 and 11 | not stated | Whether the role holder in the tech specs and "the sales manager" of requirements 10 and 11 are the same person is not stated — OQ-26 |
| salesperson | brief, tech specs — Roles | 5, of whom 2 are senior | brief, opening paragraph |
| operator | brief, tech specs — Roles | 6 print operators | brief, opening paragraph |
| customer | not a role in the system — see §7 | not stated | The brief names no customer-facing surface |

## 3. How people work today

From the brief's opening paragraph, before any system exists:

- Leads are shared in a group chat.
- Attendance is a paper register.
- Targets are in a spreadsheet.

And the incident that started the project:

> Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and ordered elsewhere.

Every "what hurts today" line below comes from those four facts.

---

## 4. Persona — owner

**Who they are in this business.** The owner of Sutoli Tees, which sells plain and printed T-shirts in its shop and online, and whose biggest orders are from companies wanting 100 to 500 tees in mixed sizes and colours. The brief names the role in its tech-spec role list and says nothing else about it.

**What they are trying to get done.** Know how the sales floor is actually doing — who is winning, who is losing, and how fast leads are answered (requirement 4) — and know that a lead is never sitting with someone who is not there (requirements 9 to 11).

**What hurts today.** Leads live in a group chat, attendance on a paper register, targets in a spreadsheet. Nothing joins those three, so a 300-piece lead went to a salesperson on leave and the client waited six days and ordered elsewhere. Nothing in the brief tells the owner it happened.

**What they must never be able to do.**

| Cannot | Rule |
|---|---|
| See another person's record by asking for it directly — the answer is 404, never 403 | MR-3 |
| Have a target or a lead changed by a route that is not checked on the server | `instructions.md` §Build item 7 |
| Hold a password, token or personal data of anyone in a log | `instructions.md` §Build item 11 |

**Open questions on this persona:** whether the owner sees every record or only their own is undecided — the brief grants the owner nothing beyond the role name (OQ-28). Whether an owner override endpoint exists at all is undecided (OQ-25). The brief gives the owner no name, no count and no contact — OQ-45.

---

## 5. Persona — sales manager

**Who they are in this business.** The manager named in the brief's tech-spec role list, and the person requirements 10 and 11 send notices to. The brief does not say how many there are, nor who is in their team.

**What they are trying to get done.** Know the moment a lead is waiting with nobody eligible checked in (requirement 10), and know the moment a lead was not moved to "contacted" within 2 working hours and was passed to the next eligible salesperson (requirement 11). Then see, per salesperson, the won, open and lost leads and how fast each lead was first contacted (requirement 4).

**What hurts today.** The manager is not told anything. A lead can sit unowned or sit with someone on leave, and the manager finds out when the client orders elsewhere. The group chat shows who posted, not who owns.

**What they must never be able to do.**

| Cannot | Rule |
|---|---|
| See a record outside their own team — the answer is 404 | MR-3 |
| See a record belonging to an individual who is not on their team — the answer is 404 | MR-3 |
| Be assigned a lead themselves through the assignment rule — the rule routes leads to salespeople (requirement 9) | requirement 9 |
| Have a waiting lead handed to them as a fallback when nobody eligible is checked in | requirement 10 |

**Open questions on this persona:** whether there is exactly one sales manager, and whether "the sales manager" of requirements 10 and 11 is the same person as the role holder (OQ-26). What defines their "team" (OQ-27). No name, no team membership and no shift — OQ-45.

---

## 6. Persona — salesperson

**Who they are in this business.** One of 5 sales staff, of whom 2 are senior. They take the leads that come in, and for the 100 to 500 piece company orders that are the business's biggest, it is the 2 senior salespeople who are eligible.

**What they are trying to get done.** Receive a lead that is really theirs to work — they are rostered for the current shift, checked in, and not on approved leave (requirement 9). Move it through new, contacted, quotation, won, lost, recording a reason if it is lost (requirement 3). See their won revenue against their monthly target at any time (requirement 12). See the customer's history before they call (requirement 1).

**What hurts today.** Leads are shared in a group chat, so a lead goes to whoever notices it, including someone on leave. A salesperson can come back from leave to find a client has already ordered elsewhere. Targets are in a spreadsheet they may not have open.

**What they must never be able to do.**

| Cannot | Rule |
|---|---|
| See another salesperson's leads, customers or targets — the answer is 404, not 403 | MR-3 |
| Receive a lead of 100 pieces or more if they are not senior | requirement 9 |
| Receive a lead while they are not rostered for the current shift, while they are not checked in, or while they are on approved leave | requirement 9 |
| Keep a lead after they have checked out — they count as away even if their shift has not ended | requirement 10 |
| Hold a lead past 2 working hours without moving it to "contacted" — it goes to the next eligible salesperson and the manager is told | requirement 11 |
| Close a lead as lost without a reason | requirement 3 |
| See or change another person's record in the target, roster or attendance data — the answer is 404 | MR-3 |
| Leave an open lead without one owner and a next follow-up date | MR-6 |

**Note on the 2 senior salespeople.** Of the 5 sales staff, 2 are senior. A lead of 100 pieces or more goes only to a senior salesperson. Both are eligible for every lead; seniority is a gate on the large ones, not a separate queue.

**Open questions on this persona:** no names, no email addresses, no target figures, no individual shift assignment, and no statement of who is senior beyond the count of 2 out of 5 — OQ-45. Whether a salesperson has a team at all (OQ-27), and which stages count as an open lead (OQ-15).

---

## 7. Persona — operator

**Who they are in this business.** One of 6 print operators, working two shifts: 10:00–16:00 and 16:00–22:00. They are employees with a role, a login, leave, attendance and a place on the weekly roster (requirements 5, 6, 7, 8). The brief gives them no part in the CRM side of the system.

**What they are trying to get done.** Check in and check out (requirement 7), request leave and have it approved (requirement 6), and know which day and which shift they are rostered for (requirement 8). Before this system, attendance is a paper register.

**What hurts today.** The paper register has to be written and read by hand. There is no way for the operator to see their own roster or their own leave status without asking someone.

**What they must never be able to do.**

| Cannot | Rule |
|---|---|
| Have any sales access — no leads, no customers, no reports, no targets | The brief places operators entirely in HR; the only roles with CRM reach are owner, sales manager and salesperson. Requirement 12 puts a target on a salesperson's record, not an operator's. |
| See another employee's record, roster entry, leave request or attendance — the answer is 404 | MR-3 |
| Be placed on the roster while on approved leave — the roster refuses it | requirement 8 |
| Be placed in two shifts at the same time — the roster refuses it | requirement 8 |
| Be counted absent on pending, refused or cancelled leave — only approved leave makes a person absent | MR-5 |
| Approve their own leave | Not stated in the brief; approver is undecided — OQ-30 |

**Open questions on this persona:** which of the two shifts each operator works is not stated, only that there are 6 operators and two shifts — OQ-45. Whether an operator may check in outside their rostered shift is undecided (OQ-32). No names — OQ-45.

---

## 8. Persona — customer (external, does not use the system)

**Who they are in this business.** A company that wants 100 to 500 tees in mixed sizes and colours — the business's biggest orders. They are the party who waited six days and ordered elsewhere.

**How they touch the system: they do not.** The brief names no customer-facing surface. There is no customer login, no customer portal, no online shop and no point of sale in this project; "online shop" is explicitly out of scope in the brief's §"Not in this project". The customer's existence in the system is a record in `customers` with their history (requirement 1), plus the lead that came from them.

**What they are trying to get done.** Get an answer to their enquiry quickly, from someone who is actually at work, with the quantity, sizes, colours and deadline they asked for.

**What hurts today.** A 300-piece lead went to a salesperson on leave. The client waited six days and ordered elsewhere.

**What they must never be able to do.**

| Cannot | Rule |
|---|---|
| Log in, or be given any account at all | The brief names no customer-facing surface and no customer role; the roles are owner, sales manager, salesperson, operator |
| See any record in the system | MR-3 — each user sees only their own records, and a customer is not a user |
| Place an order through this system | "Online shop" and "point of sale" are out of scope per the brief |

**Open questions on this persona:** the brief names no customer contact details, no company names and no channel by which a lead arrives — OQ-45, and OQ-24 on who may create a lead.

---

## 9. Open questions on the personas

All eight rows below are answered from the human rulings of 2026-12-23, transcribed from `aidlc-docs/gap-register.md`;
each cell names the date and the document that holds the ruling. `aidlc-docs/a2-answers.md` does not exist and is not
created here.

| ID | Question | Persona | Answer |
|---|---|---|---|
| OQ-45 | Names, email addresses, ages, photos, tenure, devices and locations: none are given for any role. The brief states headcount only — 5 sales staff (2 senior), 6 print operators — and no names at all. | all | **Answered 2026-12-23.** Fictional names and `example.com` addresses; no real personal data. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-025. |
| OQ-46 | Which of the two shifts (10:00–16:00, 16:00–22:00) each of the 6 operators works, and on which days. The brief gives the shift times and the headcount, not the assignment. | operator | **Answered 2026-12-23.** Six operators split three and three across the two shifts, rostered Sunday–Thursday. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-026. |
| OQ-47 | Which 2 of the 5 salespeople are senior. The brief gives the count, not the people. | salesperson | **Answered 2026-12-23.** The first two salespeople by name order. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-024. |
| OQ-48 | Each salesperson's monthly target figure. Requirement 12 says each salesperson has one on their employee record; the brief gives no amount at all. | salesperson | **Answered 2026-12-23.** Each seeded salesperson's monthly target is ৳5,00,000, marked in the seed file as seed data. Seed data, not a business rule. `docs/adr/0019-money-targets-and-reports.md` Closes GR-073. |
| OQ-49 | How many owners and how many sales managers there are. The brief names the roles and gives counts only for sales staff and operators. | owner, sales manager | **Answered 2026-12-23.** Exactly one `owner` role holder and any number of `sales manager` role holders. "The sales manager" of requirements 10 and 11 means every holder of the role, and a manager notice is addressed to all of them. ADR 0012's nullable `manager` column already supports this. `docs/adr/0018-status-codes-leave-and-attendance.md` Closes GR-022. |
| OQ-50 | Whether the login identifier is an email address, a username or something else. Requirement 5 says employees have a "login"; §Build item 7 requires sign-in for every role. | all | **Answered 2026-12-23.** The login identifier is the employee's email address, unique across employees. `docs/adr/0014-sign-in-connected.md` Closes GR-011. |
| OQ-51 | Which language each persona works in. MR-4 requires Bangla and English to work from saving to printing; it does not say who uses which, or whether the interface itself is bilingual. | all | **Answered 2026-12-23.** Data in Bangla is supported; the interface is English only for now, bilingual deferred. `docs/adr/0021-the-api-surface-stage-transitions-and-language.md` Closes GR-069. |
| OQ-52 | Whether any persona works away from a desk. The brief does not say, and it names no mobile surface, so whether an operator or salesperson needs one is undecided. | salesperson, operator | **Answered 2026-12-23.** No mobile surface. `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md` Closes GR-005. |

These are persona-local: they concern details the brief does not give about people. The shared open questions — access, assignment, calendars, notice delivery, stack — are numbered OQ-1 to OQ-44 in `aidlc-docs/brd.md` §7 and are not repeated here.

---

## 10. Where each "cannot" comes from

| Source | What it imposes |
|---|---|
| `instructions.md` §Every HR and CRM project, item 3 | Each user sees only their own records, and a manager only their team's. Anyone else's answer 404. |
| `instructions.md` §Every HR and CRM project, item 5 | Only approved leave counts. Pending, refused or cancelled leave never makes a person absent. |
| `instructions.md` §Every HR and CRM project, item 6 | Every open lead or order has one owner and a next follow-up date. A lost one has a reason. |
| `instructions.md` §Build item 7 | Sign-in for every role, passwords hashed, each role allowed only its own actions, every route checked on the server. |
| `instructions.md` §Build item 11 | Logs never hold passwords, tokens or personal data. Key changes are kept in a history. |
| Brief requirement 3 | Stages new, contacted, quotation, won, lost. A lost one has a reason. |
| Brief requirement 8 | The roster refuses a person on approved leave and a person in two shifts at the same time. |
| Brief requirement 9 | A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave. A lead of 100 pieces or more goes only to a senior salesperson. |
| Brief requirement 10 | A salesperson who has checked out counts as away, even if their shift has not ended. |
| Brief requirement 11 | A lead not moved to "contacted" within 2 working hours goes to the next eligible salesperson, and the manager is told. |
| Brief requirement 12 | The monthly target sits on the salesperson's employee record. |
| Brief §Not in this project | Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions. |

## 11. Document conventions

- Every number here is quoted from `project-2-sutoli-tees.md` or `instructions.md`. No other number has been introduced.
- No name, email address, date, target figure or shift assignment appears anywhere in this document.
- No template placeholder line is left in this file.
