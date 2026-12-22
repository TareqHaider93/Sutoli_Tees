# ADR 0002 — Judge dates and deadlines in Dhaka time; store UTC, show in the company's zone

**Status:** Decided

**Read when:** storing a timestamp, choosing a column type, formatting a date on screen, or deciding which day a deadline falls on.

## Context

The system has three time facts to settle and two rules that settle them.

- Two shifts, 10:00–16:00 and 16:00–22:00 (brief, opening and requirement 8).
- A per-minute background job that moves leads past a 2-working-hour deadline (brief, tech specs; requirement 11).
- A worked example that a lead arriving 21:30 Thursday is due 11:30 Sunday (brief requirement 11).

Times must be stored somewhere and shown somewhere. The module rules state both the judging zone and the storage zone.

## Source

- `instructions.md` §Every HR and CRM project, item 2: "Judge dates and deadlines in Dhaka time (UTC+6)."
- `instructions.md` §Build, item 10: "Store times in UTC and show them in the company's time zone."

## Decision

**Dates and deadlines are judged in Dhaka time (UTC+6). Times are stored in UTC. Times are shown in the company's time
zone.**

Both rules are module-wide and are not a team choice. The judged zone is fixed at UTC+6; the storage zone is fixed at
UTC.

## Consequences

- A "day" for leave counting, for the deadline clock and for the report month is a Dhaka-time day.
- No timestamp column stores a local wall-clock time.
- Screens render stored UTC values through the company's zone.
- SRS-062, SRS-094 and SRS-095 depend on this record.

## Left open

The module rules name Dhaka (UTC+6) as the zone in which dates and deadlines are **judged**, and separately say to
**show** times in "the company's time zone". The brief does not say what the company's time zone is, and no human ruling
exists. Whether the display zone equals Dhaka is therefore **not decided here**.

Also open, and dependent on the same ruling:

- Whether the shift times 10:00–16:00 and 16:00–22:00 are stored as local wall-clock definitions or as UTC instants.
- Whether any column is stored outside UTC.

Recorded in the SRS as OQ-05. This record does not answer it.
