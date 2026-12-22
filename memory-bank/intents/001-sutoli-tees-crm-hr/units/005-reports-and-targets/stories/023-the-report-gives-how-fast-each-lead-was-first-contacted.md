---
id: 023-the-report-gives-how-fast-each-lead-was-first-contacted
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 005-reports-and-targets
implemented: false
---

# Story: 023-the-report-gives-how-fast-each-lead-was-first-contacted

## User Story

**As a** the owner
**I want** the report to show how fast each lead was first contacted
**So that** the six-day wait that cost the business a 300-piece order becomes a number the business can see while it is happening.

## Acceptance Criteria

- [ ] **AC23.1** — Given a lead that was moved to contacted, when the report is read, then that lead's first-contact speed is shown.
- [ ] **AC23.2** — Given a lead that was never moved to contacted, when the report is read, then the lead appears with no first-contact speed, and is not silently dropped from the report.
- [ ] **AC23.3** — Given two leads, one contacted sooner than the other, when the report is read, then the sooner lead shows the smaller speed, so the figure orders the leads correctly.
- [ ] **AC23.4** — Given a lead's first-contact speed is computed, when the start point and the unit are read, then they follow the rule the team set. `Blocked: SRS OQ-33` — whether the speed is measured from creation or from assignment, and whether it is expressed in hours or in working hours, is not stated.

## Technical Notes

- SRS-006 (the same report gives, per lead, how fast it was first contacted). Its "Open:" line names OQ-33, and it is verified as a unit.
- The ERD gives `leads` the attribute `first_contacted_at`, needed by requirement 4. No column type is decided — SRS OQ-34 covers the column, key and index design of the ten tables.
- The unit and the start point of "how fast" are open — SRS OQ-33 / GR-071. The 2-working-hour deadline clock's own start point is a separate open question, SRS OQ-15 / GR-036; do not borrow an answer from it.
- ADR 0002 — timestamps are stored in UTC and judged in Dhaka time (UTC+6), so the elapsed figure is computed from stored UTC values.
- ADR 0001 — whether the unit is working hours would make Friday and Saturday non-counting; that reading is one of the two SRS OQ-33 leaves open.
- ADR 0011 — routes are open and answer without a token until auth connects. Logs carry no password, token or personal data.

## Dependencies

### Requires
- 002-leads-and-lifecycle
- 004-lead-assignment

### Enables
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A lead moved to `contacted` (AC23.1) | Its first-contact speed is shown |
| A lead never moved to `contacted` (AC23.2) | It appears with no first-contact speed and is not dropped from the report |
| Two leads contacted at different moments (AC23.3) | The sooner lead shows the smaller speed, so the figure orders the leads |
| The start point of the measurement (AC23.4) | Unresolved — `SRS OQ-33` / GR-071; from creation or from assignment is not stated |
| The unit of the measurement (AC23.4) | Unresolved — `SRS OQ-33` / GR-071; hours or working hours is not stated |

## Out of Scope

- The won, open and lost counts per salesperson — story 022 owns them.
- The monthly target against won revenue — story 024 owns it.
- The 2-working-hour deadline clock and the per-minute job — unit 004-lead-assignment, stories 020 and 021.
- Writing `leads.first_contacted_at` — the stage move that sets it belongs to unit 002-leads-and-lifecycle.

## Proven By

- **QA-131** — AC23.1
- **QA-132** — AC23.2
- **QA-133** — AC23.3
- **QA-134** — AC23.4
