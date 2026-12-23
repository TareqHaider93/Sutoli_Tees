# ADR 0012 — The owner sees every record; a manager's team is the manager column

**Status:** Decided

**Read when:** writing any scoped query, any list or single-record endpoint, the owner's views, or the manager's views.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-013** and **GR-014**.

## Context

[ADR 0003](0003-ownership-scope-and-404.md) fixed the *shape* of the scope rule — each user sees only their own
records, a manager only their team's, and anyone else's record answers 404 — and deliberately left three questions
open:

- **GR-013** — is the `owner` role inside the scope, or does the owner see everything?
- **GR-014** — what defines a manager's "team"? No team structure and no reporting line is named anywhere.
- **GR-015** — does a record that exists but belongs to another user answer 404 or 403?

The first two block every scoped query. A scope filter cannot be written while the owner's branch and the manager's
branch are both undefined, and `SutoliTeesDbContext` still declares no `DbSet` for exactly that reason.

## Source

- Brief, tech specs, roles: "owner, sales manager, salesperson, operator".
- MR-3: "Each user sees only their own records; a manager only their team's. Another person's record answers 404,
  never 403."
- [ADR 0003](0003-ownership-scope-and-404.md): the scope rule, and its "Left open" section naming GR-013, GR-014
  and GR-015.
- `aidlc-docs/gap-register.md` GR-013 and GR-014: the questions, their evidence and what guessing each one costs.

## Decision

### The owner is outside the ownership scope

**The `owner` role sees every record.** The scope filter exempts the owner; MR-3's 404 rule applies to the other three
roles.

The owner is the person the brief's demo is written around — the one who must see that a 300-piece lead went to
someone on leave. A scoped owner could not see the manager's view at all, and requirement 4's per-salesperson report
would be unreachable for the person who most needs it.

### A manager's team is the `manager` column on `employees`

**A manager's team is every employee whose `manager` column names that manager.** The column is nullable — an
employee with no manager is in no team — and it is a self-referencing foreign key on `employees`.

This adds **one column to a table the brief already names**. It adds no table. The alternative readings were rejected
because they either add a table or stop working the moment a second manager exists.

## Options considered

| Option | Why rejected |
|---|---|
| One manager, so the team is every salesperson | Works only while the company has exactly one sales manager. GR-022 leaves the count open, and a second manager would silently break every manager query. |
| A separate `teams` table | An eleventh table. The brief fixes the table list, and `guard-scope.mjs` rule 1 refuses it. |
| A department or location column | No source names a department or a location. It would be a new concept, not a reading of an existing one. |

## Consequences

- **Every query carries a scope branch with three cases**: owner (no filter), manager (filter by the manager column),
  and everyone else (filter by the caller's own id). The branch lives in the data-access layer, never in an endpoint —
  ADR 0003 already requires that, and this record does not change it.
- **The `manager` column is nullable**, so an employee may be in no team. A manager's query must not assume every
  employee has one.
- **`employees` gains a self-referencing foreign key.** A migration that adds it must handle the existing rows; the
  seed must set it for the demo's manager.
- **The owner's exemption is a scope decision, not a permission decision.** ADR 0013 still decides which endpoints the
  owner may *call*; this record decides which records the owner may *see* once the call is allowed.
- **GR-024 stays open** — which 2 of the 5 salespeople are senior is seed data, and no ruling names the people.

## Left open

- **GR-015** — whether a record that exists but belongs to another user answers 404 or 403. ADR 0003 decides 404; the
  register still records the question, because `instructions.md` states 404 in §Every HR and CRM project item 3 and
  separately lists 403 among the valid answers in §Build item 8. **This record does not choose between them.**
- **GR-019** — whether an owner override exists, and through which endpoint. The brief names no override endpoint.
- **GR-022** — how many owners and how many sales managers there are, and whether "the sales manager" of
  requirements 10 and 11 is the `sales manager` role holder.
