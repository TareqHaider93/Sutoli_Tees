# Maintenance Log

Appended by the specsmd status-integrity script and by hand when a decision changes. Newest
first.

---

## 2026-12-22T00:00:00Z — The distribution was made true at artifact level

**Triggered by**: a human instruction — *"destribute the bolts to each developer and generate the
instructions on how to run the each bolts and units using spec.MD framework and continue the
development individually and without overlap"*, plus *"also add instructions on how to get up and
running with the project in each part"*.

**Nothing was re-decided.** No value was invented and no gap row was closed. Every change below
either corrects an artifact that contradicted the framework's own scripts, or records a fact already
present in a source.

### Defects corrected — each would have misled a developer

| Artifact | Was | Now | Why it mattered |
|---|---|---|---|
| All six `bolt.md` `## Stages` | 4 stages — `model`, `design`, `implement`, `test` | **5 stages** — stage 3 `adr` (optional, zero or more) inserted, `implement` renumbered 4, `test` 5 | The `ddd-construction-bolt` type has five stages. A developer following the bolt file would have skipped ADR Analysis entirely |
| `001-access-and-reference/bolt.md` | `blocks: true` with `requires_bolts: []` | `blocks: false` | The template computes it: `true if any requires_bolts are incomplete`. `001` has none, and it is the only bolt anyone may start — the field said the opposite |
| `006-web-and-e2e/bolt.md` | `blocks: false` with five incomplete `requires_bolts`; body asserted "nothing waits on it, so `blocks` is `false`" | `blocks: true`; the sentence corrected and the semantics stated | `blocks` means **"this bolt is blocked"**, not "this bolt blocks others". The body taught the wrong reading of a field the whole graph depends on |
| `005-reports-and-targets/bolt.md` | `requires_bolts: [004]`, but the body `## Requires` also listed `002-leads-and-lifecycle` | `requires_bolts: [002, 004]`, `requires_units` likewise | The frontmatter and the body disagreed about the bolt's own dependencies |
| All 24 story files | `assigned_bolt: null` while their bolts listed them | `assigned_bolt:` set to the owning bolt id — 001–004 → `001`, 005–009 → `002`, 010–014 → `003`, 015–021 → `004`, 022–024 → `005` | The distribution existed only in `docs/work-distribution.md`. `FleetManagement`'s precedent is `assigned_bolt: 001-access-and-tenancy`, and without it a story cannot be traced to the bolt that will complete it |
| `memory-bank/story-index.md` §Status vocabulary | Story terminal value `done` | **`complete`**, with `implemented: true`, and the framework's contradiction recorded | `bolt-complete.cjs:346,356` and `status-integrity.cjs:170` both require `complete` + `implemented: true`. The inception template `story-template.md:86` says `done`, so the framework disagrees with itself — and a developer following the index would be flagged inconsistent the moment a bolt completed |

### Facts recorded rather than fixed — they are not ours to fix

| Finding | Where | Why it is recorded, not patched |
|---|---|---|
| The three validator scripts `require('fs-extra')` and `require('js-yaml')`, which specsmd does not vendor | `artifact-validator.cjs:20-22`, `status-integrity.cjs:16-18`, `bolt-complete.cjs:127-129` | `.specsmd/` is gitignored by ruling 7. The fix is `npm install --no-save fs-extra js-yaml` at the repo root, documented in `docs/work-distribution.md` §6a and `docs/getting-started.md` |
| `bolt-complete.cjs --last-stage` is silently ignored | line 593 — `process.argv['--last-stage']` indexes an array by a string key, so it is always `undefined` | A framework bug in a gitignored tool folder. Documented: pass the bolt id only |
| `operations-agent.md` references `menu.md` and `rollback.md`, which do not exist in `skills/operations/` | `.specsmd/aidlc/agents/operations-agent.md` | Framework defect. Not patched, not worked around |
| The `notifications` table is owned by no unit | `erd.md:80` draws two `pending_type` attributes; unit 004 originates all three notices and owns no table; unit 006 puts the notice surface out of scope; **GR-053** leaves the mechanism open | A real hole in a "no overlap" distribution. **No developer may write that table**, and the three notice criteria stay `Blocked: GR-053`. Recorded in `docs/work-distribution.md` §2a rather than assigned to someone by guess |

### Two blockers verified by reading the build, not by running it

| # | Blocker | Evidence |
|---|---|---|
| 0.10 | `src/web/package-lock.json` and `e2e/package-lock.json` do not exist | `Dockerfile:81`, `:108`, `:123` each `COPY` a lock file then `RUN npm ci`; a `COPY` of a missing file fails the build. Also violates `instructions.md:152` |
| 0.11 | `docs/api/openapi.yaml` does not exist | `OpenApiDocumentTests.CommittedDocumentPath()` walks up from the test assembly and throws `FileNotFoundException`. `Dockerfile:31` deliberately does not `COPY` it, so `make openapi` — the command that creates it — can run |

**The API half is blocked by neither.** The `sdk` stage copies no lock file and no OpenAPI document.

### Documents written

| File | Content |
|---|---|
| `docs/work-distribution.md` §2a | The file-ownership / no-overlap table: every writable path with its single owner, the shared files and their custodians, the three cross-unit seams, and the unassigned `notifications` table |
| `docs/work-distribution.md` §6a | The specsmd runbook: the five stages, the human gate, the `bolt-complete` hard gate, the status vocabulary the scripts enforce, the validator commands, and the per-bolt command for each developer |
| `docs/work-distribution.md` §10 | One page per developer — pull, install, start the bolt, the stage sequence, complete it |
| `docs/developer-guide.md` §5, §6.4, §6.5, §7, §8, §9 | Corrected the three false claims that root tooling and `src/` do not exist and that there is no `.gitattributes`; added the ADR 0010/0011 and `docs/getting-started.md` pointers; added the six new "things that bite" |
| `docs/getting-started.md` | New. Fresh clone to running, per part — api, tests, web, e2e — with the two blockers and the skipped-test trap |

### What is not in this entry

- **No build, test, lint, install, migration, docker command or commit was run.** Every one is a
  human-triggered command under the `PUKU.md` command policy.
- **No validator was run.** `npx specsmd@latest install` has not been run in this repo, so
  `status-integrity.cjs` has written nothing. The statuses remain as chosen at creation.
- **No gap row was closed.** Seven were closed by the human rulings in Phase 0; **81 remain open**,
  and six of them — GR-027, GR-036, GR-037, GR-038, GR-049, GR-053 — still block unit 004.

---

## 2026-12-22T00:00:00Z — Memory bank generated from `aidlc-docs/`

**Triggered by**: a human instruction — *"memory bank and bolts/units should be generated using
aidlc-docs"*, plus *"install spec.MD & generate documents to use it so developers who's work is
distributed can utilize it"*.

**What was written.** The whole `memory-bank/` tree, elaborated from the BMad business documents
and from the seven human rulings of 2026-12-22. No value was invented; every one traces to
`project-2-sutoli-tees.md`, `instructions.md`, an ADR, or a ruling.

| Artifact | Count |
|---|---|
| Standards | 4 — `tech-stack`, `data-stack`, `coding-standards`, `decision-index` |
| Project | 3 — `conventions`, `team`, `project-brief` |
| Intent | 1 — `requirements`, `system-context`, `units`, `inception-log` |
| Units | 6 — one per epic E01–E05, plus `006-web-and-e2e` |
| Stories | 24 — globally numbered 001–024, matching `aidlc-docs/stories/` exactly |
| Bolts | 6 — each with `bolt.md` and the three DDD stage skeletons |
| Index | `story-index.md` — 24 rows, each with an **Owner** |
| Operations | `deployment-config.md` |

**Status at creation**, chosen so the specsmd validator passes on the first run:

| Artifact | Status | Why |
|---|---|---|
| Every story | `draft`, `assigned_bolt: null`, `implemented: false` | The API has no business code — the front end and its browser tests are committed, but they render rules the five units have not written |
| Every bolt | `planned`, `started: null`, `completed: null`, `current_stage: null`, `stages_completed: []` | Construction has not started |
| Every unit | `stories-defined` | The validator expects it for a unit whose bolts are all `planned` |
| The intent | `units-defined` | The validator expects it when no unit is complete or in-progress |

---

## 2026-12-22T00:00:00Z — Two rules added at the human's instruction

**Triggered by**: *"add instruction for minimal tests and based on business only and only
necessary comments"*.

**Recorded in `AGENTS.md` §Policy** (two new bullets) and **`memory-bank/standards/coding-standards.md`**
(two new sections).

| Rule | What it forbids |
|---|---|
| **Write the fewest tests that prove the business rules.** | A test that proves the framework, a getter, a constructor, a DTO mapping or a language guarantee. A test that exists to move a coverage number. A test that duplicates one a layer down. **A test that would still pass if the business rule were deleted — that is the test to delete.** |
| **Write only the comments that are necessary.** | A comment that restates the code. A comment that narrates a change. A banner, a divider, a `TODO` with no `GR-nnn`, a commented-out block, a debug line. **Code that needs a comment saying what it does is rewritten until it does not.** |

The test for a comment: delete it. If the code still reads correctly and no constraint was lost,
it should not have been written.

**Why this matters more than it looks.** The project has 141 acceptance criteria and two
coverage targets (API 80%, web 65%). A developer chasing the number can reach it by testing
getters. These two rules are what stop that, and they are why `coding-standards.md` says the
targets are targets and not a licence to write a test that proves nothing.

---

## 2026-12-22T00:00:00Z — Four stale markers corrected at source

**Triggered by**: the memory-bank transcription, which read every acceptance criterion against
the rulings already made and found four places still saying a question was open after a human
had answered it.

**A `Blocked:` marker that is no longer true is a defect**, not a harmless leftover: it tells a
developer to stop and ask a question that has already been answered, and it makes the blocked
work look larger than it is.

| File | Was | Now |
|---|---|---|
| `aidlc-docs/stories/024-*.md` AC24.6 | `Blocked: BRD OQ-36` — "the target counts won leads or confirmed orders is **not decided**" | Answered — a human ruled 2026-12-22 that it counts **won leads**; `aidlc-docs/srs.md` §11, closes BRD OQ-36 and GR-072 |
| `aidlc-docs/stories/019-*.md` AC19.3–19.5 | `Blocked: SRS OQ-14` — "the lock mechanism is not stated" | Answered — a `SERIALIZABLE` transaction, `docs/adr/0010`, closes SRS OQ-14 and GR-048 |
| `aidlc-docs/srs.md` SRS-060 | "Open: the concurrency-token shape — see OQ-14" | Points at ADR 0010 |
| `aidlc-docs/srs.md` §12 OQ-14 row | blank answer | Answered, with the ruling and the ADR |
| `aidlc-docs/epics.md` E04 "Blocked on", §7 row 019, §8 | "The lock mechanism — `Blocked: SRS OQ-14`" | Answered, pointing at ADR 0010 |
| `aidlc-docs/prd.md` CAP-9 and CAP-10 "Open" | "The lock mechanism — `Blocked: SRS OQ-14`" | Answered, pointing at ADR 0010 |
| `aidlc-docs/qa-checkpoints.md` QA-103, QA-105, QA-106, QA-107, QA-122 | `Blocked on: SRS OQ-14` | `—`; the blocking-questions table row removed |

**Net effect on the open-question count**: the gap register's 88 rows do not change — the SRS's
own `OQ-nn` list and the register's `GR-nnn` list are the same questions under two numbering
schemes, and the register was already updated for all seven rulings in Phase 0. What changed is
that the **story, epic, PRD and QA documents now agree with it.**

---

## 2026-12-22T00:00:00Z — Two rules the scaffold's own commands would have broken

Recorded because each was found by reading the config, not by running it.

| Finding | Fix |
|---|---|
| **`make install` could never work.** It ran `compose run --rm api dotnet restore`, but `api` is built from the SDK-less `runtime` stage. | `install` now only builds; every Dockerfile stage restores already |
| **`compose run` appends to `ENTRYPOINT`.** The `test` image's entrypoint is a full `dotnet test ...`, so `make test-unit` would have produced a command running two suites. | `DOTNET := $(COMPOSE) --profile test run --rm --entrypoint dotnet test` |
| **`make openapi` had a bootstrap paradox.** The `test` stage `COPY`d `docs/api/openapi.yaml`, which does not exist until `make openapi` runs — and a `--rm` container could not write the file back. | Removed the `COPY`; the compose `test` service bind-mounts `./docs:/src/docs` |
| **`dotnet ef` was missing.** No tool manifest, so `dotnet ef database update` would fail with "command or file was not found". | `.config/dotnet-tools.json` pins `dotnet-ef` 10.0.16; the `sdk` stage runs `dotnet tool restore` |

---

## What is not in this log

- **No build, test, lint, install or commit has been run.** The command policy in `PUKU.md`
  forbids an agent running them unprompted. Every one of those is a human-triggered command.
- **No status has been synced by the validator.** The script would write rows here; there are
  none, because `npx specsmd@latest install` has not been run. The statuses above were chosen by
  reading `status-integrity.cjs`, so the first run should report no inconsistencies.
- **No gap-register row was closed by this work.** Seven were closed by the human rulings in
  Phase 0; **81 remain open**, and six of them block unit 004.

## 2026-12-23T07:23:43.242Z - Status Sync

**Triggered by**: status-integrity script

| Artifact | Old Status | New Status | Reason |
|----------|------------|------------|--------|
| memory-bank\intents\001-sutoli-tees-crm-hr\units\001-access-and-reference\unit-brief.md | stories-defined | in-progress | Unit has 1 bolts (0/1 complete) |

---

## 2026-12-23T07:23:54.043Z - Status Sync

**Triggered by**: status-integrity script

| Artifact | Old Status | New Status | Reason |
|----------|------------|------------|--------|
| memory-bank\intents\001-sutoli-tees-crm-hr\requirements.md | units-defined | construction | Intent has 6 units (0/6 complete) |

---

## 2026-12-23T09:42:08.806Z - Status Sync

**Triggered by**: status-integrity script

| Artifact | Old Status | New Status | Reason |
|----------|------------|------------|--------|
| memory-bank\intents\001-sutoli-tees-crm-hr\units\002-leads-and-lifecycle\unit-brief.md | stories-defined | in-progress | Unit has 1 bolts (0/1 complete) |

---

## 2026-12-24T00:00:00Z — The bookkeeping was brought into agreement with the tree

**Triggered by**: a human instruction — *"update ai-dlc state files and bolts checks based on current
project status"*.

**Nothing was re-decided.** No gap row was opened, closed or reworded. No `Blocked:` marker was
lifted. No ADR was written, amended or re-dated. No `aidlc-docs/a2-answers.md` was created. **No
build, test, lint, install, migration, validator or commit was run.** Every change below transcribes
something already on disk or in git.

### Bolt stage checkboxes

| Bolt | Was | Now |
|---|---|---|
| `002-leads-and-lifecycle/bolt.md` | all five `## Stages` lines read `[ ] Not started` while the frontmatter held 25 `stages_completed` entries | `[x]` lines naming passes 1–5 and their timestamps |
| `001`, `003`, `004`, `005` | stage 5 read as if a pass were outstanding | stage 5 annotated **tests written, not run by the agent**, with the criteria-with-a-test count for 004 (42 of 48) and 005 (16 of 17) |
| `006-web-and-e2e/bolt.md` | `current_stage: implement`; no `stages_completed` entry for implement | `current_stage: test`, and an implement entry dated `2026-12-24T04:16:03Z`, transcribed from commit `f0733df` because that commit touched zero `memory-bank/` files |

**Status was not advanced past `in-progress` for any bolt, and no story's status or `implemented` was
touched.** The reason is the framework's own script: `bolt-complete.cjs:346,356` sets `complete` and
`implemented: true` on every story a bolt lists, and it is the last stage of a bolt. It was not run,
because no bolt's suite has been run to a pass.

### Stale notes corrected — each named a ruling that already existed

| Artifact | Was | Now |
|---|---|---|
| Unit 001 `construction-log.md` | "Criteria still blocked" | SRS OQ-30 and BRD OQ-37 are answered; the markers stay; `customer_notes` is ruled and not built |
| Unit 002 `construction-log.md` | five `Blocked:` questions open | answered by ADR 0013, 0015, 0020, 0021, 0025 |
| Unit 003 `construction-log.md` | six BRD/SRS questions open | answered by ADR 0013, 0016, 0017, 0018 |
| Unit 004 `construction-log.md` | GR-027, GR-036, GR-037, GR-038, GR-049, GR-053 open | answered by ADR 0016, 0017, 0020; GR-009 and GR-008 by ADR 0022 |
| Unit 005 `construction-log.md` | GR-029, GR-030, GR-071, GR-056, GR-035, GR-014, GR-060 open | answered by ADR 0019, 0016, 0017, 0012 |
| Bolts `001`, `003`, `004`, `005` `bolt.md` Notes | rows described as open | each cites the ADR that answered it |
| `inception-log.md` | `status: in-progress`, which is not in the intent vocabulary | `construction`, matching `requirements.md` |
| `inception-log.md` | `\| Bolts \| planned \|` | `in-progress` — all six |
| `inception-log.md` | "seven of the 88 gap-register rows" | 90 rows; 7 closed on 2026-12-22, 80 more in full and 1 in part on 2026-12-23, 2 open |
| `inception-log.md` | "85 answered … 3 in part"; "GR-010, GR-054 and GR-079 are answered in part" | 87 in full, 1 in part (GR-010), 2 open; GR-054 and GR-079 are answered in full |
| `inception-log.md` | decision 3 "set up, not connected" | connected — ADR 0011 superseded by ADR 0014 |
| `inception-log.md` | `make openapi` "which does not exist yet" | the file is tracked; 798 lines and 12 paths staged, 770 and 10 at `HEAD` |
| `inception-log.md` | "Unit 004 … is blocked on six human rulings" | answered; a per-unit table of where each bolt stands |
| `story-index.md` | "the API has no business code" | all 24 stay `draft` because **no bolt is `complete`**, and only `bolt-complete.cjs` may move a story |
| `story-index.md` | "Unit 004 is also blocked on six human rulings" | answered, with the ADR for each row |
| `units.md` | `status: construction` with `updated: 2026-12-22` | `updated: 2026-12-24` |

### Bolt 006's documents described a tree that no longer exists

Commit `f0733df` restructured the web app on the live API and replaced the browser specs, and it
changed **zero** files under `memory-bank/`. Four documents still described the pre-implement tree.

- `ddd-03-test-report.md` — rewritten. The old report claimed the bolt was `planned`, that no stage had
  started, and that `crm.spec.ts` and `hr.spec.ts` stubbed the API through `e2e/tests/answer.ts`.
  `f0733df` deleted all three files; no `page.route` remains in `e2e/` or `src/web`. The new report
  states what is on disk and says **written, never run** throughout.
- `ddd-02-technical-design.md` — the `page.route` paragraph corrected, and the spec table marked as
  the design's proposal rather than the tree.
- `bolt.md` and the unit's `construction-log.md` — the implement stage recorded from the commit.

### One defect found while correcting

**The whole `target` surface is untracked.** `.gitignore:48` ignores any directory named `target/`, a
build-output rule that also matches `src/web/src/app/features/target/`. All five files in it are
ignored — the component, its template, its stylesheet, its spec and `target-contracts.ts` — while
`src/web/src/app/app.routes.ts:80` lazy-loads `./features/target/target.component`. **A clean checkout
cannot build the front end, and bolt 006's four target-view Karma tests are in no commit.** It is
recorded in `aidlc-docs/aidlc-state.md` §Drift, in `ddd-02` and in `ddd-03`. Fixing it means changing
`.gitignore`, which is a human call and was not made here.

### What this pass did not do

- No gap row was opened, closed or reworded; GR-080 and GR-088 stay open and GR-010 stays in part.
- No `Blocked:` marker was lifted.
- No ADR was written, amended or re-dated.
- No code was written. No command in the "needs authorisation" table was run.
- Nothing was committed.

---
