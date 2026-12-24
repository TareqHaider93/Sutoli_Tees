# Architecture Decision Records

Each ADR records one decision: what was chosen, what was rejected, and why. The "why" is the part that matters — the
code shows *what*, the ADR explains *why*, so the decision is not re-litigated a week later.

Format: [Michael Nygard's template](https://cognitect.com/blog/2011/11/15/documenting-architecture-decisions).

Every record carries a **`Read when:`** line. Read the record before you touch the area it names; it is cheaper than
discovering the constraint in a code review.

## Status vocabulary

| Status | Meaning |
|---|---|
| `Decided` | A human ruled, or the brief and `instructions.md` state it. Build against it. |
| `Proposed` | Written so the choice is visible. Recommends nothing. **No record in this repository is `Proposed` today.** |
| `Superseded` | Replaced by a later record, named in the body. |

**An agent never changes a `Decided` value.** Write it in `aidlc-docs/aidlc-state.md` and ask. That is the only way a
decision changes.

## The records

| # | Decision | Status | Closes |
|---|---|---|---|
| [0001](0001-working-days-and-weekend.md) | Working days only; Friday and Saturday are the weekend | Decided | — |
| [0002](0002-dhaka-time-for-judging.md) | Judge dates and deadlines in Dhaka time (UTC+6) | Decided | — |
| [0003](0003-ownership-scope-and-404.md) | Each user sees only their own records; anyone else's answers 404 | Decided | — |
| [0004](0004-lead-assignment-inside-a-lock.md) | A lead is assigned inside a lock; one owner per open lead | Decided | — |
| [0005](0005-assignment-eligibility-and-tie-break.md) | Eligibility is rostered **and** checked in **and** not on approved leave; fewest open leads, then longest wait | Decided | — |
| [0006](0006-two-working-hour-deadline-clock.md) | The 2-working-hour clock counts shift hours on working days only | Decided | — |
| [0007](0007-money-in-taka.md) | Money is in taka (BDT), shown with its sign | Decided | — |
| [0008](0008-stack-and-database.md) | .NET 10 minimal API, EF Core, SQL Server 2022, Angular, Playwright | Decided | GR-001, GR-002, GR-003 |
| [0009](0009-repo-layout.md) | Several apps, each in its own folder: `src/api`, `src/web`, `e2e` | Decided | GR-004 |
| [0010](0010-serializable-assignment-lock.md) | The assignment lock is a `SERIALIZABLE` transaction | Decided | GR-048 |
| [0011](0011-auth-deferred.md) | Sign-in is set up but not connected; every route is open | Superseded by 0014 | — |
| [0012](0012-ownership-scope-owner-and-team.md) | The owner sees every record; a manager's team is the `manager` column | Decided | GR-013, GR-014 |
| [0013](0013-role-to-action-matrix.md) | The forty-cell role-to-action matrix over the ten endpoints | Decided | GR-012, GR-016, GR-017, GR-020, GR-021 |
| [0014](0014-sign-in-connected.md) | Sign-in is connected; the login identifier is the email address | Decided | GR-011, GR-010 in part |
| [0015](0015-keys-seniority-and-customer-notes.md) | GUID keys, the seniority flag, and the eleventh table `customer_notes` | Decided | GR-023, GR-063, GR-054 in part |
| [0016](0016-time-zones-and-the-calendar.md) | Dhaka display zone, UTC shift instants, the ISO roster week, `week=` and `month=` | Decided | GR-027, GR-028, GR-030, GR-033 |
| [0017](0017-the-assignment-engine.md) | What "open" means, who is next, and how a lead moves | Decided | GR-035 … GR-047, GR-049 … GR-051 |
| [0018](0018-status-codes-leave-and-attendance.md) | 404 for scope and 403 for a denied route; the four leave states; the check-in rules | Decided | GR-015, GR-018, GR-019, GR-022, GR-032, GR-034, GR-045, GR-052 |
| [0019](0019-money-targets-and-reports.md) | `decimal(18,2)` and `৳`; the `targets` table; a lead counts in the month its stage last changed | Decided | GR-029, GR-056, GR-057, GR-058, GR-060, GR-071, GR-073, GR-074 |
| [0020](0020-notices-history-and-follow-up.md) | One notice row per recipient, pulled on load; history is new owner and moment only, kept forever | Decided | GR-053, GR-061, GR-062, GR-064, GR-067 |
| [0021](0021-the-api-surface-stage-transitions-and-language.md) | Ten endpoints and `/health`; forward-only stages, `won`/`lost` terminal; Bangla data, English UI | Decided | GR-065, GR-066, GR-068, GR-069, GR-070, GR-087 |
| [0022](0022-the-seed-the-deployment-and-the-test-tooling.md) | Fictional demo-shaped seed; one Linux host with nginx; in-process `PeriodicTimer` worker; Playwright 1.66.1 | Decided | GR-005 … GR-009, GR-024 … GR-026, GR-075 … GR-078 |
| [0023](0023-sign-in-route-and-cookie.md) | `POST /auth/login` is infrastructure; the JWT rides in an HttpOnly cookie | Decided | GR-089, GR-090 |
| [0024](0024-deliverables-and-paths.md) | No confirmed orders; `SUBMISSION.md` names the repo; BMad path ratified; flat `.md` only; no `.aidlc/` | Decided | GR-059, GR-081, GR-083, GR-084, GR-085, GR-086 |
| [0025](0025-demo-happy-path-and-web-aligned-shapes.md) | Lead moments columns; web-aligned shapes; `notifications` and `targets` column design; demo seed values | Decided | GR-054 in part, GR-079 |
| [0026](0026-sign-out-and-the-signed-in-identity.md) | `POST /auth/logout` clears the cookie; `GET /auth/me` answers who is signed in; the shell shows both | Decided | — |

ADR-0001 … 0007 transcribe rules the brief and `instructions.md` already state, so no human ruling was needed.
ADR-0008 … 0011 record human rulings given on 2026-12-22. ADR-0012 … 0024 record human rulings given on 2026-12-23.
ADR-0025 was decided by the agent under the user's demo authorisation of 2026-12-23 (urgent demo) — the user
authorised the agent to decide the remaining blockers itself and record each decision here. ADR-0026 was decided the
same way on 2026-12-24, at the user's request for a sign-out control and a signed-in identity.

**ADR-0004 and ADR-0010 are a pair.** 0004 decided the *requirement* — assignment runs inside a lock — and left the
mechanism open. 0010 supplies the mechanism. Read both before writing the assignment transaction.

**ADR-0011 is superseded by ADR-0014, and the guard follows.** 0011 deferred the sign-in wiring so four developers could
build in parallel; 0014 ends the deferral. `scripts/guard-scope.mjs` rule 6 and `docs/guard-rails.md` row 6 still state
0011's ruling and **must be changed at their source, in a commit of their own, with a `--selftest` case** — never given an
exception or a path exclusion.

**ADR-0015 and the guard's table list.** 0015 amends the brief's ten-table list to eleven by adding `customer_notes`, so
`scripts/guard-scope.mjs` rule 1 and `docs/guard-rails.md` row 1 are wrong as of that record and must change in the same
way.

**ADR-0002, 0003, 0005 and 0006 are amended by later records, not superseded.** Each still states the rule it was
written for; its "Left open" section now names the record that closed each question.

## The stack rationale the SRS must carry

`instructions.md` §Build item 3 requires the database choice **and its reason** to be written in the SRS. It is at
`aidlc-docs/srs.md` §2. These records hold the full reasoning, including what was rejected; the SRS summarises them.

## Format of a new ADR

Copy `docs/adr/0010-serializable-assignment-lock.md`, renumber, add a row to the table above, and add an entry to
`memory-bank/standards/decision-index.md`. Keep the `Context`, `Source`, `Options considered`, `Decision`,
`Consequences` and `Left open` sections — `Left open` is the section that keeps a record honest about what it did not
settle.
