---
id: 003-a-salesperson-reads-a-customers-history
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 001-access-and-reference
implemented: false
---

# Story: 003-a-salesperson-reads-a-customers-history

## User Story

**As a** salesperson
**I want** to see what was quoted and done for a customer before
**So that** I answer a company that wants 100 to 500 tees in mixed sizes and colours from the record instead of from memory or a group chat.

## Acceptance Criteria

- [ ] **AC3.1** — Given the owner is signed in, when they create a customer, then a customer record is stored and can be read back.
- [ ] **AC3.2** — Given a customer record exists and at least one lead names that customer, when a person within scope opens the customer, then that customer's history is shown alongside the customer. `Blocked: BRD OQ-37` — what "history" contains is not stated: leads, quotations, a contact log, notes, or something else.
- [ ] **AC3.3** — Given a customer has more than one lead, when the history is read, then every lead of that customer appears in it, not only the most recent one.
- [ ] **AC3.4** — Given a customer record exists, when it is read, then the name is returned exactly as saved, whether it was written in Bangla or in English.

## Technical Notes

- SRS-001 (the system stores customers and shows each customer's history) and SRS-036 (table `customers` holds those records). `aidlc-docs/inception/application-design/erd.md` gives `customers` one attribute, `name`, marked `~Bangla and English, both accepted`; whether a customer needs anything beyond a name is ERD open question 12 / GR-063.
- `aidlc-docs/epics.md` §E01 "Blocked on" carries `Blocked: BRD OQ-37` (what a customer's history contains) and `Blocked: SRS OQ-35` (no endpoint for customers appears in the brief's endpoint list). GR-063 and GR-066 track both.
- ADR 0003 — "a person within scope" means the per-user and per-manager-team scope, applied in the data-access layer; a customer outside scope answers 404, never 403.
- ADR 0011 — routes are open and answer without a token until auth connects, so the caller identity comes from an explicit parameter, never a token claim.
- SRS-065 makes names work in Bangla as well as English, saving through printing; AC3.4's round-trip is the unit-level proof. SRS-096 keeps logs free of personal data, so a customer name is never logged.
- `aidlc-docs/epics.md` §E02 notes that a lead cannot exist without a customer to hang it on, so the `customers` → `leads` relationship is one customer to many leads.

## Dependencies

### Requires
- — none

### Enables
- 002-leads-and-lifecycle
- 004-lead-assignment
- 005-reports-and-targets
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A customer has more than one lead (AC3.3) | Every lead of that customer appears in the history, not only the most recent one |
| The name was written in Bangla (AC3.4) | Returned exactly as saved, character for character |
| A person outside the customer's scope opens it (AC3.2) | 404, never 403 — the response must not reveal that the record exists |
| The history's contents are designed (AC3.2) | Unresolved — `BRD OQ-37` / GR-063; leads, quotations, a contact log, notes or something else is not stated |
| A customer endpoint is needed (AC3.1) | Unresolved — `SRS OQ-35` / GR-066; the brief's key-endpoint table names none for customers |
| A customer carries no lead yet (AC3.2) | The history is empty and the customer is still readable; AC3.2 names "at least one lead" as the precondition for a history |

## Out of Scope

- The lead itself — its quantity, sizes, colours, deadline, stage and lost reason belong to unit 002-leads-and-lifecycle.
- Which stages a lead may hold and which of them count as open — stories 006 and 007, and GR-035.
- The per-user and per-manager-team scope rule and the 404 answer — story 004 owns them.
- Whether a customer gets a screen of its own or appears only inside a lead — GR-065, and the surface itself belongs to unit 006-web-and-e2e.
- The seed customers and their volumes — the unit's seed deliverable; the volumes are GR-078.

## Proven By

- **QA-13** — AC3.1
- **QA-14** — AC3.2
- **QA-15** — AC3.3
- **QA-16** — AC3.4
