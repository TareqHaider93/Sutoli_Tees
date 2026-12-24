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
current_stage: model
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
  - name: model (pass 5, ruling reconciliation)
    completed: '2026-12-23T13:43:19Z'
    artifact: ddd-01-domain-model.md
  - name: design (pass 5, ruling reconciliation)
    completed: '2026-12-23T13:55:00Z'
    artifact: ddd-02-technical-design.md
  - name: adr (pass 5, ruling reconciliation)
    completed: '2026-12-23T13:55:00Z'
    artifact: none
  - name: implement (pass 5, ruling reconciliation)
    completed: '2026-12-23T17:45:02Z'
    artifact: src/api/SutoliTees/
  - name: test (pass 5, ruling reconciliation)
    completed: '2026-12-23T19:02:21Z'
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

- [x] **1. model**: Complete (passes 1–5; latest 2026-12-23T13:43:19Z, ruling reconciliation) → ddd-01-domain-model.md
- [x] **2. design**: Complete (passes 1–5; latest 2026-12-23T13:55:00Z) → ddd-02-technical-design.md
- [x] **3. adr**: Skipped (every pass) - no ADR-worthy decision → adr-{n}-{slug}.md — optional, zero or more
- [x] **4. implement**: Complete (passes 1–5; latest 2026-12-23T17:45:02Z) → src/api/SutoliTees/
- [x] **5. test**: Complete (passes 1–5; latest 2026-12-23T19:02:21Z) → ddd-03-test-report.md — passes 1–4 report runs; **pass 5's tests are written and were not run by the agent**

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
- **Superseded 2026-12-23 (pass 5 reconciliation).** The notes below were written before the rulings
  closed these rows; each now cites the ruling that governs.
- **The shapes `sizes` and `colours` — ruled GR-055:** free text, one required field each, `nvarchar`;
  the server checks presence only. `leads.deadline` is a calendar date judged in Asia/Dhaka
  (GR-031).
- **Who may create a lead — ruled GR-016 (ADR 0013):** `owner`, `sales manager` and `salesperson`
  may; an `operator` is denied 403 (ADR 0018); creating a lead does not make the creator its owner.
  `lead_owner_history` records the new owner and the moment only — no reason column (GR-061, ADR 0020).
- **Legal stage transitions — ruled GR-087 (ADR 0021):** forward only, `new → contacted → quotation
  → won` and any open stage → `lost`; `won` and `lost` are terminal.
- **The lead's money — ruled GR-056 (ADR 0019):** `leads.amount`, nullable while open, required
  before `won` (422 naming `amount`); `decimal(18,2)` (GR-057), displayed as `৳` (GR-058).
  `leads.next_follow_up_date` is a nullable calendar date set by the salesperson (GR-067, ADR 0020).
  The seed is fictional and demo-shaped (ADR 0022).
