---
id: 006-web-and-e2e
unit: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
type: ddd-construction-bolt
status: in-progress
stories: []
created: '2026-12-22T00:00:00Z'
started: '2026-12-23T14:07:00Z'
completed: null
current_stage: test
stages_completed:
  - name: model
    completed: '2026-12-23T14:07:00Z'
    artifact: ddd-01-domain-model.md
  - name: design
    completed: '2026-12-23T14:20:00Z'
    artifact: ddd-02-technical-design.md
  - name: adr
    completed: '2026-12-23T14:30:00Z'
    artifact: none
  - name: implement
    completed: '2026-12-24T04:16:03Z'
    artifact: src/web/ + e2e/
requires_bolts:
  - 001-access-and-reference
  - 002-leads-and-lifecycle
  - 003-shifts-roster-leave-attendance
  - 004-lead-assignment
  - 005-reports-and-targets
enables_bolts: []
requires_units:
  - 001-access-and-reference
  - 002-leads-and-lifecycle
  - 003-shifts-roster-leave-attendance
  - 004-lead-assignment
  - 005-reports-and-targets
blocks: true
complexity:
  avg_complexity: 3
  avg_uncertainty: 2
  max_dependencies: 5
  testing_scope: 4
---

# Bolt: 006-web-and-e2e

## Overview

The six surfaces of `aidlc-docs/inception/application-design/use-cases.md` — lead list, lead detail,
quotation and lead editor, roster view, check-in and check-out, target view — each stating empty,
loading, error and permission-denied, plus the Playwright browser tests that prove them against the
nginx single-origin deployment that ships.

**This bolt owns no stories of its own.** It delivers the surfaces the five bolts' endpoints serve.

## Objective

Deliver the six screens with all four states each, the not-found state that answers a record outside
scope exactly as a record that does not exist, screen routes under `/app` that never collide with an
API root path, money rendered in taka with its sign, Bangla working as well as English from saving
through printing — and the browser tests, in both the `chromium` and the `phone` project.

## Stories Included

- **None of its own** — this bolt delivers the six surfaces and the browser tests

## Bolt Type

**Type**: DDD Construction Bolt
**Definition**: `.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`

## Stages

- [x] **1. model**: Complete (pass 1) → ddd-01-domain-model.md
- [x] **2. design**: Complete (pass 1) → ddd-02-technical-design.md
- [x] **3. adr**: Skipped (pass 1) - no ADR-worthy decision; the browser-role source cites bolt 001's login design (agent design decision, checkpoint-reviewed, not a human ruling) → adr-{n}-{slug}.md — optional, zero or more
- [x] **4. implement**: Complete (pass 1) → src/web/ + e2e/ — landed in commit `f0733df`
  (2026-12-24T10:16:03+06:00, 74 files, +2425 / −614, 64 under `src/web/` and 10 under `e2e/`).
  **No stage checkpoint was recorded for it**: the commit touched zero `memory-bank/` files, so this
  line and the `stages_completed` entry are transcribed from the commit, not from a checkpoint.
- [ ] **5. test**: Next (stage 5 of 5) → ddd-03-test-report.md — the five browser specs are written
  and committed and **have never been run**; the report on disk still describes the pre-implement
  tree and must be rewritten before this stage can be marked complete

## Dependencies

### Requires

- **001-access-and-reference** — the scope rule and the 404 answer every surface depends on, and the
  typed error contract `{"errors":[{field,code,message}]}` every screen renders
- **002-leads-and-lifecycle** — the lead list, the lead detail and the quotation and lead editor
- **003-shifts-roster-leave-attendance** — the roster view and the check-in and check-out surface
- **004-lead-assignment** — the owner, the waiting lead and the ownership history the lead surfaces show
- **005-reports-and-targets** — the lead list's numbers and the target view

### Enables

- — none. This bolt is last in the dependency order; nothing waits on it.

**`blocks` means "this bolt is blocked", not "this bolt blocks others."** It is `true` here
because all five `requires_bolts` are still `planned`. It flips to `false` only when every one of
them reaches `complete`. The template's own comment states the rule: `blocks: false  # Computed:
true if any requires_bolts are incomplete`.

## Success Criteria

- [ ] All six surfaces implemented, each with all four states
- [ ] All acceptance criteria met, with one test each named after the criterion it proves
- [ ] All tests passing
- [ ] Code reviewed
- [ ] The OpenAPI document regenerated and committed
- [ ] The migration and the seed committed

## Notes

- **Permission-denied is not optional, and it is the hard part.** The server answers 404 for a record
  outside scope, so the screen must show the same not-found state as a record that does not exist and
  must not hint that anything is there. `src/web/src/app/not-found.component.ts` already says "This
  page does not exist" for that reason. A screen that says "you may not see this lead" has leaked it.
- **Screen routes live under `/app`** so they never collide with the API's root paths — `/leads`,
  `/leave-requests`, `/attendance`, `/roster`, `/roster-entries`, `/targets`, `/reports`, `/health`,
  `/swagger`, with no version prefix. Already decided in `src/web/src/app/app.routes.ts` and
  `src/web/nginx.conf`; `src/web/proxy.conf.json` must stay in step with the nginx list, or a screen
  works on a developer's machine and 404s in Docker.
- **The browser tests start the app they test.** `e2e/playwright.config.ts` runs
  `docker compose up -d --wait`, with `E2E_SKIP_WEBSERVER=1` as the escape when the stack is already
  up. Two projects — `chromium` and `phone` (Pixel 7) — and `testIdAttribute: 'data-testid'`.
- **No token in JavaScript** — ADR 0023's HttpOnly, SameSite=Strict cookie, read by the JWT bearer
  scheme on the server; nginx proxies the API on the same origin. **ADR 0011's deferral ended with
  ADR 0014**: sign-in is connected and every business route carries a check from ADR 0013's matrix,
  so a screen must render 401 and 403 as well as 404. ADR 0026 adds `POST /auth/logout` and
  `GET /auth/me`; the shell reads `/auth/me` after a reload and `signOut()` navigates to
  `/app/sign-in`.
- **The questions this bolt's screens sat on are answered.** GR-070 (ADR 0021): one English label
  set is the bootstrap for every screen and UI test; Bangla labels are a future input. GR-079:
  default page size 20, maximum 100, clamped, with the default sort earliest deadline first.
  GR-045 (ADR 0018): the roster refuses with 422. GR-049 (ADR 0017): `POST /leads` answers 201 with
  the lead waiting. GR-052 (ADR 0018): a duplicate answers 409. A screen still must not hard-code a
  status code nobody has ruled.
