---
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-24T00:05:00Z'
---

# Construction Log: lead-assignment

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 004-lead-assignment | 015, 016, 017, 018, 019, 020, 021 | Vertical slice |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | None | No bolt was split, appended, reordered or rescoped | Construction has not started; the plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 004-lead-assignment | 015, 016, 017, 018, 019, 020, 021 | in-progress (tests written, not run) | 2026-12-24 |

## Execution History

- **2026-12-23T13:58:00Z**: 004-lead-assignment started - Stage 1: model (bolt flipped to `in-progress`, `current_stage: model` before stage work). Model stage written: `ddd-01-domain-model.md`; stopped at the human checkpoint. No source code read, analysed or modified; no story file edited.
- **2026-12-23T14:05:00Z**: 004-lead-assignment stage-complete — design → adr (skipped, no ADR-worthy decision) → implement. Design written: `ddd-02-technical-design.md` (AssignmentService, EligibilityQuery, Ranking, WorkClock, NoticeWriter, AssignmentJob; the SERIALIZABLE transaction boundary with lead-first write, notice after commit, 1205 → 409; API surface changes to POST /leads, GET /leads, PATCH /leads/{id}/stage and the absent notifications route; ADR 0012/0013 scope; ADR 0020 notice shape; Dhaka shift-hours clock; unlimited moves; one-minute PeriodicTimer and idempotency; SQLite CRUD vs SQL Server lock tests). Waiting-on-ruling kept: 16:00 Dhaka shift boundary, GR-054 remainder, notice wording; new design-stage questions: notification read path, waiting-lead visibility for a manager. Human checkpoint reached; stopped. No source code read, analysed or modified; no story file edited.
- **2026-12-24T00:05:00Z**: 004-lead-assignment stage-complete — test → model (next pass). Implement pass 1 (`src/api/SutoliTees/`: AssignmentService, EligibilityQuery, Ranking, AtWorkRule, NoticeWriter, LeadDeadlineDuties/LeadDeadlineJob, Lead endpoints with GET /leads, notifications and targets tables, ADR 0025 lead moments) and test pass 1 (`ddd-03-test-report.md`) recorded. Tests written, not run by the agent (human runs the suite): 46 methods — `AssigningANewLeadTests` (15), `CreatingALeadTests` (6), `ListingLeadsTests` (9), `ReleasingWaitingLeadsTests` (2), `AnIneligibleCheckInLeavesTheLeadWaitingTests` (1), `ThePerMinuteJobTests` (6) on SQLite, and `TheTwoWorkingHourClockTests` (7) unit. 42 of 48 criteria have a named test; AC19.1–AC19.6 and AC21.6 (SQL Server lock tests) are not written; AC21.1/AC21.8 are code-read only; AC17.7 has no direct test. Story files untouched. Human checkpoint reached; stopped.

## Notes

- **This unit is the critical path and it is blocked.** Six gap-register ids sit on its paths —
  **GR-027** (whether the shift times are Dhaka wall-clock or UTC instants), **GR-036** (whether the
  2-working-hour clock starts at creation or at assignment), **GR-037** (what "next eligible" means
  when the next candidate is also unavailable), **GR-038** (whether reassignment repeats
  indefinitely), **GR-049** (the status code when nobody eligible is checked in) and **GR-053** (the
  in-app notice mechanism). They are carried as `Blocked:` markers on the criteria that need them and
  tracked in `aidlc-docs/gap-register.md`. **No developer may resolve one**; each waits for a human
  ruling.
- **Units 002 and 003 must land first.** Eligibility reads `roster_entries`, `attendance`,
  `leave_requests` and `shifts` from unit 003, and the lead and its ownership history from unit 002.
- **SRS OQ-14 / GR-048 is answered.** ADR 0010 ruled the lock as one `SERIALIZABLE` transaction on
  2026-12-22; the per-minute job's trigger is still open (GR-009, GR-008).
- **Story 019's tests must run against real SQL Server.** SQLite serialises writes, so a concurrency
  test on SQLite passes with no lock at all.
