---
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
completed: null
status: construction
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
elaboration follows the human rulings of 2026-12-22, which closed seven of the 90 gap-register
rows; the rulings of 2026-12-23 closed 80 more in full, one in part, and left two open.

## Artifacts Created

| Artifact | Status | File |
|----------|--------|------|
| Requirements | written | `memory-bank/intents/001-sutoli-tees-crm-hr/requirements.md` |
| System context | written | `memory-bank/intents/001-sutoli-tees-crm-hr/system-context.md` |
| Unit decomposition | written | `memory-bank/intents/001-sutoli-tees-crm-hr/units.md` |
| Unit briefs | written | `units/001…006/unit-brief.md` |
| Stories | written | `units/00N/stories/NNN-*.md` — 24, matching `aidlc-docs/stories/` exactly |
| Construction logs | written | `units/001…006/construction-log.md` |
| Bolts | in-progress | `memory-bank/bolts/001…006/bolt.md` |
| Story index | written | `memory-bank/story-index.md` |
| Standards | written | `memory-bank/standards/*.md` |
| Project | written | `memory-bank/project/*.md` |
| Operations | written | `memory-bank/operations/deployment-config.md` |

## Decisions taken during inception

| # | Decision | Source | Recorded in |
|---|---|---|---|
| 1 | .NET 10 minimal API + EF Core 10 + SQL Server 2022 in Docker | human ruling 2026-12-22 | ADR 0008 |
| 2 | Angular 22.3.4 front end, served by nginx from the same origin | human ruling 2026-12-22 | ADR 0008 |
| 3 | JWT bearer with ASP.NET Core Identity — set up by the 2026-12-22 ruling, **connected** by the 2026-12-23 ruling | human ruling 2026-12-22, then human ruling 2026-12-23 | ADR 0011, superseded by ADR 0014 |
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

`aidlc-docs/gap-register.md` — 90 rows, 87 answered in full (7 on 2026-12-22, 80 on 2026-12-23), 1
answered in part (GR-010, on 2026-12-23), **2 open** (GR-080, GR-088). Corrected 2026-12-24; this
line used to read 85 answered and 3 in part, and named GR-054 and GR-079 as partial — both are
answered in full.

The 2026-12-23 rulings closed every E04 blocker in `docs/adr/0016`, `0017` and `0018`, and then the sign-in route and
credential in `docs/adr/0023`. **Unit 004 is unblocked; the connecting commit is unblocked.**

**Still open:**

| ID | Question |
|---|---|
| GR-080 | The submission deadline and the results date — left open by ruling |
| GR-088 | The OKR target bands — left open by ruling |

GR-010 is answered in part: the password policy and the failed-attempt count in `Program.cs` are
ratified, and the mechanism stays JWT bearer, but the row is not closed. No agent closes it.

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
| `make openapi` | Regenerates the committed `docs/api/openapi.yaml`. The file is tracked at 770 lines and 10 paths; it predates ADR 0026, so it carries neither `/auth/logout` nor `/auth/me` |

## Next

Corrected 2026-12-24. All six units have an in-progress bolt, and the source for every unit is
written; what has not happened is a test run.

| Unit | Bolt | Where it stands |
|---|---|---|
| 001-access-and-reference | in-progress | stages 1–4 landed; stage 5's tests are written and were not run by the agent |
| 002-leads-and-lifecycle | in-progress | five passes landed; stage 5's tests are written and were not run by the agent |
| 003-shifts-roster-leave-attendance | in-progress | stages 1–4 landed; stage 5's tests are written and were not run by the agent |
| 004-lead-assignment | in-progress | stages 1–4 landed; stage 5's tests are written and were not run by the agent, and 42 of 48 criteria have a named test |
| 005-reports-and-targets | in-progress | stages 1–4 landed; stage 5's tests are written and were not run by the agent, and 16 of 17 criteria have a named test |
| 006-web-and-e2e | in-progress | the implement stage landed in commit `f0733df`; the five browser specs are written and have never been run |

**Unit 004 is the critical path.** The six human rulings it waited on are answered — GR-027 (ADR
0016), GR-036, GR-037, GR-038 and GR-049 (ADR 0017) and GR-053 (ADR 0020), all on 2026-12-23. The
`Blocked:` markers those rows left on the criteria stay until a human lifts them.

**The next thing is a test run, not more code.** No bolt may be marked `complete` until its suite
passes and `bolt-complete.cjs` runs for it.
