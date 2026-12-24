# Sutoli Tees — HR and CRM

The HR and CRM system for a small garment printer: customers, leads with an automatic assignment
engine, employees, shifts, the roster, leave, attendance, monthly reports and sales targets. It is
a .NET 10 minimal API on SQL Server 2022, an Angular front end, and a Playwright browser suite. The
whole stack starts with one command and comes up seeded with invented data, so it can be tried at
once.

## Setup

You need Docker. Node is needed only for `scripts/stack.mjs`; `make` is optional, because every
target below has a script equivalent.

```bash
git clone https://github.com/TareqHaider93/Sutoli_Tees.git
cd Sutoli_Tees

cp .env.example .env
```

Then set the one required value in `.env` — the local database container's password. Compose
refuses to start without it:

```
Sutoli_Db_Container_Secret=
```

Minimum 8 characters, with upper case, lower case, digit and symbol. Every other setting has a
development default in `docker-compose.yml`. `.env` is gitignored and must never be committed.

To work on the specsmd workflow as well, run `npx specsmd@latest install` and
`node scripts/generate-specsmd-skills.mjs`; `.specsmd/` and `.puku-cli/` are gitignored, so a fresh
clone has neither. `docs/getting-started.md` §2 explains each step.

## Run

```bash
node scripts/stack.mjs start     # builds api and web from the current source, starts db, waits for health
node scripts/stack.mjs status    # the containers and a probe of the API's health endpoint
node scripts/stack.mjs logs api  # follow one service's logs
node scripts/stack.mjs stop      # stop the containers, keeping the database volume
node scripts/stack.mjs reset     # stop and delete the database volume (asks first)
```

With `make`: `make stack-start`, `make stack-status`, `make stack-logs SERVICE=api`,
`make stack-stop`, `make stack-reset`. Plain compose works too: `docker compose up -d --wait`.

| What | Where |
|---|---|
| Front end | http://localhost:4200 |
| API docs, served from the running app | http://localhost:8080/swagger |
| Health | http://localhost:8080/health |

Ports come from `.env` (`Sutoli_Api_Port`, `Sutoli_Web_Port`, `Sutoli_Db_Host_Port`).

### Seeded accounts

Every account signs in with its email address and the one demo password **`Sutoli-Tees1!`**.
Five failed attempts lock an account.

| Role | Login | Name |
|---|---|---|
| owner | `owner@example.com` | Tareq Rahman |
| sales manager | `manager@example.com` | Rina Akter |
| salesperson (senior) | `karim@example.com` | Karim Ahmed |
| salesperson (senior) | `salma@example.com` | Salma Akter |
| salesperson | `rahim@example.com` | Rahim Uddin |
| salesperson | `nabila@example.com` | Nabila Islam |
| salesperson | `farhan@example.com` | Farhan Hossain |
| operator | `operator1@example.com` … `operator6@example.com` | Jamal Uddin, Kamal Hossain, Sohel Rana, Rubel Mia, Hasan Mahmud, Imran Khan |

Sign-in is `POST /auth/login`, which sets the token in an HttpOnly cookie; the API reads the cookie
and never an `Authorization` header. The header of every screen shows who is signed in, and
**Sign out** calls `POST /auth/logout`, which clears the cookie. A token also expires on its own
after 60 minutes. `docs/seed-data.md` describes every seeded row.

**A new lead is assigned only while a shift is running on a working day** — Sunday to Thursday,
04:00–16:00 UTC, which is 10:00–22:00 Dhaka. Outside those hours nobody is checked in, so a created
lead waits with no owner, which is the designed behaviour rather than a fault.

### API docs and the API client

- **`docs/api/openapi.yaml`** — the committed OpenAPI document, matching every endpoint the code
  has. It is generated, never hand-edited: `make openapi` regenerates it and a contract test fails
  the build when the two differ.
- **`docs/api/bruno/`** — the Bruno collection: 28 requests across eight folders, plus
  `environments/local.bru`, `environments/staging.bru` and `environments/production.bru`. Open the
  folder in Bruno, pick an environment, set `signInPassword`, and run **Sign in** first — every
  other request needs the cookie it sets. Every environment uses variables for the base URL and the
  token and holds no real secret.

## Test

```bash
node scripts/stack.mjs test   # every suite through the test profile
```

With `make`, one suite at a time:

```bash
make test         # everything: the API and unit suites, the front end, then the browser flows
make test-unit    # the domain unit tests
make test-api     # the API tests, against real SQL Server
make test-web     # the front-end tests, with coverage
make test-e2e     # the browser flows, against an already-running stack
make coverage     # a coverage report per part
make lint         # format check and a warnings-as-errors build, then the front-end linter
make guard        # the scope guard: refuses drift from the brief, the rules and the rulings
```

`make test-e2e` needs the stack up first (`node scripts/stack.mjs start`), because the browser
service runs against a running app. The API tests need SQL Server, not SQLite: the assignment lock
is a `SERIALIZABLE` transaction, and SQLite serialises writes, so a concurrency test there passes
even with no lock at all.

## Where things are

| Path | What |
|---|---|
| `src/api/SutoliTees` | the .NET 10 minimal API |
| `src/tests` | the unit and API test projects |
| `src/web` | the Angular front end |
| `e2e` | the Playwright browser flows |
| `docs` | getting started, the developer guide, the system design, the ADRs and the API documents |
| `aidlc-docs` | the business documents, the gap register and the QA records |
| `aidlc-docs/operations/deployment-plan.md` | the deployment plan |
| `aidlc-docs/construction/qa/` | the manual QA records |
