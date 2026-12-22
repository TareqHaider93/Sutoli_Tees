---
id: 024-won-revenue-against-the-monthly-target-in-taka
unit: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 005-reports-and-targets
implemented: false
---

# Story: 024-won-revenue-against-the-monthly-target-in-taka

## User Story

**As a** salesperson
**I want** see my won revenue against my monthly target at any time
**So that** I know how far I am from it without asking anyone and without a spreadsheet.

## Acceptance Criteria

- [ ] **AC24.1** — Given a salesperson has a monthly target on their employee record, when they read their own target, then the target is returned for the current month. `Blocked: SRS OQ-20` — how "a monthly target on their employee record" and the tech-spec `targets` table reconcile is not stated.
- [ ] **AC24.2** — Given a salesperson has leads in stage won, when they read their own target view, then their won revenue against the target is returned.
- [ ] **AC24.3** — Given a salesperson has no target set, when they read their own target view, then the view states that no target is set rather than showing a misleading zero.
- [ ] **AC24.4** — Given a salesperson reads their own target view, when they ask for a colleague's target or revenue, then the server answers 404.
- [ ] **AC24.5** — Given an amount is shown anywhere in the app or the report, when it is rendered, then it is in taka (BDT) and carries its sign, and no amount is rendered without one. `Blocked: BRD OQ-38` — whether the sign is the letters BDT, a currency symbol or both is not stated. `Blocked: SRS OQ-24` — the numeric type and the rounding rule for money are not stated.
- [ ] **AC24.6** — Given won revenue is computed, when the figure is produced, then it is the sum the team chose to count. `Blocked: SRS OQ-18` — where a lead's money amount is recorded is not stated; brief requirement 2 lists quantity, sizes, colours and deadline and no amount. The brief's "You decide" item is **answered**: a human ruled on 2026-12-22 that the target counts **won leads**, not confirmed orders — the choice and its reason are in `aidlc-docs/srs.md` §11, closing BRD OQ-36 and GR-072.
- [ ] **AC24.7** — Given a salesperson's target is read, when the month is determined, then it follows the system's month boundary. `Blocked: SRS OQ-10` — the month boundary for the report and for the target is not stated.

## Technical Notes

- SRS-029 (monthly target on the employee record), SRS-030 (won revenue against it, at any time), SRS-044 (table `targets`), SRS-054 (`GET /targets/me`) and SRS-070 (money in taka, shown with its sign).
- The monthly target counts **won leads** — the money amount of leads in the `won` stage. A human ruled it on 2026-12-22; the choice and its reason are in `aidlc-docs/srs.md` §11, which closes BRD OQ-36 and GR-072. The source criterion text was corrected to say so.
- There is **no orders table**. The ten tables are `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`, `roster_entries`, `leave_requests`, `attendance`, `targets`, `notifications`; do not add an eleventh.
- ADR 0007 — money is in taka (BDT) and is shown with its sign; the numeric type and the rounding rule are explicitly left undecided — SRS OQ-24 / GR-057. Which sign is shown is open — BRD OQ-38.
- Where a lead's money amount is recorded is open — SRS OQ-18 / GR-056; the ERD draws `leads.value` with its shape marked open. The ERD gives `targets` the attributes `month` and `amount`, and SRS OQ-20 / GR-060 leaves the `employees` column against `targets` row question open.
- ADR 0002 — a target month is a Dhaka-time month; the boundary itself is open — SRS OQ-10, BRD OQ-13 / GR-029, GR-030. ADR 0003 — a colleague's target or revenue answers 404, never 403.

## Dependencies

### Requires
- 002-leads-and-lifecycle
- 004-lead-assignment

### Enables
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| No target is set (AC24.3) | The view states that no target is set, never a misleading zero |
| A colleague's target or revenue is requested (AC24.4) | 404, never 403 — the response must not reveal that the record exists |
| The money type and the rounding rule (AC24.5) | Unresolved — `SRS OQ-24` / GR-057; ADR 0007 fixes the currency and the sign and decides neither |
| Which sign is rendered (AC24.5) | Unresolved — `BRD OQ-38`; the letters BDT, a currency symbol or both is not stated |
| Where a lead's money amount lives (AC24.6) | Unresolved — `SRS OQ-18` / GR-056; brief requirement 2 names no amount column |
| The target month boundary (AC24.7) | Unresolved — `SRS OQ-10` / `BRD OQ-13` / GR-029; the boundary and the `month=` format are not stated |

## Out of Scope

- The won, open and lost counts and the first-contact speed — stories 022 and 023 own them.
- The lead's stage move into `won` and its ownership — unit 002-leads-and-lifecycle.
- Which salesperson is eligible for a lead, and the assignment lock — unit 004-lead-assignment.
- The target screen itself — unit 006-web-and-e2e renders `GET /targets/me`.

## Proven By

- **QA-135** — AC24.1
- **QA-136** — AC24.2
- **QA-137** — AC24.3
- **QA-138** — AC24.4
- **QA-139** — AC24.5
- **QA-140** — AC24.6
- **QA-141** — AC24.7
