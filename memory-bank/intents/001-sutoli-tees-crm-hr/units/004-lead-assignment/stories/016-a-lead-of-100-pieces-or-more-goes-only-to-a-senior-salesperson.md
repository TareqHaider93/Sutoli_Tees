---
id: 016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 004-lead-assignment
implemented: false
---

# Story: 016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson

## User Story

**As a** the owner
**I want** a lead of 100 pieces or more to go only to a senior salesperson
**So that** the business's biggest orders — the 100 to 500 piece company orders — are handled by the people who can handle them.

## Acceptance Criteria

- [ ] **AC16.1** — Given a lead with a quantity of 100 pieces or more arrives and a senior salesperson is eligible, when the lead is assigned, then the owner of the lead is a senior salesperson.
- [ ] **AC16.2** — Given a lead with a quantity of 100 pieces arrives and a junior salesperson is eligible but no senior salesperson is, when the lead is assigned, then the lead is not given to the junior salesperson.
- [ ] **AC16.3** — Given a lead with a quantity of 99 pieces arrives and a junior salesperson is eligible, when the lead is assigned, then the junior salesperson may receive it, because the gate applies from 100 pieces.
- [ ] **AC16.4** — Given a lead with a quantity of 100 pieces or more arrives and the only eligible salesperson is junior, when the lead is handled, then the lead waits rather than being assigned to an ineligible person.
- [ ] **AC16.5** — Given a lead with a quantity of 100 pieces or more arrives, when seniority is read, then the seniority value used for the gate is the one held on the employee record. `Blocked: SRS OQ-28` — what makes a salesperson senior, a flag, a role or a seniority field, is not stated.

## Technical Notes

- SRS-017 — a lead of 100 pieces or more is assigned only to a senior salesperson; its verification method is `unit`.
- ADR 0005 — the seniority gate is a filter on top of the eligibility query, not a preference: 100 pieces or more goes *only* to a senior salesperson. A junior salesperson is never a fallback for a gated lead.
- `aidlc-docs/inception/application-design/uml.md` §4 — the flowchart branches on "Is quantity 100 pieces or more?" before the eligibility question, so the gate is applied first; two of the five sales staff are senior.
- `aidlc-docs/inception/application-design/sequence.md` — the request flow keeps only senior salespeople when the quantity is 100 pieces or more, and keeps every eligible salesperson otherwise; the gate runs inside the `SERIALIZABLE` transaction of ADR 0010.
- `aidlc-docs/inception/application-design/erd.md` — the gate reads `employees.seniority` (drawn as `~senior or not; values not enumerated`) and `leads.quantity` (`pending_type quantity "pieces"`). No source fixes the shape of `seniority` — SRS OQ-28 / GR-023; which two of the five salespeople are senior is GR-024.
- ERD open question 5 / GR-047 — whether the 100-piece threshold is applied to `leads.quantity` as a whole or to a per-size or per-colour total is unresolved, and the demo's own 300-piece order split into size lines depends on it.
- ADR 0010 — a gated lead whose only candidates are junior takes the same waiting path as any lead with nobody eligible, inside the same `SERIALIZABLE` transaction; the notice is written after the commit. ADR 0005 — a waiting lead is never assigned to an ineligible person.
- ADR 0003 — a record outside scope answers 404, never 403. ADR 0011 — every route answers without a token until auth connects, so the caller identity is an explicit parameter.

## Dependencies

### Requires
- 002-leads-and-lifecycle
- 003-shifts-roster-leave-attendance

### Enables
- 005-reports-and-targets
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A 100-piece lead with no eligible senior (AC16.2, AC16.4) | The lead is not given to the junior salesperson; it waits rather than being assigned to an ineligible person |
| A 99-piece lead with an eligible junior (AC16.3) | The junior may receive it — the gate applies from 100 pieces |
| What makes a salesperson senior (AC16.5) | Unresolved — `SRS OQ-28` / GR-023; whether it is a flag, a role or a seniority field, and whether it applies to operators, is not stated |
| The threshold's input (AC16.1) | Unresolved — ERD open question 5 / GR-047; whether `leads.quantity` is read whole or per-size or per-colour is not stated |
| The gate meets the ranking (AC16.1) | The gate filters the candidates; the fewest-open rule of story 017 then ranks what is left — the gate is never a preference |
| A waiting gated lead (AC16.4) | Unresolved — `SRS OQ-13` / GR-049; what `POST /leads` answers when the lead must wait is not stated |

## Out of Scope

- The three eligibility conditions themselves — story 015.
- The fewest-open ranking, the longest-wait tie-break and the notice — story 017.
- The waiting lead's release at the next check-in and the manager notice — story 018.
- `leads.quantity` itself, and its shape — unit 002-leads-and-lifecycle.
- The employee record and the seniority value the gate reads — unit 001-access-and-reference.

## Proven By

- **QA-84** — AC16.1
- **QA-85** — AC16.2
- **QA-86** — AC16.3
- **QA-87** — AC16.4
- **QA-88** — AC16.5
