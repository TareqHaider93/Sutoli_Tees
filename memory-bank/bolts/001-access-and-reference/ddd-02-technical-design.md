---
id: ddd-02-technical-design
bolt: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Technical design — bolt 001-access-and-reference

**Planned, not written.** The API has no business code — `SutoliTeesDbContext` declares no `DbSet`.
Each section states what the design stage will
produce and which open id blocks it. No endpoint shape, column type, status code or table beyond
the sources is asserted here.

## Purpose

Turn the model into a design that can be implemented: which paths exist, how the scope filter is
applied so a query cannot escape it, how the 404 rule is enforced, and how the typed error contract
is produced. The stack is fixed by ADR 0008 — .NET 10 minimal API, EF Core 10, SQL Server 2022 in
Docker — and ADR 0011 leaves sign-in set up but not connected.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns none of the ten.**
`architecture.md` §Endpoints this architecture carries fixes the ten paths and adds none, and no
path among them serves employees or customers — whether the design adds any is SRS OQ-35 / GR-066.

| Endpoint | Owning bolt |
|---|---|
| `POST /leads` | 002-leads-and-lifecycle |
| `PATCH /leads/{id}/stage` | 002-leads-and-lifecycle |
| `POST /leave-requests` | 003-shifts-roster-leave-attendance |
| `POST /leave-requests/{id}/approve` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-in` | 003-shifts-roster-leave-attendance |
| `POST /attendance/check-out` | 003-shifts-roster-leave-attendance |
| `GET /roster?week=` | 003-shifts-roster-leave-attendance |
| `POST /roster-entries` | 003-shifts-roster-leave-attendance |
| `GET /targets/me` | 005-reports-and-targets |
| `GET /reports/leads?month=` | 005-reports-and-targets |

No version prefix on any of them. The design stage will say what this bolt adds instead, if
anything, and will state the answer as a question for a human rather than pick a path.

## Data Access

The stage will design the reads and writes against `employees` and `customers` with the scope filter
in the data-access layer, so no query can be written outside it. Column types, keys, indexes and
constraints are GR-054. The migration is EF Core 10 against SQL Server 2022 — ADR 0008 — and the
seed must produce the four roles, 5 salespeople of whom 2 are senior, and 6 operators.

Blocked on: GR-014 (what defines a team, so a manager's scope can be drawn), GR-013 (whether the
owner sees every record).

## Transactions

The stage will state the transaction boundary for each write. This bolt holds no lock — the
`SERIALIZABLE` assignment transaction is bolt 004's (ADR 0010) — so the design must say plainly that
each write here is a single ordinary transaction, and must not introduce a second implementation of
anything bolt 004 owns.

## The Clock

Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002. This bolt does no working-day
arithmetic, so the injected clock matters only in that no code may call `DateTime.UtcNow` directly.
Blocked on: GR-027 (whether the display zone is Dhaka, and whether shift times are wall-clock or
UTC instants).

## Error Contract

The typed body every later bolt and the Angular front end consume: `{"errors":[{field,code,message}]}`.
The stage will say how a 422 names the bad field, and how the 404 for a record outside scope is
produced so its body cannot differ from the 404 for a record that does not exist. A caller who is
not signed in answers 401 — but **not yet**: ADR 0011 keeps every route open until the connecting
commit lands.

Blocked on: GR-012 (which actions each role may take), GR-079 (the page size for a list that can
grow).

## Open Questions Blocking This Stage

- **GR-012 / SRS OQ-25** — which actions each of the four roles may take is not enumerated anywhere,
  so the route checks cannot be written.
- **GR-013 / SRS OQ-26** — whether the owner sees every record or is scoped like everyone else.
- **GR-014 / BRD OQ-27** — what defines a manager's team; the manager-scoped boundary cannot be drawn.
- **GR-015 / SRS OQ-23** — whether an out-of-scope record answers 404 or 403; ADR 0003 decides 404
  and the register still records the question.
- **GR-023 / SRS OQ-28** — what makes a salesperson senior; `employees.seniority`'s values are not
  enumerated.
- **GR-054** — every column type, key, index, nullability and constraint.
- **GR-066 / SRS OQ-35** — whether the design adds endpoints for employees and customers at all.
- **GR-079 / SRS OQ-30** — the page size, its default and its maximum for the employee list.
- **SRS OQ-06** — the authentication mechanism and the shape of the session or token, and the
  hashing algorithm and password policy.
- **BRD OQ-37** — what a customer's history contains.
