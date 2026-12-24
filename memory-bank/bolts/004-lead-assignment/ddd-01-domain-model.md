---
id: ddd-01-domain-model
bolt: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T13:58:00Z'
---

# Domain model — bolt 004-lead-assignment

**Stage 1 of 5: model.** Documentation only. No source code was read, analysed or modified, and no
story file was edited. Every value below is transcribed from a cited source — never invented. The
`Blocked:` markers that stories 015–021 carried are now covered by rulings: the gap register records
85 of 90 rows answered, 3 partially answered and only **GR-080** (submission deadline) and **GR-088**
(OKR bands) open — neither touches this unit (`aidlc-docs/gap-register.md` lines 10–13, 284, 302).

**Sources:** `aidlc-docs/stories/` 015–021; `memory-bank/intents/001-sutoli-tees-crm-hr/units/004-lead-assignment/unit-brief.md`;
`memory-bank/bolts/004-lead-assignment/bolt.md`; `docs/adr/0001`, `0002`, `0003`, `0004`, `0005`, `0006`,
`0010`, `0011`, `0012`, `0013`, `0015`, `0016`, `0017`, `0018`, `0020`, `0021`, `0022`; bolt 003's
model (`memory-bank/bolts/003-shifts-roster-leave-attendance/ddd-01-domain-model.md`) and bolt 002's
model (`memory-bank/bolts/002-leads-and-lifecycle/ddd-01-domain-model.md`). **GR-054** (column design)
is **partially answered** — GUID keys (ADR 0015), UTC instants for shifts (ADR 0016 GR-027), the
notification row shape (ADR 0020 GR-053) and the ruling that `leads.sizes`/`colours` are free text
(GR-055) are cited below; the remaining column types, indexes and constraints belong to the design
stage.

## Purpose

The assignment decision as a model: who is eligible, what the seniority gate does, how the ranking
and the tie-break order two eligible people, what a waiting lead is, and what the 2-working-hour
clock measures — all inside one `SERIALIZABLE` transaction that three callers share.

**This bolt adds no table.** It reads `employees` (bolt 001), `shifts`, `roster_entries`,
`leave_requests`, `attendance` (bolt 003), reads and writes `leads` and appends
`lead_owner_history` (bolt 002), and writes `notifications` (ADR 0020 GR-053 fixes its row shape;
ADR 0015 records that `notifications` is owned by no unit and that hole is unchanged). There is no
eleventh table beyond `customer_notes`, which is bolt 001's (`aidlc-docs/inception/application-design/erd.md`;
ADR 0015).

## Bounded Contexts

Argued from `erd.md`'s tables; the ERD draws no contexts of its own.

| Context | Responsibility | In this bolt |
|---|---|---|
| **People** (bolt 001) | The `employees` rows, their `role` and `isSenior` flag | Read only — `employees` is not written here |
| **Access** (bolt 001; ADR 0003, 0012, 0013, 0018) | Scope filter and the role-to-action matrix | Read only — applied in the data-access layer, never in an endpoint |
| **Sales** (bolt 002) | The lead, its five stages, `lead_owner_history`; `Lead.AssignTo` appends the history row | Read and written — bolt 002 writes the row, bolt 004 decides who the owner is (bolt 002 model pass 3) |
| **Workforce** (bolt 003) | Shifts, roster, leave, attendance; the single "at work" rule | Read only — bolt 004 reads bolt 003's `AtWorkRule`, never re-derives it (bolt 003 model) |
| **Assignment** (this bolt) | Eligibility, seniority gate, fewest-open ranking, waiting lead, the 2-working-hour clock, the per-minute job, the notice | **Owned here** — **one implementation**, reached by three callers: `POST /leads`, the per-minute job, and the check-in that releases a waiting lead (ADR 0010; ADR 0004) |

The assignment decision belongs to exactly one context and exists once — there is no second copy of
the fewest-open rule to drift (`bolt.md` Notes; ADR 0010).

## Entities

This bolt owns none of the tables it reads; attributes below are only those the ERD, a ruling or a
story criterion names.

### Lead (`leads`) — aggregate root, read and written

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| owner | The employee the lead currently belongs to | **One owner per open lead, never two**; **a waiting lead has no owner** — the one exception — and `POST /leads` answers 201 (GR-049) | ADR 0004; AC15.7, AC17.5, AC19.2; ADR 0017 GR-049; AC18.1 |
| `stage` | One of the five: `new`, `contacted`, `quotation`, `won`, `lost` | **Open** while `new`, `contacted` or `quotation`; **closed** once `won` or `lost`; forward only, closed is terminal | AC15.1 etc.; ADR 0017 GR-035; ADR 0021 GR-087 |
| `quantity` | Pieces asked for | A whole number of 1 or more, no maximum; the seniority gate reads it **as a whole** | ADR 0017 GR-046, GR-047; SRS-017 |
| `created_at` | The lead's creation moment | The tie-break reads the `created_at` of the lead a salesperson most recently received | ADR 0017 GR-039 |
| `first_contacted_at` | Moment of first move to `contacted` | Set on the first move to `contacted`, never overwritten — the per-minute job's measure | bolt 002 model pass 2; ADR 0021 |
| `deadline` | The client's date | **Nothing fires when it passes** — no job, no notice, no report reads it | ADR 0018 GR-032 |
| `next_follow_up_date` | Optional calendar date, set by the salesperson | When it passes with the lead still open, a manager notice is written; checked once per lead-date pair | ADR 0020 GR-067 |

**`Lead.Create` and `Lead.AssignTo` (bolt 002 model pass 3):** `AssignTo(newOwner, now)` sets the
record owner and appends a history row; both are written by the same `SaveChanges`, so they sit inside
whatever transaction the caller opens — for assignment that is this bolt's `SERIALIZABLE`
transaction. **A waiting lead** has a null owner; bolt 002's "owner required at create" is changed
here as bolt 002's model pass 3 anticipated (GR-049). There is **no stored "next owner" column** —
the next owner is computed at the moment of the move (ADR 0017 GR-042; closes ERD open question 3).

### Ownership change (`lead_owner_history`) — append-only, written here

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| Lead, new owner | The lead and the employee it went to | Stores the new owner and the moment **only** — no reason column, no previous-owner column (the previous owner is the preceding row) | AC8.1; ADR 0020 GR-061 (closes ERD OQ 4/GR-061); bolt 002 model pass 3 |
| `changed_at` | The moment of the change | **Stored in UTC, shown in Dhaka time** | AC8.4; ADR 0002 |
| Sequence | Order key | `int` sequence primary key (the one exception to GUID keys) — makes "oldest first" true without a second column | ADR 0015 |
| Retention | — | **Kept forever** — no row is ever deleted or trimmed | ADR 0020 GR-062 |

**Exactly one row per ownership change, never two (AC19.6), written inside the same transaction as
the owner change (ADR 0010).**

### Employee (`employees`) — read only

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| `role` | One of `owner`, `sales manager`, `salesperson`, `operator` | The seniority gate reads `role = salesperson AND isSenior`; an operator is never a candidate | ADR 0013; ADR 0015 GR-023 |
| `isSenior` | Boolean seniority flag | **Meaningful only for salespeople**; an operator carries `false` | AC16.5; ADR 0015 GR-023 |
| `manager` | A manager's team column | Scope only (ADR 0012) — not read by eligibility | ADR 0012 |

### Shift (`shifts`) — read only

**Exactly two shifts: 10:00–16:00 and 16:00–22:00 Dhaka**, stored as UTC instants (04:00–10:00 and
10:00–16:00 UTC) (ADR 0016 GR-027; ADR 0006; bolt 003 model).

### RosterEntry (`roster_entries`), LeaveRequest (`leave_requests`), Attendance (`attendance`) — read only

Read through bolt 003's single **"at work"** rule (bolt 003 model; ADR 0005; ADR 0017):

1. **Rostered** for the current shift — a `roster_entries` row for the employee on today's Dhaka date
   (a calendar date, ADR 0020 GR-064) naming the shift whose UTC interval contains now;
2. **Checked in** — an attendance state of checked in, not checked out or `out`; **a checked-out
   salesperson counts as away even mid-shift** (AC15.5; MR-5; AC12.3);
3. **Not on approved leave** — no `leave_requests` row with `status = approved` covering today;
   **pending, refused and cancelled never disqualify** (AC15.6; SRS-066; ADR 0018 GR-018; MR-5).

### Notification (`notifications`) — written here

| Column | Rule | Source |
|---|---|---|
| `id` | GUID primary key | ADR 0020 GR-053; ADR 0015 |
| `employee_id` | Recipient — one row **per recipient** | ADR 0020 GR-053 |
| `lead_id` | Nullable GUID foreign key | ADR 0020 GR-053 |
| `kind` | Short discriminator defined in code | ADR 0020 GR-053 |
| `body` | Written by the server at the moment of the event | ADR 0020 GR-053 |
| `created_at` | UTC instant | ADR 0020 GR-053; ADR 0002 |
| `read_at` | Nullable; set when marked read; **no delete** | ADR 0020 GR-053 |

Notices are **pulled when the client loads** — no push channel, no polling interval (ADR 0020
GR-053). A manager notice with several managers writes **one row per manager** (ADR 0020 GR-053;
ADR 0018 GR-022).

## Value Objects

- **Eligible** — a salesperson for whom all three "at work" conditions hold (ADR 0005). Three
  conditions that must **all** hold; a checked-out person is not eligible and there is **no
  fallback** (ADR 0005). "Eligible" is not "available".
- **Seniority gate** — a lead of **100 pieces or more** goes **only** to a senior salesperson — a
  **filter, not a preference** (ADR 0005; AC16.1–AC16.4). A **99-piece lead may go to a junior**
  (AC16.3). If the only eligible salespeople are junior, the **lead waits** (AC16.4; AC18.1). Reads
  `role = salesperson AND isSenior` (ADR 0015 GR-023) and `leads.quantity` as a whole (ADR 0017
  GR-047).
- **Open lead** — a lead whose stage is `new`, `contacted` or `quotation` (ADR 0017 GR-035). One
  definition, read by the fewest-open count and the one-owner-per-open-lead check (ADR 0017).
- **Open-lead count** — **every** open lead a salesperson currently holds, **all-time, no window**
  (ADR 0017 GR-041). Not "this month", not "all leads ever received".
- **Wait since last lead** — measured from the **`created_at` of the lead that salesperson most
  recently received**, whether or not they still hold it; **a salesperson who has never held a lead
  is treated as having waited longer than anyone** (ADR 0017 GR-039; AC17.6).
- **The ranking** — **fewest open leads first, then the earliest `created_at` among their received
  leads, then never-held first** (ADR 0017 GR-039; ADR 0005; AC17.1, AC17.2).
- **Waiting lead** — a lead stored with **no owner** because nobody was eligible; `POST /leads`
  answers **201 Created** and the body says the lead is waiting; the manager notice is written (GR-049;
  ADR 0017 GR-043, GR-049; AC18.1, AC18.7). The one-owner-per-open-lead check treats a `new` lead
  with a null owner as waiting, not a violation (ADR 0017; ADR 0005).
- **2-working-hour deadline** — a lead not moved to `contacted` within **2 working hours** is due to
  move. **The clock counts only shift hours on working days**: the shifts 10:00–16:00 and 16:00–22:00
  count; **Friday and Saturday are the weekend and contribute no shift hours**; time outside the
  shifts does not count; judged in **`Asia/Dhaka`** (UTC+6) (ADR 0006; ADR 0001; ADR 0002; AC20.3–AC20.5).
  **Worked example: a lead arriving 21:30 Thursday is due 11:30 Sunday** (AC20.2; ADR 0006).
  The deadline is **computed**, not stored as a fixed offset (ADR 0006). **The clock starts at
  assignment and restarts from zero on every reassignment; a waiting lead consumes nobody's two
  hours** (ADR 0017 GR-036; AC20.7). The briefing threshold and the 100-piece threshold are
  unchanged by this.
- **Next eligible** — a reassignment re-runs the **same eligibility query and the same
  fewest-open/longest-wait ordering over every salesperson except the one who just lost the lead**;
  if nobody else is eligible, the lead **waits with no owner and the manager is told**, and it never
  returns to the person who just lost it (ADR 0017 GR-037; AC20.8). **A lead may move without
  limit** (ADR 0017 GR-038).
- **UtcInstant** — every timestamp is stored in UTC; every date decision is judged in `Asia/Dhaka`
  (ADR 0002, ADR 0016). **The clock is injected** — nothing in a rule calls `DateTime.UtcNow`
  (unit brief; ADR 0002, ADR 0006).

## Aggregates

### Lead (bolt 002's aggregate; this bolt writes through it)

- **Invariant L-A1:** a lead has **exactly one owner and never two** (AC15.7, AC17.5, AC19.2;
  ADR 0004) — except the waiting lead, stored with a **null owner**, which the check treats as
  waiting (ADR 0017 GR-049).
- **Invariant L-A2:** a lead is never given to an ineligible person, and **never** to a checked-out
  salesperson — a checked-out person counts as away even mid-shift (AC15.5, AC18.2; ADR 0005).
- **Invariant L-A3:** a lead of 100 pieces or more goes only to a senior salesperson; a 99-piece lead
  may go to a junior (AC16.1–AC16.4).
- **Invariant L-A4:** a salesperson who receives a lead has it counted in their open leads
  afterwards, so the next lead sees the updated figure (AC17.4, AC19.1).
- **Invariant L-A5:** every ownership change appends **exactly one** `lead_owner_history` row inside
  the same transaction as the owner change (AC19.6; ADR 0010).
- **Invariant L-A6:** an assignment is one unit of work — read eligibility, count open leads, rank,
  write owner, write history row — inside **one `SERIALIZABLE` transaction** and **nothing else**:
  no HTTP call, no notice write, no unrelated query; the notice is written **after** the commit
  (AC19.3; ADR 0010).
- **Invariant L-A7:** a deadlock victim (SQL Server error **1205**) is caught, **nothing is
  written**, and the answer is **409** — never a `500` (ADR 0010; `bolt.md` Notes).
- **Invariant L-A8:** the lead row is **written first** inside the transaction, then eligibility and
  selection run and set the owner; a failure anywhere rolls the whole transaction back (ADR 0017
  GR-043).
- **Invariant L-A9:** a lead moved to `contacted` before its deadline is left alone by the job; a
  lead already moved by an earlier run is not moved a second time — the job is **idempotent per
  run** (AC21.4, AC21.5; ADR 0006).
- **Invariant L-A10:** with several leads waiting, they are given out **longest-waiting first**, by
  the order they began waiting; **every waiting lead is retried on every check-in**, and a check-in
  releases as many leads as it has eligible salespeople for; two check-ins racing are serialised by
  the lock (AC18.4, AC18.6; ADR 0017 GR-050, GR-051).
- **Invariant L-A11:** a check-in by an ineligible person does not release a waiting lead (AC18.5).
- **Invariant L-A12:** approving leave **moves nothing** — the person keeps their open leads; the
  eligibility query simply stops picking them while the approved leave covers the current shift
  (ADR 0017 GR-040).
- **Invariant L-A13:** the three callers — `POST /leads`, the per-minute job, and the check-in that
  releases a waiting lead — take **the one path and the one lock** (ADR 0010; AC19.4, AC19.5; AC21.6).

## Domain Services

Proposed names; the sources fix the rules and the boundaries, not the class names. Bolt 003's model
names the seam `ILeadAssignmentService` (bolt 003 invariant A9).

- **EligibilityRule / AtWorkRule (read from bolt 003)** — the one place the three conditions of
  requirement 9 live: rostered for the current shift, checked in, not on approved leave. Bolt 004
  **reads** it; it must not be written twice (bolt 003 model; ADR 0005; `bolt.md` Notes). The
  eligibility query joins roster, attendance and approved leave, and the seniority gate filters on
  top (ADR 0005; ADR 0017).
- **SeniorityGate** — 100 pieces or more: eligible set narrowed to senior salespeople; a filter,
  not a preference (ADR 0005; ADR 0017 GR-047; ADR 0015 GR-023).
- **Ranking** — order eligible candidates by fewest open leads (all open, all-time), then earliest
  `created_at` of the most recently received lead, then never-held first (ADR 0017 GR-035, GR-039,
  GR-041).
- **LeadAssignmentService** — the one implementation: write the lead row, read eligibility, apply
  the gate, count, rank, write the owner and the history row, commit; answer **201** and write the
  manager notice when nobody is eligible (ADR 0017 GR-043, GR-049; ADR 0010). Catches error 1205 →
  **409** with nothing written (ADR 0010).
- **WaitingLeadRelease** — on `POST /attendance/check-in`, after the attendance row is written in
  the same `SERIALIZABLE` transaction, release waiting leads longest-waiting first through the same
  path and lock (ADR 0017 GR-050, GR-051; bolt 003 invariant A9; ADR 0005).
- **DeadlineClock** — walks forward through shift hours on working days, judged in Dhaka, to 2
  working hours from the assignment moment; restarts from zero on reassignment; computed, not a
  stored fixed offset (ADR 0006; ADR 0017 GR-036; ADR 0001; ADR 0002; ADR 0016 GR-027).
- **PerMinuteJob** — an in-process `BackgroundService` in the API process on a `PeriodicTimer` with
  a **one-minute period** (ADR 0022 GR-008, GR-009; ADR 0016 GR-033). Its duties, each **idempotent
  per run**: (1) move leads past their 2-working-hour deadline to the next eligible salesperson
  through the same lock, writing a history row and a manager notice (ADR 0006; ADR 0017 GR-037;
  AC21.1–AC21.7); (2) close attendance at shift end (`away → out`) (ADR 0016 GR-033); (3) notice a
  missed `next_follow_up_date` once per lead-date pair (ADR 0020 GR-067). **The job's scan is the
  brief's own test** — "not moved to `contacted` within 2 working hours" — so a lead already at
  `contacted` is out of scope; `quotation` cannot arise because GR-087 makes it reachable only
  through `contacted` (ADR 0017 GR-035; ADR 0021 GR-087; ADR 0006). It re-runs the whole eligibility
  query per due lead; no stored next owner exists (ADR 0017 GR-038, GR-042).
- **NoticeWriter** — writes `notifications` rows **after the commit, never inside the transaction**
  (ADR 0010; AC17.3, AC18.3). Recipients: the salesperson who receives a lead (requirement 9); the
  salesperson who lost a lead on reassignment (ADR 0017 GR-037); **every holder of the
  `sales manager` role** when a lead waits (requirement 10; ADR 0018 GR-022; AC18.3) and when a lead
  passes its deadline (requirement 11; AC20.6, AC21.3). One row per recipient (ADR 0020 GR-053).

## Domain Events

No domain event is named by `erd.md` or `architecture.md`. The sources name **in-app notices**, which
are written rows, not events:

| Notice | Trigger | Recipient | Source |
|---|---|---|---|
| Assignment notice | A salesperson receives a lead | That salesperson | Requirement 9; ADR 0005; AC17.3 |
| Reassignment notice | A lead moves to the next eligible salesperson; the previous owner is told | Previous owner (and the manager is told) | ADR 0017 GR-037; ADR 0020 Context; requirement 11 |
| Waiting notice | Nobody eligible — the lead waits | Every holder of the `sales manager` role | Requirement 10; ADR 0005; ADR 0018 GR-022; AC18.3 |
| Deadline notice | A lead passes its 2-working-hour deadline and moves | Every holder of the `sales manager` role | Requirement 11; ADR 0006; AC20.6, AC21.3 |
| Missed follow-up notice | A lead's `next_follow_up_date` passes while open | Every holder of the `sales manager` role | ADR 0020 GR-067 |

Notices are pulled on load; no push channel, no polling interval; `kind` is defined by code, `body`
written by the server (ADR 0020 GR-053).

## Repository Interfaces

Named by behaviour; scope is applied in the data-access layer, never in an endpoint (ADR 0003,
ADR 0012). All keys are GUIDs except `lead_owner_history` (ADR 0015). **One service reaches all
three callers** — `POST /leads` (bolt 002's path), `POST /attendance/check-in` (bolt 003's path) and
the per-minute job — so no second copy of the ranking can drift (ADR 0010; unit brief).

- **EligibilityReader** — the candidate set: salespeople at work now (bolt 003's rule) and, when
  `quantity >= 100`, `isSenior` only (ADR 0017 GR-035, GR-041, GR-047; ADR 0015 GR-023). Re-runs
  per lead at the moment of the move — no stored next owner (ADR 0017 GR-042).
- **OpenLeadCounter** — for each candidate, every lead they hold in `new`, `contacted` or
  `quotation`, all-time, no window (ADR 0017 GR-035, GR-041); reads `leads` by owner and stage
  (ADR 0017 Consequences).
- **LastReceivedLeadReader** — for each candidate, the `created_at` of the lead they most recently
  received, whether or not they still hold it; never-held ranks first (ADR 0017 GR-039).
- **LeadRepository (bolt 002)** — `Add` / `AssignTo(newOwner, now)` inside the caller's
  `SERIALIZABLE` transaction; assigning to the current owner is not a change (bolt 002 model pass 3;
  ADR 0010).
- **OwnershipHistoryWriter (bolt 002)** — appends exactly one row per ownership change; new owner and
  moment only; `changed_at` UTC; never deleted or trimmed; the last row names the current owner
  (AC19.6; ADR 0020 GR-061, GR-062; bolt 002 model pass 3).
- **WaitingLeadReader** — open leads with a null owner, in the order they began waiting —
  longest-waiting first; retried on every check-in (ADR 0017 GR-049, GR-050, GR-051; ADR 0005).
- **NotificationRepository** — `Add` one row per recipient after the commit; read on load; mark read
  sets `read_at`; no delete (ADR 0020 GR-053).
- **DeadlineCalculator** — 2 working hours of shift hours on working days, Dhaka-judged, from the
  assignment moment; restarts on reassignment (ADR 0006; ADR 0017 GR-036; ADR 0001, 0002, 0016).
- **JobScan** — due leads: open and not yet contacted; the assignment path and lock as above
  (AC21.2, AC21.4, AC21.5; ADR 0017 GR-035).

Role-to-action matrix governing the callers (ADR 0013): `POST /leads` — owner allow, sales manager
allow, salesperson allow, operator **deny** (→ 403, ADR 0018); `POST /attendance/check-in` — all
four allow; `POST /attendance/check-out` — all four allow. **Creating a lead does not make the
creator its owner** (ADR 0013). A record outside the caller's scope answers **404, never 403**
(ADR 0003, 0012, 0018 GR-015).

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Eligible** | A salesperson who is rostered for the current shift, checked in, and not on approved leave — all three (ADR 0005) | Not "available"; not merely rostered or merely checked in; a checked-out person is not eligible |
| **At work** | Bolt 003's single rule behind eligibility (bolt 003 model) | Not "absent" |
| **Seniority gate** | 100 pieces or more goes only to `role = salesperson AND isSenior` — a filter (ADR 0005; ADR 0015) | Not a preference; not a seniority level; not a per-size total (GR-047) |
| **Open lead** | A lead in `new`, `contacted` or `quotation` (ADR 0017 GR-035) | Not a lead "this month"; not closed (`won`, `lost`) |
| **Open-lead count** | Every open lead a salesperson holds, all-time, no window (ADR 0017 GR-041) | Not all leads ever received |
| **Waited longest since their last lead** | Earliest `created_at` of the lead most recently received; never-held ranks first (ADR 0017 GR-039) | Not the assignment moment; not the closing moment; not "never held is last" |
| **Waiting lead** | A lead stored with no owner because nobody was eligible; `POST /leads` answers 201; manager told; given out at the next eligible check-in (ADR 0017 GR-049; ADR 0005) | Not "unassigned" in general; not a checked-out fallback; not a 4xx |
| **Next eligible** | The same ordering minus the person who just lost the lead; nobody else → the lead waits (ADR 0017 GR-037) | Not round-robin; not returning to the previous owner |
| **2-working-hour clock** | 2 hours of shift hours (10:00–16:00, 16:00–22:00) on working days (Sunday–Thursday), judged in Dhaka, starting at assignment (ADR 0006; ADR 0017 GR-036; ADR 0001, 0002) | Not wall-clock; not the client's `leads.deadline` (GR-032) |
| **The per-minute job** | In-process `BackgroundService` on a one-minute `PeriodicTimer` (ADR 0022 GR-008, GR-009) | Not a second container; not a request handler |
| **Notice** | A `notifications` row per recipient, pulled on load (ADR 0020 GR-053) | Not push; not polled; not deleted |
| **Ownership change** | A lead going to a new owner; one `lead_owner_history` row, new owner and moment only (bolts 002; ADR 0020 GR-061) | Not a stage move; not an audit row with a reason |
| **The lock** | One `SERIALIZABLE` transaction covering the decision and nothing else (ADR 0010) | Not `sp_getapplock`, `rowversion`, or `SemaphoreSlim` (ADR 0010 options) |

## Invariants Carried Forward

1. A lead has exactly one owner and never two; a waiting lead has none and is the one exception
   (AC15.7, AC17.5, AC19.2; ADR 0017 GR-049).
2. Eligibility is three conditions that must all hold; no fallback to a checked-out person
   (ADR 0005; MR-5).
3. Only approved leave disqualifies (AC15.6; ADR 0018 GR-018).
4. 100+ pieces only to a senior salesperson; 99 may go to a junior; otherwise the lead waits
   (AC16.1–AC16.4; ADR 0005; ADR 0015).
5. Fewest open leads, then longest wait since the last lead; open is `new`/`contacted`/`quotation`,
   all-time; never-held ranks first (ADR 0017 GR-035, GR-039, GR-041).
6. One `SERIALIZABLE` transaction holds the decision and nothing else; the notice is written after
   the commit (ADR 0010).
7. A deadlock victim (1205) answers 409, nothing written (ADR 0010).
8. The lead row is written first, then selection sets the owner (ADR 0017 GR-043).
9. Three callers, one path, one lock (ADR 0010; AC19.4, AC19.5, AC21.6).
10. The 2-working-hour clock counts shift hours on working days only, judged in Dhaka; 21:30
    Thursday → 11:30 Sunday; starts at assignment, restarts on reassignment; a waiting lead consumes
    nobody's two hours (ADR 0006; ADR 0017 GR-036; ADR 0001, 0002; AC20.2–AC20.7).
11. A lead may move without limit; no stored next owner (ADR 0017 GR-038, GR-042).
12. The per-minute job is idempotent per run and leaves a lead already contacted alone (AC21.4,
    AC21.5; ADR 0006).
13. Every ownership change writes exactly one history row inside the transaction; stored forever;
    new owner and moment only (AC19.6; ADR 0020 GR-061, GR-062).
14. Approving leave moves nothing (ADR 0017 GR-040).
15. `POST /leads` answers 201 when the lead waits (ADR 0017 GR-049; AC18.7).
16. Notices: one row per recipient; pulled on load; "the sales manager" is every holder of the role
    (ADR 0020 GR-053; ADR 0018 GR-022).
17. Timestamps stored UTC, dates judged in Dhaka; the clock is injected (ADR 0002, 0016).
18. The client's `leads.deadline` triggers nothing (ADR 0018 GR-032).
19. The per-minute job also closes attendance at shift end and checks a missed follow-up date
    (ADR 0016 GR-033; ADR 0020 GR-067).

## Story Coverage (model stage)

Every `Blocked:` marker on stories 015–021 is now **covered by a ruling**:

| Criterion | Marker in story | Covered by |
|---|---|---|
| AC15.1, AC15.2 roster week boundary | `Blocked: SRS OQ-09` | GR-028 — ADR 0016 (ISO week, Monday–Sunday, Dhaka) |
| AC15.1 shift times wall-clock or UTC | `Blocked: SRS OQ-05` | GR-027 — ADR 0016 (UTC instants; 04:00–10:00 and 10:00–16:00 UTC) |
| AC15.3 check-in needs a running shift's roster entry | `Blocked: SRS OQ-32` | GR-034 — ADR 0018 (`not_rostered_now`, 422) |
| AC16.5 what makes a salesperson senior | `Blocked: SRS OQ-28` | GR-023 — ADR 0015 (`role = salesperson AND isSenior`) |
| AC17.3, AC18.3, AC20.6, AC21.3 notice mechanism | `Blocked: SRS OQ-07` | GR-053 — ADR 0020 (one row per recipient, pulled on load) |
| AC17.6 tie-break for never-held / measured from | `Blocked: SRS OQ-41` | GR-039 — ADR 0017 (most recent received lead's `created_at`; never-held first) |
| AC17.7 which stages count as open | `Blocked: SRS OQ-37` | GR-035 — ADR 0017 (`new`, `contacted`, `quotation`) |
| AC17.7 count window | `Blocked: BRD OQ-16` | GR-041 — ADR 0017 (all-time, no window) |
| AC18.3, AC20.6 who "the sales manager" is | `Blocked: SRS OQ-17` | GR-022 — ADR 0018 (every holder of the role) |
| AC18.6 release order | `Blocked: BRD OQ-21` | GR-051 — ADR 0017 (longest-waiting first, retried every check-in) |
| AC18.7 status when nobody is eligible | `Blocked: SRS OQ-13` | GR-049 — ADR 0017 (201; lead stored with no owner) |
| AC20.7 where the clock starts | `Blocked: SRS OQ-15` | GR-036 — ADR 0017 (at assignment; restarts on reassignment) |
| AC20.8 what "next eligible" means | `Blocked: SRS OQ-21` | GR-037 — ADR 0017 (same ordering minus the previous owner) |
| AC20.8 how many times a lead may move | `Blocked: BRD OQ-20` | GR-038 — ADR 0017 (no limit) |
| AC21.8 scheduling mechanism | `Blocked: SRS OQ-27` | GR-009, GR-008 — ADR 0022 (`BackgroundService` in-process, `PeriodicTimer` one-minute) |

**Still open against the gap register (neither touches this unit):** GR-080 (submission deadline and
results date) and GR-088 (OKR target bands) (`aidlc-docs/gap-register.md` lines 12, 284, 302).

## Waiting on a ruling / left to a later stage

1. **Shift-boundary instant** — at exactly 16:00 Dhaka (10:00 UTC), when one shift ends and the next
   begins, which shift is "current" for the eligibility query is not stated (ADR 0017 "Left open").
   Recorded, not chosen here.
2. **GR-054 remainder** — the column types, indexes, nullability and constraints of the tables this
   bolt reads and writes beyond what ADR 0015 and ADR 0020 fix are the design stage's, not this
   stage's (ADR 0015 "Left open"). ADR 0017 Consequences notes a new index on `(owner_id, stage)`
   and one on `(owner_id, created_at)` are needed; bolt 002's `ix_leads_owner_id_deadline` serves
   neither.
3. **GR-053 wording** — the record fixes the row shape and the delivery model; the text of each
   notice body is the implementer's (ADR 0020 "Left open").
4. **GR-029 remainder** — which lead date falls in which report month is not this bolt's; the
   client's `deadline` triggers nothing (ADR 0018 GR-032).

No other gap row touches this unit. The model stage stops here at the human checkpoint.
