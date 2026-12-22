---
id: 007-a-lead-cannot-be-lost-without-a-reason
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 002-leads-and-lifecycle
implemented: false
---

# Story: 007-a-lead-cannot-be-lost-without-a-reason

## User Story

**As a** sales manager
**I want** every lost lead to carry a reason
**So that** the business learns why work was lost instead of finding out the client ordered elsewhere.

## Acceptance Criteria

- [ ] **AC7.1** — Given a lead in any stage, when its owner moves it to lost with a reason, then the lead's stage is lost and the reason is stored with it.
- [ ] **AC7.2** — Given a lead in any stage, when its owner moves it to lost with no reason, when the server checks the input, then the server answers 422 naming the reason field and the stage is unchanged.
- [ ] **AC7.3** — Given a lead in stage lost, when it is read, then the reason is returned with it.
- [ ] **AC7.4** — Given a lead is being moved to a stage other than lost, when no reason is submitted, then the move succeeds, because the reason is required only for lost.

## Technical Notes

- SRS-004 (a lead in stage `lost` carries a reason; a lead cannot be set to `lost` without one), SRS-069 (a lost lead has a reason, from §Every HR and CRM project item 6) and SRS-047 (`PATCH /leads/{id}/stage` moves a lead to a stage of SRS-003).
- `aidlc-docs/inception/application-design/erd.md` draws `leads.lost_reason` with the note "required only when stage is lost". No reason vocabulary, enum or length is named anywhere, so the reason is free text — the sources state none and none is invented here.
- SRS-089 answers a bad input with 422 naming the bad fields and SRS-088 checks every input on the server; the error body is the typed contract `{"errors":[{field,code,message}]}`. AC7.2 names the reason field and leaves the stage unchanged.
- ADR 0003 — "its owner" means the per-user scope, and a lead outside the caller's scope answers 404, never 403. ADR 0011 — routes are open until auth connects, so the caller identity comes from an explicit parameter.
- SRS-065 makes names and letters work in Bangla as well as English, so a reason written in Bangla round-trips; story 009 owns that proof. SRS-096 keeps logs free of personal data.
- `aidlc-docs/epics.md` §E02 "Blocked on" carries `Blocked: SRS OQ-37` — which stages count as open. A lost lead is closed; whether `won` is also closed for the fewest-open count is not stated.

## Dependencies

### Requires
- 001-access-and-reference

### Enables
- 004-lead-assignment
- 005-reports-and-targets
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A move to lost carries no reason (AC7.2) | 422 naming the reason field; the stage is unchanged |
| A move to any stage other than lost carries no reason (AC7.4) | The move succeeds — the reason is required only for lost |
| A lost lead is read (AC7.3) | The reason is returned with the lead |
| A lost lead is moved back out of lost | Unresolved — GR-087; which stage transitions are legal, including backwards moves, is not stated |
| The reason is written in Bangla | Returned unchanged, saving through printing — SRS-065; story 009 owns the proof |
| The caller's right to move the lead is checked (AC7.1, AC7.2) | A lead outside the caller's scope answers 404, never 403; whether a sales manager may move another person's stage is GR-021 |

## Out of Scope

- The five stages and the single-stage invariant — story 006 owns them.
- The ownership change and the `lead_owner_history` row — story 008.
- Which stages count as open for the fewest-open count — GR-035, and the count itself belongs to unit 004-lead-assignment.
- The report's lost count per salesperson — unit 005-reports-and-targets.
- The lead-detail surface that shows the reason — unit 006-web-and-e2e.

## Proven By

- **QA-33** — AC7.1
- **QA-34** — AC7.2
- **QA-35** — AC7.3
- **QA-36** — AC7.4
