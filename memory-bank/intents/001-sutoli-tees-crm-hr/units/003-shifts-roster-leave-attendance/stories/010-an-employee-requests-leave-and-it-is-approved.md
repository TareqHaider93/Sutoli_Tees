---
id: 010-an-employee-requests-leave-and-it-is-approved
unit: 003-shifts-roster-leave-attendance
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 003-shifts-roster-leave-attendance
implemented: false
---

# Story: 010-an-employee-requests-leave-and-it-is-approved

## User Story

**As a** an employee
**I want** request leave and have it approved
**So that** the business knows I am genuinely away — the record that would have stopped the 300-piece lead going to a salesperson on leave.

## Acceptance Criteria

- [ ] **AC10.1** — Given a signed-in employee, when they submit a leave request naming its start and its end, then a leave request is stored in the pending state.
- [ ] **AC10.2** — Given a leave request in the pending state, when an approver approves it, then its state becomes approved. `Blocked: BRD OQ-30` — who approves a leave request, and whether a person may approve their own, is not stated.
- [ ] **AC10.3** — Given a leave request in the pending state, when it is read, then the person it belongs to is **not** treated as absent, because only approved leave makes a person absent.
- [ ] **AC10.4** — Given a leave request is submitted with an end earlier than its start, when the server checks the input, then the server answers 422 naming the end field and no leave request is stored.
- [ ] **AC10.5** — Given a leave request is approved, when the person it belongs to is checked for absence, then the person counts as absent for the working days the request covers.
- [ ] **AC10.6** — Given a leave request exists, when a person outside the scope of that employee asks for it, then the server answers 404.

## Technical Notes

- SRS-008 names the capability, SRS-042 the `leave_requests` table, SRS-048 `POST /leave-requests` and SRS-049 `POST /leave-requests/{id}/approve`. No other leave endpoint is named by the brief.
- `aidlc-docs/epics.md` §E03 "Blocked on" carries `Blocked: BRD OQ-30` (who approves, and whether a person may approve their own) and `Blocked: BRD OQ-31` (which leave states exist, who may set them). Neither is answered; GR-017 and GR-018 track both.
- ADR 0001 — Friday and Saturday are the weekend, Sunday is a working day. The absence AC10.5 asks for is counted over working days only.
- ADR 0003 — scope is per-user and per-manager-team, and a record outside scope answers 404, never 403. The scope filter lives in the data-access layer, not in the endpoint.
- ADR 0011 — sign-in is set up but not connected, so every route answers without a token. "A signed-in employee" must be read as an explicit caller-identity parameter, never a token claim, until the connecting commit lands.
- The error body is the typed contract `{"errors":[{field,code,message}]}`; AC10.4's 422 names the end field. Logs carry no password, token or personal data.

## Dependencies

### Requires
- 001-access-and-reference

### Enables
- 004-lead-assignment
- 005-reports-and-targets

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| End date earlier than the start date (AC10.4) | 422 naming the end field; no leave request stored |
| A person outside the employee's scope asks for the request (AC10.6) | 404, never 403 — the response must not reveal that the record exists |
| Approval is attempted by a role the paper does not name (AC10.2) | Unresolved — `BRD OQ-30` / GR-017; who approves, and whether self-approval is allowed, is not stated |
| A refused or cancelled state is needed (AC10.2, AC10.3) | Unresolved — `BRD OQ-31` / GR-018; which states exist beyond the four the module rules name, who may set them and through which endpoint, is not stated |
| Pending request read for absence (AC10.3) | The person counts as present; only approved leave makes a person absent |

## Out of Scope

- The working-day arithmetic itself — story 011 owns the count over Friday and Saturday.
- The roster's refusal of a person on approved leave — story 013 owns that rejection.
- Whether approving leave reassigns the person's open leads — story 011 AC11.7 carries it as `Blocked: SRS OQ-31`.
- The lead-eligibility query that reads approved leave — unit 004-lead-assignment owns it.

## Proven By

- **QA-47** — AC10.1
- **QA-48** — AC10.2
- **QA-49** — AC10.3
- **QA-50** — AC10.4
- **QA-51** — AC10.5
- **QA-52** — AC10.6
