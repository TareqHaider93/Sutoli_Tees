# A name written in Bangla saves, searches and prints unchanged

BMAD agent: PO

**Story 9.** As a salesperson who works in Bangla, I want names and letters to work in Bangla as well as English, from saving to printing, so that a customer or colleague whose name I write in Bangla is not mangled by the system.

**Epic.** E02 · **Slice.** V1 · **Requirements.** BR-2, BR-3, MR-4, SRS-065

## Acceptance criteria

- **AC9.1** — Given a customer name written in Bangla, when it is saved and read back, then every character is returned unchanged.
- **AC9.2** — Given a lead's lost reason written in Bangla, when it is saved and read back, then every character is returned unchanged.
- **AC9.3** — Given a customer whose name is written in Bangla, when a person within scope searches for part of that name, then the customer is found.
- **AC9.4** — Given a customer whose name is written in English, when a person within scope searches for part of that name, then the customer is found, so search is not Bangla-only.
- **AC9.5** — Given a record whose name is written in Bangla, when it is printed, then the printed output shows the name unchanged. `Blocked: SRS OQ-29` — what "printing" covers in this system, and which fields and outputs are bilingual, is not stated.

## Proven by

- **QA-42** — AC9.1
- **QA-43** — AC9.2
- **QA-44** — AC9.3
- **QA-45** — AC9.4
- **QA-46** — AC9.5
