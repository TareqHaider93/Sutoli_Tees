# A lead records the quantity, sizes, colours and deadline the client asked for

BMAD agent: PO

**Story 5.** As a salesperson, I want the lead to carry the quantity, the sizes, the colours and the deadline the client asked for, so that I can work an enquiry that arrived in a chat message I never read.

**Epic.** E02 · **Slice.** V1 · **Requirements.** BR-2, MR-6, SRS-002, SRS-046

## Acceptance criteria

- **AC5.1** — Given a signed-in person allowed to create a lead, when they submit a lead naming a customer and carrying a quantity, sizes, colours and a deadline, then the lead is stored with all four. `Blocked: SRS OQ-40` — who may create a lead is not stated. `Blocked: SRS OQ-34` — the shape of the sizes and colours fields is not stated, so the server cannot yet validate them.
- **AC5.2** — Given a lead exists, when it is read, then the quantity, the sizes, the colours and the deadline are returned exactly as saved.
- **AC5.3** — Given a lead is submitted with no quantity, when the server checks the input, then the server answers 422 naming the quantity field and no lead is stored.
- **AC5.4** — Given a lead is submitted with no deadline, when the server checks the input, then the server answers 422 naming the deadline field and no lead is stored.
- **AC5.5** — Given a lead is open, when it is stored, then it carries a next follow-up date. `Blocked: SRS OQ-08` — what a next follow-up date means, who sets it, what its default is and what happens when it passes are not stated.

## Proven by

- **QA-22** — AC5.1
- **QA-23** — AC5.2
- **QA-24** — AC5.3
- **QA-25** — AC5.4
- **QA-26** — AC5.5
