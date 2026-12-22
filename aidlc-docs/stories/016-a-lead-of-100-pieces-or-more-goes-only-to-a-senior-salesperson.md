# A lead of 100 pieces or more goes only to a senior salesperson

BMAD agent: PO

**Story 16.** As the owner, I want a lead of 100 pieces or more to go only to a senior salesperson, so that the business's biggest orders — the 100 to 500 piece company orders — are handled by the people who can handle them.

**Epic.** E04 · **Slice.** V2 · **Requirements.** BR-9, SRS-017

## Acceptance criteria

- **AC16.1** — Given a lead with a quantity of 100 pieces or more arrives and a senior salesperson is eligible, when the lead is assigned, then the owner of the lead is a senior salesperson.
- **AC16.2** — Given a lead with a quantity of 100 pieces arrives and a junior salesperson is eligible but no senior salesperson is, when the lead is assigned, then the lead is not given to the junior salesperson.
- **AC16.3** — Given a lead with a quantity of 99 pieces arrives and a junior salesperson is eligible, when the lead is assigned, then the junior salesperson may receive it, because the gate applies from 100 pieces.
- **AC16.4** — Given a lead with a quantity of 100 pieces or more arrives and the only eligible salesperson is junior, when the lead is handled, then the lead waits rather than being assigned to an ineligible person.
- **AC16.5** — Given a lead with a quantity of 100 pieces or more arrives, when seniority is read, then the seniority value used for the gate is the one held on the employee record. `Blocked: SRS OQ-28` — what makes a salesperson senior, a flag, a role or a seniority field, is not stated.

## Proven by

- **QA-84** — AC16.1
- **QA-85** — AC16.2
- **QA-86** — AC16.3
- **QA-87** — AC16.4
- **QA-88** — AC16.5
