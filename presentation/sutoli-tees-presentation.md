# Sutoli Tees — HR and CRM

**Project 2 · track: code · presentation deck and Q&A pack**

| | |
|---|---|
| Team | Sutoli Tees — Tareq Haider, Kashfia, Rakibul, Minhaz |
| Repo | <https://github.com/TareqHaider93/Sutoli_Tees> (public) |
| Stack | .NET 10 minimal API · Angular 22.3.4 · SQL Server 2022 · Playwright 1.66.1 |
| Deck date | 2026-12-24 |
| Slot | 45 minutes total — 37 minutes of content, 8 minutes of Q&A |

`instructions.md` §Present item 1 asks for the slides as a **PDF in `presentation/`**. This file is the source for
that PDF; the PDF itself is not written yet. §Code and Git item 8 forbids documents the paper does not list — the
slides *are* listed, so this file and its PDF are in scope and nothing else here is.

**Where this deck's architecture diagrams come from.** `docs/system-design.md` does not exist in the repository.
Slides 10–14 are authored from `src/api/SutoliTees/Program.cs`, the endpoint files, `src/web/nginx.conf`,
`docker-compose.yml` and ADRs 0008, 0010, 0016, 0022, 0023 and 0025. If that document lands before the slot, replace
slides 10 and 14 with its blocks.

---

## Run of show — 45 minutes

Presenter names are taken from `docs/work-distribution.md` and `memory-bank/project/team.md`. No name is invented.

| # | Segment | Min | Presenter | Owns |
|---|---|---|---|---|
| 1 | Problem statement and case study | 3 | **Tareq** | the brief, the failure it describes |
| 2 | Requirement analysis — BRD, PRD, SRS, traceability | 5 | **Kashfia** | E01 access, E02 lead lifecycle |
| 3 | Solution approach and planning | 4 | **Rakibul** | E03 roster/leave/attendance, E05 reports |
| 4 | Architecture — back end and database | 4 | **Kashfia** | the API and the schema |
| 5 | Architecture — front end and the request flow | 2 | **Minhaz** | the screens |
| 6 | AI-DLC, BMAD and the guard rails | 4 | **Tareq** | the method, the guard, root tooling |
| 7 | Live demo — the user journey | 8 | **Minhaz** drives, **Rakibul** narrates the API | — |
| 8 | Deployment — Docker and CI/CD | 4 | **Rakibul** | the compose stack and the pipeline |
| 9 | Tests, security, state of the build | 3 | **Tareq** | — |
| 10 | Q&A | 8 | **all four** | — |

**Total 45 minutes.** Speaking load: Tareq 10, Kashfia 9, Rakibul 8, Minhaz 10.

### Two things to agree before the day

1. **The trainer said 45 minutes; `instructions.md` §Present item 1 says 20 minutes plus a live demo.** This deck is
   built for 45. If the slot is cut to 20, drop slides 7, 16, 17, 22 and 23 and compress the demo to 5 minutes — the
   brief's two-step story still replays.
2. **Run the demo inside a shift.** The seed checks the at-work salespeople in only when a shift is running at seed
   time (`Data/Seed/SeedToday.cs`). Start the stack between 10:00 and 22:00 Dhaka on a working day, or nobody is
   eligible and every new lead waits.

### Hand-in — not written yet

- [ ] `README.md` with Setup, Usage and Test headings, seeded users per role, and the API-doc and Bruno paths.
- [ ] `docs/api/openapi.yaml` — `make openapi`, then commit. `OpenApiDocumentTests` cannot pass without it.
- [x] `docs/api/bruno/` — the Bruno collection plus local, staging and production environment files.
- [x] `aidlc-docs/operations/deployment-plan.md` — ten sections; the unruled choices are marked `PENDING`.
- [ ] `aidlc-docs/construction/qa/` — test plan, test cases, exploratory and role-based access, bug list,
      `qa-signoff.md`, `uat.md`.
- [ ] `presentation/` — this deck as a PDF.
- [ ] `SUBMISSION.md` — tick the checklist. The `parts` block is already correct.

---

## Slide 1 — Title

**Sutoli Tees — HR and CRM**

A lead must never sit with someone who is not at work.

Team Sutoli Tees · Tareq Haider, Kashfia, Rakibul, Minhaz
`github.com/TareqHaider93/Sutoli_Tees`

> Speaker: One sentence, then move. "Last month a 300-piece order went to a salesperson on leave, the client waited
> six days and bought elsewhere. This is the system that stops that."

---

## Slide 2 — The problem

**Today at Sutoli Tees.** 5 sales staff (2 senior), 6 print operators, two shifts — 10:00–16:00 and 16:00–22:00.

- Leads arrive in a **group chat**. Whoever reads the message first takes the lead.
- Attendance is a **paper register**.
- Targets live in a **spreadsheet**.
- Nobody can answer *who is at work right now*, *who is on leave*, or *who is carrying the fewest open leads*.

```mermaid
flowchart LR
    A["Thu<br/>300-piece lead<br/>arrives"] --> B["Read in the<br/>group chat"]
    B --> C["Taken by a senior<br/>salesperson<br/>who is on leave"]
    C --> D["Nobody notices.<br/>No clock, no notice,<br/>no history."]
    D --> E["Six days pass"]
    E --> F["Client orders<br/>elsewhere"]
    F --> G["The reason is<br/>recorded nowhere"]

    style C fill:#7f1d1d,color:#fff
    style F fill:#7f1d1d,color:#fff
```

**What it cost.** One 300-piece order, six days, and no record of why. Source: `project-2-sutoli-tees.md` §The brief.

> Speaker: Do not read the bullets. Say the story. The diagram is the six days.

---

## Slide 3 — What the business asked for

**12 requirements, three groups.** The brief's own grouping (`project-2-sutoli-tees.md` §Requirements).

| Group | Requirements | One line each |
|---|---|---|
| **CRM** | 1–4 | Customers with history · leads with quantity, sizes, colours, deadline · five stages, a lost one needs a reason · a per-salesperson report with first-contact speed |
| **HR** | 5–8 | Employees with role, seniority, login · leave counted in working days · check-in and check-out · a weekly roster that refuses approved leave and double shifts |
| **HR + CRM** | 9–12 | A new lead goes only to someone rostered, checked in and not on leave · 100+ pieces goes only to a senior · fewest open leads wins, longest wait breaks the tie · uncontacted after 2 working hours it moves on · each salesperson sees won revenue against a monthly target |

**Seven module-wide rules** bind all of them (`instructions.md` §Every HR and CRM project): working days only (Fri/Sat
weekend) · Dhaka time · own records only, 404 otherwise · Bangla and English · only approved leave counts · one owner
and a next follow-up date · money in taka.

**Out of scope:** hiring, reviews, payroll, printing, point of sale, stock, online shop, accounting, commissions.

> Speaker: The point of this slide is the last group. Requirements 9–12 are the product; 1–8 are the evidence they
> read.

---

## Slide 4 — Requirement analysis → BRD

**`aidlc-docs/brd.md` — BMAD agent: Analyst.** 12 business requirements, 7 module-wide, 44 open questions raised.

| BR | Business need | Traces to |
|---|---|---|
| BR-1…BR-4 | Customers, leads, stages, the per-salesperson report | E01, E02, E05 |
| BR-5…BR-8 | Employees, leave, attendance, roster | E01, E03 |
| BR-9…BR-12 | Assignment, the waiting lead, the 2-hour clock, targets | E04, E05 |
| MR-1…MR-7 | The seven module-wide rules | proven inside the epic each governs |

**The analysis step that mattered:** the brief says "2 of them senior" and never defines *senior*. It says "a person in
two shifts at the same time" while the two shifts do not overlap. It names 100 pieces as a threshold and 100–500 as
typical — a threshold is not a bound.

**Every one of those was written down as a numbered question, not answered.** 90 rows in
`aidlc-docs/gap-register.md`.

> Speaker: Land the method here: the analyst's job was to find what the brief does not say, and to stop.

---

## Slide 5 — PRD

**`aidlc-docs/prd.md` — BMAD agent: PM.** 19 capabilities, an epic map, and one `You decide` item.

| Capability group | Capabilities |
|---|---|
| CRM | CAP-1 customers and history · CAP-2 lead capture · CAP-3 stages and the lost reason · CAP-4 the report |
| HR | CAP-5 employees, roles, seniority, sign-in · CAP-6 leave · CAP-7 attendance · CAP-8 roster and its two refusals |
| HR + CRM | CAP-9 eligibility · CAP-10 the seniority gate · CAP-11 ranking and tie-break · CAP-12 the waiting lead · CAP-13 the 2-hour clock · CAP-14 the per-minute job · CAP-15 scope and 404 · CAP-16 Bangla and English · CAP-17 notices · CAP-18 targets · CAP-19 history of key changes |

**The brief's one `You decide` item — decided, with its reason, in `aidlc-docs/srs.md` §11:**

> The monthly target counts **won leads**, not confirmed orders.
> 1. Requirement 12 says *won revenue*; the brief never says *confirmed orders*.
> 2. A confirmed order needs a table the brief does not name — there is no orders table and no order endpoint.
> 3. Point of sale, stock, accounting and commissions are explicitly out of scope; an order is the object those exist
>    to manage.

> Speaker: A trainer will ask "what did you decide and why". This is the answer, verbatim from the SRS.

---

## Slide 6 — SRS

**`aidlc-docs/srs.md` — BMAD agent: Architect.** 109 numbered clauses, each with a source and a verification method.

| § | Contents |
|---|---|
| 4–6 | Functional requirements for CRM, HR, and HR + CRM |
| 7 | The tech-spec elements: tables, endpoints, the background job, the key checks |
| 8 | The seven binding domain rules |
| 9 | The 12 build rules — hashed passwords, server-side validation, paging, UTC storage, no personal data in logs |
| 10 | Verification standards |
| 11 | The `You decide` choice and its reason |
| 13 | The traceability chain |

**Two design decisions the SRS had to make explicit:**

- **Store UTC, judge Dhaka (UTC+6).** A shift is a UTC instant, not a wall-clock definition. 10:00–16:00 Dhaka is
  04:00–10:00 UTC (`Common/WorkingHours.cs`, ADR 0016).
- **A record outside your scope answers 404, never 403.** A 403 reveals that the record exists. A role that may not
  call the route at all answers 403 — that reveals a route, which is public (ADR 0018 GR-015).

> Speaker: 404-vs-403 is a classic exam question. Give ADR 0018's two rows if asked.

---

## Slide 7 — Traceability

**Every business need traces to a test.** The chain is the deliverable, not the documents.

```mermaid
flowchart LR
    BR["Business need<br/>BR-9"] --> CAP["Capability<br/>CAP-9"]
    CAP --> SRS["Requirement<br/>SRS-016"]
    SRS --> ST["Story<br/>015"]
    ST --> AC["Acceptance criterion<br/>AC15.1 … AC15.7"]
    AC --> QA["QA checkpoint<br/>QA-77 … QA-83"]
    QA --> T["Test named<br/>after the criterion"]
```

**The counts, all cross-referenced in both directions:**

| Artifact | Count | Where |
|---|---|---|
| Business requirements | 12 + 7 module-wide | `aidlc-docs/brd.md` |
| Capabilities | 19 | `aidlc-docs/prd.md` |
| SRS clauses | 109 | `aidlc-docs/srs.md` |
| Epics | 5 | `aidlc-docs/epics.md` |
| User stories | 24 | `aidlc-docs/stories/` |
| Acceptance criteria | 141 | one per story criterion |
| QA checkpoints | 141 — QA-01…QA-141, one per criterion | `aidlc-docs/qa-checkpoints.md` |
| Decision records | 25 ADRs — the index marks 0011 superseded by 0014; its own status line still reads `Decided` | `docs/adr/` |
| Design diagrams | 5 | `aidlc-docs/inception/application-design/` |

**A checkpoint with no criterion behind it does not exist. A criterion with no checkpoint does not exist either.**

> Speaker: If asked "how do you know you tested the right thing" — the answer is that both directions are checked, not
> just one.

---

## Slide 8 — Solution approach

**The rule is the product.** Requirement 9 reads three things at once — the roster, the attendance, the approved leave
— and the open-lead count. So the build order is forced by the rules, not by convenience.

```mermaid
flowchart LR
    E1["E01<br/>Access, employees,<br/>customers<br/>stories 001-004"] --> E2["E02<br/>Leads and<br/>lifecycle<br/>005-009"]
    E1 --> E3["E03<br/>Shifts, roster,<br/>leave, attendance<br/>010-014"]
    E2 --> E4["E04<br/>Lead assignment<br/>015-021"]
    E3 --> E4
    E2 --> E5["E05<br/>Reports and<br/>targets<br/>022-024"]
    E4 --> E5
    E5 --> E6["Front end<br/>and browser tests"]
    E1 --> E6
    E2 --> E6
    E3 --> E6
    E4 --> E6

    style E4 fill:#1e3a8a,color:#fff
```

**E04 is the critical path.** The brief's demo needs stories 010, 012, 013, 015, 016, 018 and 021 together.

**Three design choices behind the split:**

1. **Ownership is by source subtree, not by story.** Four people in the same folder within the hour is a merge conflict
   in the middle of a business rule. Each person owns a vertical slice — data, rule, endpoint, test.
2. **Three seams, one direction each.** `POST /leads` stores the lead then calls the assignment service;
   `POST /attendance/check-in` writes attendance then calls the same service; the per-minute job calls it too. **There
   is no second implementation of the fewest-open rule anywhere** — one class, `AssignmentService`.
3. **The shared layer has exactly one owner.** The clock, the error shape, the scope filter and the working-day
   calendar are Tareq's.

> Speaker: The three-seam point is the strongest architecture answer in the deck. Say it slowly.

---

## Slide 9 — Planning: units, bolts, people

**24 stories, 5 epics, 6 units, 6 bolts, 4 people, one dependency order.** (`docs/work-distribution.md`)

| Dev | Level | Owns | Stories |
|---|---|---|---|
| **Tareq Haider** | Senior | E04 lead assignment · the shared `common/` layer · the method and the root tooling | 015–021 |
| **Kashfia** | Dev | E01 access, employees, customers · E02 lead lifecycle | 001–009 |
| **Rakibul** | Dev | E03 shifts, roster, leave, attendance · E05 reports and targets | 010–014, 022–024 |
| **Minhaz** | Trainee | the front end — the six surfaces · the browser tests | — |

**The bolt cycle — five stages, a human gate after every one** (`memory-bank/bolts/*/bolt.md`):

```mermaid
flowchart LR
    M["1 model<br/>no source code<br/>may be read"] --> D["2 design<br/>no source code<br/>may be read"]
    D --> A["3 adr<br/>zero or more"]
    A --> I["4 implement"]
    I --> T["5 test"]
    T --> G["bolt-complete<br/>hard gate"]
    M -.->|"human checkpoint"| D
    D -.->|"human checkpoint"| A
    I -.->|"human checkpoint"| T
    T -.->|"human checkpoint"| G
```

**Nobody auto-advances a stage.** A stage that runs straight into the next one has broken the method, and the artifact
trail shows it. No bolt is `complete`; every `bolt.md` still reads `status: in-progress`, `completed: null`.

> Speaker: If asked why a trainee owns the front end: it is the smallest, most self-contained piece, and the screens
> cannot be finished before the endpoints exist — so it is also the natural last unit.

---

## Slide 10 — Architecture: the whole picture

```mermaid
flowchart TB
    subgraph client["Client"]
        B["Browser<br/>Angular 22.3.4<br/>signals · httpResource · OnPush"]
    end

    subgraph edge["Edge — one origin, no CORS"]
        N["nginx 1.27<br/>serves the SPA<br/>proxies the API's root paths"]
    end

    subgraph api["Back end — one container"]
        R["REST API<br/>.NET 10 minimal API<br/>JWT from an HttpOnly cookie<br/>policy on every route"]
        S["Domain services<br/>eligibility · seniority gate<br/>ranking · tie-break<br/>roster refusals · notices"]
        J["Per-minute job<br/>BackgroundService<br/>PeriodicTimer, 60 s<br/>in-process"]
    end

    subgraph data["Data"]
        DB[("SQL Server 2022<br/>10 business tables in code<br/>12 EF Core migrations")]
    end

    B -->|"same origin, cookie credential"| N
    N -->|"/leads, /roster, /auth …"| R
    R --> S
    S --> DB
    J --> S
    J --> DB
```

**How the three parts talk.** The browser never calls the API on another origin: nginx serves the Angular build and
proxies the API's own root paths, so every request is same-origin and the cookie rides along automatically. Every
screen lives under `/app`, so a screen route can never collide with an API path.

**`docs/system-design.md` is not in the repository.** This diagram and slides 11–14 are written from `Program.cs`, the
endpoint files, `src/web/nginx.conf`, `docker-compose.yml` and the ADRs.

> Speaker: Say the single-origin decision out loud — it is why there is no CORS configuration and no token in
> JavaScript.

---

## Slide 11 — Architecture: back end

**One composition root, 15 mapped routes, four named policies.** (`src/api/SutoliTees/Program.cs`)

| Route | Policy (ADR 0013) |
|---|---|
| `POST /leads`, `GET /leads`, `PATCH /leads/{id}/stage` | owner · sales manager · salesperson |
| `POST /leave-requests`, `POST /attendance/check-in`, `POST /attendance/check-out`, `GET /roster` | all four roles |
| `POST /leave-requests/{id}/approve`, `POST /roster-entries`, `GET /reports/leads` | owner · sales manager |
| `GET /targets/me` | sales manager · salesperson |
| `GET /auth/me` | all four roles (ADR 0026) |
| `GET /health`, `POST /auth/login`, `POST /auth/logout` | anonymous — infrastructure |

- **Sign-in is connected** (ADR 0014 supersedes ADR 0011). `POST /auth/login` checks the password through ASP.NET Core
  Identity, issues a JWT and sets it in an HttpOnly, `SameSite=Strict` cookie; the bearer handler reads that cookie.
  The body answers the employee's id, name and role — **no token in the body**.
- **Every business route carries `.RequireAuthorization(...)`**; `RoutePolicies.cs` holds four named policies built from
  the brief's four role names.
- **The worker is in-process** (ADR 0022): a `BackgroundService` on a one-minute `PeriodicTimer`, registered outside
  the `Testing` environment. One `docker compose up` starts everything.
- **`TreatWarningsAsErrors` is on**, so a NuGet advisory becomes a build failure.

> Speaker: If asked why the JWT is not in the body: the browser has no reason to read it, and anything JavaScript can
> read, a cross-site script can steal.

---

## Slide 12 — Architecture: database

**SQL Server 2022 in a container, 12 EF Core migrations, UTC stored and Dhaka judged.**

- **Ten business tables exist in code:** `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`,
  `roster_entries`, `leave_requests`, `attendance`, `notifications`, `targets` — nine `DbSet`s plus
  `lead_owner_history`, which is mapped by `OwnershipChangeConfiguration` without a `DbSet`.
- **ADR 0015 and guard rule 1 name eleven**, adding `customer_notes`. **No `CustomerNote` entity, `DbSet`, configuration
  or migration exists.** That is an open discrepancy, not a claim — see slide 24.
- **Seven ASP.NET Identity tables** live in the same schema (`AspNetUsers` … `AspNetRoleClaims`).
- **Keys:** every primary key is a GUID except `lead_owner_history`, an append-only `int` sequence whose order *is* the
  key (ADR 0015).
- **Money is `decimal(18,2)`**, never a float; `targets` carries a unique index on `(employee_id, month)`.
- **The lead's two moments** are UTC `datetimeoffset` columns, `created_at` and `stage_changed_at` (ADR 0025). The
  month attribution reads `stage_changed_at`; the tie-break reads `created_at`.

> Speaker: If asked why SQL Server and not Postgres or SQLite: ADR 0008 and ADR 0010. The lock is a `SERIALIZABLE`
> transaction and SQL Server's range locks are what make the fewest-open rule provable under concurrency.

---

## Slide 13 — Architecture: front end

**Angular 22.3.4, seven routed screens, one origin, no token in JavaScript.** (`src/web/src/app/app.routes.ts`)

| Screen | Route | Requirement |
|---|---|---|
| Sign in | `/app/sign-in` | 5 — email address and password |
| Lead list, with the report inside it | `/app/leads` | 4 — paged, sortable, filterable |
| Lead detail and stage form | `/app/leads/:id` | 3 — stage, owner, history |
| Create a lead | `/app/leads/new` | 2 — pieces, sizes, colours, deadline |
| Weekly roster, with the add-entry form | `/app/roster` | 8 — the week, both refusals as errors |
| Check-in and check-out | `/app/attendance` | 7 |
| My monthly target | `/app/target` | 12 — own won revenue against own target, in taka |

- **The six surfaces** come from `aidlc-docs/inception/application-design/use-cases.md`; the report is a component
  inside the lead list, not a route of its own.
- **One HTTP seam.** `ApiClient` holds the ten paths plus `/health`, `/auth/login`, `/auth/logout` and `/auth/me`; every call sets
  `withCredentials: true` and sends no `Authorization` header.
- **Visibility is data, not logic.** `core/visibility.ts` holds ADR 0013's role-to-surface matrix; `surfaceGuard`
  sends a denied surface to the not-found screen. It is visibility only — the server checks every route.
- **A 401 from any call except `/auth/login` and `/auth/me` navigates to sign-in** (`sign-in-on-401.interceptor.ts`).
- **No storage, no token.** The role lives in an in-memory signal. A reload forgets it, so the shell asks `GET /auth/me`
  who the cookie names and the header shows `name, role` beside **Sign out** (ADR 0026).

> Speaker: The 404-not-403 point is worth ten seconds. The screen cannot leak what the server refused to confirm.

---

## Slide 14 — The key rule, end to end

**Requirement 9: a new lead goes only to a salesperson who is rostered for the current shift, checked in, and not on
approved leave.**

```mermaid
sequenceDiagram
    autonumber
    actor Staff as Staff member
    participant Browser as Browser
    participant API as API · POST /leads
    participant Svc as AssignmentService
    participant DB as SQL Server<br/>SERIALIZABLE
    participant Notice as notifications

    Staff->>Browser: Customer name, pieces, sizes, colours, deadline
    Browser->>API: POST /leads (cookie credential)
    API-->>Browser: 422 naming the bad fields · 403 if the role may not call it

    API->>Svc: CreateAndAssignAsync
    Note over Svc,DB: BEGIN TRANSACTION at SERIALIZABLE.<br/>One unit of work, nothing else.

    Svc->>DB: Write the lead with no owner (GR-043)
    Svc->>DB: Read eligibility — rostered now, checked in, no approved leave
    DB-->>Svc: Candidates and each one's open-lead count

    alt Pieces are 100 or more
        Svc->>Svc: Keep only senior salespeople
    else Under 100
        Svc->>Svc: Keep every eligible salesperson
    end

    alt At least one candidate remains
        Svc->>Svc: Fewest open leads wins; longest wait breaks the tie
        Svc->>DB: Set the owner, append a lead_owner_history row
        Note over Svc,DB: COMMIT
        Svc->>Notice: Tell the salesperson
    else Nobody eligible is checked in
        Svc->>DB: The lead stays with no owner — it waits
        Note over Svc,DB: COMMIT
        Svc->>Notice: Tell the sales manager
    end

    opt SQL Server picks this transaction as a deadlock victim (1205)
        Svc-->>API: Rolled back, nothing written
        API-->>Browser: 409 — the caller may retry
    end
```

**Five things worth saying out loud:**

1. **The transaction covers the whole decision and nothing else.** The notice is written *after* the commit — a notice
   that fails must never roll back an assignment that already succeeded.
2. **A lead of 100 or more goes *only* to a senior.** That is a filter, not a preference
   (`EligibilityQuery.SeniorThreshold = 100`).
3. **Checked out means away, even mid-shift.** There is no fallback to a checked-out person. The lead waits.
4. **Nobody eligible → 201, not 4xx.** The lead exists and the caller learns its id.
5. **The same path serves all three callers** — `POST /leads`, the check-in that releases waiting leads, and the
   per-minute job.

> Speaker: This is the slide the trainer will dwell on. Ten seconds on the lock, ten on the notice-after-commit
> ordering, then take questions.

---

## Slide 15 — AI-DLC and BMAD

**Two acts, one gate between them.** (`aidlc-docs/aidlc-state.md`, `aidlc-docs/audit.md`)

```mermaid
flowchart TB
    subgraph act1["Act 1 — BMad writes the business documents"]
        A1["A1 Bootstrap<br/>_bmad/, AGENTS.md"] --> A2["A2 Analysis<br/>brief and instructions ingested"]
        A2 --> A3["A3 Business documents<br/>BRD, personas, SRS, PRD, epics,<br/>24 stories, QA-01…141,<br/>5 design diagrams"]
        A3 --> A4["A4 Gap consolidation<br/>90 questions in one register"]
    end

    subgraph gate["Handoff gate"]
        G["Human rulings.<br/>No agent closes a question."]
    end

    subgraph act2["Act 2 — SpecsMD AI-DLC builds"]
        B1["B1 Inception<br/>memory-bank: 6 units, 6 bolts"] --> B2["B2 Construction<br/>model, design, adr,<br/>implement, test"]
        B2 --> B3["B3 Operations"]
    end

    A4 --> gate --> B1
```

**What each tool actually did:**

| | AI-DLC | BMAD |
|---|---|---|
| Owns | the stages, the approval gates, the state file, the audit log | the business documents, written by named agents |
| Produces | `aidlc-docs/aidlc-state.md`, `aidlc-docs/audit.md` | `brd.md` (Analyst), `prd.md` (PM), `srs.md` (Architect), `epics.md` and the stories (PO), `personas.md` (Analyst), `qa-checkpoints.md` (PO) |
| Human role | answers every `[Answer]:` line | rules every open question |

**The one rule the whole method rests on:** *transcribe, never re-decide.* A value is written only if the brief or
`instructions.md` states it, or a human rules it (`AGENTS.md` Policy).

> Speaker: Expect "so the AI wrote your documents?" The honest answer: the AI drafted them and raised 90 questions; a
> human answered 87 of them in full and 1 in part, in ruling sessions on 2026-12-22 and 2026-12-23. The AI chose nothing.

---

## Slide 16 — What the agents decided, and what was escalated

**87 of 90 gap rows are answered, 1 in part, 2 open — and every answer is a ruling on the record.**

| Session | Rows closed | Held in |
|---|---|---|
| 2026-12-22 — seven rulings | GR-001…004, GR-048, GR-072, GR-082 | ADR 0008–0011 |
| 2026-12-23 — the audit log's "third ruling session" | 70 rows — identity and scope, the calendar, the assignment engine, status codes, money, notices, the API surface, the seed and deployment | ADR 0012–0022 |
| 2026-12-23 — "a fourth ruling session" | 8 rows — the sign-in route, the credential, the deliverable paths | ADR 0023–0024 |
| 2026-12-23 — **agent, authorised** | the lead's two moment columns, the web-aligned shapes, the `notifications` and `targets` columns, the seed's values | **ADR 0025** |

**ADR 0025 is the exception, and it says so in its own header:** *decided by the agent under user authorisation
2026-12-23 (urgent demo)*. The user authorised the agent to decide the remaining blockers and to record each one — never
silently. It closed GR-054 in part and GR-079 in full.

**What was escalated instead of decided:** GR-080 (the submission deadline and the results date) and GR-088 (the seven
OKR target bands) are still `open`, by ruling. GR-010 (the lockout duration and the hashing algorithm's name) is
answered in part.

**The register's own status line:** *87 rows are answered, 1 is partially answered, 2 are `open`.*

> Speaker: This is the honesty slide of the method section. An agent-decided ADR is on the record with its
> authorisation; two questions were left open rather than guessed.

---

## Slide 17 — Guard rails

**`scripts/guard-scope.mjs` — a script that refuses drift from the brief, with no skip flag.**

| # | Rule | Refuses |
|---|---|---|
| 1 | Eleven tables, no twelfth | a `DbSet<T>` or `ToTable("…")` for anything else, including `orders` |
| 2 | Ten endpoints, no version prefix | a route the brief does not name, a method it does not give that route, `/v1/…` |
| 3 | Four roles, spelled as the brief spells them | `admin`, `supervisor`, `staff`, `viewer`, `editor`, `sales`, and `manager` — the brief says **sales manager** |
| 4 | Five lead stages | a sixth stage or a synonym |
| 5 | Dhaka time, UTC stored | `DateTime.Now`, `DateTimeOffset.Now`, any zone but `Asia/Dhaka` |
| 6 | Sign-in connected, every business route checked | a business route with no `.RequireAuthorization()`; only `/health`, `/auth/login` and `/auth/logout` are open |
| 7 | Never switch a rule off | `#pragma warning disable`, `<NoWarn>`, `eslint-disable`, `@ts-ignore`, `sonar.exclusions` — each only in the file type its tool reads |
| 8 | A gap row closes only with a ruling and a date | a new `GR-nnn` no section defines, and an `answered` row with no `YYYY-MM-DD` |

**It runs three places:** step 0 of the pre-commit hook, `make guard`, and the `scope` job of CI that gates `api` and
`web`.

**`--selftest` runs first, in CI, every time.** The script prints **26 cases** — 17 drift-beside-the-legal-line pairs,
2 that prove rule 7's file gate in both directions, and 7 that prove rule 6 after ADR 0014 and ADR 0026. Each case must still refuse
drift *and* still accept the legal line.

> Speaker: The strongest line here: *a guard that has stopped firing is worse than no guard.* The self-test's first run
> found five real defects in the guard itself.

---

## Slide 18 — Demo: the seeded accounts and data

**Every account signs in with its `@example.com` address and one shared demo password.**
(`src/api/SutoliTees/Data/Seed/Seeder.cs` — `DemoPassword = "Sutoli-Tees1!"`, a committed demo constant, not a secret.)

| Role | Name | Login | Seeded state |
|---|---|---|---|
| Owner | Tareq Rahman | `owner@example.com` | — |
| Sales manager | Rina Akter | `manager@example.com` | the one manager; every salesperson reports to her |
| Salesperson, senior | Karim Ahmed | `karim@example.com` | checked in when a shift is running |
| Salesperson, senior | Salma Akter | `salma@example.com` | **approved leave covering today, no check-in** — the ineligible senior |
| Salesperson | Rahim Uddin | `rahim@example.com` | checked in when a shift is running |
| Salesperson | Nabila Islam | `nabila@example.com` | checked in when a shift is running |
| Salesperson | Farhan Hossain | `farhan@example.com` | checked in when a shift is running |
| Operator ×6 | Jamal, Kamal, Sohel, Rubel, Hasan, Imran | `operator1@example.com` … `operator6@example.com` | three per shift, every working day of the week |

**Six seeded leads** (`Data/Seed/SeedLeads.cs`): Uttara Apparels 60 pieces (Karim, created more than two working hours
before seed time, so the per-minute job moves it) · Mirpur Prints 300 pieces (Karim — the seniority gate) · Gulshan
Garments 120, contacted (Rahim) · Dhanmondi Knitwear 80, quotation (Nabila) · Motijheel Textiles 150, won at
৳1,20,000.00 (Farhan) · Banani Fashions 40, lost, "Chose a cheaper printer" (Rahim).

**Five seeded targets** of ৳5,00,000.00 each, for the current Dhaka month.

> Speaker: The two seniors are the whole demo. Salma is on approved leave and not checked in; Karim is at work. That is
> the brief's story, pre-loaded.

---

## Slide 19 — Demo: the happy path, screen by screen

**The brief's own acceptance test.** Replay last month's story. The order matters: sign in as the **owner**, because the
lead list and the report are owner and sales manager surfaces only.

| # | Screen | What you click | What it proves |
|---|---|---|---|
| 1 | **Sign in** `/app/sign-in` | `owner@example.com` + the demo password | A hashed password, an HttpOnly cookie, and a role checked on the server. A wrong password and an unknown email show the same message. You land on the roster. |
| 2 | **Weekly roster** `/app/roster` | "Next week", "Previous week", "Week containing" | Both shifts as columns, every day of the week as a row. "Add to the roster" asks for an Employee ID, a Day and a Shift, and refuses a person on approved leave — an error, not a warning. |
| 3 | **Check-in and check-out** `/app/attendance` | "Check in" | A check-in needs a roster entry for a shift running *now*; a second check-in is 409. "Checked in:" and "Checked out:" show the Dhaka moments. |
| 4 | **Create a lead** `/app/leads/new` | Customer name, Pieces `300`, Sizes, Colours, Deadline → "Save the lead" | A 422 names the bad field. The lead is stored, then assigned inside the lock. |
| 5 | **Lead detail** `/app/leads/:id` | Read "The order" and "Who has had this lead" | The owner is the senior who is at work — not the one on leave. A waiting lead reads "Waiting for someone eligible to check in". |
| 6 | **Stage form** on the detail screen | "New stage" → contacted → "Move the lead" | `first_contacted_at` is set exactly once; "The lead was moved" appears. Choosing lost reveals "Reason it was lost"; choosing won reveals "Amount in taka". |
| 7 | **Lead list** `/app/leads` | "Customer name", "Stage", "Sort by", "Show leads", "Clear the search", "Previous page"/"Next page" | Paging, filtering and sorting; a lead with no owner shows the "Waiting" badge. |
| 8 | **The report** inside the lead list | "Month" | Won, open and lost per salesperson, and "How fast each lead was first contacted" — "Not contacted yet" for a lead still new. |
| 9 | **My monthly target** `/app/target` | sign in as `karim@example.com` | "Won revenue" against "Target" in taka, with "N% of the target reached". The owner has no target, so this screen is a salesperson's. |

**What the demo cannot show, honestly:** no leave screen, no notice screen, no customer screen, and no
edit of an existing lead's fields — those routes do not exist (ADR 0021 GR-066; ADR 0025). A reload keeps the caller
signed in — the shell re-reads `GET /auth/me` — but the target screen belongs to the sales manager and the salesperson,
so sign out and sign in as `karim@example.com`.

> Speaker: Minhaz drives, Rakibul narrates the API calls. Do not narrate the code. Narrate the rule. If the stack was
> started outside a shift, step 4's lead waits instead of being assigned — say so rather than restarting.

---

## Slide 20 — Deployment: Docker

**One command starts the product.** `docker compose up -d --wait`

```mermaid
flowchart LR
    U["docker compose<br/>up -d --wait"] --> DB[("db<br/>SQL Server 2022<br/>healthcheck on 1433")]
    DB -->|"service_healthy"| API["api<br/>.NET 10 runtime<br/>migrations + seed at start<br/>healthcheck on /health"]
    API -->|"service_healthy"| WEB["web<br/>nginx 1.27<br/>SPA + API proxy<br/>host 4200 → 80"]

    T["--profile test"] -.->|"make test"| T1["test<br/>xUnit, both projects, coverage"]
    T -.-> T2["web-test<br/>Karma + Chromium"]
    T -.-> T3["e2e<br/>Playwright"]
    S["--profile sonar"] -.->|"make sonar"| SQ["sonarqube<br/>community, port 9000"]
```

**Seven services, two profiles, eight Dockerfile stages** (`sdk`, `build`, `test`, `runtime`, `web-build`, `web`,
`web-test`, `e2e`). Test stages never ship in the product image.

**Why the test services sit behind a profile.** `up -d --wait` treats an exited container as a failure, so a one-shot
suite that ran and finished would break the single command §Build item 5 requires. `make test` passes the profile.

**The API's health check is not "the process started".** It is "the migrations have been applied and the seed has
landed" — the container is ready when `/health` answers `{"status":"ok"}`. The runtime image has no curl and no wget,
so the check opens a socket with bash's own `/dev/tcp`.

**The one required setting:** `Sutoli_Db_Container_Secret` in `.env`. Compose refuses to start without it; everything
else has a development default.

**Deployment target (ADR 0022):** a single Linux host, nginx terminating TLS in front of Kestrel. No CDN, no load
balancer.

> Speaker: If asked about rollback: the deployment plan is not written yet — that is on the hand-in list, and it is the
> honest gap on this slide.

---

## Slide 21 — Deployment: CI/CD

**A pipeline exists.** `.github/workflows/ci.yml` runs on every push and pull request to `main`.

```mermaid
flowchart LR
    P["push or PR<br/>to main"] --> SC["scope<br/>guard --selftest<br/>guard --all"]
    SC --> API["api<br/>dotnet format --verify-no-changes<br/>build --warnaserror<br/>dotnet test + coverage<br/>against a SQL Server service container"]
    SC --> WEB["web<br/>npm ci · lint<br/>test:coverage · build"]
    API --> E2E["e2e<br/>docker compose up -d --wait<br/>Playwright, chromium + phone"]
    WEB --> E2E
    API --> SON["sonar<br/>main only<br/>continue-on-error"]
    WEB --> SON
```

**Three deliberate choices:**

- **The `scope` job gates `api` and `web`.** A push is the only place guaranteed to catch a commit made on a machine
  where `make hooks` was never run.
- **The `api` job runs against a real SQL Server service container.** The lock tests must not be skipped in CI.
- **Sonar is `continue-on-error` and main-only.** It needs a token; a fork or a first push must not fail on a missing
  secret.

**Every job uploads its coverage report**, with `if-no-files-found: error`. The concurrency group cancels an in-flight
run for the same branch.

**Without `make`, `scripts/stack.mjs` is the same entry point:** `start`, `stop`, `restart`, `status`, `logs`, `reset`,
`test`. The `Makefile` targets only forward to it.

> Speaker: Be precise here. The pipeline is committed and its jobs are readable; **no run result is claimed**, because
> no agent has run it.

---

## Slide 22 — Tests and verification

**Four layers, one command — and no run result we can claim.** (`make test` runs the unit and API suites, the web
suite, then starts the stack and runs the browser flows.)

| Layer | Where | Written on disk | Last recorded result |
|---|---|---|---|
| Unit | `src/tests/SutoliTees.Tests` | 17 files, 70 `[Fact]`/`[Theory]` | bolt 001's local run: **31 passed**; bolt 002 pass 1: **39 / 39 passed** |
| API | `src/tests/SutoliTees.Api.Tests` | 32 files, 106 test attributes — 97 `[Fact]`/`[Theory]` plus 9 `[SqlServerFact]`/`[SqlServerTheory]` | bolt 001: 3 passed, 2 skipped, 2 failed (the scaffold's docs tests) · bolt 002 pass 1: 6 passed, 5 skipped, 2 failed |
| Front end | `src/web/src/app` | 14 spec files | **not run by any agent** |
| Browser | `e2e/tests/smoke.spec.ts` | 3 tests | **not run by any agent** |

**Three honest caveats:**

- **Bolts 003, 004 and 005 say "written, not run by the agent"** in their own test reports. Bolt 006's implement stage
  is `Next` and its test stage `Not started`.
- **SQL Server tests skip when `ConnectionStrings__Sutoli` is unset.** A green local run with skips proves nothing; CI
  runs them against a service container.
- **`OpenApiDocumentTests` cannot pass until `docs/api/openapi.yaml` exists.** That file is not committed.

**The standard every test must meet:** a test that would still pass if the business rule were deleted is a test to
delete. Bolt 002 mutation-checked its own tests — with the scope filter removed, three criteria failed; with the
quantity and deadline checks removed, two failed. Then the files were restored and compared byte for byte.

**Coverage:** API 80% and web 65% are the brief's *For example* figures — targets, not measurements (ADR 0022 GR-076).
**No coverage report exists in the repository.**

> Speaker: "Skipped is not passed" is the line to repeat. And say the second line too: we are not claiming a green
> suite, because nobody has run it end to end.

---

## Slide 23 — Security

| Rule | How it is met |
|---|---|
| Passwords stored hashed | ASP.NET Core Identity; minimum 10 characters, upper, lower, digit, non-alphanumeric; unique email; lockout after 5 failed attempts |
| Every route checked on the server | `UseAuthentication()` and `UseAuthorization()` in the pipeline; `.RequireAuthorization(...)` on every business route. Only `/health`, `/auth/login` and `/auth/logout` are open. Guard rule 6 refuses a route without one. |
| Each role allowed only its own actions | ADR 0013's 40-cell matrix. 22 cells come from the personas and the use-case tables; **18 were put to a human as separate use cases and all 18 were approved.** |
| No token in JavaScript | The JWT rides in an HttpOnly, `SameSite=Strict` cookie; `Secure` on the deployed host where nginx terminates TLS. No `Authorization` header path is added. |
| Out-of-scope record | 404, indistinguishable in status and body from a record that does not exist |
| Role may not call the route | 403 — reveals a route, which is public; never reveals a record |
| Bad input | 422 naming the fields, in the `ApiErrorField` shape the whole API uses |
| Duplicate or conflicting submission | 409 — distinct from 422: 422 could never be valid, 409 was valid and the server already has it |
| Logs | never passwords, tokens or personal data — the per-minute job logs the exception type only; key changes kept in `lead_owner_history` |
| Secrets | `.env` gitignored, `.env.example` committed, compose refuses to start without the database secret |
| Dependencies | `TreatWarningsAsErrors` turns a NuGet advisory into a build failure; both lock files committed |
| Linter | never switched off — guard rule 7 refuses `#pragma warning disable`, `<NoWarn>`, `eslint-disable`, `@ts-ignore` |

> Speaker: The 18-ruled-cells line is the honest one. The matrix is not the brief's; it is a human ruling, and the ADR
> says which cells are which.

---

## Slide 24 — State of the build: not built, not verified

**Missing deliverables** — all on the hand-in list, none blocked by a rule:

`README.md` · `docs/api/openapi.yaml` · the six manual QA files under `aidlc-docs/construction/qa/` · this deck as
a PDF · the `SUBMISSION.md` checklist ticks.

**Written since this deck was last edited:** `aidlc-docs/operations/deployment-plan.md` and the Bruno collection in
`docs/api/bruno/` (26 requests, three environments). Neither has been run against a live API yet.

**One deliverable the paper asks for and a ruling waived.** `instructions.md` §Plan before code item 2 asks for `.xlsx`
twins of the business documents. ADR 0024 (GR-084) ruled them not mandatory and none is produced — a deliberate ruling,
not an omission. `aidlc-docs/requirements.md` is also absent; the brief is ingested at `aidlc-docs/notes/` instead.

**Not verified — no agent has run a build, a test suite, a linter or a coverage run:**

- Bolts 003, 004 and 005: tests **written, not run**. Bolt 006: implement stage `Next`, test stage `Not started`.
- The browser suite on disk is `smoke.spec.ts` only — 3 tests. The CRM and HR browser suites are deleted in the
  working tree and not replaced.
- No coverage report exists anywhere in the repository.
- No CI run result is claimed.

**Two discrepancies we are not hiding:**

1. **Ten tables in code, eleven in the ruling.** ADR 0015 and guard rule 1 name `customer_notes`; no entity, `DbSet`,
   configuration or migration creates it.
2. **The e2e stage pinned the wrong Playwright image** — `v1.49.0-noble` against `e2e/package.json`'s
   `@playwright/test` 1.66.1. The tag is now `v1.66.1-noble`; the `e2e` image has not been built since the change,
   so the fix is unverified.

**Stale documents:** `AGENTS.md` §Known pitfalls and the compose `api` comment still say sign-in is not connected;
`aidlc-docs/aidlc-state.md` was last updated 2026-12-22.

**Still open, by ruling:** GR-080 (the submission deadline and the results date) · GR-088 (the OKR target bands) ·
GR-010 in part (the lockout duration and the hashing algorithm's name) · the 16:00 Dhaka shift boundary · the
notification read path, which has no route and no screen.

> Speaker: Say this before the demo, not after. A trainer who discovers it in Q&A stops trusting the rest.

---

## Slide 25 — Close

**One rule, proved end to end:** a lead never sits with someone who is not at work.

**What we would want a reviewer to take away:**

1. The brief left 90 questions open. 87 were answered by a human, 1 in part; the two that remain block no code.
   One further record — ADR 0025 — was decided by the agent under written authorisation, and says so.
2. Every business need traces to a test, in both directions. 141 criteria, 141 checkpoints.
3. The key rule runs inside one `SERIALIZABLE` transaction, from three callers, with no second implementation.
4. A script refuses drift from the brief and has no skip flag — and a 21-case self-test proves the script still works.
5. `docker compose up` starts the product, and CI runs the same gate the pre-commit hook does.

**Repo:** <https://github.com/TareqHaider93/Sutoli_Tees>

> Speaker: Close on the repo link and the one sentence. Then take questions.

---

# Q&A pack

Answers are drawn from the ADRs, the gap register and the code. Where an answer is a human ruling rather than a
statement in the brief, that is said. Where something is not built or not verified, that is said too.

## The rule and the lock

**Q1. How do you stop a lead going to someone on leave?**
`AtWorkRule.IsAtWorkAsync` is the single "at work" decision and it reads three things at once: a roster entry for a
shift whose interval contains now, an open attendance record, and the absence of an *approved* leave covering today.
All three must hold. Only `approved` leave makes a person absent; pending, refused and cancelled never do. A
checked-out salesperson counts as away even mid-shift, and there is no fallback to them. ADR 0005, ADR 0017.

**Q2. Two leads arrive at the same instant. Who gets what?**
Both run the same `SERIALIZABLE` transaction, so one completes before the other starts. The second reads the open-lead
count *after* the first has written its owner, so the fewest-open rule holds. The transaction covers the whole decision
— write the lead, read eligibility, count, rank, set the owner, append the history row — and nothing else. SQL Server
may pick one transaction as a deadlock victim (error 1205); that rolls back, writes nothing and answers 409 so the
caller may retry. ADR 0010.

**Q3. Why SERIALIZABLE and not a row lock or an application lock?**
A row lock on the leads you can see does not protect the decision — the race is over the *count* across rows that do
not exist yet. SERIALIZABLE takes range locks, which is what makes the count stable. An application lock would not
survive two API instances. ADR 0010 records the alternatives and why they were rejected.

**Q4. Can the lock be proved?**
Only against real SQL Server. SQLite serialises writes at the file level, so a concurrency test on SQLite passes
whether or not the isolation level is raised — it would pass with no lock at all. `SqlServerApiFactory` skips unless
`ConnectionStrings__Sutoli` is set, so a green local run with skips proves nothing. CI runs it against a SQL Server
service container, and the test must fail when the isolation level is dropped.

**Q5. What happens at exactly 16:00, when one shift ends and the next begins?**
Which shift is "current" at a boundary instant is not stated anywhere, and no ruling covers it. ADR 0025 records the
half-open interval `start_at <= t < end_at` as the implementation's proposal, still open. We would not invent a
tie-break.

**Q6. A lead is never contacted. How many times does it move?**
Without limit. Every 2 working hours, for as long as it stays uncontacted. A cap would invent a number the brief does
not supply and would create a state — "a lead nobody will take" — with no rule behind it. The cost is that
`lead_owner_history` and `notifications` grow without bound for an abandoned lead. Retention is ruled as *kept
forever*; that is a deliberate acceptance, not an oversight. ADR 0017 GR-038, ADR 0020 GR-062.

**Q7. What if the next eligible salesperson is also unavailable?**
The lead goes back to waiting with no owner and the manager is told — exactly as requirement 10 already does for a new
lead. It is never handed to an ineligible person, and it does not bounce back to the person who just lost it.
ADR 0017 GR-037.

**Q8. Does approving leave reassign that person's open leads?**
No. They keep their leads and keep working them. The eligibility query simply stops picking them for new leads while
the approved leave covers today. Approval touches `leave_requests` alone. ADR 0017 GR-040.

**Q9. Why does the 2-hour clock start at assignment and not at creation?**
A lead waiting for an eligible salesperson consumes nobody's two hours. The deadline is a property of the assignment,
not of the lead, so the job reads the `changed_at` of the last history row for the current owner. A lead that waited an
hour arrives with its full two hours. ADR 0017 GR-036; `WorkClock.DueAt`.

**Q10. What counts as an "open" lead for the fewest-open count?**
`new`, `contacted` or `quotation` — `Stages.Open`. Closed is `won` or `lost`. One definition is read by three things —
the count, the one-owner check, and the per-minute job's scan — so they cannot drift apart. The count has no date
limit: a month boundary would drop leads the salesperson still holds. ADR 0017 GR-035, GR-041.

**Q11. What breaks the tie when two salespeople have the same number of open leads?**
The one who has waited longest since their last lead, measured from the `created_at` of the lead they most recently
received. A salesperson who has never held a lead is treated as having waited longer than anyone, so a new salesperson
is picked first on a tie. Employee id breaks the last tie so the order is deterministic. ADR 0017 GR-039; `Ranking`.

## Scope, 404 and the API surface

**Q12. Why 404 and not 403 for another person's record?**
`instructions.md` §Every HR and CRM item 3 says 404 outright. A 403 reveals that the record exists. The two cases are
distinct: 404 when the role may call the route but the record is out of scope, 403 when the role may not call the route
at all. 403 reveals a *route*, which is public. ADR 0018 GR-015.

**Q13. How does the scope rule actually work?**
`ScopeQueries.VisibleTo` has three branches: the owner sees every record, a sales manager sees their team through
`employees.manager_employee_id`, and everyone else sees their own. The filter is applied in the query, so an
out-of-scope record is simply not there. ADR 0003, ADR 0012.

**Q14. What is the difference between 422 and 409?**
422 means the input could never be valid — a roster entry for a person on approved leave (`on_approved_leave`), a second
entry for one person on one day (`already_rostered_that_day`), a missing field (`required`), a value outside the
allowed set (`out_of_range`). 409 means it was valid and the server already has it — a second check-in when already
checked in, or a deadlock victim. Both carry the field name and a code. ADR 0018 GR-045, GR-052.

**Q15. Why can a lead not move backwards?**
Forward only, and `won`/`lost` are terminal, with no exceptions. This also closes a real gap: a lead can only reach
`quotation` through `contacted`, so `first_contacted_at` is always set and the per-minute job always has a measure. The
ruling rewrote a committed test that moved `lost → quotation`. ADR 0021 GR-087.

**Q16. Why no customer endpoint and no customer screen?**
Requirement 1 asks for customer history; no requirement gives a customer a screen, a login or an endpoint. The history
is read from the lead screens. Adding a customer endpoint would be a route the brief does not name, and guard rule 2
refuses it. ADR 0021 GR-065, GR-066.

**Q17. `GET /leads` is not one of the ten endpoints the brief names. Why does it exist?**
It is the paged read the lead list and the lead detail both need; guard rule 2 allows it explicitly as a paged read.
Its policy — owner, sales manager, salesperson — is an implementation decision, not a cell of ADR 0013's matrix, which
covers only the ten endpoints the brief names. The front end shows the list to the owner and the sales manager only.

**Q18. How does Bangla work, from saving to printing?**
Every free-text field accepts Bangla and English. Search matches case-insensitively with the collation bolt 002 chose
(`Latin1_General_100_CI_AS`, with `Bengali_100_CI_AS` as the fallback if the SQL Server test fails). Printing is the
browser's print of a page — no server-side document is generated. `InvariantGlobalization` is off, because invariant
culture would break the comparisons. The *interface* is English only for now; the bilingual UI is deferred, not
designed. ADR 0021 GR-068, GR-069.

**Q19. Where does the money live?**
`decimal(18,2)`, never a float, with banker's rounding. Displayed with the `৳` symbol — `৳5,00,000.00`, not `BDT`, by
the client's `taka` pipe; the API sends plain decimal text with an invariant dot. A lead's `amount` is nullable while
it is open and must be present before the stage becomes `won`; a move to `won` with no amount is 422 naming `amount`.
ADR 0019 GR-056, GR-057, GR-058; ADR 0025.

## Sign-in, the cookie and the session

**Q20. Why a cookie and no token in JavaScript?**
ADR 0023 GR-090. `POST /auth/login` sets the JWT in an HttpOnly, `SameSite=Strict` cookie; the bearer handler reads it
through `OnMessageReceived`, and no `Authorization` header path is added. Because the front end and the API are one
origin behind nginx, the browser attaches the cookie automatically and there is no CORS to configure. Anything
JavaScript can read, a cross-site script can steal — an HttpOnly cookie cannot be read at all. `Secure` is set on the
deployed host where nginx terminates TLS, and off for local HTTP runs.

**Q21. Why is the session in memory only, with no storage?**
Because there is no token to store. The cookie is unreadable from JavaScript, and `localStorage` and `sessionStorage`
were rejected. So `SessionService` holds a signal with the employee's id, name and role, purely so the visibility guard
can hide a surface the role may not open. **The server stays the authority on every call.** A reload forgets the role,
so the shell asks `GET /auth/me` who the cookie names (ADR 0026); a 401 there is the ordinary signed-out state and does
not redirect.

**Q22. How does sign-out work?**
`POST /auth/logout` — added by ADR 0026, admitted by guard rule 2 at its source with a self-test case. The server
clears the cookie with the flags it was set with, because an HttpOnly cookie cannot be deleted from JavaScript, and it
answers 204 whether or not anyone was signed in. The header shows `name, role` and a **Sign out** button. The JWT is
stateless, so sign-out clears the cookie and does not revoke a copy of the token — it stays valid until its 60 minutes
run out.

**Q23. What does a wrong password look like?**
The same 401 body as an unknown email. The sign-in screen shows one message for both, never "unknown email". A locked
account answers the same way. ADR 0023; `AuthEndpoints`.

**Q24. What does the login response contain?**
The employee's id, name and role — and no token. The role is read from the stored employee record, not from a claim the
caller could shape.

## The eleven tables

**Q25. The brief says ten tables. Why does the ruling say eleven?**
ADR 0015 added `customer_notes` by human ruling, because requirement 1 asks for customer history without saying what it
contains, and the alternative was a customer screen backed by invented endpoints. The guard's table list was changed at
its source in a commit of its own, not by adding an exception.

**Q26. And does the eleventh table exist in the code?**
**No.** The code declares ten business tables — nine `DbSet`s plus `lead_owner_history`, which is mapped by
configuration — and no migration creates `customer_notes`. That is a real discrepancy between the ruling and the build,
and it is on slide 24 rather than hidden. Seven ASP.NET Identity tables sit in the same schema on top of the ten.

**Q27. Why is `lead_owner_history`'s key an int when every other key is a GUID?**
A GUID primary key stops an id leaking row counts. A history row is append-only, is never addressed by a URL, and is
read only through its lead — the argument does not reach it. Its order *is* the key: the sequence is what makes
"history reads oldest first" true without a second column. ADR 0015, amended.

## Method, agents and the guard

**Q28. What did AI-DLC actually give you?**
The stages, the approval gates, the state file and the append-only audit log. It is what stopped code being written
before the plan and design were approved. BMAD then wrote the business documents through named agents — Analyst,
Architect, PM, PO — each document carrying its agent's name on line 3.

**Q29. Did the AI write your requirements?**
It drafted them and raised 90 questions. A human answered 87 of them in full and 1 in part, in ruling sessions on
2026-12-22 and 2026-12-23, each ruling recorded in an ADR with what it rejected and why. One further record, ADR 0025,
was decided by the agent under the user's written authorisation for the demo, and its header says exactly that. The
governing rule is *transcribe, never re-decide*.

**Q30. Why 25 ADRs?**
Because the brief leaves a lot unsaid and each ruling needs a record. ADR 0001–0007 transcribe rules the brief already
states. ADR 0008–0011 record the 2026-12-22 rulings — stack, layout, the lock, the auth deferral. ADR 0012–0024 record
the 2026-12-23 sessions — the role matrix, the calendar, the assignment engine, the status codes, money, notices, the
API surface, the seed and deployment, the sign-in route, the deliverable paths. ADR 0025 records the agent-decided
remainder. ADR 0011 is superseded by ADR 0014. Each names its source, its decision, its consequences, and what it left
open.

**Q31. What stops an agent inventing a value?**
Three things. The policy in `AGENTS.md`. The gap register, where a question is a numbered row that only a human closes.
And `scripts/guard-scope.mjs`, which refuses a commit whose staged lines contradict the brief or a ruling — a twelfth
table, an eleventh endpoint, a fifth role, a sixth stage, wall-clock `now`, a disabled linter rule, a gap row closed
without a ruling and a date. It has no skip flag.

**Q32. How do you know the guard still works?**
`--selftest` runs first in CI and proves each rule still refuses drift and still accepts the legal line. The script
prints 21 cases: 15 drift-beside-the-legal-line pairs, 2 that prove rule 7's file gate in both directions, and 4 that
prove rule 6 after ADR 0014. Its first run found five real defects in the guard itself. **A guard that has stopped
firing is worse than no guard** — it teaches the team that drift is safe.

**Q33. What does the guard not catch?**
A developer who writes `if (lead.Quantity >= 100)` without having read that the brief says 100, or who picks 409 for a
case the brief left open. A script can catch a twelfth table and a fifth role. It cannot catch a plausible guess about
a threshold. That is what the human gate at every bolt stage is for — and why no stage auto-advances.

**Q34. Is the guard a substitute for review?**
No, and it is not meant to be. It narrows the surface. Reading is still the job. The guard checks scope, not shape — a
front-end commit can pass it while inventing every field name in a contracts file, which is why contract changes are
checked against the ADRs by hand.

## Testing, seed and deployment

**Q35. What is your coverage?**
The targets are API 80% and web 65%, and they are illustrative, not gates — they appear in a *For example* line in
`instructions.md` §Test item 8, and ADR 0022 ruled that no CI step fails on them. **No coverage report exists in the
repository**, so we quote no measurement. The meaningful claim is per-rule: bolt 002's new code was at 100% of lines in
its local run, and every check has a test named after its criterion.

**Q36. Have the tests been run?**
Partly, and not by us. Bolt 001's report records a local run — 31 unit tests passed, 3 API tests passed, 2 skipped,
2 failed on the scaffold's docs tests. Bolt 002's pass 1 records 39/39 unit and 6 API passed. Bolts 003, 004 and 005 say
**written, not run by the agent**. Bolt 006 has not started its implement stage. No front-end or browser suite has been
run. We are not claiming a green suite.

**Q37. Why do some tests skip?**
They need real SQL Server — the lock, the per-minute job, the Bangla collation. `SqlServerApiFactory` skips unless
`ConnectionStrings__Sutoli` is set. Skipped is not passed. CI runs them against a SQL Server service container, and
`make test-api` inside compose sets the connection string.

**Q38. Which test cannot pass today?**
`OpenApiDocumentTests` reads `docs/api/openapi.yaml`, which is not committed. `make openapi` regenerates it from the
running application. It is on the hand-in list.

**Q39. What happened to the browser tests?**
The front end was rebuilt against the real API shapes, and the CRM and HR browser suites — which stubbed the API with
`page.route` — were deleted in the working tree. What remains on disk is `smoke.spec.ts` with three tests: the front end
is served on the same origin as the API, `/health` answers 200 through nginx, and an unknown screen route reads "This
page does not exist". Replacing the deleted suites is outstanding work.

**Q40. What is the seed, and is it real data?**
Fictional, and shaped to replay the demo: one owner, one sales manager, five salespeople with two seniors, six operators
split three and three across the two shifts, a Sunday–Thursday roster for the current Dhaka week, one approved leave
for a senior salesperson who is not checked in, open check-ins for the at-work salespeople, six leads covering every
stage, and five targets of ৳5,00,000. Every account uses an `example.com` address and one shared demo password held as a
constant in the seed. Every step checks before inserting, so a repeated run adds nothing. ADR 0022 GR-024…GR-026,
GR-078; ADR 0025.

**Q41. What if the demo runs outside a shift?**
The seed checks the salespeople in only when a shift is running at seed time. Outside 10:00–22:00 Dhaka, or on Friday or
Saturday, nobody is eligible, so a new lead waits with no owner and the manager is told. That is the rule working, not
a bug — but it will not replay the brief's story, so start the stack inside a shift.

**Q42. Why is the worker in-process and not its own container?**
`instructions.md` §Build item 5 says "any worker", which allows either. An in-process `BackgroundService` on a
`PeriodicTimer` keeps everything under one `docker compose up` and removes a container that would need its own health
check and its own deploy step. ADR 0022 GR-008, GR-009.

**Q43. How do you deploy, and how do you roll back?**
The compose stack on a single Linux host with nginx terminating TLS. **The deployment plan is not written yet** — it is
on the hand-in list, and release, rollback, backup, monitoring and training are all sections it has to cover. That is
the honest gap.

**Q44. How are secrets handled?**
`.env` is gitignored, `.env.example` is committed with every setting, and compose refuses to start until
`Sutoli_Db_Container_Secret` is set — no password is stored in the repository. The pre-commit hook refuses a staged
secret and refuses a staged `.env` at all. Old commits are scanned too.

**Q45. What happens if the per-minute job runs twice, or misses a run?**
All three duties are idempotent per run. A person already `out` is not written again, a lead already past its deadline
is not moved twice, and a follow-up is noticed once per lead-date pair. A missed or repeated run cannot produce a second
row or an error. ADR 0016 GR-033, ADR 0020.

## Scope and judgement

**Q46. What did you deliberately not build?**
No customer screen, no employee endpoint, no notification endpoint, no owner override, no refuse or cancel leave route,
no mobile app, no orders table. Each is either a route the brief does not name — which guard rule 2
refuses — or scope the brief puts out of scope. The brief's §Not in this project list is unchanged: hiring, performance
reviews, payroll, printing work, point of sale, stock, online shop, accounting and commissions.

**Q47. What is still open in the gap register?**
Two rows, both left open by ruling: GR-080 (the submission deadline and the results date) and GR-088 (the seven OKR
target bands in `prd.md` §8). GR-010 is answered in part — the token lifetime is the committed 60 minutes, but the
lockout duration and the hashing algorithm's name are not ruled. The 16:00 Dhaka shift boundary and the notification
read path are open in ADR 0025's "Left open".

**Q48. What would you do differently?**
Write the browser suites against the real API from the start. The screens were built against assumed contracts, the
suites that stubbed the API were deleted when the real shapes landed, and the replacement is still outstanding. Second:
keep `aidlc-docs/aidlc-state.md` current — it was last updated 2026-12-22 and now understates the build.

---

## Sources

Every claim above is drawn from a file in the repository. Nothing here is invented.

| Claim | Source |
|---|---|
| The brief, 12 requirements, tech specs, demo | `project-2-sutoli-tees.md` |
| The module ruleset, the 20-minute slot, the hand-in list | `instructions.md` |
| BRD, PRD, SRS, personas, epics, stories, QA | `aidlc-docs/brd.md`, `prd.md`, `srs.md`, `personas.md`, `epics.md`, `stories/`, `qa-checkpoints.md` |
| 90 questions; 87 answered, 1 in part, 2 open | `aidlc-docs/gap-register.md` |
| The rulings and what each rejected | `docs/adr/0001` … `docs/adr/0025`, `docs/adr/README.md` |
| Architecture, ERD, sequence, use cases, UML | `aidlc-docs/inception/application-design/` |
| The eight guard rules and the 21-case self-test | `docs/guard-rails.md`, `scripts/guard-scope.mjs` |
| Team split, dependency order, ownership | `docs/work-distribution.md`, `memory-bank/project/team.md` |
| Bolt status and recorded test results | `memory-bank/bolts/*/bolt.md`, `memory-bank/bolts/*/ddd-03-test-report.md` |
| Routes, policies, the cookie, the lock, the job | `src/api/SutoliTees/Program.cs`, `Endpoints/`, `Auth/`, `Domain/`, `Jobs/` |
| Seed accounts, password, leads, targets | `src/api/SutoliTees/Data/Seed/` |
| Screens, routes, visibility, the session | `src/web/src/app/app.routes.ts`, `core/`, `features/` |
| Compose, Dockerfile stages, CI jobs, stack command | `docker-compose.yml`, `Dockerfile`, `.github/workflows/ci.yml`, `Makefile`, `scripts/stack.mjs` |
| Method state and the append-only log | `aidlc-docs/aidlc-state.md`, `aidlc-docs/audit.md` |
