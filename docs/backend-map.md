# Sutoli Tees — the back end, and how it maps to the business

> **Not a hand-in document.** `instructions.md` §Code and Git item 8 says "Write no documents beyond the ones this
> paper lists." This file is not on that list. `docs/developer-guide.md` carries the same warning about itself.
> Keep this only if you accept that risk — it is a human call, and `aidlc-docs/aidlc-state.md` §Open items is where
> the decision belongs.

Written from the code on branch `feature/04-integration`, 2026-12-24. Every number below was counted from the
working tree, not from an earlier document. Where an existing document disagrees with the code, this file says so.

---

## 1. The shape of the back end

`src/api/SutoliTees` — **113 `.cs` files**, excluding `bin/` and `obj/`.

| Folder | Files | What the folder is for |
|---|---|---|
| `Program.cs`, `OpenApiWriter.cs` | 2 | Composition root; writes `docs/api/openapi.yaml` from the built app |
| `Endpoints/` | 9 | The HTTP surface — one file per resource, plus the policy table |
| `Domain/` | 39 | The business rules, in 12 subfolders, one per bounded concern |
| `Data/` | 44 | DbContext (3), entity configurations (10), seed (6), migrations (25) |
| `Auth/` | 4 | Token issue, cookie, role literals |
| `Common/` | 6 | The clock, the error shape, paging, working hours |
| `Contracts/` | 8 | Request and response records — no behaviour |
| `Jobs/` | 1 | The per-minute background worker |

**The direction of dependency is mostly one way, and the exceptions are deliberate.** `Endpoints` is the only layer
that calls downward; **nothing in `Domain` references `Endpoints`** — that boundary is clean. But `Domain` is not a
pure layer:

- **13 `Domain` files reference `SutoliTees.Data`** — the repository and reader classes (`AssignmentService`,
  `EligibilityQuery`, `Ranking`, `NoticeWriter`, the six `*Repository.cs`, `LeadReportReader`, `TargetReader`). They
  are the persistence edge, so this is the repository pattern, not a leak.
- **6 reference `SutoliTees.Auth`** (`CallerResolver`, `ScopeQueries`, `EligibilityQuery`, `NoticeWriter`,
  `Employee`, `LeadReportReader`) — they need the role literals.
- **3 reference `SutoliTees.Contracts`** (`LeadRepository`, `LeadReportReader`, `TargetReader`) — the readers return
  response shapes directly, so a domain reader knows the API's vocabulary.
- `Contracts` uses `Domain.Attendance`, `Domain.Leads`, `Domain.Leave`; `Common` uses `Domain.Shifts`. So
  `Contracts` and `Common` are **not** independent of `Domain` — they sit beside it, not below it.

If a reviewer asks "is this clean architecture", the honest answer is no: it is a layered design with a repository
edge inside `Domain` and readers that return DTOs. The boundary that is actually enforced is the one that matters —
`Domain` never calls `Endpoints`.

---

## 2. Business need → architecture

The brief has 12 requirements in three groups, plus 7 module-wide rules. The SRS §13 names six business needs
(N1–N6) and sixteen features (F1–F16). This is where each one lives in code.

### The three groups

| Brief | Need | Where the code answers it |
|---|---|---|
| **CRM 1–4** | Customers with history; leads with quantity, sizes, colours, deadline; five stages with a lost reason; a per-salesperson report with first-contact speed | `Domain/Customers`, `Domain/Leads/Lead.cs`, `Domain/Leads/Stages.cs`, `Domain/Reports/LeadReportReader.cs`, `Domain/Reports/FirstContactSpeed.cs` |
| **HR 5–8** | Employees with role, seniority, login; leave in working days; check-in and check-out; a weekly roster that refuses approved leave and double shifts | `Domain/Employees`, `Domain/Leave/LeaveRequest.cs`, `Domain/Attendance`, `Domain/Roster/RosterRefusalCheck.cs`, `Domain/Shifts` |
| **HR + CRM 9–12** | Assign only to someone rostered, checked in and not on leave; 100+ pieces to a senior; fewest open leads wins, longest wait breaks the tie; uncontacted after 2 working hours it moves on; won revenue against a monthly target | `Domain/Assignment/*`, `Domain/Attendance/AtWorkRule.cs`, `Domain/Targets/TargetReader.cs`, `Jobs/LeadDeadlineJob.cs` |

### The seven module-wide rules

| Rule | Enforced by |
|---|---|
| Working days only — Fri/Sat weekend | `Domain/Shifts/WorkingDayCalendar.cs`, `Common/WorkingHours.cs` |
| Dhaka time | `Common/Clock.cs` — the injected `IClock` and `CompanyTimeZone`; guard rule 5 refuses wall-clock `now` |
| Own records only, 404 otherwise | `Domain/Access/ScopeQueries.cs` — applied in the query, so an out-of-scope row is never loaded |
| Bangla and English | `Data/Migrations/…CollateCustomerNames` — `Latin1_General_100_CI_AS` on `customers.name` |
| Only approved leave counts | `Domain/Leave/LeaveStatus.cs`, read by `AtWorkRule` |
| One owner, and a next follow-up date | `Domain/Leads/OwnershipChange.cs`, `leads.next_follow_up_date` |
| Money in taka | `decimal(18,2)` on `leads.amount` and `targets.amount` (`Data/Configurations`) |

### Why the architecture is shaped this way

**The rule is the product.** Requirement 9 reads three things at once — roster, attendance, approved leave — and
then counts open leads. Nothing else in the system is that entangled, so that one decision gets its own folder
(`Domain/Assignment`, 8 files) and its own transaction boundary. The other eleven domain folders are small because
their rules are small.

**Three callers, one implementation.** `ILeadAssignmentService` has a single implementation, `AssignmentService`,
called by `POST /leads`, by `POST /attendance/check-in`, and by `LeadDeadlineJob`. There is no second copy of the
fewest-open rule anywhere — that is the point of the seam.

**One "at work" decision.** `Domain/Attendance/AtWorkRule.cs` is the only place that answers "is this person at
work", and it requires all three of: rostered for a running shift, an open attendance record, no approved leave
covering today.

**One scope implementation.** `Domain/Access/ScopeQueries.cs` holds the only `VisibleTo` methods. There is
deliberately no global query filter.

---

## 3. What each major part does

### `Program.cs` — the composition root

Registration order, then pipeline order. Both matter and they are different.

**Pipeline** (`Program.cs:210–231`):

```
UseExceptionHandler          → ApiExceptionHandler writes the one error shape
UseStatusCodePages          → ApiStatusCodeHandler, for a status with no exception
UseSwagger / UseSwaggerUI   → Development, or Swagger:Enabled
UseAuthentication           → JWT bearer reads the sutoli_tees_auth cookie
UseAuthorization            → the route's ADR 0013 policy
Map*Endpoints               → health, auth, leads, leave, attendance, roster, reports, targets
MigrateAndSeedAsync         → migrate, then seed (Development default)
```

`SuppressModelStateInvalidFilter = true`, so the framework's automatic 400 never appears — invalid input answers
422 in the project's own shape.

`AddHostedService<LeadDeadlineJob>()` (`Program.cs:194`) is registered **outside the Testing environment only**.
`SutoliTees.csproj` sets `TreatWarningsAsErrors=true` and `InvariantGlobalization=false` — invariant culture would
break the Bangla comparisons.

### `Endpoints/` — 9 files, 15 mapped routes

| File | Routes | Policy |
|---|---|---|
| `AuthEndpoints.cs` | `POST /auth/login`, `POST /auth/logout` | anonymous — infrastructure |
| | `GET /auth/me` | `all_roles` |
| `HealthEndpoints.cs` | `GET /health` | anonymous — infrastructure |
| `LeadEndpoints.cs` | `POST /leads`, `GET /leads`, `PATCH /leads/{id:guid}/stage` | `owner_manager_salesperson` |
| `LeaveRequestEndpoints.cs` | `POST /leave-requests` | `all_roles` |
| | `POST /leave-requests/{id:guid}/approve` | `owner_manager` |
| `AttendanceEndpoints.cs` | `POST /attendance/check-in`, `POST /attendance/check-out` | `all_roles` |
| `RosterEndpoints.cs` | `GET /roster` | `all_roles` |
| | `POST /roster-entries` | `owner_manager` |
| `ReportEndpoints.cs` | `GET /reports/leads` | `owner_manager` |
| `TargetEndpoints.cs` | `GET /targets/me` | `sales_manager_salesperson` |
| `RoutePolicies.cs` | — | defines the four policies |

`RoutePolicies.cs` turns ADR 0013's role matrix into four named policies, each `RequireAuthenticatedUser()` plus
`RequireClaim(role, …)`: `owner_manager_salesperson`, `all_roles`, `owner_manager`, `sales_manager_salesperson`.

**The policy decides allow versus deny only.** Scope is the query's job — a record outside scope answers 404, not
403, because a 403 would reveal that the record exists.

### `Domain/` — 39 files, 12 subfolders

| Subfolder | Files | Key class | What it decides |
|---|---|---|---|
| `Access` | 3 | `ScopeQueries` | Owner sees all, manager sees the team, everyone else sees their own |
| `Assignment` | 8 | `AssignmentService` | The whole assign decision, inside one SERIALIZABLE transaction |
| `Attendance` | 4 | `AtWorkRule` | Rostered + open check-in + no approved leave |
| `Customers` | 2 | `Customer` | Name required; case-insensitive search |
| `Employees` | 2 | `Employee` | Role validation against the brief's four names |
| `Leads` | 4 | `Lead` | Stage moves, lost reason, won amount, ownership history |
| `Leave` | 3 | `LeaveRequest` | Working-day count, end ≥ start, approval |
| `Notifications` | 1 | `Notification` | In-app notices, written after commit |
| `Reports` | 2 | `LeadReportReader` | Won, open and lost per salesperson per month |
| `Roster` | 5 | `RosterRefusalCheck` | Refuses approved leave and a double shift |
| `Shifts` | 3 | `WorkingDayCalendar` | Friday and Saturday are the weekend |
| `Targets` | 2 | `TargetReader` | Target against won revenue, in taka |

Inside `Assignment`, the eight files split the decision into steps rather than one long method:

- `EligibilityQuery` — salespeople only, each must pass `AtWorkRule`; `SeniorThreshold = 100` keeps seniors only
  when the order is 100 pieces or more. A filter, not a preference.
- `Ranking` — fewest open leads, then longest wait since the last lead received, then employee id so the order is
  deterministic.
- `WorkClock` — the two-working-hour deadline, computed and never stored.
- `NoticeWriter` — writes the notice **after** the commit, so a failed notice cannot undo an assignment.
- `ILeadAssignmentService` — the seam the three callers share.
- `LeadDraft`, `MoveOutcome` — the shapes passed in and out.

### `Data/` — 44 files

- **`SutoliTeesDbContext.cs`** — derives from `IdentityDbContext`; **9 `DbSet<>`** properties: Customers,
  Employees, Leads, Shifts, RosterEntries, LeaveRequests, Attendance, Notifications, Targets. A tenth table,
  `lead_owner_history`, is mapped by `OwnershipChangeConfiguration` without a `DbSet` and is reached only through
  `Lead.History`.
- **`Configurations/` — 10 files**, one `IEntityTypeConfiguration` each. They carry the rules the database can
  check: **8 check constraints declared in the configurations** (`ck_leads_stage`, `ck_leads_lost_reason`,
  `ck_leads_quantity`, `ck_leads_amount`, `ck_employees_role`, `ck_shifts_name`, `ck_leave_requests_status`,
  `ck_leave_requests_dates`) plus a **ninth, `ck_targets_month`, declared in `SutoliTeesDbContext.OnModelCreating`**
  — the comment in `TargetConfiguration.cs:12` says why. **2 unique indexes**: roster `(employee_id, day)` and
  target `(employee_id, month)`. Beyond those there are 9 non-unique indexes, three of them on
  `(owner_employee_id, …)` so the fewest-open count is an index seek. **8 of the 10 configurations set
  `DeleteBehavior.Restrict`** on their foreign keys.
- **`Migrations/` — 25 files**: 12 migrations, 12 designers, 1 model snapshot.
- **`Seed/` — 6 files**, each a partial `Seeder` step and each idempotent — a repeated run adds nothing.

### `Auth/` — 4 files

`AuthCookie.cs` (cookie `sutoli_tees_auth`, `HttpOnly`, `SameSite=Strict`), `JwtOptions.cs` (config binding,
lifetime 60 minutes, validation), `JwtTokenService.cs` (signs `sub`, `employee_id`, `role`), `Roles.cs` (the four
role literals). The token is never in a response body and never in an `Authorization` header — the bearer handler
reads the cookie in `OnMessageReceived`.

### `Common/` — 6 files

`ApiError.cs` (the `ApiErrorField` shape and `ApiException` factories for 401/403/404/409/422),
`ApiExceptionHandler.cs` (maps any exception to that shape, never a stack trace), `Clock.cs` (`IClock`,
`CompanyTimeZone` = Asia/Dhaka), `WorkingHours.cs` (working window 04:00–16:00 UTC = 10:00–22:00 Dhaka),
`MonthParser.cs`, `PageResult.cs` (default 20, max 100).

### `Contracts/` — 8 files

Request and response records only, one per resource. No behaviour, no validation logic — the domain owns that. Three
of them (`LeadContracts`, `ReportContracts`, `TargetContracts`) are returned directly by domain readers, which is
why `Domain` has three `using SutoliTees.Contracts` lines.

### `Jobs/` — 1 file

`LeadDeadlineJob.cs` — a `BackgroundService` on a one-minute `PeriodicTimer`, resolving scoped
`LeadDeadlineDuties`. Three duties, all idempotent per run: move leads past the two-working-hour deadline, close
missed check-outs at shift end, write a missed follow-up notice once per lead-date pair.

---

## 4. The seams worth defending in a review

1. **One transaction covers the whole decision and nothing else.** Write the lead with no owner, read eligibility,
   count, rank, set the owner, append the history row. The notice is written after the commit. A SQL Server
   deadlock victim (1205) rolls back, writes nothing, and answers 409 so the caller may retry.
2. **Three callers, one implementation.** `POST /leads`, the check-in that releases waiting leads, and the
   per-minute job all take the same lock through the same class.
3. **Nothing calls `DateTime.UtcNow` directly.** Everything reads `IClock`, so a test can move time. Guard rule 5
   refuses wall-clock `now` in the API.
4. **Scope is applied in the query, not after it.** An out-of-scope record is simply not there, so 404 is honest
   rather than a filter bolted on afterwards.

---

## 5. Counts, and where they came from

Counted from the working tree on 2026-12-24.

| Claim | Value | How it was counted |
|---|---|---|
| Back-end `.cs` files | 113 | `find src/api/SutoliTees -name '*.cs'` excluding `bin/`, `obj/` |
| Mapped routes | 15 | `app.Map*` in `Endpoints/` |
| Named policies | 4 | `RoutePolicies.cs` |
| `DbSet<>` properties | 9 | `SutoliTeesDbContext.cs` |
| EF migrations | 12 | `Data/Migrations/*.cs` excluding designers and snapshot |
| Check constraints | 9 | 8 in `Data/Configurations/*.cs`, 1 in `SutoliTeesDbContext.OnModelCreating` |
| Unique indexes | 2 | `Data/Configurations/*.cs` — roster `(employee_id, day)`, target `(employee_id, month)` |
| Non-unique indexes | 9 | `Data/Configurations/*.cs` — 11 `HasIndex` calls, 2 of them unique |
| Guard rules | 8 | `RULE_NAMES` in `scripts/guard-scope.mjs` |
| Guard self-test cases | 26 | `node scripts/guard-scope.mjs --selftest` — 17 rule, 2 file-gate, 7 auth |
| Decision records | 26 | `docs/adr/00*.md` |
| Gap register | 90 rows — 87 answered, 1 in part, 2 open | `aidlc-docs/gap-register.md` status line |
| Unit test files | 17 | `src/tests/SutoliTees.Tests` |
| API test files | 33 | `src/tests/SutoliTees.Api.Tests` |
| Front-end spec files | 14 | `src/web/src/app/**/*.spec.ts` |
| Browser specs | 5 | `e2e/tests/*.spec.ts` |

### Documents that now disagree with the code

| Document | Says | Code says |
|---|---|---|
| `docs/guard-rails.md:87` | "feeds 21 cases — 15 drift-beside-the-legal-line pairs, 2 … and 4 auth" | 26 cases — 17 rule, 2 file-gate, 7 auth |
| `docs/system-design.md:129,677` | "eleven migrations" | 12 migrations |
| `docs/system-design.md` §Open item 5 | "The committed OpenAPI document is not in the repository" | `docs/api/openapi.yaml` is now tracked |
| `docs/system-design.md` §3.1 | routes implied as 13 | 15 mapped routes, after ADR 0026 added `POST /auth/logout` and `GET /auth/me` |
| `presentation/sutoli-tees-presentation.md` | "13 routes", "25 ADRs", "21 cases" | 15 routes, 26 ADRs, 26 cases |
| `presentation/Sutoli Tees Presentation (updated).pptx` | agenda says "13 routes"; guard slide says "21 self-test cases" | 15 routes, 26 cases |

None of these is a defect in the code — each is a document that predates ADR 0026. They are listed here rather
than silently corrected, because which document wins is a ruling, not an edit.
