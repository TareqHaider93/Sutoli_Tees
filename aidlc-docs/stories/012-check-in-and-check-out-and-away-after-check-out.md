# An employee checks in and checks out, and a checked-out person is away

BMAD agent: PO

**Story 12.** As an employee, I want to check in and check out, so that the paper register becomes a live answer to who is at work right now — and so that a person who has left early is never handed a lead.

**Epic.** E03 · **Slice.** V1 · **Requirements.** BR-7, MR-5, SRS-010, SRS-011, SRS-024, SRS-043, SRS-050, SRS-051

## Acceptance criteria

- **AC12.1** — Given a signed-in employee who is not checked in, when they check in, then an attendance record is stored with the moment of check-in.
- **AC12.2** — Given a signed-in employee who is checked in, when they check out, then the moment of check-out is stored on the same attendance record.
- **AC12.3** — Given an employee has checked out and their shift has not ended, when that employee is checked for being at work, then they count as away, because a checked-out salesperson is away even mid-shift.
- **AC12.4** — Given an employee has not checked in, when that employee is checked for being at work, then they count as away.
- **AC12.5** — Given an employee is already checked in, when they check in again, then the second check-in is refused and no second attendance record is stored. `Blocked: SRS OQ-12` — whether a duplicate submission answers 409 or 422 is not stated.
- **AC12.6** — Given a signed-in employee, when they ask for another person's attendance record, then the server answers 404.
- **AC12.7** — Given an employee who is not rostered for a shift that is running now, when they check in, then the answer follows the roster rule for check-in. `Blocked: BRD OQ-32` — whether an employee may check in outside their rostered shift is not stated. `Blocked: SRS OQ-32` — whether a check-in requires a roster entry for a running shift, and what happens at a shift boundary, is not stated.

## Proven by

- **QA-60** — AC12.1
- **QA-61** — AC12.2
- **QA-62** — AC12.3
- **QA-63** — AC12.4
- **QA-64** — AC12.5
- **QA-65** — AC12.6
- **QA-66** — AC12.7
