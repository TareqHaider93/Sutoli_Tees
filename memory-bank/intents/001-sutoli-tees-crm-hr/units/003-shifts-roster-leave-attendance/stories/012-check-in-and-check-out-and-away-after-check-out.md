---
id: 012-check-in-and-check-out-and-away-after-check-out
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 003-shifts-roster-leave-attendance
implemented: false
---

# Story: 012-check-in-and-check-out-and-away-after-check-out

## User Story

**As a** an employee
**I want** check in and check out
**So that** the paper register becomes a live answer to who is at work right now — and so that a person who has left early is never handed a lead.

## Acceptance Criteria

- [ ] **AC12.1** — Given a signed-in employee who is not checked in, when they check in, then an attendance record is stored with the moment of check-in.
- [ ] **AC12.2** — Given a signed-in employee who is checked in, when they check out, then the moment of check-out is stored on the same attendance record.
- [ ] **AC12.3** — Given an employee has checked out and their shift has not ended, when that employee is checked for being at work, then they count as away, because a checked-out salesperson is away even mid-shift.
- [ ] **AC12.4** — Given an employee has not checked in, when that employee is checked for being at work, then they count as away.
- [ ] **AC12.5** — Given an employee is already checked in, when they check in again, then the second check-in is refused and no second attendance record is stored. `Blocked: SRS OQ-12` — whether a duplicate submission answers 409 or 422 is not stated.
- [ ] **AC12.6** — Given a signed-in employee, when they ask for another person's attendance record, then the server answers 404.
- [ ] **AC12.7** — Given an employee who is not rostered for a shift that is running now, when they check in, then the answer follows the roster rule for check-in. `Blocked: BRD OQ-32` — whether an employee may check in outside their rostered shift is not stated. `Blocked: SRS OQ-32` — whether a check-in requires a roster entry for a running shift, and what happens at a shift boundary, is not stated.

## Technical Notes

- SRS-010 (`POST /attendance/check-in`), SRS-011 (`POST /attendance/check-out`), SRS-024 (a checked-out salesperson counts as away even mid-shift) and SRS-043 (table `attendance` holds both moments).
- The ERD gives `attendance` the attributes `checked_in_at` and `checked_out_at`. No column type is decided anywhere in the design — SRS OQ-34 covers the column, key and index design.
- ADR 0002 — both moments are stored in UTC and judged in Dhaka time (UTC+6). Whether the shift times 10:00–16:00 and 16:00–22:00 are local wall-clock or UTC instants is open — SRS OQ-05 / GR-027.
- ADR 0003 — another person's attendance record answers 404, never 403; the scope filter runs in the data-access layer.
- `aidlc-docs/epics.md` §E03 "Blocked on" carries `Blocked: BRD OQ-32`, `Blocked: SRS OQ-32` and `Blocked: SRS OQ-12`; GR-034 and GR-052 track them.
- ADR 0011 — routes are open, so "a signed-in employee" is an explicit caller-identity parameter until the connecting commit lands. Logs carry no password, token or personal data.

## Dependencies

### Requires
- 001-access-and-reference

### Enables
- 004-lead-assignment
- 005-reports-and-targets

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A second check-in while already checked in (AC12.5) | Refused, no second record stored; the status code is unresolved — `SRS OQ-12` / GR-052, 409 or 422 is not stated |
| Check-out while the shift is still running (AC12.3) | The person counts as away — a checked-out salesperson is away even mid-shift |
| No check-in at all (AC12.4) | The person counts as away |
| A check-in outside the rostered shift (AC12.7) | Unresolved — `BRD OQ-32` / GR-034 and `SRS OQ-32`; whether a roster entry for a running shift is required, and what happens at a shift boundary, is not stated |
| Asking for another person's attendance record (AC12.6) | 404, never 403 — the response must not reveal that the record exists |

## Out of Scope

- The shifts themselves and the roster a check-in may be checked against — stories 013 and 014 own them.
- Releasing a waiting lead at the next check-in — unit 004-lead-assignment, story 018, takes the same lock.
- The eligibility query that reads checked-in state — unit 004-lead-assignment owns it.
- A missed check-out, or correcting attendance after the fact — `BRD OQ-32` leaves both open.

## Proven By

- **QA-60** — AC12.1
- **QA-61** — AC12.2
- **QA-62** — AC12.3
- **QA-63** — AC12.4
- **QA-64** — AC12.5
- **QA-65** — AC12.6
- **QA-66** — AC12.7
