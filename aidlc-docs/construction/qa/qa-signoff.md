# QA sign-off — Sutoli Tees

**The release is not signed off.** No build, no test suite, no lint, no install, no browser run, no seed, no migration and no
coverage run has been performed in this repository, so no exit criterion has been met and no signature is possible.

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Written:** 2026-12-24
**Written from:** `instructions.md` §Test items 6, 8, 9 and 10, `aidlc-docs/construction/qa/test-plan.md` §6, §7 and §9,
`aidlc-docs/construction/qa/test-cases.md` §0 and §3, `aidlc-docs/construction/qa/exploratory-and-role-based-access.md` §0.2
and §2.5, `aidlc-docs/construction/qa/uat.md` §0.3, §0.5 and §4, `aidlc-docs/construction/qa/bugs.md`,
`aidlc-docs/qa-checkpoints.md` §6 and §8, `aidlc-docs/gap-register.md`, `aidlc-docs/aidlc-state.md`, `aidlc-docs/personas.md` §4,
`aidlc-docs/operations/deployment-plan.md` §6.1 and §10, `docs/work-distribution.md` §1, §2a and §7,
`docs/getting-started.md` §0 and §11, `docs/run-full-flow.md` §10, `docs/adr/0010-serializable-assignment-lock.md`,
`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md`, `docs/adr/0026-sign-out-and-the-signed-in-identity.md`,
`src/tests/SutoliTees.Api.Tests/SqlServerApiFactory.cs` and `e2e/playwright.config.ts`.
**Document status:** written before any execution. Nothing in this repository has been built, run, linted or tested, so this
file records which exit criteria are true today and leaves every signature line empty. It is not a release note.

---

## 1. What this document is

`instructions.md:121` asks for "`qa-signoff.md` at the end" of the hand-written QA set.
`aidlc-docs/construction/qa/test-plan.md:219` says "The release may be signed off only when every line below is true.
`qa-signoff.md` records which are true today; today none of them is."
`aidlc-docs/construction/qa/test-plan.md:256` says "`qa-signoff.md` records the release as **not signed off**."

**The result sentence.** Every result field in this file reads:

> Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

Four independent records say so: `docs/getting-started.md:18` and `docs/getting-started.md:446`, `docs/run-full-flow.md:277`,
`aidlc-docs/qa-checkpoints.md:541` and `memory-bank/bolts/006-web-and-e2e/ddd-03-test-report.md:5`. No pass, no fail, no
percentage, no coverage figure and no defect count that implies execution is written anywhere in this file.

**No gap-register row is closed here.** GR-080 stays `open` (`aidlc-docs/gap-register.md:285`), GR-088 stays `open`
(`aidlc-docs/gap-register.md:303`) and GR-010 stays answered in part only (`aidlc-docs/gap-register.md:33`).

---

## 2. The ten exit criteria, quoted

Each criterion is quoted from `aidlc-docs/construction/qa/test-plan.md` §6. The right-hand column states whether it is true
today and why. **None of the ten is true today.**

### Criterion 1

> "Every one of the 141 checkpoints has a named test, or a recorded manual case, and each has been executed."
> (`aidlc-docs/construction/qa/test-plan.md:222`)

| True today | Why |
|---|---|
| No | Nothing has been executed. The recorded cases are written and unexecuted: `aidlc-docs/construction/qa/test-cases.md:445` reads "Cases executed \| 0 \| none", `aidlc-docs/construction/qa/exploratory-and-role-based-access.md:72` reads "Rows executed \| 0 \| none" and `aidlc-docs/construction/qa/uat.md:197` reads "Scenarios walked with the owner \| 0 \| none". A recorded manual case exists for every criterion; execution is the part that has not happened. Separately, `aidlc-docs/construction/qa/test-plan.md:163` records that 18 of the 141 criteria are named by no test file. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 2

> "Every test passes and the linter reports no errors (`instructions.md` §Test item 8)."
> (`aidlc-docs/construction/qa/test-plan.md:223`)

| True today | Why |
|---|---|
| No | No test has been run and no linter has been run. `aidlc-docs/qa-checkpoints.md:541` records "no coverage report has been produced, because no build, test suite, lint or coverage run has been performed." No pass count and no fail count is known, so this file states neither. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 3

> "A coverage report exists for each part. The targets are API 80% and web 65%; ADR 0022 GR-076 and GR-077 rule that the
> coverage figures, the complexity limit of 15 and the under-5% duplication figure are illustrative, not gates."
> (`aidlc-docs/construction/qa/test-plan.md:224`)

| True today | Why |
|---|---|
| No | No coverage report exists. `aidlc-docs/qa-checkpoints.md:541` records that the targets "are still targets, not measurements". The 80% and 65% figures are the module's own numbers, quoted at `aidlc-docs/qa-checkpoints.md:529` and `aidlc-docs/qa-checkpoints.md:530`, and `docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:76` rules them "illustrative, not gates". No measured percentage is written here. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 4

> "The lock suite ran against SQL Server with no `Skipped` on `SqlServerApiFactory`, and it fails when the isolation level
> is dropped (ADR 0010)." (`aidlc-docs/construction/qa/test-plan.md:226`)

| True today | Why |
|---|---|
| No | No lock suite exists and none has run. `aidlc-docs/construction/qa/test-plan.md:162` records "No test class uses `SqlServerApiFactory`, so story 019's lock has no test at all", and `aidlc-docs/construction/qa/test-cases.md:298` repeats it. The fixture skips rather than fails when `ConnectionStrings__Sutoli` is unset (`aidlc-docs/construction/qa/test-plan.md:89`), so even a later green run must be read for `Skipped` before this criterion can be judged. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 5

> "Both Playwright projects, `chromium` and `phone`, ran every spec."
> (`aidlc-docs/construction/qa/test-plan.md:228`)

| True today | Why |
|---|---|
| No | No browser run has happened. `docs/run-full-flow.md:277` records "No build, no test suite, no lint, no browser run, no seed was executed while writing this file." The two projects are configured (`aidlc-docs/construction/qa/test-plan.md:28`), and the tree holds five specs (`aidlc-docs/construction/qa/test-plan.md:134`), and none has run. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 6

> "Every manual case in `test-cases.md`, the exploratory charter and the role-based access walk in
> `exploratory-and-role-based-access.md` has been executed and recorded."
> (`aidlc-docs/construction/qa/test-plan.md:229`)

| True today | Why |
|---|---|
| No | All three files are written and every result cell in them reads the same sentence. `aidlc-docs/construction/qa/test-cases.md:26` and `aidlc-docs/construction/qa/exploratory-and-role-based-access.md:30` state it; `aidlc-docs/construction/qa/exploratory-and-role-based-access.md:72` and `:562` both read "Rows executed \| 0 \| none". Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 7

> "Every owner's scenario in `uat.md` has been walked with the owner and its result recorded."
> (`aidlc-docs/construction/qa/test-plan.md:231`)

| True today | Why |
|---|---|
| No | No scenario has been walked. `aidlc-docs/construction/qa/uat.md:202` records "**No scenario in this file has been walked with the owner, and none has been executed.**" No owner is named: `aidlc-docs/construction/qa/uat.md:175` records that who the owner is "— no name, no count, no contact" is not stated, and that the seeded `owner@example.com` is fictional seed data and is not the owner (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:57`). Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 8

> "No defect in `bugs.md` is open at a severity that blocks the release, and every fixed defect has a test that would have
> caught it (§Test item 6)." (`aidlc-docs/construction/qa/test-plan.md:232`)

| True today | Why |
|---|---|
| No | Two reasons, and neither is a count of executed defects. First, every defect in `bugs.md` is `Open`. Second, no severity scale exists, so "a severity that blocks the release" cannot be evaluated: `aidlc-docs/operations/deployment-plan.md:469` records "Severity levels and response targets. `PENDING`. Reason: no source supplies a severity scale or a response time, and inventing one is forbidden." A human ruling through `aidlc-docs/aidlc-state.md` must supply the scale (`docs/work-distribution.md:670`). No defect has been fixed, so the second half of the criterion has nothing to judge yet. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 9

> "The scope guard passes on the full tree (`node scripts/guard-scope.mjs`, or `make guard`)."
> (`aidlc-docs/construction/qa/test-plan.md:234`)

| True today | Why |
|---|---|
| No | The guard has not been run, so whether it passes is unknown. This file does not run it: the command policy forbids running a command without explicit authorisation (`docs/getting-started.md:15`), and a sign-off document is not that authorisation. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Criterion 10

> "`qa-signoff.md` is signed by the people named in it. No agent signs it."
> (`aidlc-docs/construction/qa/test-plan.md:235`)

| True today | Why |
|---|---|
| No | This file is not signed. Every signature line in §4 is empty, and no agent signs it. Result: Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

---

## 3. Who must sign, and what each signature covers

`aidlc-docs/construction/qa/test-plan.md:235` says the file "is signed by the people named in it". The names and roles below
are read from `docs/work-distribution.md` §1. **No source states who must sign a release, so the split of duties below is not
ruled and must be confirmed by a human** (`docs/work-distribution.md:670`).

| Person | Role in the team (`docs/work-distribution.md`) | What a signature would cover | Signature |
|---|---|---|---|
| Tareq Haider | Senior; owns E04 lead assignment, the shared `common/` layer, the method setup, `Program.cs`, `docs/api/openapi.yaml` and the three team documents (`docs/work-distribution.md:15`; `:155`; `:156`; `:160`) | The technical release: the build, the tests, the lint, the coverage reports, the lock suite and the scope guard — criteria 2, 3, 4, 5 and 9 | |
| Kashfia | Dev; owns E01 access, employees, customers and E02 lead lifecycle, stories 001–009 (`docs/work-distribution.md:16`) | The manual cases and the role-based access walk for her slices — criterion 6 | |
| Rakibul | Dev; owns E03 shifts, roster, leave, attendance and E05 reports and targets, stories 010–014 and 022–024 (`docs/work-distribution.md:17`) | The manual cases and the role-based access walk for his slices — criterion 6 | |
| Minhaz | Trainee; owns the front end, the six surfaces and the e2e tests (`docs/work-distribution.md:18`; `:143`) | The browser suite in both projects and the front-end surfaces — criterion 5 | |
| The owner | The `owner` persona, whose scenarios are walked in `uat.md` (`aidlc-docs/personas.md:47`) | The owner's acceptance — criterion 7. **No name is known.** `aidlc-docs/personas.md:63` records that the brief "gives the owner no name, no count and no contact", and the seeded `owner@example.com` / Tareq Rahman (`docs/run-full-flow.md:62`) is fictional seed data ruled by ADR 0022 (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:57`) and is **not** the owner. A human must name the owner before this line can be filled (`aidlc-docs/construction/qa/uat.md:175`) | |

**No agent signs this file.** The signature lines above are empty for three reasons, each recorded in the repository:

1. **Nothing has been executed.** `docs/getting-started.md:446` records "**No build, test, install, lint or coverage run has
   been performed in this repository.**" A signature would attest to a result that does not exist.
2. **No criterion is met.** `aidlc-docs/construction/qa/test-plan.md:219` records that "today none of them is".
3. **The method forbids it.** `aidlc-docs/construction/qa/test-plan.md:235` states "No agent signs it", and
   `docs/work-distribution.md:401` records that "Every `Blocked:` marker is the correct outcome, not a defect… No agent
   resolves one."

---

## 4. Signature lines — empty

Each line is left blank on purpose. Filling one requires the evidence in §2 to exist.

| | |
|---|---|
| Release signed off | **No** |
| Date | |
| Tareq Haider — technical release | |
| Kashfia — manual cases and access walk, her slices | |
| Rakibul — manual cases and access walk, his slices | |
| Minhaz — browser suite and front-end surfaces | |
| The owner — user acceptance (name not ruled) | |

---

## 5. What is not ruled, and who must rule it

| # | Not ruled | Why | Who must rule it |
|---|---|---|---|
| 1 | Who must sign, and what each signature covers | `aidlc-docs/construction/qa/test-plan.md:235` says the file is "signed by the people named in it" and names nobody. §3 reads the names from `docs/work-distribution.md` §1 and states a split; no source states that split | A human, through `aidlc-docs/aidlc-state.md` (`docs/work-distribution.md:670`) |
| 2 | The severity scale that criterion 8 needs | `aidlc-docs/operations/deployment-plan.md:469` records that no source supplies one and that inventing one is forbidden | A human, through `aidlc-docs/aidlc-state.md` |
| 3 | Who the owner is | `aidlc-docs/personas.md:63` records that the brief gives the owner no name, no count and no contact | A human. The seeded account is fictional (`docs/adr/0022-the-seed-the-deployment-and-the-test-tooling.md:57`) and is not the owner |
| 4 | The acceptance thresholds a release is judged against | GR-088, the OKR target bands, is `open`, and `aidlc-docs/gap-register.md:303` records that it blocks "the UAT exit criteria" | A sponsor at the A3 HITL (`aidlc-docs/construction/qa/uat.md:176`). The row stays open and no agent may close it |
| 5 | The submission deadline that bounds when a session can happen | GR-080 is `open` (`aidlc-docs/gap-register.md:285`) | A human. The row stays open |
| 6 | The token lifetime, the lockout duration and the hashing algorithm's name | GR-010 is answered in part only (`aidlc-docs/gap-register.md:33`); `docs/adr/0026-sign-out-and-the-signed-in-identity.md:108` records them as unchanged and open | A human, through `aidlc-docs/aidlc-state.md` |

**No gap-register row is closed by this file.** GR-080 and GR-088 stay `open`, and GR-010 stays partially answered.

---

## 6. Counts

| Kind | Count | Source |
|---|---|---|
| Exit criteria | 10 | `aidlc-docs/construction/qa/test-plan.md:222` to `:235` |
| Exit criteria true today | 0 | §2 |
| Signatures | 0 | §4 |
| Defects recorded in `bugs.md` | 4 | BUG-001, BUG-002, BUG-010, BUG-011 |
| Defects executed or verified | 0 | `aidlc-docs/construction/qa/bugs.md` §5 |
| Manual cases executed | 0 | `aidlc-docs/construction/qa/test-cases.md:445` |
| Exploratory and access rows executed | 0 | `aidlc-docs/construction/qa/exploratory-and-role-based-access.md:72`; `:562` |
| Owner scenarios walked | 0 | `aidlc-docs/construction/qa/uat.md:197` |

**The release is not signed off.** No pass, no fail, no percentage, no coverage figure and no defect count that implies
execution is written anywhere in this file. The reason is the one stated in §1: nothing in this repository has been built,
run, linted or tested.
