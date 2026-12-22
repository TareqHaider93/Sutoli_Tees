---
intent: 001-sutoli-tees-crm-hr
phase: inception
status: units-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Sutoli Tees CRM and HR — Unit Decomposition

## Units Overview

This intent decomposes into 6 units of work. The unit is the unit of work, not a layer of the
system: each one is a vertical slice, complete from the database up to the HTTP response and back
down through a test. One unit is in flight at a time, and a unit is finished before the next one
starts.

The order is the **dependency order the brief itself implies**, because requirement 9 reads three
things at once. E04 cannot start before E02 **and** E03: is this person rostered for the current
shift (E03), are they checked in (E03), are they on approved leave (E03) — and how many open leads
do they hold (E02). E05 reads what E02 and E04 produced, so it comes last.

```
001-access-and-reference (E01) ──┐
003-shifts-roster-leave-attendance (E03) ┴─► 002-leads-and-lifecycle (E02)
                                                 └─► 004-lead-assignment (E04) ─► 005-reports-and-targets (E05)
006-web-and-e2e — requires 001–005
```

---

### Unit 1: 001-access-and-reference

**Description**: Employees with their role, seniority and login; customers and their history; and
the rule that each user sees only their own records while a manager sees only their team's, with
anyone else's record answering 404. This unit establishes the scope boundary and the error
contract every later unit builds on.

**Stories**:

- 001-employee-records-with-role-seniority-and-login
- 002-every-role-signs-in-and-every-route-is-checked
- 003-a-salesperson-reads-a-customers-history
- 004-a-record-that-is-not-yours-answers-404

**Deliverables**:

- The `Employee` and `Customer` entities, with Bangla and English names
- The per-user and per-manager-team scope applied in the data-access layer
- The typed error contract, used by every later unit
- The migration and the seed: the four roles, 5 sales people (2 senior), 6 operators

**Owner**: Kashfia. **Bolt**: 001-access-and-reference.

---

### Unit 2: 002-leads-and-lifecycle

**Description**: The enquiry itself — quantity, sizes, colours and deadline — the five stages, the
reason a lost lead requires, and the ownership history every change writes. This is the object
every other unit operates on.

**Stories**:

- 005-a-lead-records-quantity-sizes-colours-and-deadline
- 006-a-lead-moves-through-the-five-stages
- 007-a-lead-cannot-be-lost-without-a-reason
- 008-every-ownership-change-is-kept-in-history
- 009-a-bangla-name-saves-searches-and-prints

**Deliverables**:

- The `Lead` and `LeadOwnerHistory` entities
- `POST /leads` and `PATCH /leads/{id}/stage`
- The stage vocabulary and the lost-reason requirement
- Bangla round-trip from saving through searching to printing

**Owner**: Kashfia. **Bolt**: 002-leads-and-lifecycle. **Requires**: 001.

---

### Unit 3: 003-shifts-roster-leave-attendance

**Description**: The evidence layer. The two shifts, the weekly roster and its two refusals, leave
requests counted in working days, and check-in and check-out. E04 cannot decide who is at work
without this unit.

**Stories**:

- 010-an-employee-requests-leave-and-it-is-approved
- 011-leave-is-counted-in-working-days
- 012-check-in-and-check-out-and-away-after-check-out
- 013-the-roster-refuses-a-person-on-approved-leave
- 014-the-roster-refuses-two-shifts-at-the-same-time

**Deliverables**:

- The `Shift`, `RosterEntry`, `LeaveRequest` and `Attendance` entities
- The working-day calendar — Friday and Saturday are the weekend
- `POST /leave-requests`, `POST /leave-requests/{id}/approve`, `POST /attendance/check-in`,
  `POST /attendance/check-out`, `GET /roster?week=`, `POST /roster-entries`
- The two roster refusals, as rejections and not warnings
- The seed: the two shifts, a roster week, a senior salesperson on approved leave

**Owner**: Rakibul. **Bolt**: 003-shifts-roster-leave-attendance. **Requires**: 001.

---

### Unit 4: 004-lead-assignment

**Description**: The project's key rule. Eligibility is three conditions at once; a lead of 100
pieces or more goes only to a senior salesperson; fewest open leads wins and the longest wait
breaks the tie; with nobody eligible the lead waits and the manager is told; a `SERIALIZABLE`
transaction makes the whole decision safe under concurrency; and a per-minute job moves a lead
past its 2-working-hour deadline.

**Stories**:

- 015-a-new-lead-goes-only-to-an-eligible-salesperson
- 016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson
- 017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie
- 018-the-lead-waits-the-manager-is-told-and-it-is-given-out
- 019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule
- 020-the-two-working-hour-clock-counts-shift-hours-on-working-days
- 021-the-per-minute-job-moves-a-lead-past-its-deadline

**Deliverables**:

- The assignment service, taking the lock on all three paths — `POST /leads`, the per-minute
  job, and the check-in that releases a waiting lead
- The eligibility query reading Workforce and the open-lead counts reading Leads
- The 2-working-hour clock, counting shift hours on working days, judged in Dhaka
- The `BackgroundService` on a `PeriodicTimer` — **trigger PENDING, GR-009**
- A SQL Server test fixture for the concurrency proof, and a test that fails if the isolation
  level is dropped

**Owner**: Tareq. **Bolt**: 004-lead-assignment. **Requires**: 002 **and** 003. **Critical path.**

**Blocked on**: GR-027, GR-036, GR-037, GR-038, GR-049, GR-053. **Not a developer's call.**

---

### Unit 5: 005-reports-and-targets

**Description**: What management and each salesperson can see. Won, open and lost per salesperson
with how fast each lead was first contacted; each salesperson's own won revenue against their own
monthly target, in taka with its sign.

**Stories**:

- 022-the-report-gives-won-open-and-lost-per-salesperson
- 023-the-report-gives-how-fast-each-lead-was-first-contacted
- 024-won-revenue-against-the-monthly-target-in-taka

**Deliverables**:

- `GET /reports/leads?month=` and `GET /targets/me`
- The `Target` entity and the month boundary
- Money rendered in taka with its sign, everywhere an amount appears
- The seed's month of leads in each stage

**Owner**: Rakibul. **Bolt**: 005-reports-and-targets. **Requires**: 004.

---

### Unit 6: 006-web-and-e2e

**Description**: The six authenticated surfaces and the browser tests that prove them. Each
surface names four states — empty, loading, error, permission-denied — and permission-denied is
not optional: the screen must show the same not-found state as a record that does not exist.

**Stories**: none of its own — it delivers the surfaces the five units' endpoints serve.

**Deliverables**:

- Lead list (req 4) — paged, sortable, filterable
- Lead detail (req 3) — stage, owner, history
- Quotation and lead editor (req 2) — quantity, sizes, colours, deadline
- Roster view (req 8) — the week, with both refusals surfaced as errors
- Check-in and check-out (req 7) — including the 409 when already checked in
- Target view (req 12) — own target against own won revenue, in taka with its sign
- The Playwright suite, in its own folder, whose config starts the app it tests

**Owner**: Minhaz. **Bolt**: 006-web-and-e2e. **Requires**: 001–005, but **does not wait for all
of them** — the roster view needs only E03's read endpoints and the target view needs only
`GET /targets/me`.

---

## Unit dependency graph

| Unit | Requires | Required by | Owner |
|---|---|---|---|
| 001-access-and-reference | — | 002, 003, 004, 005, 006 | Kashfia |
| 002-leads-and-lifecycle | 001 | 004, 005, 006 | Kashfia |
| 003-shifts-roster-leave-attendance | 001 | 004, 006 | Rakibul |
| 004-lead-assignment | 002, 003 | 005, 006 | Tareq |
| 005-reports-and-targets | 004 | 006 | Rakibul |
| 006-web-and-e2e | 001–005 | — | Minhaz |

## The MVP cut line

If the deadline lands before everything is done, cut in this order — and say out loud what was
dropped.

| Keep | Cut first |
|---|---|
| 001, 002, 003, **004** | 005 — but **story 024 is the target screen** the brief's req 12 asks for, so it is not free to drop |
| The per-minute job (021) — without it requirement 11 never fires and the demo's second half does not replay | surface polish, not the surface |

**The brief's demo is the acceptance test, and it needs unit 004 in full.** It exercises stories
010, 012, 013, 015, 016, 018 and 021 together. If 004 is cut, the demo does not replay.
