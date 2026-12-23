---
unit: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
phase: inception
status: stories-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Unit Brief: Web and E2E

## Purpose

The five units behind this one deliver rules and endpoints. None of them is visible to a person.
This unit delivers the six screens those endpoints serve and the browser tests that prove them —
`aidlc-docs/inception/application-design/use-cases.md` §The six surfaces, and the `e2e/` folder.

The unit exists because a rule nobody can see is not delivered. Requirement 9 can be perfectly
correct on the server and still fail a salesperson who is shown a colleague's lead, and a 404 that
is correct on the wire still fails if the screen hints that a record is there. The two obligations
that shape everything here are therefore **the four states on every surface** and **permission-
denied shown as not-found**.

**Owner**: Minhaz (trainee).

## Scope

### In Scope

- The six surfaces, each stating **empty, loading, error and permission-denied**:
  lead list, lead detail, quotation and lead editor, roster view, check-in and check-out, target view
- Screen routes under `/app`, so no screen path collides with an API root path
- The not-found state that answers a record outside scope exactly as it answers a record that does
  not exist — `src/web/src/app/not-found.component.ts` already carries "This page does not exist"
- Paged, sortable, filterable lists where a list can grow
- Money rendered in taka (BDT) **with its sign**, never as a float
- Bangla as well as English, saving through printing — `src/web/src/styles.css` already carries a
  `'Noto Sans Bengali'` font stack
- The Playwright browser tests in `e2e/`, against the nginx single-origin deployment that ships
- The Karma + Jasmine unit tests for `src/web`

### Out of Scope

- **Every business rule.** Eligibility, the seniority gate, the fewest-open ranking, the roster
  refusals, the working-day count and the report arithmetic belong to units 002, 003, 004 and 005.
  A screen renders what the server decides; it never re-decides it.
- **The endpoints themselves.** All ten are owned by the five units; this unit consumes them.
- **Sign-in wiring** — ADR 0011 defers it. Every route stays open and no JavaScript handles a token.
- **The in-app notice surface.** Requirements 9, 10 and 11 name an in-app notice; how it is
  surfaced — badge, panel, toast — and whether it is pulled, polled or pushed is PENDING
  (`architecture.md` §What this diagram does not decide). No notice surface is designed here.
- **The per-minute job** — unit 004-lead-assignment.
- **The migration, the seed and the OpenAPI document** — the units that own the tables.

## Assigned Requirements

| BR | Requirement | Priority |
|---|---|---|
| BR-2 | The quotation and lead editor — quantity, sizes, colours, deadline | must |
| BR-3 | The lead detail — the five stages, and the reason when lost | must |
| BR-4 | The lead list — paged, sortable, filterable | must |
| BR-7 | Check-in and check-out | must |
| BR-8 | The roster view — who works which day and shift, with both refusals surfaced as errors | must |
| BR-12 | The target view — own won revenue against own monthly target | must |
| MR-3 | Each user sees only their own records; a manager only their team's. Another person's record answers 404, never 403 — and the screen must not hint that it is there. | must |
| MR-4 | Names, letters and searches work in Bangla as well as English, saving through printing. | must |
| MR-7 | Money is in taka (BDT), shown with its sign | must |

## Domain Concepts

### Key Entities

This unit owns **no table**. Its entities are the six surfaces of `use-cases.md` §The six surfaces,
each of which must state all four states.

| Surface | Description | Endpoints it reads |
|---|---|---|
| **1. Lead list** — req 4 | Paged, sortable, filterable. A salesperson sees only their own leads; a manager only their team's. | `GET /reports/leads?month=` is the only read path the ten name that serves req 4's numbers. The list read itself — `use-cases.md` UC6 — has **no named path**; the brief's tech-spec table names no list endpoint. |
| **2. Lead detail** — req 3 | Stage, owner and ownership history, plus the reason when the lead is lost. | `PATCH /leads/{id}/stage` is the only lead path the brief names with an identifier. **No read path is named** for a lead by identifier. |
| **3. Quotation and lead editor** — req 2 | Quantity, sizes, colours and deadline, with field-level errors next to the bad field. | `POST /leads` creates. **No path is named** for editing an existing lead's quantity, sizes, colours or deadline. |
| **4. Roster view** — req 8 | The week, day by day and shift by shift, with both refusals surfaced as errors and not as warnings. | `GET /roster?week=`; the refusals come back from `POST /roster-entries` |
| **5. Check-in and check-out** — req 7 | The person's own attendance, including the 409 when already checked in. | `POST /attendance/check-in`, `POST /attendance/check-out` |
| **6. Target view** — req 12 | Own target against own won revenue, in taka with its sign. | `GET /targets/me` |

Where a surface needs a read path the brief does not name, the shape of that path is **open** and is
recorded as a question, not guessed. `architecture.md` §Endpoints this architecture carries fixes
the ten paths and adds none.

### Key Operations

| Operation | Description | Inputs | Outputs |
|---|---|---|---|
| Route a screen | Resolve a path under `/app` to one of the six surfaces, never to an API root path | the browser's path | the surface component |
| Show the empty state | State that there is nothing, with a real label and the action that fills it | the surface's own emptiness rule | the empty state, action reachable by keyboard |
| Show the loading state | Keep the page layout stable and stay keyboard-reachable while the server answers | a pending request | the loading state |
| Show the error state | Name what failed from the server's own typed error — never a stack trace — with retry available from the keyboard | the server's `{"errors":[{field,code,message}]}` body | the error state |
| Show the not-found state | Answer a record outside scope exactly as a record that does not exist, and hint nothing | a 404 answer | the same not-found state in both cases |
| Page, sort and filter a list | Request one page of a list in the order and filter the person chose | page, sort and filter parameters | one page of records |
| Render an amount | Show money in taka with its sign, never as a float | the server's amount | the rendered amount |
| Render a name in either script | Show a Bangla or English name unchanged, saving through printing | the stored name | the rendered name |
| Run the browser test suite | Start the app under test and drive the surfaces in a real browser, desktop and phone | `docker compose up -d --wait` | a pass or fail per test |

## Story Summary

This unit **owns no stories of its own**. It delivers the six surfaces the five units' endpoints
serve, and the browser tests that prove them. The stories live with the units that own the rules —
001 to 024 — and every surface here is built against the endpoints those stories produce.

| | Count |
|---|---|
| Total Stories | 0 |

## Dependencies

### Depends On

- **001-access-and-reference** — the scope rule and the 404 answer every surface depends on, and
  the typed error contract `{"errors":[{field,code,message}]}` every screen renders
- **002-leads-and-lifecycle** — the lead list, the lead detail and the quotation and lead editor
- **003-shifts-roster-leave-attendance** — the roster view and the check-in and check-out surface
- **004-lead-assignment** — the owner, the waiting lead and the ownership history the lead surfaces show
- **005-reports-and-targets** — the lead list's numbers and the target view

**This unit does not wait for all five.** `docs/work-distribution.md` §4 says so in as many words:
the roster view (surface 4) needs only unit 003's read endpoints, and the target view (surface 6)
needs only `GET /targets/me`. Minhaz starts there, not on the lead surfaces.

### Depended By

- — none. This unit is the last in the dependency order; nothing waits on it.

### External Dependencies

- **The browser.** A real Chromium and a real Pixel 7 viewport — `e2e/playwright.config.ts` carries
  the `chromium` and `phone` projects. No external service: no email, no SMS, no payment, no stock.
- **The stack this unit runs on** — `docker compose up -d --wait` starts the API, the front end,
  the database and the in-process per-minute worker, so the browser tests exercise the nginx
  single-origin deployment that ships.

## Technical Context

### Suggested Technology

- **Angular 22.3.4** with `strict` and `strictTemplates`, built to static files and served by **nginx
  from the same origin** — ADR 0008. No CORS and no token handling in JavaScript.
- **Screen routes live under `/app`** so they never collide with the API's root paths — `/leads`,
  `/leave-requests`, `/attendance`, `/roster`, `/roster-entries`, `/targets`, `/reports`, `/health`
  and `/swagger`, with no version prefix. Already decided in `src/web/src/app/app.routes.ts` and
  `src/web/nginx.conf`; keep `src/web/proxy.conf.json` in step with the nginx list.
- **Karma + Jasmine** for `src/web`, headless Chromium — `npm --prefix src/web run test:coverage`
- **Playwright 1.66.1** in `e2e/`, its own folder so the API and web projects stay independent.
  Its config **starts the app it tests** (§Test item 4): `e2e/playwright.config.ts` runs
  `docker compose up -d --wait`, and `E2E_SKIP_WEBSERVER=1` is the escape when the stack is
  already up. Two projects — `chromium` and `phone` (Pixel 7). `testIdAttribute: 'data-testid'`.
- Coverage target **web 65%** — `aidlc-docs/qa-checkpoints.md` §6. **A target, not a measurement**:
  no coverage report exists because no build, test suite, lint or coverage run has been performed.

### Integration Points

- The ten endpoints of `architecture.md` §Endpoints this architecture carries, with no version prefix
- The typed error contract `{"errors":[{field,code,message}]}` from unit 001, rendered field by
  field on the quotation and lead editor
- The 404-for-out-of-scope rule from unit 001, rendered as the not-found state
- nginx's proxy list in `src/web/nginx.conf` and `src/web/proxy.conf.json`, which must match the
  API's root paths exactly or a screen works locally and 404s in Docker
- `src/web/src/app/app.routes.ts`, where each surface adds its own route under `/app`

### Data Storage

- **None.** This unit is stateless. Every figure on every screen comes from the server on each
  request; nothing is cached in a store the unit owns, and nothing is written from the browser
  except through the endpoints the five units own.
- Timestamps arrive stored in UTC and are judged in `Asia/Dhaka` — ADR 0002. **GR-027** leaves open
  whether shift times are wall-clock or UTC instants, and what the display zone is.
- Money arrives in taka; the numeric type is **GR-057** and the sign form is **GR-058**.

## Constraints

- **Permission-denied is not optional.** The server answers **404** for a record outside scope, so
  the screen shows the same not-found state as a record that does not exist and must not hint that
  anything is there — `use-cases.md` §The six surfaces, ADR 0003, MR-3.
- **Every surface states all four states** — empty, loading, error, permission-denied. A surface
  missing one is unfinished.
- **Every screen route lives under `/app`.** A screen path that collides with an API root path is a
  defect, because both are served from the same origin.
- **No token in JavaScript** — ADR 0011. Sign-in is set up but **not connected**; every route is
  open, and no code reads a caller identity from a token claim until the connecting commit lands.
- **Screen rules bind every surface** (§Code and Git item 6, §Every HR and CRM item 4): real labels,
  one style, readable on a phone, usable by keyboard. No filler text, no random gradients, no emoji
  as icons. **Bangla works as well as English**, saving through printing.
- **Money is taka (BDT) shown with its sign**, never rendered as a float — MR-7, ADR 0007. The
  numeric type is open (GR-057 / SRS OQ-24) and the sign form is open (GR-058 / BRD OQ-38).
- **Lists that can grow are paged and sortable or filterable.** The page size and the default sort
  are unresolved — GR-079.
- **The exact wording of every label, in English and in Bangla, is unresolved** — GR-070. Real
  labels are required; a placeholder string is not a label.
- **A refusal is an error, not a warning.** The roster's two refusals — a person on approved leave,
  and a person in two shifts at the same time — are surfaced as errors. With what status the roster
  refuses is **GR-045**; whether a duplicate submission answers 409 or 422 is **GR-052**.
- **Never invent a threshold, status code, label, role or time value.** Where the paper is silent,
  the question goes in the gap register; no agent resolves one.
- **Every acceptance criterion and edge case has at least one test named after it**, and every test
  proves a business rule — SRS-100, `AGENTS.md` §Policy.

## Success Criteria

### Functional

- [ ] All six surfaces exist and each states empty, loading, error and permission-denied
- [ ] The lead list is paged, sortable and filterable, and a salesperson's list holds only their own
      leads while a manager's holds only their team's
- [ ] The lead detail shows the stage, the owner and the ownership history, and the reason when the
      lead is lost
- [ ] The quotation and lead editor shows a server 422 next to each bad field, readable by a screen
      reader, with a disabled save and a visible working state while saving
- [ ] The roster view shows the week, and surfaces both refusals — approved leave and two shifts at
      the same time — as errors, never as warnings
- [ ] Check-in and check-out shows the 409 when the person is already checked in, and never a crash
- [ ] The target view shows own target against own won revenue in taka with its sign, and states
      that no target is set rather than showing a misleading zero
- [ ] A record outside scope shows the same not-found state as a record that does not exist, and the
      screen hints nothing about the record or its owner
- [ ] A name written in Bangla saves, searches and prints unchanged
- [ ] No screen route collides with an API root path

### Non-Functional

- [ ] Every surface is readable on a phone and usable by keyboard alone
- [ ] Every list that can grow is paged and sortable or filterable
- [ ] No amount is rendered as a float, and none is rendered without its sign
- [ ] No screen shows a stack trace or a crash
- [ ] The front end carries no token handling in JavaScript
- [ ] Each function's complexity is 15 or less, and under 5% of the code is duplicated

### Quality

- [ ] One test per acceptance criterion and per edge case the surfaces depend on, named after it
- [ ] No test exists that would still pass with the business rule deleted
- [ ] The browser tests run against the nginx single-origin deployment, in both the `chromium` and
      the `phone` project
- [ ] The web coverage command runs and reports; 65% is the target, and whether the targets are
      binding is **GR-076**
- [ ] The pre-commit hook and CI run lint and tests clean

## Bolt Suggestions

| Bolt | Type | Stories | Objective |
|---|---|---|---|
| 006-web-and-e2e | ddd-construction-bolt | — | Deliver the six surfaces with all four states each, the not-found state that never hints at a record, and the Playwright browser tests that prove them against the shipping single-origin deployment. |

## Notes

- **Minhaz does not wait for all five units.** The roster view needs only unit 003's read
  endpoints and the target view needs only `GET /targets/me`, so the first stretch is those two
  surfaces plus the actor table's **"cannot"** column in `use-cases.md` — not code.
- **GR-002 and GR-075 are answered.** Which front end and which QA automation tool were open; ADR
  0008 settles both — Angular 22.3.4 on nginx, and Playwright in `e2e/`.
- **Still open, and none of them a developer's call:** the label wording in both languages
  (GR-070), the page size and default sort (GR-079), the status code when nobody eligible is checked
  in (GR-049), the roster refusal's status code (GR-045), and whether a duplicate submission answers
  409 or 422 (GR-052).
- **The surfaces cannot be finished before the rules they render.** A screen that decides a business
  rule in the browser is a defect, not a shortcut — the server checks the route, not only the UI.
