# Sutoli_Tees — developer guide

> **Not a hand-in document.** `instructions.md` §Code and Git item 8 says "Write no documents beyond the ones this
> paper lists." This file is not on that list. It exists because the team asked for it. **Delete it, and
> `docs/work-distribution.md`, before the final commit** — or keep them and accept the risk. That is a human call;
> see `aidlc-docs/aidlc-state.md` §Open items.

Read this once, then go to `docs/work-distribution.md` for your assignment.

**Repo:** `C:\Users\BS777\Desktop\Sutoli_Tees` — public, `main`.
**Sources:** `project-2-sutoli-tees.md` (the brief, 12 requirements) and `instructions.md` (the module rules). Nothing
else is a source. Not FleetManagement, not CRM_Quotation_Tool, not any other repo on this machine.

---

## 1. Where the project actually is

**No business code exists. None may be written yet.** `instructions.md` §Plan before code: "Code starts after the plan
and design are approved." Root tooling, the solution, the Docker files and the test projects carry no rule from the
brief, so they may be written now; any file that encodes a business rule may not.

**Seven human rulings landed on 2026-12-22.** `aidlc-docs/a2-answers.md` is still absent and no agent may create one —
the rulings live in `docs/adr/0008`…`0011`, `aidlc-docs/srs.md` §11, `brd.md` §6 and `prd.md` §7. **81 of the 88 rows**
in `aidlc-docs/gap-register.md` are still `open`. Every `Answer` cell in `brd.md` §7, `srs.md` §12 and `personas.md` §9
is still blank.

**The stack is chosen.** Human rulings on 2026-12-22 turned `docs/adr/0008-stack-and-database.md` and
`docs/adr/0009-repo-layout.md` to `Decided`: **.NET 10 minimal API + EF Core + SQL Server 2022 in Docker**, an
**Angular** front end, **Playwright** UI tests, laid out as `src/api`, `src/web`, `e2e`. Two new records —
`docs/adr/0010-serializable-assignment-lock.md` and `docs/adr/0011-auth-deferred.md` — settle the assignment lock and
the deferred sign-in.

**What is still not chosen is just as binding.** 81 of the 88 rows in `aidlc-docs/gap-register.md` are `open`, and
seven were answered. Do not pick a value "temporarily" — a temporary pick becomes the answer the moment code exists.

| Act | Phase | Status |
|---|---|---|
| 1 — BMad | A1 Bootstrap | done — `_bmad/`, `AGENTS.md` |
| 1 — BMad | A2 Analysis | done — brief and `instructions.md` ingested |
| 1 — BMad | A3 Business documents | done in `.md` — BRD, personas, SRS, PRD, epics, 24 stories, QA-01…QA-141, 9 ADRs, 4 diagrams |
| 1 — BMad | A4 Gap consolidation | done — `gap-register.md`, 88 rows; 7 answered 2026-12-22, 81 `open` |
| — | **Human ruling gate** | **partly passed** — seven rulings landed 2026-12-22; the E04 blockers are still open |
| 2 — Build | Construction | not started |
| 2 — Build | Test / QA / UAT | not started |
| 2 — Build | Deploy / present / hand in | not started |

---

## 2. The one rule that breaks everything if you break it

**Transcribe, never re-decide.**

A value is written only if `project-2-sutoli-tees.md` or `instructions.md` states it. If you think a value is wrong,
**do not change it and do not work around it** — write it in `aidlc-docs/aidlc-state.md` and ask.

Concretely, these are the *only* numbers you may use:

| Number | Source |
|---|---|
| 100–500 pieces per order; 5 sales staff (2 senior); 6 print operators | brief |
| Shifts 10:00–16:00 and 16:00–22:00 | brief |
| 300-piece lead; 100 pieces (seniority gate); 2 working hours; 21:30 Thu → 11:30 Sun; six days | brief |
| Every minute (the background job) | brief |
| 3–4 people; 20 minutes; 150 words; at least 8 stories; 4 folders deep; complexity 15; under 5% duplication | `instructions.md` |
| API 80%, web 65% coverage | `instructions.md` §Test item 8 |

Everything else — every status code beyond the five listed, every column type, every page size, every timeout, every
seed figure, every target amount — is an open question with a `GR-nnn` id.

**Never write to an answer record.** There isn't one, and creating one is the one thing that would let an agent
invent a value and call it a decision.

**This rule is now enforced, not just stated.** `scripts/guard-scope.mjs` refuses a commit whose staged lines drift
from the brief — an eleventh table, an eleventh endpoint, a fifth role, a sixth lead stage, wall-clock now, connected
sign-in, a disabled linter rule, or a gap row closed without a ruling and a date. It runs as step 0 of the pre-commit
hook, as `make guard`, and as the `scope` job of CI. It has no skip flag. The rules and their sources are in
`docs/guard-rails.md`.

What it cannot catch is a value you pick while *reading* — a status code for a case the brief left open, a threshold
you misremembered. That is why the human gate at every specsmd stage exists, and why §6a says never to auto-advance.

---

## 3. What is settled — build against these, they are safe

Transcribed from the two sources and recorded in `docs/adr/0001`…`0007`, each `Decided`, each with a `Read when:` line.

| Rule | ADR |
|---|---|
| Working days only; Friday and Saturday are the weekend | 0001 |
| Judge dates and deadlines in Dhaka time (UTC+6) | 0002 |
| Each user sees only their own records; a manager only their team's; anyone else's answer 404 | 0003 |
| A lead is assigned inside a lock; one owner per open lead | 0004 |
| Eligibility is rostered **and** checked in **and** not on approved leave; 100+ pieces → senior only; fewest open leads, then longest wait | 0005 |
| The 2-working-hour clock counts shift hours on working days only | 0006 |
| Money is in taka (BDT), shown with its sign | 0007 |
| .NET 10 minimal API, EF Core, SQL Server 2022 in Docker, Angular, Playwright | 0008 |
| Several apps, each in its own folder: `src/api`, `src/web`, `e2e` | 0009 |
| The assignment lock is a `SERIALIZABLE` transaction | 0010 |
| Sign-in is set up but **not connected** — every route is open | 0011 |

Also fixed by the sources, with no ADR needed: the four roles (`owner`, `sales manager`, `salesperson`, `operator`);
the 10 tables; the 10 endpoints exactly as written with no version prefix; the five stages (`new`, `contacted`,
`quotation`, `won`, `lost`); a lost lead needs a reason; only approved leave makes a person absent; a checked-out
salesperson counts as away mid-shift; valid errors are 422 (naming the bad fields), 401, 403, 404, 409 — never a
crash.

**Read your ADR's `Read when:` line before you touch that area.**

---

## 4. What is not settled — do not guess

The full list is `aidlc-docs/gap-register.md`. These seven cost the most per wrong guess:

| ID | Question | Why guessing is expensive |
|---|---|---|
| ~~GR-001…004~~ | **Answered 2026-12-22** — .NET 10 + EF Core + SQL Server, Angular, Playwright, three parts. See ADR-0008 and ADR-0009. | — |
| **GR-027** | Storage and display zones; are shift times wall-clock or UTC instants | The 21:30 Thu → 11:30 Sun example silently stops reproducing and every deadline test fails like an off-by-one |
| ~~GR-048~~ | **Answered 2026-12-22** — a `SERIALIZABLE` transaction. See ADR-0010. **Its tests must run against SQL Server: SQLite serialises writes, so the test would pass with no lock at all.** | — |
| **GR-049** | Status code when nobody eligible is checked in | The checker's API tests assert status codes; a wrong one is a visible contract break |
| **GR-037** | Who "the next eligible salesperson" is when the next one is also unavailable | The lead either stalls forever or circulates forever — the exact failure the brief was written to stop |
| **GR-036** | Whether the 2-hour clock starts at creation or at assignment | The demo scenario does not replay |
| **GR-053** | The in-app notice mechanism | Requirements 9, 10 and 11 each end in a notice; drop the delivery half and the demo shows a lead moving with nobody told |

**GR-072 is answered.** The brief's single `You decide` item — whether the target counts won leads or confirmed orders —
was ruled on 2026-12-22: **won leads**, with the reason written at `aidlc-docs/srs.md` §11 as §Plan before code item 6
requires. Two questions survive it and are still open: which month a lead counts in (GR-029, GR-030) and what a lead's
money amount is (OQ-18).

**If your work hits one: stop and ask.** Do not pick the easier reading.

---

## 5. Missing deliverables — the paper requires these and they do not exist

Checked on disk 2026-12-22. **Root tooling, the solution, the Docker files, the pre-commit hook and
CI now exist** — the earlier version of this table listed them as missing, which was true before the
scaffold landed and is false now.

| Missing | Required by |
|---|---|
| **`.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`** | §Before you start item 5 — "the starter has it". **No `.aidlc/` directory exists.** |
| **`.xlsx` twins of every business document** | §Plan before code item 2 |
| **`aidlc-docs/construction/qa/`** — test plan, test cases, exploratory, role-based access, bug list, `qa-signoff.md`, `uat.md` | §Test items 9, 10 |
| **`aidlc-docs/operations/deployment-plan.md`** | §Deploy item 1 |
| **`docs/api/openapi.yaml`** + Postman collection and 3 environments | §Build items 1, 2. **The file is generated, not written** — run `make openapi` once. Until it exists, `make test-api` fails on `the_committed_document_matches_the_generated_one`, which throws `FileNotFoundException` |
| **`src/web/package-lock.json` and `e2e/package-lock.json`** | §Code and Git — "keep the lock file committed". **Both are absent, and `Dockerfile:81`, `:108`, `:123` each `COPY` them before `npm ci`, so the front-end half of the stack cannot build at all.** Create them with `npm install` in each folder |
| **`README.md`** (150+ words, Setup / Usage / Test), `SUBMISSION.md` | §Hand in items 1, 2 |
| **`presentation/` as a PDF** | §Present item 1 |

**Two of these block `make test` on a fresh clone** — the OpenAPI document and the two lock files.
The API half is not blocked by either: the `sdk` stage copies no lock file and deliberately does not
`COPY` `docs/api/openapi.yaml` (`Dockerfile:31` says why), so `make test-unit` and the non-drift
API tests run. See `docs/work-distribution.md` §3, items 0.10 and 0.11.

**What now exists, and is no longer on this list:** `Makefile`, `Dockerfile`, `docker-compose.yml`,
`.env.example`, `.gitignore`, `.gitattributes` (with `*.md text eol=lf`, verified `eol: lf` on
`aidlc-docs/uml.md`), `.github/workflows/ci.yml`, `.githooks/pre-commit`, `coverlet.runsettings`,
`sonar-project.properties`, `SutoliTees.slnx`, the `src/api` / `src/tests` / `src/web` / `e2e` trees,
and the request-flow `sequenceDiagram` at
`aidlc-docs/inception/application-design/sequence.md`.

**On the missing `.aidlc/`:** `AGENTS.md` forbids borrowing FleetManagement's copy — it self-declares "Reconstructed,
not the original". Get the real rules from the trainer's starter. Do not reconstruct them.

---

## 6. How to operate the method

### 6.1 The method: AWS AI-DLC, with specsmd installed by a human ruling

`instructions.md` §Before you start item 5 names **AWS AI-DLC**, driven from
`.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`, with BMad agents writing the business documents inside its
requirement and story stages. **That is still the method this project runs.**

**specsmd is installed here too, by a human ruling on 2026-12-22.** It is not named anywhere in the paper, so until
that ruling it was correctly treated as a default nobody had chosen. It now is chosen. What it adds is a
`memory-bank/` — intents, units, stories, bolts and standards — so each of the four developers opens one file and sees
their own queue.

**How the two fit together, and which one wins:**

| | |
|---|---|
| `aidlc-docs/` | **The source of truth.** BRD, personas, SRS, PRD, epics, the 24 stories, QA-01…QA-141. The checker reads these. |
| `memory-bank/` | **Generated from `aidlc-docs/`.** Units, stories, bolts and standards are derived from the documents above — they are an elaboration, not a second opinion. |

**Where the two disagree, `aidlc-docs/` wins.** `memory-bank/` never introduces a value `aidlc-docs/` does not carry.
Every story in `memory-bank/` matches its `aidlc-docs/stories/` counterpart by number and by acceptance criteria, and
every `Blocked: GR-nnn` marker travels with it.

`.specsmd/` itself is **gitignored** — it is an AI tool folder, and §Code and Git item 5 forbids committing one. It is
reproducible on a fresh clone with `npx specsmd@latest install`. `memory-bank/` **is** committed, because it holds
project artifacts rather than tool settings.

### 6.2 BMad — already installed, how to run it

`_bmad/config.toml` reads `project_name = "Sutoli_Tees"`, `output_folder = "{project-root}/aidlc-docs"`. BMad agent
skills live under `C:\Users\BS777\.agents\skills\`, not in this repo.

Every `_bmad/scripts/*.py` carries a PEP-723 header, so plain `python` misses the dependencies. Use `uv run`:

```bash
uv run "_bmad/scripts/resolve_config.py" --project-root "." --key core.project_name --key core.output_folder
uv run "_bmad/scripts/setup_check.py" --project-root "."
```

### 6.3 The stages and their gates

`instructions.md` §Before you start item 5: AI-DLC runs the stages and its approval gates. §Before you start item 6:
**answer every AI-DLC question in its `[Answer]:` line, and keep `aidlc-docs/aidlc-state.md` and `aidlc-docs/audit.md`
current from the first prompt.**

The gate before any code:

1. Every blocking question in `gap-register.md` §1 has a human answer in its `[Answer]:` line.
2. ADR-0008 and ADR-0009 have moved from `Proposed` to `Decided`.
3. The `You decide` item is answered, with its reason, in the SRS.
4. The plan and design are approved by a human.

Until all four hold, `src/` stays absent.

### 6.4 Build, test, install, commit — ask first, every time

**Never run a build, a test, an install, a lint, a typecheck, a migration, a docker command or a commit without
explicit human authorisation.** The scaffold exists — `src/api`, `src/tests`, `src/web`, `e2e`, the `Makefile`, the
`Dockerfile`, the compose file and the pre-commit hook are all on disk — but **nothing has been built, installed or
run**, and the 80% / 65% coverage figures are **targets**, not measurements.

**Two files must exist before `make test` can pass on a fresh clone:** `docs/api/openapi.yaml` (created by
`make openapi`) and the two `package-lock.json` files (created by `npm install` in `src/web` and in `e2e`).
Both are on §5. The API unit tests are not blocked by either.

**`make install` writes `core.hooksPath` into the local git config** — a per-machine setting, never committed. It is
the one command that changes your machine rather than the repo, so it is worth saying out loud before it runs.

**Every target goes through Docker**, so Docker is the only prerequisite — the `Makefile` says so at line 2. But two
rules about how a command reaches a container break confusingly if you fight them:

- `compose run <service> <args>` **appends** `<args>` to the image's `ENTRYPOINT`. The `test` image's entrypoint is
  already a full `dotnet test …`, so any target passing its own dotnet command overrides it with
  `--entrypoint dotnet`. The `Makefile` does this on every such line.
- Only the `test` image has the .NET SDK. `api` is the SDK-less `runtime` stage, so `dotnet restore`, `dotnet run`
  and `dotnet ef` **cannot** run there. Every SDK command goes to the `test` service.

**Three compose profiles** keep the one-shot services out of `docker compose up`: default is `api`, `web`, `db`;
`test` adds `test`, `web-test`, `e2e`; `sonar` adds `sonarqube`. A 2 GB analysis server is not part of
"one command starts the app".

**The full per-part getting-started is `docs/getting-started.md`.**

### 6.5 Git

- `git pull` first — four people push here.
- Conventional prefix: `feat`, `fix`, `refactor`, `docs`, `test`, `chore`.
- **No AI tool as commit co-author.** Read every line before you commit; be able to explain it.
- Never commit `.env`, a password, a key or a token. Old commits are scanned too. The pre-commit hook scans staged
  files for `.env`, `*.pem`, `*.key`, `*.p12`, `*.pfx` and refuses the commit.
- Never commit `.claude/` or `.specsmd/`. `_bmad/` is **not** committed either — a human ruled on 2026-12-22
  (GR-082) that neither `_bmad/` nor `.specsmd/` is committed, and `memory-bank/` **is**. That ruling conflicts with
  the §Hand in checklist item "`_bmad/` is committed", and the conflict is recorded in `aidlc-docs/audit.md` rather
  than hidden.
- **The pre-commit hook has no `--no-verify` escape and must not be given one.** §Code and Git 4 forbids switching a
  rule off to hide a warning. It runs a staged-file secret scan, `dotnet format --verify-no-changes`,
  `dotnet build --warnaserror` and `npm --prefix src/web run lint`, in that order. Activate it with `make hooks`.
- Keep the repo public until the results are out. **Only the last commit before the deadline is counted.**

---

## 7. What each of you owns

Full detail in `docs/work-distribution.md`. One line each:

| Dev | Level | Owns | Stories |
|---|---|---|---|
| **Tareq Haider** | Senior | E04 lead assignment + the shared `common/` layer + the method setup | 015–021 |
| **Kashfia** | Dev | E01 access, employees, customers + E02 lead lifecycle | 001–009 |
| **Rakibul** | Dev | E03 shifts, roster, leave, attendance + E05 reports and targets | 010–014, 022–024 |
| **Minhaz** | Trainee | the front end — the six surfaces in `use-cases.md` — and the e2e tests | — |

**Nobody edits a file another person owns.** Need a change there? Write it in `aidlc-docs/aidlc-state.md` and ask.

**Ownership is by path, and `docs/work-distribution.md` §2a is the table.** It names every writable path, its single
owner, the shared files that need a named custodian (`SutoliTeesDbContext.cs` → Kashfia, `Program.cs` → Tareq,
`Seeder.cs` → Kashfia with one partial per unit, the root tooling → Tareq), and the three cross-unit seams where a
call crosses a boundary in exactly one direction.

**The `notifications` table has no owner, and that is recorded rather than papered over.** Nine of the brief's ten
tables are owned; unit 004 originates all three notices and owns no table, unit 006 puts the notice surface out of
scope, and GR-053 leaves the mechanism open. Nobody may write that table until a human rules.

---

## 8. Where everything is

| | |
|---|---|
| The brief (read-only) | `project-2-sutoli-tees.md` |
| The module rules (read-only) | `instructions.md` |
| Policy | `AGENTS.md` |
| **The 88 open questions** | `aidlc-docs/gap-register.md` — quote the `GR-nnn` id |
| BRD · personas · SRS · PRD | `aidlc-docs/brd.md` · `personas.md` · `srs.md` · `prd.md` |
| Epics · 24 stories · QA checkpoints | `aidlc-docs/epics.md` · `stories/001…024` · `qa-checkpoints.md` |
| Diagrams | `aidlc-docs/inception/application-design/` — `architecture.md`, `erd.md`, `uml.md`, `use-cases.md` |
| Decisions | `docs/adr/0001`…`0011`, each with a `Read when:` line, indexed in `docs/adr/README.md` and in `memory-bank/standards/decision-index.md` |
| Working state · decision log | `aidlc-docs/aidlc-state.md` · `aidlc-docs/audit.md` |
| Work split | `docs/work-distribution.md` |
| Per-part getting started | `docs/getting-started.md` |
| **The guard rails** | `docs/guard-rails.md` — the eight enforced rules, their sources, and what to do when the guard is wrong |
| The specsmd artifact tree | `memory-bank/` — 6 units, 24 stories, 6 bolts, `story-index.md` with the `Owner` column |

**Quote `GR-nnn`, never a source id.** `brd.md` OQ-15, `srs.md` OQ-15 and `personas.md` OQ-45 are three different
questions.

---

## 9. Things that bite

- **CRLF breaks Mermaid silently.** `.gitattributes` now carries `*.md text eol=lf`, verified `eol: lf` on
  `aidlc-docs/uml.md`. Do not remove the rule — there are eight Mermaid blocks across the documents, and a CRLF
  breakage looks like a syntax error in the diagram, not a line-ending problem.
- **A green test run can be a lie.** `SqlServerApiFactory` is **skipped**, not failed, when
  `ConnectionStrings__Sutoli` is unset. Story 019 and the per-minute job are the lock's only evidence, and on
  SQLite they would pass with no lock at all. **Read the output for `Skipped` before you claim the lock works.**
- **The framework's templates disagree with its scripts on the terminal story status.** The inception template says
  `done`; `bolt-complete.cjs` and `status-integrity.cjs` require `complete` + `implemented: true`. **Write
  `complete`.** The scripts win — `memory-bank/story-index.md` records the contradiction.
- **The validator scripts need `fs-extra` and `js-yaml`, which specsmd does not vendor.** On a fresh clone they fail
  with `Cannot find module 'fs-extra'`. Fix: `npm install --no-save fs-extra js-yaml` at the repo root.
- **`bolt-complete.cjs --last-stage` is silently ignored.** Line 593 indexes `process.argv` by a string key, so the
  flag is always `undefined`. Pass the bolt id only. `.specsmd/` is gitignored and is not ours to patch.
- **`compose run <svc> <args>` appends to `ENTRYPOINT`.** A `dotnet` command must go through
  `--entrypoint dotnet`, or you get `dotnet test SutoliTees.slnx … dotnet test src/tests/…`.
- **A blank answer counts as missing.** No unfilled template placeholder may survive in `aidlc-docs/` or `README.md`.
- **No status field on a BMad story.** Stories carry no `status:` key.
- **`Cancelled` is not a stage here.** The five stages are `new`, `contacted`, `quotation`, `won`, `lost` — no more.
- **`Blocked: GR-nnn` is the correct outcome, not a defect.** A marker says "no human ruling behind this value". No
  agent resolves one.
- **The paper's example path is not this repo's path.** §Plan before code item 2's example names
  `aidlc-docs/inception/requirements/brd.md`; the actual file is `aidlc-docs/brd.md`. Which one the checker reads is
  GR-084.
- **The customer never touches the system.** The brief names no customer-facing surface — no portal, no email.
- **Out of scope:** hiring, performance reviews, payroll, printing work, point of sale, stock, online shop,
  accounting, commissions. Do not build them because a sibling project has them.

---

## 10. When you are stuck

| Situation | Do this |
|---|---|
| A value is not in the brief or `instructions.md` | **Stop. Ask.** Record it in `aidlc-docs/aidlc-state.md`. |
| Two sources look like they conflict | **Escalate.** Do not pick the easier reading. |
| You need a change in another dev's area | Write it in `aidlc-docs/aidlc-state.md` and ask. **Do not edit their file.** |
| You want to change a decided value | Write it in `aidlc-docs/aidlc-state.md`. That is the only way a decision changes. |
| You want to run build / test / install / commit | **Ask first.** Every time. |
| The trainer's starter files are missing | Ask the trainer. Do not reconstruct `.aidlc/`, `.gitignore` or `SUBMISSION-FORMAT.md`. |
