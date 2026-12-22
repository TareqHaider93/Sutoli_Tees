# ADR 0004 — A lead is assigned inside a lock; one owner per open lead

**Status:** Decided

**Read when:** writing the lead-assignment transaction or the eligibility query.

## Context

Requirement 9 picks the assignee by comparing how many open leads each eligible salesperson holds: the one with the
fewest open leads gets the new lead. That comparison is a read followed by a write.

If two leads arrive at the same moment, both requests can read the same counts, both can pick the same salesperson, and
both can write. The result breaks the fewest-open rule and leaves one salesperson holding two leads while a colleague
holds none. That is the failure the brief's key checks exist to prevent.

## Source

- Brief, tech specs, key checks: "a lead is assigned inside a lock, so two leads at the same moment never break the
  fewest-open rule; one owner per open lead."
- Brief requirement 9, for the fewest-open rule the lock protects.
- Brief, tech specs, background job: the per-minute job also reassigns leads past their deadline, so the same hazard
  exists between the job and an incoming request.

## Decision

**Lead assignment runs inside a lock. Two leads arriving at the same moment never both pick the same salesperson on the
same counts. Every open lead has exactly one owner.**

The requirement is the brief's own and is not a team choice. The lock must cover the read of the open-lead counts and
the write of the new owner together, not each separately.

## Consequences

- Assignment is one unit of work: read eligibility, count open leads, pick, write owner, write history, release.
- The per-minute background job of ADR 0006 takes the same lock, so the job and a concurrent `POST /leads` cannot
  interleave.
- A concurrent `POST /attendance/check-in` that triggers assignment of a waiting lead takes the same lock.
- `lead_owner_history` records every ownership change, so a reassignment is traceable.
- SRS-058, SRS-059 and SRS-060 depend on this record. Their verification method is `concurrency`.

## Left open

**The concurrency-token shape is not decided here.** The brief names the requirement — assignment happens inside a lock —
and names no mechanism. No human ruling exists, so this record chooses none.

Open, pending a ruling:

- Whether the lock is a `rowversion` column, a `UPDLOCK` hint, serializable isolation, or another mechanism.
- Whether the lock is taken on the salesperson rows, on a single assignment row, or on the lead.

Recorded in the SRS as OQ-14. This record does not recommend one.
