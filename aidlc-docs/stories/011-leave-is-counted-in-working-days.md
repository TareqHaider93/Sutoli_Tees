# Leave is counted in working days, and only approved leave makes a person absent

BMAD agent: PO

**Story 11.** As a sales manager, I want leave counted in working days and only approved leave to make a person absent, so that a pending or refused request never quietly removes someone from the people who can take a lead.

**Epic.** E03 · **Slice.** V1 · **Requirements.** BR-6, MR-1, MR-5, SRS-009, SRS-061, SRS-066, SRS-067

## Acceptance criteria

- **AC11.1** — Given a leave request covering a Friday and a Saturday, when its working-day count is computed, then neither day is counted, because Friday and Saturday are the weekend.
- **AC11.2** — Given a leave request covering only working days, when its working-day count is computed, then each working day it covers is counted once.
- **AC11.3** — Given a leave request in the pending state, when the person is checked for absence, then the person counts as present.
- **AC11.4** — Given a leave request in the refused state, when the person is checked for absence, then the person counts as present.
- **AC11.5** — Given a leave request in the cancelled state, when the person is checked for absence, then the person counts as present. `Blocked: BRD OQ-31` — which leave states exist beyond the four the module rules name, and who may set them, is not stated.
- **AC11.6** — Given a leave request in the approved state, when the person is checked for absence on a working day it covers, then the person counts as absent.
- **AC11.7** — Given a leave request is approved, when the person's open leads are read, then no lead is moved by the approval itself. `Blocked: SRS OQ-31` — whether approving leave reassigns that person's open leads is not stated; the brief does not say, and the worked example in `instructions.md` §Plan before code item 1 belongs to another project and is not a rule here.

## Proven by

- **QA-53** — AC11.1
- **QA-54** — AC11.2
- **QA-55** — AC11.3
- **QA-56** — AC11.4
- **QA-57** — AC11.5
- **QA-58** — AC11.6
- **QA-59** — AC11.7
