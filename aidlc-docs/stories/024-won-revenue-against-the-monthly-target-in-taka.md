# A salesperson sees their own won revenue against their monthly target, in taka with its sign

BMAD agent: PO

**Story 24.** As a salesperson, I want to see my won revenue against my monthly target at any time, so that I know how far I am from it without asking anyone and without a spreadsheet.

**Epic.** E05 · **Slice.** V2 · **Requirements.** BR-12, MR-3, MR-7, SRS-029, SRS-030, SRS-044, SRS-054, SRS-070

## Acceptance criteria

- **AC24.1** — Given a salesperson has a monthly target on their employee record, when they read their own target, then the target is returned for the current month. `Blocked: SRS OQ-20` — how "a monthly target on their employee record" and the tech-spec `targets` table reconcile is not stated.
- **AC24.2** — Given a salesperson has leads in stage won, when they read their own target view, then their won revenue against the target is returned.
- **AC24.3** — Given a salesperson has no target set, when they read their own target view, then the view states that no target is set rather than showing a misleading zero.
- **AC24.4** — Given a salesperson reads their own target view, when they ask for a colleague's target or revenue, then the server answers 404.
- **AC24.5** — Given an amount is shown anywhere in the app or the report, when it is rendered, then it is in taka (BDT) and carries its sign, and no amount is rendered without one. `Blocked: BRD OQ-38` — whether the sign is the letters BDT, a currency symbol or both is not stated. `Blocked: SRS OQ-24` — the numeric type and the rounding rule for money are not stated.
- **AC24.6** — Given won revenue is computed, when the figure is produced, then it is the sum the team chose to count. `Blocked: SRS OQ-18` — where a lead's money amount is recorded is not stated; brief requirement 2 lists quantity, sizes, colours and deadline and no amount. The brief's "You decide" item is **answered**: a human ruled on 2026-12-22 that the target counts **won leads**, not confirmed orders — the choice and its reason are in `aidlc-docs/srs.md` §11, closing BRD OQ-36 and GR-072.
- **AC24.7** — Given a salesperson's target is read, when the month is determined, then it follows the system's month boundary. `Blocked: SRS OQ-10` — the month boundary for the report and for the target is not stated.

## Proven by

- **QA-135** — AC24.1
- **QA-136** — AC24.2
- **QA-137** — AC24.3
- **QA-138** — AC24.4
- **QA-139** — AC24.5
- **QA-140** — AC24.6
- **QA-141** — AC24.7
