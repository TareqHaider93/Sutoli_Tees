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

- **The job has a second duty since 2026-12-23.** [ADR 0016](0016-time-zones-and-the-calendar.md) rules that the same
  per-minute job closes attendance at shift end (`away → out`), idempotently, alongside `POST /attendance/check-out`. The
  scheduling question below is unchanged by it.
- **The scheduling mechanism for the per-minute job.** The brief fixes the period — every minute — and names no
  scheduler. The module rules require a worker to start under `docker compose up`. How the schedule is implemented is
  not decided here. Recorded in the SRS as OQ-27.
- **Where the clock starts.** — **closed.** At assignment, and it restarts from zero on every reassignment. A waiting lead
  consumes nobody's two hours. [ADR 0017](0017-the-assignment-engine.md), GR-036.
- **What "next eligible" means when the next person is also unavailable.** — **closed.** The same ordering minus the
  person who just lost the lead; if nobody else is eligible the lead waits with no owner and the manager is told. A lead
  may move without limit. [ADR 0017](0017-the-assignment-engine.md), GR-037 and GR-038.
- **Whether a lead already in a stage past `contacted` is out of scope of the job** — **still open, and it turns on
  GR-087.** The brief's test is "not moved to 'contacted' within 2 working hours", so a lead already at `contacted` has
  met it and is out of scope. `won` and `lost` are terminal and out of scope.

  **`quotation` is the unresolved case.** Bolt 002's `Lead.MoveTo` sets `first_contacted_at` only on a move to
  `contacted`, so a lead moved straight to `quotation` never set it. Whether such a move is legal at all is **GR-087**,
  which asks which stage transitions are legal and is still open. If `quotation` may only be reached through
  `contacted`, the case cannot arise. If it may be reached directly, this record must say whether the job keeps moving
  that lead — and the brief's own wording gives no answer.

  The register carries this as the remainder of GR-087. No code should assume either reading.
- **Whether the shift times are local wall-clock or UTC instants** — **closed.** They are UTC instants; 10:00–16:00 Dhaka
  is 04:00–10:00 UTC. [ADR 0016](0016-time-zones-and-the-calendar.md), GR-027. The worked example is unchanged, because
  the shift definitions convert to UTC without changing which hours count.
