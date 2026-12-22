# The report gives how fast each lead was first contacted

BMAD agent: PO

**Story 23.** As the owner, I want the report to show how fast each lead was first contacted, so that the six-day wait that cost the business a 300-piece order becomes a number the business can see while it is happening.

**Epic.** E05 · **Slice.** V2 · **Requirements.** BR-4, SRS-006

## Acceptance criteria

- **AC23.1** — Given a lead that was moved to contacted, when the report is read, then that lead's first-contact speed is shown.
- **AC23.2** — Given a lead that was never moved to contacted, when the report is read, then the lead appears with no first-contact speed, and is not silently dropped from the report.
- **AC23.3** — Given two leads, one contacted sooner than the other, when the report is read, then the sooner lead shows the smaller speed, so the figure orders the leads correctly.
- **AC23.4** — Given a lead's first-contact speed is computed, when the start point and the unit are read, then they follow the rule the team set. `Blocked: SRS OQ-33` — whether the speed is measured from creation or from assignment, and whether it is expressed in hours or in working hours, is not stated.

## Proven by

- **QA-131** — AC23.1
- **QA-132** — AC23.2
- **QA-133** — AC23.3
- **QA-134** — AC23.4
