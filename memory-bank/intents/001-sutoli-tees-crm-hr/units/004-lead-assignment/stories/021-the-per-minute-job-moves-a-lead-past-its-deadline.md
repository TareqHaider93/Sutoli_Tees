---
id: 021-the-per-minute-job-moves-a-lead-past-its-deadline
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 004-lead-assignment
implemented: false
---

# Story: 021-the-per-minute-job-moves-a-lead-past-its-deadline

## User Story

**As a** sales manager
**I want** a background job running every minute to move any lead past its 2-working-hour deadline
**So that** a stale lead is cleared by the system and not by someone remembering to look.

## Acceptance Criteria

- [ ] **AC21.1** — Given the system is running, when the background job is observed, then it runs every minute.
- [ ] **AC21.2** — Given a lead has passed its 2-working-hour deadline without being moved to contacted, when the job runs, then the lead is moved to the next eligible salesperson.
- [ ] **AC21.3** — Given the job moves a lead, when the move completes, then the sales manager is told by an in-app notice. `Blocked: SRS OQ-07` — the notice mechanism is not stated.
- [ ] **AC21.4** — Given a lead was already moved by an earlier run, when the job runs again, then the lead is not moved a second time, so the job is idempotent per run.
- [ ] **AC21.5** — Given a lead has been moved to contacted before its deadline, when the job runs, then the lead is left alone.
- [ ] **AC21.6** — Given the job moves a lead, when the move completes, then the reassignment is taken inside the same lock as a new lead's assignment, so the job and a concurrent `POST /leads` cannot interleave.
- [ ] **AC21.7** — Given the job moves a lead, when the history is read, then a `lead_owner_history` row records the change.
- [ ] **AC21.8** — Given the job is running, when its schedule is examined, then the scheduling mechanism is the one the team chose. `Blocked: SRS OQ-27` — the scheduling mechanism for the per-minute job is not stated; the brief fixes the period and names no scheduler.

## Technical Notes

- SRS-056 (a background job runs every minute) and SRS-057 (the job moves leads past their 2-working-hour deadline, per SRS-025 and SRS-026; the job, not a request handler, is what clears a stale lead). SRS-026 requires the manager to be told.
- ADR 0006 — the background job runs every minute and is what moves a lead past its deadline; a request handler does not clear a stale lead. The job is idempotent per run: a lead already moved is not moved again.
- ADR 0006 and ADR 0010 — the reassignment runs inside the same `SERIALIZABLE` transaction and the same assignment path as `POST /leads`: read eligibility, count open leads, rank excluding the current owner, write the new owner, write a `lead_owner_history` row, commit. The manager notice is written after the commit, never inside the transaction.
- ADR 0010 — SQL Server error 1205 (deadlock victim) is caught and answered 409 with nothing written; the caller may retry. No HTTP call and no unrelated query inside the transaction body.
- ADR 0010 "Left open" — GR-009 the scheduling mechanism, and GR-008 whether the worker is its own container. The intended shape is an in-process `BackgroundService` on a `PeriodicTimer` with one API instance in compose; that shape is still a ruling, so it is written as pending and not as a decision.
- `aidlc-docs/inception/application-design/sequence.md` — the second diagram starts at the clock, finds leads past their deadline counting only shift hours on working days judged in Dhaka, and loops one lead at a time through the same `SERIALIZABLE` path; the trigger participant is marked `PENDING, GR-009`.
- ADR 0010 — the job's tests run against the compose `db` service, not SQLite, because SQLite serialises writes and a concurrency test on it passes with no lock at all; `SqlServerApiFactory` is skipped unless `ConnectionStrings__Sutoli` is set, and `SqliteApiFactory` serves the fast CRUD majority.
- ADR 0006 "Left open" — whether the clock starts at creation or at assignment is SRS OQ-15 / GR-036, what "next eligible" means when the next candidate is also unavailable is SRS OQ-21 / GR-037, how many times a lead may move is BRD OQ-20 / GR-038, and whether stages past `contacted` are exempt is SRS OQ-37 / GR-035.
- `aidlc-docs/inception/application-design/erd.md` — the move writes `leads` owner and appends `lead_owner_history.changed_at` (stored in UTC, shown in Dhaka time). ADR 0002 — judged in `Asia/Dhaka`; the clock is injected. ADR 0003 — 404 never 403 outside scope. ADR 0011 — every route answers without a token. Logs carry no password, token or personal data.

## Dependencies

### Requires
- 002-leads-and-lifecycle
- 003-shifts-roster-leave-attendance

### Enables
- 005-reports-and-targets
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A lead already moved by an earlier run (AC21.4) | It is not moved a second time — the job is idempotent per run |
| A lead moved to contacted before its deadline (AC21.5) | The job leaves it alone |
| The job moves a lead while a `POST /leads` is running (AC21.6) | Neither sees the other's half-finished state — both take the same `SERIALIZABLE` lock and the same path; a deadlock victim answers 409 with nothing written |
| The job's schedule is examined (AC21.8) | Unresolved — `SRS OQ-27` / GR-009 for the scheduling mechanism and GR-008 for whether the worker is its own container; the period is fixed at one minute and no scheduler is named |
| The manager notice on a move (AC21.3) | Unresolved — `SRS OQ-07` / GR-053; the notice mechanism is not stated |
| The job's concurrency test runs on SQLite | Invalid — SQLite serialises writes, so the test passes with no lock at all; it must run against real SQL Server and must fail when the isolation level is dropped |

## Out of Scope

- The deadline arithmetic the job reads — story 020 owns the 2-working-hour clock.
- The eligibility conditions, the seniority gate and the ranking the move reuses — stories 015, 016 and 017.
- The concurrency proof of the job against a simultaneous request — story 019.
- The lead's stage move to `contacted` and `first_contacted_at` — unit 002-leads-and-lifecycle.
- The manager-facing surface that shows a moved lead and its history — unit 006-web-and-e2e.

## Proven By

- **QA-117** — AC21.1
- **QA-118** — AC21.2
- **QA-119** — AC21.3
- **QA-120** — AC21.4
- **QA-121** — AC21.5
- **QA-122** — AC21.6
- **QA-123** — AC21.7
- **QA-124** — AC21.8
