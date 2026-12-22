---
id: 019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule
unit: 004-lead-assignment
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 004-lead-assignment
implemented: false
---

# Story: 019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule

## User Story

**As a** the owner
**I want** lead assignment to run inside a lock
**So that** two leads arriving together never both land on the same salesperson and no open lead ever has two owners.

## Acceptance Criteria

- [ ] **AC19.1** — Given two leads arrive at the same moment and one salesperson holds the fewest open leads, when both are assigned, then the second lead sees the count that includes the first lead, so the two do not both go to the same salesperson on the same counts.
- [ ] **AC19.2** — Given two leads arrive at the same moment, when both assignments complete, then each lead has exactly one owner.
- [ ] **AC19.3** — Given an assignment is running, when the read of the open-lead counts and the write of the new owner are examined, then they happen inside one lock and not as two separate steps. The lock is a `SERIALIZABLE` transaction covering the whole decision — `docs/adr/0010-serializable-assignment-lock.md`, ruled by a human on 2026-12-22, closing SRS OQ-14 and GR-048.
- [ ] **AC19.4** — Given the per-minute job moves a lead at the same moment a new lead arrives, when both complete, then neither assignment sees the other's half-finished state, because the job takes the same lock. The lock is the `SERIALIZABLE` transaction of `docs/adr/0010`.
- [ ] **AC19.5** — Given a check-in releases a waiting lead at the same moment a new lead arrives, when both complete, then neither assignment sees the other's half-finished state, because the check-in takes the same lock. The lock is the `SERIALIZABLE` transaction of `docs/adr/0010`.
- [ ] **AC19.6** — Given an assignment completes, when the ownership change is read from history, then exactly one history row was written for it and not two.

## Technical Notes

- SRS-058 (a lead is assigned inside a lock), SRS-059 (two leads arriving at the same moment never break the fewest-open rule of SRS-018) and SRS-060 (every open lead has exactly one owner). All three carry the verification method `concurrency`.
- ADR 0004 decided the requirement — assignment runs inside a lock and every open lead has exactly one owner — and left the mechanism open. ADR 0010 closed it by a human ruling on 2026-12-22, closing GR-048 and ADR 0004's "Left open" section: the assignment decision runs inside one transaction at `SERIALIZABLE` isolation. SRS OQ-14 / GR-048 is answered, and the source criterion text was corrected to say so.
- ADR 0010 — the transaction covers the whole decision as one unit of work, in this order: begin at `SERIALIZABLE`, read eligibility, count open leads per eligible salesperson and break the tie by longest wait, write the owner on the lead, write a `lead_owner_history` row, commit. It covers nothing else: no HTTP call, no notice write and no unrelated query inside it, and the notice is written after the commit.
- ADR 0010 — three callers take the one path and the one lock: `POST /leads`, the per-minute job and the check-in that releases a waiting lead. There is no second implementation of the fewest-open ranking rule.
- ADR 0010 — deadlock is possible. SQL Server raises error 1205 when it chooses a victim; the assignment path catches it and answers `409`, nothing is written, and a retry at the caller is the correct response, not a `500`. The error body is `{"errors":[{field,code,message}]}`.
- ADR 0010 — the API tests that prove the lock must run against SQL Server. SQLite serialises writes at the file level, so a concurrency test on SQLite passes whether or not the isolation level is raised. The test must fail when the isolation level is dropped, otherwise it guards nothing. `src/tests/SutoliTees.Api.Tests/` carries `SqlServerApiFactory` for exactly these tests and `SqliteApiFactory` for the fast CRUD majority; `SqlServerApiFactory` is skipped unless `ConnectionStrings__Sutoli` is set.
- `aidlc-docs/inception/application-design/sequence.md` — draws the `SERIALIZABLE` boundary, the three callers, the 409 deadlock branch and the notice after the commit, and states the same SQLite caveat for this story.
- ADR 0010 "Left open" — GR-009 the scheduling mechanism for the per-minute job, and GR-008 whether the worker is its own container; the intended shape is an in-process `BackgroundService` on a `PeriodicTimer` with one API instance in compose, and that shape is still a ruling. ADR 0011 — every route answers without a token. Logs carry no password, token or personal data.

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
| Two leads arriving at the same moment (AC19.1, AC19.2) | The second lead sees the count that includes the first, so the two do not both go to the same salesperson on the same counts; each lead has exactly one owner |
| The per-minute job moves a lead at the same moment a new lead arrives (AC19.4) | Neither assignment sees the other's half-finished state, because the job takes the same `SERIALIZABLE` lock as `POST /leads` — ADR 0010 |
| A check-in releases a waiting lead at the same moment a new lead arrives (AC19.5) | Neither assignment sees the other's half-finished state, because the check-in takes the same `SERIALIZABLE` lock — ADR 0010 |
| SQL Server chooses this transaction as a deadlock victim (error 1205) | Rolled back, nothing written, the API answers 409 and the caller may retry — ADR 0010; a `500` is not the answer |
| The concurrency proof is run on SQLite | Invalid — SQLite serialises writes, so the test passes with no lock at all; the test must run against real SQL Server and must fail when the isolation level is dropped |
| The assignment completes and history is read (AC19.6) | Exactly one `lead_owner_history` row was written for it, not two — the history write is inside the same transaction as the owner change |

## Out of Scope

- The eligibility conditions and the seniority gate the transaction reads — stories 015 and 016.
- The fewest-open ranking and the longest-wait tie-break the lock protects — story 017.
- The waiting lead's own behaviour and the manager notice — story 018.
- The deadline arithmetic and the job's schedule — stories 020 and 021; the trigger is GR-009 and the container shape is GR-008.
- The history row's own schema — whether it records a reason, and which parties it records, is ERD open question 15 / GR-061, and unit 002 owns the table.

## Proven By

- **QA-103** — AC19.1
- **QA-104** — AC19.2
- **QA-105** — AC19.3
- **QA-106** — AC19.4
- **QA-107** — AC19.5
- **QA-108** — AC19.6
