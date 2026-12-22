# The roster refuses a person placed in two shifts at the same time

BMAD agent: PO

**Story 14.** As the owner, I want the roster to refuse putting one person in two shifts at the same time, so that the roster stays a record the assignment rule can trust.

**Epic.** E03 · **Slice.** V1 · **Requirements.** BR-8, SRS-015

## Acceptance criteria

- **AC14.1** — Given a person already has a roster entry for a day and a shift, when a second entry is submitted for the same person at a time that conflicts with the first, then the roster refuses it and no second entry is stored.
- **AC14.2** — Given a roster entry is refused for a conflict, when the response is returned, then it is a rejection and not a warning, and the existing entry is unchanged.
- **AC14.3** — Given a person has a roster entry for one shift on a day, when an entry is submitted for that person on a different day, then the entry is accepted, so the refusal applies only to the conflict and does not block the rest of the week.
- **AC14.4** — Given a roster entry is refused, when the response is returned, then the status code is one the module rules permit. `Blocked: BRD OQ-33` — with what status the roster refuses an entry is not stated; the module rules permit 422, 401, 403, 404 and 409 and name none for a roster refusal.

## Proven by

- **QA-73** — AC14.1
- **QA-74** — AC14.2
- **QA-75** — AC14.3
- **QA-76** — AC14.4
