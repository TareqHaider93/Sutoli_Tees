---
id: 013-the-roster-refuses-a-person-on-approved-leave
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 003-shifts-roster-leave-attendance
implemented: false
---

# Story: 013-the-roster-refuses-a-person-on-approved-leave

## User Story

**As a** the owner
**I want** the roster to refuse an entry for a person on approved leave
**So that** the plan of who should be at work can never be made to say something impossible.

## Acceptance Criteria

- [ ] **AC13.1** — Given the system is set up, when the shifts are read, then exactly the two shifts exist: 10:00–16:00 and 16:00–22:00.
- [ ] **AC13.2** — Given a roster entry exists, when the roster for a week is read, then it states who works which day and which shift. `Blocked: SRS OQ-09` — which day a roster week starts on is not stated. `Blocked: SRS OQ-16` — the value format and the default of `week=` are not stated.
- [ ] **AC13.3** — Given a person has approved leave covering a day, when a roster entry is submitted for that person on that day, then the roster refuses it and no roster entry is stored. `Blocked: BRD OQ-33` — with what status the roster refuses an entry is not stated; the module rules permit 422, 401, 403, 404 and 409 and name none for a roster refusal.
- [ ] **AC13.4** — Given a person has a pending leave request covering a day, when a roster entry is submitted for that person on that day, then the entry is accepted, because pending leave never makes a person absent.
- [ ] **AC13.5** — Given a roster entry is refused, when the response is returned, then it is a rejection and not a warning: no partial entry is left behind and the roster is unchanged.
- [ ] **AC13.6** — Given a person outside the allowed scope asks for the roster, when the request is processed, then the answer follows the scope rule for the roster. `Blocked: SRS OQ-25` — which roles may read the whole roster, and which may read only their own entries, is not stated.

## Technical Notes

- SRS-012 (the two shifts, 10:00–16:00 and 16:00–22:00), SRS-013 (a weekly roster), SRS-014 (refuse a person on approved leave, as a rejection), SRS-040 (table `shifts`), SRS-041 (table `roster_entries`), SRS-052 (`GET /roster?week=`) and SRS-053 (`POST /roster-entries`).
- The ERD gives `shifts` the attribute `name` and `roster_entries` the attribute `day`, whose shape is open — a calendar date or a weekday plus week is not stated. SRS OQ-34 covers the column, key and index design of the ten tables.
- ADR 0001 — the roster must be able to show a week in which Friday and Saturday are not worked. ADR 0002 — a roster date is a Dhaka-time day; timestamps are stored in UTC. SRS OQ-05 / GR-027 leaves open whether the shift times are wall-clock or UTC instants.
- ADR 0003 — scope is per-user and per-manager-team, and a record outside scope answers 404, never 403. Which roles may read the whole roster is open — SRS OQ-25 / GR-012.
- `aidlc-docs/epics.md` §E03 "Blocked on" carries `Blocked: BRD OQ-33`, `Blocked: SRS OQ-09`, `Blocked: SRS OQ-16`, `Blocked: SRS OQ-25` and `Blocked: SRS OQ-34`; GR-045, GR-028, GR-030 and GR-012 track them.
- ADR 0011 — routes are open and answer without a token until auth connects; the caller identity comes from an explicit parameter.

## Dependencies

### Requires
- 001-access-and-reference

### Enables
- 004-lead-assignment
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| An entry for a person on approved leave (AC13.3) | Refused, no roster entry stored; the status code is unresolved — `BRD OQ-33` / GR-045, the module rules permit 422, 401, 403, 404 and 409 and name none |
| An entry for a person with pending leave (AC13.4) | Accepted — pending leave never makes a person absent |
| A refused entry (AC13.5) | A rejection, not a warning: no partial entry, roster unchanged |
| The roster is read for a week (AC13.2) | It states who works which day and which shift; the week boundary is unresolved — `SRS OQ-09` / GR-028 — and the `week=` format and default are unresolved — `SRS OQ-16` / GR-030 |
| A person outside the allowed scope reads the roster (AC13.6) | Follows the scope rule; which roles may read the whole roster is unresolved — `SRS OQ-25` / GR-012 |

## Out of Scope

- The second refusal, one person in two shifts at the same time — story 014 owns it.
- The leave lifecycle that makes a person absent — stories 010 and 011 own it.
- The roster screen that renders the week and surfaces both refusals — unit 006-web-and-e2e.
- The eligibility query that reads rostered state — unit 004-lead-assignment owns it.

## Proven By

- **QA-67** — AC13.1
- **QA-68** — AC13.2
- **QA-69** — AC13.3
- **QA-70** — AC13.4
- **QA-71** — AC13.5
- **QA-72** — AC13.6
