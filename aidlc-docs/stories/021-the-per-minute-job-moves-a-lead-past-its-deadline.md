# The per-minute job moves a lead past its deadline and tells the manager

BMAD agent: PO

**Story 21.** As a sales manager, I want a background job running every minute to move any lead past its 2-working-hour deadline, so that a stale lead is cleared by the system and not by someone remembering to look.

**Epic.** E04 · **Slice.** V2 · **Requirements.** BR-11, MR-1, MR-2, SRS-056, SRS-057, SRS-026

## Acceptance criteria

- **AC21.1** — Given the system is running, when the background job is observed, then it runs every minute.
- **AC21.2** — Given a lead has passed its 2-working-hour deadline without being moved to contacted, when the job runs, then the lead is moved to the next eligible salesperson.
- **AC21.3** — Given the job moves a lead, when the move completes, then the sales manager is told by an in-app notice. `Blocked: SRS OQ-07` — the notice mechanism is not stated.
- **AC21.4** — Given a lead was already moved by an earlier run, when the job runs again, then the lead is not moved a second time, so the job is idempotent per run.
- **AC21.5** — Given a lead has been moved to contacted before its deadline, when the job runs, then the lead is left alone.
- **AC21.6** — Given the job moves a lead, when the move completes, then the reassignment is taken inside the same lock as a new lead's assignment, so the job and a concurrent `POST /leads` cannot interleave.
- **AC21.7** — Given the job moves a lead, when the history is read, then a `lead_owner_history` row records the change.
- **AC21.8** — Given the job is running, when its schedule is examined, then the scheduling mechanism is the one the team chose. `Blocked: SRS OQ-27` — the scheduling mechanism for the per-minute job is not stated; the brief fixes the period and names no scheduler.

## Proven by

- **QA-117** — AC21.1
- **QA-118** — AC21.2
- **QA-119** — AC21.3
- **QA-120** — AC21.4
- **QA-121** — AC21.5
- **QA-122** — AC21.6
- **QA-123** — AC21.7
- **QA-124** — AC21.8
