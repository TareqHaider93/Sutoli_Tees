# Getting started — Sutoli_Tees

> **Not a hand-in document.** `instructions.md` §Code and Git item 8 says "Write no documents beyond the ones this
> paper lists." This file is not on that list. It exists because the team asked for it. Delete it, and
> `docs/developer-guide.md` and `docs/work-distribution.md`, before the final commit — or keep them and accept the
> risk. That is a human call.

Companion to `docs/developer-guide.md` (the rules) and `docs/work-distribution.md` (who owns what). This file is
**only** how to get each part running.

---

## 0. Before anything: the command policy

**Do not run a build, a test, an install, a lint, a typecheck, a migration, a docker command or a commit without
explicit human authorisation.** Every command below is written so you can read it, decide, and run it yourself.

No build, test suite, lint, install or coverage run has been performed in this repository. The coverage figures in
`instructions.md` §Test item 8 — API 80%, web 65% — are **targets**, not measurements.

---

## 1. Prerequisites

| Tool | Why | Notes |
|---|---|---|
| **Docker Desktop, running** | The only real prerequisite. Every `make` target goes through compose | `Makefile:2` — "Every target works through Docker, so the only prerequisite is Docker" |
| **Node 22+** | `npx specsmd@latest install`, and `npm install` in `src/web` and `e2e` | Not needed for the API |
| **.NET SDK 10** | **Optional.** Only if you want to run the API or the tests on the host instead of in a container | `dotnet-ef` 10.0.16 is pinned in `.config/dotnet-tools.json`; run `dotnet tool restore` |
| **Git** | Four people push here | `make hooks` writes `core.hooksPath` into your local git config |

---

## 2. First clone — six steps

```bash
git clone https://github.com/TareqHaider93/Sutoli_Tees.git
cd Sutoli_Tees

cp .env.example .env          # then set Sutoli_Db_Container_Secret — see below
npx specsmd@latest install    # recreates .specsmd/ — it is gitignored, so a fresh clone has none
npm install --no-save fs-extra js-yaml   # the validator scripts require both; specsmd vendors neither
node scripts/generate-specsmd-skills.mjs # wires the specsmd agents and skills into .puku-cli/ — see below
make install                  # builds every image and activates the pre-commit hook
```

**`generate-specsmd-skills.mjs` is why the specsmd agents and skills now appear.** The installer
writes surfaces for the tools it detects — `.specsmd/manifest.yaml` says `tools: [copilot]`, so it
writes `.github/agents/` and `.github/prompts/` and nothing this CLI reads. The script copies the
four agent personas and the 26 skills into `.puku-cli/`, adding the `name` and `description`
frontmatter a skill needs to be listed. `.puku-cli/` is gitignored, so run it on **every** machine
and again after **every** `npx specsmd@latest install`. See `docs/work-distribution.md` §6a.

### The one value you must set

`.env.example:31` is the only required setting, and compose **refuses to start without it**:

```
Sutoli_Db_Container_Secret=
```

Minimum 8 characters, with upper case, lower case, digit and symbol. It is the local SQL Server container's password,
and `docker-compose.yml` passes it to both the `db` service and the API's development connection string, so it is
written once. **It is for your local container only — use a different value for anything shared.** `.env` is
gitignored and must never be committed; the pre-commit hook scans staged files for it.

Every other setting has a development default in `docker-compose.yml`, so there is nothing else to fill in.

### Why `npm install --no-save fs-extra js-yaml`

`artifact-validator.cjs:20-22`, `status-integrity.cjs:16-18` and `bolt-complete.cjs:127-129` each `require('fs-extra')`
and `require('js-yaml')`. specsmd vendors neither, so on a fresh clone all three fail with
`Cannot find module 'fs-extra'`. `--no-save` keeps a `package.json` out of a repo that has none — these are node
resolution, not project dependencies. (`FleetManagement` carries them in a root `node_modules/` with no
`package.json`, which is why the need is invisible from the script alone.)

### What `make install` does

`Makefile:40-43` — `hooks`, then `compose build --no-cache api web`, then `--profile test build --no-cache test
web-test e2e`. Building **is** the install: every Dockerfile stage that needs packages restores them itself, so
there is nothing left to restore afterwards. An extra `dotnet restore` would only fail, because the `api` image is
the SDK-less `runtime` stage.

**`make hooks` writes `core.hooksPath` into your local git config.** It is a per-machine setting and is never
committed. It is the one command here that changes your machine rather than the repo.

---

## 3. The one thing that blocks `make test` on a fresh clone

Verified by reading the `Dockerfile` and the tests. Not yours to work around.

| # | State | What fails | Fix |
|---|---|---|---|
| **0.11** | `docs/api/openapi.yaml` is committed but describes 13 operations, and the code maps 15 routes (ADR 0026 added `POST /auth/logout` and `GET /auth/me`) | `the_committed_document_matches_the_generated_one` compares `paths`, so `make test-api` and `make test` fail on it | `make openapi` once, then commit `docs/api/openapi.yaml` |

**The API half is not blocked by it.** The `sdk` stage copies no lock file, and `Dockerfile:31` deliberately does
**not** `COPY` `docs/api/openapi.yaml` — a `COPY` of a missing file would make the very command that creates it
impossible to run. The compose `test` service bind-mounts `./docs:/src/docs` instead, which is how the drift test
finds the committed file and how `make openapi` writes the generated one back to the host.

So: **the three API developers can start today.** `src/web/package-lock.json` and `e2e/package-lock.json` both
exist and are committed.

---

## 4. The whole stack, one command

```bash
make up
```

Runs `docker compose up -d --wait`, which starts **exactly three services** — `api`, `web`, `db` — and waits until
the API's health check answers.

| URL | What |
|---|---|
| `http://localhost:8080/health` | The API. The compose health check waits on this: the API is not "up" when the process starts, it is up when the migrations have been applied and the seed has landed |
| `http://localhost:8080/swagger` | Swagger UI, served from the running app — `instructions.md` §Build item 2 requires it served, not only committed |
| `http://localhost:4200` | The Angular front end, served by nginx |

**Ports** come from `.env`, with defaults: `Sutoli_Api_Port=8080`, `Sutoli_Web_Port=4200`, `Sutoli_Db_Host_Port=1433`.
Change one only if the port is already taken.

**The worker is already running.** The per-minute job is an in-process `BackgroundService` inside the `api` service,
not a container of its own — GR-008 and GR-009 record that this shape is still a ruling, not a decided value.

**Three compose profiles** keep the one-shot services out of `docker compose up`:

| Profile | Services | Started by |
|---|---|---|
| *(default)* | `api`, `web`, `db` | `docker compose up -d --wait` |
| `test` | `test`, `web-test`, `e2e` | `make test`, `make test-api`, `make lint`, `make openapi` |
| `sonar` | `sonarqube` | `make sonar` — a 2 GB server is not part of "one command starts the app" |

`up -d --wait` treats an **exited** container as a failure, so a suite that ran and finished would break the one
command §Build item 5 requires. That is why the profiles exist.

### 4.1 Start and stop the stack — one command

`scripts/stack.mjs` is a single entry point for the whole stack. It needs Node and Docker and nothing else, so it
works on a machine without `make`:

```bash
node scripts/stack.mjs start      # build api and web from the current source, start them with db, wait for the API, print the URLs
node scripts/stack.mjs stop       # stop the containers, keeping the database volume
```

`start` rebuilds `api` and `web` every time, so an edited file always reaches the container. Add `--no-build` to start
from the images as they are.

| Subcommand | What it runs |
|---|---|
| `start` | builds `api` and `web` **from the current source on every run**, then `docker compose up -d --wait`, then prints the three URLs and points at the seeded demo accounts. `--no-build` skips the build |
| `stop` | `docker compose down` with the `test` and `sonar` profiles named, so nothing those profiles started is left behind. The database volume is kept |
| `restart` | `stop`, then `start` |
| `status` | `docker compose ps`, then a probe of `http://localhost:8080/health` |
| `logs [service]` | `docker compose logs --follow --tail 100`, for one service or all of them |
| `reset` | `docker compose down -v` — **deletes the database volume**. Asks for confirmation unless `--yes` is passed |
| `test` | the `test` profile, exactly as `make test` runs it |

`--profile <name>` is added to every compose call, and `--help` lists every subcommand. The script exits non-zero
when Docker is not running, when compose fails, or when the health probe does not answer `"status":"ok"` — a failure
is never swallowed.

Through `make` the same commands are `make stack` (an alias for `stack-start`), `make stack-start`, `make stack-stop`,
`make stack-restart`, `make stack-status`, `make stack-logs SERVICE=api`, `make stack-reset` (`YES=1` skips the
question) and `make stack-test`. **`make up`, `make down` and `make reset` are unchanged.**

---

## 5. Per part — how to run each one

### 5.1 The API

```bash
make up                                    # in Docker — the normal path
# or, on the host, if you have the .NET 10 SDK:
dotnet tool restore
dotnet run --project src/api/SutoliTees    # needs ConnectionStrings__Sutoli in the environment
```

**Running on the host needs the connection string.** Inside the compose network the API reaches the database as
`db` and never goes through the published port. From the host it must use the container's published port, which is
what `.env.example:35` is for:

```
ConnectionStrings__Sutoli=Server=localhost,1433;Database=SutoliTees;User Id=sa;Password=<same as .env>;TrustServerCertificate=True;Encrypt=False
```

**Migrations and seed run at start, automatically.** `Program.cs:187` calls `MigrateAndSeedAsync`, which applies
migrations unless the environment is `Testing`, and seeds when `Seed__Enabled` is true. By hand:

```bash
make migrate    # dotnet ef database update --project src/api/SutoliTees
make seed       # dotnet run --project src/api/SutoliTees -- seed
```

**The seeder loads nothing today, and that is deliberate.** `Seeder.cs:14-21` names the four open questions — GR-078
(volumes), GR-011 (the login identifier), GR-073 (target figures), GR-079 (a lead's money amount). The brief
supplies only the demo's shape: 5 sales staff, 2 of them senior, 6 print operators, two shifts, a 300-piece lead.
**Do not invent seed figures to fill it.**

**`SutoliTeesDbContext` declares no `DbSet`.** `SutoliTeesDbContext.cs:12-23` says why: writing a `DbSet<T>` requires
choosing a column type, and no source states one. Each table is added by the developer who owns its epic, with the
open questions answered first. **There is deliberately no global query filter** — scope here is per-user and
per-manager-team, and GR-013 / GR-014 leave open what defines a team, so scope is applied per query.

**Sign-in is connected.** `Program.cs` calls `UseAuthentication` and `UseAuthorization`, every business route carries
its `docs/adr/0013` policy, and `POST /auth/login` sets the JWT in an HttpOnly cookie. Only `/health`, `/auth/login`
and `/auth/logout` are anonymous. `POST /auth/logout` clears the cookie and `GET /auth/me` answers who it names, so
the shell can show who is signed in after a reload (ADR 0026). A demo session also ends when the 60-minute token
expires.

### 5.2 The tests

```bash
make test        # every suite — the one command the checker runs
make test-unit   # src/tests/SutoliTees.Tests — business rules, no database, no network
make test-api    # src/tests/SutoliTees.Api.Tests — every endpoint, good input and bad
make coverage    # both .NET suites, reports to ./coverage and ./coverage/web
```

`make test` (`Makefile:68-73`) runs the `test` service, then `web-test`, then brings the stack up and runs `e2e`.

**Two API fixtures, and the difference is the point.**

| Fixture | Used for | Skipped unless |
|---|---|---|
| `SqliteApiFactory` | The fast majority: CRUD, validation, the 422 and 404 contracts | always available |
| `SqlServerApiFactory` | **Story 019 and the per-minute job — the lock's only evidence** | `ConnectionStrings__Sutoli` is set |

**A green run with skips is not evidence.** `SqlServerApiFactory.IsAvailable` reads `ConnectionStrings__Sutoli`, and
the fixture is **skipped**, not failed, when it is unset. Story 019 and the per-minute job then report green while
never having executed. **Read the output for `Skipped` before you claim the lock works.**

**SQLite cannot prove the lock at all.** SQLite serialises writes at the file level, so a concurrency test on SQLite
passes even with no isolation level set. That is the whole reason the SQL Server fixture exists, and why
`make test-api` inside compose — which sets the connection string — is the real run. ADR 0010 requires the lock test
to **fail** when the isolation level is dropped.

**The OpenAPI drift test compares `docs/api/openapi.yaml` with the routes** — blocker 0.11 above.

### 5.3 The front end

```bash
cd src/web
npm install          # both package-lock.json files are committed
npm start            # ng serve --proxy-config proxy.conf.json
```

| Command | What |
|---|---|
| `npm start` | Dev server on 4200, proxying the API paths to 8080 |
| `npm run build` | Production build to `dist/sutoli-tees/browser` |
| `npm test` | Karma + Jasmine, headless Chromium, no watch |
| `npm run test:coverage` | The same, with coverage |
| `npm run lint` | ESLint — **the pre-commit hook runs this** |

**The nine proxied paths must stay in step in two files.** `src/web/proxy.conf.json` is for `ng serve`;
`src/web/nginx.conf` is for the container. Both list the same nine: `leads`, `leave-requests`, `attendance`,
`roster`, `roster-entries`, `targets`, `reports`, `health`, `swagger`. **If they drift, a screen works on a
developer's machine and 404s in Docker.**

**Screen routes live under `/app`** so they never collide with an API root path, and there is **no version prefix**
on any API path. Already decided in `src/web/src/app/app.routes.ts`.

**Single origin, so no CORS and no token in JavaScript.** nginx serves the SPA and proxies the API on the same
origin. The browser never sees a token — ADR 0011.

### 5.4 The browser tests

```bash
cd e2e
npm install                        # both package-lock.json files are committed
npx playwright install chromium    # once per machine
npm test                           # starts the stack itself, then runs both projects
```

**The config starts the app it tests.** `e2e/playwright.config.ts` runs `docker compose up -d --wait` from the
repository root (`cwd: '..'`) and waits on `http://localhost:4200`. That is deliberate: the UI tests must exercise
the **nginx single-origin deployment that ships**, not `ng serve`.

```bash
E2E_SKIP_WEBSERVER=1 npm test   # when the stack is already up — no restart per run
npm run test:ui                 # the Playwright UI, for iterating
npm run report                  # open the last HTML report
```

**Two projects:** `chromium` (desktop) and `phone` (Pixel 7). The phone project exists so a layout change that
breaks a phone is caught by a test, not by a customer — `instructions.md` §Code and Git item 6 requires every screen
readable on a phone.

**Retries are 0 locally, 1 on CI.** A test that fails twice in a row is a real failure; a flaky UI test must not be
retried into green.

**Inside compose** the `e2e` service sets `E2E_SKIP_WEBSERVER=1` and `E2E_BASE_URL=http://web` — it reaches the front
end over the compose network, not the host's published port, and it has no Docker to start a second stack.
`make test-e2e` needs `make up` first.

---

## 6. Lint, the pre-commit hook and SonarQube

```bash
make lint        # lint-api then lint-web — the gate the hook enforces
make hooks       # point git at .githooks (per machine, never committed)
make sonar-up    # start SonarQube on 9000, wait for it, then log in and create a token
make sonar       # run the scanner — needs SONAR_TOKEN exported
make sonar-down  # stop it
```

**The pre-commit hook runs five things, in order** — `.githooks/pre-commit`:

0. `node scripts/guard-scope.mjs` — **scope drift from the brief, the module rules and the rulings**
1. a staged-file secret scan (`.env`, `*.pem`, `*.key`, `*.p12`, `*.pfx`)
2. `dotnet format --verify-no-changes`
3. `dotnet build SutoliTees.slnx --warnaserror`
4. `npm --prefix src/web run lint`

**It has no `--no-verify` escape and must not be given one.** `instructions.md` §Code and Git item 4 forbids
switching a rule off to hide a warning. If the hook fails, fix the cause.

### The scope guard — step 0

```bash
make guard                              # self-test, then every tracked file
node scripts/guard-scope.mjs            # what is staged
node scripts/guard-scope.mjs --selftest # prove each rule still fires
```

It needs only node and git, so it runs on the host in about three seconds and needs no container. It refuses a staged
line that adds an eleventh table, an eleventh endpoint, a fifth role, a sixth lead stage, wall-clock `now`, connected
sign-in, a disabled linter rule, or a gap row closed without a ruling and a date — and it has **no skip flag**.

It is the only gate that protects the brief itself. Read `docs/guard-rails.md` before you disagree with a message: the
fix is to change the source in a commit of its own, never to add an exception.

**SonarQube is not part of `docker compose up`.** It is a 2 GB analysis server behind `profiles: [sonar]`, started
on demand. First start takes a minute or two. The token is created under **My Account → Security** and exported as
`SONAR_TOKEN`; **never commit the token.**

---

## 7. The OpenAPI document

```bash
make openapi     # regenerates docs/api/openapi.yaml from the running app
```

`Makefile:103-104` runs it with `--no-deps`, because the document is generated from the **routes**, with no database
and no seed — SQL Server is not started for a command that never touches it. `Program.cs:181-185` writes the document
from the built application and returns before migrating, so nothing is seeded and nothing is touched.

**Regenerate and commit it whenever a route changes.** `instructions.md` §Build item 1 requires the committed file
to match every endpoint the code has, and the drift test fails the build when they diverge.

---

## 8. Running a bolt — the specsmd part

Full detail in `docs/work-distribution.md` §6a. The short version:

```bash
npx specsmd@latest install                  # once per machine
npm install --no-save fs-extra js-yaml      # once per machine — the validators need both
node scripts/generate-specsmd-skills.mjs    # once per machine, and after every specsmd install
/specsmd-construction-agent --unit="004-lead-assignment" --bolt-id="004-lead-assignment"
```

**Five stages, a human gate after each, never auto-advance:** `model` → `design` → `adr` (optional) → `implement` →
`test`. Stages 1 and 2 **forbid reading or modifying any source code**.

**The last stage ends with a hard gate.** You may not report a bolt complete without running this and showing its
output:

```bash
node .specsmd/aidlc/scripts/bolt-complete.cjs 004-lead-assignment
```

It sets the bolt to `complete`, sets every story in the bolt to `status: complete` + `implemented: true`, and
cascades to the unit and the intent. **Never hand-edit a story's `status` or `implemented`** — the script is the only
writer.

Check your own work before pushing:

```bash
node .specsmd/aidlc/scripts/artifact-validator.cjs    # add --json or --fix
node .specsmd/aidlc/scripts/status-integrity.cjs      # add --fix
```

---

## 9. The full command list

`make help` prints it. Every target goes through Docker.

| Target | What |
|---|---|
| `help` | List every target |
| `install` | Build every image and activate the pre-commit hook |
| `build` | Build the product and test images |
| `up` | Start `api`, `web`, `db` and wait until the API answers |
| `down` | Stop the containers, keeping the database volume |
| `reset` | Stop the containers and **delete the database volume** |
| `migrate` | Apply migrations by hand (the app also applies them at start) |
| `seed` | Load seed data by hand (the app also seeds at start) |
| `test` | **Every suite — the one command the checker runs** |
| `test-unit` | The unit tests only |
| `test-api` | The API tests only, against real SQL Server |
| `test-web` | The front-end tests only, with coverage |
| `test-e2e` | The browser flows only, against an already-running stack |
| `coverage` | Both suites, one report per part |
| `lint` | Every linter — the gate the hook enforces |
| `guard` | **The scope guard — self-test, then every tracked file. Needs only node and git** |
| `openapi` | Regenerate the committed OpenAPI document |
| `hooks` | Point git at `.githooks` (per machine) |
| `sonar-up` / `sonar` / `sonar-down` | Start, analyse, stop SonarQube |
| `stack` / `stack-start` / `stack-stop` / `stack-restart` | The one entry point for the whole stack — §4.1 |
| `stack-status` / `stack-logs` / `stack-reset` / `stack-test` | The rest of `scripts/stack.mjs` |
| `clean` | Remove build output and containers |

---

## 10. When something fails confusingly

| Symptom | Cause | Fix |
|---|---|---|
| `Cannot find module 'fs-extra'` from a `.specsmd` script | specsmd vendors neither `fs-extra` nor `js-yaml` | `npm install --no-save fs-extra js-yaml` at the repo root |
| `guard-scope: … drift(s) from the brief and the rulings` | a staged line contradicts the brief, `instructions.md` or a human ruling | Read the `Why:` line — it names the file and line that state the rule. `docs/guard-rails.md` §5. Never add an exception |
| `the_committed_document_matches_the_generated_one` fails | Blocker 0.11 — the committed document is stale | `make openapi`, commit the file |
| Compose stops with `Sutoli_Db_Container_Secret` required | The one value you must set | Set it in `.env` — `.env.example:31` |
| `dotnet ef` — "could not execute because the specified command or file was not found" | The tool manifest is not restored | `dotnet tool restore`; the `sdk` Docker stage does this already |
| `dotnet restore` fails inside the `api` container | `api` is the SDK-less `runtime` stage | Use the `test` service — `make migrate`, `make seed`, `make test-api` already do |
| `dotnet test SutoliTees.slnx … dotnet test src/tests/…` — the suite runs twice | `compose run <svc> <args>` **appends** to `ENTRYPOINT` | The `Makefile` overrides it with `--entrypoint dotnet`; do the same if you write your own |
| The lock tests report green but were never run | `SqlServerApiFactory` is **skipped** when `ConnectionStrings__Sutoli` is unset | Run `make test-api` in compose, and read the output for `Skipped` |
| A screen works with `ng serve` and 404s in Docker | `proxy.conf.json` and `nginx.conf` have drifted | Keep the same nine paths in both |
| `bad interpreter` on the pre-commit hook | A CR in a `#!/usr/bin/env bash` line | `.gitattributes` pins `*.sh` and `.githooks/*` to LF — do not remove the rule |
| `status-integrity.cjs` reports a story inconsistent | A hand-edited `status`, or `status: done` instead of `complete` | Re-run `bolt-complete.cjs {bolt-id}`; write `complete` + `implemented: true`, never `done` |
| Mermaid renders as a syntax error | CRLF in a `.md` file | `.gitattributes` pins `*.md text eol=lf` — verified `eol: lf` on `aidlc-docs/uml.md` |

---

## 11. What has not been run

**No build, test, install, lint or coverage run has been performed in this repository.** Every command on this page
is written from reading the `Makefile`, the `Dockerfile`, `docker-compose.yml`, `Program.cs` and the test fixtures —
not from running them. The first person to run one will find the mistakes.

The two blockers in §3 are the two that are certain. There will be others.
