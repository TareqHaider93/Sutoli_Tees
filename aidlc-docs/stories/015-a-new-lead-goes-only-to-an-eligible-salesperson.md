# A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave

BMAD agent: PO

**Story 15.** As the owner, I want a new lead to go only to a salesperson who is rostered for the current shift, checked in and not on approved leave, so that a 300-piece lead never again lands on someone who is not there.

**Epic.** E04 · **Slice.** V2 · **Requirements.** BR-9, MR-5, SRS-016, SRS-024, SRS-066

## Acceptance criteria

- **AC15.1** — Given at least one salesperson is rostered for the current shift, checked in and not on approved leave, when a new lead arrives, then the lead is assigned to one of them. `Blocked: SRS OQ-09` — which day a roster week starts on is not stated, so "the current shift" cannot be resolved. `Blocked: SRS OQ-05` — whether the shift times 10:00–16:00 and 16:00–22:00 are local wall-clock times or UTC instants is not stated.
- **AC15.2** — Given a salesperson who is not rostered for the current shift, when a new lead arrives, then that salesperson does not receive it. `Blocked: SRS OQ-09` — the roster week boundary is not stated.
- **AC15.3** — Given a salesperson who is rostered for the current shift but has not checked in, when a new lead arrives, then that salesperson does not receive it. `Blocked: SRS OQ-32` — whether a check-in requires a roster entry for a shift that is currently running, and what happens at a shift boundary, is not stated.
- **AC15.4** — Given a salesperson who is rostered for the current shift and checked in but has approved leave covering today, when a new lead arrives, then that salesperson does not receive it.
- **AC15.5** — Given a salesperson who is rostered for the current shift but has checked out while the shift is still running, when a new lead arrives, then that salesperson does not receive it, because a checked-out salesperson counts as away even mid-shift.
- **AC15.6** — Given a salesperson who has a pending, refused or cancelled leave request, when a new lead arrives and that person is otherwise eligible, then they remain eligible, because only approved leave disqualifies.
- **AC15.7** — Given all three eligibility conditions hold for one salesperson, when a new lead arrives, then the lead has exactly one owner and never two.

## Proven by

- **QA-77** — AC15.1
- **QA-78** — AC15.2
- **QA-79** — AC15.3
- **QA-80** — AC15.4
- **QA-81** — AC15.5
- **QA-82** — AC15.6
- **QA-83** — AC15.7
