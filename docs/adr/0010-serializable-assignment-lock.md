# ADR 0010 — The assignment lock is a SERIALIZABLE transaction

**Status:** Decided

**Read when:** writing the lead-assignment transaction, the per-minute job's reassignment, or the concurrency tests.

**Decided on:** 2026-12-22, by a human ruling. This closes GR-048 and the "Left open" section of [ADR 0004](0004-lead-assignment-inside-a-lock.md).

## Context

[ADR 0004](0004-lead-assignment-inside-a-lock.md) decided the requirement and left the mechanism open: assignment runs
inside a lock, so two leads arriving at the same moment never both pick the fewest-open salesperson, and every open lead
has exactly one owner. The brief names the requirement and no mechanism.

The mechanism has to survive three concurrent callers, not one:

1. `POST /leads` — a new lead arriving.
2. The per-minute background job — a stale lead past its 2-working-hour deadline (requirement 11).
3. `POST /attendance/check-in` — a waiting lead released at the next check-in (requirement 10).

ADR 0004 already requires all three to take the same lock.

## Source

- Brief, tech specs, key checks: "a lead is assigned inside a lock, so two leads at the same moment never break the
  fewest-open rule; one owner per open lead."
- Brief requirement 9, for the fewest-open rule the lock protects.
- Brief requirement 10, for the waiting lead released at the next check-in.
- Brief requirement 11, for the per-minute job's reassignment.
- [ADR 0004](0004-lead-assignment-inside-a-lock.md), which decided the requirement and left the shape open.
- [ADR 0008](0008-stack-and-database.md), which chose SQL Server, so the mechanism must be one SQL Server provides.

## Options considered

### A. SERIALIZABLE transaction — chosen

Raise the isolation level of the assignment transaction to `SERIALIZABLE`. SQL Server then holds range locks on the rows
the decision reads, so a second transaction cannot read the same open-lead counts and act on them.

**For:** no new concept — the same transaction the assignment already needs, at a higher isolation level. No new
package, no new infrastructure, no second lock to keep consistent with the first. Correct even when the API runs as more
than one instance, because the lock lives in the database. SQL Server provides it natively.
**Against:** range locks can escalate and deadlock when two writers touch overlapping ranges. The mitigation is
discipline, recorded under Consequences.

### B. `sp_getapplock` — a named application lock

A single named transaction-scoped lock every caller takes before deciding.

**For:** a single, coarse, unmistakable lock — deadlock on the lock itself is impossible because every caller waits for
the same name.
**Against:** an extra concept on top of the transaction, and the application must remember to take it. A caller that
forgets takes no lock and the invariant breaks silently.

### C. `rowversion` optimistic concurrency

Detect the conflict after the fact and retry.

**For:** no blocking.
**Against:** it detects, it does not prevent. Two concurrent leads would both pick, one would be rejected, and the
retry logic becomes the real assignment rule — a second place where the fewest-open ranking can go wrong.

### D. An in-process `SemaphoreSlim`

**For:** the simplest possible code.
**Against:** it protects one process. The moment the API runs as two instances — a scaled compose service, a second
developer on the same database — the invariant is gone. That is exactly the case the brief's key check exists to
protect.

## Decision

**The assignment decision runs inside one transaction at `SERIALIZABLE` isolation.**

The transaction covers the whole decision as one unit of work, in this order:

1. Begin a transaction at `SERIALIZABLE`.
2. Read eligibility — rostered for the current shift, checked in, not on approved leave, senior enough if the lead is
   100 pieces or more.
3. Count open leads per eligible salesperson; break a tie by longest wait since the last lead.
4. Write the owner on the lead.
5. Write a `lead_owner_history` row.
6. Commit, which releases the locks.

The three callers — `POST /leads`, the per-minute job and the check-in release — all use this one path. There is no
second implementation of the ranking rule.

## Consequences

- **The transaction body stays short and touches only the rows it ranks.** No HTTP call, no notice write and no
  unrelated query happens inside it. The notice is written after the commit, not inside the transaction — an in-app
  notice that fails must never roll back an assignment.
- **Deadlock is possible and must be handled.** SQL Server raises error 1205 when it chooses a victim. The assignment
  path catches it and answers `409`, which §Build item 8 already lists as a valid error and which never crashes or
  leaks a stack trace. A retry at the caller is the correct response, not a `500`.
- **The API tests that prove the lock must run against SQL Server.** SQLite serialises writes at the file level, so a
  concurrency test on SQLite passes whether or not the isolation level is raised — it proves nothing. The story-019
  test and the per-minute job's tests run against the compose `db` service; the fast CRUD tests may use SQLite.
- **A test that proves the lock must fail if the isolation level is dropped.** Otherwise the test guards nothing.
- The `lead_owner_history` write is inside the transaction, so a reassignment and its history row cannot diverge.
- SRS-058, SRS-059 and SRS-060 depend on this record. Their verification method is `concurrency`.

## Left open

- **GR-009** — the scheduling mechanism for the per-minute job. This record fixes the job's *transaction*, not what
  triggers it every minute. The intended shape is an in-process `BackgroundService` on a `PeriodicTimer`, one API
  instance in compose; that shape is still a ruling.
- **GR-008** — whether the worker is its own container. It takes the same lock either way.
- **GR-037** — who "the next eligible salesperson" is when the next candidate is also unavailable. The lock holds
  regardless of which candidate the rule picks.
