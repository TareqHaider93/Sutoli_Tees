---
id: 001-access-and-reference
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
type: ddd-construction-bolt
status: in-progress
stories:
  - 001-employee-records-with-role-seniority-and-login
  - 002-every-role-signs-in-and-every-route-is-checked
  - 003-a-salesperson-reads-a-customers-history
  - 004-a-record-that-is-not-yours-answers-404
created: '2026-12-22T00:00:00Z'
started: '2026-12-23T07:22:38Z'
completed: null
current_stage: model
stages_completed:
  - name: model
    completed: '2026-12-23T07:34:49Z'
    artifact: ddd-01-domain-model.md
  - name: design
    completed: '2026-12-23T07:56:23Z'
    artifact: ddd-02-technical-design.md
  - name: adr
    completed: '2026-12-23T08:04:00Z'
    artifact: none
  - name: implement
    completed: '2026-12-23T08:54:42Z'
    artifact: src/api/SutoliTees/
  - name: test
    completed: '2026-12-23T08:57:25Z'
    artifact: ddd-03-test-report.md
  - name: model (pass 2, story 003)
    completed: '2026-12-23T09:11:49Z'
    artifact: ddd-01-domain-model.md
  - name: design (pass 2, story 003)
    completed: '2026-12-23T09:19:28Z'
    artifact: ddd-02-technical-design.md
  - name: adr (pass 2, story 003)
    completed: '2026-12-23T09:24:24Z'
    artifact: none
  - name: implement (pass 2, story 003)
    completed: '2026-12-23T09:27:04Z'
    artifact: src/api/SutoliTees/
  - name: test (pass 2, story 003)
    completed: '2026-12-23T09:28:05Z'
    artifact: ddd-03-test-report.md
  - name: model (pass 3, story 004)
    completed: '2026-12-23T09:33:28Z'
    artifact: ddd-01-domain-model.md
  - name: design (pass 3, story 004)
    completed: '2026-12-23T09:34:52Z'
    artifact: ddd-02-technical-design.md
  - name: implement (pass 3, story 004)
    completed: '2026-12-23T13:40:12Z'
    artifact: src/api/SutoliTees/
  - name: test (pass 3, story 004)
    completed: '2026-12-23T13:45:00Z'
    artifact: ddd-03-test-report.md
  - name: model (pass 4, story 002)
    completed: '2026-12-23T13:48:13Z'
    artifact: ddd-01-domain-model.md
  - name: design (pass 4, story 002)
    completed: '2026-12-23T13:55:00Z'
    artifact: ddd-02-technical-design.md
  - name: adr (pass 4, story 002)
    completed: '2026-12-23T13:55:07Z'
    artifact: none
  - name: implement (pass 4, story 002)
    completed: '2026-12-23T14:20:21Z'
    artifact: src/api/SutoliTees/
  - name: test (pass 4, story 002)
    completed: '2026-12-23T20:42:53Z'
    artifact: ddd-03-test-report.md
requires_bolts: []
enables_bolts:
  - 002-leads-and-lifecycle
  - 003-shifts-roster-leave-attendance
  - 004-lead-assignment
  - 005-reports-and-targets
  - 006-web-and-e2e
requires_units: []
blocks: false
complexity:
  avg_complexity: 3
  avg_uncertainty: 2
  max_dependencies: 2
  testing_scope: 3
---

# Bolt: 001-access-and-reference

## Overview

The reference data every later rule reads, and the boundary that decides whose records a caller may
see at all. `employees` carries the role, the seniority and the login; `customers` exists so a lead
can hang on it and carry a history. Two of the ten tables the brief names — no eleventh.

The bolt also delivers the two contracts every other bolt consumes: the typed error body
`{"errors":[{field,code,message}]}`, and the rule that a record outside the caller's scope answers
**404 with a body indistinguishable from a record that does not exist**.

## Objective

Deliver the employee and customer reference data, the four roles, the per-user and per-manager-team
scope applied in the data-access layer, the 404 rule, the typed error contract, and the migration and
seed — with sign-in connected by ADR 0014: `POST /auth/login` (ADR 0023) and the role-to-action
matrix (ADR 0013).

## Stories Included

- **001-employee-records-with-role-seniority-and-login**: An owner keeps employee records with role, seniority and login (Must)
- **002-every-role-signs-in-and-every-route-is-checked**: Every role signs in and every route is checked on the server (Must)
- **003-a-salesperson-reads-a-customers-history**: A salesperson reads a customer's history before calling (Must)
- **004-a-record-that-is-not-yours-answers-404**: A record that is not yours answers the same as one that does not exist (Must)

## Bolt Type

**Type**: DDD Construction Bolt
**Definition**: `.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`

## Stages

- [x] **1. model**: Complete (passes 1–4; latest 2026-12-23T13:48:13Z, story 002) → ddd-01-domain-model.md
- [x] **2. design**: Complete (passes 1–4; latest 2026-12-23T13:55:00Z) → ddd-02-technical-design.md
- [x] **3. adr**: Skipped (every pass) - no ADRs; the GR-023 ruling is in the gap register → adr-{n}-{slug}.md — optional, zero or more
- [x] **4. implement**: Complete (passes 1–4; latest 2026-12-23T14:20:21Z, the connecting commit) → src/api/SutoliTees/
- [x] **5. test**: Complete (passes 1–4; latest 2026-12-23T20:42:53Z) → ddd-03-test-report.md — passes 1–3 report runs; **pass 4's tests are written and were not run by the agent**

## Dependencies

### Requires

- — none. This bolt is first in the dependency order and needs no other bolt.

### Enables

- **002-leads-and-lifecycle** — a lead names a customer and belongs to an owner, and is read through
  the scope filter and the 404 rule this bolt delivers
- **003-shifts-roster-leave-attendance** — the roster, leave and attendance rows all hang on an
  employee, and this bolt delivers the error contract that unit answers with
- **004-lead-assignment** — eligibility and the seniority gate both read the employee record
- **005-reports-and-targets** — the report is per salesperson and the target sits on the employee record
- **006-web-and-e2e** — every surface is scoped, and the not-found state the screens show is this
  bolt's 404

## Success Criteria

- [ ] All four stories implemented
- [ ] All acceptance criteria met, with one test each named after the criterion it proves
- [ ] All tests passing
- [ ] Code reviewed
- [ ] The OpenAPI document regenerated and committed
- [ ] The migration and the seed committed

## Notes

- **Sign-in is connected by ADR 0014, superseding ADR 0011** — `POST /auth/login` (ADR 0023) issues
  the JWT in an HttpOnly, SameSite=Strict cookie; every route carries a check from ADR 0013's
  matrix; 401, 403 and 404 follow ADR 0018. The connecting commit landed with pass 4
  (2026-12-23T14:20:21Z). **ADR 0026 adds `POST /auth/logout` and `GET /auth/me`** and amends ADR
  0023's note that no sign-out route was added; both are mapped in `Endpoints/AuthEndpoints.cs` and
  admitted in `scripts/guard-scope.mjs` at source.
- **The 404 rule is the hard part, because it is a negative.** A body that differs in any way between
  "does not exist" and "not yours" leaks that a record is there — and a salesperson who could read a
  colleague's lead list would see how many open leads each colleague holds, which is the very number
  the assignment rule ranks on.
- **The scope boundary is ruled** — ADR 0012 (GR-013, GR-014): the owner sees every record; a
  manager's team is the `manager` column. ADR 0013 (GR-012) rules the role-to-action matrix.
- **The questions behind the remaining `Blocked:` markers are answered** — SRS OQ-30 (AC1.5, page
  size: default 20, maximum 100, clamped) and BRD OQ-37 (AC3.2, a customer's history: every lead
  naming that customer plus a contact log in `customer_notes`). The markers stay in the story files;
  only a human lifts one. **AC3.2's table is ruled but not built**: ADR 0015 named `customer_notes`
  as the eleventh table and no entity, configuration or migration exists for it. GR-010's remaining
  parts (lockout duration, hashing algorithm, token lifetime) stay open.
- **The seed is a deliverable, not a fixture.** The migration and the seed must produce the four
  roles, 5 salespeople of whom 2 are senior, and 6 operators.
