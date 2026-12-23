---
intent: 001-sutoli-tees-crm-hr
phase: inception
status: construction
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Requirements: Sutoli Tees CRM and HR

> Elaborated from the BMAD business documents in `aidlc-docs/` — the BRD, the PRD and the SRS.
> Those documents are the source; this file is the machine-readable form the Construction agent
> reads. Where they differ, `aidlc-docs/` wins.

## Intent Overview

Sutoli Tees makes plain and printed T-shirts in orders of 100–500 pieces, mixed sizes and
colours. Five sales people, two of them senior, and six print operators on two shifts.

Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days
and ordered elsewhere. Today leads live in a group chat, so a lead goes to whoever notices it and
the enquiry survives only in the memory of whoever read the message. Attendance is a paper
register and leave exists as a conversation, so nothing in the business's records could have said
the salesperson was not there. And nothing told anyone it was happening — there is no record that
a lead is unowned and no number showing how long clients wait.

This intent delivers the system that ends all three:

- **A lead reaches someone who is genuinely at work.** Assignment requires three conditions at
  once — rostered for the current shift, checked in, not on approved leave — plus a seniority
  gate for orders of 100 pieces or more, and a ranking that gives the lead to whoever has the
  fewest open leads.
- **A lead never sits unowned and unnoticed.** With nobody eligible the lead waits and the sales
  manager is told; it is given out at the next check-in. A lead uncontacted for 2 working hours
  moves to the next eligible salesperson, and the manager is told again.
- **Management can see what happened.** Won, open and lost per salesperson with how fast each lead
  was first contacted, and each salesperson's own won revenue against their own monthly target,
  in taka with its sign.

## The business requirements

| BR | Brief req | Requirement | Epic | Stories |
|---|---|---|---|---|
| BR-1 | 1 | Customers, with their history | E01 | 003, 004 |
| BR-2 | 2 | Leads carry quantity, sizes, colours and deadline | E02 | 005, 009 |
| BR-3 | 3 | Five stages; a lost lead has a reason | E02 | 006, 007, 008 |
| BR-4 | 4 | Won, open and lost per salesperson, with first-contact speed | E05 | 022, 023 |
| BR-5 | 5 | Employees with role, seniority and login | E01 | 001, 002, 004 |
| BR-6 | 6 | Leave requests and approval, counted in working days | E03 | 010, 011 |
| BR-7 | 7 | Check-in and check-out | E03 | 012 |
| BR-8 | 8 | Two shifts and a weekly roster, with two refusals | E03 | 013, 014 |
| BR-9 | 9 | Eligible-only assignment, seniority gate, fewest-open, tie-break | E04 | 015, 016, 017, 019 |
| BR-10 | 10 | The waiting lead, the manager notice, release at next check-in | E04 | 018 |
| BR-11 | 11 | The 2-working-hour clock and the per-minute job | E04 | 020, 021 |
| BR-12 | 12 | Monthly target on the employee record, won revenue against it | E05 | 024 |

## The module-wide rules

`instructions.md` §Every HR and CRM project binds every requirement above.

| MR | Rule |
|---|---|
| MR-1 | Working days only — Friday and Saturday are the weekend. Leave is counted in working days. |
| MR-2 | The 2-working-hour deadline counts only shift hours on working days. |
| MR-3 | Each user sees only their own records; a manager only their team's. Another person's record answers 404, never 403. |
| MR-4 | Names, letters and searches work in Bangla as well as English, saving through printing. |
| MR-5 | Only approved leave makes a person absent. A checked-out salesperson counts as away even mid-shift. |
| MR-6 | Every open lead has exactly one owner and a next follow-up date. A lost lead carries a reason. Every ownership change is kept in history. |
| MR-7 | Money is in taka (BDT), shown with its sign. |

## The project's key rule

**Requirement 9, and it is the reason the project was written.** A new lead is assigned inside a
lock, so two leads arriving at the same moment never break the fewest-open rule and every open
lead has exactly one owner.

The mechanism is a **`SERIALIZABLE` transaction** covering the whole decision — read eligibility,
count open leads, rank, write the owner, write the history row — and nothing else. The notice is
written after the commit. Three callers take this one path: `POST /leads`, the per-minute job, and
the check-in that releases a waiting lead. See [ADR 0010](../../../../docs/adr/0010-serializable-assignment-lock.md)
and `aidlc-docs/inception/application-design/sequence.md`.

## Scope

### In scope

- The ten tables the brief's tech-spec names, and the ten key endpoints
- The six authenticated surfaces the use cases describe
- The per-minute background job for requirement 11
- In-app notices only — no email, no SMS, no push
- Bangla and English end to end, saving through searching to printing

### Out of scope

- **Hiring, performance reviews, payroll** — the brief's §Not in this project
- **Printing work, point of sale, stock, online shop, accounting, commissions** — the brief's
  §Not in this project
- **Email and SMS** — every notice is in-app. No mailer exists and none will be added.
- **A mobile app** — the six surfaces are web, and the phone is a *viewer* of them
- **Tenant scoping** — this project has no client companies. Scope is per-user and
  per-manager-team.
- **An idempotency key** — not a requirement of this brief

## What is decided, and what is not

### Ruled by a human on 2026-12-22

| Ruling | ADR / document | Closes |
|---|---|---|
| .NET 10 minimal API, EF Core, SQL Server 2022 in Docker, Angular 22.3.4, Playwright | ADR 0008, 0009 | GR-001…GR-004 |
| JWT bearer with ASP.NET Core Identity — **set up, not connected** | ADR 0011 | — |
| The assignment lock is a `SERIALIZABLE` transaction | ADR 0010 | GR-048 |
| The monthly target counts **won leads**, with its reason in the SRS | `aidlc-docs/srs.md` §11 | GR-072 |
| Neither `_bmad/` nor `.specsmd/` is committed; `memory-bank/` is | GR-082, `aidlc-docs/audit.md` | GR-082 |

### Ruled by a human on 2026-12-23

| Ruling | ADR | Closes |
|---|---|---|
| Scope, keys, roles and the role-to-action matrix | ADR 0012, 0013, 0015 | GR-011 … GR-014, GR-016, GR-017, GR-020, GR-021, GR-023, GR-063 |
| Sign-in is connected; the login identifier is the email address | ADR 0014 | GR-011; GR-010 in part |
| The calendar: Dhaka display, UTC shift instants, ISO week, `week=`/`month=` | ADR 0016 | GR-027, GR-028, GR-030, GR-033 |
| The assignment engine: open, clock, next eligible, unlimited moves, 201 waiting | ADR 0017 | GR-035 … GR-044, GR-046, GR-047, GR-049 … GR-051 |
| Status codes, leave states, attendance and the check-in rules | ADR 0018 | GR-015, GR-018, GR-019, GR-022, GR-032, GR-034, GR-045, GR-052 |
| Money, targets and the report | ADR 0019 | GR-029, GR-056, GR-057, GR-058, GR-060, GR-071, GR-073, GR-074 |
| Notices, history, follow-up and the roster date | ADR 0020 | GR-053, GR-061, GR-062, GR-064, GR-067 |
| The API surface, stage transitions and language | ADR 0021 | GR-065, GR-066, GR-068, GR-069, GR-070, GR-087 |
| The seed, the deployment and the test tooling | ADR 0022 | GR-005 … GR-009, GR-024 … GR-026, GR-075 … GR-078 |
| The sign-in route and the credential | ADR 0023 | GR-089, GR-090 |
| Deliverable paths, orders and the starter files | ADR 0024 | GR-059, GR-081, GR-083 … GR-086 |

### Still open

`aidlc-docs/gap-register.md` holds 90 rows. **85 are answered, 3 answered in part, 2 open** — GR-080 (the deadline)
and GR-088 (the OKR bands), neither of which blocks code. GR-089 and GR-090 are ruled by ADR 0023, so the sign-in
connecting commit is unblocked.

**E04 is unblocked.**

## Traceability

| Chain | Where |
|---|---|
| business need → feature → requirement → story → acceptance criterion → test | `aidlc-docs/srs.md` |
| story → QA checkpoint | `aidlc-docs/stories/*.md` §Proven by, `aidlc-docs/qa-checkpoints.md` |
| story → unit → bolt | `memory-bank/story-index.md` |
| developer → unit → bolt → stories | `docs/work-distribution.md` |

24 stories, 5 epics, 141 QA checkpoints, QA-01…QA-141 contiguous.
