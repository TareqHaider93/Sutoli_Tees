---
id: 004-a-record-that-is-not-yours-answers-404
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 001-access-and-reference
implemented: false
---

# Story: 004-a-record-that-is-not-yours-answers-404

## User Story

**As a** salesperson
**I want** my records visible only to me
**So that** a colleague cannot read how many open leads I hold — the very number the assignment rule ranks on.

## Acceptance Criteria

- [ ] **AC4.1** — Given a lead owned by salesperson A, when salesperson B asks for it by its identifier, then the server answers 404.
- [ ] **AC4.2** — Given a lead identifier that does not exist, when salesperson B asks for it, then the server answers 404 and the body is indistinguishable from the answer given in AC4.1, so the response does not reveal that a record exists.
- [ ] **AC4.3** — Given a sales manager, when they ask for a record belonging to someone outside their team, then the server answers 404. `Blocked: BRD OQ-27` — what defines a "team" is not stated anywhere, so the boundary cannot be drawn.
- [ ] **AC4.4** — Given a salesperson lists leads, when the list is returned, then it contains only that salesperson's own leads and no colleague's.
- [ ] **AC4.5** — Given the owner, when they ask for a record belonging to another person, then the answer follows the owner's scope. `Blocked: SRS OQ-26` — whether the owner sees every record or is scoped like everyone else is not stated.

## Technical Notes

- SRS-063 (each user sees only their own records; a manager sees only their team's) and SRS-064 (a request for anyone else's record is answered 404). SRS-064's own "Open" line records that §Build item 8 also lists 403 among the valid codes — SRS OQ-23 / GR-015.
- ADR 0003 decides the module-wide rule: scope is per-user and per-manager-team, a record outside scope answers **404, never 403**, and the check runs on the server. The scope filter lives in the data-access layer, so a query cannot be written outside it.
- `aidlc-docs/epics.md` §E01 "Blocked on" carries `Blocked: BRD OQ-27` (what defines a manager's team), `Blocked: SRS OQ-26` (whether the owner is inside the scope) and `Blocked: SRS OQ-23` (404 or 403). GR-013, GR-014 and GR-015 track the three.
- `aidlc-docs/inception/application-design/erd.md` names no team link on `employees`; ERD open question 16 / GR-014 asks whether one exists at all, and a new table would be a proposal needing human confirmation.
- ADR 0011 — routes are open until auth connects, so the caller's scope comes from an explicit caller-identity parameter and never from a token claim; the 404 answer is asserted without the 401 path until the connecting commit lands.
- AC4.2's body must be identical to AC4.1's. The error body is the typed contract `{"errors":[{field,code,message}]}`, and SRS-096 keeps logs free of personal data so a 404 does not log the owner it refused.

## Dependencies

### Requires
- — none

### Enables
- 002-leads-and-lifecycle
- 003-shifts-roster-leave-attendance
- 004-lead-assignment
- 005-reports-and-targets
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A colleague asks for an existing lead by its identifier (AC4.1) | 404, never 403 |
| The identifier does not exist at all (AC4.2) | 404 with a body indistinguishable from AC4.1's, so the response does not reveal that a record exists |
| A sales manager asks for a record outside their team (AC4.3) | 404; the team boundary is unresolved — `BRD OQ-27` / GR-014 |
| A salesperson lists leads (AC4.4) | Only that salesperson's own leads; no colleague's lead appears |
| The owner asks for another person's record (AC4.5) | Unresolved — `SRS OQ-26` / GR-013; whether the owner sees every record or is scoped like everyone else is not stated |
| A signed-in caller is refused a route their role does not allow | Separate from scope: the status code follows the role-to-action matrix — `SRS OQ-25` / GR-012 — and story 002 owns the route check |

## Out of Scope

- The route-level role check, the 401 for an unsigned caller and the hashing of the password — story 002 owns them.
- The customer record and the customer's history — story 003 owns them.
- The lead's own fields, stages and ownership history — unit 002-leads-and-lifecycle.
- Which lead stages count as open, the number this scope protects — GR-035; the fewest-open comparison itself belongs to unit 004-lead-assignment.
- The screen's permission-denied state, which must look the same as a record that does not exist — unit 006-web-and-e2e.

## Proven By

- **QA-17** — AC4.1
- **QA-18** — AC4.2
- **QA-19** — AC4.3
- **QA-20** — AC4.4
- **QA-21** — AC4.5
