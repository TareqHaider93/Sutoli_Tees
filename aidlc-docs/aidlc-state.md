# AI-DLC state — Sutoli_Tees

Last updated: 2026-12-24

**Human rulings were given on 2026-12-22 and 2026-12-23** and are recorded in the documents that own them:
`docs/adr/0008` … `docs/adr/0026`, `aidlc-docs/srs.md` §11 and §12, `aidlc-docs/brd.md` §6 and §7,
`aidlc-docs/personas.md` §9 and `aidlc-docs/gap-register.md`. **87 of the 90 rows of the gap register are answered,
1 is answered in part (GR-010) and 2 are open (GR-080, GR-088).**
`aidlc-docs/a2-answers.md` is still absent and no agent may create it.

---

## Where we are

| Act | Phase | Status |
|---|---|---|
| 1 — BMad | A1 Bootstrap | ✅ done — `_bmad/` installed, `AGENTS.md` written, `core.output_folder` points at `aidlc-docs/` |
| 1 — BMad | A2 Analysis | ✅ done — the brief and `instructions.md` ingested into `aidlc-docs/notes/` |
| 1 — BMad | A3 Business documents | ✅ written — BRD, personas, SRS, PRD, epics, 24 stories, QA-01 … QA-141, 26 ADRs and 5 design diagrams. No `.xlsx` twins: GR-084 ruled them not required. |
| 1 — BMad | A4 Gap consolidation | ✅ done — `aidlc-docs/gap-register.md`, 90 questions, 87 answered, 1 in part, 2 open |
| — | Handoff gate | ✅ **approved by a human on 2026-12-24** — the last of the four conditions. Recorded in `aidlc-docs/audit.md`; row 0.9 of `docs/work-distribution.md` is closed. Construction had already begun under the 2026-12-23 authorisation — see "The gate and the code" below. |
| 2 — Construction | B1 Inception | ✅ scaffold written 2026-12-22; design documents written since |
| 2 — Construction | B2 Construction | 🔶 in progress — all six bolts are `status: in-progress` and all six units read `in-progress`; code exists in `src/api`, `src/web`, `src/tests` and `e2e`. **No bolt is `completed`**, because no bolt's test suite has been run to a pass and `bolt-complete.cjs` has not been run for any of them. |
| 2 — Construction | B3 Operations | 🔶 started — `aidlc-docs/operations/deployment-plan.md` exists; nothing else |

`instructions.md` §Plan before code: "Code starts after the plan and design are approved."

### The gate and the code

**The human approved the plan and design on 2026-12-24.** The gate is closed; the record is the 2026-12-24 entry in
`aidlc-docs/audit.md`, which lists the evidence checked and what the approval does not cover.

**The order of events is not rewritten.** Construction began before that approval, and the log says so where it
happened:

- `aidlc-docs/audit.md:371` — "Check the handoff gate. Act 2 may not start until the plan and design are approved",
  followed by "Until step 4 passes, no code may be written."
- `aidlc-docs/audit.md:436` — "Construction may start; the sign-in connecting commit is unblocked", written after the
  2026-12-23 rulings closed the rows that blocked it.
- `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md` — decided **by the agent under the user's authorisation of
  2026-12-23** (urgent demo), which was the only authorisation on record for writing code past the gate until the
  approval of 2026-12-24.

The approval covers the plan and the design. It does not close GR-080 or GR-088, lifts no `Blocked:` marker, and does
not certify the code — no build, test or lint run was made for it.

---

## Artifacts that exist

Verified on disk 2026-12-24. Every path below was read or listed.

### Source of truth (read-only)

- `project-2-sutoli-tees.md` — the brief. 12 requirements, the tech-spec table, the `You decide` item, the non-goals, the demo scenario.
- `instructions.md` — the module ruleset. Before you start, Plan before code, Build, Every HR and CRM project, Test, Deploy, Code and Git, Present, Hand in.

### Policy and tooling

- `AGENTS.md` — the policy block, the file map, the running-and-verifying section, the conventions and the known pitfalls.
- `_bmad/config.toml` — `project_name = "Sutoli_Tees"`, `output_folder = "{project-root}/aidlc-docs"`, `repo_topology = "monorepo"`. Ratified by GR-083.
- `_bmad/scripts/` — 12 Python scripts, each with a PEP-723 header; they need `uv run`, not plain `python`.
- `_bmad/method/scripts/` — `frontmatter.py`, `spec_lint.py`, `tickets.py`.
- `_bmad-output/` — empty directory left over from before the repoint. GR-083 ratified the repoint; the directory is not used.
- `scripts/guard-scope.mjs` — ten rules, no skip flag, `--selftest` runs first in CI.
- `scripts/stack.mjs` — one command to start, stop, reset and inspect the stack.

### Analysis

- `aidlc-docs/notes/project-2-sutoli-tees.md` — the ingested brief.
- `aidlc-docs/notes/instructions.md` — the ingested module ruleset.

### Business documents

- `aidlc-docs/brd.md` — `BMAD agent: Analyst`. BR-1 … BR-12, MR-1 … MR-7, the traceability chain, §6 the decided `You decide` item, §7 OQ-1 … OQ-44 — **43 answered, OQ-41 blank**.
- `aidlc-docs/personas.md` — `BMAD agent: Analyst`. Five personas, each with a "cannot" table traced to its source; §9 OQ-45 … OQ-52 — **all 8 answered**.
- `aidlc-docs/srs.md` — `BMAD agent: Architect`. SRS-001 … SRS-109, each with a source and a verification method; §11 the `You decide` item, decided 2026-12-22; §12 OQ-01 … OQ-41 — **all 41 answered, OQ-06 in part**.
- `aidlc-docs/prd.md` — `BMAD agent: PM`. CAP-1 … CAP-19, the epic map, and §8 OKRs whose target bands are all `[set at the A3 HITL — sponsor owns the band]` (GR-088, open).
- `aidlc-docs/epics.md` — `BMAD agent: PO`. E01 … E05 and a 24-story index, each row naming its BR, MR, SRS clause and `Blocked on` list.
- `aidlc-docs/stories/001` … `024` — 24 files, one per story. Each carries Given / When / Then acceptance criteria and a `Proven by` list naming its QA checkpoint ids. **No story carries a status field** — `epics.md` §8 states status lives only on the memory-bank story in Act 2.
- `aidlc-docs/qa-checkpoints.md` — `BMAD agent: PO`. QA-01 … QA-141, traced to acceptance criteria in both directions.

**A `Blocked: OQ-nn` marker is not resolved by an agent.** The markers in the PRD, the epics, the stories and the
checkpoints record what each criterion was waiting on when it was written; a human lifts one once the ruling is in the
story.

### Decision records

`docs/adr/0001` … `docs/adr/0026`, plus `docs/adr/README.md`.

- ADR-0001 … 0007 transcribe rules the brief and `instructions.md` already state; each closes with a "Left open" section.
- ADR-0008 … 0011 record human rulings of 2026-12-22: the stack and database, the repo layout, the `SERIALIZABLE` assignment lock, sign-in deferred.
- ADR-0012 … 0024 record human rulings of 2026-12-23: identity and scope, the role-to-action matrix, sign-in connected, keys and `customer_notes`, the calendar, the assignment engine, status codes, money and reports, notices and history, the API surface and stage transitions, the seed and deployment and test tooling, the sign-in route and cookie, deliverable paths.
- ADR-0025 records decisions **made by the agent under the user's authorisation of 2026-12-23**: the lead's two moment columns, the web-aligned response shapes, the `notifications` and `targets` column design, and the seed's values.
- ADR-0026 records a decision **made by the agent under the same authorisation, on 2026-12-24**, at the user's request for a sign-out control and a signed-in identity: `POST /auth/logout` clears the cookie and `GET /auth/me` answers who it names. It amends ADR-0023's note that sign-out was not added.

### Design diagrams

- `aidlc-docs/inception/application-design/architecture.md`, `erd.md`, `uml.md`, `use-cases.md`, `sequence.md`.

### Construction artifacts

- `memory-bank/` — 75 tracked files. Bolts `001` … `006`, each with `bolt.md`, `ddd-01-domain-model.md`, `ddd-02-technical-design.md` and `ddd-03-test-report.md`. **Every bolt reads `status: in-progress`, `completed: null`.** Every unit brief and every construction log now reads `in-progress` too, matching the bolts it owns.
- `memory-bank/story-index.md` — all 24 stories are `draft`; none is `complete`.
- `src/api/SutoliTees/` — 117 tracked files. `Program.cs`, `Common/`, `Contracts/`, `Data/` (13 migrations and the model snapshot), `Domain/`, `Endpoints/`, `Jobs/`, `Auth/`, `OpenApiWriter.cs`.
- `src/web/` — 76 tracked files. The Angular app: sign-in, lead list, lead editor, lead detail, roster, attendance and target surfaces, and `core/api/api-client.service.ts`, which calls the live API with `withCredentials`. Seven screen routes under `/app` plus the `**` catch-all; 14 Karma spec files.
- `src/tests/` — `SutoliTees.Tests` (17 `.cs`) and `SutoliTees.Api.Tests` (33 `.cs`), plus one untracked file: `SigningOutAndReadingTheCallerTests.cs`.
- `e2e/` — 11 tracked files; five specs — `sign-in`, `lead-list`, `lead-editor`, `lead-detail`, `smoke` — carrying 44 tests, and `e2e/support/screen.ts` and `sign-in.ts`. **No browser spec exists for the roster, attendance, target or Bangla surfaces.**
- `docs/api/openapi.yaml` — 770 lines, tracked, **10 paths**. It carries `/auth/login` but neither `/auth/logout` nor `/auth/me`, while `Endpoints/AuthEndpoints.cs:35,42` maps both — see "Drift" below.
- `docs/api/bruno/` — a Bruno collection, 39 tracked files: 29 request `.bru` files across eight folders, `bruno.json`, `collection.bru` and three environments (`local`, `staging`, `production`). Two more requests are written and untracked: `Auth/sign-out.bru` and `Auth/who-am-i.bru`.
- `aidlc-docs/construction/qa/test-plan.md` and `test-cases.md` — the other four QA documents named by the plan are absent.
- `aidlc-docs/operations/deployment-plan.md`.
- Root tooling — `Makefile`, `Dockerfile`, `.dockerignore`, `docker-compose.yml`, `.env.example`, `.gitignore`, `.gitattributes`, `.githooks/pre-commit`, `.github/workflows/ci.yml`, `sonar-project.properties`, `coverlet.runsettings`, `SutoliTees.slnx`, `.config/dotnet-tools.json`, `package-lock.json`.
- `SUBMISSION.md` — tracked, filled from GR-081's values.
- `presentation/` — `sutoli-tees-presentation.md` and a `.pptx`, tracked.
- `README.md` — **written and untracked**; not yet committed.

### Developer-facing (not hand-in documents)

- `docs/developer-guide.md`, `docs/work-distribution.md`, `docs/guard-rails.md`, `docs/getting-started.md`, `docs/run-full-flow.md`, `docs/seed-data.md`, `docs/system-design.md`.

**`instructions.md` §Code and Git item 8 says "Write no documents beyond the ones this paper lists."** These carry a
banner saying so. Whether they are deleted before the final commit is a human call.

---

## What the code actually holds

Read from the source, 2026-12-24. This section states what exists; it does not judge whether it is correct.

- **Tables.** `SutoliTeesDbContext.cs:45-61` declares nine `DbSet`s — `Customers`, `Employees`, `Leads`, `Shifts`, `RosterEntries`, `LeaveRequests`, `Attendance`, `Notifications`, `Targets`. `Data/Configurations/` maps ten tables: `attendance`, `customers`, `employees`, `leads`, `leave_requests`, `notifications`, `lead_owner_history`, `roster_entries`, `shifts`, `targets`. ASP.NET Identity's own tables come from the framework.
- **`customer_notes` is not in the schema.** ADR 0015 ruled it an eleventh table and named its columns; `scripts/guard-scope.mjs` admits it at its source. No entity, no configuration and no migration exists for it. The ruling is recorded; the table is not built.
- **Routes.** `GET /health`; `POST /auth/login` and `POST /auth/logout` (both `.AllowAnonymous()`, ADR 0023 and ADR 0026); `GET /auth/me` (`.RequireAuthorization(RoutePolicies.AllRoles)`, ADR 0026); `POST /leads`, `GET /leads`, `PATCH /leads/{id:guid}/stage`; `POST /attendance/check-in`, `POST /attendance/check-out`; `POST /leave-requests`, `POST /leave-requests/{id:guid}/approve`; `GET /reports/leads`; `GET /roster`, `POST /roster-entries`; `GET /targets/me`. Every business route carries `.RequireAuthorization(...)`.
- **Sign-in is connected.** `Program.cs:74` `AddIdentity`, `:103` `AddJwtBearer`, `:221-222` `UseAuthentication` / `UseAuthorization`. ADR 0011's deferral is ended by ADR 0014. ADR 0026 adds the sign-out route that clears the cookie and the identity route the shell reads after a reload; the front end's `ApiClient` carries `signIn`, `readMe` and `signOut`, and no `Authorization` header is sent anywhere in `src/web`.
- **The per-minute job exists.** `Jobs/LeadDeadlineJob.cs:21` — `PeriodicTimer(TimeSpan.FromMinutes(1))`, registered at `Program.cs:194`.
- **The notification read path has no route.** GR-066 closed the route list at the brief's ten endpoints plus `/health`, so the `notifications` table is written and no endpoint reads it. ADR 0025 records this as a waiting item.

---

## Test evidence, as reported by the bolts

Read from each bolt's `ddd-03-test-report.md`. **None of this was re-run for this document.**

| Bolt | What its test report says |
|---|---|
| 001 | Passes 1–4 logged. Unit 31 passed, 0 failed. API: 3 passed, 2 skipped, 2 failed (not story 001). Pass 4 "waits for the human to run the suite". |
| 002 | Pass 1 run 2026-12-23. Unit 39/39 pass. API 6 pass, 5 skipped, 2 fail (scaffold docs tests). |
| 003 | "Pass 1 written, not run by the agent." |
| 004 | "Pass 1 written, not run by the agent." 42 of 48 criteria have tests. |
| 005 | "Pass 1 written, not run by the agent." 16 of 17 criteria have tests. |
| 006 | "Written, never run." 44 browser tests in five specs, 66 Karma cases in 14 spec files, four of six surfaces stating all four states. |

### Drift

Read from the tree on 2026-12-24. Each row is a place where a document and the code disagree.

- **Bolt 006's test report was rewritten on 2026-12-24.** It used to say the bolt was `planned`, that no stage had started, and that `crm.spec.ts` and `hr.spec.ts` stubbed the API through `e2e/tests/answer.ts`. Commit `f0733df` deleted all three files and no `page.route` remains anywhere in `e2e/` or `src/web`. The report now records what is on disk.
- **Bolt 006's implement stage has no checkpoint.** `f0733df` changed 74 files — 64 under `src/web/`, 10 under `e2e/` — and **zero under `memory-bank/`**, so `bolt.md` recorded no stage. The stage entry and the construction-log line were transcribed from the commit afterwards.
- **The OpenAPI document is behind the routes.** `Endpoints/AuthEndpoints.cs` maps `POST /auth/logout` and `GET /auth/me`; `docs/api/openapi.yaml` carries ten paths and neither of them. `aidlc-docs/construction/qa/test-plan.md` records that `the_committed_document_matches_the_generated_one` has never run, so the drift is unproven either way — but the two routes are absent from the committed file.
- **The design names four browser specs that do not exist.** `memory-bank/bolts/006-web-and-e2e/ddd-02-technical-design.md` lists `bangla.spec.ts`, `roster.spec.ts`, `attendance.spec.ts` and `target.spec.ts`; none was written. The design now says so.
- **Some source comments call answered rows open.** `shared/submission.ts` (GR-052), `shared/pipes/taka.pipe.ts` (GR-058) and `shared/labels.ts`, `state-error.component.ts`, `state-not-found.component.ts` (GR-070) still say PENDING. All three rows are answered.

---

## Artifacts that do not exist yet

Checked on disk 2026-12-24.

| Path | Required by |
|---|---|
| `aidlc-docs/construction/qa/` exploratory testing | §Test item 9 |
| `aidlc-docs/construction/qa/` role-based access testing | §Test item 9 |
| `aidlc-docs/construction/qa/bugs.md` — **named by `test-plan.md` and `test-cases.md`, absent on disk** | §Test item 9 |
| `aidlc-docs/construction/qa/qa-signoff.md` — named by `test-cases.md`, absent | §Test item 9 |
| `aidlc-docs/construction/qa/uat.md` | §Test item 10 |
| `aidlc-docs/*.xlsx` | §Plan before code item 2 — **not required**: GR-084 ruled the documents are read flat as `.md` |
| `aidlc-docs/a2-answers.md` | the human's answer record — **no agent may create it** |
| `src/api` entity, configuration and migration for `customer_notes` | ADR 0015 — ruled, not built |
| `e2e/tests/` specs for the roster, attendance, target and Bangla surfaces | bolt 006's own `ddd-02-technical-design.md` — proposed, never written |
| `/auth/logout` and `/auth/me` in `docs/api/openapi.yaml` | `instructions.md` §Build item 10 — the document must match every endpoint the code has |

---

## Open items

**2 of the 90 rows of `aidlc-docs/gap-register.md` are open.** The 2026-12-22 rulings closed GR-001…GR-004, GR-048,
GR-072 and GR-082; the 2026-12-23 rulings closed 78 more, held in `docs/adr/0012` … `docs/adr/0025` and in bolt 002's
checkpoint. The two open rows block no code.

| ID | Question | What it blocks |
|---|---|---|
| **GR-080** | The submission deadline and the results date. | The schedule only — left open by ruling. |
| **GR-088** | The seven OKR target bands in `prd.md` §8, all left `[set at the A3 HITL — sponsor owns the band]`. | The release acceptance thresholds and the UAT exit criteria — left open by ruling. |

**Answered in part:** GR-010 only — the mechanism is JWT bearer and the password policy and failed-attempt count are
ratified; the lockout duration, the hashing algorithm and the token lifetime are still open.

**GR-054 and GR-079 are now answered in full** — ADR 0025, decided by the agent under the user authorisation of
2026-12-23. The earlier note in this file that they were partial is superseded.

---

## Rules that bind every agent

Transcribed from `instructions.md` and `AGENTS.md`. Not negotiable by any agent.

### Decisions

- **Transcribe, never re-decide.** An ADR or a document records what the brief and `instructions.md` state. It never chooses between two readings of them.
- **Never invent a number, a threshold, a status code, a role, an enum or a time value** the brief does not supply. If it is not in `project-2-sutoli-tees.md` or `instructions.md`, it is an open question.
- **Never write to the human's answer record.** `aidlc-docs/a2-answers.md` does not exist and must not be created. Every AI-DLC question is answered in its `[Answer]:` line by a human.
- **Where the paper says "You decide"**, the choice and its reason belong in the SRS — written by a human, not by an agent. The brief's one item was decided on 2026-12-22 and is closed.
- **Never switch off a linter rule to hide a warning.** Fix the code.
- **Never hand-edit `.aidlc/aidlc-rules/`.** The AI-DLC rules are read, not modified. (The directory is absent — GR-085 ruled that construction proceeds without it.)
- **The agent-decided rulings of 2026-12-23 are a dated authorisation, not a standing permission.** ADR 0025 records each one; nothing after it may be decided the same way without a new authorisation.

### Documents

- **Markdown only, LF line endings.** No other format may be added beyond the ones the paper lists.
- **Never write documents beyond the ones the paper lists.** `AGENTS.md` is the one exception.
- **Never leave a `<...>` template line** in `aidlc-docs/` or `README.md`. A blank answer counts as missing — `brd.md` OQ-41 is blank because no human has answered it, and that is the one permitted blank.
- **Every business document, requirements through stories, carries a `BMAD agent:` line** with the agent's name.
- **No status field on a BMad story.** Stories carry no `status:` key.
- **Never hand-edit generated output.** BMad output is regenerated, not patched.
- **Never copy another team's repo or documents**, and never copy from a sibling project on this machine.
- **Every business need traces to a test**: business need → feature → requirement → story → acceptance criterion → test. The SRS shows the chain.

### Commands

- **Never run a build, a test, an install, a lint, a typecheck, a migration or a commit without explicit human authorisation.** This covers `build`, `test`, `watch`, `lint`, `typecheck`, `tsc`, `npm test`, `pnpm install`, `docker build`, `docker compose up` and every equivalent.
- **Code exists and has been run in part.** Bolts 001 and 002 report runs; bolts 003 … 006 report tests written and not run. Nothing was run for this document.

### Git

- **Never commit `.env`, a password, a key or a token.** Old commits are scanned too.
- **GR-082 is ruled: commit neither `_bmad/` nor `.specsmd/`; `memory-bank/` is committed.** `_bmad/` is untracked and stays untracked.
- **Never name an AI tool as a commit co-author.** Read every line before committing and be able to explain it.
- **Commit in small steps**, each message starting with `feat`, `fix`, `refactor`, `docs`, `test` or `chore`.
- **Keep the repo public until the results are out.** Only the last commit before the deadline is counted.
- **Never use a package with a known high or critical security hole**, and keep the lock file committed.

### Code

- **No code before the plan and design are approved.** The order is requirements → BRD → PRD → SRS → personas → epics → user stories with acceptance criteria → QA checkpoints. **The human approved the plan and design on 2026-12-24** — see "The gate and the code" above.
- **Keep the code plain**: short functions, one shared piece instead of copies, no dead code or debug lines, comments only for why.
- **Store times in UTC, show them in the company's time zone**, and judge dates and deadlines in Dhaka time (UTC+6).
- **Never a crash or a stack trace** — answer 422 naming the bad fields, or 401, 403, 404 or 409.
- **Logs never hold passwords, tokens or personal data.**

---

## Team and repo

| Developer | Level | GitHub |
|---|---|---|
| Tareq Haider | Senior | `TareqHaider93` |
| Kashfia | Dev | `JKashfia` |
| Rakibul | Dev | `curious-rakib` |
| Minhaz | Trainee | `minhazur-rahman250` |

- **Repo:** `TareqHaider93/Sutoli_Tees` — https://github.com/TareqHaider93/Sutoli_Tees — **public**, owner `TareqHaider93`.
- **Branch:** `feature/04-integration`. `main` is the default branch.
- **HEAD:** `8d1b5d2 docs: record the human approval of the plan and design`.
- **Tracked:** 477 files. `_bmad/` is not among them, by GR-082.
- **Uncommitted at the time of writing:** `README.md`, `docs/adr/0026-sign-out-and-the-signed-in-identity.md`, `docs/api/bruno/Auth/sign-out.bru`, `docs/api/bruno/Auth/who-am-i.bru` and `src/tests/SutoliTees.Api.Tests/SigningOutAndReadingTheCallerTests.cs` (untracked); `AGENTS.md`, `aidlc-docs/construction/qa/test-plan.md`, `docs/adr/0011`, `docs/adr/0023`, `docs/adr/README.md`, `docs/api/bruno/Auth/folder.bru`, `docs/api/bruno/collection.bru`, `docs/getting-started.md`, `docs/guard-rails.md`, `docs/run-full-flow.md`, `docs/system-design.md`, `e2e/playwright.config.ts`, `e2e/tests/sign-in.spec.ts`, `memory-bank/standards/decision-index.md`, `presentation/sutoli-tees-presentation.md`, `scripts/guard-scope.mjs`, `scripts/stack.mjs`, `src/api/SutoliTees/Endpoints/AuthEndpoints.cs`, `src/api/SutoliTees/Program.cs`, the `src/web/src/app` shell and `core/` files, and the memory-bank bolt, unit-brief and construction-log files this pass corrected (modified).

## Work distribution

`docs/work-distribution.md` splits the build by source subtree — one owner per vertical slice, one set of folders each.

| Dev | Level | Owns | Stories |
|---|---|---|---|
| Tareq Haider | Senior | E04 lead assignment · the shared `common/` layer · the method setup | 015–021 |
| Kashfia | Dev | E01 access/employees/customers · E02 lead lifecycle | 001–009 |
| Rakibul | Dev | E03 shifts/roster/leave/attendance · E05 reports and targets | 010–014, 022–024 |
| Minhaz | Trainee | the front end — the six surfaces · the e2e tests | — |

Dependency order: E01 and E03 in parallel → E02 → **E04** (needs both E02 and E03) → E05 → the front end. E04 is the
critical path and is not negotiable: the brief's demo needs stories 010, 012, 013, 015, 016, 018 and 021 together.

**`common/` has one owner — Tareq.** Shared infrastructure drifts with two owners. Anyone needing a change there writes
it in this file and asks; they do not edit it.
