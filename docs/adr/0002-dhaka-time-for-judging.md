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

**Closed by [ADR 0016](0016-time-zones-and-the-calendar.md) on 2026-12-23.** The display zone is Asia/Dhaka, the same
zone as the judging zone, and a shift is stored as a UTC instant. No column is stored outside UTC.

What this record left open, and where each now sits:

- **The display zone** — Dhaka. ADR 0016, GR-027.
- **Whether shift times are wall-clock definitions or UTC instants** — UTC instants; 10:00–16:00 Dhaka is 04:00–10:00
  UTC. ADR 0016, GR-027.
- **Whether any column is stored outside UTC** — none. ADR 0016, GR-027.
- **The roster week boundary** — the ISO week, Monday to Sunday. ADR 0016, GR-028.
- **The `week=` and `month=` formats and defaults** — `yyyy-MM-dd` (a Monday) and `yyyy-MM`, both defaulting to now in
  Dhaka. ADR 0016, GR-030.

Still open, and not answered by either record: **GR-029** — whether a lead is counted in the month it was created,
assigned, won, or by its deadline.
