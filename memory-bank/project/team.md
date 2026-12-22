# Team

## The four developers

| Dev | Level | GitHub | Owns | Stories |
|---|---|---|---|---|
| **Tareq Haider** | Senior | `TareqHaider93` | E04 — lead assignment · the shared `common/` layer · the method setup | 015–021 |
| **Kashfia** | Dev | `JKashfia` | E01 — access, employees, customers · E02 — lead lifecycle | 001–009 |
| **Rakibul** | Dev | `curious-rakib` | E03 — shifts, roster, leave, attendance · E05 — reports and targets | 010–014, 022–024 |
| **Minhaz** | Trainee | `minhazur-rahman250` | the front end — the six surfaces · the `e2e/` tests | — |

**Ownership is by source subtree, not by story.** Splitting by story puts four people in the
same folders within the hour. Each person owns a vertical slice — data, rule, endpoint, test —
and one set of folders.

**Nobody edits a file another person owns.** Need a change there? Write it in
`aidlc-docs/aidlc-state.md` and ask.

24 stories, 5 epics, 141 QA checkpoints. The developer → unit → bolt → stories mapping is in
`docs/work-distribution.md` and `memory-bank/story-index.md`.

## The BMad agents

BMad writes the business documents into `aidlc-docs/`; AI-DLC consumes them. Every business
document carries a `BMAD agent:` line naming its author.

| Agent | Writes |
|---|---|
| Analyst | `aidlc-docs/requirements.md`, `aidlc-docs/brd.md` |
| PM | `aidlc-docs/prd.md` |
| Architect | `aidlc-docs/srs.md`, `aidlc-docs/inception/application-design/*` |
| UX Designer | `aidlc-docs/personas.md`, `aidlc-docs/inception/application-design/use-cases.md` |
| PO | `aidlc-docs/epics.md`, `aidlc-docs/stories/*`, `aidlc-docs/qa-checkpoints.md` |

BMad config and scripts live in `_bmad/`, **excluded from the commit by human ruling on
2026-12-22** (GR-082). `core.output_folder` in `_bmad/config.toml` must point at `aidlc-docs/`,
not the default `_bmad-output/` — the checker reads `aidlc-docs/`.

## The two acts

**Act 1 — BMad.** Requirements → BRD → PRD → SRS → personas → epics → stories with acceptance
criteria → QA checkpoints. Every value traces to the brief, to `instructions.md`, or to a human
ruling.

**Act 2 — AI-DLC.** The memory bank — `memory-bank/` — is **derived from `aidlc-docs/`**. Units,
bolts and stories are elaborated from the epics and story files, never invented. Where
`aidlc-docs/` and `memory-bank/` differ, **`aidlc-docs/` wins**.

**No `aidlc-docs/a2-answers.md` exists, and no agent may create one.** An unanswered question
stays a `GR-nnn` with a blank answer.

## The approval gates

| Gate | Who | Why |
|---|---|---|
| Plan and design approved before code | Human | `instructions.md` §Plan before code: "Code starts after the plan and design are approved." |
| A `You decide` item — the choice **and its reason** in the SRS | Human | §Plan before code item 6 |
| A `Blocked: GR-nnn` marker on an acceptance criterion | Human | A marker says "no human ruling behind this value". **No agent resolves one.** |
| A change to a `Decided` ADR | Human, via `aidlc-docs/aidlc-state.md` | The only way a decision changes |
| build / test / install / lint / commit | The developer who needs it | Ask first, every time |

## The four enforced roles

The brief's tech-spec table names four roles, and they are the only ones:

| Role | Notes |
|---|---|
| `owner` | Whether the owner sees every record or is scoped like everyone else — **GR-013** |
| `sales manager` | Whether "the sales manager" in req 10 and 11 is this role, and whether there is one — **GR-017** |
| `salesperson` | 5 of them, 2 senior. What makes one senior — **GR-023** |
| `operator` | 6 print operators on the two shifts |

Which actions each role may take at all is **GR-012**. **Sign-in is not connected** (ADR 0011), so
nothing is enforced yet — every route is open and answers without a token.

## Working practice

1. `git pull`. Four people push here.
2. Read your ADR's `Read when:` line, then the ADR.
3. Read your story's acceptance criteria in `aidlc-docs/stories/`.
4. Read `aidlc-docs/aidlc-state.md` for anything raised overnight.
5. **If a criterion carries `Blocked: GR-nnn`, stop on that criterion.** Record it and ask.
6. Build vertically: data → rule → endpoint → test.
7. One test per acceptance criterion, named after it. **No test that proves a framework rather
   than a business rule.**
8. Ask for authorisation before running build, test, lint or commit.
9. Commit small, conventional prefix, no AI co-author. Push a branch, open a PR. **Never push
   straight to `main`.**

## The commit rules

- Small steps; the message starts with `feat`, `fix`, `refactor`, `docs`, `test` or `chore`.
- **No AI tool as a commit co-author.** Read every line before committing; be able to explain it.
- Never commit `.env`, a password, a key or a token. Old commits are scanned too.
- Never commit `.claude/` or `.specsmd/`. `memory-bank/` **is** committed — it holds project
  artifacts, not a tool folder.
- The repo stays public until the results are out. Only the last commit before the deadline is
  counted.
