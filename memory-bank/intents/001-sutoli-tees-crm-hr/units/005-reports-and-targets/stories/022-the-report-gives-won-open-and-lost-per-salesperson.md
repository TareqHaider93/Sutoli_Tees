---
id: 022-the-report-gives-won-open-and-lost-per-salesperson
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 005-reports-and-targets
implemented: false
---

# Story: 022-the-report-gives-won-open-and-lost-per-salesperson

## User Story

**As a** the owner
**I want** a report of won, open and lost leads per salesperson
**So that** I can see who is winning and who is not without asking anyone.

## Acceptance Criteria

- [ ] **AC22.1** — Given leads exist for a month, when the report is read for that month, then it gives, per salesperson, the count of won leads, the count of open leads and the count of lost leads.
- [ ] **AC22.2** — Given a salesperson has no leads in the month, when the report is read, then that salesperson appears with zero for won, open and lost, rather than being missing from the report.
- [ ] **AC22.3** — Given a sales manager reads the report, when it is returned, then it covers only that manager's team. `Blocked: BRD OQ-27` — what defines a "team" is not stated.
- [ ] **AC22.4** — Given a salesperson asks for the report, when the request is processed, then the answer follows the scope rule for the report. `Blocked: SRS OQ-25` — which roles may read the report is not stated.
- [ ] **AC22.5** — Given the report is requested for a month, when the request is parsed, then the month value is read in the format the system uses. `Blocked: SRS OQ-10` — the month boundary, and whether a lead is counted in the month it was created, assigned or closed, is not stated. `Blocked: SRS OQ-16` — the value format and the default of `month=` are not stated.
- [ ] **AC22.6** — Given the report counts open leads, when it is computed, then the count uses the system's definition of an open lead. `Blocked: SRS OQ-37` — which of the five stages count as an open lead is not stated.

## Technical Notes

- SRS-005 (won, open and lost counts per salesperson) and SRS-055 (`GET /reports/leads?month=` returns the report of SRS-005 and SRS-006 for a month).
- The five stages the report counts against are `new`, `contacted`, `quotation`, `won`, `lost` — the ERD's `leads.stage`. Which of them are "open" is open — SRS OQ-37 / GR-035.
- ADR 0002 — a report month is a Dhaka-time month; timestamps are stored in UTC. The month boundary and the `month=` format and default are open — SRS OQ-10, SRS OQ-16, BRD OQ-13 / GR-029, GR-030.
- ADR 0003 — scope is per-user and per-manager-team, and a record outside scope answers 404, never 403. What defines a team is open — BRD OQ-27 / GR-014 — and which roles may read the report is open — SRS OQ-25 / GR-012. Whether the owner sees every team is open — SRS OQ-26 / GR-013.
- `aidlc-docs/epics.md` §E05 "Blocked on" carries `Blocked: SRS OQ-10`, `Blocked: SRS OQ-16`, `Blocked: BRD OQ-13`, `Blocked: SRS OQ-37` and `Blocked: SRS OQ-26`.
- ADR 0011 — routes are open and answer without a token until auth connects; the caller identity comes from an explicit parameter. Lists that can grow are paged and sortable or filterable.

## Dependencies

### Requires
- 002-leads-and-lifecycle
- 004-lead-assignment

### Enables
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A salesperson with no leads in the month (AC22.2) | Present with zero for won, open and lost, never missing from the report |
| A sales manager reads the report (AC22.3) | Only that manager's team; what defines a team is unresolved — `BRD OQ-27` / GR-014 |
| A salesperson asks for the report (AC22.4) | Follows the scope rule; which roles may read it is unresolved — `SRS OQ-25` / GR-012 |
| The month value is parsed (AC22.5) | The month boundary is unresolved — `SRS OQ-10` / `BRD OQ-13` / GR-029 — and the `month=` format and default are unresolved — `SRS OQ-16` / GR-030 |
| The open-lead count is computed (AC22.6) | Which of the five stages count as open is unresolved — `SRS OQ-37` / GR-035 |

## Out of Scope

- How fast each lead was first contacted — story 023 owns that column.
- The salesperson's own target against their own won revenue — story 024 owns `GET /targets/me`.
- The lead's stage vocabulary, lost reason and ownership history — unit 002-leads-and-lifecycle.
- The lead-list surface that pages and filters leads — unit 006-web-and-e2e.

## Proven By

- **QA-125** — AC22.1
- **QA-126** — AC22.2
- **QA-127** — AC22.3
- **QA-128** — AC22.4
- **QA-129** — AC22.5
- **QA-130** — AC22.6
