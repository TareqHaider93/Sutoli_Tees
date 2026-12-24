# Run the whole application and walk the whole flow

Written from reading `docker-compose.yml`, `Makefile`, `scripts/stack.mjs`, `Program.cs`, the
seed (`src/api/SutoliTees/Data/Seed/`), the endpoints, the Angular app and the Playwright suite.
**Nothing here has been run.** See §10.

---

## 1. What this machine needs first

| Check | State on this machine (2026-12-24) | What to do |
|---|---|---|
| Docker running | Running (engine 29.10.2) — the stack was started and stopped with `node scripts/stack.mjs` | — |
| `docker compose` | v5.8.1 present | — |
| `make` | **Not installed** | Use the Node entry point instead (§2) |
| Node | v24.18.0 present | — |
| `.env` | Present, `Sutoli_Db_Container_Secret` set, ports 8080 / 4200 / 1433, `Seed__Enabled=true`, token 60 min | — |
| `e2e/node_modules` | **Absent** | `cd e2e && npm install && npx playwright install chromium`, or run the suite in its container (§8) |
| `docs/api/openapi.yaml` | Committed, 13 operations | §9 blocker 1 — stale: ADR 0026 added two routes it does not carry |

`make` targets below are shown for a machine that has it; every one has a `node scripts/stack.mjs`
or `docker compose` equivalent in the same row.

---

## 2. Start the stack

```bash
node scripts/stack.mjs start        # or: make up
```

Builds `api` and `web` **only if the image is missing**, then `docker compose up -d --wait`. It
starts exactly three services — `db`, `api`, `web` — and waits until the API's health check
answers `"status":"ok"`, which happens after the migrations and the seed have landed. The
per-minute worker is a `BackgroundService` inside `api`, not a container of its own.

The first run builds two images and starts SQL Server, so it is the slow one.

| URL | What |
|---|---|
| `http://localhost:4200` | The Angular front end, served by nginx on the same origin as the API |
| `http://localhost:8080/health` | The API's health check |
| `http://localhost:8080/swagger` | Swagger UI, served from the running app |

```bash
node scripts/stack.mjs status        # containers + a health probe
node scripts/stack.mjs logs api      # follow the logs
node scripts/stack.mjs stop          # stop, keep the database volume
node scripts/stack.mjs reset         # stop and DELETE the volume (asks first)
```

Use `reset` when you want the seed's "today" rebuilt — the seed is time-dependent (§7).

---

## 3. Seeded accounts

One password for every account: **`Sutoli-Tees1!`** (`Data/Seed/Seeder.cs:21`).

| Email | Name | Role | Notes |
|---|---|---|---|
| `owner@example.com` | Tareq Rahman | owner | Outside the ownership scope — reads every record |
| `manager@example.com` | Rina Akter | sales manager | Team: the five salespeople below |
| `karim@example.com` | Karim Ahmed | salesperson | **Senior** |
| `salma@example.com` | Salma Akter | salesperson | **Senior**, on approved leave today — never eligible |
| `rahim@example.com` | Rahim Uddin | salesperson | Junior |
| `nabila@example.com` | Nabila Islam | salesperson | Junior |
| `farhan@example.com` | Farhan Hossain | salesperson | Junior |
| `operator1@example.com` | Jamal Uddin | operator | No manager |
| `operator2@example.com` | Kamal Hossain | operator | No manager |
| `operator3@example.com` | Sohel Rana | operator | No manager |
| `operator4@example.com` | Rubel Mia | operator | No manager |
| `operator5@example.com` | Hasan Mahmud | operator | No manager |
| `operator6@example.com` | Imran Khan | operator | No manager |

Sign in at `http://localhost:4200/app/sign-in`. A wrong password and an unknown email answer the
same 401 and the screen shows the one message `Sign in to continue.` An empty email or password
answers 422 and the message sits beside each field.

**The role is in memory only.** After a page reload the shell shows every nav link again and the
route guard stops hiding anything; the server still refuses each call it must. That is by design
(ADR 0023 — no token in JavaScript). The token lives 60 minutes (`Jwt__AccessTokenMinutes`).

---

## 4. Seeded data

The full listing, with row counts and the rules the seed obeys, is in
[seed-data.md](seed-data.md). The short form:

### Shifts (fixed ids, `Data/Seed/SeedRoster.cs`)

| Shift | Id | Dhaka | UTC |
|---|---|---|---|
| First | `11111111-1111-4111-8111-111111111111` | 10:00–16:00 | 04:00–10:00 |
| Second | `22222222-2222-4222-8222-222222222222` | 16:00–22:00 | 10:00–16:00 |

### Today (`Data/Seed/SeedToday.cs`)

- Six operators rostered on every working day of the current Dhaka week, alternating shifts
  (three on the first, three on the second).
- Salma has an **approved leave request covering today**.
- Salespeople (except Salma) rostered on every working day of the week, on the shift running at
  seed time — or the first shift when none is running.
- **Only if a shift is running at seed time** is each salesperson checked in. That is what makes
  assignment have eligible candidates.

### Leads (`Data/Seed/SeedLeads.cs`)

| Customer | Pieces | Sizes | Colours | Owner | Stage |
|---|---|---|---|---|---|
| Uttara Apparels | 60 | M, L | white, navy | Karim | new — created more than two working hours ago, so the per-minute job moves it |
| Mirpur Prints | 300 | M, L, XL | white, black | Karim | new — the seniority gate's example |
| Gulshan Garments | 120 | S, M, L | grey | Rahim | contacted |
| Dhanmondi Knitwear | 80 | M, L, XL | blue | Nabila | quotation |
| Motijheel Textiles | 150 | M, L | white | Farhan | won, amount 120000.00 |
| Banani Fashions | 40 | S, M | black | Rahim | lost, reason "Chose a cheaper printer" |

### Targets (`Data/Seed/SeedTargets.cs`)

`500000.00` taka for each of the five salespeople, in the current Dhaka month.

---

## 5. Who may open what (ADR 0013)

| Surface | owner | sales manager | salesperson | operator |
|---|---|---|---|---|
| Leads list + report | yes | yes (own team) | nav link hidden; a **fresh load** of `/app/leads` opens the list (the server allows it) and the report answers 403 | no |
| Lead detail | yes | yes (own team) | yes (own leads) | no |
| Create a lead | yes | yes | yes | no |
| Roster read | yes | yes (own team) | yes (own entries) | yes (own entries) |
| Roster add | yes | yes | no | no |
| Check-in / check-out | yes | yes | yes | yes |
| My target | no | yes | yes | no |
| Leave request | API only — no screen | API only | API only | API only |

---

## 6. The flows to walk

Each step states what the server should answer. A refusal is an error, not a warning.

### A. Sign in and the shell
1. `/app/sign-in`, `owner@example.com` + the password → lands on `/app/roster`.
2. The nav shows **Leads**, **Roster**, **Check-in and check-out** — and no **My target**.
3. Sign in as `manager@example.com` → **My target** appears. As `operator1@example.com` → no
   **Leads**, no **My target**.
4. Wrong password → one message, no hint which field was wrong.
5. Operator opens `/app/leads` by URL → the server's own `This action is not allowed for your role.`

### B. Lead list (`/app/leads`)
1. As owner: all six seeded leads, a pager reading `Page 1 of N, M leads`.
2. Filter by **Customer name**, **Stage**, **Sort by** → **Show leads** puts the choice in the
   address; **Clear the search** returns to the full list.
3. The report panel below reads the month's counts per salesperson and each lead's first-contact
   speed; a lead never contacted says `Not contacted yet`.
4. As salesperson: own leads list; the report panel shows the server's 403 message.

### C. Lead detail (`/app/leads/{id}`)
1. Stage, lost reason when lost, salesperson, pieces, sizes, colours, deadline, next follow-up,
   and **Who has had this lead**.
2. A lead with no owner says `Waiting for someone eligible to check in` and `No one yet`.
3. A colleague's lead (as salesperson) and a random GUID both render `This lead does not exist`
   and name nothing — the two must look identical.
4. Move the stage: forward only; `won` needs an amount, `lost` needs a reason. An illegal move
   answers 422 and the message sits beside the field.

### D. Create a lead (`/app/leads/new`)
1. Fill customer name, pieces, sizes, colours, deadline → **Save the lead** → 201 and the detail
   screen.
2. **100 pieces or more** goes to a senior salesperson only (Karim, Salma — and Salma is on leave).
3. Nobody eligible checked in → the lead waits with no owner (still 201).
4. No pieces, or no deadline → 422 naming `quantity` / `deadline`.
5. Creating a lead does not make the creator its owner.

### E. Roster (`/app/roster`)
1. The Monday–Sunday week with both shifts as columns; **Previous week** / **Next week** move it.
2. Typing any date into **Week containing** opens the Monday of that date's week:
   `roster.component.ts:52-55` sends `mondayOf(picked)`, never the raw value.
3. As owner or manager: **Add to the roster** (employee id, day, shift). Three refusals, each an
   error: a person on approved leave that day → 422 `on_approved_leave`; an identical entry
   already stored → 409 `conflict`; a second shift the same day → 422 `already_rostered_that_day`.
4. As salesperson or operator: read only, own entries.

### F. Check-in and check-out (`/app/attendance`)
1. Before any check-in: `Not checked in`, both buttons offered.
2. **Check in** needs a roster entry for a shift running *now* — otherwise 422
   `You are not rostered for a shift that is running now.`
3. A second check-in while checked in → 409 `You are already checked in.`
4. **Check out** writes the moment on the same record; with no open record → 404.
5. A reload shows both buttons again — there is no endpoint that reads today's record.
6. Checking in retries every waiting lead, longest waiting first.
7. The per-minute job closes a missed check-out at shift end.

### G. My target (`/app/target`)
1. As manager or salesperson: the month, won revenue, target `৳5,00,000.00`, percent reached.
2. No target row → `No target set for this month`, never `৳0.00`.
3. As owner or operator → the server's 403.

### H. Leave (no screen — Swagger or `curl`)
1. `POST /leave-requests` `{start, end}` as any role → 201, pending.
2. `POST /leave-requests/{id}/approve` as owner or manager → 200. Approving moves no lead.

### I. Bangla
Create a lead whose customer name is written in Bangla → it saves, appears in the list, and a
part of the name finds it. Values are rendered as stored.

### J. Phone
The `phone` (Pixel 7) Playwright project runs every spec at phone size.

---

## 7. Time-of-day rules that change what you see

- **Working days are Sunday–Thursday.** Friday and Saturday are the weekend (ADR 0001).
- **Shifts are 10:00–16:00 and 16:00–22:00 Dhaka (UTC+6).**
- **Outside working hours nothing is seeded as checked in**, so a new lead waits and a check-in
  is refused. Seed the stack inside a shift to see assignment happen.
- The per-minute job moves an overdue `new` lead past its two-working-hour deadline, closes a
  missed check-out at shift end, and writes a missed follow-up notice once per lead-date pair.
- Every date on screen is Dhaka; storage is UTC.

---

## 8. The automated checks

```bash
# everything, in containers
node scripts/stack.mjs test                       # or: make test

# browser flows only, against a stack that is already up
docker compose --profile test run --rm e2e        # or: make test-e2e

# browser flows on the host (needs e2e/node_modules and the chromium download)
cd e2e && npm install && npx playwright install chromium
E2E_SKIP_WEBSERVER=1 npm test
```

The Playwright config starts the stack itself (`docker compose up -d --wait` from the repo root)
unless `E2E_SKIP_WEBSERVER=1`; inside the container it reaches `http://web` over the compose
network. Two projects run every spec: `chromium` and `phone`. Retries are 0 locally, 1 on CI.

Specs that exist: `smoke`, `sign-in`, `lead-list`, `lead-detail`, `lead-editor`.
Those five check one rule at a time; none of them walks the roster, the check-in, the target or a
Bangla name. Those four flows are walked by the demo below and are still manual as suites of
their own.

### The recorded walkthrough

```bash
node scripts/stack.mjs demo                       # or: make stack-demo   (YES=1 skips the question)
```

It deletes the database volume (it asks first), rebuilds `api`, `web` and `e2e`, starts the stack
and runs `docker compose --profile test run --rm -e E2E_DEMO=1 e2e`. Under `E2E_DEMO=1` the
config reads `./demo` instead of `./tests`, runs one worker so the steps follow one another, and
records a video and a screenshot of every step at desktop size only — no phone project. The files
land in `e2e/test-results` and `e2e/playwright-report`, which compose mounts back onto the host.
The assertions are the suites' own, so a step that fails fails the command.

`e2e/demo/walkthrough.spec.ts` walks, in order: the owner signing in and the shell naming them;
the seeded roster week, an empty week and one added entry, with the approved-leave refusal; the
lead list with the report of the month, then one open lead and one lost lead in full; a lead named
in Bangla, created, moved forward to won and found again by part of its name; a salesperson's own
target and won revenue; leave asked for and approved with no lead moved; an operator checking in
and out on the running shift; the operator on the other shift refused a check-in and refused the
lead list; and signing out, after which the next call answers 401.

Two use cases have no surface to walk: editing an existing lead's details has no route, and the
in-app notices have no screen. The check-in step skips itself when no shift is running, because
the server refuses every check-in outside working time (§7).

---

## 9. Known blockers and gaps

1. **`docs/api/openapi.yaml` is committed but stale.** It describes 13 operations and the code maps 15 routes:
   ADR 0026 added `POST /auth/logout` and `GET /auth/me`, which the file does not carry. The drift test
   `the_committed_document_matches_the_generated_one` compares `paths`, so it fails until the file is regenerated:
   ```bash
   docker compose --profile test run --rm --no-deps --entrypoint dotnet test \
     run --project src/api/SutoliTees -- openapi
   ```
   (or `make openapi`.)
2. **Roster week picker** — the screen normalises the picked date to its Monday
   (`roster.component.ts:52-55`), so `week=` never carries a non-Monday. The 422
   `The week must name the Monday of the week.` is reachable only by calling `GET /roster` directly.
3. **Sign-out does not revoke the token** — `POST /auth/logout` clears the cookie (ADR 0026), and
   the stateless JWT itself stays valid until its 60 minutes run out.
4. **No attendance read endpoint** — the screen cannot show the current state after a reload.
5. **No employee-list endpoint** — the roster form can only suggest people already rostered that
   week.
6. **No notice surface** although the API writes notifications.
7. **No edit-lead endpoint** — the editor creates only.
8. **Bolt 006 records are stale**: `bolt.md` still shows stage 4 unchecked and `blocks: true`, and
   `ddd-03-test-report.md` says "Not run" and cites two spec files that were deleted.

---

## 10. What has not been run

No build, no test suite, no lint, no browser run, no seed was executed while writing this file.
Every command and every expected answer is transcribed from the source named beside it. `make` is
not installed on this machine, so the commands below have not been tried here. Docker is running
and the `sutoli_tees-api`, `sutoli_tees-web` and `sutoli_tees-test` images are built, and no
container of this project is up.
