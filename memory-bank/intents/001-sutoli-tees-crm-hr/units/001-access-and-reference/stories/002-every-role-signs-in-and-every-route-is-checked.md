---
id: 002-every-role-signs-in-and-every-route-is-checked
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 001-access-and-reference
implemented: false
---

# Story: 002-every-role-signs-in-and-every-route-is-checked

## User Story

**As a** an employee of any role
**I want** to sign in with my own login and be allowed only my own actions
**So that** nobody can reach another person's records by guessing a route.

## Acceptance Criteria

- [ ] **AC2.1** — Given an employee record with a login exists, when that person submits their credentials, then they are signed in and the server knows their role. `Blocked: SRS OQ-06` — the authentication mechanism and the shape of the session or token are not stated.
- [ ] **AC2.2** — Given an employee record exists, when the stored login is read from the store, then the password is not held in plain text. `Blocked: SRS OQ-06` — the hashing algorithm and the password policy are not stated.
- [ ] **AC2.3** — Given a caller is not signed in, when they call any route, then the server answers 401 and no data is returned.
- [ ] **AC2.4** — Given a signed-in person calls a route their role does not allow, when the server checks the route, then the request is refused without reaching the data. `Blocked: SRS OQ-25` — which actions each of the four roles may take is not enumerated anywhere, and the status code for a signed-in caller whose role is not allowed follows from that matrix.
- [ ] **AC2.5** — Given a sign-in attempt with a wrong password, when the server answers, then the answer does not reveal whether the login identifier exists.
- [ ] **AC2.6** — Given a signed-in person calls a route, when the request is processed, then the role check runs on the server and not only in the browser, so the same call made without the browser is refused identically.

## Technical Notes

- SRS-085 (sign-in for every role), SRS-086 (passwords stored hashed), SRS-087 (every route checked on the server) and SRS-035 (each role allowed only its own actions). SRS-090 lists 401, 403, 404 and 409 as the other valid answers.
- ADR 0011 — the scheme is ruled as JWT bearer with ASP.NET Core Identity, but the wiring does not land now: `UseAuthentication`, `UseAuthorization`, `[Authorize]` and `POST /auth/login` are absent, so **every route answers without a token** and no code may read a caller identity from a token claim. §Build item 7 is unsatisfied until the connecting commit lands, and the 401 path is added to the API tests in that commit.
- `aidlc-docs/epics.md` §E01 "Blocked on" carries `Blocked: SRS OQ-06`, `Blocked: personas OQ-50` and `Blocked: SRS OQ-25`. GR-010, GR-011 and GR-012 track the mechanism, the login identifier and the role-to-action matrix.
- ADR 0003 — the route check and the scope filter both run on the server, and a record outside scope answers 404, never 403, so a response does not reveal that a record exists.
- AC2.5's answer must be indistinguishable for an existing and a nonexistent login identifier; SRS-096 keeps logs free of passwords, tokens and personal data, so a failed sign-in logs no credential.
- `aidlc-docs/epics.md` §E01 lists no endpoint for sign-in or employees among the brief's key endpoints — `Blocked: SRS OQ-35` / GR-066.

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
| The caller is not signed in (AC2.3) | 401 on every route, and no data is returned |
| The password is wrong (AC2.5) | The answer does not reveal whether the login identifier exists |
| The stored login is read from the store (AC2.2) | The password is not held in plain text; the hashing algorithm and password policy are unresolved — `SRS OQ-06` / GR-010 |
| The token or session shape is needed (AC2.1) | Unresolved — `SRS OQ-06` / GR-010 for the shape and lifetime, GR-011 for the login identifier |
| A signed-in caller reaches a route their role does not allow (AC2.4) | Refused before the data; the status code is unresolved — `SRS OQ-25` / GR-012, because it follows from the role-to-action matrix |
| The same call is made without the browser (AC2.6) | Refused identically — the check runs on the server, never only in the browser |

## Out of Scope

- The employee record itself — story 001 owns role, seniority and login storage.
- The per-user and per-manager-team scope, and the 404 answer for another person's record — story 004 owns it.
- Which actions each of the four roles may take — a human ruling, GR-012; no agent enumerates the matrix.
- The seed of users per role, and the seeded-users list in the README — the unit's seed deliverable; the volumes are GR-078 and the identities are GR-025.
- The sign-in screen — unit 006-web-and-e2e.

## Proven By

- **QA-07** — AC2.1
- **QA-08** — AC2.2
- **QA-09** — AC2.3
- **QA-10** — AC2.4
- **QA-11** — AC2.5
- **QA-12** — AC2.6
