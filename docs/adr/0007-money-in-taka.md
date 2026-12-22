# ADR 0007 — Money is in taka (BDT) and shown with its sign

**Status:** Decided

**Read when:** storing or rendering a money amount, writing the targets screen, or summing won revenue.

## Context

Requirement 12 gives each salesperson a monthly target and shows their won revenue against it. The report of requirement
4 and the `GET /targets/me` endpoint both carry amounts. The module rules fix the currency for every project in the
module.

## Source

- `instructions.md` §Every HR and CRM project, item 7: "Money is in taka (BDT) and shown with its sign."
- Brief requirement 12: the salesperson "sees their won revenue against it at any time".

## Decision

**Money is in taka (BDT) and is shown with its sign.**

This is a module-wide rule and is not a team choice. The currency is BDT and the display carries the sign.

## Consequences

- Every amount in the system is a taka amount; no other currency appears.
- Screens and reports render amounts with the taka sign.
- SRS-070 depends on this record.

## Left open

**The numeric type and the rounding rule are not decided here.** The module rules state the currency and the sign and
nothing else. The brief states no amount column, no precision and no rounding rule, and no human ruling exists. This
record chooses neither.

Open, pending a ruling:

- The numeric type for a stored amount.
- The rounding rule for a sum.
- Whether a lead's amount is stored at all, and where — brief requirement 2 lists quantity, sizes, colours and
  deadline, and no amount. Recorded in the SRS as OQ-18.
- Whether the target counts won leads or confirmed orders, which determines what is summed at all. Recorded in the SRS
  §11 and OQ-18.

Recorded in the SRS as OQ-24. This record does not propose a type or a rounding rule, and it does not carry a decision
from any other project on this machine.
