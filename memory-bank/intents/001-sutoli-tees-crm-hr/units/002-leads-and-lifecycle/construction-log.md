---
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-23T19:02:21Z'
---

# Construction Log: Leads and Lifecycle

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 002-leads-and-lifecycle | 005, 006, 007, 008, 009 | feature |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | Plan recorded | No bolt was split, appended, reordered or rescoped | The plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 002-leads-and-lifecycle | 005, 006, 007, 008, 009 | in-progress | 2026-12-23 |

## Execution History

- **2026-12-23T09:42:05Z**: 002-leads-and-lifecycle started - Stage 1: model. Pass 1 is story 005, with story 004's scope and
  404 rule (bolt 001) built into `LeadRepository`. **Accepted exception (Kashfia, 2026-12-23):** bolt 002
  requires bolt 001, which is not complete (story 002 waits on ADR 0011, story 004 on rulings). Built
  at domain and repository level, no endpoint: `POST /leads` needs bolt 004's assignment.
- **2026-12-23T09:45:19Z**: 002-leads-and-lifecycle stage-complete - model -> design
- **2026-12-23T09:46:48Z**: 002-leads-and-lifecycle stage-complete - design -> adr (skipped, no ADR needed) -> implement.
  Rulings recorded: GR-031, GR-055 answered; GR-079 page size answered, sort still open.
- **2026-12-23T09:50:54Z**: 002-leads-and-lifecycle stage-complete - implement -> test. Reused the scaffold's
  `PageQuery` (clamps out-of-range values) by ruling, instead of a new refusing type.
- **2026-12-23T09:52:01Z**: 002-leads-and-lifecycle pass 1 test stage complete (story 005 and story 004). Unit 39/39;
  API 3 new pass on SQLite, 1 SQL Server test skipped locally. Bolt stays in progress: stories 006-009 remain.
- **2026-12-23T09:56:55Z**: 002-leads-and-lifecycle pass 2 started (story 006) - Stage 1: model.
- **2026-12-23T09:59:41Z**: 002-leads-and-lifecycle pass 2 stage-complete - model -> design. Story 007 added to the
  pass at the model checkpoint (Kashfia), so no commit allows a lost lead without a reason.
- **2026-12-23T10:00:49Z**: 002-leads-and-lifecycle pass 2 stage-complete - design -> adr (skipped) -> implement.
- **2026-12-23T10:15:09Z**: 002-leads-and-lifecycle pass 2 stage-complete - implement -> test. First endpoint,
  `PATCH /leads/{id}/stage`. Scaffold `SqliteApiFactory` fixed; OpenAPI document left to Tareq.
- **2026-12-23T10:16:47Z**: 002-leads-and-lifecycle pass 2 test stage complete (stories 006, 007). Unit 50/50; API
  5 new pass on SQLite. Bolt stays in progress: stories 008 and 009 remain.
- **2026-12-23T10:19:03Z**: 002-leads-and-lifecycle pass 3 started (story 008) - Stage 1: model.
- **2026-12-23T10:20:34Z**: 002-leads-and-lifecycle pass 3 stage-complete - model -> design.
- **2026-12-23T10:21:33Z**: 002-leads-and-lifecycle pass 3 stage-complete - design -> adr (skipped) -> implement.
- **2026-12-23T10:24:12Z**: 002-leads-and-lifecycle pass 3 stage-complete - implement -> test.
- **2026-12-23T10:25:55Z**: 002-leads-and-lifecycle pass 3 test stage complete (story 008). Unit 54/54; API 2 new
  pass on SQLite. AC8.5 blocked (SRS OQ-38). Bolt stays in progress: story 009 remains.
- **2026-12-23T10:28:25Z**: 002-leads-and-lifecycle pass 4 started (story 009) - Stage 1: model.
- **2026-12-23T10:30:24Z**: 002-leads-and-lifecycle pass 4 stage-complete - model -> design. Rulings (Kashfia): a
  person sees a customer through the leads they own; English search ignores case.
- **2026-12-23T10:33:09Z**: 002-leads-and-lifecycle pass 4 stage-complete - design -> adr (skipped) -> implement.
- **2026-12-23T10:36:12Z**: 002-leads-and-lifecycle pass 4 stage-complete - implement -> test. Collation migration
  written by hand (Latin1_General_100_CI_AS on customers.name), unverified until CI.
- **2026-12-23T10:37:47Z**: 002-leads-and-lifecycle pass 4 test stage complete (story 009). 2 new pass on SQLite;
  3 SQL Server tests skipped locally. AC9.5 blocked (SRS OQ-29). All five stories have had a pass.
- **2026-12-23T13:43:19Z**: 002-leads-and-lifecycle pass 5 started - Stage 1: model (documentation-only ruling
  reconciliation; no source read or changed). AC5.1 unblocked by ADR 0013 (GR-016) and GR-055; AC5.5 by ADR 0020
  (GR-067); AC8.5 by ADR 0020 (GR-061: new owner and moment only, no reason column); AC9.5 by ADR 0021 (GR-068:
  printing is the browser's print). Superseded design statements recorded: GR-087 forward-only stages (ADR 0021),
  GR-056 `leads.amount` nullable open / required before `won` (ADR 0019), GR-021 manager may move a stage (ADR 0013),
  GR-013/GR-014 scope (ADR 0012). Bolt moved to `current_stage: design`; stops at the human checkpoint.
- **2026-12-23T13:55:00Z**: 002-leads-and-lifecycle pass 5 stage-complete - design -> adr (skipped, no ADR needed)
  -> implement. Design updated in place to the rulings: forward-only `MoveTo` with terminal `won`/`lost`, 422
  `amount` on a `won` move, 422 `stage` on a backward move, `leads.amount` and `leads.next_follow_up_date`, nullable
  `owner_id`, `ck_leads_quantity`/`ck_leads_amount`, three-branch `VisibleTo`, 403 for an operator, and no history or
  notice write in `MoveTo`. `next_follow_up_date` has no ruled route that writes it — recorded as open.
- **2026-12-23T17:45:02Z**: 002-leads-and-lifecycle pass 5 stage-complete - implement -> test. Finished the half-written migration `20261223143000_AddLeadAmountAndFollowUp` (`.cs` written by hand, Designer header/tail repaired, snapshot matches the EF model), rewrote `a_lead_that_is_not_lost_carries_no_reason` as `a_closed_lead_refuses_every_move` per ADR 0021 (GR-087), updated the stage tests to forward-only moves and added the amount/follow-up/role/constraint tests the design lists; `guard-scope --all` 327 files no drift and `--selftest` 21 cases pass; no `stage_changed_at` column exists in the design — reported as a blocker, not invented. Human runs `make test-unit`, `make test-api`, `make lint-api`.
- **2026-12-23T19:02:21Z**: 002-leads-and-lifecycle pass 5 test stage complete (ruling reconciliation). Inventoried the 13 pass 5 tests already committed at implement (`0101e77`) against the design's test table; added one missing SQL Server test (`a_stored_lead_reads_back_with_no_follow_up_date`, AC5.5 / GR-067); recorded the design's scope test under its committed name (`a_salesperson_sees_every_lead_of_their_own_and_a_manager_sees_the_team`), AC8.5 proven by structure (no reason column, GR-061), AC9.5 has no server rule (GR-068); `POST /leads` creator check has no route yet. Bolt advanced to `current_stage: model` (all five stories have had a pass). Tests written, not run by the agent — human runs `make test-unit`, `make test-api`, `make lint-api`; stops at the human checkpoint.

## Notes

- **Unit 001-access-and-reference must land first.** A lead names a customer and belongs to an
  owner, and the scope filter, the 404 rule and the typed error contract all come from that unit.
- **The five questions behind this unit's `Blocked:` markers are answered.** SRS OQ-40 (AC5.1, who
  may create a lead — ADR 0013), SRS OQ-34 (AC5.1, the column design — ADR 0015 and ADR 0025),
  SRS OQ-08 (AC5.5, the follow-up date — ADR 0020), SRS OQ-38 (AC8.5, no reason column — ADR 0020)
  and SRS OQ-29 (AC9.5, the scope of Bangla — ADR 0021) were all ruled on 2026-12-23. The markers
  stay in the story files; only a human lifts one.
- **The assignment transaction belongs to unit 004-lead-assignment.** `POST /leads` runs the
  assignment of SRS-016 to SRS-021 and every ownership change appends its `lead_owner_history` row
  inside the same `SERIALIZABLE` transaction — ADR 0004, ADR 0010. This unit writes the row and
  does not own the lock. The six rows that used to block unit 004 — GR-027, GR-036, GR-037, GR-038,
  GR-049 and GR-053 — were all answered on 2026-12-23, in ADR 0016, ADR 0017 and ADR 0020.
