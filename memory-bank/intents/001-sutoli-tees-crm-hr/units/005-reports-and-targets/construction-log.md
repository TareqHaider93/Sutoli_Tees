---
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-24T00:00:00Z'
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
| 2026-12-24 | None | No bolt was split, appended, reordered or rescoped | The model stage followed the plan as written; the eight rulings of 2026-12-23 that sat on this unit's paths were already in the register, so no scope changed | Rakibul, developer, 2026-12-24 |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 005-reports-and-targets | 022, 023, 024 | see `bolt.md` | — |

The bolt's `status`, `started`, `current_stage` and `stages_completed`, and its stories' `status` and
`implemented`, are written by `node .specsmd/aidlc/scripts/bolt-complete.cjs` and by no hand.
`.specsmd/` is gitignored and is not in this repository, so the script cannot be run here and those
fields still read `planned`. The work below is what exists; the status fields do not yet say so.

## Execution History

| Date | Stage | What happened |
|---|---|---|
| 2026-12-24 | model | `ddd-01-domain-model.md` written from the ERD and the rulings of 2026-12-22 and 2026-12-23. It states the four value objects, the two repository interfaces and the invariants, and names the three things it cannot state rather than answering one |
| 2026-12-24 | checkpoint | **Stopped at the stage gate.** Stage 2 (`design`) has not started and must not start until a human accepts this one |

Bolt 005 started before bolts 002 and 004 were `complete`, by the ruling of 2026-12-24 recorded in
`ddd-01-domain-model.md` §"Why this stage may run", which supersedes
`docs/work-distribution.md:58` for this bolt.

## Notes

- **Unit 004 still has not landed.** The report counts leads by owner, and the owner is written
  inside 004's `SERIALIZABLE` assignment transaction; an owner that was never written makes the
  report wrong. The 2026-12-24 ruling opens the model and design stages, not the acceptance of a
  report built on owners that assignment never wrote.
- **Eight of the questions that sat on this unit's paths are answered** — GR-029, GR-030, GR-035,
  GR-056, GR-057, GR-058, GR-060 and GR-071, each by a ruling of 2026-12-23 recorded in
  `aidlc-docs/gap-register.md`. GR-014 (what defines a team) and GR-012 (which roles may read the
  report) are not, and AC22.3 and AC22.4 stay blocked.
- **Two instants the model needs do not exist.** GR-071 measures first-contact speed from the lead's
  creation and GR-029 counts a lead in the month it was won, and the `leads` table holds neither
  instant. Both are asks on Kashfia's `Domain/Leads/Lead.cs` and
  `Data/Configurations/LeadConfiguration.cs`, the same two files GR-056's `leads.value` column needs.
- **The monthly target counts won leads** — the money amount of leads in the `won` stage, in taka.
  Ruled by a human on 2026-12-22, reason in `aidlc-docs/srs.md` §11. There is no orders table.
