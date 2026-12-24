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
- [x] **5. test**: Complete (pass 1) → ddd-03-test-report.md — **tests written, not run by the agent**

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
  shifts at the same time are both refused, and no partial entry is left behind. Ruled 2026-12-23:
  the roster refuses with **422** naming the field and the code `on_approved_leave` or
  `already_rostered_that_day` (GR-045, ADR 0018); a duplicate of something already stored answers
  **409** (GR-052, ADR 0018); "two shifts at the same time" means a second entry for the same person
  on the same day, whatever the shift (GR-044, ADR 0017).
- **The roster week is ruled** — the ISO week, Monday 00:00 to Sunday 23:59 Dhaka, identified by its
  ISO week number (GR-028, ADR 0016). `week=` is `yyyy-MM-dd` and must be a Monday, defaulting to
  now in Dhaka; a malformed or non-Monday value is 422 naming the field (GR-030, ADR 0016). The
  column design behind `roster_entries` is GR-054's remainder, held in ADR 0015 and ADR 0025.
- **Who may approve leave, and who may read the whole roster, are ruled** — ADR 0013's forty-cell
  role-to-action matrix (GR-012, SRS OQ-25), and the owner plus a sales manager for their own team
  but not for their own request (BRD OQ-30). Four leave states are stored and only
  `POST /leave-requests/{id}/approve` sets one (BRD OQ-31, ADR 0018). Check-in requires a roster
  entry for a shift whose UTC interval contains the moment of the call; without one, 422 with code
  `not_rostered_now` (BRD OQ-32, ADR 0018).
