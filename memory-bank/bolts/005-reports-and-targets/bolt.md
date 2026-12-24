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
- [x] **5. test**: Complete (pass 1) → ddd-03-test-report.md — **tests written, not run by the agent**; 16 of 17 criteria have a named test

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
- **The month boundary is ruled** — a lead counts in the calendar month, in Asia/Dhaka, in which its
  stage last changed (GR-029, ADR 0019); `month=` is `yyyy-MM`, defaulting to now in Dhaka, and a
  malformed value is 422 naming the field (GR-030, ADR 0016). Both the report and the target read
  that one boundary, so they cannot disagree about which month it is.
- **Money has a settled type and a settled sign.** Every money column is `decimal(18,2)` and any
  rounding of a computed value uses banker's rounding (GR-057, ADR 0019); the sign shown is the `৳`
  symbol, not the letters `BDT` (GR-058, ADR 0019). **No amount is rendered as a float, and none
  without its sign.**
- **Where a lead's money amount is recorded is ruled** — `leads.amount`, nullable while the lead is
  open and required before the stage becomes `won`, with 422 naming `amount` (GR-056, ADR 0019).
- **The target view's reading is the brief's single "You decide" item, and it is decided.** Won
  revenue counts **won leads**, with the reason in `aidlc-docs/srs.md` §11 (GR-072, ruled
  2026-12-22). "A monthly target on the employee record" is the `targets` table, one row per
  salesperson per calendar month, with no target column on `employees` (SRS OQ-20, GR-060, ADR 0019).
- **The scope rule still applies.** A manager's report covers only their team (GR-014 defines a
  team), a salesperson's answer follows the scope rule for the report (GR-012), and `GET /targets/me`
  reads only the caller's own target — a colleague's target or revenue is 404, never 403.
