---
id: 011-leave-is-counted-in-working-days
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 003-shifts-roster-leave-attendance
implemented: false
---

# Story: 011-leave-is-counted-in-working-days

## User Story

**As a** sales manager
**I want** leave counted in working days and only approved leave to make a person absent
**So that** a pending or refused request never quietly removes someone from the people who can take a lead.

## Acceptance Criteria

- [ ] **AC11.1** — Given a leave request covering a Friday and a Saturday, when its working-day count is computed, then neither day is counted, because Friday and Saturday are the weekend.
- [ ] **AC11.2** — Given a leave request covering only working days, when its working-day count is computed, then each working day it covers is counted once.
- [ ] **AC11.3** — Given a leave request in the pending state, when the person is checked for absence, then the person counts as present.
- [ ] **AC11.4** — Given a leave request in the refused state, when the person is checked for absence, then the person counts as present.
- [ ] **AC11.5** — Given a leave request in the cancelled state, when the person is checked for absence, then the person counts as present. `Blocked: BRD OQ-31` — which leave states exist beyond the four the module rules name, and who may set them, is not stated.
- [ ] **AC11.6** — Given a leave request in the approved state, when the person is checked for absence on a working day it covers, then the person counts as absent.
- [ ] **AC11.7** — Given a leave request is approved, when the person's open leads are read, then no lead is moved by the approval itself. `Blocked: SRS OQ-31` — whether approving leave reassigns that person's open leads is not stated; the brief does not say, and the worked example in `instructions.md` §Plan before code item 1 belongs to another project and is not a rule here.

## Technical Notes

- SRS-009 (leave counted in working days), SRS-061 (Friday and Saturday are the weekend), SRS-066 (only approved leave counts) and SRS-067 (pending, refused and cancelled never make a person absent). All four are unit-verified.
- ADR 0001 fixes the weekend as Friday and Saturday, so Sunday is a working day. The project's own calendar counts, not a library default.
- ADR 0002 — a "day" for leave counting is a Dhaka-time day (UTC+6); timestamps are stored in UTC.
- `aidlc-docs/epics.md` §E03 "Blocked on" carries `Blocked: BRD OQ-31` and `Blocked: SRS OQ-31` for this story; GR-018 and GR-040 track them.
- The ERD gives `leave_requests` the attributes `status` (pending, approved, refused, cancelled) and `working_days`. Whether `roster_entries.day` and the leave dates are calendar dates is open — SRS OQ-34 covers the column, key and index design of the ten tables.
- ADR 0011 — routes are open; the caller identity comes from an explicit parameter until auth connects.

## Dependencies

### Requires
- 001-access-and-reference

### Enables
- 004-lead-assignment
- 005-reports-and-targets

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| The request covers Friday and Saturday (AC11.1) | Neither day is counted; Sunday is a working day and is counted |
| A request covering only working days (AC11.2) | Each covered working day is counted exactly once |
| Pending, refused or cancelled leave (AC11.3, AC11.4, AC11.5) | The person counts as present — only approved leave makes a person absent |
| A leave state beyond pending, approved, refused, cancelled is needed (AC11.5) | Unresolved — `BRD OQ-31` / GR-018; which states exist and who may set them is not stated |
| Approving leave and the person's open leads (AC11.7) | No lead moves by the approval itself; whether approving reassigns open leads is unresolved — `SRS OQ-31` / GR-040 |

## Out of Scope

- Creating and approving the request — story 010 owns `POST /leave-requests` and `POST /leave-requests/{id}/approve`.
- The roster's refusal of a person on approved leave — story 013 owns that rejection.
- The 2-working-hour deadline clock, which also counts working days — unit 004-lead-assignment, story 020.
- Reassigning a person's open leads — unit 004-lead-assignment owns assignment, and SRS OQ-31 is open.

## Proven By

- **QA-53** — AC11.1
- **QA-54** — AC11.2
- **QA-55** — AC11.3
- **QA-56** — AC11.4
- **QA-57** — AC11.5
- **QA-58** — AC11.6
- **QA-59** — AC11.7
