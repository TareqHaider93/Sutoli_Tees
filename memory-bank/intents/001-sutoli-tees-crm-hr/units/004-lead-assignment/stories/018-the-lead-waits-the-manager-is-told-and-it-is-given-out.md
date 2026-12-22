---
id: 018-the-lead-waits-the-manager-is-told-and-it-is-given-out
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 004-lead-assignment
implemented: false
---

# Story: 018-the-lead-waits-the-manager-is-told-and-it-is-given-out

## User Story

**As a** sales manager
**I want** a lead with nobody eligible checked in to wait and to tell me
**So that** no lead is quietly parked on a person who is not there and none is silently lost.

## Acceptance Criteria

- [ ] **AC18.1** — Given no eligible salesperson is checked in, when a new lead arrives, then the lead waits and has no owner.
- [ ] **AC18.2** — Given a lead is waiting, when the assignment is attempted, then the lead is not given to an ineligible person and never to a salesperson who has checked out.
- [ ] **AC18.3** — Given a lead is waiting, when the assignment completes, then the sales manager gets an in-app notice. `Blocked: SRS OQ-07` — the notice mechanism is not stated. `Blocked: SRS OQ-17` — whether "the sales manager" is the `sales manager` role, and whether there is exactly one such person, is not stated.
- [ ] **AC18.4** — Given a lead is waiting and an eligible salesperson then checks in, when the check-in completes, then the waiting lead is given out to an eligible salesperson.
- [ ] **AC18.5** — Given a lead is waiting, when an ineligible person checks in, then the lead keeps waiting, because a check-in by someone ineligible does not release it.
- [ ] **AC18.6** — Given more than one lead is waiting, when more than one eligible salesperson checks in, then the leads are given out in a deterministic order. `Blocked: BRD OQ-21` — in what order several waiting leads are given out when several people check in is not stated.
- [ ] **AC18.7** — Given a lead is waiting, when the response to creating it is returned, then the status code is one the module rules permit. `Blocked: SRS OQ-13` — what `POST /leads` answers when no salesperson is eligible is not stated.

## Technical Notes

- SRS-021 (the lead waits and is not assigned to an ineligible person), SRS-022 (the sales manager gets an in-app notice), SRS-023 (a waiting lead is given out at the next check-in) and SRS-024 (a checked-out salesperson counts as away even if their shift has not ended). SRS-045 names table `notifications` for the notices of SRS-020 and SRS-022.
- ADR 0005 — if no eligible salesperson is checked in the lead waits, the sales manager gets an in-app notice, and the lead is given out at the next check-in. A waiting lead is never assigned to a checked-out salesperson as a fallback. `POST /attendance/check-in` is the trigger point that releases waiting leads.
- ADR 0005 "Left open" — a waiting lead has no owner until a check-in releases it, which is the one exception to "every open lead has one owner"; whether a waiting lead is "open" for the one-owner check, and how it is represented before it has an owner, is SRS OQ-37 / GR-035. Two check-ins racing for one waiting lead is SRS OQ-22 / GR-050.
- ADR 0010 — the release runs through the same assignment path and the same `SERIALIZABLE` transaction as `POST /leads` and the per-minute job: read eligibility, count open leads, rank, write the owner, write a `lead_owner_history` row, commit. No HTTP call and no notice write inside the transaction; the manager notice is written after the commit. A deadlock victim (error 1205) answers 409 with nothing written and the caller may retry.
- `aidlc-docs/inception/application-design/sequence.md` — the `else` branch leaves the lead with no owner, commits, then tells the sales manager; the note on the diagram states the release happens at `POST /attendance/check-in` through the same path and the same lock.
- `aidlc-docs/inception/application-design/uml.md` §4 — the flowchart's `wait` node sets no owner and hands off to the manager notice; the lead state diagram moves `waiting --> new` at the next check-in.
- `aidlc-docs/epics.md` §5 "Blocked on" carries `Blocked: SRS OQ-17`, `Blocked: SRS OQ-22`, `Blocked: BRD OQ-21`, `Blocked: SRS OQ-07`, `Blocked: SRS OQ-13` and `Blocked: SRS OQ-37` for this story.
- ADR 0002 — instants are stored in UTC and judged in `Asia/Dhaka`; the clock is injected. ADR 0003 — a record outside scope answers 404, never 403. ADR 0011 — every route answers without a token, so the caller identity comes from an explicit parameter. Logs carry no password, token or personal data.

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
| Nobody eligible is checked in (AC18.1, AC18.2) | The lead waits with no owner; it is never given to an ineligible person and never to a checked-out salesperson — no fallback |
| The notice mechanism (AC18.3) | Unresolved — `SRS OQ-07` / GR-053; storage, delivery, read state and whether it is polled or pushed are not stated |
| Who "the sales manager" is (AC18.3) | Unresolved — `SRS OQ-17` / GR-022; whether it is the `sales manager` role holder, and whether there is exactly one, is not stated |
| Two check-ins race for one waiting lead (AC18.4) | Unresolved — `SRS OQ-22` / GR-050; the lock serialises them but which salesperson wins is not stated |
| Several waiting leads and several check-ins (AC18.6) | Unresolved — `BRD OQ-21` / GR-051; the order the waiting leads are given out in is not stated |
| The status code when the lead must wait (AC18.7) | Unresolved — `SRS OQ-13` / GR-049; what `POST /leads` answers when nobody is eligible is not stated |

## Out of Scope

- The three eligibility conditions the waiting branch depends on — story 015.
- The seniority gate that can also leave a lead waiting — story 016.
- The ranking the release reuses — story 017.
- The concurrency proof of the release against a simultaneous `POST /leads` — story 019.
- The 2-working-hour clock and the per-minute job that moves a stale lead on — stories 020 and 021.

## Proven By

- **QA-96** — AC18.1
- **QA-97** — AC18.2
- **QA-98** — AC18.3
- **QA-99** — AC18.4
- **QA-100** — AC18.5
- **QA-101** — AC18.6
- **QA-102** — AC18.7
