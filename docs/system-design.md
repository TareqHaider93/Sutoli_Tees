# Sutoli Tees — system design

Written from the code on branch `feature/04-integration`. Every claim below names the file it
came from or the ADR that ruled it. Where the code does not settle something, the section says
**not verified** instead of guessing — see [Open and unverified items](#open-and-unverified-items).

Stack (ADR 0008): .NET 10 minimal API on EF Core 10, ASP.NET Core Identity, SQL Server 2022,
Angular 22, Playwright. Repository layout (ADR 0009): `src/api`, `src/web`, `e2e`.

Three things this system deliberately does **not** have, verified by reading `Program.cs`,
`SutoliTees.csproj` and `docker-compose.yml`: **no message broker, no cache, no separate auth
server**. There is no `AddCors` call either — the front end and the API are one origin.

---

## 1. Context

Four roles, spelled exactly as the brief spells them (`src/api/SutoliTees/Auth/Roles.cs`):
`owner`, `sales manager`, `salesperson`, `operator`. Which actions each may take is ADR 0013;
which records each may see is ADR 0003 and ADR 0012.

```mermaid
flowchart LR
    subgraph people["People — the four roles (ADR 0013)"]
        owner["owner<br/>sees every record"]
        manager["sales manager<br/>sees their own team"]
        sales["salesperson<br/>sees their own records"]
        operator["operator<br/>no sales access at all"]
    end

    system["Sutoli Tees<br/>HR and CRM in one system<br/>customers, leads, roster,<br/>leave, attendance, targets, reports"]

    owner --> system
    manager --> system
    sales --> system
    operator --> system
```

What the system does, in the words of the routes it actually maps:

| Capability | Routes (`src/api/SutoliTees/Endpoints/`) |
|---|---|
| Customers and leads, with ownership history | `POST /leads`, `GET /leads`, `PATCH /leads/{id}/stage` |
| Weekly roster over two shifts | `GET /roster`, `POST /roster-entries` |
| Leave, counted in working days | `POST /leave-requests`, `POST /leave-requests/{id}/approve` |
| Attendance | `POST /attendance/check-in`, `POST /attendance/check-out` |
| Money: monthly target and per-salesperson report | `GET /targets/me`, `GET /reports/leads` |
| Sign-in and liveness | `POST /auth/login`, `GET /health` |

Thirteen routes are mapped in total: the brief's ten, plus `GET /leads` (the paged read, ADR 0025),
plus `/health` and `/auth/login` (infrastructure, ADR 0021 GR-066 and ADR 0023 GR-089).

---

## 2. Containers

`docker compose up -d --wait` starts exactly three containers (`docker-compose.yml`). The
per-minute worker is **not** a container: it is a `BackgroundService` inside the API process
(ADR 0022 GR-008), on a `PeriodicTimer` with a one-minute period (ADR 0022 GR-009).

```mermaid
flowchart TB
    browser["Browser<br/>Angular 22 SPA<br/>holds no token"]

    nginx["nginx 1.27-alpine<br/>serves the built SPA<br/>proxies the API's own paths"]

    api[".NET 10 minimal API<br/>Kestrel<br/>Identity + JWT bearer from cookie"]

    job["LeadDeadlineJob<br/>BackgroundService<br/>PeriodicTimer, 60 s<br/>in-process — no port"]

    db[("SQL Server 2022<br/>mcr.microsoft.com/mssql/server:2022-latest")]

    browser -->|"one origin: SPA files and API paths"| nginx
    nginx -->|"proxy_pass http://api:8080"| api
    api -->|"EF Core 10 over TCP 1433"| db
    job -->|"own scope, same DbContext"| db
    job -.->|"runs inside the api container"| api
```

| Container | Responsibility | Port inside | Published on the host |
|---|---|---|---|
| browser | Renders the Angular app, sends the HttpOnly cookie automatically | — | — |
| `web` (nginx) | Serves `/usr/share/nginx/html` (the production Angular build) with an SPA fallback, and proxies the API paths to `http://api:8080` | 80 | `${Sutoli_Web_Port:-4200}` |
| `api` (.NET 10) | All business rules, authentication, authorization, EF Core access, migrations and seed at start, and the per-minute job | 8080 | `${Sutoli_Api_Port:-8080}` |
| `db` (SQL Server 2022) | The only store; also holds the assignment lock (ADR 0010) | 1433 | `${Sutoli_Db_Host_Port:-1433}` |
| per-minute job | Reassigns leads past their two-working-hour deadline, closes missed check-outs at shift end, writes missed follow-up notices | none | none |

Single-origin detail (`src/web/nginx.conf`): nginx proxies
`^/(leads|leave-requests|attendance|roster|roster-entries|targets|reports|health|swagger|auth)(/|$)`
to `http://api:8080`; everything else falls back to `/index.html`. Every screen therefore lives
under `/app`, so no client route can collide with an API path. `src/web/proxy.conf.json` proxies
the same ten prefixes for `ng serve`.

---

## 3. Backend design

### 3.1 Components of `src/api/SutoliTees`

```mermaid
flowchart TB
    subgraph endpoints["Endpoints — minimal API routes"]
        lead["LeadEndpoints<br/>POST /leads · GET /leads<br/>PATCH /leads/{id}/stage"]
        leave["LeaveRequestEndpoints"]
        attendance["AttendanceEndpoints"]
        roster["RosterEndpoints"]
        reports["ReportEndpoints"]
        targets["TargetEndpoints"]
        auth["AuthEndpoints<br/>POST /auth/login"]
        health["HealthEndpoints<br/>GET /health"]
        policies["RoutePolicies<br/>four named ADR 0013 policies"]
    end

    subgraph domain["Domain"]
        access["Access<br/>CallerResolver · ScopeQueries · Caller"]
        assignment["Assignment<br/>AssignmentService · EligibilityQuery<br/>Ranking · NoticeWriter · WorkClock"]
        leads["Leads<br/>Lead · LeadRepository · Stages · OwnershipChange"]
        rosterd["Roster<br/>RosterEntry · RosterRefusalCheck · RosterWeek"]
        attend["Attendance<br/>Attendance · AtWorkRule · AttendanceStates"]
        leaved["Leave<br/>LeaveRequest · LeaveStatus"]
        reportsd["Reports<br/>LeadReportReader · FirstContactSpeed"]
        targetsd["Targets<br/>Target · TargetReader"]
        customers["Customers · Employees · Shifts · Notifications"]
    end

    subgraph data["Data"]
        ctx["SutoliTeesDbContext<br/>IdentityDbContext base"]
        configs["Configurations<br/>one file per entity"]
        migrations["Migrations<br/>eleven, SQL Server only"]
        seed["Seed<br/>Seeder — shifts, people, today, leads, targets"]
    end

    subgraph authz["Auth"]
        jwt["JwtOptions · JwtTokenService"]
        cookie["AuthCookie — sutoli_tees_auth"]
        roles["Roles · TokenClaims"]
    end

    subgraph common["Common"]
        errors["ApiErrorResponse · ApiException<br/>ApiExceptionHandler · ApiStatusCodeHandler"]
        clock["IClock · CompanyTimeZone · WorkingHours · MonthParser"]
        paging["PageQuery · PageResult"]
    end

    endpoints --> domain
    domain --> data
    policies -.-> endpoints
    authz -.-> endpoints
    common -.-> domain
    common -.-> endpoints
```

Notes that matter in a Q&A:

- **One scope implementation.** `Domain/Access/ScopeQueries.cs` holds the only `VisibleTo`
  extension methods, applied inside the query so an out-of-scope row is never loaded. There is
  deliberately **no global query filter** — `SutoliTeesDbContext` says so in its remarks.
- **One assignment implementation.** `ILeadAssignmentService` has a single implementation,
  `AssignmentService`, used by `POST /leads`, by `POST /attendance/check-in` and by the
  per-minute job, so all three take the same lock (ADR 0004, ADR 0010).
- **One "at work" rule.** `Domain/Attendance/AtWorkRule.cs`: rostered for a running shift, an open
  attendance record, and no approved leave covering the Dhaka day (ADR 0005, ADR 0017).
- **Clock seam.** Nothing calls `DateTime.UtcNow` directly; everything reads `IClock`, and dates
  are judged in `Asia/Dhaka` through `CompanyTimeZone` (ADR 0002, ADR 0016).

### 3.2 Request pipeline, in `Program.cs` order

```mermaid
flowchart LR
    req["Request"] --> exh["UseExceptionHandler<br/>ApiExceptionHandler"]
    exh --> scp["UseStatusCodePages<br/>ApiStatusCodeHandler"]
    scp --> sw["Swagger UI<br/>Development or Swagger:Enabled"]
    sw --> authn["UseAuthentication<br/>JWT bearer reads the cookie"]
    authn --> authz["UseAuthorization<br/>the route's ADR 0013 policy"]
    authz --> handler["Endpoint handler<br/>CallerResolver → domain → DbContext"]
    handler --> resp["Response<br/>2xx, or ApiErrorResponse"]
```

Registered before the pipeline: `AddProblemDetails`, `AddExceptionHandler<ApiExceptionHandler>`,
and `ApiBehaviorOptionsSetup.UseApiErrorContract`, which sets
`SuppressModelStateInvalidFilter = true` so the framework's automatic 400 never appears — invalid
input answers 422 in the project's own shape.

Every business route carries `.RequireAuthorization(<policy>)`; `/health` and `/auth/login` are
`AllowAnonymous` (`Endpoints/HealthEndpoints.cs`, `Endpoints/AuthEndpoints.cs`).

### 3.3 Route policies and the error contract

`Endpoints/RoutePolicies.cs` turns ADR 0013's matrix into four named policies, each
`RequireAuthenticatedUser()` plus `RequireClaim("role", …)`:

| Policy | Roles | Routes |
|---|---|---|
| `owner_manager_salesperson` | owner, sales manager, salesperson | `POST /leads`, `GET /leads`, `PATCH /leads/{id}/stage` |
| `all_roles` | all four | `POST /leave-requests`, `POST /attendance/check-in`, `POST /attendance/check-out`, `GET /roster` |
| `owner_manager` | owner, sales manager | `POST /leave-requests/{id}/approve`, `POST /roster-entries`, `GET /reports/leads` |
| `sales_manager_salesperson` | sales manager, salesperson | `GET /targets/me` |

The policy decides allow versus deny only. Scope is the query's job: a record outside scope
answers 404, not 403 (ADR 0003, ADR 0012, ADR 0018 GR-015).

Every failure answers with one shape (`Common/ApiError.cs`):

```json
{ "errors": [ { "field": "quantity", "code": "out_of_range", "message": "A quantity must be 1 or more." } ] }
```

| Status | When | Where |
|---|---|---|
| 401 | No cookie, an invalid token, a failed sign-in, or an `employee_id` claim naming no stored employee | `ApiException.Unauthorized()`, `CallerResolver`, `ApiStatusCodeHandler` |
| 403 | The role may not call the route at all (the policy denied it) | authorization middleware → `ApiStatusCodeHandler` |
| 404 | The record does not exist **or** is outside the caller's scope — identical body | `ApiException.NotFound(...)`, `LeadRepository.NoSuchLead()`, `ApiStatusCodeHandler` |
| 409 | A duplicate submission, a second check-in while checked in, or a SQL Server deadlock victim (1205) | `ApiException.Conflict(...)`, `AssignmentService` |
| 422 | Invalid input, naming every bad field | `ApiException.Unprocessable(...)`, domain guards |
| 500 | Anything unhandled — same shape, exception type and trace id logged, never the body | `ApiExceptionHandler` |

`ApiExceptionHandler` writes the shape and the status; `ApiStatusCodeHandler` writes the same
shape for a status the pipeline produced without an exception (an unmapped route, a 401 from a
missing cookie).

---

## 4. Frontend design

`src/web/src/app`, Angular 22.3.4 (`src/web/package.json`). Seven routed screens, all under
`/app` (`app.routes.ts`), each lazy-loaded.

```mermaid
flowchart TB
    subgraph core["core"]
        api["ApiClient<br/>every write; withCredentials true"]
        session["SessionService<br/>one signal, in memory only"]
        vis["visibility.ts<br/>VISIBLE_ON role-to-surface matrix"]
        guard["surfaceGuard<br/>visibility only, never enforcement"]
        inter["signInOn401Interceptor<br/>any 401 except /auth/login → /app/sign-in"]
        err["api-error.ts<br/>readApiErrors · isNotFound"]
    end

    subgraph features["features — routes under /app"]
        signin["sign-in<br/>/app/sign-in"]
        list["leads/lead-list<br/>+ lead-report"]
        detail["leads/lead-detail<br/>+ stage-form"]
        editor["leads/lead-editor<br/>create only"]
        rost["roster<br/>+ roster-entry-form"]
        att["attendance"]
        tgt["target"]
    end

    subgraph shared["shared"]
        states["state components<br/>empty · loading · error · not-found"]
        failure["load-failure<br/>404 → not-found, else error"]
        pipes["pipes<br/>dhakaDate · taka"]
        sub["Submission<br/>one write at a time, no retry"]
        fmt["format.ts · labels.ts · form.css · testing.ts"]
    end

    features --> core
    features --> shared
    guard -.->|"canActivate on six routes"| features
    inter -.-> api
```

The credential story, which is the point of the design (ADR 0011, ADR 0014, ADR 0023):

- **The session is in memory only.** `SessionService` holds one `signal<SignedInEmployee | null>`;
  nothing is written to `localStorage` or `sessionStorage`, no cookie is read, and no token is
  held. A reload forgets the role — the server stays the authority on every call.
- **Every call sends `withCredentials: true`.** `ApiClient` sets it once in a shared `json`
  options object; the read screens pass it in their own `httpResource` options
  (`lead-list`, `lead-detail`, `lead-report`, `roster`, `target`).
- **No `Authorization` header exists anywhere in the front end.** The HttpOnly,
  `SameSite=Strict` cookie is the only credential, and the browser attaches it because nginx
  serves both the SPA and the API from one origin.
- **Reads use `httpResource`, writes use `ApiClient`.** The lead detail screen reads
  `GET /leads?id=…` (ADR 0025), so a missing or out-of-scope id is an **empty page**, not a 404;
  the screen renders its not-found state from that empty page. A 404 from any other call renders
  through `LoadFailureComponent`, which shows the same not-found text (ADR 0003).
- **The guard is visibility, not enforcement.** `surfaceGuard` reads `VISIBLE_ON` and redirects a
  denied surface to `/app/not-found`; a `null` role leaves the guard open, and the server answers
  401 or 403. `AppComponent.shows()` uses the same matrix to hide nav items.
- **The shell shows who is signed in and offers sign-out** (ADR 0026): `AppComponent` reads
  `GET /auth/me` at start-up, so a reload keeps the identity; the Account group shows
  `name, role` and a **Sign out** button that calls `POST /auth/logout`, forgets the caller and
  navigates to `/app/sign-in`. A 401 from `/auth/me` is the shell's ordinary signed-out state, so
  the interceptor does not redirect it.

---

## 5. Database design

Table and column names are taken from `src/api/SutoliTees/Data/Configurations/*.cs` and
`Data/Migrations/SutoliTeesDbContextModelSnapshot.cs`. `SutoliTeesDbContext` derives from
`IdentityDbContext<ApplicationUser, ApplicationRole, string>`, so the sign-in tables and the
business tables share one schema and one migration history (ADR 0008).

### 5.1 Leads, customers and ownership

```mermaid
erDiagram
    customers ||--o{ leads : "is named by"
    employees ||--o{ leads : "owns (nullable)"
    leads ||--o{ lead_owner_history : "is recorded in"
    employees ||--o{ lead_owner_history : "appears in"
    leads ||--o{ notifications : "is about (nullable)"

    customers {
        guid id PK
        string name "nvarchar(max), Latin1_General_100_CI_AS"
    }

    employees {
        guid id PK
        string name "nvarchar(max)"
        string role "nvarchar(13), ck_employees_role"
        bit is_senior "seniority gate at 100 pieces"
        string login "nvarchar(256), the email address"
        guid manager "nullable, self FK"
    }

    leads {
        guid id PK
        guid customer_id FK
        guid owner_id FK "nullable - a waiting lead has none"
        int quantity "ck_leads_quantity: 1 or more"
        string sizes "nvarchar(max), free text"
        string colours "nvarchar(max), free text"
        date deadline "Dhaka calendar date"
        string stage "nvarchar(9), default new, ck_leads_stage"
        string lost_reason "nullable, ck_leads_lost_reason"
        datetime first_contacted_at "nullable, UTC"
        decimal amount "decimal(18,2), nullable, ck_leads_amount"
        date next_follow_up_date "nullable"
        datetime created_at "UTC instant, set in code"
        datetime stage_changed_at "UTC instant, set in code"
    }

    lead_owner_history {
        int id PK "identity, append-only"
        guid lead_id FK
        guid owner_id FK
        datetime changed_at "UTC instant"
    }

    notifications {
        guid id PK
        guid employee_id FK
        guid lead_id FK "nullable"
        string kind "nvarchar(64)"
        string body "nvarchar(max)"
        datetime created_at "UTC instant"
        datetime read_at "nullable"
    }
```

The five stages are `new`, `contacted`, `quotation`, `won`, `lost`; a lead is **open** while it is
`new`, `contacted` or `quotation` (`Domain/Leads/Stages.cs`, ADR 0017 GR-035). Stage transitions
are forward only and `won`/`lost` are terminal (ADR 0021 GR-087).

### 5.2 People, roster, leave, attendance and targets

```mermaid
erDiagram
    employees ||--o{ roster_entries : "is rostered in"
    shifts ||--o{ roster_entries : "is named by"
    employees ||--o{ leave_requests : "requests"
    employees ||--o{ attendance : "records"
    employees ||--o{ targets : "carries"
    employees ||--o{ notifications : "receives"
    employees ||--o{ employees : "manages"

    employees {
        guid id PK
        string role "owner, sales manager, salesperson, operator"
        guid manager "nullable - a manager's team (ADR 0012)"
    }

    shifts {
        guid id PK
        string name "nvarchar(11), ck_shifts_name"
        datetime start_at "UTC instant"
        datetime end_at "UTC instant"
    }

    roster_entries {
        guid id PK
        guid employee_id FK
        guid shift_id FK
        date day "Dhaka calendar date"
    }

    leave_requests {
        guid id PK
        guid employee_id FK
        date start_date "Dhaka calendar date"
        date end_date "ck_leave_requests_dates"
        string status "nvarchar(9), default pending"
        int working_days "Friday and Saturday not counted"
    }

    attendance {
        guid id PK
        guid employee_id FK
        datetime checked_in_at "UTC instant"
        datetime checked_out_at "nullable, same row"
        string state "nvarchar(max)"
    }

    targets {
        guid id PK
        guid employee_id FK
        string month "nvarchar(7), yyyy-MM, ck_targets_month"
        decimal amount "decimal(18,2), taka"
    }
```

Exactly two shifts exist, `10:00-16:00` and `16:00-22:00`, stored as UTC instants (ADR 0016
GR-027). Leave status is `pending`, `approved`, `refused` or `cancelled`, and only `approved`
makes a person absent (ADR 0018 GR-018).

### 5.3 Sign-in tables

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : "has"
    AspNetRoles ||--o{ AspNetUserRoles : "is granted"
    AspNetUsers ||--o{ AspNetUserClaims : "has"
    AspNetUsers ||--o{ AspNetUserLogins : "has"
    AspNetUsers ||--o{ AspNetUserTokens : "has"
    AspNetRoles ||--o{ AspNetRoleClaims : "has"

    AspNetUsers {
        string Id PK "nvarchar(450)"
        guid EmployeeId "the employee record - a plain column, no FK"
        string Email "nvarchar(256), unique"
        string PasswordHash "hashed by Identity, never logged"
        bit LockoutEnabled "5 failed attempts (ADR 0014)"
        datetime LockoutEnd "nullable"
    }

    AspNetRoles {
        string Id PK
        string Name "the four role names"
    }
```

`ApplicationUser.EmployeeId` is a plain `uniqueidentifier` column with **no foreign key** to
`employees` — verified in `20261223080625_CreateIdentityAndEmployees.cs` and in the model
snapshot. `AuthEndpoints` loads the employee by that value and answers 401 when it names no
stored employee (ADR 0023).

### 5.4 Constraints and indexes that carry a rule

| Object | Rule it enforces | Source |
|---|---|---|
| `ck_employees_role` | only the four role values | `EmployeeConfiguration` |
| `ck_leads_stage` | the five stages | `LeadConfiguration` |
| `ck_leads_lost_reason` | a lost lead has a reason, no other lead has one | `LeadConfiguration` |
| `ck_leads_quantity` | `quantity >= 1` | `LeadConfiguration` (ADR 0017 GR-046) |
| `ck_leads_amount` | `stage <> 'won' OR amount IS NOT NULL` | `LeadConfiguration` (ADR 0019 GR-056) |
| `ck_leave_requests_dates` | `end_date >= start_date` | `LeaveRequestConfiguration` |
| `ck_leave_requests_status` | the four leave states | `LeaveRequestConfiguration` |
| `ck_shifts_name` | only the two shift names | `ShiftConfiguration` |
| `ck_targets_month` | `month LIKE '[0-9][0-9][0-9][0-9]-[0-9][0-9]'` | `SutoliTeesDbContext.OnModelCreating` (ADR 0025) |
| `ux_roster_entries_employee_id_day` | one shift per person per day | `RosterEntryConfiguration` (ADR 0017 GR-044) |
| `ux_targets_employee_id_month` | one target per salesperson per month | `TargetConfiguration` (GR-060) |
| `ix_leads_owner_id_deadline`, `ix_leads_owner_id_stage`, `ix_leads_owner_id_created_at` | scope filter, list order, fewest-open count, tie-break | `LeadConfiguration` |
| `ix_lead_owner_history_lead_id` | history read, ordered by the append-only key | `OwnershipChangeConfiguration` |
| `ix_attendance_employee_id_checked_in_at` | the caller's open record and the job's scan | `AttendanceConfiguration` |
| `ix_leave_requests_employee_id_status_start_date_end_date` | the absence lookup and roster refusal 1 | `LeaveRequestConfiguration` |
| `ix_notifications_employee_id_created_at`, `ix_notifications_lead_id` | notice reads and the once-per-lead-date check | `NotificationConfiguration` |

Every foreign key is `ON DELETE RESTRICT` except the Identity tables' own cascade — removing a
customer or an employee can never silently delete leads, roster entries or history.

---

## 6. Deployment

One Linux host, nginx in front of Kestrel, no CDN and no load balancer (ADR 0022 GR-006/007).
Locally the whole stack is `docker compose up -d --wait`.

```mermaid
flowchart TB
    subgraph product["default profile — docker compose up -d --wait"]
        api["api<br/>Dockerfile target runtime<br/>8080:8080<br/>healthcheck GET /health"]
        web["web<br/>Dockerfile target web<br/>4200:80"]
        db["db<br/>mssql/server:2022-latest<br/>1433:1433<br/>healthcheck on 1433"]
    end

    subgraph testprofile["profile test — make test"]
        test["test<br/>dotnet test + coverage"]
        webtest["web-test<br/>Karma + Chromium, coverage"]
        e2e["e2e<br/>Playwright against a running stack"]
    end

    subgraph sonarprofile["profile sonar — make sonar"]
        sonar["sonarqube:community<br/>9000:9000"]
    end

    vdb[("volume db-data")]
    vsonar[("volumes sonar-data<br/>sonar-extensions · sonar-logs")]
    bind["bind mounts<br/>./coverage · ./coverage/web · ./docs<br/>./e2e/test-results · ./e2e/playwright-report"]

    web -->|"depends_on api, service_healthy"| api
    api -->|"depends_on db, service_healthy"| db
    db --- vdb
    sonar --- vsonar
    test --- bind
    webtest --- bind
    e2e --- bind
    e2e -->|"depends_on web, service_started"| web
```

Why the profiles exist (`docker-compose.yml`, `Makefile`): `up -d --wait` treats an exited
container as a failure, so the one-shot suites must stay out of the one command; SonarQube is a
2 GB analysis server and the one command must start the product, not the tooling.

| Service | Image / target | Ports | Volumes |
|---|---|---|---|
| `api` | `Dockerfile` target `runtime` (aspnet 10, non-root `app` user) | `8080:8080` | none |
| `web` | `Dockerfile` target `web` (nginx 1.27-alpine + the Angular build) | `4200:80` | none |
| `db` | `mcr.microsoft.com/mssql/server:2022-latest` | `1433:1433` | `db-data:/var/opt/mssql` |
| `test` (profile `test`) | target `test` (SDK image, `dotnet test` entrypoint) | none | `./coverage:/src/coverage`, `./docs:/src/docs` |
| `web-test` (profile `test`) | target `web-test` (node + Chromium) | none | `./coverage/web:/web/coverage` |
| `e2e` (profile `test`) | target `e2e` (`mcr.microsoft.com/playwright:v1.66.1-noble`) | none | `./e2e/test-results`, `./e2e/playwright-report` |
| `sonarqube` (profile `sonar`) | `sonarqube:community` | `9000:9000` | `sonar-data`, `sonar-extensions`, `sonar-logs` |

The API's health check opens a socket with bash's `/dev/tcp` and greps for `"status":"ok"`, so
the API counts as up only after migrations and the seed have landed. `Sutoli_Db_Container_Secret`
is required — compose refuses to start without it, and no password is stored in the repository
(`.env.example`).

### CI

A CI pipeline **does exist**: `.github/workflows/ci.yml`, triggered on push and pull request to
`main`, with concurrency cancelling superseded runs.

| Job | Needs | What it does |
|---|---|---|
| `scope` | — | Node 22; `node scripts/guard-scope.mjs --selftest`, then `--all` over every tracked file |
| `api` | `scope` | SQL Server 2022 service container; `dotnet restore`; `dotnet format --verify-no-changes`; `dotnet build --warnaserror`; `dotnet test` with XPlat coverage; uploads `api-coverage` |
| `web` | `scope` | `npm ci`; `npm run lint`; `npm run test:coverage`; `npm run build`; uploads `web-coverage` |
| `e2e` | `api`, `web` | Playwright browsers; `docker compose up -d --wait`; `npm --prefix e2e test`; `docker compose --profile test --profile sonar down -v` |
| `sonar` | `api`, `web` | Push to `main` only, `continue-on-error: true`; downloads the coverage artifacts and runs `SonarSource/sonarqube-scan-action@v4` |

Gates and exclusions live in `sonar-project.properties`: complexity 15 or less, duplication under
5%, API coverage 80% and web 65% as targets, with migrations, `bin`, `obj`, `dist`, `node_modules`
and `*.spec.ts` excluded from the analysis.

---

## 7. Key flows

### 7.1 `POST /leads` — create and assign inside one SERIALIZABLE transaction

Order of checks in the endpoint: caller identity, then the role policy (403), then input (422),
then the assignment (`Endpoints/LeadEndpoints.cs`).

```mermaid
sequenceDiagram
    autonumber
    participant B as Browser
    participant N as nginx
    participant E as LeadEndpoints
    participant A as AssignmentService
    participant DB as SQL Server

    B->>N: POST /leads {customerName, quantity, sizes, colours, deadline}
    N->>E: same request, cookie attached
    E->>E: CallerResolver - 401 if no valid employee_id claim
    E->>E: deadline must be yyyy-MM-dd, else 422
    E->>A: CreateAndAssignAsync(draft, clock.UtcNow)
    A->>A: blank customerName - 422; Lead.Create validates the rest - 422
    A->>DB: BEGIN TRANSACTION ISOLATION LEVEL SERIALIZABLE
    A->>DB: find customer by name (LIKE, CI collation) or insert it
    A->>DB: INSERT lead with owner_id NULL
    A->>DB: EligibilityQuery - salespeople at work, senior if quantity >= 100
    A->>DB: Ranking - fewest open leads, then longest wait, then employee id
    alt somebody eligible
        A->>DB: UPDATE lead.owner_id + INSERT lead_owner_history
        A->>DB: COMMIT
        A->>DB: INSERT notifications (assigned) after the commit
        A-->>E: the assigned lead
        E-->>B: 201 Created /leads/{id} with ownerName
    else nobody eligible
        A->>DB: COMMIT (lead stays with owner_id NULL)
        A->>DB: INSERT notifications (waiting) to every sales manager
        A-->>E: the waiting lead
        E-->>B: 201 Created with ownerName null
    end
    Note over A,DB: SQL error 1205 - rollback, nothing written, 409 conflict (ADR 0010)
```

Facts behind the diagram: `AssignmentService.InSerializableTransactionAsync` opens
`BeginTransactionAsync(IsolationLevel.Serializable)`, catches `SqlException` with
`Number == 1205`, rolls back and throws `ApiException.Conflict` — a deadlock victim is a 409, never
a 500 (ADR 0010). Notices are written **after** the commit, never inside it (ADR 0020 GR-053).
The response is 201 whether the lead was assigned or is waiting (ADR 0017 GR-049), and the lead's
own history row is the only record of who owns it (`Lead.RecordOwner`).

### 7.2 Sign-in, then a later authorised call

```mermaid
sequenceDiagram
    autonumber
    participant B as Browser
    participant N as nginx
    participant AU as AuthEndpoints
    participant ID as ASP.NET Core Identity
    participant JW as JwtTokenService
    participant E as Any business endpoint

    B->>N: POST /auth/login {email, password}, withCredentials
    N->>AU: proxied to api:8080
    AU->>AU: missing email or password - 422 naming the field
    AU->>ID: FindByEmailAsync, then CheckPasswordSignInAsync(lockoutOnFailure)
    alt unknown email, wrong password or locked account
        AU-->>B: 401 { errors: [{ field: authorization, code: unauthenticated }] }
    else valid
        AU->>AU: load the employee by user.EmployeeId - 401 if none
        AU->>JW: Issue(employeeId, role)
        JW-->>AU: signed JWT with sub, employee_id, role
        AU-->>B: Set-Cookie sutoli_tees_auth; HttpOnly; SameSite=Strict; Path=/<br/>200 { employeeId, name, role } - no token in the body
    end

    Note over B,N: later call - the browser attaches the cookie by itself
    B->>N: GET /roster, withCredentials
    N->>E: proxied, cookie present
    E->>E: JwtBearer OnMessageReceived reads the cookie into the token
    E->>E: validate issuer, audience, lifetime, signing key; RoleClaimType role
    E->>E: policy all_roles - RequireAuthenticatedUser + role claim
    E->>E: CallerResolver - employee_id claim → stored employee → Caller
    E-->>B: 200, or 403 if the role may not call the route
```

Verified in code: the cookie name is `sutoli_tees_auth` (`Auth/AuthCookie.cs`); `Secure` is set
only outside Development and Testing, because the local and test runs are plain HTTP
(`AuthEndpoints.LoginAsync`); `MapInboundClaims = false` and `RoleClaimType = "role"` keep the
role claim readable (`Program.cs`); an unknown email and a wrong password answer the **same**
401 (ADR 0023 GR-089).

### 7.3 The ownership scope rule answers 404

```mermaid
sequenceDiagram
    autonumber
    participant B as Browser (salesperson)
    participant E as LeadEndpoints
    participant S as ScopeQueries
    participant DB as SQL Server

    B->>E: PATCH /leads/{someone-elses-id}/stage {stage}
    E->>E: authentication ok; policy owner_manager_salesperson allows a salesperson
    E->>E: CallerResolver → Caller(employeeId, "salesperson")
    E->>S: LeadRepository.GetVisibleForUpdateAsync(id, caller)
    S->>DB: SELECT ... WHERE owner_id = @caller AND id = @id
    DB-->>S: no row - the lead exists but is out of scope
    S-->>E: null → LeadRepository.NoSuchLead()
    E-->>B: 404 { errors: [{ field: "id", code: "not_found", message: "No such lead." }] }
    Note over E,B: an id that does not exist answers the identical 404 - the two cannot be told apart
```

The three scope branches (`Domain/Access/ScopeQueries.cs`, ADR 0012): the **owner** sees every
record; a **sales manager** sees records of employees whose `manager` column names them; everyone
else sees only their own. A role that may not call the route at all gets 403 instead — for
example an operator on `POST /leads` (ADR 0013, ADR 0018).

---

## Open and unverified items

Stated plainly, because the code does not settle them.

1. **`customer_notes` does not exist in the database.** ADR 0015 amends the brief's ten tables to
   eleven by adding `customer_notes`, and `scripts/guard-scope.mjs` admits the name — but there is
   no entity, no `Data/Configurations` file, no `DbSet` and no migration for it. The model
   snapshot and the eleven migrations create **ten** business tables plus the seven Identity
   tables. Anything that says "eleven tables in the database today" is not supported by the code.
2. **No route reads `notifications`.** Notices are written after commits and by the per-minute
   job, but ADR 0021 GR-066 closes the route list, so no screen shows them and `read_at` is never
   written.
3. **No route writes `leads.next_follow_up_date`.** The column exists and the job reads it; the
   per-minute job's missed follow-up notice is the only consumer.
4. **`GET /leave-requests` is allowed by the scope guard but not mapped.** `scripts/guard-scope.mjs`
   lists `POST` and `GET` for `/leave-requests`; `LeaveRequestEndpoints` maps only `POST` and the
   approve route.
5. **The committed OpenAPI document is not in the repository.** `OpenApiWriter.DocumentPath` and
   `OpenApiDocumentTests` both expect `docs/api/openapi.yaml`, and the test throws when it is
   absent; it is generated by `make openapi` and is not tracked today.
6. **TLS is ruled but not configured.** ADR 0022 has nginx terminating TLS on the deployed host;
   `src/web/nginx.conf` listens on port 80 only and contains no TLS block. `Secure` on the cookie
   is switched on outside Development and Testing, so a plain-HTTP deployment would not send it.
7. **nginx proxies the API's own root paths, not `/api`.** ADR 0022 and the compose comments say
   "proxying `/api`"; `nginx.conf` proxies
   `^/(leads|leave-requests|attendance|roster|roster-entries|targets|reports|health|swagger|auth)(/|$)`
   with no prefix, which matches ADR 0021's "no version prefix". The code is authoritative here.
8. **Unruled values still marked PENDING in the code.** The checked-in attendance state literal
   (the predicate reads `checked_out_at IS NULL AND state <> 'out'`); the lockout duration
   (Identity's default applies); the token lifetime (the committed 60 minutes); the 16:00 shift
   boundary (half-open `start <= now < end` is a design proposal); and whether a manager may write
   a roster entry for someone outside their team (`POST /roster-entries` applies no scope branch
   to the target).
9. **Sign-out does not revoke the token.** `POST /auth/logout` clears the cookie (ADR 0026), but
   the JWT is stateless and stays valid until its 60 minutes run out; a copy of it would still be
   accepted.
10. **A manager approving their own leave answers 404**, because the scope branch excludes their
    own request (ADR 0013) — the code comment in `LeaveRequestEndpoints.ApproveAsync` says so, and
    no separate test was read for it.

---

## Source map

| Area | Files read |
|---|---|
| Deployment | `docker-compose.yml`, `Dockerfile`, `src/web/nginx.conf`, `src/web/proxy.conf.json`, `.env.example`, `Makefile`, `sonar-project.properties`, `.github/workflows/ci.yml` |
| API composition | `src/api/SutoliTees/Program.cs`, `SutoliTees.csproj`, `appsettings*.json`, `OpenApiWriter.cs` |
| Endpoints and policies | `Endpoints/*.cs` |
| Domain | `Domain/Access/*`, `Domain/Assignment/*`, `Domain/Leads/*`, `Domain/Roster/*`, `Domain/Attendance/*`, `Domain/Leave/*`, `Domain/Reports/*`, `Domain/Targets/*`, `Domain/Customers/*`, `Domain/Employees/*`, `Domain/Shifts/*`, `Domain/Notifications/*` |
| Data | `Data/SutoliTeesDbContext.cs`, `Data/ApplicationUser.cs`, `Data/Configurations/*.cs`, `Data/Migrations/*`, `Data/Seed/*` |
| Auth and errors | `Auth/*.cs`, `Common/*.cs`, `Contracts/*.cs`, `Jobs/LeadDeadlineJob.cs` |
| Front end | `src/web/src/app/app.routes.ts`, `app.config.ts`, `app.component.*`, `core/**`, `features/**`, `shared/**` |
| Rulings | `docs/adr/0001`–`0025` |
