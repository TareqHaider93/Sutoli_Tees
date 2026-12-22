# The roster refuses a person on approved leave

BMAD agent: PO

**Story 13.** As the owner, I want the roster to refuse an entry for a person on approved leave, so that the plan of who should be at work can never be made to say something impossible.

**Epic.** E03 · **Slice.** V1 · **Requirements.** BR-8, MR-5, SRS-012, SRS-013, SRS-014, SRS-040, SRS-041, SRS-052, SRS-053

## Acceptance criteria

- **AC13.1** — Given the system is set up, when the shifts are read, then exactly the two shifts exist: 10:00–16:00 and 16:00–22:00.
- **AC13.2** — Given a roster entry exists, when the roster for a week is read, then it states who works which day and which shift. `Blocked: SRS OQ-09` — which day a roster week starts on is not stated. `Blocked: SRS OQ-16` — the value format and the default of `week=` are not stated.
- **AC13.3** — Given a person has approved leave covering a day, when a roster entry is submitted for that person on that day, then the roster refuses it and no roster entry is stored. `Blocked: BRD OQ-33` — with what status the roster refuses an entry is not stated; the module rules permit 422, 401, 403, 404 and 409 and name none for a roster refusal.
- **AC13.4** — Given a person has a pending leave request covering a day, when a roster entry is submitted for that person on that day, then the entry is accepted, because pending leave never makes a person absent.
- **AC13.5** — Given a roster entry is refused, when the response is returned, then it is a rejection and not a warning: no partial entry is left behind and the roster is unchanged.
- **AC13.6** — Given a person outside the allowed scope asks for the roster, when the request is processed, then the answer follows the scope rule for the roster. `Blocked: SRS OQ-25` — which roles may read the whole roster, and which may read only their own entries, is not stated.

## Proven by

- **QA-67** — AC13.1
- **QA-68** — AC13.2
- **QA-69** — AC13.3
- **QA-70** — AC13.4
- **QA-71** — AC13.5
- **QA-72** — AC13.6
