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

**No code exists. None may be written yet.** `instructions.md` §Plan before code: "Code starts after the plan and
design are approved."

**No human decision record exists.** There is no `aidlc-docs/a2-answers.md`, and no agent may create one. Every one of
the **88 rows** in `aidlc-docs/gap-register.md` is `open`. Every `Answer` cell in `brd.md` §7, `srs.md` §12 and
`personas.md` §9 is blank.

**The stack is not chosen.** `docs/adr/0008-stack-and-database.md` and `docs/adr/0009-repo-layout.md` are `Proposed`
and recommend nothing. This guide therefore names no framework, no database, no test runner and no port. Do not pick
one "temporarily" — a temporary pick becomes the answer the moment code exists.

| Act | Phase | Status |
|---|---|---|
| 1 — BMad | A1 Bootstrap | done — `_bmad/`, `AGENTS.md` |
| 1 — BMad | A2 Analysis | done — brief and `instructions.md` ingested |
| 1 — BMad | A3 Business documents | done in `.md` — BRD, personas, SRS, PRD, epics, 24 stories, QA-01…QA-141, 9 ADRs, 4 diagrams |
| 1 — BMad | A4 Gap consolidation | done — `gap-register.md`, 88 rows, all `open` |
| — | **Human ruling gate** | **not passed — this is where everyone is stuck** |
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
| **GR-001…004** | Back end, front end, database, one app or several | Two people pick two stacks; `src/`, `docs/api/`, `Makefile`, `docker-compose.yml` get written twice |
| **GR-027** | Storage and display zones; are shift times wall-clock or UTC instants | The 21:30 Thu → 11:30 Sun example silently stops reproducing and every deadline test fails like an off-by-one |
| **GR-048** | The lock's concurrency-token shape | The brief's most-cited invariant passes on a laptop and fails under load |
| **GR-049** | Status code when nobody eligible is checked in | The checker's API tests assert status codes; a wrong one is a visible contract break |
| **GR-037** | Who "the next eligible salesperson" is when the next one is also unavailable | The lead either stalls forever or circulates forever — the exact failure the brief was written to stop |
| **GR-036** | Whether the 2-hour clock starts at creation or at assignment | The demo scenario does not replay |
| **GR-053** | The in-app notice mechanism | Requirements 9, 10 and 11 each end in a notice; drop the delivery half and the demo shows a lead moving with nobody told |

Plus **GR-072** — the brief's single `You decide` item, whether the target counts won leads or confirmed orders.
`instructions.md` §Plan before code item 6 requires the choice **and its reason** in the SRS. A human writes it.

**If your work hits one: stop and ask.** Do not pick the easier reading.

---

## 5. Missing deliverables — the paper requires these and they do not exist

Checked on disk 2026-12-22.

| Missing | Required by |
|---|---|
| **`.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`** | §Before you start item 5 — "the starter has it". **No `.aidlc/` directory exists.** |
| **A request-flow `sequenceDiagram`** — browser → API → service → database → notification, for the key rule | §Plan before code item 5. `uml.md` draws state diagrams and a `flowchart TD` decision; no sequence diagram exists anywhere |
| `.xlsx` twins of every business document | §Plan before code item 2 |
| `aidlc-docs/construction/qa/` — test plan, test cases, exploratory, role-based access, bug list, `qa-signoff.md`, `uat.md` | §Test items 9, 10 |
| `aidlc-docs/operations/deployment-plan.md` | §Deploy item 1 |
| `docs/api/openapi.yaml` + Postman collection and 3 environments | §Build items 1, 2 |
| `README.md` (150+ words, Setup / Usage / Test), `SUBMISSION.md` | §Hand in items 1, 2 |
| `Makefile`, `Dockerfile`, `docker-compose.yml`, `.env.example`, `.gitignore`, `.gitattributes` | §Build items 5, 6, 12; §Test item 5 |
| `.github/workflows/ci.yml` | §Deploy item 1 |
| `presentation/` as a PDF | §Present item 1 |

**`.gitattributes` is the cheap one and it is urgent.** Four Mermaid documents exist and there is no
`*.md text eol=lf` rule. CRLF silently breaks Mermaid parsing and the breakage looks like a syntax error in the
diagram, not a line-ending problem.

**On the missing `.aidlc/`:** `AGENTS.md` forbids borrowing FleetManagement's copy — it self-declares "Reconstructed,
not the original". Get the real rules from the trainer's starter. Do not reconstruct them.

---

## 6. How to operate the method

### 6.1 The tool this paper names is AWS AI-DLC, not SpecsMD

`instructions.md` §Before you start item 5 names **AWS AI-DLC**, driven from
`.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`, with BMad agents writing the business documents inside its
requirement and story stages.

**SpecsMD is not named anywhere in this paper.** Two sibling repos on this machine run BMad → SpecsMD with
`memory-bank/` and bolts; that is their method, not this one's. Adopting SpecsMD here is a human decision, not a
default. Do not install it because a sibling project has it.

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
explicit human authorisation.** Nothing in this project has been built, installed or tested. There is no `src/`, no
`tests/`, no `e2e/`, no `Makefile`, no lock file. The 80% / 65% coverage figures are **targets**, not measurements.

### 6.5 Git

- `git pull` first — four people push here.
- Conventional prefix: `feat`, `fix`, `refactor`, `docs`, `test`, `chore`.
- **No AI tool as commit co-author.** Read every line before you commit; be able to explain it.
- Never commit `.env`, a password, a key or a token. Old commits are scanned too.
- Never commit `.claude/` or `.specsmd/`. Whether `_bmad/` itself is committed is **open** (GR-082) — §Plan before
  code item 4 requires it, §Code and Git item 5 forbids AI tool folders, and the paper contradicts itself.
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
| Decisions | `docs/adr/0001`…`0009`, each with a `Read when:` line |
| Working state · decision log | `aidlc-docs/aidlc-state.md` · `aidlc-docs/audit.md` |
| Work split | `docs/work-distribution.md` |

**Quote `GR-nnn`, never a source id.** `brd.md` OQ-15, `srs.md` OQ-15 and `personas.md` OQ-45 are three different
questions.

---

## 9. Things that bite

- **CRLF breaks Mermaid silently.** There is no `.gitattributes`. Add `*.md text eol=lf` before the next commit.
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
