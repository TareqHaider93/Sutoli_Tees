---
id: 002-leads-and-lifecycle
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
type: ddd-construction-bolt
status: in-progress
stories:
  - 005-a-lead-records-quantity-sizes-colours-and-deadline
  - 006-a-lead-moves-through-the-five-stages
  - 007-a-lead-cannot-be-lost-without-a-reason
  - 008-every-ownership-change-is-kept-in-history
  - 009-a-bangla-name-saves-searches-and-prints
created: '2026-12-22T00:00:00Z'
started: '2026-12-23T09:42:05Z'
completed: null
current_stage: test
stages_completed:
  - name: model
    completed: '2026-12-23T09:45:19Z'
    artifact: ddd-01-domain-model.md
  - name: design
    completed: '2026-12-23T09:46:48Z'
    artifact: ddd-02-technical-design.md
  - name: adr
    completed: '2026-12-23T09:46:48Z'
    artifact: none
  - name: implement
    completed: '2026-12-23T09:50:54Z'
    artifact: src/api/SutoliTees/
  - name: test
    completed: '2026-12-23T09:52:01Z'
    artifact: ddd-03-test-report.md
  - name: model (pass 2, stories 006 and 007)
    completed: '2026-12-23T09:59:41Z'
    artifact: ddd-01-domain-model.md
  - name: design (pass 2, stories 006 and 007)
    completed: '2026-12-23T10:00:49Z'
    artifact: ddd-02-technical-design.md
  - name: adr (pass 2, stories 006 and 007)
    completed: '2026-12-23T10:00:49Z'
    artifact: none
  - name: implement (pass 2, stories 006 and 007)
    completed: '2026-12-23T10:15:09Z'
    artifact: src/api/SutoliTees/
  - name: test (pass 2, stories 006 and 007)
    completed: '2026-12-23T10:16:47Z'
    artifact: ddd-03-test-report.md
  - name: model (pass 3, story 008)
    completed: '2026-12-23T10:20:34Z'
    artifact: ddd-01-domain-model.md
  - name: design (pass 3, story 008)
    completed: '2026-12-23T10:21:33Z'
    artifact: ddd-02-technical-design.md
  - name: adr (pass 3, story 008)
    completed: '2026-12-23T10:21:33Z'
    artifact: none
  - name: implement (pass 3, story 008)
    completed: '2026-12-23T10:24:12Z'
    artifact: src/api/SutoliTees/
  - name: test (pass 3, story 008)
    completed: '2026-12-23T10:25:55Z'
    artifact: ddd-03-test-report.md
  - name: model (pass 4, story 009)
    completed: '2026-12-23T10:30:24Z'
    artifact: ddd-01-domain-model.md
  - name: design (pass 4, story 009)
    completed: '2026-12-23T10:33:09Z'
    artifact: ddd-02-technical-design.md
  - name: adr (pass 4, story 009)
    completed: '2026-12-23T10:33:09Z'
    artifact: none
  - name: implement (pass 4, story 009)
    completed: '2026-12-23T10:36:12Z'
    artifact: src/api/SutoliTees/
  - name: test (pass 4, story 009)
    completed: '2026-12-23T10:37:47Z'
    artifact: ddd-03-test-report.md
requires_bolts:
  - 001-access-and-reference
enables_bolts:
  - 004-lead-assignment
  - 005-reports-and-targets
  - 006-web-and-e2e
requires_units:
  - 001-access-and-reference
blocks: true
complexity:
  avg_complexity: 3
  avg_uncertainty: 2
  max_dependencies: 2
  testing_scope: 3
---

# Bolt: 002-leads-and-lifecycle

## Overview

The object everything else operates on. A lead carries the quantity, the sizes, the colours and the
deadline the client asked for; it moves through exactly the five stages `new`, `contacted`,
`quotation`, `won`, `lost`; a lost lead carries a reason and no other stage requires one; and every
ownership change appends a row to `lead_owner_history` rather than overwriting the owner.

Two of the ten tables the brief names: `leads` and `lead_owner_history`. No eleventh.

## Objective

Deliver the lead and its lifecycle — the fields, the five stages, the lost reason, the
first-contacted moment that requirement 4's speed figure reads, the ownership history, and the Bangla
round-trip from saving through printing — read through the scope filter and the 404 rule bolt 001
delivers.

## Stories Included

- **005-a-lead-records-quantity-sizes-colours-and-deadline**: A lead records the quantity, sizes, colours and deadline the client asked for (Must)
- **006-a-lead-moves-through-the-five-stages**: A lead moves through new, contacted, quotation, won and lost (Must)
- **007-a-lead-cannot-be-lost-without-a-reason**: A lead cannot be lost without a reason (Must)
- **008-every-ownership-change-is-kept-in-history**: Every ownership change is kept in the lead's history (Must)
- **009-a-bangla-name-saves-searches-and-prints**: A name written in Bangla saves, searches and prints unchanged (Must)

## Bolt Type

**Type**: DDD Construction Bolt
**Definition**: `.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`

## Stages

- [ ] **1. model**: Not started → ddd-01-domain-model.md
- [ ] **2. design**: Not started → ddd-02-technical-design.md
- [ ] **3. adr**: Not started → adr-{n}-{slug}.md — optional, zero or more
- [ ] **4. implement**: Not started → src/api/
- [ ] **5. test**: Not started → ddd-03-test-report.md

## Dependencies

### Requires

- **001-access-and-reference** — a lead names a customer, belongs to an owner, and is read through
  the scope filter and the 404 rule that bolt delivers, with the typed error contract it answers with

### Enables

- **004-lead-assignment** — the `leads` row being routed, its `stage` and `quantity`, and the
  `lead_owner_history` row every ownership change appends. This bolt writes the row; bolt 004 owns
  the `SERIALIZABLE` transaction around it
- **005-reports-and-targets** — the report counts won, open and lost leads per salesperson and
  measures `first_contacted_at`
- **006-web-and-e2e** — the lead list, the lead detail and the quotation and lead editor surfaces

## Success Criteria

- [ ] All five stories implemented
- [ ] All acceptance criteria met, with one test each named after the criterion it proves
- [ ] All tests passing
- [ ] Code reviewed
- [ ] The OpenAPI document regenerated and committed
- [ ] The migration and the seed committed

## Notes

- **The transaction belongs to bolt 004, not to this one.** `POST /leads` runs the assignment of
  SRS-016 to SRS-021, and every ownership change writes its history row inside that same
  `SERIALIZABLE` transaction — ADR 0004 and ADR 0010. This bolt writes the row; bolt 004 owns the
  transaction around it. Two implementations of the same path would drift.
- **The shapes the server must validate are not stated.** `leads.sizes` and `leads.colours` are
  marked `~shape not stated in the brief` in the ERD, so the server cannot yet validate them
  (ERD open question 1, SRS OQ-34). `leads.deadline` is a date or a date-time — not stated.
- **Who may create a lead is not stated** — SRS OQ-40 / GR-016. So is whether `lead_owner_history`
  records a reason for the change, and whether it is required (SRS OQ-38, ERD open question 15).
- **Which stage transitions are legal is GR-087.** The five stages are named and `won` and `lost`
  are terminal in `uml.md`; the full legal-transition set is not decided anywhere.
- **`leads.value` is where requirement 12's money would live, and it is open.** Where a lead's money
  amount is recorded is GR-018 (ERD open question 11), the numeric type is GR-057, and the sign form
  is GR-058. This bolt must not invent a money column.
