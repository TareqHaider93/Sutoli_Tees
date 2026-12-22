# A lead moves through new, contacted, quotation, won and lost

BMAD agent: PO

**Story 6.** As a salesperson, I want to move my lead through the stages new, contacted, quotation, won and lost, so that the business can tell an open lead from a closed one and I can see where my work stands.

**Epic.** E02 · **Slice.** V1 · **Requirements.** BR-3, SRS-003, SRS-047

## Acceptance criteria

- **AC6.1** — Given a lead exists in stage new, when its owner moves it to contacted, then the lead's stage is contacted.
- **AC6.2** — Given a lead in stage contacted, when its owner moves it to quotation, then the lead's stage is quotation.
- **AC6.3** — Given a lead in stage quotation, when its owner moves it to won, then the lead's stage is won.
- **AC6.4** — Given a lead is submitted with a stage outside new, contacted, quotation, won and lost, when the server checks the input, then the server answers 422 naming the stage field and the stage is unchanged.
- **AC6.5** — Given a lead is moved to contacted, when the move is stored, then the moment it was first contacted is recorded, so the report can measure how fast it was answered.
- **AC6.6** — Given a lead is in any stage, when it is read, then it holds exactly one stage and never two.

## Proven by

- **QA-27** — AC6.1
- **QA-28** — AC6.2
- **QA-29** — AC6.3
- **QA-30** — AC6.4
- **QA-31** — AC6.5
- **QA-32** — AC6.6
