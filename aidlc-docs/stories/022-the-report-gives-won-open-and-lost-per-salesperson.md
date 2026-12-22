# The report gives won, open and lost leads per salesperson for a month

BMAD agent: PO

**Story 22.** As the owner, I want a report of won, open and lost leads per salesperson, so that I can see who is winning and who is not without asking anyone.

**Epic.** E05 · **Slice.** V2 · **Requirements.** BR-4, MR-3, SRS-005, SRS-055

## Acceptance criteria

- **AC22.1** — Given leads exist for a month, when the report is read for that month, then it gives, per salesperson, the count of won leads, the count of open leads and the count of lost leads.
- **AC22.2** — Given a salesperson has no leads in the month, when the report is read, then that salesperson appears with zero for won, open and lost, rather than being missing from the report.
- **AC22.3** — Given a sales manager reads the report, when it is returned, then it covers only that manager's team. `Blocked: BRD OQ-27` — what defines a "team" is not stated.
- **AC22.4** — Given a salesperson asks for the report, when the request is processed, then the answer follows the scope rule for the report. `Blocked: SRS OQ-25` — which roles may read the report is not stated.
- **AC22.5** — Given the report is requested for a month, when the request is parsed, then the month value is read in the format the system uses. `Blocked: SRS OQ-10` — the month boundary, and whether a lead is counted in the month it was created, assigned or closed, is not stated. `Blocked: SRS OQ-16` — the value format and the default of `month=` are not stated.
- **AC22.6** — Given the report counts open leads, when it is computed, then the count uses the system's definition of an open lead. `Blocked: SRS OQ-37` — which of the five stages count as an open lead is not stated.

## Proven by

- **QA-125** — AC22.1
- **QA-126** — AC22.2
- **QA-127** — AC22.3
- **QA-128** — AC22.4
- **QA-129** — AC22.5
- **QA-130** — AC22.6
