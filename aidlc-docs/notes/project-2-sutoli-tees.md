---
title: "Project 2 · Sutoli Tees"
description: "The client brief for Sutoli_Tees: a T-shirt maker's HR and CRM system, 12 requirements, tech specs, and the demo scenario. The source of truth for what to build."
template: document
ingested: 2026-12-22
source: "../../project-2-sutoli-tees.md"
---

# Project 2 · Sutoli Tees

## Summary

The brief for project-2 in the HR and CRM module: Sutoli Tees, a company selling plain and printed T-shirts in its shop and online. It states twelve requirements across three groups — CRM (1–4), HR (5–8) and HR-with-CRM (9–12) — plus a tech-spec table and a demo scenario. The document opens by deferring everything about method to `instructions.md`: "Follow instructions.md for everything about how to plan, build, test, deploy, present and hand in." No author or date is stated.

The business context the requirements grow out of: Sutoli Tees' biggest orders come from companies wanting 100 to 500 tees in mixed sizes and colours. It has 5 sales staff (2 of them senior) and 6 print operators, who work two shifts, 10:00–16:00 and 16:00–22:00. Leads are shared in a group chat, attendance is a paper register, and targets are in a spreadsheet.

The incident that motivates the project: "Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and ordered elsewhere."

## Key points

**Requirements — CRM (1–4).**

1. Customers, with their history.
2. Leads with the quantity, sizes, colours and deadline.
3. Stages: new, contacted, quotation, won, lost. A lost one has a reason.
4. A report of won, open and lost leads per salesperson, with how fast each lead was first contacted.

**Requirements — HR (5–8).**

5. Employees, with their role, seniority and login.
6. Leave requests and approval, counted in working days.
7. Check-in and check-out.
8. The two shifts and a weekly roster: who works which day and shift. It refuses a person on approved leave and a person in two shifts at the same time.

**Requirements — HR and CRM together (9–12).**

9. A new lead goes only to a salesperson who is rostered for the current shift, checked in and not on approved leave. A lead of 100 pieces or more goes only to a senior salesperson. Among those, the one with the fewest open leads gets it; on a tie, the one who has waited longest since their last lead. The salesperson gets an in-app notice.
10. If nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice; it is given out at the next check-in. A salesperson who has checked out counts as away, even if their shift has not ended.
11. A lead not moved to "contacted" within 2 working hours goes to the next eligible salesperson, and the manager is told. The clock counts only shift hours on working days: a lead that arrives at 21:30 on a Thursday is due at 11:30 on Sunday.
12. Each salesperson has a monthly target on their employee record, and sees their won revenue against it at any time.

**Tech specs (table).** Roles: owner, sales manager, salesperson, operator. Main tables: `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`, `roster_entries`, `leave_requests`, `attendance`, `targets`, `notifications`. Key endpoints: `POST /leads`, `PATCH /leads/{id}/stage`, `POST /leave-requests`, `POST /leave-requests/{id}/approve`, `POST /attendance/check-in`, `POST /attendance/check-out`, `GET /roster?week=`, `POST /roster-entries`, `GET /targets/me`, `GET /reports/leads?month=`. Background job: runs every minute, moves leads past their 2-hour deadline (requirement 11). Key checks: a lead is assigned inside a lock, so two leads at the same moment never break the fewest-open rule; one owner per open lead.

The table is explicitly a starting point: "These are a starting point: change them if your design needs to, and say why in the SRS."

**Scope.** One thing is marked "You decide": whether the target counts won leads or confirmed orders. The §You decide section holds a single bullet.

**Not in this project.** Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions.

**Demo.** "Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the one at work. Then a lead left uncontacted moves on after 2 working hours."

## Asks and obligations

**Build to the 12 requirements** as written, in the three groups given (CRM, HR, combined). Where the tech-spec table is changed, say why in the SRS.

**Decide one thing:** whether the target counts won leads or confirmed orders (§You decide). `instructions.md` §Plan before code item 6 is what requires the choice and its reason to be written into the SRS.

**Exclude** hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions (§Not in this project).

**Demonstrate** the two-part scenario: a senior salesperson on leave, another checks in, the 300-piece lead goes to the one at work; then a lead left uncontacted moves on after 2 working hours.

**Everything else** — how to plan, build, test, deploy, present and hand in — is deferred to `instructions.md`, which the brief states in its first line.

## Terms

- **Senior salesperson** — one of the 5 sales staff; 2 are senior. Leads of 100 pieces or more go only to a senior salesperson (requirement 9).
- **Working hours** for the deadline clock — shift hours only, on working days (requirement 11). A lead arriving 21:30 Thursday is due 11:30 Sunday.
- **Working days** — leave is counted in them (requirement 6); which weekdays count is defined by `instructions.md` §Every HR and CRM project, not by this brief.
- **Eligible salesperson** — rostered for the current shift, checked in, and not on approved leave (requirement 9).
- **Away** — a salesperson who has checked out, even if their shift has not ended (requirement 10).
- **Lead stage** — new, contacted, quotation, won, lost (requirement 3).
- **Monthly target** — sits on the employee record; the salesperson sees won revenue against it (requirement 12).
- **Role** — owner, sales manager, salesperson, operator (tech-spec table).
- **Open lead** — a lead not yet closed, counted when comparing fewest-open-leads (requirement 9). The brief does not define "open" further; requirement 9 names only the count, and the tech-spec key checks add "one owner per open lead".

## Unclear in the source

- The "You decide" section lists exactly one item — whether the target counts won leads or confirmed orders — but requirement 12 says the salesperson "sees their won revenue against it", which appears to settle the question in favour of won revenue. The two statements sit in mild tension; this brief does not say which governs.
- The brief does not name the timezone or the working-week definition that requirement 6's "working days" and requirement 11's clock depend on. Those come from `instructions.md`, not from this document.
- Whether the 2-working-hour clock in requirement 11 runs from lead creation or from assignment is not stated.
- The tech-spec table gives `GET /roster?week=` and `GET /reports/leads?month=` with a query parameter but no value format or default.
- No seed data volumes, no launch date, no client name beyond "Sutoli Tees", and no author or date are stated.
- Whether "the sales manager" (requirements 10, 11) is the same entity as the "sales manager" role in the tech-spec table's role list is not stated explicitly, though the naming matches.
