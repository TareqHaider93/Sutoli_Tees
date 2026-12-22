---
id: 020-the-two-working-hour-clock-counts-shift-hours-on-working-days
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 004-lead-assignment
implemented: false
---

# Story: 020-the-two-working-hour-clock-counts-shift-hours-on-working-days

## User Story

**As a** sales manager
**I want** the deadline for first contact to count only shift hours on working days
**So that** a salesperson is never judged against a clock that ran while they were never at work — and so that the client who waited six days becomes impossible.

## Acceptance Criteria

- [ ] **AC20.1** — Given a lead is assigned and is not moved to contacted, when 2 working hours of shift time have passed, then the lead is due to move to the next eligible salesperson.
- [ ] **AC20.2** — Given a lead arrives at 21:30 on a Thursday, when its deadline is computed, then the lead is due at 11:30 on Sunday, exactly as the brief states.
- [ ] **AC20.3** — Given a lead's deadline falls across a Friday or a Saturday, when the clock advances, then neither day contributes any shift hours, because Friday and Saturday are the weekend.
- [ ] **AC20.4** — Given a lead's deadline falls outside the shift hours 10:00–16:00 and 16:00–22:00, when the clock advances, then time outside those hours does not count towards the 2 working hours.
- [ ] **AC20.5** — Given a lead's deadline is computed, when the computation runs, then dates and deadlines are judged in Dhaka time (UTC+6).
- [ ] **AC20.6** — Given a lead passes its deadline without being moved to contacted, when it moves to the next eligible salesperson, then the sales manager is told. `Blocked: SRS OQ-07` — the notice mechanism is not stated. `Blocked: SRS OQ-17` — whether "the sales manager" is the `sales manager` role, and whether there is one, is not stated.
- [ ] **AC20.7** — Given a lead's deadline is computed, when the start point is read, then it follows the rule for where the clock starts. `Blocked: SRS OQ-15` — whether the 2 working hours run from lead creation or from assignment is not stated.
- [ ] **AC20.8** — Given a lead is moved on, when the next person is chosen, then the choice follows the rule for who "next eligible" is. `Blocked: SRS OQ-21` — what "next eligible" means when the next person is also unavailable is not stated. `Blocked: BRD OQ-20` — how many times one lead may move before it stops is not stated.

## Technical Notes

- SRS-025 (a lead not moved to `contacted` within 2 working hours goes to the next eligible salesperson), SRS-026 (the manager is told), SRS-027 (the clock counts only shift hours on working days), SRS-028 (worked example: 21:30 Thursday is due 11:30 Sunday), SRS-061 (Friday and Saturday are the weekend) and SRS-062 (dates and deadlines are judged in Dhaka time, UTC+6).
- ADR 0006 — the deadline is computed, not stored as a fixed offset: it walks forward through shift hours on working days, in the judging zone of ADR 0002. The two shifts are 10:00–16:00 and 16:00–22:00; Friday and Saturday contribute nothing.
- ADR 0001 — Friday and Saturday are the weekend and Sunday is a working day. ADR 0002 — timestamps are stored in UTC and judged in `Asia/Dhaka` (UTC+6). The clock is injected, so nothing in a rule calls `DateTime.UtcNow` and the 21:30 Thursday → 11:30 Sunday example is provable at a fixed instant.
- ADR 0006 "Left open" — whether the shift times are local wall-clock or UTC instants is SRS OQ-05 / GR-027, and the deadline arithmetic depends on it; whether a lead already in a stage past `contacted` is exempt from the job is SRS OQ-37 / GR-035.
- ADR 0006 — every reassignment writes to `lead_owner_history` and notifies the manager, and the reassignment runs inside the same `SERIALIZABLE` lock as ADR 0004 and ADR 0010, so the job and a concurrent `POST /leads` cannot interleave. The notice is written after the commit, never inside the transaction.
- `aidlc-docs/inception/application-design/sequence.md` — the per-minute job's first query finds leads past their deadline counting only shift hours on working days, judged in Dhaka, and each move runs the same `SERIALIZABLE` path as `POST /leads`.
- `aidlc-docs/inception/application-design/uml.md` §2 — requirement 11's reassignment is a transition on the owner, not on the stage; the stage stays `new` the whole time.
- `aidlc-docs/epics.md` §5 "Blocked on" carries `Blocked: SRS OQ-15`, `Blocked: SRS OQ-05`, `Blocked: SRS OQ-21`, `Blocked: BRD OQ-20`, `Blocked: SRS OQ-07` and `Blocked: SRS OQ-17` for this story. ADR 0003 — a record outside scope answers 404, never 403. ADR 0011 — every route answers without a token.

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
| A lead arriving 21:30 Thursday (AC20.2) | Due 11:30 Sunday — Friday and Saturday contribute no shift hours and only 10:00–16:00 and 16:00–22:00 on working days count |
| Time outside the two shifts (AC20.4) | It does not count towards the 2 working hours |
| Where the clock starts (AC20.7) | Unresolved — `SRS OQ-15` / GR-036; whether the 2 working hours run from lead creation or from assignment is not stated |
| What "next eligible" means when the next candidate is also unavailable (AC20.8) | Unresolved — `SRS OQ-21` / GR-037; whether the lead waits, escalates or repeats the cycle is not stated |
| How many times one lead may move (AC20.8) | Unresolved — `BRD OQ-20` / GR-038; no limit is stated |
| The manager notice on a move (AC20.6) | Unresolved — `SRS OQ-07` / GR-053 for the mechanism, and `SRS OQ-17` / GR-022 for who "the sales manager" is |

## Out of Scope

- The eligibility conditions and the seniority gate a moved lead is routed by — stories 015 and 016.
- The ranking the reassignment reuses — story 017.
- The per-minute job that performs the move, and its schedule — story 021; the trigger is GR-009 and the container shape is GR-008.
- The `contacted` stage move and `first_contacted_at` themselves — unit 002-leads-and-lifecycle.
- The report that measures how fast each lead was first contacted — unit 005-reports-and-targets.

## Proven By

- **QA-109** — AC20.1
- **QA-110** — AC20.2
- **QA-111** — AC20.3
- **QA-112** — AC20.4
- **QA-113** — AC20.5
- **QA-114** — AC20.6
- **QA-115** — AC20.7
- **QA-116** — AC20.8
