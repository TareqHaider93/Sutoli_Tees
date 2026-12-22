# A lead cannot be lost without a reason

BMAD agent: PO

**Story 7.** As a sales manager, I want every lost lead to carry a reason, so that the business learns why work was lost instead of finding out the client ordered elsewhere.

**Epic.** E02 · **Slice.** V1 · **Requirements.** BR-3, MR-6, SRS-004, SRS-069

## Acceptance criteria

- **AC7.1** — Given a lead in any stage, when its owner moves it to lost with a reason, then the lead's stage is lost and the reason is stored with it.
- **AC7.2** — Given a lead in any stage, when its owner moves it to lost with no reason, when the server checks the input, then the server answers 422 naming the reason field and the stage is unchanged.
- **AC7.3** — Given a lead in stage lost, when it is read, then the reason is returned with it.
- **AC7.4** — Given a lead is being moved to a stage other than lost, when no reason is submitted, then the move succeeds, because the reason is required only for lost.

## Proven by

- **QA-33** — AC7.1
- **QA-34** — AC7.2
- **QA-35** — AC7.3
- **QA-36** — AC7.4
