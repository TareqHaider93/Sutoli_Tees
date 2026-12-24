# Bug list — Sutoli Tees

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Written:** 2026-12-24
**Written from:** `instructions.md` §Test items 6 and 9, `aidlc-docs/construction/qa/test-plan.md` §5, §6, §8 and §9,
`aidlc-docs/construction/qa/test-cases.md` §0, §1 and §3.1,
`aidlc-docs/construction/qa/exploratory-and-role-based-access.md` §0.4,
`docs/adr/0020-notices-history-and-follow-up.md`, `docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md`,
`docs/adr/0026-sign-out-and-the-signed-in-identity.md`,
`aidlc-docs/stories/005-a-lead-records-quantity-sizes-colours-and-deadline.md`,
`aidlc-docs/stories/008-every-ownership-change-is-kept-in-history.md`, `aidlc-docs/qa-checkpoints.md` §2 and §6,
`aidlc-docs/srs.md` §OQ-08 and §OQ-38, `aidlc-docs/gap-register.md`, `aidlc-docs/aidlc-state.md`,
`aidlc-docs/operations/deployment-plan.md` §10, `docs/getting-started.md`, `docs/run-full-flow.md`,
`docs/work-distribution.md`, `docs/developer-guide.md`, `docs/system-design.md`, `docs/api/openapi.yaml`,
`src/api/SutoliTees/Endpoints/AuthEndpoints.cs`, `src/api/SutoliTees/Domain/Leads/OwnershipChange.cs`,
`src/api/SutoliTees/Data/Configurations/LeadConfiguration.cs`,
`src/api/SutoliTees/Data/Migrations/20261223102245_AddLeadOwnerHistory.cs`,
`src/api/SutoliTees/Jobs/LeadDeadlineJob.cs`, `src/tests/SutoliTees.Api.Tests/OpenApiDocumentTests.cs`,
`src/tests/SutoliTees.Api.Tests/ALeadIsStoredAsGivenTests.cs`,
`src/tests/SutoliTees.Api.Tests/SqlServerDatabase.cs`,
`src/tests/SutoliTees.Tests/ALeadRecordsItsAmountAndFollowUpTests.cs`,
`src/tests/SutoliTees.Tests/EveryOwnershipChangeIsKeptInHistoryTests.cs`.
**Document status:** written before any execution. Nothing in this repository has been built, run, linted or tested, so this
file records defects read from the tree at the cited lines; it does not report a result.

---

## 0. How to read a bug

`instructions.md:120` asks for "each bug with its severity, steps to reproduce and status". `instructions.md:110` asks that
"every bug you fix gets a test that would have caught it". Each bug below carries both, plus the source that rules it.

| Field | Meaning |
|---|---|
| **Id** | One of the four ids the committed QA files already name. No extra bug is recorded here and no id is renumbered |
| **Severity** | severity not ruled — see §5 |
| **Steps to reproduce** | What a person does to see it. None of it has been performed |
| **Expected** | Quoted from the ADR or the document that rules it |
| **Actual** | Read from the tree at the cited lines. It is not an observation of a running system |
| **Status** | `Open`, the word `aidlc-docs/construction/qa/test-plan.md:232` uses for a defect that is not closed |
| **Ruling source** | The ADR or document that decides the question. Where two documents disagree, the ADR is the authority |
| **Test that would have caught it** | The test `instructions.md:110` requires once the defect is fixed |
| **Result** | Every row reads the same sentence |

**The result sentence.** Every Result cell reads:

> Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

Four independent records say so: `docs/getting-started.md:18` and `docs/getting-started.md:446`, `docs/run-full-flow.md:277`,
`aidlc-docs/qa-checkpoints.md:541` and `memory-bank/bolts/006-web-and-e2e/ddd-03-test-report.md:5`. No pass, no fail, no
percentage and no defect count that implies execution is written anywhere in this file.

**Where two documents disagree, the ADR is the authority**, and the disagreement is the defect
(`aidlc-docs/construction/qa/test-plan.md:281`; `aidlc-docs/construction/qa/test-cases.md:37`).

**No gap-register row is closed by this file.** GR-080 stays `open` (`aidlc-docs/gap-register.md:285`), GR-088 stays `open`
(`aidlc-docs/gap-register.md:303`) and GR-010 stays answered in part only (`aidlc-docs/gap-register.md:33`).

---

## 1. BUG-001 — `docs/getting-started.md` §3 blocker 0.11 describes an OpenAPI file that is not the one on disk

| Field | Value |
|---|---|
| **Id** | BUG-001 |
| **Named by** | `aidlc-docs/construction/qa/test-plan.md:205` and `aidlc-docs/construction/qa/test-plan.md:267` |
| **Severity** | severity not ruled — see §5 |
| **Status** | Open |
| **Result** | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Steps to reproduce.** Open `docs/getting-started.md:95` and read the State column of blocker 0.11. Then open
`docs/api/openapi.yaml` and read the paths it carries.

**Expected.** `instructions.md:60` requires the committed document to be "matching every endpoint the code has", and
`docs/adr/0026-sign-out-and-the-signed-in-identity.md:95` records that "`docs/api/openapi.yaml` gains `/auth/logout` and
`/auth/me`; it is regenerated with `make openapi`, never hand-edited, and `OpenApiDocumentTests` fails the build when the
two differ." A document that describes the file must therefore describe the file that is on disk.

**Actual, read from the tree on 2026-12-24.**

- `docs/getting-started.md:95` says the file "is committed but describes 13 operations, and the code maps 15 routes (ADR
  0026 added `POST /auth/logout` and `GET /auth/me`)". It no longer says the file is absent, and its counts no longer
  describe the file that is on disk.
- **The file on disk carries both routes.** `/auth/logout` is at `docs/api/openapi.yaml:94` and `/auth/me` at
  `docs/api/openapi.yaml:103`. Read on 2026-12-24 the file holds 798 lines, 14 path keys — at `docs/api/openapi.yaml:14`,
  `:45`, `:64`, `:94`, `:103`, `:122`, `:135`, `:222`, `:265`, `:295`, `:327`, `:357`, `:381` and `:423` — and 15
  operations.
- **The version at `HEAD` does not.** `aidlc-docs/aidlc-state.md:109` records that the committed version "is 770 lines
  and 10 paths and carries neither", and `aidlc-docs/aidlc-state.md:159` records that the working tree and the index
  hold the 798-line file while `HEAD` holds the older one. Which count describes the committed file is not agreed
  between the two records: `aidlc-docs/construction/qa/test-plan.md:166` says the committed document "carries 12 paths
  and 13 operations" and `aidlc-docs/aidlc-state.md:109` says 10 paths. No source rules which is right, and this file
  does not run a command to settle it.
- The code maps 15 routes, including `app.MapPost("/auth/logout", Logout)` at
  `src/api/SutoliTees/Endpoints/AuthEndpoints.cs:35` and `app.MapGet("/auth/me", MeAsync)` at
  `src/api/SutoliTees/Endpoints/AuthEndpoints.cs:42`.
- Other documents still say the file is absent: `docs/work-distribution.md:247` ("`docs/api/openapi.yaml` does not
  exist"), `aidlc-docs/operations/deployment-plan.md:305` ("`docs/api/openapi.yaml` is not committed"),
  `docs/system-design.md:687` ("The committed OpenAPI document is not in the repository"),
  `docs/developer-guide.md:150` ("Until it exists") and `memory-bank/maintenance-log.md:44`.
- `aidlc-docs/construction/qa/test-plan.md:166` and `aidlc-docs/construction/qa/test-plan.md:196` carry the stale
  counts "12 paths and 13 operations".

**Ruling source.** `instructions.md:58` to `instructions.md:60`; `docs/adr/0026-sign-out-and-the-signed-in-identity.md:95`.
The drift test `the_committed_document_matches_the_generated_one`
(`src/tests/SutoliTees.Api.Tests/OpenApiDocumentTests.cs:46`) compares `paths`
(`src/tests/SutoliTees.Api.Tests/OpenApiDocumentTests.cs:63`). Whether it passes is unproven, because it has never been
run; `docs/api/openapi.yaml:5` records that the file is generated and must not be hand-edited.

**Test that would have caught it.** The drift test catches the committed file drifting from the code. It reads no team
document, so nothing committed would catch a document describing the file wrongly. `instructions.md:110` requires a test
for every fixed bug; whether a test must cover the wording of the team documents is not ruled, and a human ruling through
`aidlc-docs/aidlc-state.md` must say so (`docs/work-distribution.md:670`).

**Who may fix it.** `docs/getting-started.md` and `docs/api/openapi.yaml` are Tareq's
(`docs/work-distribution.md:156`; `docs/work-distribution.md:160`). Files under `aidlc-docs/` are nobody's to edit without
asking, and a change there is a decision that goes through `aidlc-docs/aidlc-state.md`
(`docs/work-distribution.md:158`).

---

## 2. BUG-002 — `docs/run-full-flow.md` §1 and §9 item 1 describe an OpenAPI file that is not the one on disk

| Field | Value |
|---|---|
| **Id** | BUG-002 |
| **Named by** | `aidlc-docs/construction/qa/test-plan.md:267`, which assigns BUG-001 and BUG-002 to this one defect |
| **Severity** | severity not ruled — see §5 |
| **Status** | Open |
| **Result** | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Steps to reproduce.** Open `docs/run-full-flow.md:19` and read the row for `docs/api/openapi.yaml`. Then open
`docs/run-full-flow.md:253` and read §9 item 1. Then open `docs/api/openapi.yaml` and read the paths it carries.

**Expected.** The same ruling as BUG-001: `instructions.md:60` requires the committed document to be "matching every
endpoint the code has", and `docs/adr/0026-sign-out-and-the-signed-in-identity.md:95` records that the file gains
`/auth/logout` and `/auth/me`.

**Actual, read from the tree on 2026-12-24.**

- `docs/run-full-flow.md:19` says "Committed, 13 operations" and points at "§9 blocker 1 — stale: ADR 0026 added two
  routes it does not carry".
- `docs/run-full-flow.md:253` says "**`docs/api/openapi.yaml` is committed but stale.** It describes 13 operations and
  the code maps 15 routes: ADR 0026 added `POST /auth/logout` and `GET /auth/me`, which the file does not carry."
- The file does carry both: `docs/api/openapi.yaml:94` and `docs/api/openapi.yaml:103`. The route count the document
  quotes is the code's 15, which the file now matches at 15 operations.
- The remedy the document gives — regenerate with `make openapi` (`docs/run-full-flow.md:257`; `Makefile:134`) — is the
  right one, and `docs/api/openapi.yaml:3` records the generator command the file was written by.

**Ruling source.** `instructions.md:58` to `instructions.md:60`; `docs/adr/0026-sign-out-and-the-signed-in-identity.md:95`.

**Test that would have caught it.** The same answer as BUG-001: `the_committed_document_matches_the_generated_one`
(`src/tests/SutoliTees.Api.Tests/OpenApiDocumentTests.cs:46`, comparing `paths` at
`src/tests/SutoliTees.Api.Tests/OpenApiDocumentTests.cs:63`) catches file-versus-code drift and reads no document. No
committed test reads `docs/run-full-flow.md`. Whether one is required is not ruled; a human ruling through
`aidlc-docs/aidlc-state.md` must say so (`docs/work-distribution.md:670`).

**Who may fix it.** Not ruled. `docs/work-distribution.md:160` names Tareq as the owner of three team documents —
`docs/work-distribution.md`, `docs/developer-guide.md` and `docs/getting-started.md` — and does not name an owner for
`docs/run-full-flow.md`. A human must name one (`docs/work-distribution.md:113`).

---

## 3. BUG-010 — AC5.5 and QA-26 say an open lead carries a next follow-up date; ADR 0020 GR-067 rules it optional

| Field | Value |
|---|---|
| **Id** | BUG-010 |
| **Named by** | `aidlc-docs/construction/qa/test-cases.md:116` and `aidlc-docs/construction/qa/test-cases.md:457` |
| **Severity** | severity not ruled — see §5 |
| **Status** | Open |
| **Result** | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Steps to reproduce.** Read AC5.5 at
`aidlc-docs/stories/005-a-lead-records-quantity-sizes-colours-and-deadline.md:15` and QA-26 at
`aidlc-docs/qa-checkpoints.md:84`. Then read GR-067 at `docs/adr/0020-notices-history-and-follow-up.md:66`. Once a
stack runs, create a lead with `POST /leads` and read `nextFollowUp` on the stored lead.

**Expected, quoted from the ruling.** `docs/adr/0020-notices-history-and-follow-up.md:68`: "**`leads.next_follow_up_date`
is a nullable calendar date, set by the salesperson.** It is not required at creation and has no default."
`docs/adr/0025-demo-happy-path-and-web-aligned-shapes.md:70`: "`nextFollowUp` is `yyyy-MM-dd` or `null` — the name the
screen reads". Per the ADR, `nextFollowUp` is `null` on a new lead.

**Actual, read from the tree on 2026-12-24.**

- AC5.5 says "Given a lead is open, when it is stored, then it carries a next follow-up date"
  (`aidlc-docs/stories/005-a-lead-records-quantity-sizes-colours-and-deadline.md:15`). QA-26 says the checkpoint "holds a
  next follow-up date on every open lead" (`aidlc-docs/qa-checkpoints.md:84`). The module rule reads "Every open lead or
  order has one owner and a next follow-up date" (`instructions.md:92`).
- The ADR rules the column optional with no default, and the SRS records the answer to OQ-08
  (`aidlc-docs/srs.md:544`).
- No route writes the column: `docs/system-design.md:682` records "No route writes `leads.next_follow_up_date`. The
  column exists and the job reads it". The only reader is the per-minute job
  (`src/api/SutoliTees/Jobs/LeadDeadlineJob.cs:146`), and the column is mapped nullable
  (`src/api/SutoliTees/Data/Configurations/LeadConfiguration.cs:65`).
- The criterion wording is stale, not the code. The ADR is the authority, and the disagreement is the defect
  (`aidlc-docs/construction/qa/test-plan.md:272`; `aidlc-docs/construction/qa/test-cases.md:37`).

**Ruling source.** `docs/adr/0020-notices-history-and-follow-up.md:66` to `docs/adr/0020-notices-history-and-follow-up.md:74`
(GR-067); `aidlc-docs/srs.md:544`.

**Test that would have caught it.** Two committed tests prove the ADR's side and would catch the code drifting from it:
`a_new_lead_carries_no_follow_up_date_by_default`
(`src/tests/SutoliTees.Tests/ALeadRecordsItsAmountAndFollowUpTests.cs:55`) and `a_stored_lead_reads_back_with_no_follow_up_date`
(`src/tests/SutoliTees.Api.Tests/ALeadIsStoredAsGivenTests.cs:54`), which is skipped when `ConnectionStrings__Sutoli`
is unset (`src/tests/SutoliTees.Api.Tests/SqlServerDatabase.cs:12`). Neither reads the criterion, so no test would catch
the criterion wording drifting from the ADR. Whether AC5.5 and QA-26 are reworded, or a route is added that writes the
date, is a human ruling through `aidlc-docs/aidlc-state.md` (`docs/work-distribution.md:670`;
`aidlc-docs/construction/qa/test-plan.md:272`).

---

## 4. BUG-011 — AC8.5 and QA-41 say an ownership-change history row carries a reason; ADR 0020 GR-061 rules there is none

| Field | Value |
|---|---|
| **Id** | BUG-011 |
| **Named by** | `aidlc-docs/construction/qa/test-cases.md:153` and `aidlc-docs/construction/qa/test-cases.md:457` |
| **Severity** | severity not ruled — see §5 |
| **Status** | Open |
| **Result** | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

**Steps to reproduce.** Read AC8.5 at `aidlc-docs/stories/008-every-ownership-change-is-kept-in-history.md:15` and QA-41
at `aidlc-docs/qa-checkpoints.md:114`. Then read GR-061 at `docs/adr/0020-notices-history-and-follow-up.md:47`. Then read
the `lead_owner_history` columns at
`src/api/SutoliTees/Data/Migrations/20261223102245_AddLeadOwnerHistory.cs:18`.

**Expected, quoted from the ruling.** `docs/adr/0020-notices-history-and-follow-up.md:49`: "**`lead_owner_history` stores
the new owner and the moment of the change, and nothing else.**" The same paragraph adds "There is no reason column and
no column naming the previous owner — the previous owner is the preceding row for that lead"
(`docs/adr/0020-notices-history-and-follow-up.md:52`). Per the ADR the row carries no reason.

**Actual, read from the tree on 2026-12-24.**

- AC8.5 says "Given an ownership change happened, when the history row is read, then the reason for the change is
  present" (`aidlc-docs/stories/008-every-ownership-change-is-kept-in-history.md:15`). QA-41 says the checkpoint "carries
  the reason for an ownership change in history" (`aidlc-docs/qa-checkpoints.md:114`).
- No reason column exists. The migration creates `id`, `lead_id`, `owner_id` and `changed_at` only
  (`src/api/SutoliTees/Data/Migrations/20261223102245_AddLeadOwnerHistory.cs:18` to
  `src/api/SutoliTees/Data/Migrations/20261223102245_AddLeadOwnerHistory.cs:22`), and the entity holds `Sequence`,
  `LeadId`, `OwnerEmployeeId` and `ChangedAt` (`src/api/SutoliTees/Domain/Leads/OwnershipChange.cs:16` to
  `src/api/SutoliTees/Domain/Leads/OwnershipChange.cs:23`).
- The SRS records the answer to OQ-38 (`aidlc-docs/srs.md:574`).
- `aidlc-docs/construction/qa/test-plan.md:163` lists AC8.5 among the 18 criteria that no test file names, so the
  criterion is unproven as well as stale.
- The ADR is the authority, and the disagreement is the defect (`aidlc-docs/construction/qa/test-plan.md:272`).

**Ruling source.** `docs/adr/0020-notices-history-and-follow-up.md:47` to `docs/adr/0020-notices-history-and-follow-up.md:55`
(GR-061); `aidlc-docs/srs.md:574`.

**Test that would have caught it.** `EveryOwnershipChangeIsKeptInHistoryTests`
(`src/tests/SutoliTees.Tests/EveryOwnershipChangeIsKeptInHistoryTests.cs:7`) proves what the row does carry — the owner
and the moment (`:19`), a further row per change (`:30`) and the UTC moment (`:43`). No committed test asserts that no
reason column exists, so nothing would catch a reason column being added against GR-061. Whether such a test is required
is a human ruling through `aidlc-docs/aidlc-state.md` (`docs/work-distribution.md:670`).

---

## 5. Counts, and what is not ruled

| Kind | Ids |
|---|---|
| Defects recorded | BUG-001, BUG-002, BUG-010, BUG-011 |
| Defects executed or verified | none |

**Severity is not ruled, and no severity is invented here.** `aidlc-docs/operations/deployment-plan.md:469` records
"Severity levels and response targets. `PENDING`. Reason: no source supplies a severity scale or a response time, and
inventing one is forbidden." Every bug above therefore reads "severity not ruled". Who must rule it: a human, raised
through `aidlc-docs/aidlc-state.md` (`docs/work-distribution.md:670`). Until a scale exists, exit criterion 8 of
`aidlc-docs/construction/qa/test-plan.md:232` cannot be evaluated.

**The split of BUG-001 and BUG-002 is not ruled.** `aidlc-docs/construction/qa/test-plan.md:205` logs the whole statement
as BUG-001, and `aidlc-docs/construction/qa/test-plan.md:267` names both ids for the same statement. This file records
BUG-001 against `docs/getting-started.md` §3 blocker 0.11 and BUG-002 against `docs/run-full-flow.md` §1 and §9 item 1.
If the mapping matters, a human must confirm it.

**No id is created here for a question another QA file defers to `bugs.md`.**
`aidlc-docs/construction/qa/exploratory-and-role-based-access.md:114`, `:443`, `:495` and `:507`, and
`aidlc-docs/construction/qa/uat.md:67`, each leave a disagreement or a defect for `bugs.md` to record without naming an
id. No id exists for them and none is invented. A human must rule whether each becomes a bug.

**No case, no walk and no scenario has been executed.** No pass, no fail, no percentage and no defect count that implies
execution is written anywhere in this file. The reason is the one stated in §0.
