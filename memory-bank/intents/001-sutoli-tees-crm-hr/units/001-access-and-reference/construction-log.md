---
unit: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-23T20:42:53Z'
---

# Construction Log: Access and Reference

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 001-access-and-reference | 001, 002, 003, 004 | feature |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | Plan recorded | No bolt was split, appended, reordered or rescoped | The plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 001-access-and-reference | 001, 002, 003, 004 | in-progress | 2026-12-23 |

## Execution History

- **2026-12-23T07:22:38Z**: 001-access-and-reference started - Stage 1: model. This pass covers story 001 only; stories 003, 004 and 002 follow in that order. Option 1 was chosen: no HTTP endpoint for employees (GR-066 is open), so story 001 is proven at the service and data level.
- **2026-12-23T07:34:49Z**: 001-access-and-reference stage-complete - model → design. GR-023 first half ruled by
  Kashfia: seniority is a yes/no senior flag.
- **2026-12-23T07:56:23Z**: 001-access-and-reference stage-complete - design → adr. The `employees` column design
  was approved, and the GR-023 ruling was recorded in `aidlc-docs/gap-register.md`.
- **2026-12-23T08:04:00Z**: 001-access-and-reference stage-complete - adr → implement. No ADRs were created: the
  GR-023 ruling and the column design are already recorded with their reasons.
- **2026-12-23T08:54:42Z**: 001-access-and-reference stage-complete - implement → test (story 001).
- **2026-12-23T08:57:25Z**: 001-access-and-reference pass 1 complete (story 001): all five stages done. The bolt
  stays in-progress, and pass 2 (story 003) restarts at model. bolt-complete.cjs is not run until
  all four stories are done.
- **2026-12-23T09:09:34Z**: 001-access-and-reference pass 2 started (story 003) - Stage 1: model.
- **2026-12-23T09:11:49Z**: 001-access-and-reference pass 2 stage-complete - model → design. Ruled by Kashfia: a
  customer's name is required (422 naming `name`).
- **2026-12-23T09:19:28Z**: 001-access-and-reference pass 2 stage-complete - design → adr. `customers` with name
  only was approved. A contact field was considered and left to a ruling on GR-063.
- **2026-12-23T09:24:24Z**: 001-access-and-reference pass 2 stage-complete - adr → implement. No ADR-worthy decisions.
- **2026-12-23T09:27:04Z**: 001-access-and-reference pass 2 stage-complete - implement → test (story 003).
- **2026-12-23T09:28:05Z**: 001-access-and-reference pass 2 complete (story 003): all five stages done. AC3.3 lands
  with bolt 002, and AC3.2 is blocked on GR-063. Next is pass 3 (story 004), which needs rulings on
  GR-013, GR-014 and GR-015.
- **2026-12-23T09:30:52Z**: 001-access-and-reference pass 3 started (story 004) - Stage 1: model. Planned to stop
  after design: every criterion needs leads (bolt 002) or a ruling (GR-013, GR-014).
- **2026-12-23T09:33:28Z**: 001-access-and-reference pass 3 stage-complete (story 004) - model -> design
- **2026-12-23T09:34:52Z**: 001-access-and-reference pass 3 paused after design (story 004), as planned.
  Implement and test move to bolt 002 with `LeadRepository`; AC4.3 and AC4.5 wait on GR-014 and GR-013.
- **2026-12-23T09:42:05Z**: story 004 implementation moved into bolt 002 pass 1, with story 005 (Kashfia, 2026-12-23).
- **2026-12-23T09:52:01Z**: story 004 AC4.1, AC4.2, AC4.4 built and tested in bolt 002 pass 1. AC4.3 and AC4.5 still blocked.
- **2026-12-23T13:40:12Z**: 001-access-and-reference pass 3 stage-complete - implement → test (story 004). ADR 0012 (GR-013, GR-014) and ADR 0018 (GR-015) applied: `VisibleTo` has the three branches (owner sees all, sales manager sees their team through the `manager` column, everyone else only their own) and `employees` gains the nullable self-referencing `manager` column; a record outside scope still answers 404.
- **2026-12-23T13:45:00Z**: 001-access-and-reference pass 3 stage-complete (story 004) - test → model (pass 4, story 002). AC4.3 and AC4.5 tests written against ADR 0012 (`a_sales_manager_asking_for_a_record_outside_their_team_gets_404`, `the_owner_sees_a_record_belonging_to_another_person`). HUMAN checkpoint; the suite is run by the human.
- **2026-12-23T13:48:13Z**: 001-access-and-reference pass 4 stage-complete (story 002) - model → design. ADR 0014 (GR-011, GR-010 in part), ADR 0013 (GR-012, GR-016, GR-017), ADR 0018 (GR-015) and ADR 0023 (GR-089, GR-090) transcribed: `POST /auth/login`, email identifier, ratified password policy, four-role matrix, 401/403/404, HttpOnly SameSite=Strict cookie with `employee_id` claim. AC2.1, AC2.2 and AC2.4 markers closed by those ADRs; GR-010 remainder open. HUMAN checkpoint.
- **2026-12-23T13:55:00Z**: 001-access-and-reference pass 4 stage-complete (story 002) - design → adr. `POST /auth/login` request/response, HttpOnly SameSite=Strict cookie (GR-090), claims `employee_id` and `role`, pipeline order `UseAuthentication` then `UseAuthorization`, `X-Employee-Id` retired and CallerResolver reading the cookie-borne claim, per-role-set authorization policies from ADR 0013, 401/403/404 per ADR 0018, no logout route, tests log in and carry the cookie. GR-010 remainder (token lifetime, lockout duration, hashing algorithm) waiting-on-ruling. HUMAN checkpoint.
- **2026-12-23T13:55:07Z**: 001-access-and-reference pass 4 stage-complete (story 002) - adr → implement. No ADR-worthy decisions: every decision is ruled by ADR 0012, 0013, 0014, 0018 and 0023. The `role` claim key and the cookie name and path are implementation-level within those ADRs' scope; the locked-account response is noted at the checkpoint, not decided. No new ADR is written. HUMAN checkpoint.

## Notes

- **Every question behind this unit's criteria is answered; the `Blocked:` markers stay.** SRS OQ-30
  (AC1.5, page size — default 20, maximum 100, clamped) and BRD OQ-37 (AC3.2, a customer's history —
  every lead naming that customer plus a contact log in `customer_notes`) were both ruled on
  2026-12-23. AC2.1, AC2.2 and AC2.4 are closed by ADR 0014, ADR 0013 and ADR 0023; AC4.3 and AC4.5
  by ADR 0012. **Only a human lifts a `Blocked:` marker**, so the two markers on AC1.5 and AC3.2 are
  still in the story files. GR-010's remaining parts (lockout duration, hashing algorithm, token
  lifetime) stay open.
- **AC3.2's table is ruled but not built.** ADR 0015 named `customer_notes` as the eleventh table;
  no entity, configuration or migration exists for it.
- **Sign-in is connected by ADR 0014**, superseding ADR 0011: `POST /auth/login` (ADR 0023) sets
  the JWT in an HttpOnly, SameSite=Strict cookie; every business route carries a check from
  ADR 0013's matrix; 401, 403 and 404 follow ADR 0018.
- **The scope boundary is ruled by ADR 0012** — the owner sees every record; a manager's team is
  the `manager` column; out-of-scope records answer 404 (ADR 0018).
- **2026-12-23T14:20:21Z**: 001-access-and-reference pass 4 stage-complete (story 002) - implement → test. Connecting commit (ADR 0014, ADR 0023): `POST /auth/login` sets the JWT in an HttpOnly SameSite=Strict cookie (`sutoli_tees_auth`), JWT bearer handler reads the cookie, `UseAuthentication`/`UseAuthorization` wired, every business route carries its ADR 0013 policy (`RoutePolicies.cs`; `/health` and `/auth/login` open), `X-Employee-Id` retired (CallerResolver reads the `employee_id` claim), 401/403/404 per ADR 0018; tests log in via `/auth/login` and carry the cookie. Guard: rule 6 admits `/auth/login` (own commit), `--all` 321 files no drift, `--selftest` 21 cases. GR-010 remainder (token lifetime default 60 min, lockout duration, hashing algorithm) PENDING; HUMAN checkpoint.
- **2026-12-23T20:42:53Z**: 001-access-and-reference pass 4 stage-complete (story 002) - test → model. Six tests written, one per criterion AC2.1–AC2.6 (`SigningInAndRouteChecksTests.cs`, SQLite, client with `HandleCookies = false`); `SqliteApiFactory.cs` now points the JWT lifetime check at the fixture clock (`LifetimeValidator` via `PostConfigure<JwtBearerOptions>`, IdentityModel's `TimeProvider` being internal) — not compiled or run by the agent. GR-010 remainder (token lifetime, lockout duration, hashing algorithm) and the locked-account / re-login answers stay waiting-on-ruling and are not asserted. HUMAN checkpoint; the suite is run by the human.
