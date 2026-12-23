# ADR 0001 — Working days only; Friday and Saturday are the weekend

**Status:** Decided

**Read when:** counting leave days, computing the 2-working-hour lead deadline, or deciding whether a given date is a working day.

## Context

Two places in the Sutoli Tees brief need a working-day definition and do not give one.

- Brief requirement 6: "Leave requests and approval, counted in working days."
- Brief requirement 11: the 2-working-hour lead deadline "counts only shift hours on working days", with the worked
  example that a lead arriving at 21:30 on a Thursday is due at 11:30 on Sunday.

The worked example alone shows that the weekend is not Saturday and Sunday: a Thursday 21:30 lead is due Sunday 11:30,
so Friday and Saturday carry no shift hours. The module rules state the definition explicitly and bind it to every
project in the module.

## Source

- `instructions.md` §Every HR and CRM project, item 1: "Count working days only: Friday and Saturday are the weekend."

## Decision

**Friday and Saturday are the weekend. Working days are counted excluding Friday and Saturday.**

This is a module-wide rule, not a team choice. There is no alternative to weigh.

The consequence for the brief's worked example: a lead arriving 21:30 Thursday is due 11:30 Sunday, because the clock
counts only shift hours on working days and Friday and Saturday contribute none.

## Consequences

- Leave day counts exclude Friday and Saturday.
- The deadline clock of ADR 0006 skips Friday and Saturday entirely.
- The roster and attendance screens must be able to show a week in which Friday and Saturday are not worked.
- SRS-009, SRS-061 and SRS-027 depend on this record.

## Left open

Nothing in this record is open. What remained open was everything that depended on it, and one of the two is now ruled:

- **The roster week boundary** — the ISO week, Monday 00:00 to Sunday 23:59 Dhaka, so the weekend sits inside the week
  rather than at its head. [ADR 0016](0016-time-zones-and-the-calendar.md), GR-028. The two weekend days still contribute
  no shift hours, so the boundary does not change what counts.
- **The report month boundary** — still open. The zone is settled by ADR 0016 (Dhaka is the only zone), but whether a
  lead is counted in the month it was created, assigned, won, or by its deadline is not stated. GR-029, recorded in the
  SRS as OQ-10.
