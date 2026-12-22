# With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in

BMAD agent: PO

**Story 18.** As a sales manager, I want a lead with nobody eligible checked in to wait and to tell me, so that no lead is quietly parked on a person who is not there and none is silently lost.

**Epic.** E04 · **Slice.** V2 · **Requirements.** BR-10, MR-5, SRS-021, SRS-022, SRS-023, SRS-024

## Acceptance criteria

- **AC18.1** — Given no eligible salesperson is checked in, when a new lead arrives, then the lead waits and has no owner.
- **AC18.2** — Given a lead is waiting, when the assignment is attempted, then the lead is not given to an ineligible person and never to a salesperson who has checked out.
- **AC18.3** — Given a lead is waiting, when the assignment completes, then the sales manager gets an in-app notice. `Blocked: SRS OQ-07` — the notice mechanism is not stated. `Blocked: SRS OQ-17` — whether "the sales manager" is the `sales manager` role, and whether there is exactly one such person, is not stated.
- **AC18.4** — Given a lead is waiting and an eligible salesperson then checks in, when the check-in completes, then the waiting lead is given out to an eligible salesperson.
- **AC18.5** — Given a lead is waiting, when an ineligible person checks in, then the lead keeps waiting, because a check-in by someone ineligible does not release it.
- **AC18.6** — Given more than one lead is waiting, when more than one eligible salesperson checks in, then the leads are given out in a deterministic order. `Blocked: BRD OQ-21` — in what order several waiting leads are given out when several people check in is not stated.
- **AC18.7** — Given a lead is waiting, when the response to creating it is returned, then the status code is one the module rules permit. `Blocked: SRS OQ-13` — what `POST /leads` answers when no salesperson is eligible is not stated.

## Proven by

- **QA-96** — AC18.1
- **QA-97** — AC18.2
- **QA-98** — AC18.3
- **QA-99** — AC18.4
- **QA-100** — AC18.5
- **QA-101** — AC18.6
- **QA-102** — AC18.7
