---
id: 005-a-lead-records-quantity-sizes-colours-and-deadline
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 002-leads-and-lifecycle
implemented: false
---

# Story: 005-a-lead-records-quantity-sizes-colours-and-deadline

## User Story

**As a** salesperson
**I want** the lead to carry the quantity, the sizes, the colours and the deadline the client asked for
**So that** I can work an enquiry that arrived in a chat message I never read.

## Acceptance Criteria

- [ ] **AC5.1** — Given a signed-in person allowed to create a lead, when they submit a lead naming a customer and carrying a quantity, sizes, colours and a deadline, then the lead is stored with all four. `Blocked: SRS OQ-40` — who may create a lead is not stated. `Blocked: SRS OQ-34` — the shape of the sizes and colours fields is not stated, so the server cannot yet validate them.
- [ ] **AC5.2** — Given a lead exists, when it is read, then the quantity, the sizes, the colours and the deadline are returned exactly as saved.
- [ ] **AC5.3** — Given a lead is submitted with no quantity, when the server checks the input, then the server answers 422 naming the quantity field and no lead is stored.
- [ ] **AC5.4** — Given a lead is submitted with no deadline, when the server checks the input, then the server answers 422 naming the deadline field and no lead is stored.
- [ ] **AC5.5** — Given a lead is open, when it is stored, then it carries a next follow-up date. `Blocked: SRS OQ-08` — what a next follow-up date means, who sets it, what its default is and what happens when it passes are not stated.

## Technical Notes

- SRS-002 (a lead records its quantity, its sizes, its colours and its deadline), SRS-037 (table `leads` holds those leads) and SRS-046 (`POST /leads` creates a lead and runs the assignment of SRS-016 to SRS-021).
- `aidlc-docs/inception/application-design/erd.md` draws `leads` with `stage`, `lost_reason`, `quantity`, `sizes`, `colours`, `deadline`, `next_follow_up_date`, `first_contacted_at` and `value`. `sizes` and `colours` carry `~` — their shape is ERD open question 1 / GR-055 — and `deadline` carries `~` — date or date-time is SRS OQ-36 / GR-031. No column type is decided anywhere.
- `aidlc-docs/epics.md` §E02 "Blocked on" carries `Blocked: SRS OQ-34`, `Blocked: SRS OQ-36`, `Blocked: SRS OQ-08`, `Blocked: SRS OQ-40` and `Blocked: SRS OQ-39`. GR-046 asks whether a bound on `quantity` exists at all.
- SRS-089 answers a bad input with 422 naming the bad fields and SRS-088 checks every input on the server; the error body is the typed contract `{"errors":[{field,code,message}]}`. AC5.3 names the quantity field and AC5.4 the deadline field.
- ADR 0002 — timestamps are stored in UTC and dates and deadlines are judged in `Asia/Dhaka`. ADR 0003 — the lead belongs to one owner and a lead outside the caller's scope answers 404, never 403. ADR 0011 — routes are open until auth connects, so the caller identity comes from an explicit parameter.
- `aidlc-docs/inception/application-design/erd.md` records that `leads.value` has no source in brief req 2; where a lead's money amount lives is ERD open question 11 / GR-056.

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
| The quantity is absent (AC5.3) | 422 naming the quantity field; no lead is stored |
| The deadline is absent (AC5.4) | 422 naming the deadline field; no lead is stored |
| The sizes or colours shape is needed (AC5.1) | Unresolved — `SRS OQ-34` / GR-055; one free-text field each, or a list of size-colour pairs with a count per pair, is not stated, so the server cannot yet validate them |
| The deadline's type and judging zone are needed (AC5.1) | Unresolved — `SRS OQ-36` / GR-031; date or date-time, and the zone it is judged in, is not stated |
| The next follow-up date is set on an open lead (AC5.5) | Unresolved — `SRS OQ-08` / GR-067; what it means, who sets it, its default and what happens when it passes are not stated |
| A quantity bound is applied | Unresolved — `SRS OQ-39` / GR-046; the brief states 100 to 500 pieces as typical and 100 as the seniority threshold, and no bound |

## Out of Scope

- Who may create a lead, and whether a salesperson may create one assigned to someone else — GR-016, and the route-level role check belongs to unit 001-access-and-reference.
- The assignment that `POST /leads` runs — eligibility, the seniority gate, fewest open, the tie-break, the waiting lead and the lock belong to unit 004-lead-assignment.
- The five stages, the lost reason and the ownership history — stories 006, 007 and 008.
- Bangla round-trip of the names on the lead — story 009.
- The quotation and lead editor surface — unit 006-web-and-e2e.

## Proven By

- **QA-22** — AC5.1
- **QA-23** — AC5.2
- **QA-24** — AC5.3
- **QA-25** — AC5.4
- **QA-26** — AC5.5
