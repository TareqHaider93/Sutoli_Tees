---
id: 003-shifts-roster-leave-attendance
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
type: ddd-construction-bolt
status: in-progress
stories:
  - 010-an-employee-requests-leave-and-it-is-approved
  - 011-leave-is-counted-in-working-days
  - 012-check-in-and-check-out-and-away-after-check-out
  - 013-the-roster-refuses-a-person-on-approved-leave
  - 014-the-roster-refuses-two-shifts-at-the-same-time
created: '2026-12-22T00:00:00Z'
started: '2026-12-23T13:43:27Z'
completed: null
current_stage: model
stages_completed:
  - name: model
    completed: '2026-12-23T13:45:00Z'
    artifact: ddd-01-domain-model.md
  - name: design
    completed: '2026-12-23T13:51:16Z'
    artifact: ddd-02-technical-design.md
  - name: adr
    completed: '2026-12-23T13:51:16Z'
    artifact: none
  - name: implement
    completed: '2026-12-23T14:06:21Z'
    artifact: src/api/
  - name: test
    completed: '2026-12-23T17:54:20Z'
    artifact: ddd-03-test-report.md
requires_bolts:
  - 001-access-and-reference
enables_bolts:
  - 004-lead-assignment
  - 006-web-and-e2e
requires_units:
  - 001-access-and-reference
blocks: true
complexity:
  avg_complexity: 3
  avg_uncertainty: 3
  max_dependencies: 2
  testing_scope: 3
---

# Bolt: 003-shifts-roster-leave-attendance

## Overview

The evidence layer: who is at work, and who is not. Two shifts exist — 10:00–16:00 and 16:00–22:00 —
a weekly roster says who works which day and which shift, leave is requested and approved and
counted in working days, and a person checks in and checks out.

Four of the ten tables the brief names: `shifts`, `roster_entries`, `leave_requests`, `attendance`.
No eleventh.

## Objective

Deliver the two shifts, the weekly roster with its two refusals, the leave request and its approval
counted in working days, and check-in and check-out — so that "at work" and "absent" have exactly one
meaning: **only approved leave makes a person absent, and a checked-out salesperson counts as away
even mid-shift.**

## Stories Included

- **010-an-employee-requests-leave-and-it-is-approved**: An employee requests leave and an approver approves it (Must)
- **011-leave-is-counted-in-working-days**: Leave is counted in working days, and only approved leave makes a person absent (Must)
- **012-check-in-and-check-out-and-away-after-check-out**: An employee checks in and checks out, and a checked-out person is away (Must)
- **013-the-roster-refuses-a-person-on-approved-leave**: The roster refuses a person on approved leave (Must)
- **014-the-roster-refuses-two-shifts-at-the-same-time**: The roster refuses a person placed in two shifts at the same time (Must)

## Bolt Type

**Type**: DDD Construction Bolt
**Definition**: `.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`

## Stages

- [x] **1. model**: Complete (pass 1) → ddd-01-domain-model.md
- [x] **2. design**: Complete (pass 1) → ddd-02-technical-design.md
- [x] **3. adr**: Skipped (pass 1) - no ADR-worthy decision; the rulings are in ADRs 0012–0022 → adr-{n}-{slug}.md — optional, zero or more
- [x] **4. implement**: Complete (pass 1) → src/api/
- [x] **5. test**: Complete (pass 1) → ddd-03-test-report.md

## Dependencies

### Requires

- **001-access-and-reference** — the `employees` rows every record here belongs to, the per-user and
  per-manager-team scope applied in the data-access layer, and the typed error contract this bolt
  answers with

### Enables

- **004-lead-assignment** — **cannot start until this bolt lands.** Eligibility is three conditions
  at once: rostered for the current shift, checked in, and not on approved leave. All three are read
  from here
- **006-web-and-e2e** — the roster view and the check-in and check-out surface

## Success Criteria

- [ ] All five stories implemented
- [ ] All acceptance criteria met, with one test each named after the criterion it proves
- [ ] All tests passing
- [ ] Code reviewed
- [ ] The OpenAPI document regenerated and committed
- [ ] The migration and the seed committed

## Notes

- **"At work" is a single rule, and it is the one bolt 004 depends on.** Only approved leave makes a
  person absent — a pending, refused or cancelled request leaves them present — and a checked-out
  salesperson counts as away even while the shift is still running (MR-5). If this rule is written
  twice, the assignment rule silently drifts.
- **The weekend is Friday and Saturday** (ADR 0001), so a leave request covering those days counts
  neither, and no shift hour on them contributes to the 2-working-hour clock.
- **The two refusals are refusals, not warnings.** A person on approved leave and a person in two
  shifts at the same time are both refused, and no partial entry is left behind. With what status the
  roster refuses is **GR-045**; whether a duplicate submission answers 409 or 422 is **GR-052**; what
  "two shifts at the same time" means is **GR-044**.
- **The roster week boundary is not stated** — SRS OQ-09. Neither is whether `roster_entries` stores
  a calendar date or a weekday plus week (ERD open question 8), nor the format of `GET /roster?week=`
  (ERD open question 7). The roster view depends on all three.
- **Who may approve leave, and who may read the whole roster, are not stated** — BRD OQ-30 and
  SRS OQ-25 / GR-012. Whether approving leave reassigns that person's open leads is SRS OQ-31, and
  whether an employee may check in when not rostered is BRD OQ-32.
