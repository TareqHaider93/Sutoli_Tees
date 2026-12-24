---
id: ddd-02-technical-design
bolt: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T14:30:00Z'
---

# Technical design — bolt 006-web-and-e2e

**Stage 2 of 5: design.** Documentation only — no source code was read, analysed or modified, and no
story file was edited. Follows the approved model (`ddd-01-domain-model.md`). Every value below is
transcribed from a cited source; where the sources leave a value open it is marked **WAITING** and
no value is invented.

**Stack** (ADR 0008): Angular 22.3.4, `strict` and `strictTemplates`, built to static files and
served by nginx from the same origin. **Playwright** 1.66.1 in `e2e/` (ADR 0022 GR-075).
**Sign-in** (ADR 0014, ADR 0023 — supersedes ADR 0011's deferral): connected; `POST /auth/login`;
the token is an HttpOnly, SameSite=Strict cookie; no JavaScript reads it.
**Sources:** the unit brief and its key entities; `aidlc-docs/inception/application-design/use-cases.md`
(§Actors, §The six surfaces); `aidlc-docs/inception/application-design/architecture.md`
(§Endpoints this architecture carries, §Front-end surfaces); `aidlc-docs/qa-checkpoints.md`;
ADRs 0001, 0002, 0003, 0007, 0008, 0011, 0012, 0013, 0014, 0016, 0017, 0018, 0019, 0020, 0021,
0022, 0023, 0024; `memory-bank/intents/001-sutoli-tees-crm-hr/inception-log.md` decision 8;
`memory-bank/standards/coding-standards.md`; `memory-bank/standards/tech-stack.md`;
`docs/getting-started.md` §5.3–5.4; `docs/work-distribution.md` §4–§7; bolt 004's design
(`ddd-02-technical-design.md`); bolt 001's design §"API: `POST /auth/login`"
(`memory-bank/bolts/001-access-and-reference/ddd-02-technical-design.md`).

## Purpose

Turn the six surfaces into a design that can be implemented: the Angular app structure and the
routes under `/app`, the one API client with cookie credentials and the exact ten paths the brief
names, the cookie-only session in the browser, the role visibility of ADR 0013, each screen's
component and its four states, Bangla text, Dhaka dates, money with `৳`, and the Playwright suite
in both viewports with its scenarios traced to QA-01…QA-141. This bolt owns no business rule and
re-derives none; the server is the authority on every call.

## Architecture Pattern

**A single-origin Angular SPA behind nginx, with no client-side store, no token and no rule.**
nginx serves the built static files and proxies the API's own paths on the same origin (ADR 0008,
ADR 0022 GR-006/GR-007), so there is no CORS and the browser sends the auth cookie automatically
(ADR 0023 GR-090). The front end is organised by **feature folder per surface** with one shared
`core/` (API client, session, guards, error model) and one shared `shared/` (the four state
renderers, the money and Dhaka-date pipes, the Bangla font stack). Angular's router and typed forms
are the reason ADR 0008 chose Angular; no extra state library is added (ADR 0008 §Why Angular;
`tech-stack.md` §Front end).

**The server is the authority on every call.** The browser holds no cache of a scoped list
(`unit-brief.md` §Data Storage), runs no business rule, and decides exactly one display question:
a 404 renders the not-found state, identical to a record that does not exist and hinting nothing
(ADR 0003; ADR 0018 GR-015; `use-cases.md` §The six surfaces).

**Stage 3 (adr) is skipped:** every decision this design makes traces to an existing ADR (0008
stack, 0013 roles, 0014/0023 sign-in cookie, 0016 calendar, 0021 labels/stage/language, 0022 test
tooling). No new ADR-worthy decision was identified; the one previously-open note (how the browser
learns the role) cites bolt 001's design, an agent design decision reviewed at a checkpoint — not a
human ruling, so no ADR is written for it.

## Layer Structure

Angular component prefix is `app-`, kebab-case (`coding-standards.md` §Naming). Folder shape
(proposed names; the implement stage follows the committed `src/web` layout and adds only these):

```text
src/web/src/
  app/
    app.routes.ts            ← every screen route under /app (committed; the authority on sub-paths)
    not-found.component.ts   ← committed; "This page does not exist" (ADR 0003)
    core/
      api/
        api-client.service.ts     ← the one HTTP seam; the ten paths + /health + /auth/login only
        api-error.ts              ← the typed error body {"errors":[{field,code,message}]}
      session/
        session.service.ts        ← in-memory caller state; no token, no storage (role from login 200 body: bolt 001 design)
      guards/
        surface.guard.ts          ← CanActivateFn reading ADR 0013's visibility matrix
      visibility.ts               ← role-to-surface matrix as data (ADR 0013), no rule
    shared/
      state/
        state-empty.component.ts      ← app-state-empty
        state-loading.component.ts    ← app-state-loading
        state-error.component.ts      ← app-state-error (message + keyboard retry)
        state-not-found.component.ts  ← app-state-not-found (the 404 state; same for both causes)
      pipes/
        taka.pipe.ts                  ← ৳ + two decimals, string-based, never a float
        dhaka-date.pipe.ts            ← UTC instant → Asia/Dhaka display
      labels.ts                       ← the one English label set (ADR 0021 GR-070)
    features/
      sign-in/      sign-in.component.ts
      leads/
        lead-list/    lead-list.component.ts
        lead-detail/  lead-detail.component.ts
        lead-editor/  lead-editor.component.ts
      roster/       roster.component.ts
      attendance/   attendance.component.ts
      target/       target.component.ts
```

| Layer | Responsibility | Must not |
|---|---|---|
| `core/api` | One `ApiClient` wrapping `HttpClient`; `withCredentials: true`; maps the wire body to the typed error shape | Add a path the ten endpoints + `/health` + `/auth/login` do not name; send an `Authorization` header; hold a token |
| `core/session` | In-memory presence of the signed-in caller and the visibility choice | Read the cookie (HttpOnly); write anything to `localStorage`/`sessionStorage` (ADR 0023 GR-090) |
| `core/guards` + `visibility.ts` | Route guard hides/refuses a surface the role may not use, per ADR 0013 | Be the enforcement — the server checks the route (AC2.6, AC12.6; `instructions.md` §Build item 7) |
| `shared/state` | The four state renderers every surface reuses | Invent a wording that differs between out-of-scope and missing (ADR 0003) |
| `shared/pipes` | Taka with its sign (ADR 0019 GR-057/GR-058); Dhaka display (ADR 0016 GR-027) | Use a JS float for money; use the browser-local zone for a date |
| `features/*` | One component per surface, its states and its calls | Decide eligibility, seniority, ranking, roster refusal, working-day count, report arithmetic or stage legality (ADR 0005, 0017, 0018, 0021) |

## Routes under `/app`

Every screen route lives under `/app` so it never collides with an API root path — `/leads`,
`/leave-requests`, `/attendance`, `/roster`, `/roster-entries`, `/targets`, `/reports`, `/health`,
`/swagger`, and `/auth/login` (ADR 0023), with no version prefix (inception-log decision 8;
ADR 0008; `bolt.md` Notes). **The literal sub-paths are already committed in
`src/web/src/app/app.routes.ts`** (not read at this stage, per the stage constraint). The design
fixes the shape and leaves the literal to the implement stage, which transcribes the committed
paths and does not rename one:

| # | Surface | Feature component (proposed selector) | Route shape | Reads |
|---|---|---|---|---|
| 1 | Lead list | `LeadListComponent` (`app-lead-list`) | `/app/…` (committed) | `GET /reports/leads?month=` (numbers); list read **WAITING** |
| 2 | Lead detail | `LeadDetailComponent` (`app-lead-detail`) | `/app/…/:id` (committed) | `PATCH /leads/{id}/stage`; read-by-id **WAITING** |
| 3 | Quotation and lead editor | `LeadEditorComponent` (`app-lead-editor`) | `/app/…` (committed) | `POST /leads`; edit path **WAITING** |
| 4 | Roster view | `RosterComponent` (`app-roster`) | `/app/…` (committed) | `GET /roster?week=`, `POST /roster-entries` |
| 5 | Check-in and check-out | `AttendanceComponent` (`app-attendance`) | `/app/…` (committed) | `POST /attendance/check-in`, `POST /attendance/check-out` |
| 6 | Target view | `TargetComponent` (`app-target`) | `/app/…` (committed) | `GET /targets/me` |
| — | Sign-in | `SignInComponent` (`app-sign-in`) | `/app/…` (committed) | `POST /auth/login` |
| — | Not found | `NotFoundComponent` (`app-not-found`, committed) | `/app/**` fallback | — none |

No route may take an API root segment as its first path part. A route unknown to the router renders
the committed not-found component. `src/web/nginx.conf` and `src/web/proxy.conf.json` stay in step on
the nine proxied API paths (`docs/getting-started.md` §5.3); no new entry is added for `/auth/login`
by this bolt unless the committed `ALLOWED_ROUTES`/proxy list already carries it — the implement
stage checks the two files against the API's routes.

## API Client Service

One root-provided `ApiClient` in `core/api/api-client.service.ts` wraps Angular `HttpClient`.
**`withCredentials: true`** is set on every call (ADR 0023 GR-090): the browser attaches the
HttpOnly cookie on the same origin, and the Angular app sends **no `Authorization` header** and
holds **no token** (ADR 0023; ADR 0014). There is no auth interceptor that adds a token; an
interceptor, if any, only maps errors.

**The exact paths — the ten the brief names, plus `/health` and `/auth/login` — and nothing else**
(ADR 0021 GR-066; ADR 0023 GR-089). No path is added, renamed or given a version prefix.

| `ApiClient` method (proposed) | Verb + path | Caller surface | Owning bolt | Role rule (ADR 0013) |
|---|---|---|---|---|
| `createLead(body)` | `POST /leads` | Editor | 002 | owner, manager, salesperson; operator deny (403) |
| `moveStage(id, body)` | `PATCH /leads/{id}/stage` | Lead detail | 002 | owner, manager (own team), salesperson (own leads); operator deny |
| `checkIn()` | `POST /attendance/check-in` | Check-in/out | 003 | all four allow |
| `checkOut()` | `POST /attendance/check-out` | Check-in/out | 003 | all four allow |
| `readRoster(week?)` | `GET /roster?week=` | Roster view | 003 | owner, manager allow; salesperson, operator own entries |
| `addRosterEntry(body)` | `POST /roster-entries` | Roster view (refusals) | 003 | owner, manager allow; salesperson, operator deny |
| `readOwnTarget()` | `GET /targets/me` | Target view | 005 | manager, salesperson own record; owner, operator deny |
| `readReport(month?)` | `GET /reports/leads?month=` | Lead list (numbers) | 005 | owner, manager (own team); salesperson, operator deny |
| `health()` | `GET /health` | — | infrastructure | — |
| `signIn(email, password)` | `POST /auth/login` | Sign-in | infrastructure (ADR 0023) | 401 with the same body for wrong password or unknown email |

`POST /leave-requests` and `POST /leave-requests/{id}/approve` are two of the ten but **no surface of
the six names them** (`use-cases.md`; model §Repository Interfaces) — the client may carry a method
for each so the ten are complete in one seam, and no screen calls them. If the client method count
is kept to what a surface calls, only the called paths are wrapped; neither is a new path.

**Path gaps the brief does not name — WAITING, recorded, not invented (GR-066 closes the list):**

1. **Lead list read (UC6)** — no named path.
2. **Lead read by identifier** — no named path.
3. **Edit an existing lead's quantity, sizes, colours, deadline** — no named path.

The client does not call a guessed path for any of the three; the surface renders its error state
or the not-found state until a ruling names the path.

**Parameters.** `week=` is `yyyy-MM-dd`, the Monday, optional, default current Dhaka week; malformed
or non-Monday → **422** naming the field, code `not_a_monday` (ADR 0016 GR-030). `month=` is
`yyyy-MM`, optional, default current Dhaka month (ADR 0016 GR-030). Paging: default size 20, maximum
100, clamped (GR-079, bolt 002 design); default sort and filters **WAITING** (GR-079).

## Auth and Session in the Browser

**Cookie only, and no token in JavaScript** (ADR 0023 GR-090; ADR 0014).

- **Sign-in** is `POST /auth/login` with the employee's email address and password (ADR 0014
  GR-011). On success the server sets an **HttpOnly, SameSite=Strict** cookie (Secure where nginx
  terminates TLS) and the browser sends it automatically on every same-origin request.
- **No JS token store.** No `localStorage`, no `sessionStorage`, no in-memory token, no
  `Authorization` header, no reading `document.cookie` for the auth cookie — it is HttpOnly and the
  app never tries. Signing out clears the cookie client-side by expiry; there is **no
  `POST /auth/logout` route** (ADR 0023).
- **401** from any request means no valid credential (ADR 0018; GR-015): the app shows the sign-in
  screen. The 401 body for a wrong password and for an unknown email is identical, so the sign-in
  screen shows one message and does not distinguish them (ADR 0023 GR-089; QA-11).
- **Session state** is in memory only (a signal/observable on `SessionService`): whether the caller
  is signed in, and the visibility choice the guards read. Nothing is cached between reloads except
  the cookie the browser holds.

**How the browser learns the caller's role — resolved in bolt 001's design, not by a human ruling.**
The role claim sits inside the JWT, which is in an HttpOnly cookie no JavaScript can read (ADR 0023
GR-090), and no `/me` route may be added (ADR 0021 GR-066). Bolt 001's design (§"API: `POST
/auth/login`", `memory-bank/bolts/001-access-and-reference/ddd-02-technical-design.md`) answers it:
the **200 response body carries the signed-in employee's `employeeId`, `name`, `role` — no token.**
This is an **agent design decision, reviewed at a checkpoint — not a human ruling**; it is cited as
the design source, not claimed as a Decided value. No claim is decoded in the browser and no `/me`
route is added. `SessionService.role` — populated from the sign-in response body — is the single
source the guard and the visibility matrix read (the seam below stands).

## Role-Based Visibility and Guards (ADR 0013)

`visibility.ts` carries ADR 0013's matrix as data; `surface.guard.ts` is a `CanActivateFn` that reads
`SessionService.role` and the route's `data.surface`. **The guard is visibility, not enforcement**:
the server checks every route and scope (AC2.6, AC12.6; `instructions.md` §Build item 7).

| Surface | owner | sales manager | salesperson | operator | Source |
|---|---|---|---|---|---|
| Lead list | visible (report allow) | visible, own team | **hidden** (report deny; reads own leads) | **hidden** | ADR 0013; `use-cases.md` §Actors |
| Lead detail | visible | visible, own team | visible, own leads | **hidden** | ADR 0013 |
| Quotation and lead editor | visible | visible | visible | **hidden** | ADR 0013 |
| Roster view | visible | visible | visible (**own entries only**) | visible (**own entries only**) | ADR 0013 (GR-020) |
| Roster edit (`POST /roster-entries`) | visible | visible | **hidden** | **hidden** | ADR 0013 |
| Check-in and check-out | visible | visible | visible | visible | ADR 0013 |
| Target view | **hidden** (deny — no target on the owner) | visible (own record) | visible (own record) | **hidden** | ADR 0013 |

- **`allow` is permission to call, not to see everything** — the scope rule still narrows what a
  surface may show (ADR 0012). The roster view renders a partial week for salesperson and operator;
  the server decides how much of the week they may see (ADR 0013 Consequences).
- **A 404 is the not-found state** — identical for out-of-scope and nonexistent, hinting nothing
  (ADR 0003; ADR 0018 GR-015; `use-cases.md` §The six surfaces). The screen never names the record's
  owner and never says "you may not see this".
- **A 403 is a role denied the route itself** (ADR 0018). **WAITING — which screen state a 403 shows
  is not stated by any source.** The design keeps one error renderer ready to show whatever wording a
  human rules; no wording is invented and no screen claims a record exists.
- **The guard reads `SessionService.role`** — populated from the `POST /auth/login` 200 body
  (`employeeId`, `name`, `role`, no token), per bolt 001's design (an agent design decision reviewed
  at a checkpoint, not a human ruling — previous section). No claim is decoded in the browser.
- A navigable item is hidden for a role the matrix denies; a direct URL to a hidden surface is
  refused by the guard, never by a redirect that reveals the surface exists.

## The Six Screens — Components and Four States

Every surface states all four — **empty, loading, error, permission-denied** — with real English
labels (ADR 0021 GR-070; the one label set lives in `shared/labels.ts`; wording is **WAITING** where
the source gives only a description). The state renderers are shared; each surface maps its own
state. Loading keeps layout stable and keyboard-reachable; error shows the server's own message and
a keyboard-reachable retry, never a stack trace; the not-found state is the same rendering for both
causes (ADR 0003). `data-testid` hooks on each state (`state-loading`, `state-empty`, `state-error`,
`state-not-found`) give the Playwright suite stable selectors (`testIdAttribute: 'data-testid'`).

### 1. Lead list — req 4 (`LeadListComponent`)

| State | Rendering | Source |
|---|---|---|
| Empty | A real label (e.g. "No leads yet") with the create action; no filler text | `use-cases.md` §1 |
| Loading | Stable layout, keyboard reachable | `use-cases.md` §1 |
| Error | Server's own message, retry from the keyboard | `use-cases.md` §1 |
| Permission-denied | A 404 renders the not-found state; another's lead is not shown or revealed | `use-cases.md` §1; ADR 0003 |
| Content | Paged list, sortable and filterable; opens on **all open leads** (`new`, `contacted`, `quotation`); a month filter exists and is not the default (GR-074; ADR 0019); numbers from `GET /reports/leads?month=` | ADR 0019 GR-074; model |

Paging uses the server's page parameters (default 20, max 100); default sort/filter **WAITING**
(GR-079). The list read path is **WAITING** (unnamed).

### 2. Lead detail — req 3 (`LeadDetailComponent`)

| State | Rendering | Source |
|---|---|---|
| Empty | "This lead does not exist" — the same text for a record the person may not see | `use-cases.md` §2 |
| Loading | Loading for stage, owner and history | `use-cases.md` §2 |
| Error | Server's clear error, including a 422 naming the bad field | `use-cases.md` §2 |
| Permission-denied | 404; no hint the lead exists, no owner named | `use-cases.md` §2 |
| Content | Stage, owner, ownership history (new owner + moment, in change order — ADR 0020 GR-061), and the lost reason when lost; stage moves are forward only, `won`/`lost` terminal (ADR 0021 GR-087); the screen offers only legal moves | ADR 0020; ADR 0021 |

Stage moves call `PATCH /leads/{id}/stage`. Reading a lead by id is **WAITING** (unnamed).

### 3. Quotation and lead editor — req 2 (`LeadEditorComponent`)

| State | Rendering | Source |
|---|---|---|
| Empty | Quantity, sizes, colours and deadline fields, empty, with real labels | `use-cases.md` §3 |
| Loading | Save disabled with a visible working state, focus preserved | `use-cases.md` §3 |
| Error | Field-level 422 errors next to the bad field, screen-reader readable (`aria-describedby` to the field's error element) | `use-cases.md` §3 |
| Permission-denied | Operator or non-owner: **404**, not a disabled form | `use-cases.md` §3 |

Create calls `POST /leads`. **201** is returned whether the lead is assigned or waiting; when the
lead waits with no owner the screen states the result as waiting (ADR 0017 GR-049). Editing an
existing lead's fields is **WAITING** (unnamed path). Creating a lead does not make the creator its
owner (ADR 0013).

### 4. Roster view — req 8 (`RosterComponent`)

| State | Rendering | Source |
|---|---|---|
| Empty | "No one is rostered this week", week selector usable | `use-cases.md` §4 |
| Loading | Loading per day and shift cell | `use-cases.md` §4 |
| Error | Clear message; the two refusals are **errors, not warnings** — approved leave, two shifts at once | `use-cases.md` §4; ADR 0018 GR-045 |
| Permission-denied | 404 for a person outside scope; partial week for salesperson/operator (server decides) | `use-cases.md` §4; ADR 0013 |

Reads `GET /roster?week=` where `week=` is the Monday `yyyy-MM-dd` (ADR 0016 GR-030). The week is
ISO Monday–Sunday, Dhaka; Friday–Saturday sit inside it (ADR 0016 GR-028; ADR 0001). Refusals come
back from `POST /roster-entries`: **422** naming the employee field with `on_approved_leave` or
`already_rostered_that_day`, and a duplicate **409** (ADR 0018 GR-045, GR-052) — the component
renders whatever status/body the server answers, not a hard-coded code.

### 5. Check-in and check-out — req 7 (`AttendanceComponent`)

| State | Rendering | Source |
|---|---|---|
| Empty | "Not checked in" with the check-in action | `use-cases.md` §5 |
| Loading | Working state on the button; focus stays on it | `use-cases.md` §5 |
| Error | Clear message including the **409** already checked in — never a crash | `use-cases.md` §5; ADR 0018 GR-052 |
| Permission-denied | The person checks only themselves; another's attendance is 404 | `use-cases.md` §5; ADR 0018 |

Calls `POST /attendance/check-in` and `POST /attendance/check-out`. A check-in without a roster entry
for a running shift answers **422**, employee field, code `not_rostered_now` (ADR 0018 GR-034;
ADR 0016 GR-033). The per-minute job closes a missed check-out at shift end (ADR 0016 GR-033).

### 6. Target view — req 12 (`TargetComponent`)

| State | Rendering | Source |
|---|---|---|
| Empty | "No target set for this month" — not a misleading zero | `use-cases.md` §6; ADR 0019 GR-060 |
| Loading | Loading for target and won revenue | `use-cases.md` §6 |
| Error | Clear message; money never a float, always in taka with its sign | `use-cases.md` §6 |
| Permission-denied | Own target only; another's is 404; a salesperson never sees a colleague's revenue | `use-cases.md` §6; ADR 0013 |

Reads `GET /targets/me`. One target row per salesperson per month (`employee_id`, `month` `yyyy-MM`,
`amount` — ADR 0019 GR-060); the target counts won leads (ADR 0024 GR-059).

## Shared Rendering Rules

### Bangla text (ADR 0021 GR-068/GR-069; MR-4)

- Every free-text field accepts Bangla and English; the value is rendered **as stored** — no
  transliteration, no normalisation, no script detection. A name written in Bangla saves, searches
  and prints unchanged (`src/web/src/styles.css` carries the `'Noto Sans Bengali'` font stack —
  `unit-brief.md`).
- The interface is **English only for now** (ADR 0021 GR-069, GR-070): one label set, no Bangla
  label resource, no bilingual toggle. Bangla labels are deferred, not designed.
- Printing is the browser's print of the page — no server document (ADR 0021 GR-068). A print
  stylesheet keeps the Bangla stack.
- Inputs and cells keep `dir="ltr"` and the Bangla font stack so mixed text renders.

### Dhaka dates (ADR 0002; ADR 0016 GR-027)

- Timestamps arrive as UTC instants and are **displayed in `Asia/Dhaka`** — the only zone; no
  two-zone conversion. `DhakaDatePipe` formats with `timeZone: 'Asia/Dhaka'` (Bangladesh observes
  no DST), never the browser-local zone.
- A shift is a UTC instant (10:00–16:00 Dhaka = 04:00–10:00 UTC; 16:00–22:00 = 10:00–16:00 UTC —
  ADR 0016 GR-027); the screen displays the Dhaka wall time the server's instant denotes.
- The screen never computes a deadline or a working-day count in the browser — the 2-working-hour
  clock is bolt 004's and the working-day count is bolt 003's (ADR 0006, ADR 0016).
- `week=` is the Monday `yyyy-MM-dd`; `month=` is `yyyy-MM`; both default to the current Dhaka
  week/month (ADR 0016 GR-030).

### Money in taka (ADR 0007; ADR 0019 GR-057, GR-058; MR-7)

- Every money value is the server's `decimal(18,2)`; the client treats it as a **string**, never
  parses it to a JS `Number`/float and never sums it (GR-057; banker's rounding is the server's).
- `TakaPipe` renders **`৳` + two decimals with digit grouping**, as ADR 0019's example shows
  `৳5,00,000.00` — never the letters `BDT`, never a bare number (GR-058).
- A missing target is stated as "no target set", not rendered as `৳0.00` (ADR 0019 GR-060; QA-137).

### Error contract (unit 001; ADR 0018; `unit-brief.md` §Integration Points)

The typed body `{"errors":[{field,code,message}]}` is mapped by `api-error.ts`. The screen shows
the `message` next to its field (422) or as the error state; no stack trace, no crash. Statuses are
the ruled set (ADR 0018): **401** no credential → sign-in; **403** role denied → **WAITING** screen
state; **404** out of scope or missing → the not-found state, identical both ways; **409** duplicate
(already checked in; duplicate roster entry) → clear message; **422** validation, naming the field.
A refusal is an error, not a warning (ADR 0018 GR-045). The client does not auto-retry a write; a
manual retry by the person is allowed.

## Data Access, Transactions, the Clock

- **Data access:** none. The bolt is stateless — no store, no cache, no `localStorage`
  (`unit-brief.md` §Data Storage). Every figure is fetched per request.
- **Transactions:** none. The browser opens no transaction and takes no lock; the `SERIALIZABLE`
  assignment transaction is bolt 004's (ADR 0010). The client does not auto-resubmit a write
  (`ddd-02` of the model §Transactions; GR-052 ruled 409 for a duplicate).
- **The clock:** no client clock decides any rule; the server's UTC values are rendered in Dhaka
  (ADR 0002; ADR 0016). `new Date()` is used only to format a stated server value, never to judge.

## Playwright Browser Tests (`e2e/`)

**Tool and config** (ADR 0022 GR-075; `docs/getting-started.md` §5.4; `e2e/playwright.config.ts`):
Playwright **1.66.1**. The config **starts the app it tests** — `docker compose up -d --wait` from
the repository root (`cwd: '..'`), waiting on `http://localhost:4200`; `E2E_SKIP_WEBSERVER=1` skips
the start when the stack is up. Inside compose `E2E_BASE_URL=http://web` reaches the front end over
the compose network. Retries 0 locally, 1 on CI. The suite exercises the **nginx single-origin
deployment that ships**, not `ng serve`.

**Two projects** — `chromium` (desktop) and `phone` (Pixel 7) — and **`testIdAttribute:
'data-testid'`** (`bolt.md` Notes; ADR 0022). A Playwright coverage report is skipped for now
(ADR 0022 GR-076/GR-077).

### How login is done through the UI

Each role that a scenario needs signs in **through the sign-in screen**, not by a token:

1. Navigate to the sign-in screen (under `/app`; the committed route).
2. Fill the email field and the password field with the seeded account for the role
   (`POST /auth/login` — ADR 0014, ADR 0023). **The seed's exact addresses and passwords are not
   named in the ADRs — WAITING** (ADR 0022 GR-024 says the seed is fictional, `example.com`
   addresses for the eight roles' holders; the literal values are the implement stage's to read
   from the committed seed, not to invent here).
3. Submit; the server sets the HttpOnly cookie and the browser sends it on every later request —
   the test holds no token, and no `Authorization` header is set (ADR 0023 GR-090).
4. A shared helper `signIn(page, role)` drives this once per context; each test context is signed
   in as the role its scenario names. No JavaScript storage is inspected for a token.
5. A wrong-password scenario signs in with a wrong credential and asserts the single 401 message
   (QA-11), with no field shown as "unknown email".

### Spec structure and scenarios traced to QA-01…QA-141

Specs live in `e2e/`. **Corrected 2026-12-24:** this paragraph used to say the committed stubs
`crm.spec.ts` and `hr.spec.ts` stubbed the API with `page.route(...)` through
`e2e/tests/answer.ts`. Commit `f0733df` deleted all three files and replaced them with specs that
drive the live endpoints; no `page.route` stubbing remains anywhere in `e2e/`. What is on disk is
`sign-in.spec.ts`, `lead-list.spec.ts`, `lead-editor.spec.ts`, `lead-detail.spec.ts` and
`smoke.spec.ts`, with `e2e/support/screen.ts` and `e2e/support/sign-in.ts`. `smoke.spec.ts` still
covers the served front end and `/health`.
Each test is **named after the checkpoint it proves** (`instructions.md` §Test item 1). The five
`UI`-typed checkpoints are QA-14, QA-91, QA-98, QA-137, QA-139; every other row is an API/unit/manual
checkpoint re-driven as a screen scenario — the checkpoint's type is transcribed, not changed
(`qa-checkpoints.md` §5).

**The table below is the design's proposal, not the tree.** Four of its rows were never written:
`bangla.spec.ts`, `roster.spec.ts`, `attendance.spec.ts` and `target.spec.ts` do not exist, so the
Bangla round-trip, the roster view, the check-in and check-out surface and the target view have no
browser spec. **None of the specs has been run.**

| Spec (proposed) | Scenario | QA checkpoint(s) (name verbatim) | Surface |
|---|---|---|---|
| `sign-in.spec.ts` | Valid sign-in; 401 same body for wrong password / unknown email; 401 to an unsigned caller; role-forbidden route refused | QA-07 "signs in an employee with their own credentials and knows their role"; QA-11 "does not reveal whether a login identifier exists on a wrong password"; QA-09 "answers 401 to an unsigned caller on every route"; QA-10 "refuses a route the caller's role does not allow"; QA-12 "refuses a role-forbidden route when called without the browser" | Sign-in / gate |
| `lead-detail.spec.ts` | Out-of-scope record renders the same not-found state; customer history shown alongside the customer | QA-17 "answers 404 when a salesperson asks for a colleague's lead"; QA-18 "answers an out-of-scope record exactly as it answers a nonexistent one"; QA-19 "answers 404 when a manager asks for a record outside their team"; QA-14 "shows a customer's history alongside the customer" (**UI**) | Lead detail / editor |
| `lead-list.spec.ts` | Paged, sortable, filterable, scoped list | QA-20 "lists only the caller's own leads"; QA-05 "pages a list of employees that outgrows one page" (pattern); QA-21 "applies the owner's scope when the owner asks for another person's record" | Lead list |
| `lead-editor.spec.ts` | Create, stage moves, lost reason, waiting lead | QA-22, QA-24, QA-25, QA-27, QA-28, QA-29, QA-30, QA-33, QA-34, QA-35, QA-37, QA-38, QA-39, QA-96, QA-87, QA-102 | Editor / lead detail |
| `bangla.spec.ts` | Bangla name round-trip, search, print | QA-42, QA-43, QA-44 "finds a customer by a part of a Bangla name", QA-45 "finds a customer by a part of an English name", QA-46 "prints a Bangla name unchanged" (manual — the browser checks the stored rendering; the print check is recorded by hand) | Lead surfaces |
| `roster.spec.ts` | Week read; both refusals as errors; scope | QA-67, QA-68 "reads a week's roster as who works which day and which shift", QA-69, QA-70, QA-71, QA-72, QA-73, QA-74, QA-75, QA-76 "answers a roster refusal with a status the module rules permit" | Roster view |
| `attendance.spec.ts` | Check-in, check-out, duplicate 409, off-roster 422, other's 404 | QA-60, QA-61, QA-64 "refuses a second check-in and stores no second attendance record", QA-65 "answers 404 when a person asks for another's attendance record", QA-66 | Check-in/out |
| `target.spec.ts` | No target set; amounts in taka with sign; own only | QA-135, QA-136, QA-137 "states that no target is set rather than showing a misleading zero" (**UI**), QA-138, QA-139 "renders every amount in taka with its sign" (**UI**) | Target view |
| `smoke.spec.ts` | Served front end and `GET /health` | — | Shell |
| notices (not designed) | Waiting lead / assignment / deadline notices — no notice surface exists in this bolt | QA-91 "sends the receiving salesperson an in-app notice" (**UI**; AC17.3); QA-98 "sends the sales manager an in-app notice when a lead waits" (**UI**; AC18.3) | Notice (out of scope) |

Every surface is exercised in **both projects** (`chromium` and `phone`): the phone project proves
the layout is readable on a pixel-7-sized viewport (ADR 0022; `instructions.md` §Code and Git item
6). A test that would still pass with the rule deleted is deleted (`AGENTS.md` §Policy).

## NFR Implementation

| Requirement | Design approach | Source |
|---|---|---|
| No token in JavaScript | HttpOnly cookie; `withCredentials`; no storage; no `Authorization` header | ADR 0023 GR-090 |
| Readable on a phone, usable by keyboard | Semantic HTML, focus management on state changes, keyboard retry, `phone` Playwright project | ADR 0022; `instructions.md` §Code and Git item 6 |
| Money never a float; always with `৳` | String-based `TakaPipe`; banker's rounding stays server-side | ADR 0019 GR-057/GR-058 |
| Bangla works through printing | `'Noto Sans Bengali'` stack; data rendered as stored; browser print | ADR 0021 GR-068; MR-4 |
| Dhaka display, UTC storage | `DhakaDatePipe` with `Asia/Dhaka`; server supplies UTC | ADR 0002; ADR 0016 GR-027 |
| No crash, no stack trace | Error contract mapped once; states render the server's `message` | ADR 0018; `instructions.md` §Build item 8 |
| Complexity ≤ 15, < 5% duplication | Illustrative, not a gate; SonarQube measures | ADR 0022 GR-076/GR-077 |
| Coverage web 65% | Target, not a gate; `npm --prefix src/web run test:coverage` | `qa-checkpoints.md` §6; ADR 0022 |

## Tests for `src/web` (Karma + Jasmine)

Unit tests under `src/web` in Karma + Jasmine, headless Chromium (`docs/getting-started.md` §5.3;
`npm --prefix src/web run test:coverage`). They cover the front-end pieces that are not a business
rule: the `TakaPipe`, the `DhakaDatePipe`, the API client's path mapping and error mapping, the
visibility matrix and the guard, and each surface's four-state rendering. No web test re-derives a
rule from units 001–005 — a test that would pass with the business rule deleted is deleted
(`AGENTS.md` §Policy).

**The target surface's spec is not in git.** `.gitignore:48` ignores any directory named `target/`,
which matches `src/web/src/app/features/target/` — the surface itself and its spec, five files in
all. `src/web/src/app/app.routes.ts:80` lazy-loads `./features/target/target.component`, so a clean
checkout cannot build the front end. Recorded here on 2026-12-24; fixing it is a `.gitignore` change
and that is a human call.

## Implementation Order (per the unit brief's Notes)

The unit does not wait for all five bolts: the **roster view** (surface 4) needs only bolt 003's
read endpoints, and the **target view** (surface 6) needs only `GET /targets/me` — build those two
first, then the shell and the shared state/pipes, then the lead surfaces once assignment exists
(`unit-brief.md` §Dependencies, §Notes; `work-distribution.md` §4). The adr stage is skipped (no
ADR-worthy decision — see §Architecture Pattern).

## Waiting-on-Ruling Summary

- **Unnamed lead paths** — lead list read (UC6), lead read by identifier, edit an existing lead:
  no ruling, no gap row id; recorded, not invented (GR-066 closes the endpoint list).
- **How the browser learns the caller's role** — resolved by bolt 001's design (§"API: `POST
  /auth/login`"): the 200 response body carries `employeeId`, `name`, `role` (no token). Agent
  design decision reviewed at a checkpoint — not a human ruling; cited, not claimed as Decided. The
  HttpOnly cookie stays unreadable and no `/me` route is added (ADR 0023 GR-090; ADR 0021 GR-066).
- **403 screen state** — which screen state a role-denied 403 shows is not stated (ADR 0018).
- **GR-079 (in part)** — default sort and default filters of paged lists; page size 20/100 ruled.
- **GR-070** — exact English label wording (real labels required; no placeholder); the one label
  set exists, the literal strings wait on the ruling.
- **Notice surface** — out of scope this bolt (ADR 0020 GR-053 delivery decided: pulled on load);
  QA-91 and QA-98 stay traced, not designed.
- **Seed credentials** for the browser tests — the seed's literal addresses/passwords are not in
  the ADRs (fictional `example.com` addresses only; ADR 0022 GR-024); the implement stage reads them
  from the committed seed.
- **GR-080** (submission deadline) and **GR-088** (OKR bands) — open; neither touches this bolt.
- **GR-010 (in part)** — token lifetime and refresh; the browser holds no token and does not refresh.
