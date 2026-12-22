# Maintenance Log

Appended by the specsmd status-integrity script and by hand when a decision changes. Newest
first.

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
| Every story | `draft`, `assigned_bolt: null`, `implemented: false` | Nothing has been built |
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
