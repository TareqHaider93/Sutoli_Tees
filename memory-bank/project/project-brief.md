# Project Brief

> Transcribed from `project-2-sutoli-tees.md`. That file is the source; this is the working copy
> the Construction agent reads. Where the two differ, `project-2-sutoli-tees.md` wins.

## The business

Sutoli Tees is a T-shirt manufacturer — plain and printed. Orders are 100–500 pieces in mixed
sizes and colours. The staff is 5 sales people (2 of them senior) and 6 print operators on two
shifts, 10:00–16:00 and 16:00–22:00.

## The failure this project exists to stop

> Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days
> and ordered elsewhere.

Requirements 9, 10 and 11 each stop a different way that sentence could repeat. Requirement 9 stops
the first half — the lead went to someone on leave. Requirement 10 stops the quiet failure — a
lead parked on someone who is not there. Requirement 11 stops the second half — the client waited
six days.

## Requirements (12)

**CRM**

1. Customers, with their history.
2. Leads with the quantity, sizes, colours and deadline.
3. Stages: `new`, `contacted`, `quotation`, `won`, `lost`. A lost one has a reason.
4. A report of won, open and lost leads per salesperson, with how fast each lead was first
   contacted.

**HR**

5. Employees, with their role, seniority and login.
6. Leave requests and approval, counted in working days.
7. Check-in and check-out.
8. The two shifts and a weekly roster: who works which day and shift. It refuses a person on
   approved leave and a person in two shifts at the same time.

**Combined**

9. A new lead goes only to a salesperson who is rostered for the current shift, checked in and
   not on approved leave. A lead of 100 pieces or more goes only to a senior salesperson. Among
   eligible staff, the one with the fewest open leads gets it; on a tie, the one who has waited
   longest since their last lead.
10. If nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice;
    it is given out at the next check-in.
11. A lead not moved to `contacted` within 2 working hours goes to the next eligible salesperson,
    and the manager is told.
12. Each salesperson has a monthly target on their employee record, and sees their won revenue
    against it at any time.

## Tech specs

| | |
|---|---|
| **Roles** | owner, sales manager, salesperson, operator |
| **Main tables** | `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`, `roster_entries`, `leave_requests`, `attendance`, `targets`, `notifications` |
| **Key endpoints** | `POST /leads`, `PATCH /leads/{id}/stage`, `POST /leave-requests`, `POST /leave-requests/{id}/approve`, `POST /attendance/check-in`, `POST /attendance/check-out`, `GET /roster?week=`, `POST /roster-entries`, `GET /targets/me`, `GET /reports/leads?month=` |
| **Background job** | runs every minute: moves leads past their 2-hour deadline (requirement 11) |
| **Key checks** | a lead is assigned inside a lock, so two leads at the same moment never break the fewest-open rule; one owner per open lead |

> These are a starting point: change them if your design needs to, and say why in the SRS.

## `You decide`

- Whether the target counts won leads or confirmed orders.

**Ruled 2026-12-22 by a human: won leads.** The choice and its reason are in
`aidlc-docs/srs.md` §11, as `instructions.md` §Plan before code item 6 requires. Closes GR-072.

## Not in this project

Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop,
accounting and commissions.

## The demo — the acceptance test

> Replay last month's story: a senior salesperson is on leave, the other checks in, and the
> 300-piece lead goes to the one at work. Then a lead left uncontacted moves on after 2 working
> hours.

That single scenario exercises stories 010, 012, 013, 015, 016, 018 and 021 together. **If E04 is
cut, the demo does not replay and the project fails its own acceptance.** E04 is not negotiable;
E05 is.

The seed data must make this replayable on a fresh clone.

## The governing rule

**Transcribe, never re-decide.** A value is written only if `project-2-sutoli-tees.md` states
it, `instructions.md` states it, or a human rules it. Everything else is a `GR-nnn` in
`aidlc-docs/gap-register.md` — 90 rows, 77 answered by the 2026-12-22 and 2026-12-23 rulings, 3 in part, **10 still open**.

A blank is not permission to pick a value.
