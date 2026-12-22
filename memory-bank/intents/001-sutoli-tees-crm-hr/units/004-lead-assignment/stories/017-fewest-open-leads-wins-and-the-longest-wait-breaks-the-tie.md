---
id: 017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 004-lead-assignment
implemented: false
---

# Story: 017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie

## User Story

**As a** the owner
**I want** a new lead spread by how much each eligible salesperson is already carrying
**So that** work is not decided by who happened to see the group chat.

## Acceptance Criteria

- [ ] **AC17.1** — Given two eligible salespeople hold different numbers of open leads, when a new lead arrives, then it goes to the one holding the fewest open leads.
- [ ] **AC17.2** — Given two eligible salespeople hold the same number of open leads, when a new lead arrives, then it goes to the one who has waited longest since their last lead.
- [ ] **AC17.3** — Given a salesperson receives a lead, when the assignment completes, then that salesperson gets an in-app notice. `Blocked: SRS OQ-07` — how a notice is stored, delivered and read, and whether it is polled or pushed, is not stated.
- [ ] **AC17.4** — Given a salesperson receives a lead, when their open leads are counted afterwards, then the new lead is included in that person's count, so the next lead sees the updated figure.
- [ ] **AC17.5** — Given a lead is assigned, when its owner is read, then exactly one owner is held and no lead carries two owners.
- [ ] **AC17.6** — Given a salesperson has never held a lead, when the tie-break compares them with someone who has, then the answer follows the rule for a person with no last lead. `Blocked: SRS OQ-41` — what the wait is measured from when a salesperson has never held a lead, and whether it reads the lead's arrival time or its assignment time, is not stated.
- [ ] **AC17.7** — Given two eligible salespeople are compared, when their open leads are counted, then the count covers the scope the rule uses. `Blocked: SRS OQ-37` — which of the five stages count as an open lead is not stated. `Blocked: BRD OQ-16` — whether the count covers all time, the current month or another window is not stated.

## Technical Notes

- SRS-018 (fewest open leads receives the lead, verification `unit`), SRS-019 (on a tie the one who has waited longest since their last lead, verification `unit`) and SRS-020 (the salesperson who receives a lead gets an in-app notice, verification `manual`; the notice mechanism is unchosen — OQ-07).
- ADR 0005 — the ranking order is fixed: fewest open leads first, then the longest wait since the last lead. The eligibility query joins roster, attendance and approved leave and the seniority gate filters on top; the whole selection runs inside the lock of ADR 0004.
- ADR 0010 — read eligibility, count open leads per eligible salesperson, break the tie by longest wait, write the owner, write a `lead_owner_history` row, commit — all inside one `SERIALIZABLE` transaction that covers the decision and nothing else. The notice of AC17.3 is written after the commit, never inside the transaction, so a failing notice can never roll back an assignment.
- `aidlc-docs/inception/application-design/sequence.md` — the request flow ranks the candidates inside the transaction and only then writes the owner and the history row; the notice arrow sits after the `COMMIT`.
- `aidlc-docs/inception/application-design/erd.md` — `lead_owner_history` carries `changed_at` (stored in UTC, shown in Dhaka time) and `employees` appears on each side of a change; `leads.stage` is `new, contacted, quotation, won, lost`. Whether a history row records the reason, and which parties it records, is ERD open question 15 / GR-061.
- ADR 0002 — `changed_at` and every judged instant are stored in UTC and judged in `Asia/Dhaka`; the clock is injected, so the tie-break's exact timestamp is provable at a fixed instant.
- ADR 0003 — a record outside scope answers 404, never 403. ADR 0011 — routes are open, no caller identity from a token claim. Logs carry no password, token or personal data; every ownership change writes a `lead_owner_history` row (§Build item 11).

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
| The tie-break for a salesperson who has never held a lead (AC17.6) | Unresolved — `SRS OQ-41` / GR-039; what the wait is measured from, and whether it reads the lead's arrival time or its assignment time, is not stated |
| Which stages count as an open lead (AC17.7) | Unresolved — `SRS OQ-37` / GR-035; which of the five stages count is not stated |
| The window the open-lead count covers (AC17.7) | Unresolved — `BRD OQ-16` / GR-041; all time, the current month or another window is not stated |
| The notice mechanism (AC17.3) | Unresolved — `SRS OQ-07` / GR-053; storage, delivery, read state and whether it is polled or pushed are not stated |
| The next lead after an assignment (AC17.4) | The new lead is included in that person's count, so the next lead sees the updated figure — the count is read inside the same transaction that wrote the owner |
| A lead read after assignment (AC17.5) | Exactly one owner, never two — the invariant the `SERIALIZABLE` transaction of ADR 0010 protects |

## Out of Scope

- The three eligibility conditions and the seniority gate — stories 015 and 016.
- The waiting lead when nobody eligible is checked in, and the manager notice — story 018.
- The concurrency proof of the ranking under two simultaneous leads — story 019.
- The `notifications` table's column design — SRS OQ-34; the notice surface on the front end — unit 006-web-and-e2e.
- The report that counts won, open and lost leads per salesperson — unit 005-reports-and-targets.

## Proven By

- **QA-89** — AC17.1
- **QA-90** — AC17.2
- **QA-91** — AC17.3
- **QA-92** — AC17.4
- **QA-93** — AC17.5
- **QA-94** — AC17.6
- **QA-95** — AC17.7
