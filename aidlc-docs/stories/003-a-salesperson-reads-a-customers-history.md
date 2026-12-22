# A salesperson reads a customer's history before calling

BMAD agent: PO

**Story 3.** As a salesperson, I want to see what was quoted and done for a customer before, so that I answer a company that wants 100 to 500 tees in mixed sizes and colours from the record instead of from memory or a group chat.

**Epic.** E01 · **Slice.** V1 · **Requirements.** BR-1, MR-3, MR-4, SRS-001, SRS-036

## Acceptance criteria

- **AC3.1** — Given the owner is signed in, when they create a customer, then a customer record is stored and can be read back.
- **AC3.2** — Given a customer record exists and at least one lead names that customer, when a person within scope opens the customer, then that customer's history is shown alongside the customer. `Blocked: BRD OQ-37` — what "history" contains is not stated: leads, quotations, a contact log, notes, or something else.
- **AC3.3** — Given a customer has more than one lead, when the history is read, then every lead of that customer appears in it, not only the most recent one.
- **AC3.4** — Given a customer record exists, when it is read, then the name is returned exactly as saved, whether it was written in Bangla or in English.

## Proven by

- **QA-13** — AC3.1
- **QA-14** — AC3.2
- **QA-15** — AC3.3
- **QA-16** — AC3.4
