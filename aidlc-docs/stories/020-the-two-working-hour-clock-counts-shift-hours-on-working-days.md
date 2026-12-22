# The 2-working-hour clock counts only shift hours on working days

BMAD agent: PO

**Story 20.** As a sales manager, I want the deadline for first contact to count only shift hours on working days, so that a salesperson is never judged against a clock that ran while they were never at work — and so that the client who waited six days becomes impossible.

**Epic.** E04 · **Slice.** V2 · **Requirements.** BR-11, MR-1, MR-2, SRS-025, SRS-026, SRS-027, SRS-028, SRS-061, SRS-062

## Acceptance criteria

- **AC20.1** — Given a lead is assigned and is not moved to contacted, when 2 working hours of shift time have passed, then the lead is due to move to the next eligible salesperson.
- **AC20.2** — Given a lead arrives at 21:30 on a Thursday, when its deadline is computed, then the lead is due at 11:30 on Sunday, exactly as the brief states.
- **AC20.3** — Given a lead's deadline falls across a Friday or a Saturday, when the clock advances, then neither day contributes any shift hours, because Friday and Saturday are the weekend.
- **AC20.4** — Given a lead's deadline falls outside the shift hours 10:00–16:00 and 16:00–22:00, when the clock advances, then time outside those hours does not count towards the 2 working hours.
- **AC20.5** — Given a lead's deadline is computed, when the computation runs, then dates and deadlines are judged in Dhaka time (UTC+6).
- **AC20.6** — Given a lead passes its deadline without being moved to contacted, when it moves to the next eligible salesperson, then the sales manager is told. `Blocked: SRS OQ-07` — the notice mechanism is not stated. `Blocked: SRS OQ-17` — whether "the sales manager" is the `sales manager` role, and whether there is one, is not stated.
- **AC20.7** — Given a lead's deadline is computed, when the start point is read, then it follows the rule for where the clock starts. `Blocked: SRS OQ-15` — whether the 2 working hours run from lead creation or from assignment is not stated.
- **AC20.8** — Given a lead is moved on, when the next person is chosen, then the choice follows the rule for who "next eligible" is. `Blocked: SRS OQ-21` — what "next eligible" means when the next person is also unavailable is not stated. `Blocked: BRD OQ-20` — how many times one lead may move before it stops is not stated.

## Proven by

- **QA-109** — AC20.1
- **QA-110** — AC20.2
- **QA-111** — AC20.3
- **QA-112** — AC20.4
- **QA-113** — AC20.5
- **QA-114** — AC20.6
- **QA-115** — AC20.7
- **QA-116** — AC20.8
