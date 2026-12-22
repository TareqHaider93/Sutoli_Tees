# The fewest open leads wins, and on a tie the longest wait since the last lead

BMAD agent: PO

**Story 17.** As the owner, I want a new lead spread by how much each eligible salesperson is already carrying, so that work is not decided by who happened to see the group chat.

**Epic.** E04 · **Slice.** V2 · **Requirements.** BR-9, MR-6, SRS-018, SRS-019, SRS-020

## Acceptance criteria

- **AC17.1** — Given two eligible salespeople hold different numbers of open leads, when a new lead arrives, then it goes to the one holding the fewest open leads.
- **AC17.2** — Given two eligible salespeople hold the same number of open leads, when a new lead arrives, then it goes to the one who has waited longest since their last lead.
- **AC17.3** — Given a salesperson receives a lead, when the assignment completes, then that salesperson gets an in-app notice. `Blocked: SRS OQ-07` — how a notice is stored, delivered and read, and whether it is polled or pushed, is not stated.
- **AC17.4** — Given a salesperson receives a lead, when their open leads are counted afterwards, then the new lead is included in that person's count, so the next lead sees the updated figure.
- **AC17.5** — Given a lead is assigned, when its owner is read, then exactly one owner is held and no lead carries two owners.
- **AC17.6** — Given a salesperson has never held a lead, when the tie-break compares them with someone who has, then the answer follows the rule for a person with no last lead. `Blocked: SRS OQ-41` — what the wait is measured from when a salesperson has never held a lead, and whether it reads the lead's arrival time or its assignment time, is not stated.
- **AC17.7** — Given two eligible salespeople are compared, when their open leads are counted, then the count covers the scope the rule uses. `Blocked: SRS OQ-37` — which of the five stages count as an open lead is not stated. `Blocked: BRD OQ-16` — whether the count covers all time, the current month or another window is not stated.

## Proven by

- **QA-89** — AC17.1
- **QA-90** — AC17.2
- **QA-91** — AC17.3
- **QA-92** — AC17.4
- **QA-93** — AC17.5
- **QA-94** — AC17.6
- **QA-95** — AC17.7
