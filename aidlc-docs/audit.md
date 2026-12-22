# Audit log — Sutoli_Tees

Append-only. One entry per phase transition, document write or gate check. Newest last.

**This is a log of what has happened. It is not a plan, and nothing in it decides anything.**

---

## 2026-12-22 — NO HUMAN DECISION RECORD EXISTS

**There is no `aidlc-docs/a2-answers.md` in this project, and no agent may create one.**

No open question has been answered. Every Answer cell in `aidlc-docs/brd.md` §7, `aidlc-docs/srs.md` §12 and
`aidlc-docs/personas.md` §9 is blank. The brief's single `You decide` item — whether the target counts won leads or
confirmed orders — is recorded as **NOT DECIDED** in `brd.md` §6, `srs.md` §11 and `prd.md` §7.

**What this forbids.** Until a human answers, no agent may write a value that `project-2-sutoli-tees.md` and
`instructions.md` do not supply. That covers every status code, stack name, database, port, storage zone, library,
version, column type, threshold, enum, target figure, name and date. `AGENTS.md` Policy: *"Never invent a threshold,
status code, role, enum or time value the brief does not supply."*

**What this permits.** Transcribing what the two sources already state, and recording the gap where they say nothing.
Every document written so far does only that.

**One line in `AGENTS.md` is not backed by a decision.** `AGENTS.md` §Conventions states "The monthly target counts won
revenue, not confirmed orders." No human decision record supports it on this project. `brd.md:168` treats it as an
unconfirmed assertion and `srs.md` §11 does not adopt it. It is recorded here so nobody reads `AGENTS.md` as the
answer to GR-072.

---

## 2026-12-22 — A1 bootstrap

`_bmad/` installed with `project_name = "Sutoli_Tees"` and `output_folder = "{project-root}/aidlc-docs"`.
`AGENTS.md` written with its `<!-- bmad:context -->` block: the policy, the file map, the running-and-verifying
section, the conventions and the known pitfalls.

**`_bmad-output/` exists and is empty.** It predates the `output_folder` repoint. Nobody has ruled on whether the
repoint was a decision — see GR-083. `brd.md` OQ-44 asks who repoints it and when; the config already points at
`aidlc-docs/`, so the question is now whether the change was deliberate.

The repository has one commit: `1d2e1e3 Add project brief and build instructions`. Everything else — `AGENTS.md`,
`_bmad/`, `aidlc-docs/`, `docs/` — is **untracked and uncommitted**.

---

## 2026-12-22 — A2 analysis

The brief and `instructions.md` ingested into `aidlc-docs/notes/project-2-sutoli-tees.md` (83 lines) and
`aidlc-docs/notes/instructions.md` (132 lines). Both carry frontmatter naming their source file.

---

## 2026-12-22 — A3 business documents

Written in this order, each by a named BMad agent, each from the brief and `instructions.md` alone:

| Document | Agent | Lines | What it produced |
|---|---|---|---|
| `aidlc-docs/brd.md` | Analyst | 286 | BR-1 … BR-12, MR-1 … MR-7, the traceability chain, the undecided `You decide` item, OQ-1 … OQ-44 |
| `aidlc-docs/personas.md` | Analyst | 200 | five personas with source-traced "cannot" tables, OQ-45 … OQ-52 |
| `aidlc-docs/srs.md` | Architect | 720 | SRS-001 … SRS-109, each with a source and a verification method; OQ-01 … OQ-41; §11 holds the `You decide` item open |
| `docs/adr/0001` … `0009` | — | 513 | seven `Decided`, two `Proposed` |
| `aidlc-docs/inception/application-design/architecture.md` | Architect | 122 | one Mermaid flowchart, components drawn by role, no technology named |
| `aidlc-docs/inception/application-design/erd.md` | Architect | 160 | one `erDiagram` over the 10 named tables, no column type, key, index or constraint |
| `aidlc-docs/inception/application-design/uml.md` | Architect | 161 | lead lifecycle, leave lifecycle, attendance, assignment decision |
| `aidlc-docs/inception/application-design/use-cases.md` | UX Designer | 178 | actor column and system boundary; 13 `PENDING` rows |
| `aidlc-docs/prd.md` | PM | 317 | CAP-1 … CAP-19, the epic map, seven OKRs with every target band unset |
| `aidlc-docs/epics.md` | PO | 241 | E01 … E05 and a 24-story index with a `Blocked on` column |
| `aidlc-docs/stories/001` … `024` | PO | 24 files | one file per story, each with Given / When / Then acceptance criteria and a `Proven by` list of `QA-nn` ids. **No story carries a status field.** |
| `aidlc-docs/qa-checkpoints.md` | PO | 630 | QA-01 … QA-141, traced to acceptance criteria in both directions; §8 lists the manual QA files as required and not yet written |

**The document set named in `instructions.md` §Plan before code item 1 is now complete in `.md`.** The Excel twins of
item 2 are not written, and neither are the manual QA files of §Test item 9.

**No `.xlsx` twin exists** anywhere in `aidlc-docs/`, though §Plan before code item 2 requires the business documents in
both `.md` and Excel.

---

## 2026-12-22 — Developer guide and work distribution

`docs/developer-guide.md` and `docs/work-distribution.md` written. Neither is on `instructions.md`'s document list —
§Code and Git item 8 says "Write no documents beyond the ones this paper lists" — so both carry a banner saying they
are not hand-in documents and that deleting them before the final commit is a human call. The team asked for them.

**Neither file names a framework, a database, a test runner or a port.** The stack is not chosen (GR-001…004), so
naming one would be inventing a decision.

**The tool named in the paper is AWS AI-DLC, not SpecsMD.** `instructions.md` §Before you start item 5 points at
`.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md` and says the starter has it; no `.aidlc/` directory exists
(GR-085). The two sibling repos on this machine run BMad → SpecsMD with `memory-bank/` and bolts — that is their
method, not this one's. `docs/developer-guide.md` §6.1 records this so nobody installs SpecsMD here by default.

### Three defects found and fixed in the same pass

| Where | Defect | Fix |
|---|---|---|
| `aidlc-docs/qa-checkpoints.md:37` | cited `SRS OQ-50`; `srs.md` §12 ends at OQ-41 | now cites `personas OQ-50`, which is GR-011 — the login identifier, exactly what QA-01 is blocked on |
| `aidlc-docs/inception/application-design/uml.md:50` | drew `ownB --> ownA : 2 working hours pass again`, a cycle back to the salesperson who already lost the lead — a ruling on GR-038, while `uml.md:155` lists the same question as `PENDING` | the transition now names a deliberately undefined `ownNext` and the annotation says so; it is a placeholder, not a ruling |
| `AGENTS.md:62`–`:63` | asserted "Never use a float for money" and "The monthly target counts won revenue, not confirmed orders". Neither had a decision record; `brd.md:161` states the second as **not decided** | both now name the open question — GR-057 and GR-072 — and point at ADR-0007 and `brd.md` §6 |

`gap-register.md` §11a.1 and this file both recorded the first defect as "recorded, not fixed" because the file
belonged to another writer. It is now fixed, so those two passages are stale: they describe a defect that no longer
exists. They are left as written — this log is append-only — but a reader should trust the table above.

---

## 2026-12-22 — A4 gap consolidation

`aidlc-docs/gap-register.md` written. 93 numbered source rows — 44 from the BRD, 41 from the SRS, 8 from the personas —
merged with the unnumbered `PENDING` rows of the four design diagrams and the "Left open" sections of the nine ADRs into
**88 questions, `GR-001` … `GR-088`, every one `open`**.

The PRD, the epics, the 24 stories and the QA checkpoints opened no register of their own; all four cite the three source
registers. The PRD contributed two questions no earlier document raised: GR-087 (which stage transitions are legal) and
GR-088 (the seven OKR target bands).

**The three source numberings are not compatible.** `brd.md` OQ-15, `srs.md` OQ-15 and `personas.md` OQ-45 are three
different questions. `GR-nnn` is the authoritative handle from now on; the source id stays valid for finding the
original wording.

`aidlc-docs/aidlc-state.md` and this file started in the same pass, per `instructions.md` §Before you start item 6.

---

## Command policy

**Builds, tests, installs, lints, typechecks, migrations, docker commands and commits require explicit human
authorisation.** No agent may run them on its own initiative.

**Nothing in this project has been built, installed or tested.** There is no `src/`, no `tests/`, no `e2e/`, no
`Makefile`, no `docker-compose.yml` and no lock file. Nothing has been committed since `1d2e1e3`. The coverage figures
in `instructions.md` §Test item 8 and `AGENTS.md` §Running and verifying are **targets**, not measurements — no coverage
report exists.

---

## Deviations and open risks found while writing the documents

### ADR-0008 and ADR-0009 are `Proposed`

`docs/adr/0008-stack-and-database.md` and `docs/adr/0009-repo-layout.md` both read "**Not decided**" and recommend
nothing. They exist so the choice and its consequences are visible, not to make it. GR-001 … GR-004 stay open, and
`SUBMISSION.md` cannot be filled in until a human rules.

### `Blocked: OQ-nn` markers on criteria that need an undecided value

`aidlc-docs/prd.md` and `aidlc-docs/epics.md` mark every criterion that needs an undecided value. **64 distinct source
ids** are cited across the two files: 18 from the BRD (`OQ-4, 7, 13, 15, 16, 19, 20, 21, 27, 29, 30, 31, 32, 33, 36, 37,
38, 40`), 40 from the SRS (`OQ-01 … OQ-41` with the exception of `OQ-11`, the seed volumes) and 6 from the personas
(`OQ-46 … OQ-51`). The 24 stories and `qa-checkpoints.md` §9 carry the same markers.

### One citation resolves to nothing

`aidlc-docs/qa-checkpoints.md:37` cites **`SRS OQ-50`** on QA-01. **`srs.md` §12 has no OQ-50** — it ends at OQ-41. The id
that exists is **`personas OQ-50`**, the login identifier, which is exactly what QA-01 is blocked on. The correct
citation is `personas OQ-50` / GR-011. **Recorded, not fixed** — that file belongs to another writer. It is the only
out-of-range id across the PRD, the epics, the stories and the checkpoints.

**`SRS OQ-11`, the seed data volumes, is cited by no document.** `srs.md:504` raises it and `srs.md:356` points at it,
but no story, epic, capability or checkpoint names it. It is GR-078, and it blocks the seed loader and the demo from a
fresh clone.

**These markers are the correct outcome, not a defect.** A marker says "this value has no human ruling behind it". No
marker may be resolved by an agent.

`prd.md:63` raises one question with no source id at all — "the legal transitions themselves are not stated anywhere and
are not chosen here". Recorded as GR-087.

### What the agents could not write

- **No `.xlsx` twin of any business document.** §Plan before code item 2 requires both `.md` and Excel; only `.md` exists.
- **No manual QA file.** `aidlc-docs/construction/qa/` does not exist. `qa-checkpoints.md` §8 says the same.
- **No `.xlsx` twins.** §Plan before code item 2 requires them; nothing in this pass produced one.
- **No OKR target band.** All seven read `[set at the A3 HITL — sponsor owns the band]` — GR-088.
- **No column type, key, index or constraint** anywhere. `erd.md` writes `pending_type` as a Mermaid parser token and
  states it carries no meaning.
- **No status code** beyond the five `instructions.md` §Build item 8 lists and the `404` of §Every HR and CRM project
  item 3.
- **No stage transition rule.** `uml.md:24`–`uml.md:33` draws only forward transitions, which is a drawing, not a rule —
  GR-087.
- **No answer to `You decide`.** GR-072.

### A drawing that reads as a ruling

`uml.md:50` draws `ownB --> ownA : 2 working hours pass again`. Read literally, a lead cycles back to the salesperson
who already lost it. That is one of the readings GR-038 asks about, not a ruling on it — the diagram's own closing
table lists the same question as `PENDING` at `uml.md:155`. Recorded so nobody cites the drawing as the answer.

### Files the paper says the starter has, and this repository does not

- **`.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`** — §Before you start item 5 says "the starter has it". There
  is no `.aidlc/` directory. `AGENTS.md:33` forbids borrowing FleetManagement's copy, which self-declares "Reconstructed,
  not the original". GR-085.
- **`.gitignore`** — §Build item 12 says "Keep the starter's .gitignore: it must cover .env and every AI tool folder".
  There is none. GR-086.
- **`.gitattributes`** — absent. The sibling project added `*.md text eol=lf` before its first content commit, because
  CRLF silently breaks Mermaid. This project has four Mermaid documents and no `.gitattributes`.
- **`Makefile.example`** — §Test item 5 says "the starter has Makefile.example". Absent.
- **`SUBMISSION.md`** — §Hand in item 2 says the starter has it. Absent.
- **`SUBMISSION-FORMAT.md`** — `docs/adr/0008-stack-and-database.md:29` records that it "is not present in this
  repository, so the full list of alternative spellings is unknown".

### A path the checker may not read

§Plan before code item 2's example names `aidlc-docs/inception/requirements/brd.md` and `aidlc-docs/brd.xlsx`. The
actual file is `aidlc-docs/brd.md`, and no `.xlsx` exists. `AGENTS.md:13` says to keep the `.md` files "at the paths the
checker reads". Whether the example path or the actual path is the one the checker reads is unresolved — GR-084.

### The `_bmad/` contradiction

§Plan before code item 4 and the hand-in checklist require `_bmad/` committed. §Code and Git item 5 forbids committing
AI tool folders. `AGENTS.md:77` records that "the team decided to exclude it" — but no decision record exists for this
project, so that line has no human behind it either. GR-082.

---

## Next human actions, in order

1. **Answer the blocking questions.** `aidlc-docs/gap-register.md` §1, in its own ranking: GR-001 … GR-004 (the stack),
   GR-027 (the storage timezone), GR-048 (the concurrency-token shape), GR-049 (the status code when nobody is
   eligible), GR-037 ("next eligible"), GR-036 (the 2-hour clock's start point), GR-053 (the notice mechanism).
2. **Confirm the stack.** Back end, front end, database, QA automation, and one app at the root or several. This turns
   ADR-0008 from `Proposed` to `Decided`, satisfies SRS-078, and unblocks `SUBMISSION.md`.
3. **Confirm the repo layout.** One app at the root or several in folders. This turns ADR-0009 from `Proposed` to
   `Decided` and fixes the Dockerfile, compose file, migration, worker and OpenAPI paths.
4. **Confirm the `You decide` item** — won leads or confirmed orders — and supply the reason, which §Plan before code
   item 6 requires **in the SRS**. This closes GR-072 and unblocks SRS-030 and `GET /targets/me`.
5. **Check the handoff gate.** Act 2 may not start until the plan and design are approved: the story files and the QA
   checkpoints exist, every business document names its BMad agent, no `<...>` template line survives, and the blocking
   questions above have a human answer.

**Until step 5 passes, no code may be written.** `instructions.md` §Plan before code: "Code starts after the plan and
design are approved."
