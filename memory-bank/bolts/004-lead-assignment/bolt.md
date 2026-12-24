---
id: 004-lead-assignment
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
type: ddd-construction-bolt
status: in-progress
stories:
  - 015-a-new-lead-goes-only-to-an-eligible-salesperson
  - 016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson
  - 017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie
  - 018-the-lead-waits-the-manager-is-told-and-it-is-given-out
  - 019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule
  - 020-the-two-working-hour-clock-counts-shift-hours-on-working-days
  - 021-the-per-minute-job-moves-a-lead-past-its-deadline
created: '2026-12-22T00:00:00Z'
started: '2026-12-23T13:58:00Z'
completed: null
current_stage: model
stages_completed:
  - name: model
    completed: '2026-12-23T13:58:00Z'
    artifact: ddd-01-domain-model.md
  - name: design
    completed: '2026-12-23T14:05:00Z'
    artifact: ddd-02-technical-design.md
  - name: adr
    completed: '2026-12-23T14:05:00Z'
    artifact: none
  - name: implement
    completed: '2026-12-24T00:03:00Z'
    artifact: src/api/SutoliTees/
  - name: test
    completed: '2026-12-24T00:03:00Z'
    artifact: ddd-03-test-report.md
requires_bolts:
  - 002-leads-and-lifecycle
  - 003-shifts-roster-leave-attendance
enables_bolts:
  - 005-reports-and-targets
  - 006-web-and-e2e
requires_units:
  - 002-leads-and-lifecycle
  - 003-shifts-roster-leave-attendance
blocks: true
complexity:
  avg_complexity: 5
  avg_uncertainty: 5
  max_dependencies: 4
  testing_scope: 5
---

# Bolt: 004-lead-assignment

## Overview

The rule the whole project exists for, and the one place where being wrong is silent: a 300-piece
lead goes to someone on leave and nobody finds out for six days. This bolt decides who gets a lead —
eligibility, the seniority gate at 100 pieces, fewest open leads with the longest wait as tie-break
— and it holds the waiting lead, the 2-working-hour clock, and the per-minute job that moves a lead
past its deadline.

Three callers take one path and one lock: `POST /leads`, the per-minute job, and the check-in that
releases a waiting lead.

## Objective

Deliver the assignment decision inside a `SERIALIZABLE` transaction (ADR 0010), so that two leads
arriving at the same moment never break the fewest-open rule and every open lead has exactly one
owner; deliver the seniority gate, the ranking and the tie-break; deliver the waiting lead and its
release at the next eligible check-in; and deliver the 2-working-hour clock and the per-minute job
that moves a stale lead to the next eligible salesperson and tells the manager.

## Stories Included

- **015-a-new-lead-goes-only-to-an-eligible-salesperson**: A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave (Must)
- **016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson**: A lead of 100 pieces or more goes only to a senior salesperson (Must)
- **017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie**: The fewest open leads wins, and on a tie the longest wait since the last lead (Must)
- **018-the-lead-waits-the-manager-is-told-and-it-is-given-out**: With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in (Must)
- **019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule**: Two leads arriving at the same moment never break the fewest-open rule (Must)
- **020-the-two-working-hour-clock-counts-shift-hours-on-working-days**: The 2-working-hour clock counts only shift hours on working days (Must)
- **021-the-per-minute-job-moves-a-lead-past-its-deadline**: The per-minute job moves a lead past its deadline and tells the manager (Must)

## Bolt Type

**Type**: DDD Construction Bolt
**Definition**: `.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`

## Stages

- [x] **1. model**: Complete (pass 1) → ddd-01-domain-model.md
- [x] **2. design**: Complete (pass 1) → ddd-02-technical-design.md
- [x] **3. adr**: Skipped (pass 1) - no ADR-worthy decision; the rulings are in ADRs 0010 and 0015–0022 → adr-{n}-{slug}.md — optional, zero or more
- [x] **4. implement**: Complete (pass 1) → src/api/
- [x] **5. test**: Complete (pass 1) → ddd-03-test-report.md — **tests written, not run by the agent**; 42 of 48 criteria have a named test

## Dependencies

### Requires

- **002-leads-and-lifecycle** — the `leads` row being routed, its `stage` and `quantity`, and the
  `lead_owner_history` row every ownership change appends. This bolt owns the transaction around
  that write; bolt 002 owns the table
- **003-shifts-roster-leave-attendance** — **this bolt cannot start until bolt 003 lands.**
  Eligibility is three conditions at once and all three are read from there: rostered for the
  current shift, checked in, and not on approved leave

### Enables

- **005-reports-and-targets** — reads the owners, the reassignments and the first-contact speed this
  bolt produces; an owner that was never written makes the report wrong
- **006-web-and-e2e** — the lead surfaces that show an owner, a waiting lead and an ownership history

## Success Criteria

- [ ] All seven stories implemented
- [ ] All acceptance criteria met, with one test each named after the criterion it proves
- [ ] All tests passing
- [ ] Code reviewed
- [ ] The OpenAPI document regenerated and committed
- [ ] The migration and the seed committed

## Notes

- **The lock is a `SERIALIZABLE` transaction and its tests must run against SQL Server** — ADR 0010.
  SQLite serialises writes at the file level, so a concurrency test on SQLite passes with no lock at
  all. `SqlServerApiFactory` is skipped unless `ConnectionStrings__Sutoli` is set; `SqliteApiFactory`
  serves the fast CRUD majority. **The lock test must also fail when the isolation level is dropped
  to the default** — a test that passes under both readings proves nothing.
- **One implementation of the fewest-open rule, not three.** `POST /leads`, the per-minute job and
  the check-in that releases a waiting lead all take the same path and the same lock. A second
  implementation drifts, and the drift is invisible until a lead goes to the wrong person.
- **The per-minute job's trigger is ruled** — a .NET `PeriodicTimer` with a one-minute period
  (GR-009), running as an in-process `BackgroundService` and not a second container (GR-008), all
  under one `docker compose up` — ADR 0022. `Jobs/LeadDeadlineJob.cs` holds the timer and
  `Program.cs` registers it.
- **The 2-working-hour clock starts at assignment** and restarts from zero on every reassignment; a
  waiting lead consumes nobody's two hours (GR-036, ADR 0017). When nobody else is eligible the lead
  waits with no owner and the manager is told (GR-037, ADR 0017). The 21:30 Thursday → 11:30 Sunday
  worked example is the acceptance test of the reading.
- **The ranking's vocabulary is ruled**: open means `new`, `contacted` or `quotation` (GR-035, ADR
  0017); a salesperson who has never held a lead is treated as having waited longest (GR-039, ADR
  0017); the 100-piece threshold reads `leads.quantity` as a whole (GR-047, ADR 0017); senior is a
  boolean flag, `role = salesperson AND isSenior` (GR-023, ADR 0015); `POST /leads` answers **201
  Created** with the lead stored and no owner when nobody is eligible (GR-049, ADR 0017); a notice is
  one `notifications` row per recipient, pulled on load (GR-053, ADR 0020). Reassignment is
  unlimited (GR-038, ADR 0017).
- **The notice is written after the commit, never inside the transaction** — a failed notice must
  never roll back an assignment that already succeeded. A deadlock victim (error 1205) answers 409
  so the caller may retry, and nothing is written.
