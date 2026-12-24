# Deployment plan — Sutoli Tees

**Required by:** `instructions.md` §Deploy item 1.

**How to read this file.** A statement is decided only when a source is named beside it. Where the paper asks for
a choice the repository has not made, the choice is written as **Proposed, needs a human ruling** and marked
`PENDING`, with the reason and the risk of each option. No gap-register row is closed here; `aidlc-docs/gap-register.md`
is untouched and **GR-080** and **GR-088** stay open. No number, threshold, status code, role, enum, time value or
route is invented: where a source does not state one, it is an open question.

**Nothing in this file has been run.** Every command is transcribed from the file named beside it. See §6.1.

---

## 1. The environments and the server

### Decided

- **One Linux host.** ADR 0022 (GR-006, GR-007): "The deployment is a single Linux host with nginx terminating TLS,
  serving the Angular static files, and proxying `/api` to Kestrel. There is no separate reverse-proxy host, no CDN,
  no load balancer."
- **The per-minute worker is not a service of its own.** ADR 0022 (GR-008, GR-009): an in-process `BackgroundService`
  on a one-minute `PeriodicTimer`, inside the API process.
- **Three environment names exist, and only as file names.** `aidlc-docs/srs.md` SRS-075 requires one API-client
  environment each for local, staging and production; `docs/api/bruno/environments/` holds `local.bru`,
  `staging.bru` and `production.bru`. The local file's `baseUrl` is `http://localhost:8080`. The staging and
  production `baseUrl` values are **empty on purpose**: no staging or production host is ruled anywhere in the
  repository. `docs/api/` is not tracked by git yet, so those three files are on disk and not in any revision.
- **The local stack is three containers.** `docker-compose.yml` default profile: `db`, `api`, `web`. The one-shot
  suites sit behind the `test` profile and SonarQube behind `sonar`.

### Not decided — Proposed, needs a human ruling

- **Which environments exist as hosts, and their names.** `PENDING`. Reason: the repository names three environments
  only through the API-client environment file names, and ADR 0024 leaves the server open. Options and risks:
  - *Local plus one deployed host.* Risk: nothing exercises the deployment before real users meet it.
  - *Local, staging and production as three hosts.* Risk: three hosts to provision and keep in step for a system
    whose whole deployment is one machine, and no source says who provisions them.
- **The host name, the provider and the machine size.** `PENDING`. Reason: no source names a host name, a provider,
  a CPU count, a disk size or an operating-system version. Options and risks:
  - *A managed virtual machine.* Risk: the operator depends on a provider's console for recovery.
  - *An on-premise machine.* Risk: power, network and disk are the team's own problem and nothing in the repository
    covers them.
- **The TLS certificate: where it comes from and how it is renewed.** `PENDING`. Reason: ADR 0022 rules that nginx
  terminates TLS, and `src/web/nginx.conf` listens on port 80 with `server_name _` and contains no TLS block and no
  443 listener, so the deployed nginx configuration has to be written. Options and risks:
  - *A certificate issued by a public authority, renewed automatically.* Risk: renewal automation that silently
    stops leaves the site unreachable.
  - *A certificate the team buys and renews by hand.* Risk: an expired certificate takes the whole site down, and
    the cookie's `Secure` flag depends on TLS being present (see §3).
- **Whether `docker compose` is the whole process manager on the host.** `PENDING`. Reason: `docker-compose.yml`
  sets `restart: unless-stopped` on `api` only; `web` and `db` carry no restart policy, so after a host restart only
  the API comes back by itself. Options and risks:
  - *Add restart policies to `web` and `db`.* Risk: a change to a committed file that no human has ruled.
  - *Leave it and start the stack from a host service after a reboot.* Risk: a manual step that is forgotten, and
    the front end stays down while the API answers.

---

## 2. The Docker images and where they are stored

### What exists

| Image | Where it comes from | Used by |
|---|---|---|
| `mcr.microsoft.com/dotnet/sdk:10.0` | `Dockerfile` stage `sdk` | build, test, `make openapi`, `make migrate` |
| `mcr.microsoft.com/dotnet/aspnet:10.0` | `Dockerfile` stage `runtime` | `api` |
| `node:22-alpine` | `Dockerfile` stage `web-build` | the Angular production build |
| `nginx:1.27-alpine` | `Dockerfile` stage `web` | `web` |
| `node:22-bookworm-slim` plus Debian `chromium` | `Dockerfile` stage `web-test` | `web-test` |
| `mcr.microsoft.com/playwright:v1.49.0-noble` | `Dockerfile` stage `e2e` | `e2e` |
| `mcr.microsoft.com/mssql/server:2022-latest` | `docker-compose.yml` | `db` |
| `sonarqube:community` | `docker-compose.yml` | `sonarqube` (profile `sonar`) |

- **The product images are built, not pulled.** `api` and `web` are built from `Dockerfile` targets `runtime` and
  `web`. `scripts/stack.mjs` reads the image names from `docker compose config --images` and builds only the ones
  that are missing.
- **The API image runs as a non-root user.** `Dockerfile` stage `runtime` sets `USER app`.
- **No image is pushed anywhere.** Nothing in the repository names a registry, a repository name or a tag policy.

### Not decided — Proposed, needs a human ruling

- **The registry the built images are stored in.** `PENDING`. Reason: `aidlc-docs/inception/application-design/architecture.md`
  records "Base images and registry. Not chosen." Options and risks:
  - *A registry attached to the source host, with the host pulling a tag at release time.* Risk: a registry
    credential on the host, and a release that fails when the registry is unreachable.
  - *Build on the host from the source revision and keep no registry.* Risk: a release needs the source and a full
    build on the machine that serves users, and a rollback needs the previous revision to rebuild.
- **The image tag and how long an image is kept.** `PENDING`. Reason: no source names a tag scheme or a retention
  period. Options and risks:
  - *Tag by commit revision and keep the last several.* Risk: the disk fills with images nobody prunes.
  - *Tag by a release number the team assigns.* Risk: a number that means nothing to the rollback step in §6.
- **Whether the test images ship to the host at all.** `PENDING`. Reason: `test`, `web-test` and `e2e` are behind
  the `test` profile and are one-shot containers; whether the deployed host builds them is unruled. Options and risks:
  - *Build only `api` and `web` on the host.* Risk: no suite can be run on the deployed machine.
  - *Build every stage on the host.* Risk: a large build on the machine that serves users.

---

## 3. Settings and secrets

### What exists

Every setting the stack reads is named in `.env.example`, and `docker-compose.yml` gives each one a development
default.

| Setting | Default in compose | Note |
|---|---|---|
| `Sutoli_Api_Port` | `8080` | host port for the API |
| `Sutoli_Web_Port` | `4200` | host port for the front end |
| `Sutoli_Db_Host_Port` | `1433` | host port for SQL Server; the API reaches `db` on the compose network |
| `Sutoli_Db_Container_Secret` | none — **required** | compose refuses to start without it; it is the `sa` password |
| `ConnectionStrings__Sutoli` | built by compose from the secret | `User Id=sa`, `TrustServerCertificate=True`, `Encrypt=False` |
| `Jwt__Key` | `dev-only-signing-key-change-me-32ch+` | development default; must be replaced |
| `Jwt__AccessTokenMinutes` | `60` | token lifetime |
| `App__TimeZoneId` | `Asia/Dhaka` | fixed by `instructions.md`; do not change |
| `Seed__Enabled` | `true` | seeds at start |
| `Swagger__Enabled` | `true` in compose | serves Swagger UI from the running app |
| `Sonar_Port`, `SONAR_TOKEN` | `9000`, empty | analysis only; not part of `docker compose up` |

- **The signing key is validated at start.** `Auth/JwtOptions.cs`: `Jwt:Key` must be at least 32 characters and
  `Jwt:AccessTokenMinutes` must be between 1 and 1440; the defaults for issuer and audience are `sutoli-tees`.
- **A missing key is replaced by a throwaway one.** `Program.cs` generates a fresh key from two GUIDs when none is
  configured, so every restart invalidates every token. That is a development default, not a deployment setting.
- **The credential is a cookie.** `Auth/AuthCookie.cs`: name `sutoli_tees_auth`, `HttpOnly`, `SameSite=Strict`,
  `Path` `/`, and `Secure` when the environment is neither Development nor Testing
  (`Endpoints/AuthEndpoints.cs`). A plain-HTTP deployment therefore sends the cookie without `Secure`.
- **Secrets are kept out of the repository.** `.gitignore` excludes `.env`, `.env.*` (keeping `.env.example`),
  `*.pem`, `*.key`, `*.p12` and `*.pfx`; `.dockerignore` excludes `.env` and `.env.*` from every image; the
  pre-commit hook refuses a staged `.env` file and scans staged content for secrets.
- **CI reads three secrets.** `.github/workflows/ci.yml` uses `secrets.CI_DB_PASSWORD`, `secrets.SONAR_TOKEN` and
  `secrets.SONAR_HOST_URL`.

### Not decided — Proposed, needs a human ruling

- **Where the deployed host's secrets live.** `PENDING`. Reason: no source names a secret store, and the repository
  only describes a `.env` file for local development. Options and risks:
  - *A `.env` file on the host, readable only by the deploy user.* Risk: the file is the whole secret surface, and a
    host backup copies it.
  - *A secret manager the host reads at start.* Risk: a new dependency the stack does not have today, and a start-up
    that fails when the manager is unreachable.
- **Who holds each secret, and how it is rotated.** `PENDING`. Reason: no source names an owner or a rotation
  period for the database password or the signing key. Options and risks:
  - *Rotate the signing key on a schedule.* Risk: every issued token stops working at the moment of rotation, and
    there is no sign-out route to clear one (§6.1).
  - *Rotate only after a suspected leak.* Risk: a leaked key stays valid until someone notices.
- **Whether the deployed database keeps the `sa` login and the unencrypted connection.** `PENDING`. Reason: the
  compose connection string uses `User Id=sa`, `TrustServerCertificate=True` and `Encrypt=False`, and nothing rules
  what a deployed host uses. Options and risks:
  - *Keep the compose shape.* Risk: the API connects as the server administrator over an unencrypted channel.
  - *A dedicated login with a server certificate.* Risk: a new login and certificate to provision, and a start-up
    that fails until they exist.
- **Whether `Swagger__Enabled` and `Seed__Enabled` stay on for a deployed host.** `PENDING`. Reason: compose sets
  both to `true`; `Program.cs` serves Swagger in Development or when `Swagger:Enabled` is true, and seeds when
  `Seed:Enabled` is true or the environment is Development. Options and risks:
  - *Leave both on.* Risk: the API documentation and the invented demo accounts are reachable by anyone who finds
    the address.
  - *Turn both off.* Risk: the flows in §4 cannot be replayed on that host, and the API docs required by §Build
    item 2 are not served there.

---

## 4. The first data to load at go-live

### What exists

The only data loader in the repository is the demo seed, and it is ruled. ADR 0022 (GR-024, GR-025, GR-026, GR-078)
and ADR 0025 fix its shape: fictional, demo-shaped, every address on `example.com`.

- **When it runs.** `Program.cs` migrates at start, then seeds when `Seed:Enabled` is true; the default is "on in
  Development only". Compose passes `Seed__Enabled` with the default `true`. The order is `EnsureCreatedAsync`,
  shifts, employees, today, leads, targets (`Data/Seed/Seeder.cs`).
- **It is idempotent.** Every step checks before inserting, so a repeated run adds nothing.
- **One shared demo password.** `Seeder.DemoPassword` is `Sutoli-Tees1!`; it meets the committed password policy.
- **Shifts.** Two, with fixed ids: first `11111111-1111-4111-8111-111111111111` at 10:00-16:00 Dhaka, second
  `22222222-2222-4222-8222-222222222222` at 16:00-22:00 Dhaka (`Data/Seed/SeedRoster.cs`).
- **Employees.** One `owner`, one `sales manager`, five `salesperson` (two of them senior) and six `operator`
  (`Data/Seed/SeedEmployees.cs`).
- **Today.** Operators rostered on every working day of the current Dhaka week, three per shift; one senior
  salesperson on approved leave covering today; check-ins written only when a shift is running at seed time
  (`Data/Seed/SeedToday.cs`). Working days are Sunday to Thursday (ADR 0001).
- **Leads and targets.** Six leads covering all five stages, with a second `new` lead for the seniority gate; one
  target row per salesperson for the current Dhaka month (`Data/Seed/SeedLeads.cs`, `Data/Seed/SeedTargets.cs`). The
  full listing is `docs/seed-data.md`.
- **`make seed` does not load and exit.** The target runs `dotnet run --project src/api/SutoliTees -- seed`, but
  `Program.cs` reads only the `openapi` argument, so the command starts the API, which migrates and seeds at start
  (`docs/seed-data.md` §1).
- **There is no import path.** The API exposes the ten endpoints the brief names plus `/health` and `POST /auth/login`
  (`scripts/guard-scope.mjs` rule 2). No route loads a file of employees, shifts, roster entries or leads.

### Not decided — Proposed, needs a human ruling

- **Whether the demo seed is loaded on a deployed environment at all.** `PENDING`. Reason: the seed is fictional by
  ruling, and `docker-compose.yml` turns it on by default (`Seed__Enabled: "${Seed__Enabled:-true}"`), which is a
  local-stack setting nobody has ruled for a deployed host. Options and risks:
  - *Seed the deployed host.* Risk: thirteen invented accounts with one shared password sign in to a live system.
  - *Do not seed it.* Risk: the first real employee cannot sign in, because no route creates an employee or a user.
- **How the first real employees, shifts and roster entries get in.** `PENDING`. Reason: no source names an import
  file, an admin screen or a route for it, and adding a route is a change to the brief. Options and risks:
  - *Load the rows directly into the database with a script.* Risk: a script that bypasses the domain rules and
    writes a row the application would have refused.
  - *Ask for a ruling that adds an endpoint or an admin screen.* Risk: the brief is read-only, so this needs a human
    decision before any code is written.
- **Who supplies the real data, and who checks it.** `PENDING`. Reason: no source names a data owner or an
  acceptance step. Options and risks:
  - *The owner supplies a spreadsheet and a developer loads it.* Risk: nothing verifies the rows against the rules.
  - *The owner enters the rows through the screens.* Risk: the roster form can only suggest people already rostered
    that week, because no employee-list endpoint exists (`docs/run-full-flow.md` §9).

---

## 5. The CI pipeline that runs the linter and the tests

### What exists

`.github/workflows/ci.yml` is the pipeline. It does not call `make test`: the `api` and `web` jobs run the same
`dotnet` and `npm` commands the `Makefile` targets run, but directly on the runner, and only the `e2e` job uses
Docker Compose. The file's own header comment says the gate is "run in containers so the result does not depend on
what is installed on the runner", which is true of the `e2e` job and not of `api` or `web`. Its triggers are **push
to `main`** and **pull request to `main`**, and a push supersedes an in-flight run for the same ref.

| Job | Needs | What it runs |
|---|---|---|
| `scope` | — | Node 22; `node scripts/guard-scope.mjs --selftest`, then `node scripts/guard-scope.mjs --all` over every tracked file |
| `api` | `scope` | A SQL Server 2022 service container; `dotnet restore SutoliTees.slnx`; `dotnet format SutoliTees.slnx --verify-no-changes`; `dotnet build SutoliTees.slnx --warnaserror --no-restore`; `dotnet test SutoliTees.slnx --collect:"XPlat Code Coverage" --settings:coverlet.runsettings --results-directory:coverage`; uploads the `api-coverage` artifact and fails when no file is found |
| `web` | `scope` | `npm --prefix src/web ci`; `npm --prefix src/web run lint`; `npm --prefix src/web run test:coverage`; `npm --prefix src/web run build`; uploads the `web-coverage` artifact |
| `e2e` | `api`, `web` | `npm --prefix e2e ci`; `npx --prefix e2e playwright install --with-deps chromium`; `docker compose up -d --wait`; `npm --prefix e2e test`; then `docker compose --profile test --profile sonar down -v` with `if: always()` |
| `sonar` | `api`, `web` | Push to `main` only, `continue-on-error: true`; downloads the coverage artifacts and runs `SonarSource/sonarqube-scan-action@v4` |

- **The linter is two checks on the API.** `dotnet format --verify-no-changes` and a build with warnings as errors;
  `SutoliTees.csproj` also sets `TreatWarningsAsErrors`. The front end is linted by `npm run lint`.
- **The scope guard has no skip flag.** `scripts/guard-scope.mjs` refuses an eleventh table, an eleventh endpoint, a
  fifth role, a sixth lead stage, wall-clock now, a disabled linter rule and a gap row closed without a ruling.
- **The same gate runs locally.** `.githooks/pre-commit` runs the scope guard, a secret scan, the .NET format check,
  a build with warnings as errors and the front-end linter; `make hooks` points git at it, per machine.
- **The coverage figures are not gates.** ADR 0022 (GR-076, GR-077): the coverage percentages, the complexity
  figure and the duplication figure are illustrative; no CI step fails on them. `sonar-project.properties` waits
  for the quality gate, and the `sonar` job cannot fail the run.
- **The browser suite is partial.** `e2e/tests` holds `smoke`, `sign-in`, `lead-list`, `lead-detail` and
  `lead-editor`; the roster, attendance, target and Bangla flows have no spec (`docs/run-full-flow.md` §8).
- **A known mismatch sits in the `e2e` image.** `Dockerfile` builds that stage on
  `mcr.microsoft.com/playwright:v1.49.0-noble` and its comment says the image is pinned to the package version,
  while `e2e/package.json` and `e2e/package-lock.json` pin `@playwright/test` 1.66.1 (ADR 0022, GR-075). The image
  and the package are not the same version.

### Not decided — Proposed, needs a human ruling

- **Whether the pipeline should run on every push, not only on `main`.** `PENDING`. Reason: §Deploy item 1 asks for
  a pipeline that runs "on every push"; the committed workflow runs on a push to `main` and on a pull request to
  `main`, so a push to any other branch starts nothing. Options and risks:
  - *Leave the triggers as they are.* Risk: a branch is only checked when it is proposed for `main`, which is the
    intent of the concurrency group but not the letter of the paper.
  - *Add every branch to the push trigger.* Risk: every branch consumes runner minutes, and superseded runs are
    cancelled anyway.
- **Whether the `sonar` job may fail a run.** `PENDING`. Reason: it is `continue-on-error: true` because it needs a
  token. Options and risks:
  - *Keep it advisory.* Risk: a quality-gate failure is reported and ignored.
  - *Make it blocking.* Risk: a fork or a first push without `SONAR_TOKEN` fails the whole pipeline.

---

## 6. Release and rollback steps

### What the tooling supports today

| Step | Command | Source |
|---|---|---|
| Build anything missing and start | `node scripts/stack.mjs start` (or `make up`) | `scripts/stack.mjs`, `Makefile` |
| Wait for readiness | `docker compose up -d --wait` inside `start`; the API health check greps the body for `"status":"ok"` | `docker-compose.yml` |
| Check the running stack | `node scripts/stack.mjs status` (or `make stack-status`) | `scripts/stack.mjs` |
| Follow the logs | `node scripts/stack.mjs logs api` (or `make stack-logs SERVICE=api`) | `scripts/stack.mjs` |
| Stop, keeping the database volume | `node scripts/stack.mjs stop` (or `make down`) | `scripts/stack.mjs` |
| Stop and delete the database volume | `node scripts/stack.mjs reset` (or `make reset`) | `scripts/stack.mjs`, `Makefile` |

- **The schema moves at start.** `Program.cs` calls `MigrateAsync` unless the environment is Testing, so a release
  applies the migrations before the API answers.
- **Every migration can go back.** Each of the twelve migrations under `src/api/SutoliTees/Data/Migrations/` carries
  a `Down` method.
- **`reset` is not a rollback.** `node scripts/stack.mjs reset` runs `docker compose down -v`, which deletes the
  `db-data` volume and every row in it. It asks first, and `--yes` skips the question.

### Release, as the tooling allows

1. Check out the revision to release on the host.
2. Run `node scripts/stack.mjs start`. It builds a missing `api` or `web` image, then starts `db`, `api` and `web`
   and waits for the health check.
3. Run `node scripts/stack.mjs status`. It prints the containers and probes `/health` for `"status":"ok"`.
4. Watch `node scripts/stack.mjs logs api` while the migrations and the seed run.

### Rollback, as the tooling allows

- **The application.** Stop the stack and start the previous revision. Without a registry (§2), the previous image is
  rebuilt from the previous source revision, so the host needs that revision and a full build.
- **The database.** Undecided; see the pending item below.

### 6.1 Release readiness

**No build, no test suite, no lint, no coverage run and no browser run has been executed in this repository, so no
release has been proven.** `docs/run-full-flow.md` §10, `docs/getting-started.md` §11, `docs/developer-guide.md` and
`memory-bank/operations/deployment-config.md` all say so. No coverage directory and no test-results directory exists
on disk.

Two blockers a first deployment will hit, both already documented:

1. **`docs/api/openapi.yaml` is not committed.** `OpenApiDocumentTests.the_committed_document_matches_the_generated_one`
   throws `FileNotFoundException` when the file is absent, so the API suite fails until it exists
   (`docs/run-full-flow.md` §9 item 1; `docs/developer-guide.md` §5). Regenerate and commit it with `make openapi`,
   which runs `docker compose --profile test run --rm --no-deps --entrypoint dotnet test run --project
   src/api/SutoliTees -- openapi`.
2. **The token lives 60 minutes and there is no sign-out.** `Jwt:AccessTokenMinutes` is 60 and ADR 0023 does not add
   `POST /auth/logout`: the cookie is cleared client-side by expiry and the server treats an absent cookie as no
   credential (`docs/run-full-flow.md` §9 item 3; ADR 0023; GR-010 stays open in part).

Also missing on disk: `README.md` at the root (§Hand in item 1), `e2e/node_modules`, and every file
`aidlc-docs/construction/qa/` is meant to hold (§Test items 9 and 10) — that directory is empty.

### Not decided — Proposed, needs a human ruling

- **The database rollback procedure.** `PENDING`. Reason: every migration has a `Down` method, but ADR 0020 (GR-062)
  rules that no history row is ever deleted or trimmed, so a down migration that drops a column can destroy data the
  ruling says to keep. Options and risks:
  - *Restore the last backup.* Risk: every write since that backup is lost.
  - *Fix forward with a new migration.* Risk: the broken release stays live until the fix is built.
  - *Run the down migration on a copy first, then on the live database.* Risk: the copy and the live database drift
    between the rehearsal and the rollback.
- **The go-live date and the release window.** `PENDING`. Reason: **GR-080** — the submission deadline and the results
  date — is open, and ADR 0024 records that it blocks the schedule. The row stays open.
- **Who approves a release.** `PENDING`. Reason: no source names an approver. Options and risks:
  - *The owner approves.* Risk: one person is the whole gate.
  - *Any developer releases.* Risk: a release with no check at all.

---

## 7. Backup and restore

### Decided

- **The backup window is the whole database, not a rolling subset.** ADR 0020 (GR-062): "Every change is kept for the
  life of the database. No history row is ever deleted or trimmed. The deployment plan's backup window is the whole
  database, not a rolling subset." A retention window was rejected as "a number the brief does not supply".
- **What the data is.** The tables the brief names, plus ASP.NET Core Identity's own tables. ADR 0015 amends the
  brief's ten to eleven by adding `customer_notes`, and no migration creates that table yet
  (`docs/system-design.md`, open item 1). The database lives in the named volume `db-data` at `/var/opt/mssql`
  (`docker-compose.yml`).

### What exists

- **No backup tooling.** `scripts/` holds `generate-specsmd-skills.mjs`, `guard-scope.mjs` and `stack.mjs`; the
  `Makefile`, `docker-compose.yml` and `.github/workflows/ci.yml` contain no backup step. Nothing in the repository
  backs the database up.
- **Stop and start keep the data.** `node scripts/stack.mjs stop` keeps the volume; `reset` deletes it.

### Not decided — Proposed, needs a human ruling

- **The backup schedule.** `PENDING`. Reason: no source names a schedule. Options and risks:
  - *A fixed schedule tied to the working day.* Risk: a backup taken during a shift may capture a half-written
    assignment.
  - *A schedule tied to shift end.* Risk: a host that is down at that moment takes no backup at all.
- **Where backups are written and how they are protected.** `PENDING`. Reason: no source names a destination, an
  encryption method or a credential holder. Options and risks:
  - *A second disk on the same host.* Risk: a host failure takes the backup with it.
  - *An off-host store.* Risk: a credential for that store now exists and has to be protected too.
- **How many backup copies are kept.** `PENDING`. Reason: ADR 0020 fixes that history rows are kept forever; it says
  nothing about how many copies of the database are kept. Options and risks:
  - *Keep every copy.* Risk: storage grows without bound.
  - *Keep a fixed number of copies.* Risk: a number nobody ruled, and a corruption discovered late may be older than
    the oldest copy.
- **The restore rehearsal: how often, on what, and by whom.** `PENDING`. Reason: no source names a rehearsal, and an
  untested backup is not a backup. Options and risks:
  - *Rehearse on a second machine.* Risk: a second machine to keep in step with the first.
  - *Rehearse on the same host with the stack stopped.* Risk: a mistake during the rehearsal takes the live database
    with it.
- **The SQL Server edition on the deployed host.** `PENDING`. Reason: `docker-compose.yml` pins
  `MSSQL_PID: "Developer"`, and no source rules what a deployed host runs. Options and risks:
  - *Keep the Developer edition.* Risk: an edition whose licence terms the team has not checked for this use.
  - *Change the edition.* Risk: a new image and a new licence to arrange before go-live.

---

## 8. Monitoring and logs

### What exists

- **One health endpoint.** `GET /health` is anonymous and answers `{"status":"ok"}` (`Endpoints/HealthEndpoints.cs`).
  The only other route that needs no credential is `POST /auth/login` (`Endpoints/AuthEndpoints.cs`); every other
  mapped route carries a `.RequireAuthorization(...)` policy.
- **Container health checks.** `api` opens a socket with bash's `/dev/tcp` and greps the response for
  `"status":"ok"`, every 5 seconds, 30 retries, after a 20-second start period. `db` opens a socket on 1433 with the
  same timings. `web` has no health check.
- **A probe from the host.** `node scripts/stack.mjs status` lists the containers, fetches `/health` and fails when
  the body does not carry `"status":"ok"`.
- **Logs come from the container runtime.** `node scripts/stack.mjs logs` runs `docker compose logs --follow --tail 100`.
- **Log levels are set.** `appsettings.json`: default `Information`, `Microsoft.AspNetCore` `Warning`,
  `Microsoft.EntityFrameworkCore.Database.Command` `Warning`.
- **Logs hold no personal data.** `Common/ApiExceptionHandler.cs` writes the exception type, the method, the path and
  the trace identifier, and never the request body. `Jobs/LeadDeadlineJob.cs` writes the exception type only.
- **There is no metrics or logging package.** `SutoliTees.csproj` references Identity, JwtBearer, EF Core SqlServer,
  Design and Tools, Swashbuckle and two cryptography packages, and nothing else.
- **Notices are written and never read.** ADR 0020 (GR-053) rules one `notifications` row per recipient, pulled by
  the client on load; no route reads the table, so there is no notice surface (`docs/system-design.md`, open item 2).

### Not decided — Proposed, needs a human ruling

- **The monitoring stack and what it watches.** `PENDING`. Reason: no source names a monitoring product, a dashboard
  or an alert. Options and risks:
  - *Poll `/health` from outside the host.* Risk: it proves the process answers, not that the assignment rules work.
  - *Watch the container logs and the job's failures.* Risk: the per-minute job logs the exception type only, so a
    failure is visible but its cause is not.
- **Alert thresholds and who is alerted.** `PENDING`. Reason: no source supplies a threshold, and AGENTS.md forbids
  inventing one. Options and risks:
  - *Alert on the health check failing.* Risk: a false alarm on every restart.
  - *Alert on a failed job tick.* Risk: an alert nobody is on call to receive.
- **Log retention and where logs are shipped.** `PENDING`. Reason: no source names a retention period or a log
  store. Options and risks:
  - *Keep the container logs only.* Risk: a container recreate loses the history.
  - *Ship logs to a store outside the host.* Risk: another service to run and to pay for.
- **An availability target.** `PENDING`. Reason: **GR-088** — the OKR target bands — is open, and every band in
  `aidlc-docs/prd.md` §8 is unset. The row stays open.

---

## 9. Training the users

### What exists

- **The audience is the four roles.** `owner`, `sales manager`, `salesperson`, `operator` — the brief's own list.
- **What each role may open is ruled.** ADR 0013 is the role-to-action matrix; `docs/run-full-flow.md` §5 and §6
  turn it into the screens each role sees and the flows to walk.
- **The material exists as documentation, not as training.** `aidlc-docs/personas.md` holds the personas,
  `docs/run-full-flow.md` holds the flows, and the seed accounts are listed in
  `src/api/SutoliTees/Data/Seed/SeedEmployees.cs` and `docs/seed-data.md`.
- **Four flows have no browser spec.** Roster, attendance, target and Bangla are manual until they are written
  (`docs/run-full-flow.md` §8).
- **A session ends by expiry.** There is no sign-out route and no sign-out control, so a user cannot end a session
  on a shared machine; they wait for the 60-minute token to expire.

### Not decided — Proposed, needs a human ruling

- **The training date, the format and who runs it.** `PENDING`. Reason: no source names a date, a venue, a format or
  a trainer, and GR-080 leaves the schedule open. Options and risks:
  - *One session with the seeded accounts on a local stack.* Risk: a session that teaches the demo, not the
    deployed system.
  - *Sessions per role on the deployed host.* Risk: real data is exposed during training.
- **The training material.** `PENDING`. Reason: `instructions.md` §Code and Git item 8 forbids documents beyond the
  ones the paper lists, so a training pack is a ruling, not a file this plan may create. Options and risks:
  - *Use `docs/run-full-flow.md` as the script.* Risk: it is written for a developer, not for a salesperson.
  - *Ask for a ruling that adds a user guide.* Risk: another document to keep in step with the screens.

---

## 10. Support after go-live

### What exists

- **The defects a user will report are already listed.** `docs/run-full-flow.md` §9 names them: the roster week
  picker sends a non-Monday and the server answers 422; no sign-out; no attendance read endpoint, so a reload shows
  both buttons again; no employee-list endpoint; no notice surface; no edit-lead endpoint.
- **Where a bug is meant to be recorded.** `instructions.md` §Test item 9 asks for each bug with its severity, its
  steps to reproduce and its status in `aidlc-docs/construction/qa/`. That directory is empty.
- **The role that owns the data is ruled.** The `owner` reads every record; a `sales manager` reads their own team;
  everyone else reads their own (ADR 0012).

### Not decided — Proposed, needs a human ruling

- **The support channel, the hours and the escalation path.** `PENDING`. Reason: no source names a channel, a
  coverage window or an escalation. Options and risks:
  - *A single inbox read in working hours.* Risk: a problem outside Sunday to Thursday, 10:00 to 22:00 Dhaka, waits.
  - *An on-call rota.* Risk: a rota for a system with one host and one team.
- **Severity levels and response targets.** `PENDING`. Reason: no source supplies a severity scale or a response
  time, and inventing one is forbidden. Options and risks:
  - *Adopt the severity scale the bug list in §Test item 9 implies.* Risk: the paper asks for a severity but names
    no levels.
  - *Work without a scale.* Risk: every report looks equally urgent.
- **How a support request reaches a fix.** `PENDING`. Reason: the bug list the paper asks for does not exist yet.
  Options and risks:
  - *Record each report in `aidlc-docs/construction/qa/`.* Risk: a public repository carrying live defect detail.
  - *Track reports outside the repository and copy the outcome in.* Risk: two lists that disagree.
- **What "the release is accepted" means.** `PENDING`. Reason: **GR-088** — the OKR target bands — is open, so no
  acceptance threshold exists to judge a release against. The row stays open, and no agent may close it.
