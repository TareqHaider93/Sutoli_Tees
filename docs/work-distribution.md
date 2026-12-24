# Work distribution — Sutoli_Tees

Companion to `docs/developer-guide.md`. Read that first, then this.

> **Not a hand-in document.** `instructions.md` §Code and Git item 8 says "Write no documents beyond the ones this
> paper lists." Neither file is on that list. Delete both before the final commit, or keep them and accept the risk —
> a human call.

---

## 1. The team

| Dev | Level | GitHub | Owns | Stories |
|---|---|---|---|---|
| **Tareq Haider** | Senior | `TareqHaider93` | E04 — lead assignment · the shared `common/` layer · the method setup | 015–021 |
| **Kashfia** | Dev | `JKashfia` | E01 — access, employees, customers · E02 — lead lifecycle | 001–009 |
| **Rakibul** | Dev | `curious-rakib` | E03 — shifts, roster, leave, attendance · E05 — reports and targets | 010–014, 022–024 |
| **Minhaz** | Trainee | `minhazur-rahman250` | the front end — the six surfaces · the e2e tests | — |

24 stories, 5 epics, 141 QA checkpoints.

---

## 1a. The memory-bank map — developer → unit → bolt → stories

`memory-bank/` is the specsmd artifact tree, **derived from `aidlc-docs/`**. Where the two differ,
`aidlc-docs/` wins. Each row below is one person's queue: open the bolt, work the stages, tick the
criteria.

| Dev | Unit | Bolt | Stories | Unit file |
|---|---|---|---|---|
| **Kashfia** | 001-access-and-reference (E01) | `bolts/001-access-and-reference` | 001–004 | `memory-bank/intents/001-sutoli-tees-crm-hr/units/001-access-and-reference/unit-brief.md` |
| **Kashfia** | 002-leads-and-lifecycle (E02) | `bolts/002-leads-and-lifecycle` | 005–009 | `…/units/002-leads-and-lifecycle/unit-brief.md` |
| **Rakibul** | 003-shifts-roster-leave-attendance (E03) | `bolts/003-shifts-roster-leave-attendance` | 010–014 | `…/units/003-shifts-roster-leave-attendance/unit-brief.md` |
| **Tareq** | 004-lead-assignment (E04) | `bolts/004-lead-assignment` | 015–021 | `…/units/004-lead-assignment/unit-brief.md` |
| **Rakibul** | 005-reports-and-targets (E05) | `bolts/005-reports-and-targets` | 022–024 | `…/units/005-reports-and-targets/unit-brief.md` |
| **Minhaz** | 006-web-and-e2e | `bolts/006-web-and-e2e` | — (the six surfaces + the browser tests) | `…/units/006-web-and-e2e/unit-brief.md` |

**Bolt dependency order** — a bolt cannot start until every bolt in its `requires_bolts` is
`complete`. This is the graph the six `bolt.md` files declare, read from their frontmatter:

```
001-access-and-reference
   ├─► 002-leads-and-lifecycle ─────────┐
   └─► 003-shifts-roster-leave-attendance ──┤
                                            └─► 004-lead-assignment
   002-leads-and-lifecycle ─────────────────────┤
                                                 └─► 005-reports-and-targets
001 · 002 · 003 · 004 · 005 ─────────────────────────► 006-web-and-e2e
```

| Bolt | `requires_bolts` | `blocks` today | Can start when |
|---|---|---|---|
| `001-access-and-reference` | none | `false` | **now** — Kashfia |
| `002-leads-and-lifecycle` | 001 | `true` | 001 is `complete` — Kashfia |
| `003-shifts-roster-leave-attendance` | 001 | `true` | 001 is `complete` — Rakibul, **in parallel with 002** |
| `004-lead-assignment` | 002, 003 | `true` | 002 **and** 003 are `complete` — Tareq |
| `005-reports-and-targets` | 002, 004 | `true` | 002 **and** 004 are `complete` — Rakibul |
| `006-web-and-e2e` | 001…005 | `true` | all five are `complete` — Minhaz |

**`blocks` means "this bolt is blocked", not "this bolt blocks others".** It is computed: `true` when
any `requires_bolts` entry is not yet `complete`. `001` is the only bolt that is `false` today, and
it is the only bolt anyone may start. `006` is `true` — its body used to claim the opposite, and that
sentence has been corrected in the file.

**Every story starts `draft`, every bolt `planned`, every unit `stories-defined`.** The front end
and its browser tests are committed; the API has no business code. `memory-bank/story-index.md` is
the same 24 rows with the `Owner` column, and is the file to open for a queue. **Every story now
carries its bolt in `assigned_bolt:`**, so `status-integrity.cjs` can trace a story back to the bolt
that will complete it.

**What each person should read first:** their ADR's `Read when:` line, then the ADR, then their
stories in `aidlc-docs/stories/`, then their unit brief. `memory-bank/standards/decision-index.md`
lists all eleven ADRs with their `Read when:` lines; four of them shape every slice.

---

## 2. Why this split

**Ownership is by source subtree, not by story.** Splitting by story puts four people in the same folders within the
hour. Each person owns a vertical slice — data, rule, endpoint, test — and one set of folders.

**The dependency order is real, and it is the brief's own:**

```
E01 access/employees ──┐
                       ├─► E02 lead lifecycle ──► E04 lead assignment ──► E05 reports/targets
E03 roster/leave/att. ─┘
```

E04 cannot start before E02 **and** E03. Requirement 9 reads three things at once: is this person rostered for the
current shift (E03), are they checked in (E03), are they on approved leave (E03) — and how many open leads do they
hold (E02). E05 reads what E02 and E04 produced, so it comes last.

**Why Tareq holds E04 and `common/`.** E04 is the rule the whole project exists for, and the one place where being
wrong is silent: a 300-piece lead goes to someone on leave and nobody finds out for six days. It carries the lock, the
seniority gate, the two ranking rules, the waiting lead, the 2-hour clock and the per-minute job. It is also the
critical path. The `common/` layer — clock, error shape, scope filter, the working-day calendar — is shared
infrastructure, and shared infrastructure needs exactly one owner or it drifts.

**Why Kashfia holds E01 and E02.** E01 is the foundation every other epic signs in through, and it is small enough to
finish early, which unblocks everyone. E02 is the object everything else operates on. The two are adjacent in the
dependency chain, so one person holding both removes a handoff at the point where a handoff would cost the most.

**Why Rakibul holds E03 and E05.** E03 is the evidence layer — E04 cannot decide who is at work without it — and it
must land before E04 can start. E05 then reads the leads and the assignment E02 and E04 produced. Rakibul holds both
so the evidence and the report that consumes it agree.

**Why Minhaz holds the front end.** The six surfaces in `use-cases.md` all need endpoints to exist first, so the UI
cannot start until the API lands. It is also the smallest, most self-contained piece — the right shape for a trainee.
Minhaz should spend the first stretch reading `use-cases.md`'s actor table, not writing code.

**Nobody edits a file another person owns.** Need a change there? Write it in `aidlc-docs/aidlc-state.md` and ask.

---

## 2a. File ownership — the no-overlap rule

Ownership is by **path**, not by story. Two people must never have write access to the same path,
or a `git pull` becomes a merge conflict in the middle of a business rule. The table below is the
whole writable surface; everything not named here is shared and read-only to four of you.

### The four API developers — one vertical slice each

| Path | Owner | Why it is theirs |
|---|---|---|
| `src/api/SutoliTees/Domain/Employees/` · `…/Customers/` | **Kashfia** | unit 001's entities |
| `src/api/SutoliTees/Endpoints/EmployeeEndpoints.cs` · `CustomerEndpoints.cs` | **Kashfia** | unit 001's routes |
| `src/api/SutoliTees/Data/Configurations/EmployeeConfiguration.cs` · `CustomerConfiguration.cs` | **Kashfia** | unit 001's column design |
| `src/api/SutoliTees/Domain/Leads/` | **Kashfia** | unit 002's entities |
| `src/api/SutoliTees/Endpoints/LeadEndpoints.cs` — `POST /leads`, `PATCH /leads/{id}/stage` | **Kashfia** | unit 002's routes. **`POST /leads` stores the lead and then calls Tareq's assignment service** — it does not implement assignment |
| `src/api/SutoliTees/Data/Configurations/LeadConfiguration.cs` · `LeadOwnerHistoryConfiguration.cs` | **Kashfia** | unit 002's tables |
| `src/api/SutoliTees/Domain/Shifts/` · `Roster/` · `Leave/` · `Attendance/` | **Rakibul** | unit 003's entities |
| `src/api/SutoliTees/Endpoints/LeaveRequestEndpoints.cs` · `AttendanceEndpoints.cs` · `RosterEndpoints.cs` | **Rakibul** | unit 003's six routes. **`POST /attendance/check-in` calls Tareq's release path** — it does not implement it |
| `src/api/SutoliTees/Data/Configurations/ShiftConfiguration.cs` · `RosterEntryConfiguration.cs` · `LeaveRequestConfiguration.cs` · `AttendanceConfiguration.cs` | **Rakibul** | unit 003's tables |
| `src/api/SutoliTees/Domain/Assignment/` | **Tareq** | the assignment service, the ranking, the 2-working-hour clock |
| `src/api/SutoliTees/Jobs/LeadDeadlineJob.cs` | **Tareq** | the per-minute `BackgroundService` on a `PeriodicTimer` |
| `src/api/SutoliTees/Endpoints/` — **no new file**; Tareq adds no route of his own | **Tareq** | unit 004 owns no endpoint. `POST /leads` is Kashfia's, `POST /attendance/check-in` is Rakibul's |
| `src/api/SutoliTees/Common/` | **Tareq** | the shared layer: `Clock`, `ApiError`, `ApiExceptionHandler`, `PageResult`. **Anyone may read it; only Tareq edits it.** Need a change? Write it in `aidlc-docs/aidlc-state.md` |
| `src/api/SutoliTees/Domain/Reports/` · `Targets/` | **Rakibul** | unit 005's entities |
| `src/api/SutoliTees/Endpoints/ReportEndpoints.cs` · `TargetEndpoints.cs` | **Rakibul** | `GET /reports/leads?month=`, `GET /targets/me` |
| `src/api/SutoliTees/Data/Configurations/TargetConfiguration.cs` | **Rakibul** | unit 005's table |
| `src/web/**` · `e2e/**` | **Minhaz** | the six surfaces and the browser tests. **No API developer edits `src/web/`**, even to fix a proxy path — ask Minhaz |

### The shared files, and who may touch them

These are the files every slice reads and every slice would otherwise fight over. Each has **one**
owner for the duration of the build.

| File | Who may edit | Rule |
|---|---|---|
| `src/api/SutoliTees/Data/SutoliTeesDbContext.cs` | **Kashfia** | Each owner adds their own `DbSet<T>` in their own commit. **Never** let two people add a `DbSet` in the same commit |
| `src/api/SutoliTees/Data/Migrations/*` | **whoever adds the model change** | One migration per model change, committed **with** it. Never edit or delete a migration someone else wrote — add a new one |
| `src/api/SutoliTees/Data/Seed/Seeder.cs` | **Kashfia** | She owns the file; **each unit adds its own seed method in its own partial-class file** under `Data/Seed/` — `SeedEmployees.cs` (001), `SeedLeads.cs` (002), `SeedRoster.cs` (003), `SeedTargets.cs` (005). No two people edit `Seeder.cs` itself |
| `src/api/SutoliTees/Program.cs` | **Tareq** | Composition root. Need a `builder.Services.Add…`? Ask Tareq. He keeps the file conflict-free by taking every registration request in `aidlc-docs/aidlc-state.md` |
| `src/api/SutoliTees/OpenApiWriter.cs` · `docs/api/openapi.yaml` | **Tareq** | Regenerate with `make openapi` **after** a route changes, and commit the YAML with the route |
| `docker-compose.yml` · `Dockerfile` · `Makefile` · `.env.example` · `.githooks/*` · `.github/workflows/ci.yml` | **Tareq** | Root tooling. A change here breaks four people at once |
| `aidlc-docs/**` | **nobody, without asking** | The source of truth. A change is a decision, and a decision goes through `aidlc-docs/aidlc-state.md` |
| `memory-bank/**` | **each dev, their own bolt folder only** | `memory-bank/bolts/{your-bolt}/` is yours. Do not touch another bolt's folder. `memory-bank/story-index.md`, `maintenance-log.md` and `standards/` are Tareq's |
| `docs/work-distribution.md` · `docs/developer-guide.md` · `docs/getting-started.md` | **Tareq** | The three team documents |

### The three cross-unit seams — the only places two slices touch

These are the calls that cross an ownership boundary. Each has exactly one direction, so there is no
circular dependency and no shared file.

| Seam | Caller (owns the endpoint) | Callee (owns the rule) | Contract |
|---|---|---|---|
| `POST /leads` runs the assignment | **Kashfia** — `LeadEndpoints.cs` | **Tareq** — `Domain/Assignment/` | Kashfia stores the lead, then calls `ILeadAssignmentService.AssignAsync(lead, callerId, ct)`. Tareq owns eligibility, the gate, the ranking, the lock and the history row |
| `POST /attendance/check-in` releases a waiting lead | **Rakibul** — `AttendanceEndpoints.cs` | **Tareq** — `Domain/Assignment/` | Rakibul writes the attendance row, then calls the same service's release path. **Same method, same `SERIALIZABLE` transaction** — no second implementation |
| The per-minute job moves a stale lead | **Tareq** — `Jobs/LeadDeadlineJob.cs` | **Tareq** — `Domain/Assignment/` | All three callers take the one path and the one lock. **There is no second implementation of the fewest-open rule anywhere** |

**Write the interface, not the implementation, at a seam.** Tareq writes
`Domain/Assignment/ILeadAssignmentService.cs` in his bolt; Kashfia and Rakibul code against it and
cannot start before it exists. That is the one real ordering constraint inside the API.

### The `notifications` table — owned by nobody, and that is a defect

The brief's ten tables are `customers`, `leads`, `lead_owner_history`, `employees`, `shifts`,
`roster_entries`, `leave_requests`, `attendance`, `targets`, `notifications`. **Nine have an owner.
The tenth does not.**

- Unit 004 **originates** all three notices (req 9 to the salesperson, req 10 to the manager, req 11
  to the manager) and **owns no table** — its brief says so in as many words.
- Unit 006 puts the **notice surface** out of scope: `unit-brief.md:49` — "No notice surface is
  designed here."
- **GR-053** leaves the mechanism itself open: storage, delivery, read state, retention.

**So no one may write `notifications` today, and no one may invent its columns.** The distribution
is honest about the hole rather than papering over it: whoever gets the GR-053 ruling owns the table,
and until then the three notice criteria (AC17.3, AC18.3, AC20.6, AC21.3) stay `Blocked: GR-053`.
`erd.md:80` draws only two `pending_type` attributes — `in_app_notice` and `read_at` — and
`erd.md:129` records `read_at` as "Not stated — listed as an open question, not drawn".

---

## 3. Before anyone writes code

None of this is optional, and none of it is a developer's call.

| # | Task | Owner | Why it blocks everyone |
|---|---|---|---|
| 0.1 | **Get the trainer's starter files** — `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`, `.gitignore`, `.gitattributes`, `Makefile.example`, `SUBMISSION.md`, `SUBMISSION-FORMAT.md` | Tareq, from the trainer | GR-085, GR-086. The AI-DLC rules themselves are absent. **Do not reconstruct them** — `AGENTS.md` forbids borrowing FleetManagement's copy, which self-declares "Reconstructed, not the original". |
| 0.2 | **Answer GR-001…004** — back end, front end, database, one app or several | Human | Everything technical. ADR-0008 and ADR-0009 stay `Proposed` until this lands. |
| 0.3 | **Answer GR-027** — storage and display zones; shift times wall-clock or UTC instants | Human | Every timestamp, the deadline arithmetic, the 21:30 Thu → 11:30 Sun example. |
| 0.4 | **Answer GR-048, GR-049, GR-037, GR-036, GR-053** | Human | The lock, the waiting-lead status code, "next eligible", the clock's start, the notice mechanism — all inside E04. |
| 0.5 | **Answer GR-072** — won leads or confirmed orders — **and write the reason in the SRS** | Human | §Plan before code item 6 requires the choice and the reason in the SRS. Unblocks SRS-030 and `GET /targets/me`. |
| 0.6 | Add `.gitattributes` with `*.md text eol=lf` | anyone | Four Mermaid documents exist and there is no line-ending rule. CRLF breaks Mermaid silently. |
| 0.7 | Draw the missing **request-flow `sequenceDiagram`** for the key rule | Tareq | §Plan before code item 5 requires it: browser → API → service → database → notification. `uml.md` has four state diagrams and one `flowchart TD`; **no sequence diagram exists anywhere.** |
| 0.8 | Write the `.xlsx` twins | whoever wrote each `.md` | §Plan before code item 2 requires both `.md` and Excel. |
| 0.9 | **Human approves the plan and design** — ✅ approved 2026-12-24, recorded in `aidlc-docs/audit.md` | Human | "Code starts after the plan and design are approved." |

### Done — 2026-12-22

| Task | What landed | Where |
|---|---|---|
| 0.2 | **GR-001…004 answered.** .NET 10 minimal API + EF Core + SQL Server 2022, Angular 22.3.4, Playwright | ADR-0008, ADR-0009 → `Decided` |
| 0.4 (part) | **GR-048 answered.** The lock is a `SERIALIZABLE` transaction covering the whole decision and nothing else; a deadlock victim answers 409 | ADR-0010 |
| 0.5 | **GR-072 answered.** The target counts **won leads**, with the reason written in the SRS | `aidlc-docs/srs.md` §11 |
| 0.6 | `.gitattributes` with `*.md text eol=lf` — verified `eol: lf` on `aidlc-docs/uml.md` | repo root |
| 0.7 | The request-flow `sequenceDiagram`, for `POST /leads` and for the per-minute job | `aidlc-docs/inception/application-design/sequence.md` |
| — | The whole repository scaffold: `src/api`, `src/tests`, `src/web`, `e2e`, `Dockerfile`, `docker-compose.yml`, `Makefile`, the pre-commit hook, CI, SonarQube | repo root |
| — | The specsmd memory bank, derived from `aidlc-docs/` — 6 units, 24 stories, 6 bolts, the story index with an `Owner` column | `memory-bank/` |
| 0.10 | **Both lock files exist and are committed** — `src/web/package-lock.json` and `e2e/package-lock.json` | `src/web/`, `e2e/` |

### Still open — none of this list

**Written 2026-12-22, when 0.3, 0.4 (the rest), 0.8 and 0.9 were open. All four have since closed:**

| Task | Closed by |
|---|---|
| 0.3 — GR-027, storage and display zones | ADR 0016, 2026-12-23 |
| 0.4 (the rest) — GR-049, GR-037, GR-036, GR-053 | ADR 0017, ADR 0020, 2026-12-23 |
| 0.8 — the `.xlsx` twins | GR-084 ruled them not required, ADR 0024, 2026-12-23 |
| 0.9 — **human approves the plan and design** | **approved 2026-12-24**; recorded in `aidlc-docs/audit.md` |

The paragraph this section replaced — "the API has no business code, and no build, test suite, lint or coverage run has
been performed" — was true on 2026-12-22 and is not true now. See `aidlc-docs/aidlc-state.md` for the current state.

### One thing blocks `make test` before any business rule does

Verified by reading the `Dockerfile` and the tests, not guessed. Not a developer's call to work
around.

| # | Blocker | What fails | Who fixes it |
|---|---|---|---|
| 0.11 | **`docs/api/openapi.yaml` does not exist.** `OpenApiDocumentTests.CommittedDocumentPath()` walks up from the test assembly and throws `FileNotFoundException` when it finds no `docs/api/openapi.yaml` | `make test-api` and `make test` fail on one test — `the_committed_document_matches_the_generated_one` — before any business test runs | Run `make openapi` once, then commit `docs/api/openapi.yaml`. **Tareq**, with authorisation |

**The API half is not blocked by it.** `make test-unit` and `make test-api` build from the `sdk`
stage, which copies no lock file and no OpenAPI document — the `Dockerfile` deliberately does not
`COPY` `docs/api/openapi.yaml`, and says why at line 31. So the three API developers can start.

---

## 4. The order of work

**Everything below assumes §3 is done. Until then, read.**

| Phase | Who | Starts when |
|---|---|---|
| 1 | **Kashfia** — E01 · **Rakibul** — E03 | §3 complete. Neither depends on the other. |
| 2 | **Kashfia** — E02 | E01 lands (a lead needs a customer and a signed-in user) |
| 3 | **Tareq** — E04 | E02 **and** E03 land. This is the critical path. |
| 4 | **Rakibul** — E05 | E04 lands (the report reads what assignment produced) |
| 5 | **Minhaz** — front end + e2e | The endpoints behind each surface exist |

**Minhaz does not wait for all of it.** The roster view (surface 4) and the check-in surface (surface 5) need only
E03's read endpoints; the target view (surface 6) needs only `GET /targets/me`. Start there.

**Nobody idles.** While waiting on a dependency, read the ADR for your next unit, read your stories' acceptance
criteria, or read `use-cases.md`'s "cannot" column for the surface you will build.

---

## 5. Per-develop detail

### Tareq Haider — Senior

**Owns:** E04 (stories 015–021) and the shared `common/` layer.

**Read:** `AGENTS.md` → brief → `instructions.md` → ADR-0002, 0004, 0005, 0006 → `srs.md` → stories 015–021 →
`uml.md` §4 (the assignment decision flowchart).

**The hard parts:**

- **The lock** (story 019, ADR-0004). The brief's most-cited invariant: two leads at the same moment never break the
  fewest-open rule, and one open lead has one owner. `uml.md:113` draws the lock as a boundary, not a technology —
  **GR-048** asks for the concurrency-token shape and nobody has answered. Do not pick one.
- **Eligibility is three conditions together** (ADR-0005): rostered for the current shift **and** checked in **and**
  not on approved leave. A checked-out salesperson counts as away even mid-shift. There is no fallback to a
  checked-out person — the lead waits.
- **The seniority gate is a filter, not a preference**: 100 pieces or more goes *only* to a senior salesperson. What
  makes a salesperson senior is **GR-023** — the brief gives the count (2 of 5), not the definition. Whether the gate
  reads `leads.quantity` as a whole or a per-size total is **GR-047**.
- **The two ranking rules, in order**: fewest open leads, then longest wait since last lead. What counts as an "open"
  lead is **GR-035**; over what window they are counted is **GR-041**; what the tie-break reads for someone who never
  held a lead is **GR-039**.
- **The 2-working-hour clock** (ADR-0006, story 020) counts **shift hours on working days only**, judged in Dhaka
  time. 21:30 Thursday is due 11:30 Sunday. Whether the clock starts at creation or at assignment is **GR-036** — it
  changes every deadline test.
- **The per-minute job** (story 021) reuses the same assignment rule, including the lock, and tells the manager.
  Whether the reassignment repeats indefinitely is **GR-038**. Do not read `uml.md`'s owner diagram as a ruling —
  its own closing table lists this as `PENDING`.

**Watch for:** the clock and the eligibility check both read time. Put one clock behind one abstraction and make it
injectable, so the 21:30 Thursday case is provable at a fixed instant rather than at "now". Nothing in this project
may call the system time directly from a rule.

### Kashfia — Dev

**Owns:** E01 (001–004) and E02 (005–009).

**Read:** `AGENTS.md` → brief → `instructions.md` → ADR-0001, 0002, 0003 → `srs.md` → stories 001–009 → `erd.md`.

**The hard parts:**

- **Scope is enforced on the server, never from the request body** (ADR-0003, story 004). Each user sees only their
  own records; a manager only their team's; anyone else's answer **404** — not 403, because a 403 reveals that the
  record exists. But §Build item 8 also lists 403 as valid, so **GR-015** is open. Ask before hard-coding either.
- **What defines a manager's "team"** is **GR-014** — no team structure, no reporting line, nothing. Whether the
  `owner` role sees everything is **GR-013**. Which actions each of the four roles may take at all is **GR-012**.
- **Bangla round-trips unchanged** (story 009) from saving through searching to printing. Whether the interface itself
  is bilingual, and which language each persona works in, is **GR-069**.
- **A lost lead cannot be saved without a reason** (story 007). Which stage transitions are legal — may a lead move
  backwards? — is **GR-087**, and `uml.md` draws only forward moves, which is a drawing, not a rule.

**Watch for:** E01 is the first thing anyone signs in through. Get the seed users and the README's seeded-users list
agreeing with the sign-in screen — **GR-011** asks whether the login identifier is an email, a username or something
else, and a mismatch here means the demo cannot be signed into from a fresh clone.

### Rakibul — Dev

**Owns:** E03 (010–014) and E05 (022–024).

**Read:** `AGENTS.md` → brief → `instructions.md` → ADR-0001, 0002, 0003, 0007 → `srs.md` → stories 010–014, 022–024.

**The hard parts:**

- **The two roster refusals are rejections, not warnings** (stories 013, 014). A person on approved leave cannot be
  rostered; a person cannot be in two shifts at the same time. With what status code is **GR-045**; a duplicate
  submission's code is **GR-052**.
- **"Two shifts at the same time" is not obviously possible** — 10:00–16:00 and 16:00–22:00 do not overlap. What the
  rule actually refuses is **GR-044**. Ask.
- **Only approved leave makes a person absent.** Pending, refused and cancelled never do. This is the single rule
  E04's eligibility check depends on, so a bug here silently sends leads to people on leave. Whether approving leave
  reassigns that person's open leads is **GR-040**.
- **Leave is counted in working days** — Friday and Saturday are the weekend (ADR-0001).
- **The report uses a month boundary nobody has fixed** (stories 022, 023): which month a lead counts in is
  **GR-029**; the value format and default of `month=` is **GR-030**. "How fast each lead was first contacted" — unit,
  start point and target event — is **GR-071**.
- **Money is in taka, shown with its sign** (ADR-0007, story 024). The numeric type and the rounding rule are
  **GR-057** — ADR-0007 states the currency and the sign and explicitly does not state the type. Which sign is shown is
  **GR-058**.

**Watch for:** E05's target screen is blocked on **GR-072**, the brief's `You decide` item. A human answers that one,
with its reason, in the SRS. Do not build against either reading.

### Minhaz — Trainee

**Owns:** the front end — the six surfaces in `use-cases.md` — and the `e2e/` tests.

**Read, in this order:** `use-cases.md` → the actor table with its **"cannot"** column → `architecture.md` →
`erd.md` → the story whose surface you are building.

**The six surfaces.** Each names four states — empty, loading, error, permission-denied:

1. **Lead list** (req 4) — paged, sortable, filterable.
2. **Lead detail** (req 3) — stage, owner, history.
3. **Quotation and lead editor** (req 2) — quantity, sizes, colours, deadline.
4. **Roster view** (req 8) — the week, with both refusals surfaced as errors.
5. **Check-in and check-out** (req 7) — including the 409 when already checked in.
6. **Target view** (req 12) — own target against own won revenue, in taka with its sign.

**Permission-denied is not optional.** A salesperson must never see another salesperson's lead, and the screen must
show the same not-found state as a record that does not exist — the server answers 404, so the UI must not hint that
anything is there.

**Screen rules that bind every surface** (§Code and Git item 6, §Every HR and CRM item 4): real labels, one style,
readable on a phone, usable with the keyboard. No filler text, no random gradients, no emoji as icons. Bangla works
as well as English, saving through printing.

**Blocked on:** which front end (GR-002), which QA automation tool (GR-075), the label wording in both languages
(GR-070), the page size and default sort (GR-079).

---

## 6. Per-story procedure

Identical for everyone.

1. `git pull`. Four people push here.
2. Read your ADR's **`Read when:`** line, then the ADR.
3. Read your story's acceptance criteria in `aidlc-docs/stories/`.
4. Read `aidlc-docs/aidlc-state.md` for anything raised overnight.
5. **If a criterion carries `Blocked: GR-nnn`, stop on that criterion.** Do not resolve it. Record it and ask.
6. Build vertically: data → rule → endpoint → test, one capability end to end before the next.
7. Every acceptance criterion and edge case gets at least one test, **named after it** (§Test item 1).
8. Ask for authorisation before running build, test, lint or commit.
9. Commit small, conventional prefix, no AI co-author. Push a branch, open a PR. Never push straight to `main`.

**Every `Blocked:` marker is the correct outcome, not a defect.** A marker says "no human ruling behind this value".
No agent resolves one.

---

## 6a. Running a bolt through specsmd

`.specsmd/` is **gitignored** (ruling 7) and is not in the repo. A fresh clone has no framework at
all, so this is step one, once per machine:

```bash
npx specsmd@latest install        # recreates .specsmd/ — agents, skills, templates, scripts
node scripts/generate-specsmd-skills.mjs   # wires them into the agent you are actually using
```

**The installer does not wire itself into every tool.** `.specsmd/manifest.yaml` says
`tools: [copilot]`, so it writes `.github/agents/` and `.github/prompts/` — GitHub Copilot surfaces
that this repository's own `AGENTS.md` does not read. `generate-specsmd-skills.mjs` copies the four
agent personas and the 26 skills into `.puku-cli/agents/` and `.puku-cli/skills/`, adding the
`name` and `description` frontmatter a skill needs to be listed. `.puku-cli/` is gitignored
(`instructions.md` §Code and Git item 5 — never commit an AI tool folder), so **run it on every
machine, and again after every `npx specsmd@latest install`**, which rewrites the sources it copies.
It prints any skill the agent's own Skills table names but does not ship — today that is
`operations/menu.md` and `operations/rollback.md`, so `menu` and `rollback` are not available.

**The three validator scripts need two npm packages that specsmd does not vendor.**
`artifact-validator.cjs`, `status-integrity.cjs` and `bolt-complete.cjs` each `require('fs-extra')`
and `require('js-yaml')` at lines 20–22, 16–18 and 127–129. On a fresh clone they fail with
`Cannot find module 'fs-extra'` until you install them **at the repo root**:

```bash
npm install --no-save fs-extra js-yaml
```

`FleetManagement` carries them in a root `node_modules/` with no `package.json`, which is why the
need is invisible from the script alone. `--no-save` keeps a `package.json` out of a repo that has
none; the two packages are node resolution, not project dependencies.

### The five stages of every bolt

All six bolts are `type: ddd-construction-bolt`, and that type has **five** stages. Read the type
definition before you start — the `bolt-start` skill says "ALWAYS read bolt type first. Never assume
stages or checkpoints":

`.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`

| # | Stage | Artifact | Constraint |
|---|---|---|---|
| 1 | `model` | `ddd-01-domain-model.md` | **FORBIDDEN: reading, analysing or modifying any source code.** Documentation only |
| 2 | `design` | `ddd-02-technical-design.md` | **Same prohibition.** Documentation only |
| 3 | `adr` | `adr-{n}-{slug}.md` — **zero or more** | Optional. Skip when no ADR-worthy decision exists |
| 4 | `implement` | source code | Requires stages 1 and 2 done |
| 5 | `test` | tests + `ddd-03-test-report.md` | Requires stage 4 done. **Ends with the hard gate below** |

**The six `bolt.md` files used to list four stages and skip stage 3.** That is corrected — every
bolt now lists all five. If you read an older copy, re-read.

### The gate that cannot be skipped

Every stage ends with `⛔ HUMAN Checkpoint: Present completion summary and STOP.` The type definition
states it four times and `bolt-start.md` step 8 repeats it. **Never auto-advance.** A stage that runs
straight into the next one has broken the method, and the artifact trail shows it.

### Starting your bolt

```bash
# in your agent, from the repo root
/specsmd-construction-agent --unit="004-lead-assignment" --bolt-id="004-lead-assignment"
```

Omit `--bolt-id` and the agent runs `bolt-list` and **asks which bolt** — it is forbidden from
auto-selecting one. The construction agent also **never creates a bolt file**; if yours is missing,
that is an Inception job, not a Construction one.

What `bolt-start` does, in order, and what you must let it do:

1. **Loads the bolt type definition** and extracts the stages from it. Non-negotiable.
2. **Loads your unit brief** — `memory-bank/intents/001-sutoli-tees-crm-hr/units/{unit}/unit-brief.md`.
3. **Loads agent context** from `.specsmd/aidlc/context-config.yaml` — `standards/tech-stack.md` and
   `standards/coding-standards.md` are `required_context`.
4. **Scans `memory-bank/standards/decision-index.md`** for ADRs whose `Read when:` line names your
   area, and presents them before you proceed.
5. **Flips the bolt file first — before any stage work.** `status: planned → in-progress`,
   `started: {ISO}`, `current_stage: {first-stage}`. Step 6 of the skill calls this NON-NEGOTIABLE:
   "The bolt file must reflect that work has begun before any stage activities start."
6. Executes the stage, writes the artifact, and **stops at the checkpoint**.
7. After each stage, appends to `stages_completed` and moves `current_stage`.

### The last stage — the hard gate

When stage 5 (`test`) finishes, `bolt-start.md` step 10 is a **HARD GATE**. You may not report a bolt
complete without running this and showing its output:

```bash
node .specsmd/aidlc/scripts/bolt-complete.cjs 004-lead-assignment
```

It deterministically: sets the bolt to `status: complete` with a `completed` timestamp; sets
**every story in the bolt's `stories:` array** to `status: complete` and `implemented: true`; flips
the unit to `complete` if all its bolts are complete; flips the intent if all units are. It refuses
to run on a bolt that is not `in-progress`, and on one already `complete`.

**Never hand-edit a story's `status` or `implemented`.** The script is the only writer, and
`status-integrity.cjs` exists to catch a hand edit.

**`--last-stage` is silently ignored.** `bolt-complete.cjs:593` reads
`process.argv['--last-stage']` — indexing an array by a string key, so it is always `undefined` and
`lastStage` is `null`. Pass the bolt id only. This is a framework bug; `.specsmd/` is gitignored and
is not ours to patch.

### The status vocabulary the scripts actually enforce

Read from the scripts, not from the templates — the two disagree.

| Artifact | Terminal value | Where it is enforced |
|---|---|---|
| Story | `status: complete` **and** `implemented: true` | `bolt-complete.cjs:346,356`; `status-integrity.cjs:170` expects `complete, implemented: true` |
| Bolt | `complete` | `bolt-complete.cjs:286` |
| Unit | `complete` when all bolts are; `in-progress` when any is; otherwise `stories-defined` | `status-integrity.cjs:230-242` |
| Intent | `complete` when all units are; `construction` when any is `in-progress`; otherwise `units-defined` | `status-integrity.cjs:307-316` |

**The inception template says the terminal story status is `done`, and that is wrong.**
`.specsmd/aidlc/templates/inception/story-template.md:86` documents `done`; both scripts require
`complete`. `FleetManagement`'s shipped `story-index.md` shows `complete` on all 23 finished stories.
Write `complete`. The contradiction is recorded in `memory-bank/story-index.md` rather than hidden.

### Checking your own work before you push

```bash
node .specsmd/aidlc/scripts/artifact-validator.cjs           # frontmatter and required fields
node .specsmd/aidlc/scripts/artifact-validator.cjs --json    # the same, machine-readable
node .specsmd/aidlc/scripts/artifact-validator.cjs --fix     # repair what it can, then re-run
node .specsmd/aidlc/scripts/status-integrity.cjs             # does the status cascade hold?
node .specsmd/aidlc/scripts/status-integrity.cjs --fix       # repair the cascade, then re-run
```

Run both before every push. They are cheap, they need no database and no Docker, and they catch the
one class of mistake four people working in parallel make constantly: a status that says one thing
while the artifact says another.

**And run the scope guard.** It is a third, separate check and it is the one that protects the
brief rather than the framework:

```bash
node scripts/guard-scope.mjs            # what is staged
node scripts/guard-scope.mjs --all      # every tracked file
node scripts/guard-scope.mjs --selftest # prove the rules still bite
make guard                              # the last two, in one command
```

The two specsmd validators check that your **artifacts** are consistent with each other. The scope
guard checks that your **code** has not drifted from `project-2-sutoli-tees.md`, `instructions.md`
or a human ruling — no eleventh table, no eleventh endpoint, no fifth role, no sixth lead stage, no
wall-clock `now`, no connected sign-in, no disabled linter rule, no gap row closed without a
ruling and a date. It also runs as step 0 of the pre-commit hook and as the `scope` job of CI, and
it has no skip flag. See `docs/guard-rails.md`.

### One bolt at a time, and only your own

- `memory-bank/bolts/{your-bolt}/` is yours. **Do not open another bolt's folder.**
- The construction agent refuses to pick a bolt for you. If you are unsure which one is yours, §1a
  above names it.
- Two people in one bolt is not a thing here. The bolt's `stories:` array is one person's queue.

### The per-bolt command, one line each

```bash
# Kashfia — unit 001, then unit 002 (002 needs 001 complete)
/specsmd-construction-agent --unit="001-access-and-reference" --bolt-id="001-access-and-reference"
/specsmd-construction-agent --unit="002-leads-and-lifecycle" --bolt-id="002-leads-and-lifecycle"

# Rakibul — unit 003 in parallel with Kashfia's 002, then unit 005 after 004
/specsmd-construction-agent --unit="003-shifts-roster-leave-attendance" --bolt-id="003-shifts-roster-leave-attendance"
/specsmd-construction-agent --unit="005-reports-and-targets" --bolt-id="005-reports-and-targets"

# Tareq — unit 004, the critical path, after 002 AND 003
/specsmd-construction-agent --unit="004-lead-assignment" --bolt-id="004-lead-assignment"

# Minhaz — unit 006, after 001–005. He starts on the shell and the two early surfaces meanwhile.
/specsmd-construction-agent --unit="006-web-and-e2e" --bolt-id="006-web-and-e2e"
```

**Bolt 006 has `stories: []` and that is correct.** It delivers the six surfaces and the browser
tests; the 24 stories belong to the five API bolts. `bolt-complete.cjs` skips the story loop for an
empty array and still completes the bolt, the unit and the intent.

### The `blocks` field, read it the right way

`blocks: true` means **"this bolt is blocked"**, not "this bolt blocks others". The template's own
comment states the rule: `blocks: false  # Computed: true if any requires_bolts are incomplete`.
Today `001` is the only bolt with `blocks: false`, and it is the only bolt anyone may start. `006`
is `true` because all five of its `requires_bolts` are `planned`.

---

## 7. Test strategy

| Layer | Where | What |
|---|---|---|
| Unit | `src/tests/SutoliTees.Tests` | Each business rule, away from the database and the network (§Test item 2) |
| API | `src/tests/SutoliTees.Api.Tests` | Every endpoint once with good input, once with bad — check the status code **and** the body (§Test item 3) |
| UI | `e2e/` | The main flows in a real browser; its config starts the app it tests (§Test item 4) |
| Front end | `src/web` | Karma + Jasmine, headless Chromium |
| Manual | `aidlc-docs/construction/qa/` | Test plan, test cases, exploratory, role-based access, bug list, `qa-signoff.md`, `uat.md` (§Test items 9, 10) |

**The QA checkpoints become the regression suite** — QA-01…QA-141 in `aidlc-docs/qa-checkpoints.md`, traced to
acceptance criteria in both directions. One command runs every test, before each push. Every bug you fix gets a test
that would have caught it.

**Write the fewest tests that prove the business rules.** A test exists to prove a rule the brief, `instructions.md`
or an acceptance criterion states — not the framework, not a getter, not a DTO mapping. **A test that would still pass
if the business rule were deleted is a test to delete.** One test per acceptance criterion, plus one per edge case the
criteria depend on, each named after what it proves. The full rule is in `memory-bank/standards/coding-standards.md`
§Testing and in `AGENTS.md`.

**The lock's tests need SQL Server.** Story 019 and the per-minute job run against `SqlServerApiFactory`, skipped
unless `ConnectionStrings__Sutoli` is set; SQLite serves the fast CRUD majority. On SQLite a concurrency test passes
with no lock at all, and the test must fail when the isolation level is dropped.

**A skipped lock test is a green test that proves nothing.** `SqlServerApiFactory.IsAvailable` reads
`ConnectionStrings__Sutoli` and the fixture is **skipped**, not failed, when it is unset. So a run with no
connection string reports green while story 019 and the per-minute job were never executed. **Before you claim
the lock works, read the test output for `Skipped` on `SqlServerApiFactory`** — a green run with skips is not
evidence. `make test-api` inside compose sets the variable, so the containerised run is the real one.

**Coverage targets:** API 80%, web 65%. Whether those are binding or illustrative is **GR-076** — they appear in a
*For example* line. Report per part either way.

**Each developer's own test command, and nobody else's:**

| Dev | Command | Runs |
|---|---|---|
| **Kashfia** | `make test-unit` then `make test-api` | her rules, then her endpoints |
| **Rakibul** | `make test-unit` then `make test-api` | same |
| **Tareq** | `make test-unit`, then `make test-api` **with `ConnectionStrings__Sutoli` set** | the same, plus the SQL Server lock tests that are otherwise skipped |
| **Minhaz** | `make test-web`, then `make test-e2e` | Karma, then Playwright in `chromium` and `phone` |

**Ask before you run any of them.** The command policy is absolute: no build, test, lint, install, migration,
docker command or commit without explicit authorisation.

**Tests are owned like source.** `src/tests/SutoliTees.Tests/{YourArea}Tests.cs` and
`src/tests/SutoliTees.Api.Tests/{YourArea}Tests.cs` — one file per area, named after it. Four people appending
to one `Tests.cs` is the same merge conflict as four people editing one `Program.cs`. See §2a.

---

## 8. The MVP cut line

If the deadline lands before everything is done, cut in this order — and say out loud what you dropped.

| Keep | Cut first |
|---|---|
| E01 access, E02 leads, E03 roster/leave/attendance, **E04 assignment** | E05 reports and targets — but **story 024 is the target screen** the brief's req 12 asks for, so it is not free to drop |
| The per-minute job (story 021) — without it requirement 11 never fires and the demo's second half does not replay | surface 3's polish, not the surface |

**The brief's demo is the acceptance test, and it needs E04 in full:**

> Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the
> one at work. Then a lead left uncontacted moves on after 2 working hours.

That single scenario exercises stories 010, 012, 013, 015, 016, 018 and 021 together. **If E04 is cut, the demo does
not replay and the project fails its own acceptance.** E04 is not negotiable; E05 is.

---

## 9. Escalation

| Situation | Do this |
|---|---|
| A value is not in the brief or `instructions.md` | **Stop. Ask.** Record it in `aidlc-docs/aidlc-state.md`. |
| Two sources look like they conflict | **Escalate.** Do not pick the easier reading. |
| You hit one of the 88 open questions | **Stop. Ask.** Quote the `GR-nnn` id, not a source id. |
| You need a change in another dev's folder | Write it in `aidlc-docs/aidlc-state.md` and ask. **Do not edit their file.** |
| You want to change a decided value | Write it in `aidlc-docs/aidlc-state.md`. That is the only way a decision changes. |
| You want to run build / test / install / lint / commit | **Ask first.** Every time. |
| The trainer's starter files are missing | Ask the trainer. Do not reconstruct them. |
| A specsmd script fails with `Cannot find module 'fs-extra'` | Run `npm install --no-save fs-extra js-yaml` at the repo root. The three scripts require both and specsmd vendors neither — §6a |
| Your bolt's stage list shows four stages | Re-read `.specsmd/aidlc/templates/construction/bolt-types/ddd-construction-bolt.md`. The type has **five**; stage 3 is the optional ADR Analysis. All six `bolt.md` files are corrected |
| You are tempted to write a story's `status` by hand | **Do not.** `bolt-complete.cjs` is the only writer. A hand edit is exactly what `status-integrity.cjs` reports |
| You are tempted to write `status: done` on a story | **Do not.** Both scripts require `complete` + `implemented: true`. The template's `done` is wrong — §6a |
| The `notifications` table has no owner | Correct, and it stays that way until **GR-053** is ruled. Do not invent its columns. §2a |

---

## 10. The per-developer one-page summary

Open this, do the row, close it. Everything above is the detail behind these five lines.

### Kashfia — E01 then E02

```bash
git pull
npx specsmd@latest install && npm install --no-save fs-extra js-yaml
node scripts/generate-specsmd-skills.mjs
/specsmd-construction-agent --unit="001-access-and-reference" --bolt-id="001-access-and-reference"
# stages 1 model → 2 design → 3 adr (optional) → 4 implement → 5 test, human gate after each
node .specsmd/aidlc/scripts/bolt-complete.cjs 001-access-and-reference
# only then:
/specsmd-construction-agent --unit="002-leads-and-lifecycle" --bolt-id="002-leads-and-lifecycle"
```

Owns `Domain/Employees`, `Domain/Customers`, `Domain/Leads`, the four endpoint files, the four
configuration files, `SutoliTeesDbContext.cs`, `Seeder.cs`. Writes `ILeadAssignmentService`'s
**caller**, not its implementation — that is Tareq's.

### Rakibul — E03, then E05 after Tareq's E04

```bash
git pull
npx specsmd@latest install && npm install --no-save fs-extra js-yaml
node scripts/generate-specsmd-skills.mjs
# E03 runs in parallel with Kashfia's E02 — both need only 001
/specsmd-construction-agent --unit="003-shifts-roster-leave-attendance" --bolt-id="003-shifts-roster-leave-attendance"
node .specsmd/aidlc/scripts/bolt-complete.cjs 003-shifts-roster-leave-attendance
# E05 waits for 002 AND 004
/specsmd-construction-agent --unit="005-reports-and-targets" --bolt-id="005-reports-and-targets"
node .specsmd/aidlc/scripts/bolt-complete.cjs 005-reports-and-targets
```

Owns `Domain/Shifts`, `Domain/Roster`, `Domain/Leave`, `Domain/Attendance`, `Domain/Reports`,
`Domain/Targets`, the five endpoint files, the five configuration files.

### Tareq — E04, the critical path, and the shared layer

```bash
git pull
npx specsmd@latest install && npm install --no-save fs-extra js-yaml
node scripts/generate-specsmd-skills.mjs
# blocked until 002 AND 003 are complete. Until then: the interface, and the common/ layer.
/specsmd-construction-agent --unit="004-lead-assignment" --bolt-id="004-lead-assignment"
node .specsmd/aidlc/scripts/bolt-complete.cjs 004-lead-assignment
```

Owns `Domain/Assignment/`, `Jobs/LeadDeadlineJob.cs`, `Common/`, `Program.cs`, `OpenApiWriter.cs`,
`docs/api/openapi.yaml`, the root tooling, and the three `docs/` team documents. **Writes
`ILeadAssignmentService` first** — Kashfia and Rakibul cannot start their endpoints without it.

**E04 is blocked on six human rulings and no developer resolves one**: GR-027, GR-036, GR-037,
GR-038, GR-049, GR-053.

### Minhaz — E06, the surfaces and the browser tests

```bash
git pull
npx specsmd@latest install && npm install --no-save fs-extra js-yaml
node scripts/generate-specsmd-skills.mjs
cd src/web && npm install && cd ../..     # both package-lock.json files are committed
cd e2e && npm install && cd ..
# bolt 006 needs 001–005, but the shell and two surfaces start now
/specsmd-construction-agent --unit="006-web-and-e2e" --bolt-id="006-web-and-e2e"
node .specsmd/aidlc/scripts/bolt-complete.cjs 006-web-and-e2e
```

Owns `src/web/**` and `e2e/**` entirely. **No API developer edits either**, even to fix a proxy path
in `src/web/proxy.conf.json` — ask Minhaz, and keep it in step with `src/web/nginx.conf`.

**Start on the roster view and the target view.** They need only E03's read endpoints and
`GET /targets/me`; the lead surfaces need the assignment to exist.
