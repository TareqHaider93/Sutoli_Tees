# Guard rails — how the project stops an agent or a developer diverging

The brief is `project-2-sutoli-tees.md`, 63 lines, read-only. `instructions.md` is 247 lines, read-only. Everything
else in this repository is derived from those two and from the human rulings of 2026-12-22.

Divergence is not a style problem here. This project has **90 registered questions and 141 acceptance criteria**, and the
single most likely failure is an agent — or a tired developer at 2 a.m. — picking a value no source supplies: a status
code, a money type, a month boundary, a fifth role. A plausible guess reads exactly like a correct answer, and by the
time it is found it is load-bearing in three files.

So the rules are **enforced, not documented**. `scripts/guard-scope.mjs` refuses a commit whose staged lines contradict
a source. It has no skip flag: `instructions.md` §Code and Git item 4 — *"Never switch off a linter rule to hide a
warning. Fix the code."* — applies to the guard itself.

---

## 1. What runs, and when

| Where | Command | What it covers |
|---|---|---|
| Every commit | `node scripts/guard-scope.mjs`, step 0 of `.githooks/pre-commit` | the staged lines only, so an unrelated broken file does not block an unrelated commit |
| Before a push | `make guard` | the self-test, then every tracked file |
| Every push and PR | the `scope` job of `.github/workflows/ci.yml` | the same two commands, on a clean runner |

The hook is per machine and `make hooks` is never committed as git config, so **CI is the only place guaranteed to
catch a commit made without it.** That is why the `scope` job gates `api` and `web`: nothing builds until the tree is
shown to be on-brief.

Run it yourself in three seconds:

```
node scripts/guard-scope.mjs            # what is staged
node scripts/guard-scope.mjs --all      # every tracked file
node scripts/guard-scope.mjs --selftest # prove the rules still bite
```

---

## 2. The eight rules

Each row names the source that states the rule. **None of these is my reading.** Where a rule protects an *open*
question, it says so — the guard's job is to keep a question open, not to answer it.

| # | Rule | Source | What it refuses |
|---|---|---|---|
| 1 | **Eleven tables, no twelfth** | `project-2-sutoli-tees.md:45` — `customers, leads, lead_owner_history, employees, shifts, roster_entries, leave_requests, attendance, targets, notifications`; **ADR 0015 adds `customer_notes`** | a `DbSet<T>` or `ToTable("…")` for anything else, including `orders`. The 2026-12-22 ruling counts **won leads** for the monthly target because the brief names no order concept and puts point of sale out of scope |
| 2 | **Ten endpoints, no version prefix** | `project-2-sutoli-tees.md:46`; `memory-bank/project/conventions.md:87`; ADR 0008 | a route the brief does not name, a method the brief does not give that route, and `/v1/…`. `GET /leads` and `GET /leave-requests` are allowed as the paged reads `AGENTS.md:69` already names |
| 3 | **Four roles, spelled as the brief spells them** | `project-2-sutoli-tees.md:44` — `owner, sales manager, salesperson, operator` | `"administrator"`, `"admin"`, `"supervisor"`, `"staff"`, `"viewer"`, `"editor"`, `"sales"`, and `"manager"` — the brief says **sales manager**. It guards the vocabulary only: what each role may *do* is **GR-012** and is not ruled |
| 4 | **Five lead stages** | `aidlc-docs/srs.md:60` — `new, contacted, quotation, won, lost` | a sixth stage or a synonym. The legal transitions are **ADR 0021**: forward only, `won` and `lost` terminal (GR-087) |
| 5 | **Dhaka time, UTC stored** | `AGENTS.md`; ADR 0002 | `DateTime.Now`, `DateTimeOffset.Now`, and any zone but `Asia/Dhaka` in the API. The clock is the injected `IClock` in `Common/Clock.cs`, so a test can move time |
| 6 | **Sign-in is connected — every business route is checked** | ADR 0014, which supersedes ADR 0011; `instructions.md` §Build item 7 | a business route mapped with no `.RequireAuthorization()`. Only `/health` is open. While `Program.cs` does not yet call `UseAuthentication()` the rule notes a missing check instead of refusing it — the connecting commit waits on **GR-089** and **GR-090** |
| 7 | **Never switch a rule off** | `instructions.md` §Code and Git item 4 | `#pragma warning disable`, `<NoWarn>`, `[SuppressMessage]`, `eslint-disable`, `@ts-ignore`, `@ts-nocheck`, `@ts-expect-error`, `sonar.issue.ignore`, `sonar.exclusions`, a `.editorconfig` severity downgrade — each **only in the file type its tool reads**, so this document's own table of names is not a violation |
| 8 | **A gap row closes only with a ruling and a date** | `AGENTS.md` — *"Never invent a threshold, status code, role, enum or time value the brief does not supply"* | a new `GR-nnn` row that no section of the register defines, and an `answered` row with no `YYYY-MM-DD` |

Two further checks **warn without blocking**, because a note that fires on correct work gets switched off:

- A line in `src/` or `e2e/` that names a `GR-nnn` in **code** without marking it `PENDING` or `Blocked:` — that line
  may be answering a question no human has answered. A *comment* naming an open question is the correct way to wait
  for one, and is never flagged.
- A file that maps a business route without touching `docs/api/openapi.yaml` — regenerate it with `make openapi` and
  commit it with the route (`instructions.md:58-60`).

---

## 3. What the guard deliberately does not do

A guard rail that tries to be clever becomes a second reviewer that nobody can argue with, and then it is wrong and
gets disabled. So:

- **It never decides anything.** Every message quotes the file and line that states the rule. If a message is wrong,
  the fix is to change the source in a commit of its own — not to add an exception.
- **It never infers intent.** `GET /leads` is permitted because `AGENTS.md:69` already names it as an example; that is
  a citation, not an inference. It does not reason about what a new route "probably" is for.
- **It does not read the whole file in staged mode.** Only added lines, so a pre-existing line is never re-flagged and
  a commit touching one line of a large file stays fast.
- **It does not check the framework's own status fields.** `status`, `assigned_bolt` and `implemented` belong to the
  specsmd scripts, which enforce them. See `docs/work-distribution.md` §6a.
- **It does not judge whether a test is worth writing.** The two rules from 2026-12-22 — fewest tests that prove
  business rules, only necessary comments — are in `AGENTS.md` and `memory-bank/standards/coding-standards.md`. No
  script can decide them; they are review rules, and they are why `make lint` and SonarQube exist.

---

## 4. Why there is a self-test

A rule that has quietly stopped firing is worse than no rule: it teaches the team that drift is safe, and the drift
arrives anyway. `--selftest` feeds 21 cases to the rules — 13 drift-beside-the-legal-line pairs, 2 that prove
rule 7's file gate in both directions, and 3 that prove rule 6 after ADR 0014 — and fails if a rule either
misses the drift or refuses the legal one.

It has already earned its place. The first run reported **five real defects** in the guard itself:

| Defect | Consequence had it shipped |
|---|---|
| `DbSet<Lead>` refused as "not one of the ten tables" | the first entity anyone writes would have been blocked |
| the roles rule never fired | a fifth role would have passed |
| the stages rule never fired | a sixth stage would have passed |
| `@ts-ignore` skipped as a comment | a comment that silences a linter is precisely what rule 7 exists to refuse |
| `public const string Negotiating = "negotiating"` escaped | the way `Roles.cs` already spells things would have bypassed rule 4 |

**A sixth defect was found by the full-tree run, not by the self-test.** Rule 7 had no file gate, so it fired on
`docs/guard-rails.md:52` — this document's own rule table, which names every suppression it describes. The guard was
refusing the document that documents it, and `--all` was red on a clean tree. Each pattern is now gated to the file
types where its tool can actually read it: `#pragma` and `[SuppressMessage]` to `.cs`, `<NoWarn>` to project files,
`eslint-disable` and the `@ts-*` comments to script and markup files, the SonarQube keys to properties/YAML/JSON, and
the severity downgrade to `.editorconfig`. The two gate cases in the self-test exist so a future rule cannot silently
lose or over-reach its gate.

The full-tree run is clean: **284 source files checked, no drift.** That is a statement about the tree, not about the
rules — which is exactly why the self-test runs first in CI.

---

## 5. If the guard is wrong

The rule, in order:

1. Read the `Why:` line. It names the file and line that state the rule.
2. If the **source** is wrong or has been superseded by a human ruling, change the source first, in a commit of its
   own, with the ruling. Then change the guard to match.
3. If the **guard** is wrong, change `scripts/guard-scope.mjs` **and add a self-test case** that would have caught it.
   A guard fix with no test is a guard fix that regresses.

Never add a skip flag, a path exclusion or an `if (file === …)` to make a message go away. That is item 4 of §Code and
Git, applied to the guard.

**A file-type gate is not a path exclusion.** Rule 7 gates each pattern to the extensions its tool can read, because a
suppression in a `.md` file silences nothing. That is a statement about what the rule means, and the self-test proves it
in both directions. A path exclusion is different: it says "not here", and it can grow without limit.

---

## 6. What is still open, and who may close it

The guard keeps these open. **No agent closes one.** The rulings of 2026-12-23 closed 70 of the 90 rows; these ten
remain:

| ID | Question | Blocks |
|---|---|---|
| **GR-089** | What path does the sign-in route live at? | the connecting commit, the front-end sign-in call |
| **GR-090** | How does the browser hold and send the credential? | the connecting commit; the Angular interceptor |
| **GR-059** | Do "confirmed orders" exist as a concept at all? | the brief's single `You decide` item; the report's word |
| **GR-080** | The submission deadline and the results date | the schedule |
| **GR-081** | The team's name and the public repo's owner/name | `SUBMISSION.md` |
| **GR-083** | Who repoints BMad's `core.output_folder`, and when? | where BMad writes |
| **GR-084** | Where does the checker read the BRD and its siblings? | the hand-in layout |
| **GR-085** | The AI-DLC rules are absent | the framework's own rule set |
| **GR-086** | The starter's own files are absent | `.gitignore`, the starter layout |
| **GR-088** | The OKR target bands | PRD §8; the UAT exit criteria |

GR-010, GR-054 and GR-079 are answered in part; the remainder of each stays open.

**10 of 90 rows are open.** The 2026-12-22 rulings closed GR-001…GR-004, GR-048, GR-072 and GR-082; the 2026-12-23
rulings are held in `docs/adr/0012` … `0022` and in bolt 002's checkpoint.

---

## 7. The one rule the guard cannot enforce

`AGENTS.md`: *"Never invent a threshold, status code, role, enum or time value the brief does not supply."*

A script can catch a fifth role and an eleventh table. It cannot catch a developer who writes `if (lead.Quantity >= 100)`
without having read that the brief says 100, or who picks `409` for a case the brief left open. **That is what the
human gate at every specsmd stage is for**, and it is why `docs/work-distribution.md` §6a says never to auto-advance a
stage.

The guard narrows the surface. Reading is still the job.
