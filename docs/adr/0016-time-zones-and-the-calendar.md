# ADR 0016 — The calendar: zones, the roster week, and the `week=` / `month=` parameters

**Status:** Decided

**Read when:** storing a timestamp, defining `shifts`, writing the roster query, parsing `week=` or `month=`, computing
the deadline clock, or counting leave in working days.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-027**, **GR-028**, **GR-030** and **GR-033**. Amends the
"Left open" section of [ADR 0002](0002-dhaka-time-for-judging.md) and the "Left open" section of
[ADR 0001](0001-working-days-and-weekend.md).

## Context

Four questions sat between the brief and the first HR table. Three of them were left open by an earlier record:

- [ADR 0002](0002-dhaka-time-for-judging.md) ruled that dates and deadlines are **judged** in Dhaka (UTC+6) and that
  times are **stored** in UTC, and then recorded that the brief does not name the company's **display** zone, nor say
  whether the shift times 10:00–16:00 and 16:00–22:00 are wall-clock definitions or UTC instants.
- [ADR 0001](0001-working-days-and-weekend.md) ruled that Friday and Saturday are the weekend, and left the roster week's
  boundary unstated.
- The brief's tech specs name `GET /roster?week=` and `GET /reports/leads?month=` and state no format and no default.

The fourth is the attendance state machine: `uml.md` draws `away → out` at shift end, and no endpoint and no job is named
for it.

## Source

- `instructions.md` §Every HR and CRM project item 2: "Judge dates and deadlines in Dhaka time (UTC+6)."
- `instructions.md` §Build item 10: "Store times in UTC and show them in the company's time zone."
- Brief, opening: the two shifts, 10:00–16:00 and 16:00–22:00.
- Brief requirement 8: "a weekly roster: who works which day and shift."
- Brief requirement 11: "a lead that arrives at 21:30 on a Thursday is due at 11:30 on Sunday."
- Brief, tech specs: `GET /roster?week=`, `GET /reports/leads?month=`, and a background job that "runs every minute".
- [ADR 0002](0002-dhaka-time-for-judging.md): every timestamp is stored in UTC.
- [ADR 0001](0001-working-days-and-weekend.md): Friday and Saturday contribute no shift hours.
- [ADR 0006](0006-two-working-hour-deadline-clock.md): the job runs every minute and is what moves a lead past its
  deadline.

## Decision

### GR-027 — the display zone is Dhaka, and a shift is a UTC instant

**The company's display zone is Asia/Dhaka, the same zone the rules already name for judging.** No screen converts
between two zones, because there is only one.

**A shift is stored as a UTC instant, not as a local wall-clock definition.** 10:00–16:00 Dhaka is 04:00–10:00 UTC and
16:00–22:00 Dhaka is 10:00–16:00 UTC. Every time column in the database is therefore a UTC instant, with no exception
for shift definitions.

Bangladesh observes no daylight saving, so the two readings never diverge in practice. The ruling chooses the uniform one:
one storage rule, one conversion point, no column that is "local on purpose".

Rejected: a wall-clock shift definition, which would be the only column in the schema that is not UTC, and which would need
its own rule for what happens when the company's zone changes.

### GR-028 — the roster week is the ISO week, Monday to Sunday

**A roster week runs Monday 00:00 to Sunday 23:59, Dhaka time, and is identified by its ISO-8601 week number.** The
weekend — Friday and Saturday — sits inside the week rather than at its head or tail.

Rejected: Sunday to Thursday, which is exactly the working days and would mean nothing is ever rostered on the weekend, but
which makes "week" mean "working week" rather than "week"; and Saturday to Friday, which matches how the brief lists the
two weekend days together but is not a numbering any date library supplies.

### GR-030 — `week=` and `month=` are `yyyy-MM-dd` and `yyyy-MM`, and both default to now

**`GET /roster?week=` takes `yyyy-MM-dd` and names the Monday of the week to return.** `GET /reports/leads?month=` takes
`yyyy-MM`. **Both are optional, and a missing parameter means the current week or the current month, judged in Dhaka.**

**A malformed value is 422, naming the field** and carrying the `ApiErrorField` shape the rest of the API already uses.
**A well-formed date that is not a Monday is also 422**, naming the field and the code `not_a_monday`: the parameter is a
Monday, not any date inside the week, so the caller and the server cannot disagree about which week was asked for.

`week=` takes a date rather than a week number so that the caller never has to convert. The ISO week numbering of GR-028
remains the week's identity; the parameter is a convenience over it.

Rejected: an ISO week number such as `2026-W52`, which makes every caller perform the conversion the server should do;
and a required parameter, which would force every screen and every API test to compute "now" before it can read a list.

### GR-033 — `away → out` is written by two things, and both already exist

**A person becomes `out` when the per-minute job finds their shift ended, or when they check out through
`POST /attendance/check-out`.** Both are existing callers; no new endpoint and no new job is added.

The job's transition is idempotent: a person already `out` is not written again, so a missed or repeated run cannot
produce a second row or an error. `POST /attendance/check-out` writes the same state.

This is a state, not a derived flag, because the roster and the eligibility query both need to read it without
recomputing a shift boundary per row. It is written by an existing caller rather than derived, because a stale row is
easier to detect in a test than a wrong derivation is.

Rejected: a purely derived state, which would make every eligibility query recompute the shift boundary and would leave
no row to assert against in a test; and a new endpoint, which the brief does not name and guard rule 2 would refuse.

## Consequences

- **Every time column is a UTC instant, including `shifts.start` and `shifts.end`.** A reader comparing a shift against a
  timestamp compares two UTC values; no conversion happens in a query.
- **The per-minute job has a second duty.** It moves leads past their 2-working-hour deadline
  ([ADR 0006](0006-two-working-hour-deadline-clock.md)) and it closes attendance at shift end. Both are idempotent per
  run, which ADR 0006 already requires of the first.
- **A roster query resolves `week=` to a Monday, and rejects any other date.** The stored `roster_entries` rows must
  therefore be resolvable to a date; whether they store a calendar date or a weekday plus a week is **GR-064**, still
  open.
- **The deadline clock of ADR 0006 reads shift hours in UTC.** The worked example — 21:30 Thursday is due 11:30 Sunday —
  is unchanged, because the shift definitions convert to UTC without changing which hours count.
- **A `week=` or `month=` call with no parameter is never an error.** The default is "now in Dhaka", computed once at the
  start of the request so a request crossing midnight cannot return two different weeks.

## Left open

- **GR-029** — which zone decides the report and target month boundary. This record makes Dhaka the only zone, so the
  first half is settled by implication; **whether a lead is counted in the month it was created, assigned, won, or by its
  deadline is still unstated.**
- **GR-034** — whether an employee may check in outside their rostered shift, and what happens at a shift boundary. The
  `away → out` ruling here does not answer it.
- **GR-064** — whether `roster_entries` stores a calendar date or a weekday plus a week. The Monday resolution of `week=`
  works either way, but the column differs.
- **GR-009** — the scheduling mechanism for the per-minute job. This record gives the job a second duty and still names no
  scheduler.
- **The ISO week year at a boundary.** Week 1 of an ISO year and the last week of the previous one are resolved by the ISO
  rule itself; no project ruling is needed, but a test should cover 2026-12-28 … 2027-01-03, which spans two ISO years.
