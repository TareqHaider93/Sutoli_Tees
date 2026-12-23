<!-- bmad:context -->
<!-- Verified 2026-12-22 against 1d2e1e3. Managed by bmad-project-context; edits inside this block are replaced on refresh. Keep anything you want preserved outside the markers. -->

## Sutoli_Tees

HR and CRM module for Sutoli Tees, a T-shirt manufacturer: sales leads, employees, shifts, leave, attendance, targets. Plain and printed T-shirts, orders of 100–500 pieces in mixed sizes and colours, 5 sales staff (2 senior) and 6 print operators on two shifts (10:00–16:00, 16:00–22:00). The brief is `project-2-sutoli-tees.md` (12 requirements, tech specs, the demo scenario) and `instructions.md` governs planning, build, test, deploy and hand-in. BMad writes the business documents into `aidlc-docs/`; AI-DLC consumes them. The plan and design are approved and the repository scaffold exists — `src/api`, `src/tests`, `src/web`, `e2e` — but **nothing has been built, installed, run or committed yet**.

## Policy

- Never write code before the plan and design are approved. The order is requirements → BRD → PRD → SRS → personas → epics → user stories with acceptance criteria → QA checkpoints.
- Never leave a `<...>` template line in `aidlc-docs/` or `README.md`; a blank answer counts as missing.
- Every business document (requirements through stories) carries a `BMAD agent:` line with the agent's name.
- Keep the `.md` files and their Excel twins in `aidlc-docs/` at the paths the checker reads. Do not rename them or move them.
- Every business need traces to a test: business need → feature → requirement → story → acceptance criterion → test. The SRS shows the chain.
- Never invent a threshold, status code, role, enum or time value the brief does not supply. Where the paper says "You decide", make the choice and write it with its reason in the SRS.
- Never commit `.env`, a password, a key or a token. Old commits are scanned too.
- Never commit another team's repo or documents, and never copy from a sibling project on this machine.
- Never write documents beyond the ones the paper lists. `AGENTS.md` is the one exception.
- Never use an AI tool as a commit co-author. Read every line before committing; be able to explain it.
- Never switch off a linter rule to hide a warning. Fix the code.
- **Write the fewest tests that prove the business rules.** A test exists to prove a rule the brief, `instructions.md` or an acceptance criterion states. Test the business rule, not the framework, the mapper, the getter, the constructor or the language. No test may exist only to raise a coverage number, and no test may assert behaviour that is not a business rule — a test that would still pass if the business rule were deleted is a test to delete. Do not test what the compiler, EF Core or Angular already guarantees.
- **Write only the comments that are necessary.** A comment exists to say *why* — a constraint, a source, a non-obvious reason. A comment that restates the code is deleted, not improved. No commented-out code, no `// TODO` without a `GR-nnn`, no section banners, no narration of a change. Code that needs a comment saying what it does is rewritten until it does not.
- Never commit `.claude/` or `.specsmd/` — AI tool folders, their skills and their settings are forbidden.
- Keep the repo public until the results are out. Only the last commit before the deadline is counted.
- Commit in small steps, message starting with `feat`, `fix`, `refactor`, `docs`, `test` or `chore`.
- Never hand-edit `.aidlc/aidlc-rules/` — the AI-DLC rules are read, not modified.
- **Never drift from the brief.** `scripts/guard-scope.mjs` refuses a commit whose staged lines add an eleventh table, an eleventh endpoint, a fifth role, a sixth lead stage, wall-clock now, connected sign-in, a disabled linter rule, or a gap row closed without a ruling. It runs as step 0 of the pre-commit hook and as the `scope` job of CI, and it has **no skip flag** — §Code and Git item 4 applies to the guard itself. The rules, their sources and the open questions they protect are in `docs/guard-rails.md`. If the guard is wrong, change the source in a commit of its own; never add an exception.

## Where things are

- The brief, read-only: `project-2-sutoli-tees.md`. Requirements 1–4 CRM, 5–8 HR, 9–12 combined, plus the tech-spec table of roles, main tables, key endpoints and the per-minute background job.
- The module rules, read-only: `instructions.md`. Sections are Before you start, Plan before code, Build, Every HR and CRM project, Test, Deploy, Code and Git, Present, Hand in.
- Business documents: `aidlc-docs/` — requirements, BRD, PRD, SRS, personas, epics, stories with acceptance criteria, QA checkpoints, plus `aidlc-docs/inception/application-design/` for the architecture diagram, the ERD and the request-flow sequence diagram.
- AI-DLC working state: `aidlc-docs/aidlc-state.md` and `aidlc-docs/audit.md` — update from the first prompt, answer every `[Answer]:` line.
- BMad config and scripts: `_bmad/` — `core.output_folder` in `_bmad/config.toml` points at the output folder; BMad agent skills live under `C:\Users\BS777\.agents\skills\`, not in this repo.
- AI-DLC rules, to be added from the trainer's starter: `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`. Do not copy `FleetManagement`'s copy — it self-declares "Reconstructed, not the original".
- Tests: `src/tests/SutoliTees.Tests` (unit), `src/tests/SutoliTees.Api.Tests` (API) and `e2e/` (browser) — each with its own config, fixtures and test data committed.
- API docs: `docs/api/openapi.yaml`, at most four folders deep, matching every endpoint the code has. Postman collection and its local/staging/production environment files in `docs/api/postman/`.
- QA by hand: `aidlc-docs/construction/qa/` — `test-plan.md`, test cases, exploratory and role-based access testing, bug list, `qa-signoff.md`, and `uat.md`.
- Deployment plan: `aidlc-docs/operations/deployment-plan.md`.
- Slides: `presentation/` as a PDF.
- Submission: `SUBMISSION.md` at the repo root, beside `README.md`.

## Running and verifying

- Stack: **.NET 10 minimal API + EF Core + SQL Server 2022 in Docker**, front end **Angular**, QA automation **Playwright** — ruled 2026-12-22, `docs/adr/0008-stack-and-database.md`. Layout: several apps each in its own folder — `src/api`, `src/web`, `e2e` — `docs/adr/0009-repo-layout.md`. Record both in `SUBMISSION.md` under `parts`, not `stack`.
- Start the whole app with `docker compose up` — back end, front end, database and worker. The one-shot suites (`test`, `web-test`, `e2e`) and SonarQube sit behind compose profiles, so that one command starts the product only.
- Never commit a lock file without it, and never use a package with a known high or critical security hole.
- Every `_bmad/scripts/*.py` needs `uv run "{project-root}/_bmad/scripts/<name>.py" --project-root "{project-root}"` — each carries a PEP-723 header, so plain `python` misses the dependencies.
- The checker runs the tests on a fresh clone: `make install` and `make test` if a root `Makefile` has a `test` target, otherwise the stack's own command in each part's folder.
- The QA checkpoints become the regression suite; that one command runs every test before each push. Every bug fixed gets a test that would have caught it.
- The test command writes a coverage report per part. Target API 80%, web 65%. **These are still targets, not measurements — nothing has been built or run yet.**
- Lint runs before every commit: `make hooks` (also run by `make install`) points `core.hooksPath` at `.githooks/pre-commit`, which refuses a commit with a secret, an unformatted file, a build warning or a front-end lint error. There is no `--no-verify` escape hatch — §Code and Git item 4 forbids switching a rule off to hide a warning.
- CI: `.github/workflows/ci.yml` runs the same lint and test gate on every push, plus SonarQube analysis on `main`. `make sonar` runs the analysis locally against the compose SonarQube container.

## Conventions that differ from defaults

- Weekend is Friday and Saturday. Count working days only — Friday and Saturday are not working days.
- Judge dates and deadlines in Dhaka time (UTC+6). Store times in UTC, display in the company's zone.
- The 2-working-hour lead deadline counts only shift hours on working days. A lead arriving 21:30 Thursday is due 11:30 Sunday.
- Only approved leave makes a person absent. Pending, refused or cancelled leave never does.
- A salesperson who has checked out counts as away, even before their shift ends.
- Each user sees only their own records, a manager only their team's. Another person's record returns 404, never 403 — the response must not reveal it exists.
- A lead of 100 pieces or more goes only to a senior salesperson. Among eligible staff, fewest open leads wins; on a tie, the one waiting longest since their last lead.
- Names, letters and searches work in Bangla as well as English, from saving to printing.
- Money is in taka (BDT), shown with its sign. The numeric type for money is **open** — see `docs/adr/0007`, which records the currency and leaves the type undecided.
- The monthly target lives on the employee record and counts **won leads** — the money amount of leads in the `won` stage, in taka (BDT). Ruled by a human on 2026-12-22; the choice and its reason are in `aidlc-docs/srs.md` §11, as §Plan before code item 6 requires. **Which month a lead is counted in (GR-029, GR-030) and what a lead's money amount is (OQ-18) are still open.**
- Every open lead or order has exactly one owner and a next follow-up date. A lost lead carries a reason.
- Validate every input on the server and answer with a clear error: 422 naming the bad fields, or 401, 403, 404, 409. Never a crash or a stack trace.
- Lists that can grow are paged and sortable or filterable. Example: `GET /leads?page=2&stage=quotation&owner=me`.
- Keep logs free of passwords, tokens and personal data. Key changes — who moved an order, who overrode a warning — are kept in a history.
- Keep the code plain: short functions, one shared piece instead of copies, no dead code or debug lines, comments only for why. Each function's complexity 15 or less; under 5% duplication.
- Every acceptance criterion and edge case gets at least one test **named after it**, and every test proves a business rule. A test that would still pass with the rule deleted is deleted.
- Screens use real labels, one style, readable on a phone, usable by keyboard. No filler text, random gradients or emoji as icons.

## Known pitfalls

- Lead assignment happens inside a lock. Two leads arriving at the same moment must never both pick the fewest-open salesperson, and one open lead has one owner. The lock is a `SERIALIZABLE` transaction — see `docs/adr/0010`. **Its tests must run against SQL Server: SQLite serialises writes, so a concurrency test on SQLite passes even with no lock at all.**
- **Sign-in is set up but not connected.** The Identity and JWT packages, `Auth/`, `JwtOptions` and the `.env.example` keys are committed; `UseAuthentication`, `UseAuthorization`, `[Authorize]` and the sign-in endpoint are not. **Every route is open and every endpoint answers without a token.** Do not build against a caller identity from a token claim — see `docs/adr/0011`. §Build item 7 is unsatisfied until the connecting commit lands.
- The roster refuses a person on approved leave, and refuses one person in two shifts at the same time. Both are rejections, not warnings.
- When nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice; it is given out at the next check-in. Do not assign it to a checked-out salesperson as a fallback.
- The 2-hour deadline background job runs every minute. It must move the lead to the next eligible salesperson and notify the manager — the job, not a request handler, is what clears a stale lead.
- `_bmad/` and `.specsmd/` are **excluded**, by a human ruling on 2026-12-22. `instructions.md` §Plan before code item 4 says commit `_bmad/`, and the §Hand in checklist ticks *"_bmad/ is committed"*; §Code and Git item 5 forbids committing AI tool folders and names `.specsmd/`. The two rules cannot both be satisfied. **The ruling therefore leaves the checklist item unticked** — an accepted risk, recorded in `aidlc-docs/audit.md` and GR-082. `memory-bank/` *is* committed: it holds project artifacts, not a tool folder.
- BMad's `core.output_folder` in `_bmad/config.toml` points at `_bmad-output/`, but the checker reads `aidlc-docs/`. Point it at `aidlc-docs/` before writing the business documents.

<!-- /bmad:context -->

## Guard rails — survives a `bmad:context` refresh

The block above is regenerated by `bmad-project-context`, so anything that must not be lost is written here.

**`scripts/guard-scope.mjs` is the scope guard.** It refuses a commit whose staged lines drift from
`project-2-sutoli-tees.md`, `instructions.md` or a human ruling — an eleventh table, an eleventh endpoint, a fifth role,
a sixth lead stage, wall-clock now, connected sign-in, a disabled linter rule, or a gap row closed without a ruling and a
date. It runs as step 0 of `.githooks/pre-commit`, as `make guard`, and as the `scope` job of CI that gates `api` and
`web`. It has **no skip flag**.

The rules, their sources, the open questions they protect and the procedure for when the guard is wrong are in
`docs/guard-rails.md`. `--selftest` proves each rule still fires; it runs first in CI, because a rule that has quietly
stopped working is worse than no rule.

**No agent closes a gap row.** 48 of 88 are open; the guard keeps them open. Forty are `answered` — seven by human
rulings on 2026-12-22 and thirty-three by Rakibul on 2026-12-23 — each carrying its ruling date and the document that
holds it.

## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

When the user types `/graphify`, use the installed graphify skill or instructions before doing anything else.

Rules:
- When graphify-out/graph.json exists, use the graph before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. For a precise structural lookup, run a terse `file:line` command — `graphify def NAME`, `graphify callers NAME` / `graphify callees NAME` (add `--depth 3` for callers of callers), `graphify chain FROM TO`, `graphify importers FILE`, `graphify tests NAME`, or `graphify outline FILE`; `callers` already cross-checks with rg, so do not grep again to confirm. Use `graphify query "<question>"` for a broad question about how a feature spans files. Read raw files only for the lines these commands point to. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. When the answer is under a Markdown heading, `graphify section "<heading>"` prints that section's text, so the .md need not be opened. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- Dirty graphify-out/ files are expected after hooks or incremental updates; dirty graph files are not a reason to skip graphify. Only skip graphify if the task is about stale or incorrect graph output, or the user explicitly says not to use it.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- `graphify-out/` is in `.gitignore`, so the graph is never committed and every clone starts without one. Build it once per machine with `graphify update .`; never commit it or remove that ignore rule.
