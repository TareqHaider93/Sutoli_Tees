---
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
completed: null
status: in-progress
---

# Inception Log: sutoli-tees-crm-hr

## Overview

**Intent**: The HR and CRM module for Sutoli Tees — eligible-only lead assignment inside a lock,
the waiting lead and the 2-working-hour clock, the evidence layer that says who is at work, and
the reports and targets that show what happened.

**Type**: green-field

**Created**: 2026-12-22

The intent is elaborated from the BMAD documents in `aidlc-docs/`, which are the source of truth.
Nothing here contradicts them; where this file is terser, `aidlc-docs/` has the detail. The
elaboration follows the human rulings of 2026-12-22, which closed seven of the 88 gap-register
rows.

## Artifacts Created

| Artifact | Status | File |
|----------|--------|------|
| Requirements | written | `memory-bank/intents/001-sutoli-tees-crm-hr/requirements.md` |
| System context | written | `memory-bank/intents/001-sutoli-tees-crm-hr/system-context.md` |
| Unit decomposition | written | `memory-bank/intents/001-sutoli-tees-crm-hr/units.md` |
| Unit briefs | written | `units/001…006/unit-brief.md` |
| Stories | written | `units/00N/stories/NNN-*.md` — 24, matching `aidlc-docs/stories/` exactly |
| Construction logs | written | `units/001…006/construction-log.md` |
| Bolts | planned | `memory-bank/bolts/001…006/bolt.md` |
| Story index | written | `memory-bank/story-index.md` |
| Standards | written | `memory-bank/standards/*.md` |
| Project | written | `memory-bank/project/*.md` |
| Operations | written | `memory-bank/operations/deployment-config.md` |

## Decisions taken during inception

| # | Decision | Source | Recorded in |
|---|---|---|---|
| 1 | .NET 10 minimal API + EF Core 10 + SQL Server 2022 in Docker | human ruling 2026-12-22 | ADR 0008 |
| 2 | Angular 22.3.4 front end, served by nginx from the same origin | human ruling 2026-12-22 | ADR 0008 |
| 3 | JWT bearer with ASP.NET Core Identity — **set up, not connected** | human ruling 2026-12-22 | ADR 0011 |
| 4 | Pre-commit hook + local SonarQube as the lint gate | human ruling 2026-12-22 | `Makefile`, `.githooks/pre-commit` |
| 5 | The assignment lock is a `SERIALIZABLE` transaction | human ruling 2026-12-22 | ADR 0010, closes GR-048 |
| 6 | The monthly target counts **won leads**, with its reason | human ruling 2026-12-22 | `aidlc-docs/srs.md` §11, closes GR-072 |
| 7 | Neither `_bmad/` nor `.specsmd/` is committed; `memory-bank/` is | human ruling 2026-12-22 | GR-082, `aidlc-docs/audit.md` |
| 8 | Screen routes live under `/app` so they never collide with an API path | derived from ADR 0008's single-origin ruling | `src/web/src/app/app.routes.ts` |
| 9 | Two API test fixtures — SQLite for CRUD, SQL Server for the lock | derived from ADR 0010 | `src/tests/SutoliTees.Api.Tests/` |
| 10 | Compose profiles keep the one-shot suites out of `docker compose up` | derived from §Build item 5 | `docker-compose.yml` |

**Decisions 8, 9 and 10 are derived, not ruled.** Each follows from a ruling already made rather
than choosing a value the sources leave open, and each is recorded so a reviewer can see the step.

## The one ruling that conflicts with the paper

**Ruling 7 fails a hand-in checklist item.** `instructions.md` §Plan before code item 4 requires
`_bmad/` committed, and the §Hand in checklist ticks *"\_bmad/ is committed"*. §Code and Git item
5 forbids committing AI tool folders and names `.specsmd/`. **The two rules cannot both be
satisfied.** The human ruling therefore leaves the checklist item unticked — an accepted risk,
recorded in `aidlc-docs/audit.md` and GR-082, not hidden.

## Open questions carried into Construction

`aidlc-docs/gap-register.md` — 90 rows, 77 answered (2026-12-22 and 2026-12-23), 3 in part, **10 open**.

The 2026-12-23 rulings closed every E04 blocker in `docs/adr/0016`, `0017` and `0018`. **Unit 004 is unblocked.**

**Still open:**

| ID | Question |
|---|---|
| GR-089 | The path the sign-in route lives at |
| GR-090 | How the browser holds and sends the credential |
| GR-059 | Do "confirmed orders" exist as a concept at all? |
| GR-080 | The submission deadline and the results date |
| GR-081 | The team's name and the public repo's owner/name |
| GR-083 | Who repoints BMad's `core.output_folder`, and when? |
| GR-084 | Where the checker reads the BRD and its siblings |
| GR-085 | The AI-DLC rules are absent |
| GR-086 | The starter's own files are absent |
| GR-088 | The OKR target bands |

GR-010, GR-054 and GR-079 are answered in part.

## Commands that need authorisation

Nothing below has been run. Each needs the human to trigger it.

| Command | Why |
|---|---|
| `npx specsmd@latest install` | Network install. Recreates `.specsmd/`, which is gitignored |
| `npm --prefix src/web install` | Produces the committed lock file §Code and Git item 7 requires |
| `npm --prefix e2e install` | Same |
| `make install` | Writes `core.hooksPath` into git config |
| `make up` | Starts api + web + db |
| `make test` | Both test projects, coverage per part |
| `make lint` | The gate the pre-commit hook runs |
| `make sonar` | Starts the SonarQube container and analyses |
| `make openapi` | Generates `docs/api/openapi.yaml`, which does not exist yet |

## Next

Unit 001 and unit 003 start in parallel — neither depends on the other. Unit 002 starts when 001
lands. **Unit 004 is the critical path and is blocked on six human rulings.**
