---
id: 015-a-new-lead-goes-only-to-an-eligible-salesperson
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 004-lead-assignment
implemented: false
---

# Story: 015-a-new-lead-goes-only-to-an-eligible-salesperson

## User Story

**As a** the owner
**I want** a new lead to go only to a salesperson who is rostered for the current shift, checked in and not on approved leave
**So that** a 300-piece lead never again lands on someone who is not there.

## Acceptance Criteria

- [ ] **AC15.1** — Given at least one salesperson is rostered for the current shift, checked in and not on approved leave, when a new lead arrives, then the lead is assigned to one of them. `Blocked: SRS OQ-09` — which day a roster week starts on is not stated, so "the current shift" cannot be resolved. `Blocked: SRS OQ-05` — whether the shift times 10:00–16:00 and 16:00–22:00 are local wall-clock times or UTC instants is not stated.
- [ ] **AC15.2** — Given a salesperson who is not rostered for the current shift, when a new lead arrives, then that salesperson does not receive it. `Blocked: SRS OQ-09` — the roster week boundary is not stated.
- [ ] **AC15.3** — Given a salesperson who is rostered for the current shift but has not checked in, when a new lead arrives, then that salesperson does not receive it. `Blocked: SRS OQ-32` — whether a check-in requires a roster entry for a shift that is currently running, and what happens at a shift boundary, is not stated.
- [ ] **AC15.4** — Given a salesperson who is rostered for the current shift and checked in but has approved leave covering today, when a new lead arrives, then that salesperson does not receive it.
- [ ] **AC15.5** — Given a salesperson who is rostered for the current shift but has checked out while the shift is still running, when a new lead arrives, then that salesperson does not receive it, because a checked-out salesperson counts as away even mid-shift.
- [ ] **AC15.6** — Given a salesperson who has a pending, refused or cancelled leave request, when a new lead arrives and that person is otherwise eligible, then they remain eligible, because only approved leave disqualifies.
- [ ] **AC15.7** — Given all three eligibility conditions hold for one salesperson, when a new lead arrives, then the lead has exactly one owner and never two.

## Technical Notes

- SRS-016 (all three eligibility conditions must hold), SRS-024 (a salesperson who has checked out counts as away even if their shift has not ended) and SRS-066 (only approved leave counts). `POST /leads` runs this assignment — SRS-046.
- ADR 0005 — eligibility is three conditions together: rostered for the current shift, checked in, not on approved leave. The eligibility query joins roster, attendance and approved leave; the seniority gate of story 016 filters on top of it.
- ADR 0005 — a checked-out salesperson is away even mid-shift and is never a fallback. A waiting lead is never assigned to a checked-out salesperson.
- ADR 0010 — the whole decision runs inside one `SERIALIZABLE` transaction: read eligibility, count open leads, rank, write the owner, write a `lead_owner_history` row, commit. No HTTP call and no unrelated query inside it; the notice is written after the commit. A deadlock victim (SQL Server error 1205) answers 409 with nothing written and the caller may retry.
- `aidlc-docs/inception/application-design/uml.md` §4 — the assignment decision flowchart branches on the three conditions and then on the 100-piece gate; `aidlc-docs/inception/application-design/sequence.md` draws the same rule as a request flow with the `SERIALIZABLE` boundary and the 404-never-403 answer for a lead outside scope.
- ADR 0002 — timestamps are stored in UTC and judged in `Asia/Dhaka` (UTC+6); whether the shift times 10:00–16:00 and 16:00–22:00 are Dhaka wall-clock or UTC instants is open — SRS OQ-05 / GR-027. The clock is injected; nothing in a rule calls `DateTime.UtcNow`.
- `aidlc-docs/inception/application-design/erd.md` — the eligibility read touches `roster_entries`, `attendance`, `leave_requests` and `shifts`; the write touches `leads` and `lead_owner_history`. `attendance` carries `checked_in_at` and `checked_out_at`; `leave_requests` carries `status` (pending, approved, refused, cancelled).
- ADR 0011 — sign-in is set up but not connected, so every route answers without a token and no code may read a caller identity from a token claim; the caller identity is an explicit parameter. ADR 0003 — a record outside scope answers 404, never 403. Logs carry no password, token or personal data.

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
| Which day a roster week starts on (AC15.1, AC15.2) | Unresolved — `SRS OQ-09` / GR-028; "the current shift" cannot be resolved without the roster week boundary |
| Whether the shift times are wall-clock or UTC instants (AC15.1) | Unresolved — `SRS OQ-05` / GR-027; ADR 0002 fixes the judging zone and leaves the shift-time shape open |
| A rostered salesperson who has not checked in (AC15.3) | They do not receive the lead; whether a check-in needs a roster entry for a running shift, and what happens at a shift boundary, is unresolved — `SRS OQ-32` / GR-034 |
| A checked-out salesperson while the shift is still running (AC15.5) | Away — a checked-out salesperson counts as away even mid-shift, and is never a fallback |
| A pending, refused or cancelled leave request (AC15.6) | The person stays eligible; only approved leave disqualifies — SRS-066 |
| Two leads arriving at the same moment (AC15.7) | One owner each, never two, because the whole decision runs inside the one `SERIALIZABLE` transaction — ADR 0010 |

## Out of Scope

- The seniority gate and the 100-piece threshold — story 016.
- The fewest-open ranking, the longest-wait tie-break and the notice to the salesperson — story 017.
- The waiting lead when nobody eligible is checked in, and its release at the next check-in — story 018.
- The lead's own fields, stages and lost reason — unit 002-leads-and-lifecycle.
- The roster, the check-in and the leave records the eligibility read consumes — unit 003-shifts-roster-leave-attendance.

## Proven By

- **QA-77** — AC15.1
- **QA-78** — AC15.2
- **QA-79** — AC15.3
- **QA-80** — AC15.4
- **QA-81** — AC15.5
- **QA-82** — AC15.6
- **QA-83** — AC15.7
