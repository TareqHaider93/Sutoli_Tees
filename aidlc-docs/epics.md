# Epics — Sutoli Tees

BMAD agent: PO

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Document status:** draft for human review. Human rulings were given on 2026-12-22 and 2026-12-23 and are held in `docs/adr/0008` … `docs/adr/0025`; 87 of the 90 rows of `aidlc-docs/gap-register.md` are answered. `aidlc-docs/a2-answers.md` does not exist and is not created here. A `Blocked on` list below names a row that was open when this document was written; check the register before treating it as still blocking.
**Written from:** `project-2-sutoli-tees.md`, `instructions.md`, `aidlc-docs/brd.md` (BR-1…BR-12, MR-1…MR-7), `aidlc-docs/srs.md` (SRS-001…SRS-109), `aidlc-docs/personas.md`, `aidlc-docs/prd.md` (CAP-1…CAP-19), `docs/adr/0001…0009`, `aidlc-docs/inception/application-design/`.

---

## 1. Why five epics, and why in this order

The brief's 12 requirements fall into three groups — CRM (1–4), HR (5–8), and HR and CRM together (9–12). That grouping is a good description of the product but a bad build order: requirement 9, the rule the whole project exists for, cannot be built before requirements 6, 7 and 8, because it reads the roster, the attendance and the approved leave they produce. Requirement 4 cannot be read before leads have stages.

So the epics are cut along the **dependency** the rules force, while keeping the brief's own pairs of requirements together inside each epic:

- **E01** — access, employees and reference data (brief 5, 1). Everything downstream needs a signed-in person with a role, a seniority and a scope, and a customer to hang a lead on.
- **E02** — leads and their lifecycle (brief 2, 3). The thing being assigned has to exist and have stages before it can be routed.
- **E03** — shifts, roster, leave and attendance (brief 6, 7, 8). The evidence of who is at work, which E04 reads.
- **E04** — lead assignment (brief 9, 10, 11). The project's key rule, and the only epic that reads all three others.
- **E05** — reporting and targets (brief 4, 12). Reads what E02 and E04 produced, so it comes last.

**One adjustment from the suggested grouping, and why.** The suggested grouping put brief requirement 1 (customers) in E01 with requirement 5. That is kept: a customer record is reference data, and no lead can be created without one. But two things are **not** given an epic of their own, because they are not features of one area — they are rules that bind every epic:

- **The in-app notices** of requirements 9, 10 and 11 live in E04, where all three notices originate. They are not split into a notification epic, because a notice that is not produced by the rule it reports is worthless.
- **The module-wide rules** MR-1…MR-7 (working days, Dhaka time, ownership scope and 404, Bangla and English, approved leave only, one owner and a next follow-up date, taka) are **not** a sixth epic. Each is proven inside the epic whose behaviour it governs, and `aidlc-docs/qa-checkpoints.md` records which. A separate "compliance" epic would produce documents rather than working behaviour.

**The stage names are exactly new, contacted, quotation, won, lost.** No epic adds one.

---

## 2. E01 — Access, employees and reference data

**Goal.** Every person who works at Sutoli Tees has a record carrying their role, their seniority and their login, can sign in, and can see only what their scope allows. A customer record exists to hang leads on.

**Why it matters.** The brief's failure was a 300-piece lead going to a salesperson who was on leave. Every later rule asks two questions about a person — *what may they do at all?* and *are they senior?* — and both are answered here. Requirement 9 routes a lead of 100 pieces or more only to a senior salesperson; without seniority on the employee record there is no way to apply that gate. And the scope rule is what protects the number requirement 9 compares: a salesperson who could read a colleague's lead list could see how many open leads each colleague holds, which is the very figure the fewest-open rule ranks on.

**Capabilities.** CAP-5 (employees, roles, seniority, sign-in), CAP-1 (customer records and history), CAP-15 (ownership scope and the 404 rule).

**Requirements.** BR-5 (brief 5), BR-1 (brief 1), MR-3, MR-4.

**Slice.** V1 — the thinnest end-to-end path: an owner signs in, creates an employee, signs out; that employee signs in and sees nothing that is not theirs; a customer record exists and its history is readable.

**Story range.** 001–004.

| # | Story | What it proves |
|---|---|---|
| 001 | An owner keeps employee records with role, seniority and login | SRS-007, SRS-031…SRS-034, SRS-039 |
| 002 | Every role signs in and every route is checked on the server | SRS-035, SRS-085, SRS-086, SRS-087 |
| 003 | A salesperson reads a customer's history before calling | SRS-001, SRS-036 |
| 004 | A record that is not yours answers the same as one that does not exist | SRS-063, SRS-064 |

**Blocked on.** The authentication mechanism, the login identifier and the hashing algorithm — `Blocked: SRS OQ-06`, `Blocked: personas OQ-50`. Which actions each of the four roles may take — `Blocked: SRS OQ-25`. Whether the `owner` role is inside or outside the per-user scope — `Blocked: SRS OQ-26`. Whether a record that exists but belongs to another user answers 404 or 403 — `Blocked: SRS OQ-23`. What defines a manager's "team" — `Blocked: BRD OQ-27`. What makes a salesperson senior — `Blocked: SRS OQ-28`. What a customer's "history" contains — `Blocked: BRD OQ-37`. No endpoint for customers or employees appears in the brief's endpoint list — `Blocked: SRS OQ-35`.

---

## 3. E02 — Leads and their lifecycle

**Goal.** A lead carries what the client actually asked for — quantity, sizes, colours and deadline — and moves through the five stages the brief names, with a reason required whenever it is lost.

**Why it matters.** Today leads live in a group chat, so a lead goes to whoever notices it and the enquiry survives only in the memory of whoever read the message. The brief's own wording shows the cost: the client who wanted 300 tees waited six days and ordered elsewhere, and the reason is recorded nowhere. Requirement 2 means the enquiry can be worked by whoever receives it, not only by the person who read the message. Requirement 3 means the business can tell an open lead from a closed one — which is the distinction requirement 9's fewest-open rule counts on — and can learn why work was lost instead of finding out from the client.

**Capabilities.** CAP-2 (lead capture), CAP-3 (stages and the lost reason), CAP-16 (Bangla and English), CAP-19 (history of key changes).

**Requirements.** BR-2 (brief 2), BR-3 (brief 3), MR-4, MR-6.

**Slice.** V1 — one lead created with its quantity, sizes, colours and deadline, moved through new → contacted → quotation → won, and a second moved to lost with a reason.

**Story range.** 005–009.

| # | Story | What it proves |
|---|---|---|
| 005 | A lead records the quantity, sizes, colours and deadline the client asked for | SRS-002, SRS-046 |
| 006 | A lead moves through new, contacted, quotation, won and lost | SRS-003, SRS-047 |
| 007 | A lead cannot be lost without a reason | SRS-004, SRS-069 |
| 008 | Every ownership change is kept in the lead's history | SRS-038, SRS-097 |
| 009 | A name written in Bangla saves, searches and prints unchanged | SRS-065 |

**Blocked on.** The shape of `sizes` and `colours` — `Blocked: SRS OQ-34`. Whether `deadline` is a date or a date-time, and the zone it is judged in — `Blocked: SRS OQ-36`. Which stages count as "open" — `Blocked: SRS OQ-37`. What a "next follow-up date" is and who sets it — `Blocked: SRS OQ-08`. Who may create a lead — `Blocked: SRS OQ-40`. Whether there is a bound on `quantity` — `Blocked: SRS OQ-39`. Whether `lead_owner_history` records the reason for a change — `Blocked: SRS OQ-38`. How far Bangla support reaches — `Blocked: SRS OQ-29`. The page size and default sort of the paged lists — `Blocked: SRS OQ-30`.

---

## 4. E03 — Shifts, roster, leave and attendance

**Goal.** The system knows the two shifts, knows who is rostered for which day and shift, knows who is on approved leave, and knows who is checked in right now — and the roster refuses the two entries that would make it lie.

**Why it matters.** This epic is the evidence layer. Requirement 9 can only send a lead to someone who is *at work* if the system can say who is at work, and today it cannot: attendance is a paper register and leave exists as a conversation. The brief's incident is exactly a failure of this layer — a 300-piece lead went to a salesperson who was on leave, and nothing in the business's records said so. The two roster refusals exist because a roster that can be made to say something impossible is not evidence: a person on approved leave cannot be working, and a person cannot be in two shifts at the same time.

**Capabilities.** CAP-6 (leave in working days), CAP-7 (check-in and check-out), CAP-8 (two shifts and the weekly roster), CAP-18 (working-day calendar and Dhaka-time judging).

**Requirements.** BR-6 (brief 6), BR-7 (brief 7), BR-8 (brief 8), MR-1, MR-2, MR-5.

**Slice.** V1 — the two shifts exist, one employee is rostered for a week, one leave request is approved, and one employee checks in and out.

**Story range.** 010–014.

| # | Story | What it proves |
|---|---|---|
| 010 | An employee requests leave and an approver approves it | SRS-008, SRS-048, SRS-049, SRS-042 |
| 011 | Leave is counted in working days, and only approved leave makes a person absent | SRS-009, SRS-061, SRS-066, SRS-067 |
| 012 | An employee checks in and checks out, and a checked-out person is away | SRS-010, SRS-011, SRS-024, SRS-050, SRS-051 |
| 013 | The roster refuses a person on approved leave | SRS-012, SRS-013, SRS-014, SRS-052, SRS-053 |
| 014 | The roster refuses a person placed in two shifts at the same time | SRS-015 |

**Blocked on.** Who approves leave, and whether a person may approve their own — `Blocked: BRD OQ-30`. Which leave states exist and who may set them — `Blocked: BRD OQ-31`. Whether approving leave reassigns that person's open leads — `Blocked: SRS OQ-31`. What "two shifts at the same time" means, since 10:00–16:00 and 16:00–22:00 do not overlap — `Blocked: SRS OQ-19`. With what status a roster refusal answers — `Blocked: BRD OQ-33`. The roster week boundary and the value format of `week=` — `Blocked: SRS OQ-09`, `Blocked: SRS OQ-16`. Whether `roster_entries` stores a calendar date or a weekday plus week — `Blocked: SRS OQ-34`. Whether an employee may check in outside their rostered shift — `Blocked: BRD OQ-32`, `Blocked: SRS OQ-32`. What a duplicate submission answers, 409 or 422 — `Blocked: SRS OQ-12`. Whether the shift times are local wall-clock or UTC instants — `Blocked: SRS OQ-05`.

---

## 5. E04 — Lead assignment — the project's key rule

**Goal.** A new lead reaches a salesperson who is genuinely at work and able to take it, and never sits uncontacted: eligible-only assignment with the seniority gate, fewest open leads, the longest-wait tie-break, a waiting lead when nobody is eligible, a per-minute job that moves a lead on after 2 working hours, and a lock that makes the whole decision safe under concurrency.

**Why it matters.** This is the epic the project was written for, and its justification is the brief's own sentence:

> Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and ordered elsewhere.

Three separate rules in this epic each stop a different way that sentence could repeat. **Requirement 9** stops the first half — the lead went to someone on leave — by making eligibility three conditions that must all hold: rostered for the current shift, checked in, and not on approved leave; and it stops a large order reaching a junior salesperson by gating leads of 100 pieces or more to a senior salesperson. **Requirement 10** stops the quiet failure — a lead parked on someone who is not there — by making the lead wait and telling the manager, then handing it out at the next check-in. **Requirement 11** stops the second half — the client waited six days — by putting a 2-working-hour clock on first contact and moving the lead on, counting only shift hours on working days so the deadline is fair to staff who were never at work.

**Capabilities.** CAP-9 (eligibility, seniority gate, selection), CAP-10 (the lock and one owner per open lead), CAP-11 (the waiting lead and the manager notice), CAP-12 (the 2-working-hour clock and the per-minute job), CAP-14 (in-app notices).

**Requirements.** BR-9 (brief 9), BR-10 (brief 10), BR-11 (brief 11), MR-1, MR-2, MR-5, MR-6, and the brief's tech-spec key checks and background job.

**Slice.** V2 — the brief's demo: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the one at work. Then a lead left uncontacted moves on after 2 working hours.

**Story range.** 015–021.

| # | Story | What it proves |
|---|---|---|
| 015 | A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave | SRS-016, SRS-024, SRS-066 |
| 016 | A lead of 100 pieces or more goes only to a senior salesperson | SRS-017 |
| 017 | The fewest open leads wins, and on a tie the longest wait since the last lead | SRS-018, SRS-019, SRS-020 |
| 018 | With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in | SRS-021, SRS-022, SRS-023, SRS-024 |
| 019 | Two leads arriving at the same moment never break the fewest-open rule | SRS-058, SRS-059, SRS-060 |
| 020 | The 2-working-hour clock counts only shift hours on working days | SRS-025, SRS-026, SRS-027, SRS-028, SRS-061, SRS-062 |
| 021 | The per-minute job moves a lead past its deadline and tells the manager | SRS-056, SRS-057, SRS-026 |

**Blocked on.** Which stages count as an "open" lead — `Blocked: SRS OQ-37`. The scope of the open-lead count — `Blocked: BRD OQ-16`. What "waited longest since their last lead" is measured from, and what it reads for a salesperson who has never held a lead — `Blocked: SRS OQ-41`. The in-app notice mechanism — `Blocked: SRS OQ-07`. The lock mechanism is **answered** — a `SERIALIZABLE` transaction, `docs/adr/0010-serializable-assignment-lock.md`, ruled 2026-12-22, closing SRS OQ-14 and GR-048. Whether the clock starts at creation or at assignment — `Blocked: SRS OQ-15`. What "next eligible" means when the next person is also unavailable — `Blocked: SRS OQ-21`. How many times a lead may move — `Blocked: BRD OQ-20`. Whether "the sales manager" is the `sales manager` role, and whether there is one — `Blocked: SRS OQ-17`. What happens when two check-ins race for one waiting lead — `Blocked: SRS OQ-22`. In what order several waiting leads are given out — `Blocked: BRD OQ-21`. What `POST /leads` answers when the lead must wait — `Blocked: SRS OQ-13`. The scheduling mechanism for the per-minute job — `Blocked: SRS OQ-27`. Whether stages past `contacted` are exempt from the job — `Blocked: SRS OQ-37`. Whether a waiting lead is "open" for the one-owner check — `Blocked: SRS OQ-37`.

---

## 6. E05 — Reporting, targets and money

**Goal.** Management can see who is winning, who is not, and how fast leads are answered; each salesperson can see their own won revenue against their monthly target at any time; and every amount shown is in taka with its sign.

**Why it matters.** The brief's incident had a second half that no rule in E04 addresses: nothing told anyone it was happening. The client waited six days while the business had no record that a lead was unowned and no number showing how long clients are left before anyone answers them. Requirement 4 supplies that number — won, open and lost per salesperson, with how fast each lead was first contacted. Requirement 12 moves the target out of the spreadsheet and onto the employee record, so a salesperson can see how far they are from it without asking anyone.

**Capabilities.** CAP-4 (per-salesperson report with first-contact speed), CAP-13 (monthly target and won revenue against it), CAP-17 (taka, shown with its sign).

**Requirements.** BR-4 (brief 4), BR-12 (brief 12), MR-3, MR-7.

**Slice.** V2 — one month of leads read as won, open and lost per salesperson with a first-contact speed, and one salesperson reading their own target against their own won revenue.

**Story range.** 022–024.

| # | Story | What it proves |
|---|---|---|
| 022 | The report gives won, open and lost leads per salesperson for a month | SRS-005, SRS-055 |
| 023 | The report gives how fast each lead was first contacted | SRS-006 |
| 024 | A salesperson sees their own won revenue against their monthly target, in taka with its sign | SRS-029, SRS-030, SRS-044, SRS-054, SRS-070 |

**Blocked on.** The unit and the start point of "how fast" — `Blocked: SRS OQ-33`. The month boundary and the value format of `month=` — `Blocked: SRS OQ-10`, `Blocked: SRS OQ-16`. Whether a lead is counted in the month it was created, assigned or closed — `Blocked: BRD OQ-13`. Which stages count as "open" in the report — `Blocked: SRS OQ-37`. The brief's "You decide" item is **answered** — a human ruled on 2026-12-22 that the target counts **won leads**; the choice and its reason are in `aidlc-docs/srs.md` §11, closing BRD OQ-36 and GR-072. Where a lead's money amount is recorded — `Blocked: SRS OQ-18`. How "a monthly target on their employee record" and the `targets` table reconcile — `Blocked: SRS OQ-20`. The numeric type and rounding rule for money — `Blocked: SRS OQ-24`. Which sign is shown — `Blocked: BRD OQ-38`. Each salesperson's target figure is data, not a rule — `Blocked: personas OQ-48`. Whether the owner sees every team — `Blocked: SRS OQ-26`.

---

## 7. Story index

24 stories. Every story names its BMad agent, its epic, its slice, its requirements and its blockers, and carries Given / When / Then acceptance criteria in `aidlc-docs/stories/`. **No story carries a status field** — status lives only on the memory-bank story in Act 2.

| # | Story | Epic | Slice | BR | MR | SRS clause | Blocked on |
|---|---|---|---|---|---|---|---|
| 001 | An owner keeps employee records with role, seniority and login | E01 | V1 | BR-5 | MR-3 | SRS-007, SRS-031…SRS-034, SRS-039 | SRS OQ-25, SRS OQ-28, personas OQ-50 |
| 002 | Every role signs in and every route is checked on the server | E01 | V1 | BR-5 | MR-3 | SRS-035, SRS-085, SRS-086, SRS-087 | SRS OQ-06, SRS OQ-25 |
| 003 | A salesperson reads a customer's history before calling | E01 | V1 | BR-1 | MR-3, MR-4 | SRS-001, SRS-036 | BRD OQ-37, SRS OQ-35 |
| 004 | A record that is not yours answers the same as one that does not exist | E01 | V1 | BR-1, BR-5 | MR-3 | SRS-063, SRS-064 | SRS OQ-23, SRS OQ-26, BRD OQ-27 |
| 005 | A lead records the quantity, sizes, colours and deadline the client asked for | E02 | V1 | BR-2 | MR-6 | SRS-002, SRS-046 | SRS OQ-34, SRS OQ-36, SRS OQ-39, SRS OQ-40, SRS OQ-08 |
| 006 | A lead moves through new, contacted, quotation, won and lost | E02 | V1 | BR-3 | — | SRS-003, SRS-047 | — |
| 007 | A lead cannot be lost without a reason | E02 | V1 | BR-3 | MR-6 | SRS-004, SRS-069 | — |
| 008 | Every ownership change is kept in the lead's history | E02 | V1 | BR-3 | — | SRS-038, SRS-097 | SRS OQ-38 |
| 009 | A name written in Bangla saves, searches and prints unchanged | E02 | V1 | BR-2, BR-3 | MR-4 | SRS-065 | SRS OQ-29, personas OQ-51 |
| 010 | An employee requests leave and an approver approves it | E03 | V1 | BR-6 | MR-5 | SRS-008, SRS-042, SRS-048, SRS-049 | BRD OQ-30, BRD OQ-31, SRS OQ-12 |
| 011 | Leave is counted in working days, and only approved leave makes a person absent | E03 | V1 | BR-6 | MR-1, MR-5 | SRS-009, SRS-061, SRS-066, SRS-067 | BRD OQ-31, SRS OQ-31 |
| 012 | An employee checks in and checks out, and a checked-out person is away | E03 | V1 | BR-7 | MR-5 | SRS-010, SRS-011, SRS-024, SRS-043, SRS-050, SRS-051 | BRD OQ-32, SRS OQ-32, SRS OQ-12 |
| 013 | The roster refuses a person on approved leave | E03 | V1 | BR-8 | MR-5 | SRS-012, SRS-013, SRS-014, SRS-040, SRS-041, SRS-052, SRS-053 | BRD OQ-33, SRS OQ-09, SRS OQ-16, SRS OQ-25 |
| 014 | The roster refuses a person placed in two shifts at the same time | E03 | V1 | BR-8 | — | SRS-015 | SRS OQ-19, BRD OQ-33 |
| 015 | A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave | E04 | V2 | BR-9 | MR-5 | SRS-016, SRS-024, SRS-066 | SRS OQ-09, SRS OQ-05, SRS OQ-32, SRS OQ-13 |
| 016 | A lead of 100 pieces or more goes only to a senior salesperson | E04 | V2 | BR-9 | — | SRS-017 | SRS OQ-28, SRS OQ-39 |
| 017 | The fewest open leads wins, and on a tie the longest wait since the last lead | E04 | V2 | BR-9 | MR-6 | SRS-018, SRS-019, SRS-020 | SRS OQ-37, BRD OQ-16, SRS OQ-41, SRS OQ-07 |
| 018 | With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in | E04 | V2 | BR-10 | MR-5 | SRS-021, SRS-022, SRS-023, SRS-024 | SRS OQ-17, SRS OQ-22, BRD OQ-21, SRS OQ-07, SRS OQ-13, SRS OQ-37 |
| 019 | Two leads arriving at the same moment never break the fewest-open rule | E04 | V2 | BR-9 | MR-6 | SRS-058, SRS-059, SRS-060 | — (the lock is ADR 0010) |
| 020 | The 2-working-hour clock counts only shift hours on working days | E04 | V2 | BR-11 | MR-1, MR-2 | SRS-025, SRS-026, SRS-027, SRS-028, SRS-061, SRS-062 | SRS OQ-15, SRS OQ-05, SRS OQ-09 |
| 021 | The per-minute job moves a lead past its deadline and tells the manager | E04 | V2 | BR-11 | MR-1, MR-2 | SRS-056, SRS-057, SRS-026 | SRS OQ-27, SRS OQ-15, SRS OQ-21, BRD OQ-20, SRS OQ-37 |
| 022 | The report gives won, open and lost leads per salesperson for a month | E05 | V2 | BR-4 | MR-3 | SRS-005, SRS-055 | SRS OQ-10, SRS OQ-16, BRD OQ-13, SRS OQ-37, SRS OQ-26 |
| 023 | The report gives how fast each lead was first contacted | E05 | V2 | BR-4 | — | SRS-006 | SRS OQ-33, SRS OQ-10 |
| 024 | A salesperson sees their own won revenue against their monthly target, in taka with its sign | E05 | V2 | BR-12 | MR-3, MR-7 | SRS-029, SRS-030, SRS-044, SRS-054, SRS-070 | SRS OQ-18, SRS OQ-20, SRS OQ-24, BRD OQ-38, personas OQ-48, SRS OQ-10 |

### Requirement coverage

Every brief requirement is covered by at least one story. No story exists without a requirement behind it.

| Brief req | BR | Epic | Stories |
|---|---|---|---|
| 1 | BR-1 | E01 | 003, 004 |
| 2 | BR-2 | E02 | 005, 009 |
| 3 | BR-3 | E02 | 006, 007, 008 |
| 4 | BR-4 | E05 | 022, 023 |
| 5 | BR-5 | E01 | 001, 002 |
| 6 | BR-6 | E03 | 010, 011 |
| 7 | BR-7 | E03 | 012 |
| 8 | BR-8 | E03 | 013, 014 |
| 9 | BR-9 | E04 | 015, 016, 017, 019 |
| 10 | BR-10 | E04 | 018 |
| 11 | BR-11 | E04 | 020, 021 |
| 12 | BR-12 | E05 | 024 |

### Module-wide rule coverage

| MR | Rule | Proven in stories |
|---|---|---|
| MR-1 | Working days only; Friday and Saturday are the weekend | 011, 020, 021 |
| MR-2 | Judge dates and deadlines in Dhaka time (UTC+6) | 020, 021 |
| MR-3 | Each user sees only their own records; a manager only their team's; anyone else's answer 404 | 004, 022, 024 |
| MR-4 | Names, letters and searches work in Bangla as well as English, from saving to printing | 003, 009 |
| MR-5 | Only approved leave counts | 010, 011, 013, 015 |
| MR-6 | Every open lead has one owner and a next follow-up date; a lost one has a reason | 005, 007, 017, 019 |
| MR-7 | Money is in taka (BDT) and shown with its sign | 024 |

---

## 8. What this document does not decide

- **No status code, no stack, no library, no version, no port, no timezone beyond the two the sources state.** Every value the sources do not supply appears in the "Blocked on" line of its epic and is marked `Blocked: OQ-nn` in the story that needs it. **Written 2026-12-22; the rulings of 2026-12-22 and 2026-12-23 have since answered those rows** — see `aidlc-docs/gap-register.md`. No agent lifts a marker.
- **No stage beyond the brief's five.** new, contacted, quotation, won, lost.
- **No OKR band.** Every target band is `[set at the A3 HITL — sponsor owns the band]`; see `aidlc-docs/prd.md` §8. Still open — GR-088.
- **No decision on the numeric type, the rounding rule or the sign form for money.** The brief's "You decide" item is answered — a human ruled on 2026-12-22 that the target counts **won leads**; `aidlc-docs/srs.md` §11 carries the choice and its reason, closing BRD OQ-36 and GR-072. `SRS OQ-24` (GR-057) and `BRD OQ-38` (GR-058) were ruled on 2026-12-23 and are no longer open.
- **No status field on any story.** Status lives only on the memory-bank story in Act 2.

## 9. Document conventions

- Every number in this document is quoted from `project-2-sutoli-tees.md` or `instructions.md`. No other number has been introduced.
- Every value the sources do not state is marked `Blocked: OQ-nn` and is not filled in. `BRD OQ-nn` is `aidlc-docs/brd.md` §7; `SRS OQ-nn` is `aidlc-docs/srs.md` §12; `personas OQ-nn` is `aidlc-docs/personas.md` §9.
- No template placeholder line is left anywhere in this file.
