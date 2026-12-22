---
id: 014-the-roster-refuses-two-shifts-at-the-same-time
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 003-shifts-roster-leave-attendance
implemented: false
---

# Story: 014-the-roster-refuses-two-shifts-at-the-same-time

## User Story

**As a** the owner
**I want** the roster to refuse putting one person in two shifts at the same time
**So that** the roster stays a record the assignment rule can trust.

## Acceptance Criteria

- [ ] **AC14.1** — Given a person already has a roster entry for a day and a shift, when a second entry is submitted for the same person at a time that conflicts with the first, then the roster refuses it and no second entry is stored.
- [ ] **AC14.2** — Given a roster entry is refused for a conflict, when the response is returned, then it is a rejection and not a warning, and the existing entry is unchanged.
- [ ] **AC14.3** — Given a person has a roster entry for one shift on a day, when an entry is submitted for that person on a different day, then the entry is accepted, so the refusal applies only to the conflict and does not block the rest of the week.
- [ ] **AC14.4** — Given a roster entry is refused, when the response is returned, then the status code is one the module rules permit. `Blocked: BRD OQ-33` — with what status the roster refuses an entry is not stated; the module rules permit 422, 401, 403, 404 and 409 and name none for a roster refusal.

## Technical Notes

- SRS-015 is the only clause this story proves: the roster refuses a person placed in two shifts at the same time, and the refusal is a rejection, not a warning. Its "Open:" line names OQ-19.
- The two shifts, 10:00–16:00 and 16:00–22:00, do not overlap, so the condition AC14.1 tests is undefined in the sources — SRS OQ-19 / GR-044. Do not pick a reading.
- `aidlc-docs/epics.md` §E03 "Blocked on" carries `Blocked: SRS OQ-19` and `Blocked: BRD OQ-33` for this story; GR-044 and GR-045 track them.
- The refusal writes nothing: AC14.2 requires the existing entry unchanged, so the check and the write belong in one unit of work. The ERD gives `roster_entries` the attribute `day`, whose shape is open.
- ADR 0002 — a roster day is a Dhaka-time day, timestamps stored in UTC; SRS OQ-05 / GR-027 leaves open whether the shift times are wall-clock or UTC instants.
- ADR 0011 — routes are open and answer without a token until auth connects.

## Dependencies

### Requires
- 001-access-and-reference

### Enables
- 004-lead-assignment
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A second entry conflicting with an existing one (AC14.1) | Refused, no second entry stored; what counts as a conflict is unresolved — `SRS OQ-19` / GR-044 |
| A refused conflict (AC14.2) | A rejection, not a warning; the existing entry is unchanged |
| An entry on a different day (AC14.3) | Accepted — the refusal applies only to the conflict and does not block the rest of the week |
| The status code of the refusal (AC14.4) | Unresolved — `BRD OQ-33` / GR-045; the module rules permit 422, 401, 403, 404 and 409 and name none |
| A second entry for the same person on the same day and the same shift | Covered by AC14.1 only if SRS OQ-19 settles what "at the same time" means; unresolved until then |

## Out of Scope

- The first refusal, a person on approved leave — story 013 owns it.
- The shifts themselves and `GET /roster?week=` — story 013 owns them.
- The roster screen that surfaces both refusals as errors — unit 006-web-and-e2e.
- The eligibility query that reads rostered state — unit 004-lead-assignment owns it.

## Proven By

- **QA-73** — AC14.1
- **QA-74** — AC14.2
- **QA-75** — AC14.3
- **QA-76** — AC14.4
