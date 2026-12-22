# AI-DLC state — Sutoli_Tees

Last updated: 2026-12-22

**No human decision record exists for this project.** `aidlc-docs/a2-answers.md` is absent, and no agent may create it.
Every open question in `aidlc-docs/gap-register.md` is unanswered.

---

## Where we are

| Act | Phase | Status |
|---|---|---|
| 1 — BMad | A1 Bootstrap | ✅ done — `_bmad/` installed, `AGENTS.md` written, `core.output_folder` points at `aidlc-docs/` |
| 1 — BMad | A2 Analysis | ✅ done — the brief and `instructions.md` ingested into `aidlc-docs/notes/` |
| 1 — BMad | A3 Business documents | ✅ written — BRD, personas, SRS, PRD, epics, 24 stories, QA-01 … QA-141, 9 ADRs and 4 design diagrams. The Excel twins and the manual QA files are missing. |
| 1 — BMad | A4 Gap consolidation | ✅ done — `aidlc-docs/gap-register.md`, 88 questions, all `open` |
| — | Handoff gate | ⬜ not checked — Act 2 may not start |
| 2 — Construction | B1 Inception | ⬜ not started |
| 2 — Construction | B2 Construction | ⬜ not started — no code may be written before the plan and design are approved |
| 2 — Construction | B3 Operations | ⬜ not started |

`instructions.md` §Plan before code: "Code starts after the plan and design are approved."

---

## Artifacts that exist

Verified on disk 2026-12-22. Nothing below is planned; every path was read.

### Source of truth (read-only)

- `project-2-sutoli-tees.md` — the brief. 12 requirements, the tech-spec table, the `You decide` item, the non-goals, the demo scenario.
- `instructions.md` — the module ruleset. Before you start, Plan before code, Build, Every HR and CRM project, Test, Deploy, Code and Git, Present, Hand in.

### Policy and tooling

- `AGENTS.md` — the policy block, the file map, the running-and-verifying section, the conventions and the known pitfalls.
- `_bmad/config.toml` — `project_name = "Sutoli_Tees"`, `output_folder = "{project-root}/aidlc-docs"`, `repo_topology = "monorepo"`.
- `_bmad/scripts/` — 12 Python scripts, each with a PEP-723 header; they need `uv run`, not plain `python`.
- `_bmad/method/scripts/` — `frontmatter.py`, `spec_lint.py`, `tickets.py`.
- `_bmad/custom/`, `_bmad/render/` — each with its own `.gitignore`.
- `_bmad-output/` — **empty directory**, left over from before `output_folder` was repointed. See GR-083.

### Analysis

- `aidlc-docs/notes/project-2-sutoli-tees.md` — the ingested brief, 83 lines.
- `aidlc-docs/notes/instructions.md` — the ingested module ruleset, 132 lines.

### Business documents

- `aidlc-docs/brd.md` — 286 lines. `BMAD agent: Analyst`. BR-1 … BR-12, MR-1 … MR-7, the traceability chain, the undecided `You decide` item, OQ-1 … OQ-44 all with a blank Answer column.
- `aidlc-docs/personas.md` — 200 lines. `BMAD agent: Analyst`. Five personas (owner, sales manager, salesperson, operator, customer), each with a "cannot" table traced to its source; OQ-45 … OQ-52.
- `aidlc-docs/srs.md` — 720 lines. `BMAD agent: Architect`. SRS-001 … SRS-109, each with a source and a verification method; OQ-01 … OQ-41; §11 records the `You decide` item as **NOT DECIDED**.
- `aidlc-docs/prd.md` — 317 lines. `BMAD agent: PM`. CAP-1 … CAP-19, the epic map, and §8 OKRs whose target bands are all `[set at the A3 HITL — sponsor owns the band]`. Every open value carries a `Blocked:` marker citing the BRD, SRS or personas register; the PRD opens no register of its own.
- `aidlc-docs/epics.md` — 241 lines. `BMAD agent: PO`. E01 … E05 and a 24-story index, each row naming its BR, MR, SRS clause and `Blocked on` list.
- `aidlc-docs/stories/001` … `024` — 24 files, one per story. `BMAD agent: PO`. Each carries Given / When / Then acceptance criteria and a `Proven by` list naming its QA checkpoint ids. **No story carries a status field** — `epics.md` §8 states status lives only on the memory-bank story in Act 2.
- `aidlc-docs/qa-checkpoints.md` — 630 lines. `BMAD agent: PO`. QA-01 … QA-141, traced to acceptance criteria in both directions. §8 lists the manual QA files as required and not yet written; §9 ranks what blocks the most checkpoints.

### Decision records

- `docs/adr/0001-working-days-and-weekend.md` — **Decided**
- `docs/adr/0002-dhaka-time-for-judging.md` — **Decided**
- `docs/adr/0003-ownership-scope-and-404.md` — **Decided**
- `docs/adr/0004-lead-assignment-inside-a-lock.md` — **Decided**
- `docs/adr/0005-assignment-eligibility-and-tie-break.md` — **Decided**
- `docs/adr/0006-two-working-hour-deadline-clock.md` — **Decided**
- `docs/adr/0007-money-in-taka.md` — **Decided**
- `docs/adr/0008-stack-and-database.md` — **Proposed — awaiting human ruling**
- `docs/adr/0009-repo-layout.md` — **Proposed — awaiting human ruling**

ADR-0001 … 0007 transcribe rules the brief and `instructions.md` already state; each closes with a "Left open" section.
ADR-0008 and ADR-0009 are placeholders: they record what the choice would unblock and recommend nothing.

### Design diagrams

- `aidlc-docs/inception/application-design/architecture.md` — 122 lines. `BMAD agent: Architect`. One Mermaid flowchart; no technology named anywhere.
- `aidlc-docs/inception/application-design/erd.md` — 160 lines. `BMAD agent: Architect`. One Mermaid `erDiagram` over the 10 named tables; no column type, key, index or constraint drawn.
- `aidlc-docs/inception/application-design/uml.md` — 161 lines. `BMAD agent: Architect`. Four diagrams: lead lifecycle, leave lifecycle, attendance, assignment decision.
- `aidlc-docs/inception/application-design/use-cases.md` — 178 lines. `BMAD agent: UX Designer`. One Mermaid flowchart with an actor column and a system boundary.

### Foundation (this pass)

- `aidlc-docs/gap-register.md` — 88 consolidated open questions, `GR-001` … `GR-088`, merged from 93 numbered source rows across the BRD, SRS, personas and the four diagrams, plus two questions the PRD raised.
- `aidlc-docs/audit.md` — the append-only decision log.

### Developer-facing (not hand-in documents)

- `docs/developer-guide.md` — read order, the seven settled ADRs, the seven highest-cost open questions, the missing deliverables, how to operate AI-DLC and BMad, git rules, per-developer ownership, escalation.
- `docs/work-distribution.md` — the four-developer split by source subtree, the dependency order, the nine pre-code tasks, per-developer detail, the per-story procedure, the test strategy, the MVP cut line.

**Neither is on `instructions.md`'s document list.** §Code and Git item 8 says "Write no documents beyond the ones this
paper lists." Both carry a banner saying so. Whether they are deleted before the final commit is a human call.

---

## Artifacts that do not exist yet

Checked on disk 2026-12-22. None of these exists in any form.

| Path | Required by |
|---|---|
| `aidlc-docs/qa-checkpoints.md` | §Plan before code item 1.8 — **now written**, QA-01 … QA-141. Its own §8 lists the manual QA files below as required and not yet written. |
| `aidlc-docs/*.xlsx` | §Plan before code item 2 — the Excel twins of the business documents |
| `aidlc-docs/construction/qa/test-plan.md` | §Test item 9 |
| `aidlc-docs/construction/qa/` test cases | §Test item 9 |
| `aidlc-docs/construction/qa/` exploratory and role-based access testing | §Test item 9 |
| `aidlc-docs/construction/qa/` bug list | §Test item 9 |
| `aidlc-docs/construction/qa/qa-signoff.md` | §Test item 9 |
| `aidlc-docs/construction/qa/uat.md` | §Test item 10 |
| `aidlc-docs/operations/deployment-plan.md` | §Deploy item 1 |
| `docs/api/openapi.yaml` | §Build item 1 |
| `docs/api/postman/collection.json` and its three environment files | §Build item 2 |
| `README.md` | §Hand in item 1 |
| `SUBMISSION.md` | §Hand in item 2 |
| `presentation/` (PDF) | §Present item 1 |
| `Makefile` | §Test item 5 |
| `docker-compose.yml` | §Build item 5 |
| `Dockerfile` and its `.dockerignore` | §Build item 5, item 12 |
| `.env.example` | §Build item 6 |
| `.gitignore` | §Build item 12 — see GR-086 |
| `.github/workflows/ci.yml` | §Deploy item 1 |
| `src/` | no code before the plan and design are approved |
| `tests/unit/`, `tests/api/` | §Test item 7 |
| `e2e/` | §Test item 4 |
| `memory-bank/` | not required by this paper |

---

## Open items

Every row of `aidlc-docs/gap-register.md` is open. These are the ones that block the most work per answer.

| ID | Question | What it blocks |
|---|---|---|
| **GR-001 … GR-004** | The stack: back end, front end, database, and one app or several. | Everything technical. `SUBMISSION.md`, the OpenAPI file, the migrations, the Dockerfile and compose file, the test runner, the coverage command, the linter, `.env.example`, the password hashing algorithm. ADR-0008 and ADR-0009 stay `Proposed` until this is answered. |
| **GR-027** | Storage and display zones: is the company's display zone Dhaka, and are the shift times wall-clock or UTC instants? | Every timestamp column, the deadline arithmetic, every screen that shows a time, the roster and report boundaries. ADR-0002 fixes the judging zone and leaves this open on purpose. |
| **GR-048** | The concurrency-token shape for the assignment lock. | The assignment transaction, the per-minute job's reassignment, and both concurrency tests (SRS-059, SRS-060). ADR-0004 names the requirement, not the mechanism. |
| **GR-049** | The status code `POST /leads` returns when nobody eligible is checked in. | The lead-creation error path, its API test, and the story's acceptance criterion. |
| **GR-037** | Who "the next eligible salesperson" is, and what happens when the next candidate is also unavailable. | The per-minute job, the reassignment rule, `lead_owner_history`, the manager notice, and the second half of the demo. |
| **GR-036** | Whether the 2-working-hour clock starts at lead creation or at assignment. | The deadline calculation, what the job stores, the deadline test, and the demo's second half. |
| **GR-053** | The in-app notice mechanism: storage, delivery, surfacing, read state, retention. | Requirements 9, 10 and 11 each end in a notice. The `notifications` table, the front-end notice surface, and three acceptance criteria. |
| **GR-072** | The brief's single `You decide` item: won leads or confirmed orders. | Requirement 12, `GET /targets/me`, the target screen, and the choice-and-reason that §Plan before code item 6 requires **in the SRS**. |
| **GR-082** | Is `_bmad/` committed or not? | The hand-in checklist. §Plan before code item 4 requires it; §Code and Git item 5 forbids AI tool folders. |
| **GR-084** | Where the checker reads the business documents, and whether the Excel twins are mandatory. | Every business document's path; whether `.xlsx` twins must be produced. |
| **GR-085** | The AI-DLC rules are absent — there is no `.aidlc/` directory. | The AI-DLC workflow itself and its approval gates. `AGENTS.md:33` forbids borrowing FleetManagement's copy. |
| **GR-086** | The starter's own files are absent — no `.gitignore`, `.gitattributes`, `Makefile.example`, `SUBMISSION.md` or `SUBMISSION-FORMAT.md`. | The `.gitignore` that must cover `.env` and every AI tool folder, the permitted-spelling list, and the submission template. |
| **GR-087** | Which stage transitions are legal — may a lead move backwards? | `PATCH /leads/{id}/stage`'s validation, the lead lifecycle state machine, its unit test, story 006. `prd.md:63` raises it and records that no source states it. |
| **GR-088** | The seven OKR target bands in `prd.md` §8, all left `[set at the A3 HITL — sponsor owns the band]`. | The release acceptance thresholds and the UAT exit criteria. |

---

## Rules that bind every agent

Transcribed from `instructions.md` and `AGENTS.md`. Not negotiable by any agent.

### Decisions

- **Transcribe, never re-decide.** An ADR or a document records what the brief and `instructions.md` state. It never chooses between two readings of them.
- **Never invent a number, a threshold, a status code, a role, an enum or a time value** the brief does not supply. If it is not in `project-2-sutoli-tees.md` or `instructions.md`, it is an open question.
- **Never write to the human's answer record.** `aidlc-docs/a2-answers.md` does not exist and must not be created. Every AI-DLC question is answered in its `[Answer]:` line by a human.
- **Where the paper says "You decide"**, the choice and its reason belong in the SRS — written by a human, not by an agent.
- **Never switch off a linter rule to hide a warning.** Fix the code.
- **Never hand-edit `.aidlc/aidlc-rules/`.** The AI-DLC rules are read, not modified. (The directory is currently absent — GR-085.)

### Documents

- **Markdown only, LF line endings.** No other format may be added beyond the ones the paper lists.
- **Never write documents beyond the ones the paper lists.** `AGENTS.md` is the one exception.
- **Never leave a `<...>` template line** in `aidlc-docs/` or `README.md`. A blank answer counts as missing.
- **Every business document, requirements through stories, carries a `BMAD agent:` line** with the agent's name.
- **No status field on a BMad story.** Stories carry no `status:` key.
- **Never hand-edit generated output.** BMad output is regenerated, not patched.
- **Never copy another team's repo or documents**, and never copy from a sibling project on this machine.
- **Every business need traces to a test**: business need → feature → requirement → story → acceptance criterion → test. The SRS shows the chain.

### Commands

- **Never run a build, a test, an install, a lint, a typecheck, a migration or a commit without explicit human authorisation.** This covers `build`, `test`, `watch`, `lint`, `typecheck`, `tsc`, `npm test`, `pnpm install`, `docker build`, `docker compose up` and every equivalent.
- Nothing in this project has been built, installed or tested. There is no code.

### Git

- **Never commit `.env`, a password, a key or a token.** Old commits are scanned too.
- **Never commit an AI tool folder other than `_bmad/`** — `.claude/`, `.specsmd/` and their skills and settings are forbidden. Whether `_bmad/` itself is committed is **open** (GR-082).
- **Never name an AI tool as a commit co-author.** Read every line before committing and be able to explain it.
- **Commit in small steps**, each message starting with `feat`, `fix`, `refactor`, `docs`, `test` or `chore`.
- **Keep the repo public until the results are out.** Only the last commit before the deadline is counted.
- **Never use a package with a known high or critical security hole**, and keep the lock file committed.

### Code

- **No code before the plan and design are approved.** The order is requirements → BRD → PRD → SRS → personas → epics → user stories with acceptance criteria → QA checkpoints.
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
- **Branch:** `main`, tracking `origin/main`.
- **Last commit:** `1d2e1e3 Add project brief and build instructions`.
- **Uncommitted:** `AGENTS.md`, `_bmad/`, `aidlc-docs/`, `docs/` are all untracked. Nothing has been committed since the starter commit.

## Work distribution

`docs/work-distribution.md` splits the build by source subtree — one owner per vertical slice, one set of folders each.
The split is recorded and can be read, but **no code may be written** until the §3 pre-code tasks land: the trainer's
starter files, GR-001…004, GR-027, the five E04 blockers, GR-072, and a human's approval of the plan and design.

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
