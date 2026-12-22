---
id: 001-employee-records-with-role-seniority-and-login
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 001-access-and-reference
implemented: false
---

# Story: 001-employee-records-with-role-seniority-and-login

## User Story

**As a** the owner
**I want** every person who works here held as an employee record carrying their role, their seniority and their login
**So that** every later rule can ask who a person is and what they may do.

## Acceptance Criteria

- [ ] **AC1.1** — Given the owner is signed in, when they submit a new employee carrying a role, a seniority and a login, then the employee record is stored and carries all three values.
- [ ] **AC1.2** — Given an employee record exists, when the owner reads it, then the role, the seniority and the login identifier are returned exactly as stored.
- [ ] **AC1.3** — Given a new employee is submitted with no role, when the server checks the input, then the server answers 422 naming the role field and no employee record is stored.
- [ ] **AC1.4** — Given a new employee is submitted with a role outside owner, sales manager, salesperson and operator, when the server checks the input, then the server answers 422 naming the role field and no employee record is stored.
- [ ] **AC1.5** — Given more employees exist than one page holds, when the owner lists them, then the list is paged. `Blocked: SRS OQ-30` — the page size, its default and its maximum are not stated.
- [ ] **AC1.6** — Given an employee's name is written in Bangla, when it is saved and read back, then every character is returned unchanged.

## Technical Notes

- SRS-007 states the capability, SRS-039 the table `employees`, and SRS-031, SRS-032, SRS-033 and SRS-034 the four roles `owner`, `sales manager`, `salesperson` and `operator`. No fifth role exists anywhere in the sources.
- `aidlc-docs/inception/application-design/erd.md` draws `employees` with `name`, `role`, `seniority` and `login`. `seniority` carries `~`: its values are not enumerated — SRS OQ-28 / GR-023.
- SRS-089 answers a bad input with 422 naming the bad fields, and SRS-088 checks every input on the server. The error body is the typed contract `{"errors":[{field,code,message}]}`; AC1.3 and AC1.4 name the role field.
- SRS-092 pages every list that can grow and SRS-093 makes lists sortable or filterable. The page size, its default and its maximum are unresolved — SRS OQ-30 / GR-079.
- ADR 0011 — sign-in is set up but not connected, so every route answers without a token. "The owner is signed in" must be read as an explicit caller-identity parameter, never a token claim, until the connecting commit lands.
- ADR 0002 — timestamps are stored in UTC and judged in `Asia/Dhaka`. SRS-065 makes names work in Bangla as well as English; SRS-096 keeps logs free of passwords, tokens and personal data.

## Dependencies

### Requires
- — none

### Enables
- 002-leads-and-lifecycle
- 003-shifts-roster-leave-attendance
- 004-lead-assignment
- 005-reports-and-targets
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A role outside the four is submitted (AC1.4) | 422 naming the role field; no employee record is stored |
| The role is absent entirely (AC1.3) | 422 naming the role field; no employee record is stored |
| The list outgrows one page (AC1.5) | The list is paged; the page size, default and maximum are unresolved — `SRS OQ-30` / GR-079 |
| A name is written in Bangla (AC1.6) | Every character is returned unchanged, saving through printing — SRS-065 |
| The seniority value is chosen at write time (AC1.1) | Unresolved — `SRS OQ-28` / GR-023; what makes a salesperson senior, and whether seniority applies to operators, is not stated |
| The login identifier is chosen at write time (AC1.1) | Unresolved — GR-011; whether it is an email address, a username or something else is not stated |

## Out of Scope

- Sign-in itself, the hashing algorithm and the per-route role check — story 002 owns them.
- The customer record and the customer history — story 003 owns them.
- The scope filter that decides whose employee and lead records a caller may read — story 004 owns it.
- The seed of the four roles, 5 salespeople of whom 2 are senior, and 6 operators — the unit's migration and seed deliverable; which 2 are senior is GR-024.
- The employee list surface on screen — unit 006-web-and-e2e.

## Proven By

- **QA-01** — AC1.1
- **QA-02** — AC1.2
- **QA-03** — AC1.3
- **QA-04** — AC1.4
- **QA-05** — AC1.5
- **QA-06** — AC1.6
