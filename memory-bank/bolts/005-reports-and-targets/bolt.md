---
id: 005-reports-and-targets
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
type: ddd-construction-bolt
status: in-progress
stories:
  - 022-the-report-gives-won-open-and-lost-per-salesperson
  - 023-the-report-gives-how-fast-each-lead-was-first-contacted
  - 024-won-revenue-against-the-monthly-target-in-taka
created: '2026-12-22T00:00:00Z'
started: '2026-12-23T14:06:08Z'
completed: null
current_stage: model
stages_completed:
  - name: model
    completed: '2026-12-23T14:06:08Z'
    artifact: ddd-01-domain-model.md
  - name: design
    completed: '2026-12-23T14:15:26Z'
    artifact: ddd-02-technical-design.md
  - name: adr
    completed: '2026-12-23T14:15:26Z'
    artifact: none
  - name: implement
    completed: '2026-12-24T00:03:00Z'
    artifact: src/api/SutoliTees/
  - name: test
    completed: '2026-12-24T00:03:00Z'
    artifact: ddd-03-test-report.md
requires_bolts:
  - 002-leads-and-lifecycle
  - 004-lead-assignment
enables_bolts:
  - 006-web-and-e2e
requires_units:
  - 002-leads-and-lifecycle
  - 004-lead-assignment
blocks: true
complexity:
  avg_complexity: 3
  avg_uncertainty: 3
  max_dependencies: 3
  testing_scope: 3
---

# Bolt: 005-reports-and-targets

## Overview

The two reads the whole system exists to answer. The report gives won, open and lost leads per
salesperson for a month, with how fast each lead was first contacted. The target view gives a
salesperson their own won revenue against their own monthly target, in taka with its sign.

One of the ten tables the brief names: `targets`. It reads `leads` and `lead_owner_history` from
bolt 002, the owners bolt 004 wrote, and `employees` from bolt 001. No eleventh table.

## Objective

Deliver `GET /reports/leads?month=` and `GET /targets/me` — per-salesperson counts that never drop a
person who has no leads, a first-contact speed that leaves a never-contacted lead visible with no
figure, and a target view that states "no target set" rather than showing a misleading zero.

## Stories Included

- **022-the-report-gives-won-open-and-lost-per-salesperson**: The report gives won, open and lost leads per salesperson for a month (Must)
- **023-the-report-gives-how-fast-each-lead-was-first-contacted**: The report gives how fast each lead was first contacted (Must)
- **024-won-revenue-against-the-monthly-target-in-taka**: A salesperson sees their own won revenue against their monthly target, in taka with its sign (Must)

## Bolt Type

**Type**: DDD Construction Bolt
**Definition**: `.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`

## Stages

- [x] **1. model**: Complete → ddd-01-domain-model.md
- [x] **2. design**: Complete → ddd-02-technical-design.md
- [x] **3. adr**: Skipped — no ADR-worthy decision (the rulings are in ADRs 0006, 0012, 0013, 0016, 0018, 0019, 0023; the stage-last-changed moment is waiting on a ruling, not decided here) → adr-{n}-{slug}.md — optional, zero or more
- [x] **4. implement**: Complete (pass 1) → src/api/
- [x] **5. test**: Complete (pass 1) → ddd-03-test-report.md

## Dependencies

### Requires

- **004-lead-assignment** — the owner every lead carries, written inside the lock. The report counts
  leads by owner, so an owner that was never written makes the report wrong
- **002-leads-and-lifecycle** — the `leads` rows, the five stages, and the stage move that sets
  `first_contacted_at`

### Enables

- **006-web-and-e2e** — the lead list and the target view read these endpoints

## Success Criteria

- [ ] All three stories implemented
- [ ] All acceptance criteria met, with one test each named after the criterion it proves
- [ ] All tests passing
- [ ] Code reviewed
- [ ] The OpenAPI document regenerated and committed
- [ ] The migration and the seed committed

## Notes

- **A person with no leads still appears, with zeros.** Dropping them from the report would make a
  salesperson look absent rather than idle, and the whole point of the report is to see who has
  none. The same rule holds per lead: a lead never moved to `contacted` appears with **no** speed
  figure, not silently dropped.
- **The month boundary is not stated** — GR-029 / GR-030, SRS OQ-10, ERD open question 9. Neither is
  the format of `month=`. Both the report and the target read the same boundary, so they must agree
  or the two screens disagree about which month it is.
- **Money has no settled type and no settled sign.** ADR 0007 fixes the currency and the sign and
  explicitly does not state the numeric type — GR-057 / SRS OQ-24. Which sign form is shown is
  GR-058 / BRD OQ-38. **No amount is rendered as a float, and none without its sign.**
- **Where a lead's money amount is recorded is not stated** — GR-018 / SRS OQ-18. Requirement 12
  needs a BDT figure and the brief names no money column; `erd.md` marks `leads.value` as
  `~amount in BDT, not stated in the brief`. This bolt must not invent a column.
- **The target view's reading is the brief's single "You decide" item.** Whether won revenue counts
  won leads or confirmed orders is GR-072, and a human answers it with its reason written in the
  SRS. **Do not build against either reading.** How "a monthly target on the employee record" is
  shaped — one row per employee per month, or one row holding the current month — is SRS OQ-20 /
  ERD open question 6.
- **The scope rule still applies.** A manager's report covers only their team (GR-014 defines a
  team), a salesperson's answer follows the scope rule for the report (GR-012), and `GET /targets/me`
  reads only the caller's own target — a colleague's target or revenue is 404, never 403.
