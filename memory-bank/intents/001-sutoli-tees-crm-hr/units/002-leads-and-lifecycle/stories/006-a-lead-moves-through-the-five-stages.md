---
id: 006-a-lead-moves-through-the-five-stages
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 002-leads-and-lifecycle
implemented: false
---

# Story: 006-a-lead-moves-through-the-five-stages

## User Story

**As a** salesperson
**I want** to move my lead through the stages new, contacted, quotation, won and lost
**So that** the business can tell an open lead from a closed one and I can see where my work stands.

## Acceptance Criteria

- [ ] **AC6.1** — Given a lead exists in stage new, when its owner moves it to contacted, then the lead's stage is contacted.
- [ ] **AC6.2** — Given a lead in stage contacted, when its owner moves it to quotation, then the lead's stage is quotation.
- [ ] **AC6.3** — Given a lead in stage quotation, when its owner moves it to won, then the lead's stage is won.
- [ ] **AC6.4** — Given a lead is submitted with a stage outside new, contacted, quotation, won and lost, when the server checks the input, then the server answers 422 naming the stage field and the stage is unchanged.
- [ ] **AC6.5** — Given a lead is moved to contacted, when the move is stored, then the moment it was first contacted is recorded, so the report can measure how fast it was answered.
- [ ] **AC6.6** — Given a lead is in any stage, when it is read, then it holds exactly one stage and never two.

## Technical Notes

- SRS-003 (a lead has exactly one stage at a time, from new, contacted, quotation, won and lost) and SRS-047 (`PATCH /leads/{id}/stage` moves a lead to a stage of SRS-003). `aidlc-docs/epics.md` §1 states the stage names are exactly those five and that no epic adds one.
- `aidlc-docs/inception/application-design/erd.md` gives `leads.stage` the five values and `leads.first_contacted_at`, marked as "needed by requirement 4". AC6.5 writes that column; the unit and start point of "how fast it was first contacted" is SRS OQ-33 / GR-071.
- `aidlc-docs/epics.md` §E02 "Blocked on" carries `Blocked: SRS OQ-37` — which stages count as open. GR-035 tracks it; the fewest-open count that reads it belongs to unit 004-lead-assignment.
- SRS-089 answers a bad input with 422 naming the bad fields and SRS-088 checks every input on the server; the error body is the typed contract `{"errors":[{field,code,message}]}`. AC6.4 names the stage field and leaves the stage unchanged.
- ADR 0002 — the `first_contacted_at` instant is stored in UTC and judged in `Asia/Dhaka`. ADR 0003 — "its owner" means the per-user scope, and a lead outside the caller's scope answers 404, never 403. ADR 0011 — routes are open until auth connects, so the caller identity comes from an explicit parameter.
- Whether a lead may move backwards, for example quotation to contacted, is GR-087 and is not decided by this story.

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
| A stage outside the five is submitted (AC6.4) | 422 naming the stage field; the stage is unchanged |
| A lead is read in any stage (AC6.6) | It holds exactly one stage and never two |
| The lead moves to contacted (AC6.5) | The moment it was first contacted is recorded; how that speed is measured is unresolved — `SRS OQ-33` / GR-071 |
| A move backwards is attempted, for example quotation to contacted | Unresolved — GR-087; which stage transitions are legal is not stated |
| The definition of an open lead is needed | Unresolved — `SRS OQ-37` / GR-035; which of the five stages count as open is not stated |
| The caller is not the lead's owner (AC6.1, AC6.2, AC6.3) | A lead outside the caller's scope answers 404, never 403; whether a sales manager may move another person's stage is GR-021 |

## Out of Scope

- The reason a lost lead requires — story 007 owns the lost reason and its 422.
- The ownership change and the `lead_owner_history` row — story 008.
- The assignment, the seniority gate and the 2-working-hour clock that moves a lead on — unit 004-lead-assignment.
- The report that counts won, open and lost per salesperson and measures first-contact speed — unit 005-reports-and-targets.
- The lead-detail surface that shows the stage — unit 006-web-and-e2e.

## Proven By

- **QA-27** — AC6.1
- **QA-28** — AC6.2
- **QA-29** — AC6.3
- **QA-30** — AC6.4
- **QA-31** — AC6.5
- **QA-32** — AC6.6
