# ADR 0013 — The role-to-action matrix

**Status:** Decided

**Read when:** adding an endpoint, writing a route's authorization check, writing an API test, or wiring sign-in.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-012**, **GR-016**, **GR-017** and **GR-020**.

## Context

`instructions.md` §Build item 7 requires that each role is "allowed only its own actions, and every route checked on
the server". The brief names four roles and ten endpoints and gives no matrix. Without one, no route check can be
written: four developers would each invent a permission set, and the four would disagree.

Four gap rows sat behind it: **GR-012** (the matrix itself), **GR-016** (who may create a lead), **GR-017** (who
approves leave), and **GR-020** (who may read the roster).

## Source

- Brief, tech specs, roles: "owner, sales manager, salesperson, operator".
- Brief, tech specs, key endpoints: the ten paths this matrix covers.
- `instructions.md` §Build item 7: sign-in for every role, each role allowed only its own actions, every route
  checked on the server.
- `aidlc-docs/personas.md` §5–§8: each persona's "What they must never be able to do" table.
- `aidlc-docs/inception/application-design/use-cases.md` §Actors: each actor's "Can" and "Cannot" columns.
- Requirement 9: a new lead goes only to a salesperson who is rostered, checked in and not on approved leave.
- Requirement 12: each salesperson has a monthly target on their employee record.

## How this matrix was built

Twenty-two cells are stated by a source: `personas.md` §5–§8 and `use-cases.md` §Actors say directly that a
salesperson moves a lead's stage on their own leads, that an operator has no sales access at all, that a salesperson
and an operator request leave and check in and out, that a salesperson cannot approve leave, that a salesperson and
an operator cannot edit the roster, that the owner adds roster entries, and that the owner and the manager read the
report and the roster.

**The other eighteen cells are not stated anywhere.** They were put to a human as eighteen separate use cases, each
naming who would call the endpoint and why, and **all eighteen were approved by a human ruling on 2026-12-23**. They
are this record's ruling, not a source's statement. Where a cell below reads `allow` with no source, that is the
ruling speaking.

## Decision

**`allow`** — the role may call the endpoint. **The scope rule still applies**: ADR 0003 and ADR 0012 decide which
records the call may see. `allow` is a permission to call, not a permission to see everything.

**`allow (own …)`** — the role may call the endpoint, and the scope filter narrows it to the records named.

**`deny`** — the role may not call the endpoint at all.

| Endpoint | owner | sales manager | salesperson | operator |
|---|---|---|---|---|
| `POST /leads` | allow | allow | allow | deny |
| `PATCH /leads/{id}/stage` | allow | allow (own team) | allow (own leads) | deny |
| `POST /leave-requests` | allow | allow | allow | allow |
| `POST /leave-requests/{id}/approve` | allow | allow (own team, not their own) | deny | deny |
| `POST /attendance/check-in` | allow | allow | allow | allow |
| `POST /attendance/check-out` | allow | allow | allow | allow |
| `GET /roster` | allow | allow | allow (own entries) | allow (own entries) |
| `POST /roster-entries` | allow | allow | deny | deny |
| `GET /targets/me` | deny | allow (own record) | allow (own record) | deny |
| `GET /reports/leads` | allow | allow (own team) | deny | deny |

### The cells that carry a reason

- **An operator is denied every lead, report and target path.** `personas.md` §7: "Have any sales access — no leads,
  no customers, no reports, no targets". Requirement 12 puts a target on a salesperson's record, not an operator's.
- **A salesperson and an operator may read only their own roster entries.** GR-020 asked whether they may read the
  whole roster. The ruling is the narrower reading: a person sees their own shift, and another person's entry answers
  404. `personas.md` §7 records the operator's pain as having no way to see their own roster.
- **The owner is denied `GET /targets/me`.** Requirement 12 puts the target on a *salesperson's* record, so the owner
  has none and the endpoint would answer 404 for them.
- **A salesperson is denied `GET /reports/leads`.** Requirement 4's per-salesperson report is read by the owner and
  the manager. `personas.md` §6 lists what a salesperson can do and the report is not among it.
- **A sales manager may not approve their own leave.** Ruled. Note that `personas.md` §7 records "approve their own
  leave" as *not stated in the brief* — so this exclusion is the human's ruling, not a source's statement.
- **Creating a lead does not make the creator its owner.** Requirement 9 decides who receives a lead. The three roles
  allowed to create one are not thereby allowed to keep it.

## Consequences

- **Every one of the ten endpoints now has a checkable permission set.** A route check is writable without inventing
  anything.
- **`POST /leads` is allowed to three roles**, which means the assignment rule in requirement 9 runs on leads created
  by an owner or a manager as well as by a salesperson. That is the point of the rule, and it is now explicit.
- **`GET /roster` is narrower than it looks.** Two of the four roles see only their own entries, so the roster view
  must render a partial week for them. The front end's roster surface already asks the server for a week; the server
  decides how much of it the caller may see.
- **A denied call answers 403.** Ruled by [ADR 0018](0018-status-codes-leave-and-attendance.md); see "Left open".
- **This matrix covers the ten endpoints the brief names.** It does not cover the sign-in route, which
  [ADR 0014](0014-sign-in-connected.md) leaves open.

## Left open

- **What status code a denied call answers** — **closed.** A role that may not call a route at all answers **403**; a
  record outside the caller's scope answers **404**; a caller with no credential answers **401**.
  [ADR 0018](0018-status-codes-leave-and-attendance.md), GR-015.
- **Whether a sales manager may move a lead's stage for a lead outside their team** — the matrix says `own team`, and
  the team is ADR 0012's `manager` column. What a manager sees for a lead with no owner is not stated.
  [ADR 0017](0017-the-assignment-engine.md) now creates ownerless leads as a normal state — a lead waiting because nobody
  is eligible — so this question is no longer hypothetical.
- **GR-018** — **closed.** Four leave states are stored and only `approve` has a route.
  [ADR 0018](0018-status-codes-leave-and-attendance.md).
- **GR-021** — whether a sales manager may move a lead's stage at all, or only read it. The matrix rules `allow
  (own team)`; GR-021 asked the same question and is closed by this record.
