---
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-24T00:05:00Z'
---

# Construction Log: 005-reports-and-targets

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 005-reports-and-targets | 022, 023, 024 | Vertical slice |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | None | No bolt was split, appended, reordered or rescoped | The plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 005-reports-and-targets | 022, 023, 024 | in-progress (tests written, not run) | 2026-12-24 |

## Execution History

- **2026-12-23T14:06:08Z**: 005-reports-and-targets started - Stage 1: model (bolt flipped to `in-progress`, `current_stage: model` before stage work). Model stage written: `ddd-01-domain-model.md`; stopped at the human checkpoint. No source code read, analysed or modified; no story file edited.
- **2026-12-23T14:15:26Z**: 005-reports-and-targets stage-complete — design → adr (skipped, no ADR-worthy decision) → implement. Design written: `ddd-02-technical-design.md` (GET /reports/leads?month= and GET /targets/me shapes as proposals; `month=` yyyy-MM optional/default now in Dhaka/422 per ADR 0016; Dhaka month window; left-join counts per salesperson, open = new/contacted/quotation per GR-035; first-contact speed assignment→`first_contacted_at` in ADR 0006 working hours; won revenue sum of `leads.amount` won in the month, decimal(18,2), banker's rounding, `৳` with two decimals per GR-057/GR-058; `targets` table one row per salesperson per month, GUID key, unique (employee_id, month), seed ৳5,00,000 in SeedTargets.cs; scope owner none/manager `manager` column/salesperson 403, /targets/me own record only 404 never 403; both routes reads, no SERIALIZABLE lock; tests one per QA-125…QA-141). Waiting-on-ruling kept: **stage-last-changed moment has no `leads` column (BLOCKS the month filter — no column invented)**, ownerless waiting lead in the report, GR-079 sort/paging remainder, GR-054 remainder; new design-stage questions: seeded target month, AC24.4 test approach, response shapes/money strings, speed precision, 16:00 Dhaka boundary. Human checkpoint reached; stopped. No source code read, analysed or modified; no story file edited.
- **2026-12-24T00:05:00Z**: 005-reports-and-targets stage-complete — test → model (next pass). Implement pass 1 (`src/api/SutoliTees/`: ReportEndpoints GET /reports/leads, TargetEndpoints GET /targets/me, LeadReportReader, FirstContactSpeed, TargetReader, Target, MonthParser, WorkingHours) and test pass 1 (`ddd-03-test-report.md`) recorded. Tests written, not run by the agent (human runs the suite): 20 methods, 28 cases — `TheLeadReportTests` (5, SQLite HTTP), `TheMonthlyTargetTests` (5, SQLite HTTP), `TheDhakaMonthWindowTests` (6 methods incl. a 3-case theory), `TheFirstContactSpeedTextTests` (4 methods incl. a 7-case theory). 16 of 17 criteria have a named test; AC24.4 has no route to test. Story files untouched. Human checkpoint reached; stopped.

## Notes

- **Unit 004 must land first.** The report counts leads by owner, and the owner is written inside
  004's `SERIALIZABLE` assignment transaction; an owner that was never written makes the report
  wrong.
- **Every question on this unit's paths is answered, and each one sits on a number a human reads** —
  the month boundary and the `month=` format (GR-029, GR-030 — ADR 0019 and ADR 0016), the
  first-contact-speed unit and start point (GR-071 — ADR 0019), where a lead's money amount is
  recorded (GR-056 — ADR 0019, `leads.amount`), which stages count as open (GR-035 — ADR 0017),
  what defines a team (GR-014 — ADR 0012) and how the employee-record target and the `targets`
  table reconcile (GR-060 — ADR 0019, the table, no column on `employees`). The `Blocked:` markers
  written before the rulings stay in the story files; only a human lifts one.
- **The monthly target counts won leads** — the money amount of leads in the `won` stage, in taka.
  Ruled by a human on 2026-12-22, reason in `aidlc-docs/srs.md` §11. There is no orders table.
