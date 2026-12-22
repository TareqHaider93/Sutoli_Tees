---
id: 008-every-ownership-change-is-kept-in-history
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 002-leads-and-lifecycle
implemented: false
---

# Story: 008-every-ownership-change-is-kept-in-history

## User Story

**As a** sales manager
**I want** every change of a lead's owner recorded
**So that** a reassignment is traceable and nobody has to reconstruct who moved what from a chat.

## Acceptance Criteria

- [ ] **AC8.1** — Given a lead is assigned to a salesperson, when the assignment is stored, then a row is written to `lead_owner_history` naming the lead, the new owner and the moment of the change.
- [ ] **AC8.2** — Given a lead is moved from one salesperson to another, when the move is stored, then a further row is written to `lead_owner_history`, so the lead keeps every owner it has had rather than only the current one.
- [ ] **AC8.3** — Given a lead that has changed owner more than once, when a person within scope reads its history, then the rows are returned in the order the changes happened.
- [ ] **AC8.4** — Given an ownership change is written to history, when the row is read, then the moment of the change is stored in UTC.
- [ ] **AC8.5** — Given an ownership change happened, when the history row is read, then the reason for the change is present. `Blocked: SRS OQ-38` — whether `lead_owner_history` records a reason, and whether the reason is required, is not stated.

## Technical Notes

- SRS-038 (table `lead_owner_history` holds the record of who owned a lead and when it changed) and SRS-097 (key changes — who moved a lead, who overrode a warning — are kept in a history, from §Build item 11). No endpoint for reading the history is named by the brief — SRS OQ-35 / GR-066.
- `aidlc-docs/inception/application-design/erd.md` gives `lead_owner_history` one drawn attribute, `changed_at`, marked `~stored in UTC, shown in Dhaka time`, and relates `leads` to `lead_owner_history` as one lead to many ownership rows. Which parties the row records — from, to, or both — is ERD open question 15 / GR-061.
- `aidlc-docs/epics.md` §E02 "Blocked on" carries `Blocked: SRS OQ-38` — whether `lead_owner_history` records the reason for a change. GR-061 tracks it; which other changes are kept, and for how long, is GR-062.
- ADR 0002 — `changed_at` is stored in UTC, and dates are judged in `Asia/Dhaka`; AC8.4 asserts the storage zone. Whether the display zone equals Dhaka is open — SRS OQ-05 / GR-027.
- ADR 0004 and ADR 0010 — a lead is assigned inside a `SERIALIZABLE` transaction that covers the whole decision including writing the history row, so AC8.1 and AC8.2's row is written in the same transaction as the owner change. A deadlock victim answers 409 and nothing is written. Unit 004-lead-assignment owns that transaction.
- ADR 0003 — "a person within scope" means the per-user and per-manager-team scope, and a history row outside scope answers 404, never 403. ADR 0011 — routes are open until auth connects, so the caller identity comes from an explicit parameter.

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
| A lead is moved to a second owner (AC8.2) | A further row is written; the lead keeps every owner it has had, not only the current one |
| A lead that changed owner more than once is read (AC8.3) | The rows come back in the order the changes happened |
| The reason for the change is read (AC8.5) | Unresolved — `SRS OQ-38` / GR-061; whether the row records a reason, and whether it is required, is not stated |
| The parties the row records are designed (AC8.1) | Unresolved — ERD open question 15 / GR-061; whether it records from, to, or both, is not stated |
| The history row is read outside the caller's scope (AC8.3) | 404, never 403 — the response must not reveal that the record exists |
| The moment of the change is read (AC8.4) | Stored in UTC; the display zone is unresolved — `SRS OQ-05` / GR-027 |

## Out of Scope

- The assignment decision itself — eligibility, the seniority gate, fewest open, the tie-break and the waiting lead belong to unit 004-lead-assignment.
- The per-minute job that moves a lead past its deadline and writes a further history row — story 021 owns it, in unit 004-lead-assignment.
- The lead's stages and the lost reason — stories 006 and 007.
- Whether any other key change is kept in a history, and the retention rule — GR-062.
- The lead-detail surface that shows the history — unit 006-web-and-e2e.

## Proven By

- **QA-37** — AC8.1
- **QA-38** — AC8.2
- **QA-39** — AC8.3
- **QA-40** — AC8.4
- **QA-41** — AC8.5
