<!-- bmad:context -->
<!-- Verified 2026-12-22 against 1d2e1e3. Managed by bmad-project-context; edits inside this block are replaced on refresh. Keep anything you want preserved outside the markers. -->

## Sutoli_Tees

HR and CRM module for Sutoli Tees, a T-shirt manufacturer: sales leads, employees, shifts, leave, attendance, targets. Plain and printed T-shirts, orders of 100–500 pieces in mixed sizes and colours, 5 sales staff (2 senior) and 6 print operators on two shifts (10:00–16:00, 16:00–22:00). The brief is `project-2-sutoli-tees.md` (12 requirements, tech specs, the demo scenario) and `instructions.md` governs planning, build, test, deploy and hand-in. BMad writes the business documents into `aidlc-docs/`; AI-DLC consumes them. No application code exists yet — planning only.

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
- Never commit `.claude/` or `.specsmd/` — AI tool folders, their skills and their settings are forbidden.
- Keep the repo public until the results are out. Only the last commit before the deadline is counted.
- Commit in small steps, message starting with `feat`, `fix`, `refactor`, `docs`, `test` or `chore`.
- Never hand-edit `.aidlc/aidlc-rules/` — the AI-DLC rules are read, not modified.

## Where things are

- The brief, read-only: `project-2-sutoli-tees.md`. Requirements 1–4 CRM, 5–8 HR, 9–12 combined, plus the tech-spec table of roles, main tables, key endpoints and the per-minute background job.
- The module rules, read-only: `instructions.md`. Sections are Before you start, Plan before code, Build, Every HR and CRM project, Test, Deploy, Code and Git, Present, Hand in.
- Business documents: `aidlc-docs/` — requirements, BRD, PRD, SRS, personas, epics, stories with acceptance criteria, QA checkpoints, plus `aidlc-docs/inception/application-design/` for the architecture diagram, the ERD and the request-flow sequence diagram.
- AI-DLC working state: `aidlc-docs/aidlc-state.md` and `aidlc-docs/audit.md` — update from the first prompt, answer every `[Answer]:` line.
- BMad config and scripts: `_bmad/` — `core.output_folder` in `_bmad/config.toml` points at the output folder; BMad agent skills live under `C:\Users\BS777\.agents\skills\`, not in this repo.
- AI-DLC rules, to be added from the trainer's starter: `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`. Do not copy `FleetManagement`'s copy — it self-declares "Reconstructed, not the original".
- Tests: `tests/unit`, `tests/api` and `e2e/` — each with its own config, fixtures and test data committed.
- API docs: `docs/api/openapi.yaml`, at most four folders deep, matching every endpoint the code has. Postman collection and its local/staging/production environment files in `docs/api/postman/`.
- QA by hand: `aidlc-docs/construction/qa/` — `test-plan.md`, test cases, exploratory and role-based access testing, bug list, `qa-signoff.md`, and `uat.md`.
- Deployment plan: `aidlc-docs/operations/deployment-plan.md`.
- Slides: `presentation/` as a PDF.
- Submission: `SUBMISSION.md` at the repo root, beside `README.md`.

## Running and verifying

- Stack not yet chosen. Permitted names are in the `instructions.md` §Hand in table; when it is chosen, record it in `SUBMISSION.md` and update this section in the same change.
- Start the whole app with `docker compose up` — back end, front end, database and worker. Tooling runs natively on the host, not in containers.
- Never commit a lock file without it, and never use a package with a known high or critical security hole.
- Every `_bmad/scripts/*.py` needs `uv run "{project-root}/_bmad/scripts/<name>.py" --project-root "{project-root}"` — each carries a PEP-723 header, so plain `python` misses the dependencies.
- The checker runs the tests on a fresh clone: `make install` and `make test` if a root `Makefile` has a `test` target, otherwise the stack's own command in each part's folder.
- The QA checkpoints become the regression suite; that one command runs every test before each push. Every bug fixed gets a test that would have caught it.
- The test command writes a coverage report per part. Target API 80%, web 65%.
- No CI yet — the paper's deployment plan asks for a GitHub Actions workflow running linter and tests on every push; build it with the plan, and update this section then.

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
- The monthly target lives on the employee record. **What it counts is open** — the brief's "You decide" asks whether the target counts won leads or confirmed orders, and `aidlc-docs/brd.md` records it as not decided. Do not build against either reading until a human answers.
- Every open lead or order has exactly one owner and a next follow-up date. A lost lead carries a reason.
- Validate every input on the server and answer with a clear error: 422 naming the bad fields, or 401, 403, 404, 409. Never a crash or a stack trace.
- Lists that can grow are paged and sortable or filterable. Example: `GET /leads?page=2&stage=quotation&owner=me`.
- Keep logs free of passwords, tokens and personal data. Key changes — who moved an order, who overrode a warning — are kept in a history.
- Keep the code plain: short functions, one shared piece instead of copies, no dead code or debug lines, comments only for why. Each function's complexity 15 or less; under 5% duplication.
- Screens use real labels, one style, readable on a phone, usable by keyboard. No filler text, random gradients or emoji as icons.

## Known pitfalls

- Lead assignment happens inside a lock. Two leads arriving at the same moment must never both pick the fewest-open salesperson, and one open lead has one owner.
- The roster refuses a person on approved leave, and refuses one person in two shifts at the same time. Both are rejections, not warnings.
- When nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice; it is given out at the next check-in. Do not assign it to a checked-out salesperson as a fallback.
- The 2-hour deadline background job runs every minute. It must move the lead to the next eligible salesperson and notify the manager — the job, not a request handler, is what clears a stale lead.
- `_bmad/` is a tracked-folder decision, not a guess: `instructions.md` §Plan item 4 says commit it and the SUBMISSION checklist requires `_bmad/` committed, while §Code and Git forbids committing AI tool folders. The team decided to exclude `_bmad/`; if the checker rejects that, commit it and say so in the SRS.
- BMad's `core.output_folder` in `_bmad/config.toml` points at `_bmad-output/`, but the checker reads `aidlc-docs/`. Point it at `aidlc-docs/` before writing the business documents.

<!-- /bmad:context -->
