---
id: ddd-01-domain-model
bolt: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T14:07:00Z'
---

# Domain model — bolt 006-web-and-e2e

**Stage 1 of 5: model.** Documentation only. No source code was read, analysed or modified, and no
story file was edited. Every value below is transcribed from a cited source — never invented.
`aidlc-docs/gap-register.md` records 85 rows answered, 3 partially answered and only **GR-080**
(submission deadline) and **GR-088** (OKR target bands) open; neither touches this bolt. Where the
sources are silent, the point is marked **waiting-on-ruling**, not guessed.

**Sources:** `memory-bank/intents/001-sutoli-tees-crm-hr/units/006-web-and-e2e/unit-brief.md`;
`memory-bank/bolts/006-web-and-e2e/bolt.md`; `aidlc-docs/inception/application-design/use-cases.md`
(§Actors, §The six surfaces); `aidlc-docs/inception/application-design/architecture.md`
(§Endpoints this architecture carries, §Front-end surfaces); `aidlc-docs/stories/` 001–024 (the
criteria this unit's surfaces render); `aidlc-docs/qa-checkpoints.md`; the ADRs named inline and
cited in the header block of each section.

## Purpose

The front end models **nothing the server decides**. It holds no business rule, no store of its own
and no token: it renders what the five bolts' endpoints answer. This model therefore fixes the six
surfaces, the four states each must state, which role sees which surface, how a screen shows a 404
(identical to a record that does not exist), how names and money are displayed, and the browser tests
that prove the surfaces. It also says explicitly which rules a screen must **not** re-derive.

## Bounded Contexts

This bolt owns **none** of the eleven tables and is **stateless** — no client-side data store, no
cache (`unit-brief.md` §Data Storage). It crosses five contexts read-only and owns one presentation
context of its own:

| Context | Responsibility | In this bolt |
|---|---|---|
| **People** (001) | `employees`, roles, seniority | Read only, through `GET /roster` and the sign-in cookie's role claim |
| **Access** (001; ADR 0003, 0012, 0013, 0018) | Scope rule, 404-for-out-of-scope, role-to-action matrix, the typed error body `{"errors":[{field,code,message}]}` | Read only — the server enforces; the screen only renders the answer |
| **Sales** (002; ADR 0021) | Leads, the five stages (`new`, `contacted`, `quotation`, `won`, `lost`), ownership history, customer notes read from the lead screens (GR-065) | Read and write through the lead surfaces; **no customer screen** (ADR 0021 GR-065) |
| **Workforce** (003) | Shifts, roster, leave, attendance | Read and write through the roster and check-in surfaces |
| **Assignment & targets** (004, 005) | Waiting lead, owner history, `GET /reports/leads?month=`, `GET /targets/me` | Read only — a screen never re-runs eligibility or sums money |
| **Web surfaces** (this bolt) | Six screens, four states each, `/app` routes, the API client, the Playwright suite | **Owned here** — presentation only, no rule |

## Entities

**None.** This bolt owns no entity and adds no table. Its "entities" are the **six surfaces** of
`use-cases.md` §The six surfaces — each coupled to one of the ten endpoints the brief names.

### The six surfaces — route, endpoints, four states

**Route rule (ADR 0008 single-origin ruling; inception-log decision 8; bolt.md Notes).** Every screen
route lives under `/app` so it never collides with an API root path — `/leads`, `/leave-requests`,
`/attendance`, `/roster`, `/roster-entries`, `/targets`, `/reports`, `/health`, `/swagger` (and
`/auth/login`, ADR 0023), with no version prefix. The exact sub-path per surface is held in the
committed `src/web/src/app/app.routes.ts` (not read at this stage) and is **not** restated here.

| # | Surface (req) | Endpoints it reads/calls | Empty | Loading | Error | Permission-denied |
|---|---|---|---|---|---|---|
| 1 | **Lead list** (req 4) | `GET /reports/leads?month=` is the only named read for its numbers; the list read itself (UC6) has **no named path** — see Gaps | Real label + create action, no filler | Visible, layout stable, keyboard-reachable | Server's own message, never a stack trace; retry from keyboard | Another's lead not shown: **404 → the not-found state** |
| 2 | **Lead detail** (req 3) | `PATCH /leads/{id}/stage` is the only named lead path with an identifier; **no read path named** — see Gaps | "This lead does not exist" (same text as out-of-scope) | Loading for stage, owner, history | Server's message incl. 422 naming the bad field | 404; screen must not hint the lead exists or name its owner |
| 3 | **Quotation and lead editor** (req 2) | `POST /leads` creates; **no edit path named** — see Gaps | Empty quantity, sizes, colours, deadline fields with real labels | Disabled save + visible working state, focus preserved | Field-level 422 next to the bad field, screen-reader readable | 404 (not a disabled form) |
| 4 | **Roster view** (req 8) | `GET /roster?week=`; refusals arrive from `POST /roster-entries` | "No one is rostered this week", week selector usable | Loading per day/shift cell | Refusals as **errors, not warnings**: approved leave, two shifts at once | Outside scope → 404; scope narrowed per ADR 0013 (see Roles) |
| 5 | **Check-in and check-out** (req 7) | `POST /attendance/check-in`, `POST /attendance/check-out` | "Not checked in" with check-in action | Working state on the button, focus stays on it | Clear message incl. the **409** already checked in — never a crash | Another's attendance → 404 |
| 6 | **Target view** (req 12) | `GET /targets/me` | "No target set for this month" — not a misleading zero | Loading for target and won revenue | Clear message; money never as a float | Only the caller's own; another's is 404 |

Source: `use-cases.md` §The six surfaces (states verbatim); `architecture.md` §Endpoints this
architecture carries; `unit-brief.md` §Key Entities.

### Role-to-surface visibility (ADR 0013)

**`allow` is permission to call, not to see everything** — the scope rule still applies (ADR 0012,
ADR 0013). **Scope:** owner sees every record; a manager sees every employee whose `manager` column
names them; everyone else sees only their own; an out-of-scope record answers **404** identical to a
nonexistent one; a role that may not call the route at all answers **403** (ADR 0012, ADR 0018
GR-015). Source columns: ADR 0013 matrix, ADR 0012, `use-cases.md` §Actors.

| Surface | owner | sales manager | salesperson | operator | Source |
|---|---|---|---|---|---|
| Lead list (`GET /reports/leads` numbers) | allow | allow (own team) | **deny** for the report; reads own leads by actor table | deny | ADR 0013; use-cases §Actors |
| Lead detail / stage move (`PATCH /leads/{id}/stage`) | allow | allow (own team) | allow (own leads) | deny | ADR 0013 |
| Quotation and lead editor (`POST /leads`) | allow | allow | allow | deny | ADR 0013 |
| Roster view (`GET /roster`) | allow | allow | allow (**own entries only**) | allow (**own entries only**) | ADR 0013 (GR-020) |
| Roster edit (`POST /roster-entries`) | allow | allow | deny | deny | ADR 0013 |
| Check-in / check-out | allow | allow | allow | allow | ADR 0013 |
| Target view (`GET /targets/me`) | **deny** — owner has no target | allow (own record) | allow (own record) | deny | ADR 0013 |

- **The roster view renders a partial week** for salesperson and operator: the server decides how much
  of the week the caller may see (ADR 0013 Consequences).
- **A role-denied call is 403; an out-of-scope record is 404** (ADR 0018). The six surface tables name
  only the 404 rendering; **which screen state a role-denied 403 shows is not stated** — see Gaps.
- The server enforces the route check, not only the UI (AC2.6, AC12.6; `instructions.md` §Build item 7).

### Sign-in and the credential (ADR 0014, ADR 0023)

- Sign-in is **connected** (ADR 0014): **`POST /auth/login`** with the employee's email address and
  password; a wrong password or unknown email answers **401 with the same body** (ADR 0023 GR-089).
- The token is set as an **HttpOnly, SameSite=Strict cookie** (Secure where nginx terminates TLS) and
  sent automatically by the browser; **no JavaScript reads the token**, the Angular app sends no
  `Authorization` header, holds no token, has no token store (ADR 0023 GR-090).
- No `POST /auth/logout` route exists; the cookie is cleared client-side by expiry and an absent
  cookie is no credential (ADR 0023).
- The login identifier is the email address (ADR 0014, GR-011). Password policy and lockout are ADR
  0014's (part of GR-010); token lifetime is unruled and unchanged (GR-010 in part, not this bolt's).

### Text: Bangla and English (ADR 0021)

- **Every free-text field accepts Bangla and English**; search matches case-insensitively with the
  existing collation; **printing is the browser's print of a page** — no server-side document (ADR
  0021 GR-068/GR-069).
- **The interface language is English only for now; Bangla labels are deferred, not designed.** The
  English label set is the exact wording every screen and UI test uses (ADR 0021 GR-069, GR-070).
- Data is displayed **as stored** — a Bangla name saves, searches and prints unchanged (MR-4; AC9.1–
  AC9.5; QA-42–QA-46). `src/web/src/styles.css` carries a `'Noto Sans Bengali'` font stack
  (`unit-brief.md` §In Scope).

## Value Objects

View-model shapes a screen needs; every one is a transcription, not a proposal.

| Value object | Shape / rule | Source |
|---|---|---|
| **Typed error body** | `{"errors":[{field,code,message}]}` — rendered field by field; the message shown, never a stack trace | `unit-brief.md` §Integration Points; use-cases §Error |
| **Page of records** | one page carries items, page, size, total; **default size 20, maximum 100**, out-of-range clamped (shared `PageQuery`) | GR-079 (partially answered, Kashfia ruling recorded in bolt 002 design); bolt 002 model |
| **Default sort / filters** | **waiting-on-ruling** — GR-079 default sort and default filters; lead list opens on **all open leads** (`new`, `contacted`, `quotation`), month filter available but not the default (GR-074) | gap register GR-079, ADR 0019 GR-074 |
| **Money amount** | **`decimal(18,2)`, never float**, banker's rounding; rendered with the **`৳`** symbol, two decimals, e.g. `৳5,00,000.00` — never `BDT` letters | ADR 0007; ADR 0019 GR-057, GR-058 |
| **Rendered time** | stored UTC, **displayed in Asia/Dhaka** — the only zone; no two-zone conversion | ADR 0002; ADR 0016 GR-027 |
| **`week=` parameter** | `yyyy-MM-dd`, must be a **Monday**; optional, defaults to the current Dhaka week; malformed or non-Monday → **422 naming the field, code `not_a_monday`** | ADR 0016 GR-030 |
| **`month=` parameter** | `yyyy-MM`; optional, defaults to the current Dhaka month | ADR 0016 GR-030 |
| **Stage** | one of `new`, `contacted`, `quotation`, `won`, `lost`; **forward only** (`new → contacted → quotation → won`, any open → `lost`); `won`/`lost` terminal — the screen offers only legal moves as the server decides | ADR 0021 GR-087; ADR 0017 GR-035 |
| **Roster week** | ISO week, Monday 00:00 – Sunday 23:59 Dhaka; Friday–Saturday weekend sit inside it | ADR 0016 GR-028; ADR 0001 |
| **Roster refusals** | 422 naming the employee field with code `on_approved_leave` or `already_rostered_that_day`; a second identical entry is 409 — rendered as errors, not warnings | ADR 0018 GR-045, GR-052 |
| **Check-in refusals** | 409 when already checked in; 422 with code `not_rostered_now` when no roster entry covers a running shift; missed check-out closed by the per-minute job | ADR 0018 GR-034, GR-052; ADR 0016 GR-033 |
| **Waiting lead result** | `POST /leads` answers **201** with a body saying the lead is waiting (no owner) — the screen states the result, it does not decide who gets the lead | ADR 0017 GR-049 |
| **Ownership history entry** | new owner + moment only (no reason column, no previous-owner column); shown in the order changes happened | ADR 0020 GR-061; AC8.2, AC8.3 |
| **Lead amount** | nullable while open, required before `won`; a move to `won` without it is 422 naming `amount` | ADR 0019 GR-056 |
| **Target** | one row per salesperson per month (`employee_id`, `month` `yyyy-MM`, `amount`); "no target set" is stated, not zero | ADR 0019 GR-060; AC24.3 |

## Domain Services

**There are none, and that is the point.** A screen must not re-decide:

- eligibility (rostered **and** checked in **and** not on approved leave) — bolt 004 / ADR 0005;
- the 100-piece seniority gate and the fewest-open / longest-wait ranking — ADR 0005, ADR 0017;
- the roster's two refusals (approved leave; two shifts at once) — ADR 0018;
- the 2-working-hour clock and the working-day count — ADR 0006, ADR 0016;
- the report arithmetic and won revenue — ADR 0019;
- any stage transition legality — ADR 0021 GR-087.

The server checks the route, not only the UI (`instructions.md` §Build item 7; `unit-brief.md`
§Notes). The only decision the front end owns is **how to render a 404**: as the not-found state,
identical to a record that does not exist, hinting nothing — `src/web/src/app/not-found.component.ts`
carries "This page does not exist" (bolt.md Notes; ADR 0003; ADR 0018 GR-015).

**No client-side cache of a scoped list** — the bolt is stateless (`unit-brief.md` §Data Storage).

## Domain Events

**None designed here.** `erd.md` names no event and `architecture.md` adds none. The in-app notice is
named by requirements 9, 10 and 11; ADR 0020 GR-053 fixes its row shape (`notifications`: one row per
recipient, `kind`, `body`, `created_at`, `read_at`; **pulled on load**, no push, no polling; marking
read sets `read_at`; no delete). **The notice surface (badge, panel, toast) is not one of the six
surfaces and is not designed in this bolt** (`unit-brief.md` §Out of Scope; `architecture.md`
§What this diagram does not decide). The UI checkpoints QA-91 and QA-98 depend on it — they are named
below as traces, not as designed screens.

## Repository Interfaces

There are no repositories. This is the **HTTP client surface** — the ten brief endpoints (no version
prefix), plus `/health` and `/auth/login` (ADR 0021 GR-066; ADR 0023), all same-origin through nginx
(ADR 0008, ADR 0022). The browser sends the cookie automatically; the client adds no auth header.

| Endpoint | Owning bolt | Surface | Role rule (ADR 0013) |
|---|---|---|---|
| `POST /leads` | 002 | Editor | owner, manager, salesperson; operator deny |
| `PATCH /leads/{id}/stage` | 002 | Lead detail | owner, manager (own team), salesperson (own leads); operator deny |
| `POST /leave-requests` | 003 | — no surface of the six names it | all four allow |
| `POST /leave-requests/{id}/approve` | 003 | — no surface of the six names it | owner, manager (own team, not own); salesperson/operator deny |
| `POST /attendance/check-in` | 003 | Check-in/out | all four allow |
| `POST /attendance/check-out` | 003 | Check-in/out | all four allow |
| `GET /roster?week=` | 003 | Roster view | owner, manager allow; salesperson, operator own entries |
| `POST /roster-entries` | 003 | Roster view (refusals) | owner, manager allow; salesperson, operator deny |
| `GET /targets/me` | 005 | Target view | manager, salesperson (own record); owner, operator deny |
| `GET /reports/leads?month=` | 005 | Lead list (numbers) | owner, manager (own team); salesperson, operator deny |
| `GET /health` | infrastructure | — | — |
| `POST /auth/login` | infrastructure (ADR 0023) | Sign-in | 401 same body for wrong password or unknown email |

**Gaps in the paths the brief names — waiting-on-ruling (no gap row id; recorded, not invented):**

1. **Lead list read (UC6)** — no named path. ADR 0021 GR-066 closes the API to the ten + `/health`,
   so the list read cannot be added by a developer.
2. **Lead detail read by identifier** — no named path; bolt 002's model records that the guard
   refuses `GET /leads/{id}` because it is not one of the ten endpoints (GR-066).
3. **Edit an existing lead's quantity, sizes, colours, deadline** — no named path.
4. **Role-denied 403 rendering** — which screen state a 403 produces is not stated; the six surfaces
   describe only the 404 rendering.
5. **Lead list default sort / filters** — GR-079 partially answered (page size 20/100 ruled; sort and
   filters still open).

The `week=` and `month=` formats and defaults are ruled (ADR 0016 GR-030) — no longer gaps.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Surface** | One of the six screens of `use-cases.md` §The six surfaces under `/app` | Not a separate module or a client-side model |
| **Not-found state** | What a 404 renders — the same for out-of-scope and nonexistent, hinting nothing | Not "permission-denied page", not "you may not see this" |
| **Permission-denied (404)** | A record outside scope answering identically to a missing record | Not 403 — 403 is a role denied the route itself (ADR 0018) |
| **Role-denied (403)** | A role the matrix does not allow to call the route | Not a record-scope 404 |
| **Empty state** | The surface's own emptiness with a real label and the filling action | Not a zero value, not filler text |
| **409** | Already checked in; duplicate submission | Not 422, not a crash |
| **422** | Validation failure naming the field, incl. roster refusals `on_approved_leave`, `already_rostered_that_day`, `not_rostered_now`, `not_a_monday` | Not a warning |
| **Waiting lead** | A lead stored with no owner, answered 201 | Not an error |
| **Taka with its sign** | `৳` + two decimals (`decimal(18,2)`), never float, never `BDT` letters | Not a bare number |
| **Open lead** | `new`, `contacted` or `quotation` | Not `won` or `lost` |
| **Dhaka display** | Every timestamp shown in Asia/Dhaka; stored UTC | Not browser-local zone |
| **English interface** | One English label set, the bootstrap; Bangla labels deferred | Not Bangla UI, not bilingual labels |
| **Bangla data** | Free-text fields save/search/print Bangla unchanged | Not Bangla in the interface |
| **The label** | A real English string; tests assert on it | Not a placeholder |

## Invariants Carried Forward

- Every surface states all four states — empty, loading, error, permission-denied.
- A record outside scope shows the **same** not-found state as a record that does not exist, hinting
  nothing — ADR 0003, ADR 0018 GR-015.
- Every screen route lives under `/app`; no collision with an API root path (inception decision 8;
  ADR 0008). `nginx.conf` and `proxy.conf.json` stay in step on the nine proxied paths.
- **No token in JavaScript** — HttpOnly, SameSite=Strict cookie, same-origin; no `Authorization`
  header, no token store — ADR 0023 GR-090, ADR 0014.
- Sign-in is `POST /auth/login`; 401 body identical for wrong password and unknown email — ADR 0023.
- Money: `decimal(18,2)`, banker's rounding, `৳` + two decimals, never float — ADR 0007, ADR 0019.
- Timestamps stored UTC, displayed Asia/Dhaka — ADR 0002, ADR 0016 GR-027.
- Bangla data round-trips unchanged; interface is English only — ADR 0021 GR-068–GR-070.
- Lists that can grow are paged (default 20, max 100, clamped) and sortable/filterable; lead list
  opens on all open leads — GR-079 (page size), GR-074.
- A refusal is an error, not a warning; the roster's two refusals and check-in 409 render as errors.
- Real labels, one style, phone-readable, keyboard-usable; no filler, no gradients, no emoji icons
  (`instructions.md` §Code and Git item 6).
- Stage moves are forward only; `won`/`lost` terminal — ADR 0021 GR-087.
- Coverage 65% web is a target, not a gate; complexity 15 / under 5% duplication illustrative, not
  gates — ADR 0022 GR-076, GR-077.

## Browser tests — Playwright scenarios traced to QA checkpoints

**Tool and config (ADR 0022 GR-075; unit-brief §Integration Points; `getting-started.md` §5.4).**
Playwright **1.66.1** in `e2e/`. `e2e/playwright.config.ts` runs `docker compose up -d --wait`
(`cwd: '..'`, waits on `http://localhost:4200`); `E2E_SKIP_WEBSERVER=1` skips the start when the stack
is up. Two projects: **`chromium`** (desktop) and **`phone`** (Pixel 7); **`testIdAttribute:
'data-testid'`**. The suite exercises the **nginx single-origin deployment that ships**, not `ng serve`.
Playwright coverage report is skipped for now (ADR 0022).

Scenarios are named by the QA checkpoint they prove (`qa-checkpoints.md` §2; every test named after
its criterion — `instructions.md` §Test item 1):

| Scenario | QA checkpoint(s) (name verbatim) | Surface |
|---|---|---|
| Sign in with valid credential; 401 on wrong password with same body | QA-07 "signs in an employee with their own credentials and knows their role" (API); QA-11 "does not reveal whether a login identifier exists on a wrong password" | Sign-in / cookie |
| Unsigned caller gets 401; role-forbidden route refused server-side | QA-09 "answers 401 to an unsigned caller on every route"; QA-10 "refuses a route the caller's role does not allow"; QA-12 "refuses a role-forbidden route when called without the browser" | All |
| Out-of-scope record renders the same not-found state | QA-17 "answers 404 when a salesperson asks for a colleague's lead"; QA-18 "answers an out-of-scope record exactly as it answers a nonexistent one" | Lead detail / editor / target |
| Customer history shown alongside the customer, on the lead screens (no customer screen — GR-065) | **QA-14** "shows a customer's history alongside the customer" (**UI**, AC3.2) | Lead surfaces |
| Bangla name round-trip, search, print | QA-44, QA-45, QA-46 ("prints a Bangla name unchanged" — manual) | Lead surfaces (data as stored) |
| Roster read for the week; roster refusal rendered as an error | QA-68 "reads a week's roster as who works which day and which shift"; QA-69, QA-73, QA-76 | Roster view |
| Check-in, check-out, duplicate check-in 409, off-roster 422 | QA-60, QA-61, QA-64 "refuses a second check-in and stores no second attendance record"; QA-65 "answers 404 when a person asks for another's attendance record"; QA-66 | Check-in/out |
| Waiting lead answered 201 and stated as waiting | **QA-98** "sends the sales manager an in-app notice when a lead waits" (**UI**, AC18.3) — notice surface not designed here | Editor |
| Salesperson notice on assignment | **QA-91** "sends the receiving salesperson an in-app notice" (**UI**, AC17.3) — notice surface not designed here | Notice (out of scope) |
| Target view states no target set; amounts render in taka with sign | **QA-137** "states that no target is set rather than showing a misleading zero" (**UI**, AC24.3); **QA-139** "renders every amount in taka with its sign" (**UI**, AC24.5) | Target view |
| Lead list paged/sortable/filterable, scoped list | QA-20 "lists only the caller's own leads"; QA-05 "pages a list of employees that outgrows one page" (pattern) | Lead list |

**The five checkpoints typed `UI` in `qa-checkpoints.md`** are QA-14, QA-91, QA-98, QA-137, QA-139;
QA-91 and QA-98 wait on the notice surface. Every other row above is an **API/unit/manual** checkpoint
that the browser suite re-drives as a screen scenario — the checkpoint type is transcribed, not changed.

## Blocked / waiting-on-ruling summary

- **GR-080** — submission deadline and results date: open; does not block this bolt.
- **GR-088** — OKR target bands: open; does not block this bolt.
- **GR-079 (in part)** — default sort and default filters of paged lists: open; page size 20/100 ruled.
- **Unnamed lead paths** — lead list read, lead read by identifier, lead edit: **no ruling, no gap
  row id**; recorded above, not invented (GR-066 closes the endpoint list).
- **403 screen state** — how a role-denied call renders on screen: unstated.
- **Notice surface** — UI only (ADR 0020 decided delivery: pulled on load); not designed here.
