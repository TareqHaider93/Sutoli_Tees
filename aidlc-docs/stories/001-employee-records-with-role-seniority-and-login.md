# An owner keeps employee records with role, seniority and login

BMAD agent: PO

**Story 1.** As the owner, I want every person who works here held as an employee record carrying their role, their seniority and their login, so that every later rule can ask who a person is and what they may do.

**Epic.** E01 · **Slice.** V1 · **Requirements.** BR-5, MR-3, MR-4, SRS-007, SRS-031, SRS-032, SRS-033, SRS-034, SRS-039

## Acceptance criteria

- **AC1.1** — Given the owner is signed in, when they submit a new employee carrying a role, a seniority and a login, then the employee record is stored and carries all three values.
- **AC1.2** — Given an employee record exists, when the owner reads it, then the role, the seniority and the login identifier are returned exactly as stored.
- **AC1.3** — Given a new employee is submitted with no role, when the server checks the input, then the server answers 422 naming the role field and no employee record is stored.
- **AC1.4** — Given a new employee is submitted with a role outside owner, sales manager, salesperson and operator, when the server checks the input, then the server answers 422 naming the role field and no employee record is stored.
- **AC1.5** — Given more employees exist than one page holds, when the owner lists them, then the list is paged. `Blocked: SRS OQ-30` — the page size, its default and its maximum are not stated.
- **AC1.6** — Given an employee's name is written in Bangla, when it is saved and read back, then every character is returned unchanged.

## Proven by

- **QA-01** — AC1.1
- **QA-02** — AC1.2
- **QA-03** — AC1.3
- **QA-04** — AC1.4
- **QA-05** — AC1.5
- **QA-06** — AC1.6
