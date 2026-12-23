# ADR 0024 — Deliverable paths, orders, the team name and the missing starter files

**Status:** Decided

**Read when:** placing a business document, writing `SUBMISSION.md`, touching `_bmad/config.toml`, deciding
whether `.xlsx` twins are required, or describing the target's unit of measure.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-059, GR-081, GR-083, GR-084, GR-085, GR-086**. Amends the
"Left open" note of [ADR 0019](0019-money-targets-and-reports.md).

## Context

The paper names several paths and starter files that the repository does not carry: `.aidlc/aidlc-rules/…/
core-workflow.md`, `SUBMISSION.md`, `SUBMISSION-FORMAT.md`, `Makefile.example`, and `.xlsx` twins of the business
documents. The brief's single `You decide` item asks whether the target counts won leads or confirmed orders; the
first half was ruled on 2026-12-22 (GR-072, won leads), the concept itself (GR-059) was not.

## Source

- `instructions.md` §Before you start item 5: the starter has `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`.
- `instructions.md` §Plan before code item 2: `.xlsx` twins; the example path `aidlc-docs/inception/requirements/brd.md`.
- `instructions.md` §Build item 12: "Keep the starter's .gitignore". §Test item 5: "the starter has Makefile.example".
- `instructions.md` §Hand in item 2: fill in `SUBMISSION.md`.
- `_bmad/config.toml` on disk: `output_folder = "{project-root}/aidlc-docs"`.
- [ADR 0015](0015-keys-seniority-and-customer-notes.md): eleven tables; no orders table.
- [ADR 0021](0021-the-api-surface-stage-transitions-and-language.md): ten endpoints and `/health`; no order
  endpoint.

## Decision

### GR-059 — "confirmed orders" do not exist

**There are no confirmed orders in this system.** The target counts **won leads** (GR-072, 2026-12-22). No orders
table, no order endpoint, no order concept. The brief's `You decide` item is therefore closed on both halves.

### GR-081 — the team name and the repo

**`SUBMISSION.md` names the repository `TareqHaider93/Sutoli_Tees`,** the existing public repo. The team name field
carries `Sutoli Tees`; `project: project-2`; `track: code`; `parts`: `api` (`dotnet`), `web` (`angular`), `e2e`
(`playwright`).

### GR-083 — BMad's `output_folder` is ratified as set

**`_bmad/config.toml`'s `output_folder = "{project-root}/aidlc-docs"` is ratified.** It is observed on disk and
kept; a later refresh that reverts it is a regression.

### GR-084 — business documents stay flat `.md`; no `.xlsx` twins

**The business documents are read where they are — `aidlc-docs/brd.md`, `personas.md`, `srs.md`, `prd.md` and
their siblings, flat. `.xlsx` twins are not mandatory and none is produced.**

### GR-085 — construction proceeds without `.aidlc/`

**The AI-DLC workflow proceeds without `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`.** The specsmd
workflow runs instead; the absence is recorded, not hidden. `AGENTS.md` forbids borrowing the sibling project's
copy.

### GR-086 — `SUBMISSION.md` is written; the rest stays recorded

**`SUBMISSION.md` is written from the template in `instructions.md` §Hand in, with GR-081's values.** The absence
of `SUBMISSION-FORMAT.md` and `Makefile.example` is recorded as missing; `.gitignore` and `.gitattributes` already
exist. The `Makefile` at the root is the project's own.

## Consequences

- `SUBMISSION.md` exists at the root, committed with its YAML block indented as the template shows.
- No `.xlsx` is produced; the documents are read flat from `aidlc-docs/`.
- No `.aidlc/` directory is created.
- No orders table, no order endpoint; the target counts won leads only.
- **GR-080** (the submission deadline and the results date) stays open: it blocks the schedule, not code.
- **GR-088** (the OKR target bands) stays open: no sponsor figure exists.

## Left open

- **GR-080** — the submission deadline and the results date. Left open by ruling: it blocks no code.
- **GR-088** — the OKR target bands. The PRD §8 markers remain until a human sets them.
- **GR-010 (in part)** — the token lifetime.
- **GR-054 (in part)** — the column design of the remaining tables.
- **GR-079 (in part)** — sort and filter defaults.
