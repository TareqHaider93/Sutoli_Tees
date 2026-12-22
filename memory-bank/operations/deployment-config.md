# Deployment Configuration

## What exists

A repository scaffold. **Nothing has been built, installed, run or committed.** Every command
below is one a developer will run; none has been run by an agent, and the command policy in
`PUKU.md` means each needs the human to trigger it.

## The shape

Three containers behind one `docker compose up`, plus three one-shot suites and SonarQube
behind profiles.

| Service | Image / build | Profile | Role |
|---|---|---|---|
| `db` | `mcr.microsoft.com/mssql/server:2022-latest` | default | SQL Server 2022, health-checked |
| `api` | `Dockerfile` → `runtime` stage | default | .NET 10 minimal API, migrations at start, the per-minute job in-process |
| `web` | `Dockerfile` → `web` stage | default | nginx serving the Angular build and proxying the API's root paths |
| `test` | `Dockerfile` → `test` stage | `test` | xUnit, both test projects, coverage written to `./coverage` |
| `web-test` | `Dockerfile` → `web-test` stage | `test` | Karma + Jasmine, headless Chromium |
| `e2e` | `mcr.microsoft.com/playwright:v1.49.0-noble` | `test` | Playwright, two projects — `chromium` and `phone` |
| `sonarqube` | `sonarqube:community` | `sonar` | Analysis server, started on demand |

**Why profiles.** `instructions.md` §Build item 5 requires one command to start the product.
`docker compose up -d --wait` treats an exited container as a failure, and `test`, `web-test`
and `e2e` are one-shot — they run and exit. Putting them behind `profiles: [test]` keeps them
out of the default `up`, so that command starts the back end, the front end and the database and
nothing else. `sonarqube` is behind `profiles: [sonar]` for the same reason plus its size:
`make sonar` starts it on demand, waits for its health check, runs the scanner and leaves it up.

## The Dockerfile stages

```
sdk  →  build  →  runtime          (the API)
     →  test                        (xUnit, both projects)
     →  web-build  →  web           (Angular build, nginx)
     →  web-test                    (Karma, headless Chromium)
     →  e2e                         (Playwright)
```

`dotnet tool restore` runs in the `sdk` stage, so `dotnet-ef` 10.0.16 from
`.config/dotnet-tools.json` is available and `make migrate` works from a fresh clone.

**The committed OpenAPI document is deliberately NOT copied into the `test` stage.** `make
openapi` is what generates `docs/api/openapi.yaml`, so a `COPY` of a file that does not exist yet
would fail the build. The compose `test` service bind-mounts `./docs:/src/docs` instead, which
also lets a `--rm` container write the generated document back to the host.

## Single origin

nginx serves the SPA and proxies the API's own paths to `http://api:8080`:

```
/leads  /leave-requests  /attendance  /roster  /roster-entries
/targets  /reports  /health  /swagger
```

**No CORS, and no token handling in JavaScript.** Every screen route lives under `/app` so a
screen can never collide with an API path. Keep the nginx list and `src/web/proxy.conf.json` in
step — the same nine prefixes appear in both.

## The Makefile

```
help install build up down reset migrate seed
test test-unit test-api test-web test-e2e coverage
lint lint-api lint-web openapi hooks sonar sonar-up sonar-down clean
```

- `make install` builds every image and calls `make hooks`. It writes `core.hooksPath` into git
  config — **a command a human runs, not an agent.**
- `make test` runs `test`, `web-test`, then brings the stack up and runs `e2e`.
- `make lint` runs `dotnet format --verify-no-changes`, `dotnet build --warnaserror`, and
  `npm --prefix src/web run lint`.
- `make sonar` starts the SonarQube container, waits for health, runs the scanner, leaves it up.

`compose run <svc> <args>` **appends** to the image's `ENTRYPOINT`, so any target that passes its
own `dotnet` command uses `compose --profile test run --rm --entrypoint dotnet test ...`.
Without `--entrypoint` the target's arguments would be appended to the image's full
`dotnet test SutoliTees.slnx --collect:...` line and produce a command that runs two suites.

## The pre-commit gate

`.githooks/pre-commit`, activated by `make hooks`, runs in order:

1. a staged-file secret scan — `.env`, `*.pem`, `*.key`, `*.p12`, `*.pfx`
2. `dotnet format --verify-no-changes`
3. `dotnet build SutoliTees.slnx --warnaserror`
4. `npm --prefix src/web run lint`

It fails loudly and never self-disables. **There is no `--no-verify` escape hatch** —
`instructions.md` §Code and Git item 4 forbids switching a rule off to hide a warning.

`.github/workflows/ci.yml` runs the same lint and test gate on every push, plus SonarQube
analysis on `main`.

## Coverage

| Part | Target | Report |
|---|---|---|
| API | 80% | `coverage/**/*.opencover.xml` and `coverage/**/*.cobertura.xml` |
| Web | 65% | `src/web/coverage/lcov.info`, `coverage/web/lcov.info` |

**These are targets, not measurements** (`aidlc-docs/qa-checkpoints.md` §6). Nothing has been run.

`coverlet.runsettings` emits **both** `cobertura` and `opencover` — SonarQube's C# analyser
ingests OpenCover only, so a Cobertura-only run leaves the dashboard with no coverage at all. It
excludes `**/Data/Migrations/**` and the design-time factory, which are machine-written from the
model and are proven by running them against a real database.

## The environment

`.env.example` carries every setting, with development defaults in compose so a fresh clone needs
no `.env`. It includes the JWT keys, which are **committed as placeholders** — a real `.env` is
never committed, and the pre-commit hook scans for one.

**Sign-in is set up but not connected** ([ADR 0011](../../../docs/adr/0011-auth-deferred.md)):
the packages, `Auth/`, `JwtOptions`, `JwtTokenService`, `Roles`, `TokenClaims` and the
`.env.example` keys are committed; `UseAuthentication`, `UseAuthorization`, `[Authorize]` and the
sign-in endpoint are not. **Every route is open and answers without a token.**

## What does not exist yet

| Missing | Why it matters |
|---|---|
| `docs/api/openapi.yaml` | `make openapi` generates it. A drift test compares the committed document with the code |
| `src/web/package-lock.json`, `e2e/package-lock.json` | §Code and Git item 7 requires a lock file with every dependency. Needs `npm install`, which is a human-triggered command |
| `aidlc-docs/operations/deployment-plan.md` | Post-build. Nothing to plan around yet |
| Any migration | The model does not exist yet |

## Notes

**A fresh clone must run with `make install` and `make test`.** The checker runs the tests that
way if a root `Makefile` has a `test` target, and this one does.

**The seed is the demo's evidence.** The brief's demo — a senior salesperson on leave, the other
checks in, the 300-piece lead goes to the one at work, then a lead left uncontacted moves on
after 2 working hours — must replay on a fresh clone. If it does not, the seed is wrong, not the
demo.

**The lock's tests need SQL Server.** `SqlServerApiFactory` is skipped unless
`ConnectionStrings__Sutoli` is set, and `make test-api` runs both fixtures inside compose. On
SQLite a concurrency test passes with no lock at all.
