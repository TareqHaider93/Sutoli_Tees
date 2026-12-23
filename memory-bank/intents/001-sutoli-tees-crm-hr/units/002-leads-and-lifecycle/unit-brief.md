---
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
phase: inception
status: stories-defined
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Unit Brief: Leads and Lifecycle

## Purpose

The enquiry itself — the quantity, sizes, colours and deadline the client asked for — plus the
five stages it moves through, the reason a lost lead requires, the ownership history every change
writes, and the Bangla round-trip from saving through searching to printing. This unit delivers
epic **E02**.

The unit exists because today leads live in a group chat, so a lead goes to whoever notices it and
the enquiry survives only in the memory of whoever read the message. A lead that carries what the
client asked for can be worked by whoever receives it, and a lead that carries a stage and a lost
reason lets the business tell an open lead from a closed one — the distinction the fewest-open
rule counts on — and learn why work was lost instead of finding out from the client.

**Owner**: Kashfia. **Depends on unit 001-access-and-reference.**

## Scope

### In Scope

- The `leads` table with `stage`, `lost_reason`, `quantity`, `sizes`, `colours`, `deadline`,
  `next_follow_up_date`, `first_contacted_at` and `value`
- The `lead_owner_history` table with `changed_at`, one row per ownership change
- `POST /leads` — the lead is stored; the assignment it triggers belongs to unit 004
- `PATCH /leads/{id}/stage` — the stage move, with the lost reason required only for lost
- The stage vocabulary: `new`, `contacted`, `quotation`, `won`, `lost` — exactly five, no sixth
- The single-stage invariant — a lead holds one stage and never two
- The `first_contacted_at` instant recorded on the move to `contacted`
- Bangla round-trip of the customer name and the lost reason, saving through searching to printing

### Out of Scope

- **The assignment decision** — eligibility, the seniority gate, fewest open leads, the longest-wait
  tie-break, the waiting lead and the manager notice belong to unit 004-lead-assignment.
- **The lock** — the `SERIALIZABLE` transaction that makes the decision safe under concurrency is
  unit 004's, and its tests must run against SQL Server.
- **The per-minute job and the 2-working-hour clock** — unit 004-lead-assignment.
- **The employee, the customer record and the scope rule** — unit 001-access-and-reference, which
  this unit requires.
- **The reports and the targets** — unit 005-reports-and-targets; and the lead-list, lead-detail and
  editor surfaces belong to unit 006-web-and-e2e.

## Assigned Requirements

| BR | Requirement | Priority |
|---|---|---|
| BR-2 | Leads carry quantity, sizes, colours and deadline | must |
| BR-3 | Five stages; a lost lead has a reason | must |
| MR-4 | Names, letters and searches work in Bangla as well as English, saving through printing. | must |
| MR-6 | Every open lead has exactly one owner and a next follow-up date. A lost lead carries a reason. Every ownership change is kept in history. | must |

## Domain Concepts

### Key Entities

| Entity | Description | Attributes |
|---|---|---|
| `leads` | The enquiry, from arrival to won or lost — the object every other unit operates on | `stage`, `lost_reason`, `quantity`, `sizes`, `colours`, `deadline`, `next_follow_up_date`, `first_contacted_at`, `value` |
| `lead_owner_history` | One row per ownership change, so the lead keeps every owner it has had | `changed_at` |
| `customers` | Read from unit 001 — one customer, many leads | `name` |
| `employees` | Read from unit 001 — one owner per lead, and the person on each side of a history row | `name`, `role`, `seniority`, `login` |

`leads` and `lead_owner_history` are two of the ten tables the brief's tech-spec names. No eleventh
table is added.

### Key Operations

| Operation | Description | Inputs | Outputs |
|---|---|---|---|
| Create a lead | Store a lead naming a customer and carrying a quantity, sizes, colours and a deadline | customer identifier, `quantity`, `sizes`, `colours`, `deadline`, caller identity | the stored lead, or 422 naming the bad fields |
| Read a lead | Return the quantity, sizes, colours, deadline, stage and lost reason exactly as saved | lead identifier, caller identity | the lead, or 404 outside scope |
| List leads | A paged, sortable, filterable list of the caller's own leads | page, sort and filter parameters, caller identity | a page of leads |
| Move a lead's stage | Move a lead to one of the five stages, refusing anything else with 422 | lead identifier, `stage`, `lost_reason` when the stage is lost, caller identity | the moved lead, or 422 naming the stage or reason field |
| Write an ownership-change row | Append a row to `lead_owner_history` in the same transaction as the owner change | lead identifier, new owner, the moment of the change | the history row |
| Read a lead's ownership history | Return the rows in the order the changes happened | lead identifier, caller identity | the ordered history rows, or 404 outside scope |
| Search customers by name | Find a customer by part of its name, in Bangla or in English | the search term, page parameters, caller identity | a page of matching customers |

`POST /leads` and `PATCH /leads/{id}/stage` are two of the brief's ten key endpoints — SRS-046 and
SRS-047. No endpoint is named for reading a lead or its history; whether the design adds one is
`SRS OQ-35` / GR-066.

## Story Summary

| | Count |
|---|---|
| Stories | 5 |
| Acceptance criteria | 25 |
| QA checkpoints | 25 |
| Criteria carrying a `Blocked:` marker | 5 |

### Stories

| Story ID | Title | Priority | Status |
|---|---|---|---|
| 005-a-lead-records-quantity-sizes-colours-and-deadline | A lead records the quantity, sizes, colours and deadline the client asked for | must | Draft |
| 006-a-lead-moves-through-the-five-stages | A lead moves through new, contacted, quotation, won and lost | must | Draft |
| 007-a-lead-cannot-be-lost-without-a-reason | A lead cannot be lost without a reason | must | Draft |
| 008-every-ownership-change-is-kept-in-history | Every ownership change is kept in the lead's history | must | Draft |
| 009-a-bangla-name-saves-searches-and-prints | A name written in Bangla saves, searches and prints unchanged | must | Draft |

## Dependencies

### Depends On

- **001-access-and-reference** — a lead names a customer, belongs to an owner, and is read through
  the scope filter and the 404 rule that unit delivers.

### Depended By

- 004-lead-assignment — the object being routed; its assignment, its open-lead count and its
  ownership history rows all read this unit
- 005-reports-and-targets — the report counts won, open and lost leads per salesperson and measures
  `first_contacted_at`
- 006-web-and-e2e — the lead list, the lead detail and the quotation and lead editor surfaces

### External Dependencies

- **The assignment transaction.** `POST /leads` runs the assignment of SRS-016 to SRS-021, and
  every ownership change writes a history row inside that same `SERIALIZABLE` transaction — ADR
  0004 and ADR 0010. This unit writes the row; unit 004 owns the transaction around it.
- **The connecting auth commit.** ADR 0011 keeps every route open until it lands; the caller
  identity is an explicit parameter until then.
- **Human rulings** the criteria carry as `Blocked:` — none is a developer's call.

## Technical Context

### Suggested Technology

- **.NET 10 minimal API** with nullable reference types and warnings as errors — ADR 0008
- **Entity Framework Core 10** against **SQL Server 2022 in Docker** — ADR 0008
- **xUnit, FluentAssertions, NSubstitute**, and `WebApplicationFactory<Program>` for the API tests
- **Angular 22.3.4** for the surfaces, served by nginx from the same origin — ADR 0008; the surfaces
  themselves belong to unit 006

### Integration Points

- `POST /leads` hands the stored lead to the assignment of unit 004 — eligibility, the seniority
  gate, the fewest-open count, the tie-break and the waiting lead
- `PATCH /leads/{id}/stage` writes `leads.stage`, `leads.lost_reason` and `leads.first_contacted_at`
- The ownership-change path appends to `lead_owner_history` inside the assignment transaction, and
  the per-minute job appends again when it moves a lead on
- The scope filter and the typed error contract from unit 001, consumed unchanged
- The report of unit 005 reads `leads.stage` and `leads.first_contacted_at`

### Data Storage

- Two of the ten main tables: `leads` and `lead_owner_history`
- **No column, key, index, nullability or constraint is decided by the sources.** The ERD draws
  table names and attribute names only, and states no type anywhere. GR-054 owns the column design.
- `sizes` and `colours` carry `~` — their shape is unresolved — `SRS OQ-34` / GR-055
- `deadline` carries `~` — date or date-time, and the judging zone, is unresolved — `SRS OQ-36` /
  GR-031
- `leads.value` has no source in brief req 2; where a lead's money amount lives is GR-056
- `lead_owner_history.changed_at` is stored in UTC and shown in Dhaka time — ADR 0002
- Logs carry no password, token or personal data — SRS-096

## Constraints

- **The stages are exactly `new`, `contacted`, `quotation`, `won` and `lost`** — SRS-003, and
  `aidlc-docs/epics.md` §1 states that no epic adds one. A stage outside them answers 422 naming
  the stage field.
- **A lead holds exactly one stage and never two** — SRS-003, AC6.6.
- **A lead cannot be set to `lost` without a reason** — SRS-004, SRS-069. The reason is required
  only for `lost`; every other move succeeds without one — AC7.4.
- **Every ownership change appends a row to `lead_owner_history`**, so the lead keeps every owner it
  has had rather than only the current one — SRS-038, SRS-097, MR-6.
- **Timestamps are stored in UTC and judged in `Asia/Dhaka`** — ADR 0002.
- **A record outside scope answers 404, never 403** — ADR 0003, MR-3.
- **Every route is open and answers without a token** until the connecting commit lands, and no
  code may read a caller identity from a token claim — ADR 0011.
- **Validate every input on the server** and answer 422 naming the bad fields. Never a crash or a
  stack trace — SRS-088 to SRS-091.
- **Lists that can grow are paged and sortable or filterable** — SRS-092, SRS-093. The page size,
  its default and its maximum are unresolved — `SRS OQ-30` / GR-079.
- **Never invent a threshold, status code, role, enum or time value.** Where the paper is silent,
  the story carries a `Blocked:` marker and the gap register holds the question.

## Success Criteria

### Functional

- [ ] A lead stores a quantity, sizes, colours and a deadline, and returns all four exactly as saved
- [ ] A lead submitted with no quantity or no deadline is refused with 422 naming that field, and no
      lead is stored
- [ ] A lead moves new → contacted → quotation → won, and holds exactly one stage at every read
- [ ] A stage outside the five is refused with 422 naming the stage field, and the stage is unchanged
- [ ] A move to `lost` without a reason is refused with 422 naming the reason field, and the stage
      is unchanged; a move to any other stage without a reason succeeds
- [ ] The moment a lead is first contacted is recorded when it moves to `contacted`
- [ ] Every ownership change appends a row to `lead_owner_history`, returned in the order the
      changes happened, with the moment stored in UTC
- [ ] A customer name and a lost reason written in Bangla round-trip unchanged, and a search finds a
      customer by part of its name in Bangla or in English

### Non-Functional

- [ ] The API never answers with a crash or a stack trace
- [ ] Logs hold no password, token or personal data
- [ ] Lists that can grow are paged and sortable or filterable
- [ ] Every endpoint appears in the committed OpenAPI file, at most four folders deep
- [ ] Each function's complexity is 15 or less, and under 5% of the code is duplicated

### Quality

- [ ] One test per acceptance criterion and per edge case, named after it
- [ ] No test exists that would still pass with the business rule deleted
- [ ] The API tests call each endpoint once with good input and once with bad, checking the status
      code and the body
- [ ] The concurrency proof for the ownership write runs against SQL Server, not SQLite — ADR 0010
- [ ] The pre-commit hook and CI run lint and tests clean

## Bolt Suggestions

| Bolt | Type | Stories | Objective |
|---|---|---|---|
| 002-leads-and-lifecycle | feature | 005, 006, 007, 008, 009 | Deliver the lead with its quantity, sizes, colours and deadline, the five stages with the lost-reason rule, the ownership history every change writes, and the Bangla round-trip — handing the assignment decision to unit 004. |

## Notes

- **Five acceptance criteria carry a `Blocked:` marker** — SRS OQ-40 and SRS OQ-34 on AC5.1, SRS
  OQ-08 on AC5.5, SRS OQ-38 on AC8.5 and SRS OQ-29 on AC9.5. No agent resolves one; each waits for
  a human ruling.
- **The shape of `sizes` and `colours` blocks server-side validation.** Until `SRS OQ-34` / GR-055
  is answered the server cannot validate them, so AC5.1 cannot be fully satisfied — a free-text
  blob would break the 422 rule the module requires.
- **Unit 002 must not wait for unit 004's rulings.** The lead, its stages, its lost reason and its
  history are buildable now; only the assignment decision is blocked on GR-027, GR-036, GR-037,
  GR-038, GR-049 and GR-053.
- **Two questions this unit raises and cannot answer:** which stages count as an open lead
  (`SRS OQ-37` / GR-035), and whether a lead may move backwards (GR-087).
