# Every ownership change is kept in the lead's history

BMAD agent: PO

**Story 8.** As a sales manager, I want every change of a lead's owner recorded, so that a reassignment is traceable and nobody has to reconstruct who moved what from a chat.

**Epic.** E02 · **Slice.** V1 · **Requirements.** BR-3, SRS-038, SRS-097

## Acceptance criteria

- **AC8.1** — Given a lead is assigned to a salesperson, when the assignment is stored, then a row is written to `lead_owner_history` naming the lead, the new owner and the moment of the change.
- **AC8.2** — Given a lead is moved from one salesperson to another, when the move is stored, then a further row is written to `lead_owner_history`, so the lead keeps every owner it has had rather than only the current one.
- **AC8.3** — Given a lead that has changed owner more than once, when a person within scope reads its history, then the rows are returned in the order the changes happened.
- **AC8.4** — Given an ownership change is written to history, when the row is read, then the moment of the change is stored in UTC.
- **AC8.5** — Given an ownership change happened, when the history row is read, then the reason for the change is present. `Blocked: SRS OQ-38` — whether `lead_owner_history` records a reason, and whether the reason is required, is not stated.

## Proven by

- **QA-37** — AC8.1
- **QA-38** — AC8.2
- **QA-39** — AC8.3
- **QA-40** — AC8.4
- **QA-41** — AC8.5
