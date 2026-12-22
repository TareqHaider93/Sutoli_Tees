# ADR 0006 — The 2-working-hour deadline clock and the per-minute background job

**Status:** Decided

**Read when:** writing the deadline calculation, the per-minute background job, or the test that proves a lead moves on after 2 working hours.

## Context

A lead that nobody contacts is the failure the brief opens with: the client waited six days. Requirement 11 puts a
deadline on first contact and moves the lead on when it passes.

The clock is not wall-clock time. It counts only shift hours, and only on working days. The brief gives a worked
example that pins the arithmetic: a lead arriving at 21:30 on a Thursday is due at 11:30 on Sunday.

## Source

- Brief requirement 11: "A lead not moved to 'contacted' within 2 working hours goes to the next eligible salesperson,
  and the manager is told. The clock counts only shift hours on working days: a lead that arrives at 21:30 on a
  Thursday is due at 11:30 on Sunday."
- Brief, tech specs, background job: "runs every minute: moves leads past their 2-hour deadline (requirement 11)".
- `instructions.md` §Every HR and CRM project, item 1: Friday and Saturday are the weekend (ADR 0001).
- `instructions.md` §Every HR and CRM project, item 2: deadlines are judged in Dhaka time, UTC+6 (ADR 0002).
- `instructions.md` §Build, item 10: store times in UTC (ADR 0002).

## Decision

**A lead not moved to `contacted` within 2 working hours goes to the next eligible salesperson, and the manager is
told.**

**The clock counts only shift hours on working days.** The two shifts are 10:00–16:00 and 16:00–22:00. Friday and
Saturday contribute nothing.

**Worked example from the brief:** a lead arriving 21:30 Thursday is due 11:30 Sunday.

**The background job runs every minute** and is what moves a lead past its deadline. A request handler does not clear a
stale lead.

These are the brief's own rules and are not team choices.

## Consequences

- The deadline is computed, not stored as a fixed offset: it walks forward through shift hours on working days, in the
  judging zone of ADR 0002.
- The job reassigns inside the same lock as ADR 0004, so the job and a concurrent `POST /leads` cannot interleave.
- Every reassignment writes to `lead_owner_history` and notifies the manager.
- The job is idempotent per run: a lead already moved is not moved again.
- SRS-025, SRS-026, SRS-027, SRS-028, SRS-056 and SRS-057 depend on this record.

## Left open

- **The scheduling mechanism for the per-minute job.** The brief fixes the period — every minute — and names no
  scheduler. The module rules require a worker to start under `docker compose up`. How the schedule is implemented is
  not decided here. Recorded in the SRS as OQ-27.
- **Where the clock starts.** Requirement 11 says "a lead not moved to 'contacted' within 2 working hours" and does not
  say whether the 2 hours run from lead creation or from assignment. Recorded in the SRS as OQ-15.
- **What "next eligible" means when the next person is also unavailable.** The brief says the lead "goes to the next
  eligible salesperson" and stops there. Whether the lead waits, escalates, or repeats the cycle is not stated.
  Recorded in the SRS as OQ-21.
- **Whether a lead already in a stage past `contacted` is out of scope of the job**, and whether `quotation`, `won` and
  `lost` leads are exempt. The brief names only "not moved to 'contacted'". Recorded in the SRS as OQ-37.
- **Whether the shift times are local wall-clock or UTC instants**, which the deadline arithmetic depends on. Recorded
  in the SRS as OQ-05, and ADR 0002 leaves it open.
