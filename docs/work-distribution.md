# Work distribution — Sutoli_Tees

Companion to `docs/developer-guide.md`. Read that first, then this.

> **Not a hand-in document.** `instructions.md` §Code and Git item 8 says "Write no documents beyond the ones this
> paper lists." Neither file is on that list. Delete both before the final commit, or keep them and accept the risk —
> a human call.

---

## 1. The team

| Dev | Level | GitHub | Owns | Stories |
|---|---|---|---|---|
| **Tareq Haider** | Senior | `TareqHaider93` | E04 — lead assignment · the shared `common/` layer · the method setup | 015–021 |
| **Kashfia** | Dev | `JKashfia` | E01 — access, employees, customers · E02 — lead lifecycle | 001–009 |
| **Rakibul** | Dev | `curious-rakib` | E03 — shifts, roster, leave, attendance · E05 — reports and targets | 010–014, 022–024 |
| **Minhaz** | Trainee | `minhazur-rahman250` | the front end — the six surfaces · the e2e tests | — |

24 stories, 5 epics, 141 QA checkpoints.

---

## 1a. The memory-bank map — developer → unit → bolt → stories

`memory-bank/` is the specsmd artifact tree, **derived from `aidlc-docs/`**. Where the two differ,
`aidlc-docs/` wins. Each row below is one person's queue: open the bolt, work the stages, tick the
criteria.

| Dev | Unit | Bolt | Stories | Unit file |
|---|---|---|---|---|
| **Kashfia** | 001-access-and-reference (E01) | `bolts/001-access-and-reference` | 001–004 | `memory-bank/intents/001-sutoli-tees-crm-hr/units/001-access-and-reference/unit-brief.md` |
| **Kashfia** | 002-leads-and-lifecycle (E02) | `bolts/002-leads-and-lifecycle` | 005–009 | `…/units/002-leads-and-lifecycle/unit-brief.md` |
| **Rakibul** | 003-shifts-roster-leave-attendance (E03) | `bolts/003-shifts-roster-leave-attendance` | 010–014 | `…/units/003-shifts-roster-leave-attendance/unit-brief.md` |
| **Tareq** | 004-lead-assignment (E04) | `bolts/004-lead-assignment` | 015–021 | `…/units/004-lead-assignment/unit-brief.md` |
| **Rakibul** | 005-reports-and-targets (E05) | `bolts/005-reports-and-targets` | 022–024 | `…/units/005-reports-and-targets/unit-brief.md` |
| **Minhaz** | 006-web-and-e2e | `bolts/006-web-and-e2e` | — (the six surfaces + the browser tests) | `…/units/006-web-and-e2e/unit-brief.md` |

**Bolt dependency order** — a bolt cannot start until every bolt it requires is complete:

```
001-access-and-reference ──┐
003-shifts-roster-leave-attendance ┴─► 002-leads-and-lifecycle
                                           └─► 004-lead-assignment ─► 005-reports-and-targets
006-web-and-e2e — requires 001–005; Minhaz starts on the roster view and the target view in parallel
```

**Every story starts `draft`, every bolt `planned`, every unit `stories-defined`.** Nothing has been
built. `memory-bank/story-index.md` is the same 24 rows with the `Owner` column, and is the file to
open for a queue.

**What each person should read first:** their ADR's `Read when:` line, then the ADR, then their
stories in `aidlc-docs/stories/`, then their unit brief. `memory-bank/standards/decision-index.md`
lists all eleven ADRs with their `Read when:` lines; four of them shape every slice.

---

## 2. Why this split

**Ownership is by source subtree, not by story.** Splitting by story puts four people in the same folders within the
hour. Each person owns a vertical slice — data, rule, endpoint, test — and one set of folders.

**The dependency order is real, and it is the brief's own:**

```
E01 access/employees ──┐
                       ├─► E02 lead lifecycle ──► E04 lead assignment ──► E05 reports/targets
E03 roster/leave/att. ─┘
```

E04 cannot start before E02 **and** E03. Requirement 9 reads three things at once: is this person rostered for the
current shift (E03), are they checked in (E03), are they on approved leave (E03) — and how many open leads do they
hold (E02). E05 reads what E02 and E04 produced, so it comes last.

**Why Tareq holds E04 and `common/`.** E04 is the rule the whole project exists for, and the one place where being
wrong is silent: a 300-piece lead goes to someone on leave and nobody finds out for six days. It carries the lock, the
seniority gate, the two ranking rules, the waiting lead, the 2-hour clock and the per-minute job. It is also the
critical path. The `common/` layer — clock, error shape, scope filter, the working-day calendar — is shared
infrastructure, and shared infrastructure needs exactly one owner or it drifts.

**Why Kashfia holds E01 and E02.** E01 is the foundation every other epic signs in through, and it is small enough to
finish early, which unblocks everyone. E02 is the object everything else operates on. The two are adjacent in the
dependency chain, so one person holding both removes a handoff at the point where a handoff would cost the most.

**Why Rakibul holds E03 and E05.** E03 is the evidence layer — E04 cannot decide who is at work without it — and it
must land before E04 can start. E05 then reads the leads and the assignment E02 and E04 produced. Rakibul holds both
so the evidence and the report that consumes it agree.

**Why Minhaz holds the front end.** The six surfaces in `use-cases.md` all need endpoints to exist first, so the UI
cannot start until the API lands. It is also the smallest, most self-contained piece — the right shape for a trainee.
Minhaz should spend the first stretch reading `use-cases.md`'s actor table, not writing code.

**Nobody edits a file another person owns.** Need a change there? Write it in `aidlc-docs/aidlc-state.md` and ask.

---

## 3. Before anyone writes code

None of this is optional, and none of it is a developer's call.

| # | Task | Owner | Why it blocks everyone |
|---|---|---|---|
| 0.1 | **Get the trainer's starter files** — `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`, `.gitignore`, `.gitattributes`, `Makefile.example`, `SUBMISSION.md`, `SUBMISSION-FORMAT.md` | Tareq, from the trainer | GR-085, GR-086. The AI-DLC rules themselves are absent. **Do not reconstruct them** — `AGENTS.md` forbids borrowing FleetManagement's copy, which self-declares "Reconstructed, not the original". |
| 0.2 | **Answer GR-001…004** — back end, front end, database, one app or several | Human | Everything technical. ADR-0008 and ADR-0009 stay `Proposed` until this lands. |
| 0.3 | **Answer GR-027** — storage and display zones; shift times wall-clock or UTC instants | Human | Every timestamp, the deadline arithmetic, the 21:30 Thu → 11:30 Sun example. |
| 0.4 | **Answer GR-048, GR-049, GR-037, GR-036, GR-053** | Human | The lock, the waiting-lead status code, "next eligible", the clock's start, the notice mechanism — all inside E04. |
| 0.5 | **Answer GR-072** — won leads or confirmed orders — **and write the reason in the SRS** | Human | §Plan before code item 6 requires the choice and the reason in the SRS. Unblocks SRS-030 and `GET /targets/me`. |
| 0.6 | Add `.gitattributes` with `*.md text eol=lf` | anyone | Four Mermaid documents exist and there is no line-ending rule. CRLF breaks Mermaid silently. |
| 0.7 | Draw the missing **request-flow `sequenceDiagram`** for the key rule | Tareq | §Plan before code item 5 requires it: browser → API → service → database → notification. `uml.md` has four state diagrams and one `flowchart TD`; **no sequence diagram exists anywhere.** |
| 0.8 | Write the `.xlsx` twins | whoever wrote each `.md` | §Plan before code item 2 requires both `.md` and Excel. |
| 0.9 | **Human approves the plan and design** | Human | "Code starts after the plan and design are approved." |

### Done — 2026-12-22

| Task | What landed | Where |
|---|---|---|
| 0.2 | **GR-001…004 answered.** .NET 10 minimal API + EF Core + SQL Server 2022, Angular 19, Playwright | ADR-0008, ADR-0009 → `Decided` |
| 0.4 (part) | **GR-048 answered.** The lock is a `SERIALIZABLE` transaction covering the whole decision and nothing else; a deadlock victim answers 409 | ADR-0010 |
| 0.5 | **GR-072 answered.** The target counts **won leads**, with the reason written in the SRS | `aidlc-docs/srs.md` §11 |
| 0.6 | `.gitattributes` with `*.md text eol=lf` — verified `eol: lf` on `aidlc-docs/uml.md` | repo root |
| 0.7 | The request-flow `sequenceDiagram`, for `POST /leads` and for the per-minute job | `aidlc-docs/inception/application-design/sequence.md` |
| — | The whole repository scaffold: `src/api`, `src/tests`, `src/web`, `e2e`, `Dockerfile`, `docker-compose.yml`, `Makefile`, the pre-commit hook, CI, SonarQube | repo root |
| — | The specsmd memory bank, derived from `aidlc-docs/` — 6 units, 24 stories, 6 bolts, the story index with an `Owner` column | `memory-bank/` |

### Still open — 0.3, 0.4 (the rest), 0.8, 0.9

**GR-049, GR-037, GR-036 and GR-053 still block E04**, and GR-027 blocks every timestamp. **The
plan and design still need the human's approval** — "Code starts after the plan and design are
approved." Nothing has been built, run or committed.

---

## 4. The order of work

**Everything below assumes §3 is done. Until then, read.**

| Phase | Who | Starts when |
|---|---|---|
| 1 | **Kashfia** — E01 · **Rakibul** — E03 | §3 complete. Neither depends on the other. |
| 2 | **Kashfia** — E02 | E01 lands (a lead needs a customer and a signed-in user) |
| 3 | **Tareq** — E04 | E02 **and** E03 land. This is the critical path. |
| 4 | **Rakibul** — E05 | E04 lands (the report reads what assignment produced) |
| 5 | **Minhaz** — front end + e2e | The endpoints behind each surface exist |

**Minhaz does not wait for all of it.** The roster view (surface 4) and the check-in surface (surface 5) need only
E03's read endpoints; the target view (surface 6) needs only `GET /targets/me`. Start there.

**Nobody idles.** While waiting on a dependency, read the ADR for your next unit, read your stories' acceptance
criteria, or read `use-cases.md`'s "cannot" column for the surface you will build.

---

## 5. Per-develop detail

### Tareq Haider — Senior

**Owns:** E04 (stories 015–021) and the shared `common/` layer.

**Read:** `AGENTS.md` → brief → `instructions.md` → ADR-0002, 0004, 0005, 0006 → `srs.md` → stories 015–021 →
`uml.md` §4 (the assignment decision flowchart).

**The hard parts:**

- **The lock** (story 019, ADR-0004). The brief's most-cited invariant: two leads at the same moment never break the
  fewest-open rule, and one open lead has one owner. `uml.md:113` draws the lock as a boundary, not a technology —
  **GR-048** asks for the concurrency-token shape and nobody has answered. Do not pick one.
- **Eligibility is three conditions together** (ADR-0005): rostered for the current shift **and** checked in **and**
  not on approved leave. A checked-out salesperson counts as away even mid-shift. There is no fallback to a
  checked-out person — the lead waits.
- **The seniority gate is a filter, not a preference**: 100 pieces or more goes *only* to a senior salesperson. What
  makes a salesperson senior is **GR-023** — the brief gives the count (2 of 5), not the definition. Whether the gate
  reads `leads.quantity` as a whole or a per-size total is **GR-047**.
- **The two ranking rules, in order**: fewest open leads, then longest wait since last lead. What counts as an "open"
  lead is **GR-035**; over what window they are counted is **GR-041**; what the tie-break reads for someone who never
  held a lead is **GR-039**.
- **The 2-working-hour clock** (ADR-0006, story 020) counts **shift hours on working days only**, judged in Dhaka
  time. 21:30 Thursday is due 11:30 Sunday. Whether the clock starts at creation or at assignment is **GR-036** — it
  changes every deadline test.
- **The per-minute job** (story 021) reuses the same assignment rule, including the lock, and tells the manager.
  Whether the reassignment repeats indefinitely is **GR-038**. Do not read `uml.md`'s owner diagram as a ruling —
  its own closing table lists this as `PENDING`.

**Watch for:** the clock and the eligibility check both read time. Put one clock behind one abstraction and make it
injectable, so the 21:30 Thursday case is provable at a fixed instant rather than at "now". Nothing in this project
may call the system time directly from a rule.

### Kashfia — Dev

**Owns:** E01 (001–004) and E02 (005–009).

**Read:** `AGENTS.md` → brief → `instructions.md` → ADR-0001, 0002, 0003 → `srs.md` → stories 001–009 → `erd.md`.

**The hard parts:**

- **Scope is enforced on the server, never from the request body** (ADR-0003, story 004). Each user sees only their
  own records; a manager only their team's; anyone else's answer **404** — not 403, because a 403 reveals that the
  record exists. But §Build item 8 also lists 403 as valid, so **GR-015** is open. Ask before hard-coding either.
- **What defines a manager's "team"** is **GR-014** — no team structure, no reporting line, nothing. Whether the
  `owner` role sees everything is **GR-013**. Which actions each of the four roles may take at all is **GR-012**.
- **Bangla round-trips unchanged** (story 009) from saving through searching to printing. Whether the interface itself
  is bilingual, and which language each persona works in, is **GR-069**.
- **A lost lead cannot be saved without a reason** (story 007). Which stage transitions are legal — may a lead move
  backwards? — is **GR-087**, and `uml.md` draws only forward moves, which is a drawing, not a rule.

**Watch for:** E01 is the first thing anyone signs in through. Get the seed users and the README's seeded-users list
agreeing with the sign-in screen — **GR-011** asks whether the login identifier is an email, a username or something
else, and a mismatch here means the demo cannot be signed into from a fresh clone.

### Rakibul — Dev

**Owns:** E03 (010–014) and E05 (022–024).

**Read:** `AGENTS.md` → brief → `instructions.md` → ADR-0001, 0002, 0003, 0007 → `srs.md` → stories 010–014, 022–024.

**The hard parts:**

- **The two roster refusals are rejections, not warnings** (stories 013, 014). A person on approved leave cannot be
  rostered; a person cannot be in two shifts at the same time. With what status code is **GR-045**; a duplicate
  submission's code is **GR-052**.
- **"Two shifts at the same time" is not obviously possible** — 10:00–16:00 and 16:00–22:00 do not overlap. What the
  rule actually refuses is **GR-044**. Ask.
- **Only approved leave makes a person absent.** Pending, refused and cancelled never do. This is the single rule
  E04's eligibility check depends on, so a bug here silently sends leads to people on leave. Whether approving leave
  reassigns that person's open leads is **GR-040**.
- **Leave is counted in working days** — Friday and Saturday are the weekend (ADR-0001).
- **The report uses a month boundary nobody has fixed** (stories 022, 023): which month a lead counts in is
  **GR-029**; the value format and default of `month=` is **GR-030**. "How fast each lead was first contacted" — unit,
  start point and target event — is **GR-071**.
- **Money is in taka, shown with its sign** (ADR-0007, story 024). The numeric type and the rounding rule are
  **GR-057** — ADR-0007 states the currency and the sign and explicitly does not state the type. Which sign is shown is
  **GR-058**.

**Watch for:** E05's target screen is blocked on **GR-072**, the brief's `You decide` item. A human answers that one,
with its reason, in the SRS. Do not build against either reading.

### Minhaz — Trainee

**Owns:** the front end — the six surfaces in `use-cases.md` — and the `e2e/` tests.

**Read, in this order:** `use-cases.md` → the actor table with its **"cannot"** column → `architecture.md` →
`erd.md` → the story whose surface you are building.

**The six surfaces.** Each names four states — empty, loading, error, permission-denied:

1. **Lead list** (req 4) — paged, sortable, filterable.
2. **Lead detail** (req 3) — stage, owner, history.
3. **Quotation and lead editor** (req 2) — quantity, sizes, colours, deadline.
4. **Roster view** (req 8) — the week, with both refusals surfaced as errors.
5. **Check-in and check-out** (req 7) — including the 409 when already checked in.
6. **Target view** (req 12) — own target against own won revenue, in taka with its sign.

**Permission-denied is not optional.** A salesperson must never see another salesperson's lead, and the screen must
show the same not-found state as a record that does not exist — the server answers 404, so the UI must not hint that
anything is there.

**Screen rules that bind every surface** (§Code and Git item 6, §Every HR and CRM item 4): real labels, one style,
readable on a phone, usable with the keyboard. No filler text, no random gradients, no emoji as icons. Bangla works
as well as English, saving through printing.

**Blocked on:** which front end (GR-002), which QA automation tool (GR-075), the label wording in both languages
(GR-070), the page size and default sort (GR-079).

---

## 6. Per-story procedure

Identical for everyone.

1. `git pull`. Four people push here.
2. Read your ADR's **`Read when:`** line, then the ADR.
3. Read your story's acceptance criteria in `aidlc-docs/stories/`.
4. Read `aidlc-docs/aidlc-state.md` for anything raised overnight.
5. **If a criterion carries `Blocked: GR-nnn`, stop on that criterion.** Do not resolve it. Record it and ask.
6. Build vertically: data → rule → endpoint → test, one capability end to end before the next.
7. Every acceptance criterion and edge case gets at least one test, **named after it** (§Test item 1).
8. Ask for authorisation before running build, test, lint or commit.
9. Commit small, conventional prefix, no AI co-author. Push a branch, open a PR. Never push straight to `main`.

**Every `Blocked:` marker is the correct outcome, not a defect.** A marker says "no human ruling behind this value".
No agent resolves one.

---

## 7. Test strategy

| Layer | Where | What |
|---|---|---|
| Unit | `src/tests/SutoliTees.Tests` | Each business rule, away from the database and the network (§Test item 2) |
| API | `src/tests/SutoliTees.Api.Tests` | Every endpoint once with good input, once with bad — check the status code **and** the body (§Test item 3) |
| UI | `e2e/` | The main flows in a real browser; its config starts the app it tests (§Test item 4) |
| Front end | `src/web` | Karma + Jasmine, headless Chromium |
| Manual | `aidlc-docs/construction/qa/` | Test plan, test cases, exploratory, role-based access, bug list, `qa-signoff.md`, `uat.md` (§Test items 9, 10) |

**The QA checkpoints become the regression suite** — QA-01…QA-141 in `aidlc-docs/qa-checkpoints.md`, traced to
acceptance criteria in both directions. One command runs every test, before each push. Every bug you fix gets a test
that would have caught it.

**Write the fewest tests that prove the business rules.** A test exists to prove a rule the brief, `instructions.md`
or an acceptance criterion states — not the framework, not a getter, not a DTO mapping. **A test that would still pass
if the business rule were deleted is a test to delete.** One test per acceptance criterion, plus one per edge case the
criteria depend on, each named after what it proves. The full rule is in `memory-bank/standards/coding-standards.md`
§Testing and in `AGENTS.md`.

**The lock's tests need SQL Server.** Story 019 and the per-minute job run against `SqlServerApiFactory`, skipped
unless `ConnectionStrings__Sutoli` is set; SQLite serves the fast CRUD majority. On SQLite a concurrency test passes
with no lock at all, and the test must fail when the isolation level is dropped.

**Coverage targets:** API 80%, web 65%. Whether those are binding or illustrative is **GR-076** — they appear in a
*For example* line. Report per part either way.

---

## 8. The MVP cut line

If the deadline lands before everything is done, cut in this order — and say out loud what you dropped.

| Keep | Cut first |
|---|---|
| E01 access, E02 leads, E03 roster/leave/attendance, **E04 assignment** | E05 reports and targets — but **story 024 is the target screen** the brief's req 12 asks for, so it is not free to drop |
| The per-minute job (story 021) — without it requirement 11 never fires and the demo's second half does not replay | surface 3's polish, not the surface |

**The brief's demo is the acceptance test, and it needs E04 in full:**

> Replay last month's story: a senior salesperson is on leave, the other checks in, and the 300-piece lead goes to the
> one at work. Then a lead left uncontacted moves on after 2 working hours.

That single scenario exercises stories 010, 012, 013, 015, 016, 018 and 021 together. **If E04 is cut, the demo does
not replay and the project fails its own acceptance.** E04 is not negotiable; E05 is.

---

## 9. Escalation

| Situation | Do this |
|---|---|
| A value is not in the brief or `instructions.md` | **Stop. Ask.** Record it in `aidlc-docs/aidlc-state.md`. |
| Two sources look like they conflict | **Escalate.** Do not pick the easier reading. |
| You hit one of the 88 open questions | **Stop. Ask.** Quote the `GR-nnn` id, not a source id. |
| You need a change in another dev's folder | Write it in `aidlc-docs/aidlc-state.md` and ask. **Do not edit their file.** |
| You want to change a decided value | Write it in `aidlc-docs/aidlc-state.md`. That is the only way a decision changes. |
| You want to run build / test / install / lint / commit | **Ask first.** Every time. |
| The trainer's starter files are missing | Ask the trainer. Do not reconstruct them. |
