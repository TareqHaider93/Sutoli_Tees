# QA checkpoints — Sutoli Tees

BMAD agent: PO

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Document status:** draft for human review. Human rulings were given on 2026-12-22 and 2026-12-23 and are held in `docs/adr/0008` … `docs/adr/0025`, so most checkpoints that named an open question when this document was written can now be written; §9 lists which ones still cannot. `aidlc-docs/a2-answers.md` does not exist and is not created here.
**Written from:** `project-2-sutoli-tees.md`, `instructions.md`, `aidlc-docs/brd.md`, `aidlc-docs/srs.md`, `aidlc-docs/personas.md`, `aidlc-docs/prd.md`, `aidlc-docs/epics.md`, `aidlc-docs/stories/001…024`.

---

## 1. How to read a checkpoint

Each checkpoint carries:

- **Proves** — the acceptance criterion, traced in both directions. §3 maps criterion → checkpoint; §4 maps checkpoint → criterion.
- **Type** — one of the four types `instructions.md` §Test defines:
  - **unit** — the business rule tested in the code, away from the database and the network (§Test item 2).
  - **API** — the endpoint called once with good input and once with bad, checking the status code and the body (§Test item 3).
  - **UI** — the main flow run in a real browser (§Test item 4).
  - **manual** — a check a person performs and records (§Test items 9 and 10).
- **Blocked on** — the open question whose answer this checkpoint needs. A blocked checkpoint is a real obligation with an unwritten body, not a checkpoint that may be skipped.

**Every checkpoint is named after the rule it proves.** `instructions.md` §Test item 1 requires every acceptance criterion and edge case to have at least one test named after it, so the name below is the name the test must carry.

**There are 141 checkpoints, one per acceptance criterion.** No criterion has zero, and no checkpoint exists without a criterion behind it.

---

## 2. Checkpoints

### E01 — Access, employees and reference data

#### Story 001 — An owner keeps employee records with role, seniority and login

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-01 | stores an employee carrying a role, a seniority and a login | API | AC1.1 | personas OQ-50 |
| QA-02 | returns the role, the seniority and the login identifier exactly as stored | API | AC1.2 | — |
| QA-03 | refuses an employee with no role and names the role field | API | AC1.3 | — |
| QA-04 | refuses a role outside owner, sales manager, salesperson and operator | API | AC1.4 | — |
| QA-05 | pages a list of employees that outgrows one page | API | AC1.5 | SRS OQ-30 |
| QA-06 | round-trips an employee name written in Bangla unchanged | unit | AC1.6 | — |

#### Story 002 — Every role signs in and every route is checked on the server

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-07 | signs in an employee with their own credentials and knows their role | API | AC2.1 | SRS OQ-06 |
| QA-08 | never stores a password in plain text | manual | AC2.2 | SRS OQ-06 |
| QA-09 | answers 401 to an unsigned caller on every route | API | AC2.3 | — |
| QA-10 | refuses a route the caller's role does not allow | API | AC2.4 | SRS OQ-25 |
| QA-11 | does not reveal whether a login identifier exists on a wrong password | API | AC2.5 | — |
| QA-12 | refuses a role-forbidden route when called without the browser | API | AC2.6 | SRS OQ-25 |

#### Story 003 — A salesperson reads a customer's history before calling

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-13 | stores a customer and reads it back | API | AC3.1 | SRS OQ-35 |
| QA-14 | shows a customer's history alongside the customer | UI | AC3.2 | BRD OQ-37 |
| QA-15 | shows every lead of a customer, not only the most recent one | API | AC3.3 | BRD OQ-37 |
| QA-16 | returns a customer name exactly as saved, in Bangla or in English | unit | AC3.4 | — |

#### Story 004 — A record that is not yours answers the same as one that does not exist

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-17 | answers 404 when a salesperson asks for a colleague's lead | API | AC4.1 | SRS OQ-23 |
| QA-18 | answers an out-of-scope record exactly as it answers a nonexistent one | API | AC4.2 | — |
| QA-19 | answers 404 when a manager asks for a record outside their team | API | AC4.3 | BRD OQ-27 |
| QA-20 | lists only the caller's own leads | API | AC4.4 | — |
| QA-21 | applies the owner's scope when the owner asks for another person's record | API | AC4.5 | SRS OQ-26 |

### E02 — Leads and their lifecycle

#### Story 005 — A lead records the quantity, sizes, colours and deadline the client asked for

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-22 | stores a lead carrying its quantity, sizes, colours and deadline | API | AC5.1 | SRS OQ-34, SRS OQ-40 |
| QA-23 | returns the quantity, sizes, colours and deadline exactly as saved | API | AC5.2 | — |
| QA-24 | refuses a lead with no quantity and names the quantity field | API | AC5.3 | — |
| QA-25 | refuses a lead with no deadline and names the deadline field | API | AC5.4 | — |
| QA-26 | holds a next follow-up date on every open lead | API | AC5.5 | SRS OQ-08 |

#### Story 006 — A lead moves through new, contacted, quotation, won and lost

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-27 | moves a lead from new to contacted | API | AC6.1 | — |
| QA-28 | moves a lead from contacted to quotation | API | AC6.2 | — |
| QA-29 | moves a lead from quotation to won | API | AC6.3 | — |
| QA-30 | refuses a stage outside new, contacted, quotation, won and lost | API | AC6.4 | — |
| QA-31 | records the moment a lead was first contacted | unit | AC6.5 | — |
| QA-32 | holds exactly one stage on a lead and never two | unit | AC6.6 | — |

#### Story 007 — A lead cannot be lost without a reason

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-33 | moves a lead to lost and stores the reason with it | API | AC7.1 | — |
| QA-34 | refuses a move to lost with no reason and names the reason field | API | AC7.2 | — |
| QA-35 | returns the reason on a lead in stage lost | API | AC7.3 | — |
| QA-36 | allows a move to a stage other than lost with no reason | API | AC7.4 | — |

#### Story 008 — Every ownership change is kept in the lead's history

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-37 | writes a lead_owner_history row when a lead is assigned | API | AC8.1 | — |
| QA-38 | keeps every owner a lead has had, not only the current one | API | AC8.2 | — |
| QA-39 | returns a lead's ownership history in the order the changes happened | API | AC8.3 | — |
| QA-40 | stores the moment of an ownership change in UTC | unit | AC8.4 | — |
| QA-41 | carries the reason for an ownership change in history | API | AC8.5 | SRS OQ-38 |

#### Story 009 — A name written in Bangla saves, searches and prints unchanged

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-42 | round-trips a customer name written in Bangla unchanged | unit | AC9.1 | — |
| QA-43 | round-trips a lost reason written in Bangla unchanged | unit | AC9.2 | — |
| QA-44 | finds a customer by a part of a Bangla name | API | AC9.3 | SRS OQ-29 |
| QA-45 | finds a customer by a part of an English name | API | AC9.4 | SRS OQ-29 |
| QA-46 | prints a Bangla name unchanged | manual | AC9.5 | SRS OQ-29 |

### E03 — Shifts, roster, leave and attendance

#### Story 010 — An employee requests leave and an approver approves it

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-47 | stores a leave request in the pending state | API | AC10.1 | — |
| QA-48 | approves a pending leave request | API | AC10.2 | BRD OQ-30 |
| QA-49 | does not treat a person with pending leave as absent | unit | AC10.3 | — |
| QA-50 | refuses a leave request whose end is earlier than its start | API | AC10.4 | — |
| QA-51 | treats a person as absent on the working days an approved request covers | unit | AC10.5 | — |
| QA-52 | answers 404 when a person outside scope asks for a leave request | API | AC10.6 | BRD OQ-27 |

#### Story 011 — Leave is counted in working days, and only approved leave makes a person absent

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-53 | counts neither Friday nor Saturday in a leave day count | unit | AC11.1 | — |
| QA-54 | counts each working day a leave request covers once | unit | AC11.2 | — |
| QA-55 | counts a person with pending leave as present | unit | AC11.3 | — |
| QA-56 | counts a person with refused leave as present | unit | AC11.4 | — |
| QA-57 | counts a person with cancelled leave as present | unit | AC11.5 | BRD OQ-31 |
| QA-58 | counts a person with approved leave as absent | unit | AC11.6 | — |
| QA-59 | does not move a person's open leads when their leave is approved | API | AC11.7 | SRS OQ-31 |

#### Story 012 — An employee checks in and checks out, and a checked-out person is away

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-60 | records a check-in with its moment | API | AC12.1 | — |
| QA-61 | records a check-out on the same attendance record | API | AC12.2 | — |
| QA-62 | counts a checked-out salesperson as away even while their shift is running | unit | AC12.3 | — |
| QA-63 | counts a person who has not checked in as away | unit | AC12.4 | — |
| QA-64 | refuses a second check-in and stores no second attendance record | API | AC12.5 | SRS OQ-12 |
| QA-65 | answers 404 when a person asks for another's attendance record | API | AC12.6 | — |
| QA-66 | applies the roster rule to a check-in outside a rostered shift | API | AC12.7 | BRD OQ-32, SRS OQ-32 |

#### Story 013 — The roster refuses a person on approved leave

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-67 | holds exactly the two shifts 10:00–16:00 and 16:00–22:00 | unit | AC13.1 | — |
| QA-68 | reads a week's roster as who works which day and which shift | API | AC13.2 | SRS OQ-09, SRS OQ-16 |
| QA-69 | refuses a roster entry for a person on approved leave | API | AC13.3 | BRD OQ-33 |
| QA-70 | accepts a roster entry for a person whose leave is only pending | API | AC13.4 | — |
| QA-71 | leaves no partial roster entry behind when it refuses one | API | AC13.5 | — |
| QA-72 | applies the scope rule to a roster read | API | AC13.6 | SRS OQ-25 |

#### Story 014 — The roster refuses a person placed in two shifts at the same time

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-73 | refuses a roster entry that places a person in two shifts at the same time | API | AC14.1 | SRS OQ-19, BRD OQ-33 |
| QA-74 | leaves the existing roster entry unchanged when it refuses a conflicting one | API | AC14.2 | — |
| QA-75 | accepts a roster entry for the same person on a different day | API | AC14.3 | — |
| QA-76 | answers a roster refusal with a status the module rules permit | API | AC14.4 | BRD OQ-33 |

### E04 — Lead assignment — the project's key rule

#### Story 015 — A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-77 | assigns a new lead to a salesperson who is rostered, checked in and not on approved leave | API | AC15.1 | SRS OQ-09, SRS OQ-05 |
| QA-78 | does not assign a lead to a salesperson not rostered for the current shift | unit | AC15.2 | SRS OQ-09 |
| QA-79 | does not assign a lead to a salesperson who has not checked in | unit | AC15.3 | SRS OQ-32 |
| QA-80 | does not assign a lead to a salesperson on approved leave | unit | AC15.4 | — |
| QA-81 | does not assign a lead to a salesperson who checked out mid-shift | unit | AC15.5 | — |
| QA-82 | keeps a salesperson with pending, refused or cancelled leave eligible | unit | AC15.6 | — |
| QA-83 | gives an assigned lead exactly one owner | unit | AC15.7 | — |

#### Story 016 — A lead of 100 pieces or more goes only to a senior salesperson

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-84 | assigns a lead of 100 pieces or more to a senior salesperson | unit | AC16.1 | SRS OQ-28 |
| QA-85 | does not assign a lead of 100 pieces or more to a junior salesperson | unit | AC16.2 | — |
| QA-86 | allows a lead of 99 pieces to go to a junior salesperson | unit | AC16.3 | — |
| QA-87 | lets a lead of 100 pieces or more wait rather than go to a junior salesperson | API | AC16.4 | — |
| QA-88 | reads seniority from the employee record for the 100-piece gate | unit | AC16.5 | SRS OQ-28 |

#### Story 017 — The fewest open leads wins, and on a tie the longest wait since the last lead

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-89 | assigns a lead to the eligible salesperson holding the fewest open leads | unit | AC17.1 | SRS OQ-37, BRD OQ-16 |
| QA-90 | breaks a tie by the longest wait since the last lead | unit | AC17.2 | SRS OQ-41 |
| QA-91 | sends the receiving salesperson an in-app notice | UI | AC17.3 | SRS OQ-07 |
| QA-92 | counts a newly assigned lead in its owner's open leads | unit | AC17.4 | — |
| QA-93 | gives an assigned lead exactly one owner and never two | unit | AC17.5 | — |
| QA-94 | applies the tie-break rule to a salesperson who has never held a lead | unit | AC17.6 | SRS OQ-41 |
| QA-95 | counts open leads over the scope the rule uses | unit | AC17.7 | SRS OQ-37, BRD OQ-16 |

#### Story 018 — With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-96 | lets a lead wait with no owner when nobody eligible is checked in | API | AC18.1 | — |
| QA-97 | never assigns a waiting lead to an ineligible or checked-out salesperson | unit | AC18.2 | — |
| QA-98 | sends the sales manager an in-app notice when a lead waits | UI | AC18.3 | SRS OQ-07, SRS OQ-17 |
| QA-99 | gives a waiting lead out when an eligible salesperson checks in | API | AC18.4 | SRS OQ-22 |
| QA-100 | keeps a lead waiting when an ineligible person checks in | API | AC18.5 | — |
| QA-101 | gives several waiting leads out in a deterministic order | API | AC18.6 | BRD OQ-21 |
| QA-102 | answers `POST /leads` with a permitted status when the lead must wait | API | AC18.7 | SRS OQ-13 |

#### Story 019 — Two leads arriving at the same moment never break the fewest-open rule

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-103 | lets a second simultaneous lead see the count that includes the first | unit | AC19.1 | — |
| QA-104 | gives each of two simultaneous leads exactly one owner | unit | AC19.2 | — |
| QA-105 | reads the counts and writes the owner inside one lock, not two steps | manual | AC19.3 | — |
| QA-106 | keeps the per-minute job and a concurrent `POST /leads` from interleaving | unit | AC19.4 | — |
| QA-107 | keeps a check-in release and a concurrent `POST /leads` from interleaving | unit | AC19.5 | — |
| QA-108 | writes exactly one history row per assignment, not two | unit | AC19.6 | — |

#### Story 020 — The 2-working-hour clock counts only shift hours on working days

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-109 | makes an uncontacted lead due after 2 working hours of shift time | unit | AC20.1 | SRS OQ-15 |
| QA-110 | makes a lead arriving 21:30 Thursday due at 11:30 Sunday | unit | AC20.2 | SRS OQ-05 |
| QA-111 | lets neither Friday nor Saturday contribute shift hours to the clock | unit | AC20.3 | — |
| QA-112 | lets no time outside 10:00–16:00 and 16:00–22:00 count towards the clock | unit | AC20.4 | SRS OQ-05 |
| QA-113 | judges dates and deadlines in Dhaka time (UTC+6) | unit | AC20.5 | — |
| QA-114 | tells the manager when a lead moves on past its deadline | API | AC20.6 | SRS OQ-07, SRS OQ-17 |
| QA-115 | starts the 2-working-hour clock where the rule says it starts | unit | AC20.7 | SRS OQ-15 |
| QA-116 | chooses the next eligible salesperson by the rule for a reassignment | unit | AC20.8 | SRS OQ-21, BRD OQ-20 |

#### Story 021 — The per-minute job moves a lead past its deadline and tells the manager

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-117 | runs the background job every minute | manual | AC21.1 | SRS OQ-27 |
| QA-118 | moves a lead past its 2-working-hour deadline to the next eligible salesperson | API | AC21.2 | SRS OQ-15, SRS OQ-21 |
| QA-119 | sends the manager an in-app notice when the job moves a lead | API | AC21.3 | SRS OQ-07 |
| QA-120 | does not move an already-moved lead a second time in one run | unit | AC21.4 | — |
| QA-121 | leaves a lead that reached contacted before its deadline alone | unit | AC21.5 | — |
| QA-122 | takes the assignment lock when the job reassigns a lead | manual | AC21.6 | — |
| QA-123 | writes a lead_owner_history row when the job moves a lead | API | AC21.7 | — |
| QA-124 | schedules the job with the mechanism the team chose | manual | AC21.8 | SRS OQ-27 |

### E05 — Reporting, targets and money

#### Story 022 — The report gives won, open and lost leads per salesperson for a month

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-125 | reports won, open and lost counts per salesperson for a month | API | AC22.1 | SRS OQ-10, SRS OQ-16 |
| QA-126 | reports a salesperson with no leads as zero, not as missing | API | AC22.2 | — |
| QA-127 | limits a manager's report to their own team | API | AC22.3 | BRD OQ-27 |
| QA-128 | applies the scope rule when a salesperson asks for the report | API | AC22.4 | SRS OQ-25 |
| QA-129 | reads the month parameter in the format the system uses | API | AC22.5 | SRS OQ-10, SRS OQ-16, BRD OQ-13 |
| QA-130 | counts open leads in the report by the system's definition | unit | AC22.6 | SRS OQ-37 |

#### Story 023 — The report gives how fast each lead was first contacted

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-131 | shows a first-contact speed for a lead that reached contacted | API | AC23.1 | SRS OQ-33 |
| QA-132 | shows a never-contacted lead with no speed instead of dropping it | API | AC23.2 | — |
| QA-133 | orders two leads correctly by their first-contact speed | unit | AC23.3 | SRS OQ-33 |
| QA-134 | measures first-contact speed from the start point and in the unit the team set | unit | AC23.4 | SRS OQ-33 |

#### Story 024 — A salesperson sees their own won revenue against their monthly target, in taka with its sign

| ID | Checkpoint name | Type | Proves | Blocked on |
|---|---|---|---|---|
| QA-135 | returns the caller's own monthly target for the current month | API | AC24.1 | SRS OQ-20 |
| QA-136 | returns the caller's won revenue against their target | API | AC24.2 | SRS OQ-18, BRD OQ-36 |
| QA-137 | states that no target is set rather than showing a misleading zero | UI | AC24.3 | — |
| QA-138 | answers 404 when a salesperson asks for a colleague's target or revenue | API | AC24.4 | — |
| QA-139 | renders every amount in taka with its sign | UI | AC24.5 | BRD OQ-38, SRS OQ-24 |
| QA-140 | computes won revenue by the measure the team chose | unit | AC24.6 | SRS OQ-18, BRD OQ-36 |
| QA-141 | resolves the target month by the system's month boundary | unit | AC24.7 | SRS OQ-10 |

---

## 3. Traceability — acceptance criterion to checkpoint

Every one of the 141 acceptance criteria maps to exactly one checkpoint. Read with §4, which maps the other way.

| Story | Criterion | Checkpoint |
|---|---|---|
| 001 | AC1.1, AC1.2, AC1.3, AC1.4, AC1.5, AC1.6 | QA-01, QA-02, QA-03, QA-04, QA-05, QA-06 |
| 002 | AC2.1, AC2.2, AC2.3, AC2.4, AC2.5, AC2.6 | QA-07, QA-08, QA-09, QA-10, QA-11, QA-12 |
| 003 | AC3.1, AC3.2, AC3.3, AC3.4 | QA-13, QA-14, QA-15, QA-16 |
| 004 | AC4.1, AC4.2, AC4.3, AC4.4, AC4.5 | QA-17, QA-18, QA-19, QA-20, QA-21 |
| 005 | AC5.1, AC5.2, AC5.3, AC5.4, AC5.5 | QA-22, QA-23, QA-24, QA-25, QA-26 |
| 006 | AC6.1, AC6.2, AC6.3, AC6.4, AC6.5, AC6.6 | QA-27, QA-28, QA-29, QA-30, QA-31, QA-32 |
| 007 | AC7.1, AC7.2, AC7.3, AC7.4 | QA-33, QA-34, QA-35, QA-36 |
| 008 | AC8.1, AC8.2, AC8.3, AC8.4, AC8.5 | QA-37, QA-38, QA-39, QA-40, QA-41 |
| 009 | AC9.1, AC9.2, AC9.3, AC9.4, AC9.5 | QA-42, QA-43, QA-44, QA-45, QA-46 |
| 010 | AC10.1, AC10.2, AC10.3, AC10.4, AC10.5, AC10.6 | QA-47, QA-48, QA-49, QA-50, QA-51, QA-52 |
| 011 | AC11.1, AC11.2, AC11.3, AC11.4, AC11.5, AC11.6, AC11.7 | QA-53, QA-54, QA-55, QA-56, QA-57, QA-58, QA-59 |
| 012 | AC12.1, AC12.2, AC12.3, AC12.4, AC12.5, AC12.6, AC12.7 | QA-60, QA-61, QA-62, QA-63, QA-64, QA-65, QA-66 |
| 013 | AC13.1, AC13.2, AC13.3, AC13.4, AC13.5, AC13.6 | QA-67, QA-68, QA-69, QA-70, QA-71, QA-72 |
| 014 | AC14.1, AC14.2, AC14.3, AC14.4 | QA-73, QA-74, QA-75, QA-76 |
| 015 | AC15.1, AC15.2, AC15.3, AC15.4, AC15.5, AC15.6, AC15.7 | QA-77, QA-78, QA-79, QA-80, QA-81, QA-82, QA-83 |
| 016 | AC16.1, AC16.2, AC16.3, AC16.4, AC16.5 | QA-84, QA-85, QA-86, QA-87, QA-88 |
| 017 | AC17.1, AC17.2, AC17.3, AC17.4, AC17.5, AC17.6, AC17.7 | QA-89, QA-90, QA-91, QA-92, QA-93, QA-94, QA-95 |
| 018 | AC18.1, AC18.2, AC18.3, AC18.4, AC18.5, AC18.6, AC18.7 | QA-96, QA-97, QA-98, QA-99, QA-100, QA-101, QA-102 |
| 019 | AC19.1, AC19.2, AC19.3, AC19.4, AC19.5, AC19.6 | QA-103, QA-104, QA-105, QA-106, QA-107, QA-108 |
| 020 | AC20.1, AC20.2, AC20.3, AC20.4, AC20.5, AC20.6, AC20.7, AC20.8 | QA-109, QA-110, QA-111, QA-112, QA-113, QA-114, QA-115, QA-116 |
| 021 | AC21.1, AC21.2, AC21.3, AC21.4, AC21.5, AC21.6, AC21.7, AC21.8 | QA-117, QA-118, QA-119, QA-120, QA-121, QA-122, QA-123, QA-124 |
| 022 | AC22.1, AC22.2, AC22.3, AC22.4, AC22.5, AC22.6 | QA-125, QA-126, QA-127, QA-128, QA-129, QA-130 |
| 023 | AC23.1, AC23.2, AC23.3, AC23.4 | QA-131, QA-132, QA-133, QA-134 |
| 024 | AC24.1, AC24.2, AC24.3, AC24.4, AC24.5, AC24.6, AC24.7 | QA-135, QA-136, QA-137, QA-138, QA-139, QA-140, QA-141 |

### Criterion count per story

| Story | 001 | 002 | 003 | 004 | 005 | 006 | 007 | 008 | 009 | 010 | 011 | 012 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Criteria | 6 | 6 | 4 | 5 | 5 | 6 | 4 | 5 | 5 | 6 | 7 | 7 |

| Story | 013 | 014 | 015 | 016 | 017 | 018 | 019 | 020 | 021 | 022 | 023 | 024 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Criteria | 6 | 4 | 7 | 5 | 7 | 7 | 6 | 8 | 8 | 6 | 4 | 7 |

**Total: 141 criteria, 141 checkpoints.**

## 4. Traceability — checkpoint to acceptance criterion

The reverse of §3, so a checkpoint can be traced back to the criterion it proves without reading the whole file.

| Checkpoint | Criterion | Story | Type |
|---|---|---|---|
| QA-01 | AC1.1 | 001 | API |
| QA-02 | AC1.2 | 001 | API |
| QA-03 | AC1.3 | 001 | API |
| QA-04 | AC1.4 | 001 | API |
| QA-05 | AC1.5 | 001 | API |
| QA-06 | AC1.6 | 001 | unit |
| QA-07 | AC2.1 | 002 | API |
| QA-08 | AC2.2 | 002 | manual |
| QA-09 | AC2.3 | 002 | API |
| QA-10 | AC2.4 | 002 | API |
| QA-11 | AC2.5 | 002 | API |
| QA-12 | AC2.6 | 002 | API |
| QA-13 | AC3.1 | 003 | API |
| QA-14 | AC3.2 | 003 | UI |
| QA-15 | AC3.3 | 003 | API |
| QA-16 | AC3.4 | 003 | unit |
| QA-17 | AC4.1 | 004 | API |
| QA-18 | AC4.2 | 004 | API |
| QA-19 | AC4.3 | 004 | API |
| QA-20 | AC4.4 | 004 | API |
| QA-21 | AC4.5 | 004 | API |
| QA-22 | AC5.1 | 005 | API |
| QA-23 | AC5.2 | 005 | API |
| QA-24 | AC5.3 | 005 | API |
| QA-25 | AC5.4 | 005 | API |
| QA-26 | AC5.5 | 005 | API |
| QA-27 | AC6.1 | 006 | API |
| QA-28 | AC6.2 | 006 | API |
| QA-29 | AC6.3 | 006 | API |
| QA-30 | AC6.4 | 006 | API |
| QA-31 | AC6.5 | 006 | unit |
| QA-32 | AC6.6 | 006 | unit |
| QA-33 | AC7.1 | 007 | API |
| QA-34 | AC7.2 | 007 | API |
| QA-35 | AC7.3 | 007 | API |
| QA-36 | AC7.4 | 007 | API |
| QA-37 | AC8.1 | 008 | API |
| QA-38 | AC8.2 | 008 | API |
| QA-39 | AC8.3 | 008 | API |
| QA-40 | AC8.4 | 008 | unit |
| QA-41 | AC8.5 | 008 | API |
| QA-42 | AC9.1 | 009 | unit |
| QA-43 | AC9.2 | 009 | unit |
| QA-44 | AC9.3 | 009 | API |
| QA-45 | AC9.4 | 009 | API |
| QA-46 | AC9.5 | 009 | manual |
| QA-47 | AC10.1 | 010 | API |
| QA-48 | AC10.2 | 010 | API |
| QA-49 | AC10.3 | 010 | unit |
| QA-50 | AC10.4 | 010 | API |
| QA-51 | AC10.5 | 010 | unit |
| QA-52 | AC10.6 | 010 | API |
| QA-53 | AC11.1 | 011 | unit |
| QA-54 | AC11.2 | 011 | unit |
| QA-55 | AC11.3 | 011 | unit |
| QA-56 | AC11.4 | 011 | unit |
| QA-57 | AC11.5 | 011 | unit |
| QA-58 | AC11.6 | 011 | unit |
| QA-59 | AC11.7 | 011 | API |
| QA-60 | AC12.1 | 012 | API |
| QA-61 | AC12.2 | 012 | API |
| QA-62 | AC12.3 | 012 | unit |
| QA-63 | AC12.4 | 012 | unit |
| QA-64 | AC12.5 | 012 | API |
| QA-65 | AC12.6 | 012 | API |
| QA-66 | AC12.7 | 012 | API |
| QA-67 | AC13.1 | 013 | unit |
| QA-68 | AC13.2 | 013 | API |
| QA-69 | AC13.3 | 013 | API |
| QA-70 | AC13.4 | 013 | API |
| QA-71 | AC13.5 | 013 | API |
| QA-72 | AC13.6 | 013 | API |
| QA-73 | AC14.1 | 014 | API |
| QA-74 | AC14.2 | 014 | API |
| QA-75 | AC14.3 | 014 | API |
| QA-76 | AC14.4 | 014 | API |
| QA-77 | AC15.1 | 015 | API |
| QA-78 | AC15.2 | 015 | unit |
| QA-79 | AC15.3 | 015 | unit |
| QA-80 | AC15.4 | 015 | unit |
| QA-81 | AC15.5 | 015 | unit |
| QA-82 | AC15.6 | 015 | unit |
| QA-83 | AC15.7 | 015 | unit |
| QA-84 | AC16.1 | 016 | unit |
| QA-85 | AC16.2 | 016 | unit |
| QA-86 | AC16.3 | 016 | unit |
| QA-87 | AC16.4 | 016 | API |
| QA-88 | AC16.5 | 016 | unit |
| QA-89 | AC17.1 | 017 | unit |
| QA-90 | AC17.2 | 017 | unit |
| QA-91 | AC17.3 | 017 | UI |
| QA-92 | AC17.4 | 017 | unit |
| QA-93 | AC17.5 | 017 | unit |
| QA-94 | AC17.6 | 017 | unit |
| QA-95 | AC17.7 | 017 | unit |
| QA-96 | AC18.1 | 018 | API |
| QA-97 | AC18.2 | 018 | unit |
| QA-98 | AC18.3 | 018 | UI |
| QA-99 | AC18.4 | 018 | API |
| QA-100 | AC18.5 | 018 | API |
| QA-101 | AC18.6 | 018 | API |
| QA-102 | AC18.7 | 018 | API |
| QA-103 | AC19.1 | 019 | unit |
| QA-104 | AC19.2 | 019 | unit |
| QA-105 | AC19.3 | 019 | manual |
| QA-106 | AC19.4 | 019 | unit |
| QA-107 | AC19.5 | 019 | unit |
| QA-108 | AC19.6 | 019 | unit |
| QA-109 | AC20.1 | 020 | unit |
| QA-110 | AC20.2 | 020 | unit |
| QA-111 | AC20.3 | 020 | unit |
| QA-112 | AC20.4 | 020 | unit |
| QA-113 | AC20.5 | 020 | unit |
| QA-114 | AC20.6 | 020 | API |
| QA-115 | AC20.7 | 020 | unit |
| QA-116 | AC20.8 | 020 | unit |
| QA-117 | AC21.1 | 021 | manual |
| QA-118 | AC21.2 | 021 | API |
| QA-119 | AC21.3 | 021 | API |
| QA-120 | AC21.4 | 021 | unit |
| QA-121 | AC21.5 | 021 | unit |
| QA-122 | AC21.6 | 021 | manual |
| QA-123 | AC21.7 | 021 | API |
| QA-124 | AC21.8 | 021 | manual |
| QA-125 | AC22.1 | 022 | API |
| QA-126 | AC22.2 | 022 | API |
| QA-127 | AC22.3 | 022 | API |
| QA-128 | AC22.4 | 022 | API |
| QA-129 | AC22.5 | 022 | API |
| QA-130 | AC22.6 | 022 | unit |
| QA-131 | AC23.1 | 023 | API |
| QA-132 | AC23.2 | 023 | API |
| QA-133 | AC23.3 | 023 | unit |
| QA-134 | AC23.4 | 023 | unit |
| QA-135 | AC24.1 | 024 | API |
| QA-136 | AC24.2 | 024 | API |
| QA-137 | AC24.3 | 024 | UI |
| QA-138 | AC24.4 | 024 | API |
| QA-139 | AC24.5 | 024 | UI |
| QA-140 | AC24.6 | 024 | unit |
| QA-141 | AC24.7 | 024 | unit |

---

## 5. Test types, and what each must do

Per `instructions.md` §Test. The type is not a suggestion; it is what the module rules require of that test.

| Type | What it must do | Source |
|---|---|---|
| **unit** | Cover each business rule in the code, away from the database and the network. | §Test item 2 |
| **API** | Call each endpoint once with good input and once with bad, and check the status code **and** the body. | §Test item 3 |
| **UI** | Run the main flows in a real browser, in their own folder, listed as a part in `SUBMISSION.md`, with a config that starts the app they test. | §Test item 4 |
| **manual** | A check a person performs and records, in `aidlc-docs/construction/qa/`. | §Test items 9, 10 |

### Distribution

| Type | Count | Checkpoints |
|---|---|---|
| unit | 54 | QA-06, QA-16, QA-31, QA-32, QA-40, QA-42, QA-43, QA-49, QA-51, QA-53, QA-54, QA-55, QA-56, QA-57, QA-58, QA-62, QA-63, QA-67, QA-78, QA-79, QA-80, QA-81, QA-82, QA-83, QA-84, QA-85, QA-86, QA-88, QA-89, QA-90, QA-92, QA-93, QA-94, QA-95, QA-97, QA-103, QA-104, QA-106, QA-107, QA-108, QA-109, QA-110, QA-111, QA-112, QA-113, QA-115, QA-116, QA-120, QA-121, QA-130, QA-133, QA-134, QA-140, QA-141 |
| API | 76 | QA-01, QA-02, QA-03, QA-04, QA-05, QA-07, QA-09, QA-10, QA-11, QA-12, QA-13, QA-15, QA-17, QA-18, QA-19, QA-20, QA-21, QA-22, QA-23, QA-24, QA-25, QA-26, QA-27, QA-28, QA-29, QA-30, QA-33, QA-34, QA-35, QA-36, QA-37, QA-38, QA-39, QA-41, QA-44, QA-45, QA-47, QA-48, QA-50, QA-52, QA-59, QA-60, QA-61, QA-64, QA-65, QA-66, QA-68, QA-69, QA-70, QA-71, QA-72, QA-73, QA-74, QA-75, QA-76, QA-77, QA-87, QA-96, QA-99, QA-100, QA-101, QA-102, QA-114, QA-118, QA-119, QA-123, QA-125, QA-126, QA-127, QA-128, QA-129, QA-131, QA-132, QA-135, QA-136, QA-138 |
| UI | 5 | QA-14, QA-91, QA-98, QA-137, QA-139 |
| manual | 6 | QA-08, QA-46, QA-105, QA-117, QA-122, QA-124 |

The business rules of the brief sit in **unit** tests, as §Test item 2 requires: eligibility, the seniority gate, fewest-open, the tie-break, the two roster refusals, working-day counting, the deadline clock, the lock. The endpoints sit in **API** tests, each called once good and once bad. The five flows a person actually walks sit in **UI** tests. The six things a machine cannot judge — that a password is not stored in plain text, that a Bangla name prints, that a lock really wraps the read and the write, that a job runs every minute, that the scheduler is the one chosen — are **manual**, and are recorded in the QA files of §8.

**Note on the UI count.** Only the flows whose whole point is what a person sees are UI tests: customer history, the salesperson's notice, the manager's notice, the "no target set" state, and money rendered with its sign. The rest of the main flows are covered by their API tests and by the UI walkthroughs in §8; `instructions.md` §Test item 4 requires the main flows to run in a real browser, and the UI test folder is built to cover them. `Blocked: SRS OQ-03` — the QA automation tool is not chosen; the permitted names are playwright and cypress.

---

## 6. Coverage targets

`instructions.md` §Test item 8: the test command writes a coverage report for each part. The targets are:

| Part | Coverage target |
|---|---|
| **API** | **80%** |
| **Web** | **65%** |

These are the module's numbers, quoted verbatim. They are not this project's choice and are not adjustable.

**Unblocked 2026-12-22.** `SRS OQ-01`, `OQ-02`, `OQ-03` and `OQ-04` are answered — `docs/adr/0008-stack-and-database.md` and `docs/adr/0009-repo-layout.md` are both **Decided**. The parts exist and each has a coverage command:

| Part | Path | Test runner | Coverage command | Target |
|---|---|---|---|---|
| **API** | `src/api` + `src/tests` | xUnit | `dotnet test SutoliTees.slnx --collect:"XPlat Code Coverage" --settings:coverlet.runsettings` | **80%** |
| **Web** | `src/web` | Karma + Jasmine | `npm --prefix src/web run test:coverage` | **65%** |

The targets are the module's own numbers, quoted verbatim, and are not adjustable. **They are still targets, not measurements** — no coverage report has been produced, because no build, test suite, lint or coverage run has been performed.

Also required by §Test item 8: **before hand-in, every test passes and the linter reports no errors.** And §Code and Git item 3: each function's complexity is **15 or less**, and under **5%** of the code is duplicated.

---

## 7. These checkpoints are the regression suite

`instructions.md` §Test item 6: the QA checkpoints become the regression suite, and that one command runs every test before each push. Every bug fixed gets a test that would have caught it.

So: **every checkpoint in §2 must end up as a named test**, and the name of that test is the checkpoint's name. A checkpoint with no test is an unfinished checkpoint, not a documented intention.

The module's own example of the naming rule, from `instructions.md` §Test item 1 — *"moves open orders to a checked-in colleague when leave is approved"* — is an illustration for another project. The rule it illustrates is binding here; the example's content is not.

---

## 8. Manual QA files — required, not yet written

`instructions.md` §Test items 9 and 10 require the following files in `aidlc-docs/construction/qa/`. **None of them exists yet.** They are written during construction, when the app can be run.

| File | What it must contain | Status |
|---|---|---|
| `test-plan.md` | Scope, approach, entry criteria and exit criteria. | **Not written** |
| Test cases | One test case for each acceptance criterion and each edge case — that is, one for each of the 141 criteria in §2, plus the edge cases the blocked checkpoints name once their open questions are answered. | **Not written** |
| Exploratory testing | Free exploration of the running app, recorded with what was tried and what was found. | **Not written** |
| Role-based access testing | Each of the four roles — owner, sales manager, salesperson, operator — exercised against every route, checking that each role is allowed only its own actions. | **Not written** |
| Bug list | Each bug with its severity, the steps to reproduce it, and its status. | **Not written** |
| `qa-signoff.md` | The sign-off at the end. | **Not written** |
| `uat.md` | The owner's scenarios, written in the owner's words, with the result of each. | **Not written** |

**The owner's scenarios for `uat.md` begin with the brief's own demo, in the brief's own words:**

> Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the one at work. Then a lead left uncontacted moves on after 2 working hours.

That scenario is the acceptance demonstration for stories 015, 016, 018 and 021 together, and the reason stories 010, 012 and 013 exist. The remaining owner scenarios are written with the owner, not invented here.

---

## 9. What blocks the most checkpoints

Grouped so a human can see what a single ruling unblocks. Each line names the checkpoints that could not be written until that question was answered.

**Written 2026-12-22; every row below was answered on 2026-12-22 or 2026-12-23** except **SRS OQ-06**, which is answered in part — the lockout duration, the hashing algorithm and the token lifetime are still open (GR-010). The table is kept as the record of what each ruling unblocked; read it with `aidlc-docs/gap-register.md`, which carries the ruling and its date.

| Open question | Blocks | Checkpoints |
|---|---|---|
| **SRS OQ-07** — the in-app notice mechanism | Every notice checkpoint | QA-91, QA-98, QA-114, QA-119 |
| **SRS OQ-37** — which stages count as an open lead | The fewest-open rule and the one-owner check | QA-89, QA-95, QA-130 |
| **SRS OQ-25** — which actions each role may take | Every role-check checkpoint | QA-10, QA-12, QA-72, QA-128 |
| **SRS OQ-09 / SRS OQ-16** — roster week boundary and parameter formats | Roster and report reads | QA-68, QA-125, QA-129 |
| **SRS OQ-10 / BRD OQ-13** — month boundary and which month a lead counts in | Report and target month | QA-125, QA-129, QA-141 |
| **SRS OQ-15** — where the 2-hour clock starts | The deadline checkpoints | QA-109, QA-115, QA-118 |
| **SRS OQ-17** — whether "the sales manager" is the role, and whether there is one | The manager-notice checkpoints | QA-98, QA-114 |
| **SRS OQ-06** — the authentication mechanism and hashing algorithm | Sign-in checkpoints | QA-07, QA-08 |
| **SRS OQ-27** — the scheduling mechanism for the per-minute job | The job checkpoints | QA-117, QA-124 |
| **SRS OQ-33** — the unit and start point of first-contact speed | The report's speed figure | QA-131, QA-133, QA-134 |
| **SRS OQ-18 / BRD OQ-36** — where a lead's money lives, and whether the target counts won leads or confirmed orders | Every won-revenue checkpoint | QA-136, QA-140 |
| **SRS OQ-28** — what makes a salesperson senior | The 100-piece gate | QA-84, QA-88 |
| **SRS OQ-41** — what the tie-break reads, and what it does for a salesperson who never held a lead | The tie-break | QA-90, QA-94 |
| **SRS OQ-21 / BRD OQ-20** — what "next eligible" means, and how many times a lead may move | Reassignment | QA-116, QA-118 |
| **BRD OQ-27** — what defines a manager's team | Manager scope | QA-19, QA-52, QA-127 |
| **BRD OQ-30 / BRD OQ-31** — who approves leave, and which leave states exist | Leave | QA-48, QA-57 |
| **BRD OQ-32 / SRS OQ-32** — check-in outside a rostered shift, and at a shift boundary | Attendance | QA-66 |
| **BRD OQ-33 / SRS OQ-12** — the status code of a refusal and of a duplicate | The two roster refusals and duplicate check-in | QA-64, QA-69, QA-73, QA-76 |
| **SRS OQ-19** — what "two shifts at the same time" means | The second roster refusal | QA-73 |
| **SRS OQ-13** — what `POST /leads` answers when the lead must wait | The waiting lead | QA-102 |
| **SRS OQ-22 / BRD OQ-21** — racing check-ins, and the order waiting leads are given out in | The waiting lead | QA-99, QA-101 |
| **SRS OQ-23** — 404 or 403 for another person's record | The scope rule | QA-17 |
| **SRS OQ-26** — whether the owner sees every record | The owner's scope | QA-21 |
| **SRS OQ-29** — how far Bangla support reaches | Bangla search and printing | QA-44, QA-45, QA-46 |
| **SRS OQ-30** — page size and default | Paged lists | QA-05 |
| **SRS OQ-34** — the shape of sizes and colours | Lead validation | QA-22 |
| **SRS OQ-38 / BRD OQ-38** — whether history records a reason; which money sign is shown | History and money | QA-41, QA-139 |
| **SRS OQ-20 / SRS OQ-24** — where the target lives; the numeric type and rounding rule for money | Target and money | QA-135, QA-139 |
| **SRS OQ-08** — what a next follow-up date is | The open-lead rule | QA-26 |
| **SRS OQ-40** — who may create a lead | Lead creation | QA-22 |
| **SRS OQ-31** — whether approving leave reassigns open leads | Leave approval | QA-59 |
| **SRS OQ-35** — whether the ten named endpoints are the complete API | Customer endpoints | QA-13 |
| **SRS OQ-01, OQ-02, OQ-03, OQ-04** — stack, database, front end, layout | Coverage measurement, UI tool | §6 |

**This section was written when no ruling existed.** The rulings of 2026-12-22 and 2026-12-23 closed every row above except the remainder of SRS OQ-06, so the checkpoints named here can now be written against a ruled value. `aidlc-docs/a2-answers.md` still does not exist and no agent may create it; the rulings live in `docs/adr/0008` … `docs/adr/0025` and in `aidlc-docs/gap-register.md`.

---

## 10. What this document does not decide

- **No status code, no stack, no library, no version, no port, no timezone beyond the two the sources state.** Every value the sources do not supply appears in §2 as `Blocked on` and in §9 as a blocker.
- **No test code, no test framework, no folder names.** §Test items 5 and 7 fix the shape — tests in their own folders with their own config, fixtures and test data committed — and the runner waits on `SRS OQ-01`.
- **No coverage figure above or below the module's own 80% and 65%.**
- **No story status.** Status lives only on the memory-bank story in Act 2.

## 11. Document conventions

- Every number in this document is quoted from `project-2-sutoli-tees.md` or `instructions.md`. No other number has been introduced.
- Every checkpoint is named after the rule it proves, per `instructions.md` §Test item 1.
- Every checkpoint traces in both directions: §3 from criterion to checkpoint, §4 from checkpoint to criterion.
- `BRD OQ-nn` is `aidlc-docs/brd.md` §7; `SRS OQ-nn` is `aidlc-docs/srs.md` §12; `personas OQ-nn` is `aidlc-docs/personas.md` §9.
- No template placeholder line is left anywhere in this file.
