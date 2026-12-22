# A record that is not yours answers the same as one that does not exist

BMAD agent: PO

**Story 4.** As a salesperson, I want my records visible only to me, so that a colleague cannot read how many open leads I hold — the very number the assignment rule ranks on.

**Epic.** E01 · **Slice.** V1 · **Requirements.** BR-1, BR-5, MR-3, SRS-063, SRS-064

## Acceptance criteria

- **AC4.1** — Given a lead owned by salesperson A, when salesperson B asks for it by its identifier, then the server answers 404.
- **AC4.2** — Given a lead identifier that does not exist, when salesperson B asks for it, then the server answers 404 and the body is indistinguishable from the answer given in AC4.1, so the response does not reveal that a record exists.
- **AC4.3** — Given a sales manager, when they ask for a record belonging to someone outside their team, then the server answers 404. `Blocked: BRD OQ-27` — what defines a "team" is not stated anywhere, so the boundary cannot be drawn.
- **AC4.4** — Given a salesperson lists leads, when the list is returned, then it contains only that salesperson's own leads and no colleague's.
- **AC4.5** — Given the owner, when they ask for a record belonging to another person, then the answer follows the owner's scope. `Blocked: SRS OQ-26` — whether the owner sees every record or is scoped like everyone else is not stated.

## Proven by

- **QA-17** — AC4.1
- **QA-18** — AC4.2
- **QA-19** — AC4.3
- **QA-20** — AC4.4
- **QA-21** — AC4.5
