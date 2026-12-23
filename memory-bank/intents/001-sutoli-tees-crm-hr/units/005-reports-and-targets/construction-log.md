---
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-23T14:06:08Z'
---

# Construction Log: 005-reports-and-targets

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 005-reports-and-targets | 022, 023, 024 | Vertical slice |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | None | No bolt was split, appended, reordered or rescoped | Construction has not started; the plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 005-reports-and-targets | 022, 023, 024 | in-progress (model written, at checkpoint) | 2026-12-23 |

## Execution History

- **2026-12-23T14:06:08Z**: 005-reports-and-targets started - Stage 1: model (bolt flipped to `in-progress`, `current_stage: model` before stage work). Model stage written: `ddd-01-domain-model.md`; stopped at the human checkpoint. No source code read, analysed or modified; no story file edited.

## Notes

- **Unit 004 must land first.** The report counts leads by owner, and the owner is written inside
  004's `SERIALIZABLE` assignment transaction; an owner that was never written makes the report
  wrong.
- **Every open question on this unit's paths sits on a number a human reads** — the month boundary
  and the `month=` format (SRS OQ-10, OQ-16, BRD OQ-13 / GR-029, GR-030), the first-contact-speed
  unit and start point (SRS OQ-33 / GR-071), where a lead's money amount is recorded (SRS OQ-18 /
  GR-056), which stages count as open (SRS OQ-37 / GR-035), what defines a team (BRD OQ-27 /
  GR-014) and how the employee-record target and the `targets` table reconcile (SRS OQ-20 /
  GR-060). None is a developer's call.
- **The monthly target counts won leads** — the money amount of leads in the `won` stage, in taka.
  Ruled by a human on 2026-12-22, reason in `aidlc-docs/srs.md` §11. There is no orders table.
