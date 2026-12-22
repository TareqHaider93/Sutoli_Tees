# Conventions

The project's own rules, drawn from `project-2-sutoli-tees.md` and `instructions.md`. Each one
overrides a default a framework or a library would otherwise apply. Where a rule below is
followed by a `GR-nnn`, the value is **open** — a blank is not permission to pick one.

## Time and dates

| Rule | Source |
|---|---|
| **Weekend is Friday and Saturday.** Count working days only; Sunday is a working day. | brief req 6, [ADR 0001](../../docs/adr/0001-working-days-and-weekend.md) |
| **Judge dates and deadlines in Dhaka time (UTC+6).** Store in UTC, display in the company's zone. | [ADR 0002](../../docs/adr/0002-dhaka-time-for-judging.md) |
| **The 2-working-hour deadline counts only shift hours on working days.** 21:30 Thursday is due 11:30 Sunday. | brief req 11, [ADR 0006](../../docs/adr/0006-two-working-hour-deadline-clock.md) |
| **The clock is injected.** Nothing in a rule calls the system time directly. | [ADR 0006](../../docs/adr/0006-two-working-hour-deadline-clock.md) |
| Whether the shift times are Dhaka wall-clock or UTC instants | **open — GR-027** |
| Whether the 2-hour clock starts at lead creation or at assignment | **open — GR-036** |

## People and scope

| Rule | Source |
|---|---|
| **Each user sees only their own records; a manager only their team's.** | [ADR 0003](../../docs/adr/0003-ownership-scope-and-404.md) |
| **Another person's record answers 404, never 403.** The response must not reveal that it exists. | `instructions.md` §Every HR and CRM item 3, [ADR 0003](../../docs/adr/0003-ownership-scope-and-404.md) |
| **Scope is applied in the data-access layer**, never in an endpoint. | [ADR 0003](../../docs/adr/0003-ownership-scope-and-404.md) |
| **Only approved leave makes a person absent.** Pending, refused and cancelled never do. | brief req 6 |
| **A salesperson who has checked out counts as away**, even before their shift ends. | brief req 9, `instructions.md` |
| What defines a manager's "team" | **open — GR-014** |
| Whether the `owner` role sees everything | **open — GR-013** |
| Which actions each of the four roles may take | **open — GR-012** |
| What makes a salesperson senior | **open — GR-023** |

## Leads

| Rule | Source |
|---|---|
| **Every open lead has exactly one owner and a next follow-up date.** | brief tech specs, key checks |
| **A lost lead carries a reason.** It cannot be saved without one. | brief req 3 |
| **Stages are `new`, `contacted`, `quotation`, `won`, `lost`.** | brief req 3 |
| **A lead of 100 pieces or more goes only to a senior salesperson** — a filter, not a preference. | brief req 9 |
| **Among eligible staff, fewest open leads wins; on a tie, the one waiting longest since their last lead.** | brief req 9 |
| **With nobody eligible checked in, the lead waits and the sales manager is told.** It is given out at the next check-in. Never a fallback to a checked-out person. | brief req 10 |
| **A lead not moved to `contacted` within 2 working hours goes to the next eligible salesperson**, and the manager is told. | brief req 11 |
| **Every ownership change is kept in `lead_owner_history`.** | `instructions.md` §Build item 11 |
| Which stages count as an "open" lead | **open — GR-035** |
| Whether a lead may move backwards through the stages | **open — GR-087** |
| Who may create a lead | **open — GR-016** |
| What "next eligible" means when the next candidate is also unavailable | **open — GR-037** |
| Whether the reassignment repeats indefinitely | **open — GR-038** |

## The lock

| Rule | Source |
|---|---|
| **The assignment runs inside a `SERIALIZABLE` transaction** covering read eligibility, count, rank, write owner, write history — and nothing else. | [ADR 0010](../../docs/adr/0010-serializable-assignment-lock.md) |
| **The notice is written after the commit.** A failed notice must never roll back an assignment that succeeded. | [ADR 0010](../../docs/adr/0010-serializable-assignment-lock.md) |
| **A deadlock victim answers 409.** Nothing was written; the caller may retry. | [ADR 0010](../../docs/adr/0010-serializable-assignment-lock.md) |
| **`POST /leads`, the per-minute job and the check-in release use the same path and the same lock.** No second implementation of the fewest-open rule. | `aidlc-docs/inception/application-design/sequence.md` |
| **The lock's tests run against SQL Server.** SQLite serialises writes, so a concurrency test on SQLite passes with no lock at all. | [ADR 0010](../../docs/adr/0010-serializable-assignment-lock.md) |

## Money

| Rule | Source |
|---|---|
| **Money is in taka (BDT), shown with its sign.** No amount is rendered without one. | brief req 12, [ADR 0007](../../docs/adr/0007-money-in-taka.md) |
| **The monthly target counts won leads** — the money amount of leads in the `won` stage, per target month. Ruled by a human 2026-12-22. | `aidlc-docs/srs.md` §11, closes GR-072 |
| The numeric type and the rounding rule for money | **open — GR-057** |
| Which sign is shown — `BDT`, a symbol, or both | **open — GR-058** |
| Where a lead's money amount is recorded | **open — GR-018** |
| Which month a lead is counted in | **open — GR-029, GR-030** |

## Language

| Rule | Source |
|---|---|
| **Names, letters and searches work in Bangla as well as English**, from saving through searching to printing. | brief, `instructions.md` §Every HR and CRM item 4 |
| **Every character round-trips unchanged.** | story 009 |
| How far Bangla support reaches — which fields and outputs are bilingual | **open — GR-069** |
| The label wording in both languages | **open — GR-070** |

## HTTP

| Rule | Source |
|---|---|
| **Validate every input on the server** and answer 422 naming the bad fields, or 401, 403, 404, 409. Never a crash or a stack trace. | `instructions.md` §Build item 8 |
| **The error body is one shape** for the whole API: `{"errors":[{field,code,message}]}`. | `instructions.md` §Build item 8 |
| **Lists that can grow are paged and sortable or filterable.** Example: `GET /leads?page=2&stage=quotation&owner=me`. | `instructions.md` §Every HR and CRM item 5 |
| **The API owns the root paths** — `/leads`, `/leave-requests`, `/attendance`, `/roster`, `/roster-entries`, `/targets`, `/reports`, `/health`, `/swagger`, no version prefix. **Screen routes live under `/app`** so they never collide. | [ADR 0008](../../docs/adr/0008-stack-and-database.md) |
| **Single origin.** nginx serves the SPA and proxies the API's own paths, so there is no CORS and no token handling in JavaScript. | [ADR 0008](../../docs/adr/0008-stack-and-database.md) |
| The status code when nobody eligible is checked in | **open — GR-049** |
| The status code for a roster refusal | **open — GR-045** |
| Whether a duplicate submission answers 409 or 422 | **open — GR-052** |

## Logging and history

| Rule | Source |
|---|---|
| **Keep logs free of passwords, tokens and personal data.** | `instructions.md` §Code and Git |
| **Key changes are kept in a history** — who moved a lead, who overrode a warning. | `instructions.md` §Build item 11 |
| The in-app notice mechanism — storage, delivery, read state, retention | **open — GR-053** |

## Code and screens

| Rule | Source |
|---|---|
| **Short functions, one shared piece instead of copies, no dead code.** Each function's complexity 15 or less; under 5% duplication. | `instructions.md` §Code and Git items 3 and 6 |
| **Write the fewest tests that prove the business rules.** A test that would still pass with the rule deleted is deleted. | `AGENTS.md` |
| **Write only the comments that are necessary.** A comment says *why*; a comment that restates the code is deleted. | `AGENTS.md` |
| **Never switch off a linter rule to hide a warning.** Fix the code. | `instructions.md` §Code and Git item 4 |
| **Screens use real labels, one style, readable on a phone, usable by keyboard.** No filler text, no random gradients, no emoji as icons. | `instructions.md` §Code and Git item 6 |
| **Commit in small steps**, message starting with `feat`, `fix`, `refactor`, `docs`, `test` or `chore`. **No AI tool as a commit co-author.** | `instructions.md` §Code and Git |

## Source

`project-2-sutoli-tees.md` (12 requirements, tech specs, demo), `instructions.md` (§Plan before
code, §Build, §Every HR and CRM project, §Test, §Code and Git), `AGENTS.md`, `docs/adr/0001`–`0011`,
and `aidlc-docs/gap-register.md` for every `GR-nnn` above.
