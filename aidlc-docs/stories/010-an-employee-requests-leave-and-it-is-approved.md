# An employee requests leave and an approver approves it

BMAD agent: PO

**Story 10.** As an employee, I want to request leave and have it approved, so that the business knows I am genuinely away — the record that would have stopped the 300-piece lead going to a salesperson on leave.

**Epic.** E03 · **Slice.** V1 · **Requirements.** BR-6, MR-5, SRS-008, SRS-042, SRS-048, SRS-049

## Acceptance criteria

- **AC10.1** — Given a signed-in employee, when they submit a leave request naming its start and its end, then a leave request is stored in the pending state.
- **AC10.2** — Given a leave request in the pending state, when an approver approves it, then its state becomes approved. `Blocked: BRD OQ-30` — who approves a leave request, and whether a person may approve their own, is not stated.
- **AC10.3** — Given a leave request in the pending state, when it is read, then the person it belongs to is **not** treated as absent, because only approved leave makes a person absent.
- **AC10.4** — Given a leave request is submitted with an end earlier than its start, when the server checks the input, then the server answers 422 naming the end field and no leave request is stored.
- **AC10.5** — Given a leave request is approved, when the person it belongs to is checked for absence, then the person counts as absent for the working days the request covers.
- **AC10.6** — Given a leave request exists, when a person outside the scope of that employee asks for it, then the server answers 404.

## Proven by

- **QA-47** — AC10.1
- **QA-48** — AC10.2
- **QA-49** — AC10.3
- **QA-50** — AC10.4
- **QA-51** — AC10.5
- **QA-52** — AC10.6
