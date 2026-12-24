# Product Requirements Document — Sutoli Tees

BMAD agent: PM

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Document status:** draft for human review. Human rulings were given on 2026-12-22 and 2026-12-23 and are held in `docs/adr/0008` … `docs/adr/0025`; the `Blocked:` markers below cite the register that records them. `aidlc-docs/a2-answers.md` does not exist and is not created here. The seven OKR target bands in §8 remain unset — GR-088 is open.
**Written from:** `project-2-sutoli-tees.md` (the brief), `instructions.md` (the module ruleset), `aidlc-docs/brd.md` (BR-1…BR-12, MR-1…MR-7), `aidlc-docs/srs.md` (SRS-001…SRS-109), `aidlc-docs/personas.md`, `docs/adr/0001…0009` and `aidlc-docs/inception/application-design/`.

---

## 1. What this product is

Sutoli Tees sells plain and printed T-shirts in its shop and online. Its biggest orders are from companies that want 100 to 500 tees in mixed sizes and colours. It has 5 sales staff (2 of them senior) and 6 print operators, who work two shifts: 10:00–16:00 and 16:00–22:00. Leads are shared in a group chat, attendance is a paper register, and targets are in a spreadsheet.

This product replaces those three disconnected records with one system that can answer one question correctly: **who is at work right now, and who should take this lead.** It is a web application with a REST back end, a database and a background worker; it is not a shop, a till, a payroll system or a printing system.

## 2. The problem this product exists to stop

> Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and ordered elsewhere.

— brief, opening paragraph

Every capability in §4 is either part of the machinery that would have prevented that, or part of the reporting that would have made it visible while it was happening. Nothing else is in scope.

## 3. How to read a capability

Each capability carries:

- **Serves** — the BR it delivers, and through it the brief requirement number.
- **What it does** — stated as behaviour, not as screens or technology.
- **Done when** — the observable outcome a reviewer can check.
- **Open** — the values no source supplies. Each is marked `Blocked: OQ-nn`. `BRD OQ-nn` means `aidlc-docs/brd.md` §7; `SRS OQ-nn` means `aidlc-docs/srs.md` §12; `personas OQ-nn` means `aidlc-docs/personas.md` §9.

No capability chooses a stack, a library, a status code, a stage name, a port or a timezone. Where one would be needed, the open question is named instead.

---

## 4. Capabilities

The brief groups its 12 requirements into three groups: CRM (1–4), HR (5–8), and HR and CRM together (9–12). The capabilities below follow that grouping exactly, one group per subsection, in brief order.

### 4.1 CRM — brief requirements 1–4

#### CAP-1 — Customer records and customer history

- **Serves:** BR-1 (brief requirement 1).
- **What it does:** keeps a record for each customer and shows that customer's history alongside the customer, so a salesperson answering a company that wants 100 to 500 tees in mixed sizes and colours can see what was quoted and done before.
- **Done when:** a customer exists as a record, and a person within scope of that customer can read the customer's history from it.
- **Open:** what "history" contains is not stated — `Blocked: BRD OQ-37`. Which fields beyond a name a customer record carries is not stated — `Blocked: BRD OQ-37`. Whether there is a separate customer screen, or customers appear only inside a lead, is not stated — `Blocked: BRD OQ-37`. No endpoint for customers appears in the brief's endpoint list — `Blocked: SRS OQ-35`. Whether a customer record holds Bangla and English names and how search matches across scripts — `Blocked: SRS OQ-29`.

#### CAP-2 — Lead capture with what the client asked for

- **Serves:** BR-2 (brief requirement 2); MR-6 (next follow-up date on every open lead).
- **What it does:** records a lead with its quantity, its sizes, its colours and its deadline, so the enquiry survives the move from a chat message to a person who has to work it.
- **Done when:** a lead exists carrying its quantity, its sizes, its colours and its deadline, and those values can be read and corrected by a person within scope.
- **Open:** the shape of `sizes` and `colours` is not stated — `Blocked: SRS OQ-34`. Whether `deadline` is a date or a date-time, and the zone it is judged in — `Blocked: SRS OQ-36`. What a "next follow-up date" is, who sets it and what happens when it passes — `Blocked: SRS OQ-08`. Whether there is a bound on `quantity` — `Blocked: SRS OQ-39`. Who may create a lead — `Blocked: SRS OQ-40`. What `POST /leads` answers when no salesperson is eligible — `Blocked: SRS OQ-13`.

#### CAP-3 — Lead stages and the lost reason

- **Serves:** BR-3 (brief requirement 3); MR-6 (a lost lead has a reason).
- **What it does:** moves a lead through the stages **new, contacted, quotation, won, lost** — exactly those five, no others — and refuses to move a lead to `lost` without a reason.
- **Done when:** a lead holds exactly one stage at a time from those five, a move to `lost` without a reason is refused, and the recorded reason is readable afterwards.
- **Open:** whether a stage may move backwards, and which moves are legal — `Blocked: BRD OQ-15` is about which stages are open; the legal transitions themselves are not stated anywhere and are not chosen here. Which of the five stages count as "open" — `Blocked: SRS OQ-37`. Whether a next follow-up date is required on every open lead and who sets it — `Blocked: SRS OQ-08`.

#### CAP-4 — Per-salesperson lead report with first-contact speed

- **Serves:** BR-4 (brief requirement 4); MR-3 (a manager sees only their team).
- **What it does:** reports, per salesperson, the count of won leads, open leads and lost leads, and how fast each lead was first contacted — the number that would have exposed the six-day wait while it was happening.
- **Done when:** a person entitled to the report can read won, open and lost counts per salesperson for a month, and can read a first-contact speed for each lead.
- **Open:** the unit and the start point of "how fast" — `Blocked: SRS OQ-33`. The month boundary and the value format of `month=` — `Blocked: SRS OQ-16`, `Blocked: SRS OQ-10`. Whether a lead is counted in the month it was created, assigned or closed — `Blocked: BRD OQ-13`. Which stages count as "open" in the report — `Blocked: SRS OQ-37`. Who may read the report beyond the owner and the sales manager, and whether the owner sees every team — `Blocked: SRS OQ-26`. What defines a manager's "team" — `Blocked: BRD OQ-27`.

### 4.2 HR — brief requirements 5–8

#### CAP-5 — Employees, roles, seniority and sign-in

- **Serves:** BR-5 (brief requirement 5); MR-3 (each user sees only their own records).
- **What it does:** keeps an employee record carrying the person's role, their seniority and their login, and lets every role sign in. The roles are **owner, sales manager, salesperson, operator**. This capability is the foundation for every later rule: role decides what a person may do at all, and seniority decides who may take a lead of 100 pieces or more.
- **Done when:** an employee record exists carrying role, seniority and login; every role can sign in; passwords are stored hashed; and every route is checked on the server.
- **Open:** the authentication mechanism, the login identifier and the hashing algorithm — `Blocked: SRS OQ-06`, `Blocked: personas OQ-50`. Which actions each of the four roles may take — `Blocked: SRS OQ-25`. Whether the `owner` role is inside or outside the per-user scope — `Blocked: SRS OQ-26`. What makes a salesperson senior, and whether seniority applies to operators — `Blocked: SRS OQ-28`, `Blocked: BRD OQ-29`. Which 2 of the 5 salespeople are senior is data, not a rule — `Blocked: personas OQ-47`. How many owners and sales managers exist — `Blocked: personas OQ-49`. No endpoint for employees appears in the brief's endpoint list — `Blocked: SRS OQ-35`.

#### CAP-6 — Leave requests, approval, counted in working days

- **Serves:** BR-6 (brief requirement 6); MR-1 (working days only, Friday and Saturday are the weekend); MR-5 (only approved leave counts).
- **What it does:** lets an employee request leave, lets leave be approved, and counts the leave in working days. Only approved leave makes a person absent; pending, refused and cancelled leave never does. This is the record that would have stopped the 300-piece lead going to a salesperson on leave.
- **Done when:** a leave request exists with a state; an approved request makes the person absent for the days it covers; a pending, refused or cancelled request does not; and the day count excludes Friday and Saturday.
- **Open:** who approves a leave request, and whether a person may approve their own — `Blocked: BRD OQ-30`. Which leave states exist beyond the four MR-5 names, who may set them and through which endpoint — `Blocked: BRD OQ-31`. Whether leave types and half days exist — `Blocked: BRD OQ-31`. Whether approving leave reassigns that person's open leads — `Blocked: SRS OQ-31`. Whether a refusal and a cancellation are 422 or 409 — `Blocked: SRS OQ-12`.

#### CAP-7 — Check-in and check-out

- **Serves:** BR-7 (brief requirement 7); MR-5; the "checked in" condition of BR-9.
- **What it does:** lets an employee check in and check out, turning the paper register into a live answer to "who is at work right now" — the question lead assignment asks. A salesperson who has checked out counts as away even if their shift has not ended.
- **Done when:** a check-in and a check-out are each recorded; a person who is checked out is treated as away for assignment even mid-shift; and a person can only check themselves in and out.
- **Open:** whether an employee may check in outside their rostered shift, whether a missed check-out closes automatically, and whether attendance may be corrected afterwards — `Blocked: BRD OQ-32`. Whether a check-in requires a roster entry for a running shift, and what happens at a shift boundary — `Blocked: SRS OQ-32`. What a second check-in answers, 409 or 422 — `Blocked: SRS OQ-12`. Whether a check-out at shift end is automatic or derived — see `aidlc-docs/inception/application-design/uml.md` §3, and the open item there is `Blocked: SRS OQ-32`.

#### CAP-8 — Two shifts and a weekly roster that refuses impossible entries

- **Serves:** BR-8 (brief requirement 8); MR-5 (only approved leave counts).
- **What it does:** holds the two shifts, **10:00–16:00** and **16:00–22:00**, and a weekly roster saying who works which day and which shift. The roster refuses a person who is on approved leave and refuses a person placed in two shifts at the same time. Both refusals are rejections, not warnings.
- **Done when:** the two shifts exist; a week's roster can be read and an entry added; an entry for a person on approved leave is refused; an entry placing a person in two shifts at the same time is refused; and neither refusal leaves a partial entry behind.
- **Open:** what "two shifts at the same time" means, given that 10:00–16:00 and 16:00–22:00 do not overlap — `Blocked: SRS OQ-19`. With what status a roster refusal answers — `Blocked: BRD OQ-33`. The roster week boundary and the value format of `week=` — `Blocked: SRS OQ-09`, `Blocked: SRS OQ-16`. Whether `roster_entries` stores a calendar date or a weekday plus week — `Blocked: SRS OQ-34`. Which of the two shifts each operator works, and on which days, is data — `Blocked: personas OQ-46`. Whether a salesperson or an operator may read the whole roster or only their own entries — `Blocked: SRS OQ-25`.

### 4.3 HR and CRM together — brief requirements 9–12

#### CAP-9 — Eligibility-based lead assignment with the seniority gate

- **Serves:** BR-9 (brief requirement 9); MR-5; MR-6.
- **What it does:** this is the project's key rule, and the one the lost 300-piece lead was written for. A new lead goes **only** to a salesperson who is rostered for the current shift, **and** checked in, **and** not on approved leave — all three together. A lead of **100 pieces or more** goes **only** to a senior salesperson. Among those eligible, the one with the **fewest open leads** gets it; on a tie, the one who has **waited longest since their last lead**. The salesperson who receives it gets an **in-app notice**.
- **Done when:** a lead of under 100 pieces reaches an eligible salesperson; a lead of 100 pieces or more reaches an eligible *senior* salesperson; an ineligible person never receives a lead; the fewest-open rule decides between eligible people; the longest-wait tie-break decides a tie; and the recipient gets an in-app notice.
- **Open:** which stages count as an "open" lead for the fewest-open comparison — `Blocked: SRS OQ-37`. The scope of the open-lead count (all time, the current month, or other) — `Blocked: BRD OQ-16`. What "waited longest since their last lead" is measured from, and what it reads for a salesperson who has never held a lead — `Blocked: SRS OQ-41`. The in-app notice mechanism — `Blocked: SRS OQ-07`. The lock mechanism is **answered** — a `SERIALIZABLE` transaction, `docs/adr/0010`. Whether the 100-piece threshold applies to the lead's quantity as a whole or to a per-size total — `Blocked: SRS OQ-39`.

#### CAP-10 — The assignment lock and one owner per open lead

- **Serves:** the brief's tech-spec key checks; BR-9 (the fewest-open rule the lock protects).
- **What it does:** assignment runs inside a lock, so two leads arriving at the same moment never break the fewest-open rule, and every open lead has exactly one owner. The lock covers the read of the counts and the write of the owner together, not each separately. The per-minute job of CAP-11 and the check-in of CAP-7 take the same lock.
- **Done when:** two leads submitted at the same moment do not both land on the same salesperson on the same counts; every open lead has exactly one owner; and every ownership change is recorded.
- **Open:** the concurrency-token shape and where the lock is taken are **answered** — the lock is a `SERIALIZABLE` transaction covering read eligibility, count open leads, rank, write the owner and write the history row, and nothing else; `docs/adr/0010-serializable-assignment-lock.md`, ruled by a human on 2026-12-22, closing SRS OQ-14 and GR-048. Whether a waiting lead is "open" for the one-owner check, and how it is represented before it has an owner — `Blocked: SRS OQ-37`. Whether `lead_owner_history` records the reason for each change, and whether the reason is required — `Blocked: SRS OQ-38`.

#### CAP-11 — The waiting lead, the manager notice and hand-out at the next check-in

- **Serves:** BR-10 (brief requirement 10); MR-5.
- **What it does:** if nobody eligible is checked in, the lead **waits** — it is never assigned to an ineligible person and never handed to a checked-out salesperson as a fallback. The **sales manager gets an in-app notice**, and the lead is **given out at the next check-in**. A salesperson who has checked out counts as away even if their shift has not ended.
- **Done when:** with nobody eligible checked in, the lead has no owner and the manager has a notice; when an eligible person checks in, the lead is given out; and a checked-out salesperson is never chosen.
- **Open:** whether "the sales manager" is the `sales manager` role, and whether there is exactly one such person — `Blocked: SRS OQ-17`. What happens when two check-ins race for one waiting lead — `Blocked: SRS OQ-22`. In what order several waiting leads are given out when several people check in — `Blocked: BRD OQ-21`. The notice mechanism — `Blocked: SRS OQ-07`. What `POST /leads` answers when the lead has to wait — `Blocked: SRS OQ-13`.

#### CAP-12 — The 2-working-hour deadline clock and the per-minute job

- **Serves:** BR-11 (brief requirement 11); MR-1 (working days only); MR-2 (judged in Dhaka time, UTC+6).
- **What it does:** a lead not moved to `contacted` within **2 working hours** goes to the **next eligible salesperson**, and **the manager is told**. The clock counts **only shift hours on working days**, judged in Dhaka time (UTC+6): a lead that arrives at **21:30 on a Thursday is due at 11:30 on Sunday**. A **background job running every minute** is what moves a lead past its deadline; a request handler does not clear a stale lead.
- **Done when:** a lead left uncontacted past its deadline is moved to another eligible salesperson by the job; the manager is told; the deadline is computed from shift hours on working days only; the brief's 21:30 Thursday → 11:30 Sunday example holds exactly; and the job is idempotent per run.
- **Open:** whether the clock starts at lead creation or at assignment — `Blocked: SRS OQ-15`. What "next eligible" means when the next person is also unavailable — `Blocked: SRS OQ-21`. How many times one lead may move before it stops — `Blocked: BRD OQ-20`. Whether stages past `contacted` are exempt from the job — `Blocked: SRS OQ-37`. The scheduling mechanism for the per-minute job — `Blocked: SRS OQ-27`. Whether the shift times are local wall-clock or UTC instants — `Blocked: SRS OQ-05`.

#### CAP-13 — Monthly target and won revenue against it

- **Serves:** BR-12 (brief requirement 12); MR-7 (money in taka, shown with its sign); MR-3.
- **What it does:** each salesperson has a **monthly target** on their employee record and can see their **won revenue against it at any time**, so the target moves out of the spreadsheet and sits where the salesperson works.
- **Done when:** a salesperson's monthly target is held on their record; the salesperson can read their own target and their own won revenue against it at any time; money is in taka (BDT) and shown with its sign; and no salesperson can read a colleague's target or revenue.
- **Open:** the brief's single "You decide" item — whether the target counts **won leads or confirmed orders** — is **not decided**; see §7 and `aidlc-docs/srs.md` §11, `Blocked: BRD OQ-36`. Where a lead's money amount is recorded, since brief requirement 2 lists quantity, sizes, colours and deadline and no amount — `Blocked: SRS OQ-18`. How "a monthly target on their employee record" and the tech-spec `targets` table reconcile — `Blocked: SRS OQ-20`. The month boundary — `Blocked: SRS OQ-10`. The numeric type and rounding rule for money — `Blocked: SRS OQ-24`. Which sign is shown — `Blocked: BRD OQ-38`. Each salesperson's target figure is data, not a rule — `Blocked: personas OQ-48`.

#### CAP-14 — In-app notices

- **Serves:** BR-9, BR-10, BR-11 (all three say "in-app notice"); the `notifications` table of the brief's tech specs.
- **What it does:** delivers the three notices the brief names — to the salesperson who receives a lead, to the sales manager when a lead waits, and to the sales manager when a lead moves on past its deadline — **in-app only**. No email, SMS or push channel is in scope, because none is named.
- **Done when:** each of the three notices reaches the right person inside the app, and no notice is sent to a person who should not receive it.
- **Open:** how a notice is stored, delivered and read, whether it is polled or pushed, whether it has a read state, and how long it is kept — `Blocked: SRS OQ-07`. No endpoint for notifications appears in the brief's endpoint list — `Blocked: SRS OQ-35`. Whether the salesperson who *lost* a lead past its deadline also gets a notice — `Blocked: BRD OQ-19`.

### 4.4 Module-wide capabilities

These carry the binding rules of `instructions.md` §"Every HR and CRM project" that no single requirement owns. Each is a capability because it must be built, tested and demonstrated, not because the brief lists it as a requirement.

#### CAP-15 — Record ownership scope and the 404 rule

- **Serves:** MR-3.
- **What it does:** each user sees only their own records, and a manager only their team's. A request for anyone else's record is answered **404** — the same answer as a record that does not exist, so a response never reveals that a record exists. This protects the very number CAP-9 compares: a salesperson who could read a colleague's lead list could see how many open leads each colleague holds.
- **Done when:** every list and every single-record read is scoped to the caller; a manager's scope is bounded by their team and is not global; and an out-of-scope record answers exactly as a nonexistent one does.
- **Open:** whether a record that exists but belongs to another user answers 404 or 403 — `Blocked: SRS OQ-23`. What defines a "team" — `Blocked: BRD OQ-27`. Whether the owner sees every record or only their own — `Blocked: SRS OQ-26`.

#### CAP-16 — Bangla and English, from saving to printing

- **Serves:** MR-4.
- **What it does:** names, letters and searches work in Bangla as well as English, from saving to printing, so staff and customers who work in Bangla are served.
- **Done when:** a name written in Bangla saves, is returned unchanged, is found by search, and prints correctly; the same holds for an English name; and no character is lost or mangled on the round trip.
- **Open:** how far Bangla support reaches — which fields accept Bangla, how search matches across scripts, whether screen labels and reports are bilingual, and what "printing" covers here — `Blocked: SRS OQ-29`. Which language each persona works in — `Blocked: personas OQ-51`.

#### CAP-17 — Taka, shown with its sign

- **Serves:** MR-7.
- **What it does:** money is in taka (BDT) and is shown with its sign. Every amount in the system is a taka amount; no other currency appears.
- **Done when:** every amount rendered in the app and in the report carries the taka sign, and no amount is rendered without it.
- **Open:** whether the sign is the letters BDT, a currency symbol, or both — `Blocked: BRD OQ-38`. The numeric type and the rounding rule — `Blocked: SRS OQ-24`. Where a lead's amount is recorded at all — `Blocked: SRS OQ-18`.

#### CAP-18 — Working-day calendar and Dhaka-time judging

- **Serves:** MR-1, MR-2.
- **What it does:** one calendar counts working days only, with **Friday and Saturday** as the weekend, and one zone judges dates and deadlines: **Dhaka time (UTC+6)**. Times are stored in UTC and shown in the company's time zone. CAP-6 (leave days) and CAP-12 (the deadline clock) both read this single calendar, so they cannot disagree.
- **Done when:** a leave day count excludes Friday and Saturday; a deadline is computed in Dhaka time; a timestamp is stored in UTC; and a stored time is rendered in the company's zone.
- **Open:** whether the company's display zone is Dhaka — `Blocked: SRS OQ-05`. Whether the shift times 10:00–16:00 and 16:00–22:00 are stored as local wall-clock times or as UTC instants — `Blocked: SRS OQ-05`. Whether any column is stored outside UTC — `Blocked: SRS OQ-05`. The roster week boundary and the report month boundary — `Blocked: SRS OQ-09`, `Blocked: SRS OQ-10`.

#### CAP-19 — History of key changes

- **Serves:** `instructions.md` §Build item 11; the `lead_owner_history` table of the brief's tech specs.
- **What it does:** key changes — who moved a lead, who overrode a warning — are kept in a history, so a reassignment is traceable. Logs never hold passwords, tokens or personal data.
- **Done when:** every ownership change writes a `lead_owner_history` row; the history can be read for a lead; and no log line contains a password, a token or personal data.
- **Open:** whether `lead_owner_history` records the reason for each change, and whether the reason is required — `Blocked: SRS OQ-38`. Which other changes are kept in history, and for how long — `Blocked: BRD OQ-40`.

---

## 5. Shared nouns

Defined once here, used unchanged by `aidlc-docs/epics.md`, the stories and `aidlc-docs/qa-checkpoints.md`. Every noun is a table the brief's tech-spec table names, or a row in one. **No column, key, index, type or constraint is defined here** — column design is `Blocked: SRS OQ-34`.

| Noun | Table | What it is | Where it comes from |
|---|---|---|---|
| **Lead** | `leads` | One enquiry from a customer, carrying its quantity, sizes, colours and deadline, and holding exactly one stage from new, contacted, quotation, won, lost. | brief req 2, req 3; SRS-002, SRS-003 |
| **Customer** | `customers` | The company or person a lead came from, kept as a record with its history. Not a user of the system. | brief req 1; SRS-001, SRS-036 |
| **Employee** | `employees` | A person who works at Sutoli Tees, carrying role, seniority and a login. Roles are owner, sales manager, salesperson, operator. | brief req 5, tech specs; SRS-007, SRS-039 |
| **Shift** | `shifts` | One of the two shifts, 10:00–16:00 and 16:00–22:00. | brief opening, req 8; SRS-012, SRS-040 |
| **RosterEntry** | `roster_entries` | A statement that one employee works one day in one shift. | brief req 8; SRS-013, SRS-041 |
| **LeaveRequest** | `leave_requests` | One request for leave, counted in working days, in a state from pending, approved, refused, cancelled. Only approved makes a person absent. | brief req 6; MR-5; SRS-008, SRS-042 |
| **Attendance** | `attendance` | One check-in and its check-out. A person who has checked out is away even if their shift has not ended. | brief req 7, req 10; SRS-010, SRS-011, SRS-043 |
| **Target** | `targets` | A salesperson's monthly target. Brief req 12 says it sits on the employee record; the tech-spec table names a `targets` table — how they reconcile is `Blocked: SRS OQ-20`. | brief req 12, tech specs; SRS-029, SRS-044 |
| **Notification** | `notifications` | One in-app notice to one person. The brief names three: to the salesperson who receives a lead, to the manager when a lead waits, to the manager when a lead moves on. | brief req 9, 10, 11, tech specs; SRS-020, SRS-022, SRS-045 |
| **LeadOwnerHistory** | `lead_owner_history` | One record of who owned a lead and when the ownership changed. | brief tech specs; `instructions.md` §Build item 11; SRS-038 |

## 6. The epic map

Five epics, defined in full in `aidlc-docs/epics.md`. The grouping follows the dependency order the rules force: the assignment rule of CAP-9 cannot be built before the roster, the leave and the attendance it reads, and the report cannot be read before leads have stages.

| Epic | Title | Capabilities | Brief requirements | Story range |
|---|---|---|---|---|
| **E01** | Access, employees and reference data | CAP-5, CAP-1, CAP-15 | 5, 1 | 001–004 |
| **E02** | Leads and their lifecycle | CAP-2, CAP-3, CAP-16, CAP-19 | 2, 3 | 005–009 |
| **E03** | Shifts, roster, leave and attendance | CAP-6, CAP-7, CAP-8, CAP-18 | 6, 7, 8 | 010–014 |
| **E04** | Lead assignment — the project's key rule | CAP-9, CAP-10, CAP-11, CAP-12, CAP-14 | 9, 10, 11 | 015–021 |
| **E05** | Reporting, targets and money | CAP-4, CAP-13, CAP-17 | 4, 12 | 022–024 |

**Total: 24 stories.** Every brief requirement 1–12 is covered by at least one story.

## 7. The brief's one "You decide" item

> Whether the target counts won leads or confirmed orders.

**Status: DECIDED on 2026-12-22, by a human ruling. This closes GR-072.**

**The choice: the target counts won leads, not confirmed orders** — the money amount of leads in the `won` stage, in taka
(BDT) per MR-7.

`instructions.md` §Plan before code item 6 requires the choice and its reason in the SRS. Both are written at
`aidlc-docs/srs.md` §11, and `aidlc-docs/brd.md` §6 records the same ruling. The reason, in short: brief requirement 12
says "won revenue" and is the only sentence describing what a target is compared against; the brief's tech-spec table
names no orders table and no order endpoint among its ten tables and ten endpoints; and §Not in this project excludes
point of sale, stock, online shop, accounting and commissions — the machinery a confirmed order implies.

**Still open after this ruling, as written on 2026-12-22:** which month a lead is counted in (GR-029 / GR-030), and what
a lead's money amount is (OQ-18). The choice settles *what* the target counts, not *when* or *how much*. Both were ruled
on 2026-12-23 — `docs/adr/0019-money-targets-and-reports.md` — so the two are no longer open.

## 8. Objectives and key results

**Every target band in this section is left unset. The brief supplies no project goal figure — no revenue figure, no lead count, no response time, no adoption number — so none is written here.** Each band is owned by the sponsor and is set at the A3 human-in-the-loop gate.

| Objective | Key result | Target band |
|---|---|---|
| No lead is ever owned by someone who is not at work | Share of new leads assigned to a salesperson who is rostered for the current shift, checked in and not on approved leave at the moment of assignment | `[set at the A3 HITL — sponsor owns the band]` |
| No lead sits uncontacted | Share of leads moved to `contacted` before their 2-working-hour deadline passes | `[set at the A3 HITL — sponsor owns the band]` |
| The client who waited six days is answered | Median and worst-case first-contact speed as reported by the per-salesperson report | `[set at the A3 HITL — sponsor owns the band]` |
| The largest orders reach a senior salesperson | Share of leads of 100 pieces or more assigned to a senior salesperson | `[set at the A3 HITL — sponsor owns the band]` |
| The manager knows when a lead is waiting | Share of waiting leads for which the sales manager received an in-app notice before the lead was given out | `[set at the A3 HITL — sponsor owns the band]` |
| Attendance leaves the paper register | Share of rostered days with a recorded check-in and check-out | `[set at the A3 HITL — sponsor owns the band]` |
| The target leaves the spreadsheet | Share of salespeople who read their own won revenue against their target in a given month | `[set at the A3 HITL — sponsor owns the band]` |

**The one exception.** Brief requirement 12's monthly target is a **feature**, not an OKR. Its figures are per-employee data held on the employee record, set by the business for each salesperson, and are not a project goal. The brief gives no amount at all — `Blocked: personas OQ-48`.

## 9. Non-goals

Verbatim from the brief, §"Not in this project":

> Hiring, performance reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions.

Nothing in this PRD asks for any of these, and no capability above may be read as opening one of them. The customer is not a user of this system: the brief names no customer-facing surface, no customer login and no customer portal, and "online shop" and "point of sale" are explicitly out of scope.

## 10. What is not decided, and what that blocks

### 10.1 The stack is chosen — ADR 0008, Decided 2026-12-22

`docs/adr/0008-stack-and-database.md` has status **Decided**. A human ruled on 2026-12-22: the back end is **.NET 10
minimal API with Entity Framework Core**, the database is **SQL Server 2022 in Docker**, the front end is **Angular**,
and QA automation is **Playwright**. Each is a permitted name in `instructions.md` §Hand in item 3.

That ruling closed `SRS OQ-01` (back end), `SRS OQ-02` (database) and `SRS OQ-03` (front end), and with them GR-001,
GR-002 and GR-003. What it unblocked is now written: the `parts` line of `SUBMISSION.md`; the OpenAPI file's generator
and path (`docs/api/openapi.yaml`, written from the running app by `make openapi`); the database and the reason for it,
which `instructions.md` §Build item 3 requires **in the SRS** and which now sits under SRS-078 in `aidlc-docs/srs.md`
§9; the migration tool and the seed loader; the `Dockerfile`, the compose file and the worker; the test runner and the
coverage command, and therefore the API 80% and web 65% coverage targets of §Test item 8; the UI test folder and its
`parts` entry; the linter and the complexity-15 and under-5%-duplication measurement; and the `.env.example` settings
list.

**Two values the ruling did not reach are still open.** The password hashing algorithm is ASP.NET Core Identity's, but
sign-in itself is set up and **not connected** — `docs/adr/0011-auth-deferred.md` — so `instructions.md` §Build item 7
is unsatisfied for now, by decision. The deployment target is still `Blocked: BRD OQ-7`. Whether a mobile surface is in
scope at all is still `Blocked: BRD OQ-4`.

**This PRD is unaffected.** Every capability above is written as behaviour, not as technology, so it survived the
choice. `aidlc-docs/inception/application-design/architecture.md` draws components by role, not by technology, for the
same reason.

### 10.2 The repository layout is chosen — ADR 0009, Decided 2026-12-22

`docs/adr/0009-repo-layout.md` has status **Decided**. A human ruled on 2026-12-22: **several apps, each in its own
folder** — `src/api` (dotnet), `src/web` (angular), `e2e` (playwright). That closed `SRS OQ-04` and GR-004.

What it fixed: `SUBMISSION.md` takes the `parts` key, not `stack`, because the two are mutually exclusive; the
`Dockerfile`, the compose file and the `.dockerignore` sit at the repository root and build every part; the test command
is `make install` and `make test` at the root, which is what §Test item 5 names; the UI test folder is `e2e/`, its own
part; the migrations, seed data and the per-minute worker live inside `src/api`; and the OpenAPI file is
`docs/api/openapi.yaml`, three folders deep, inside §Build item 1's four-folder limit.

**This PRD is unaffected.** The business documents in `aidlc-docs/` are read there by the checker regardless of the
layout.

### 10.3 The three source registers — answered 2026-12-22 and 2026-12-23

`aidlc-docs/brd.md` §7 holds OQ-1…OQ-44, `aidlc-docs/srs.md` §12 holds OQ-01…OQ-41, and `aidlc-docs/personas.md` §9 holds OQ-45…OQ-52. **Written 2026-12-22, when every answer cell was blank.** The rulings of 2026-12-22 and 2026-12-23 answered 43 of the 44 BRD rows, all 41 SRS rows (OQ-06 in part) and all 8 personas rows; each Answer cell names the ruling and its date, and `aidlc-docs/gap-register.md` is the authority behind them. BRD OQ-41 — the submission deadline and the results date, GR-080 — is the one row still open, and this PRD does not fill it. A `Blocked: OQ-nn` marker in a story or a QA checkpoint records what that criterion was waiting on when it was written; **no agent resolves a marker** — a human lifts it once the ruling is in the story.

## 11. Traceability

`instructions.md` §Plan before code item 3: every business need traces through to a test, and the SRS shows the chain **business need → feature → requirement → story → acceptance criterion → test**.

| Capability | BR | MR | SRS clauses | Epic | Stories |
|---|---|---|---|---|---|
| CAP-1 | BR-1 | MR-3, MR-4 | SRS-001, SRS-036 | E01 | 003, 004 |
| CAP-2 | BR-2 | MR-6 | SRS-002, SRS-046 | E02 | 005 |
| CAP-3 | BR-3 | MR-6 | SRS-003, SRS-004, SRS-047, SRS-069 | E02 | 006, 007 |
| CAP-4 | BR-4 | MR-3 | SRS-005, SRS-006, SRS-055 | E05 | 022, 023 |
| CAP-5 | BR-5 | MR-3 | SRS-007, SRS-031…SRS-035, SRS-039, SRS-085…SRS-087 | E01 | 001, 002 |
| CAP-6 | BR-6 | MR-1, MR-5 | SRS-008, SRS-009, SRS-042, SRS-048, SRS-049, SRS-066, SRS-067 | E03 | 010, 011 |
| CAP-7 | BR-7 | MR-5 | SRS-010, SRS-011, SRS-043, SRS-050, SRS-051, SRS-024 | E03 | 012 |
| CAP-8 | BR-8 | MR-5 | SRS-012, SRS-013, SRS-014, SRS-015, SRS-040, SRS-041, SRS-052, SRS-053 | E03 | 013, 014 |
| CAP-9 | BR-9 | MR-5, MR-6 | SRS-016, SRS-017, SRS-018, SRS-019, SRS-020 | E04 | 015, 016, 017 |
| CAP-10 | — (brief key checks) | MR-6 | SRS-058, SRS-059, SRS-060, SRS-038, SRS-097 | E04 | 019 |
| CAP-11 | BR-10 | MR-5 | SRS-021, SRS-022, SRS-023, SRS-024 | E04 | 018 |
| CAP-12 | BR-11 | MR-1, MR-2 | SRS-025, SRS-026, SRS-027, SRS-028, SRS-056, SRS-057 | E04 | 020, 021 |
| CAP-13 | BR-12 | MR-3, MR-7 | SRS-029, SRS-030, SRS-044, SRS-054 | E05 | 024 |
| CAP-14 | BR-9, BR-10, BR-11 | — | SRS-020, SRS-022, SRS-026, SRS-045 | E04 | 017, 018, 021 |
| CAP-15 | — | MR-3 | SRS-063, SRS-064, SRS-087 | E01 | 004 |
| CAP-16 | — | MR-4 | SRS-065 | E02 | 009 |
| CAP-17 | — | MR-7 | SRS-070 | E05 | 024 |
| CAP-18 | — | MR-1, MR-2 | SRS-061, SRS-062, SRS-094, SRS-095 | E03, E04 | 011, 020 |
| CAP-19 | — | — | SRS-038, SRS-096, SRS-097 | E02 | 008 |

## 12. Demo

Verbatim from the brief, §"Demo":

> Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the one at work. Then a lead left uncontacted moves on after 2 working hours.

This is the acceptance demonstration for CAP-9 and CAP-12 together, and the reason CAP-6, CAP-7 and CAP-8 exist: without approved leave, check-in and a roster, there is no way to know who is "the one at work".

## 13. Document conventions

- Every number in this document is quoted from `project-2-sutoli-tees.md` or `instructions.md`. No other number has been introduced.
- The stage names are exactly **new, contacted, quotation, won, lost**. No stage has been added.
- Every value the sources do not state is marked `Blocked: OQ-nn` and is not filled in.
- No template placeholder line is left anywhere in this file.
