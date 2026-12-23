# ADR 0015 — GUID keys, the seniority flag, and the eleventh table

**Status:** Decided

**Read when:** writing a migration, a `DbSet`, an entity configuration, the seed, or any query that reads seniority.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-023**. Amends the brief's ten-table list. Answers **GR-054**
in part only.

## Context

Three data-model questions blocked the first migration:

- **GR-054** — the column, key and index design of the ten main tables. `aidlc-docs/inception/application-design/erd.md`
  draws table names and attribute names and states no type anywhere; the brief's tech-spec table names tables only.
- **GR-023** — what makes a salesperson senior. The brief says "5 sales staff (2 of them senior)" and "a lead of 100
  pieces or more goes only to a senior salesperson", and never says what shape seniority takes.
- **GR-063** — what a customer's "history" contains. Ruled as leads **plus a contact log**, which needs somewhere to
  live, and the brief fixes the table list at ten.

## Source

- Brief, tech specs, main tables: `customers, leads, lead_owner_history, employees, shifts, roster_entries,
  leave_requests, attendance, targets, notifications`.
- Brief, tech specs, key checks: "a lead is assigned inside a lock, so two leads at the same moment never break the
  fewest-open rule; one owner per open lead".
- Requirement 1: "Customers, with their history."
- Requirement 9: a lead of 100 pieces or more goes only to a senior salesperson.
- `aidlc-docs/inception/application-design/erd.md` §Reading this diagram: no key, index, nullability or constraint is
  drawn, because the brief does not state one.
- [ADR 0002](0002-dhaka-time-for-judging.md): every timestamp is stored in UTC.

## Decision

### Every table's primary key is a GUID — except `lead_owner_history`

**Each of the tables carries a GUID primary key, and every foreign key is a GUID.** An identifier therefore carries no
ordering and no row count, so a record's id does not leak how many records exist.

Rejected: a surrogate `int` identity, which is compact and sequential but leaks row counts in every URL and every
response body.

**Amended on 2026-12-23: `lead_owner_history` is the one exception, and its primary key is an `int` sequence.** A history
row is append-only, is never addressed by a URL, and is read only through its lead, so nothing exposes the value and the
row-count argument does not reach it. Its order *is* the key: the sequence is what makes "history reads oldest first"
true without a second column. Bolt 002 had already built and tested it that way
(`memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md`), and rewriting a tested table to satisfy a
rule that does not apply to it costs a migration and four passing tests for nothing.

Every foreign key stays a GUID, including `lead_owner_history.lead_id` and `lead_owner_history.owner_id`.

### Seniority is a boolean on `employees`, meaningful only for salespeople

**GR-023 — `employees` carries a boolean seniority flag.** Only a salesperson can be senior: the 100-piece gate reads
`role = salesperson AND isSenior`. An operator carries `false` and is never a candidate. The brief's "2 of them senior"
is seed data, and which two is still **GR-024**.

Rejected: a named level column, which needs its level names ruled before it can be written; and a fifth role value,
which changes the role list the brief fixes at four.

### `customer_notes` is an eleventh table, and the brief's list is amended

**GR-063 — a customer's history is every lead naming that customer, plus a contact log.** The contact log is a new
table, **`customer_notes`**, and **the brief's ten-table list is amended to eleven by this ruling.**

`customer_notes` carries:

| Column | Meaning | Nullable |
|---|---|---|
| `id` | the primary key — a GUID, per the key ruling above | no |
| `customer_id` | the customer the note is about | no |
| `lead_id` | the lead the note is about, if there is one yet | **yes** |
| `author_employee_id` | the employee who wrote the note | no |
| `noted_at` | the moment the note was written — a UTC instant, per ADR 0002 | no |
| `body` | the note itself | no |

`lead_id` is nullable because a contact can happen before a lead exists — a phone call that has not become an order
enquiry yet.

**`scripts/guard-scope.mjs` rule 1 must be changed at its source** to admit `customer_notes`, in a commit of its own,
with a `--selftest` case. `docs/guard-rails.md` row 1 changes with it. The guard has no skip flag and must not be given
an exception.

## Consequences

- **A GUID key means a non-sequential insert pattern on SQL Server.** Indexes are larger and page splits are more
  frequent than with an `int` identity. That is the cost of the ruling and is accepted. `lead_owner_history` does not
  pay it: it keeps a sequential key, so its inserts stay append-only at the end of the index.
- **Every foreign key is a GUID**, including `employees.manager` from
  [ADR 0012](0012-ownership-scope-owner-and-team.md) and the three foreign keys on `customer_notes`.
- **Bolt 002's `leads`, `employees`, `customers` and `lead_owner_history` already satisfy this record** and need no
  change. `leads.id`, `employees.id`, `customers.id` and every foreign key are GUIDs; `lead_owner_history` is the ruled
  exception.
- **The 100-piece gate reads one boolean and one role value.** No seniority level table, no enum to keep in step.
- **The seed must set `isSenior` on exactly 2 of the 5 salespeople** — which two is GR-024, still open.
- **The table count is now eleven.** Every document that says "ten tables" or "no eleventh table" is wrong as of this
  record and must be corrected: `project-2-sutoli-tees.md` is read-only, so the amendment is recorded here and in
  `aidlc-docs/audit.md`, and the guard and its documentation are updated.
- **`customer_notes` is owned by unit 001-access-and-reference**, the unit that owns `customers` and requirement 1's
  history. The `notifications` table is still owned by nobody — that hole is unchanged by this record.

## Left open

- **GR-054 is not closed.** This record rules the **key shape** for every table and the **columns of one table**
  (`customer_notes`). **The columns, indexes, nullability and constraints of the other ten tables are still undecided**,
  and every migration still needs them — except where a bolt checkpoint has since ruled a table's own design.
  `employees` and `customers` carry the design approved in bolt 001 and `leads` the design approved in bolt 002, each
  recorded in that bolt's `ddd-02-technical-design.md`; a `DbSet` for any of the remaining seven is still not allowed.
- **The column *types* of `customer_notes` beyond the key.** The five columns are named with their meaning and their
  nullability; the SQL type of `body`, and of the three foreign keys beyond "a GUID", is not ruled.
- **GR-024** — which 2 of the 5 salespeople are senior.
- **GR-055** — the shape of `leads.sizes` and `leads.colours`: one free-text field each, or size-colour pairs with a
  count per pair.
- **GR-056** — where a lead's money amount is recorded. Requirement 2 lists no amount; requirement 12 needs won revenue.
- **GR-057, GR-058** — the numeric type for money, the rounding rule, and the sign form.
- **GR-060** — how "a monthly target on their employee record" and the `targets` table reconcile.
- **GR-061, GR-062** — what `lead_owner_history` records, and what history is kept and for how long.
- **GR-064** — whether `roster_entries` stores a calendar date or a weekday plus a week.
- **GR-065** — whether there is a separate customer screen, or customers appear only inside a lead.
