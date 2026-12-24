# ADR 0018 — Status codes, the leave states, and the check-in rules

**Status:** Decided

**Read when:** writing any error path, the roster and attendance endpoints, the leave lifecycle, or a notice's recipient.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-015, GR-018, GR-019, GR-022, GR-032, GR-034, GR-045** and
**GR-052**. Closes the 404-versus-403 question left open by [ADR 0003](0003-ownership-scope-and-404.md) and the
"denied call has no ruled status code" question left open by [ADR 0013](0013-role-to-action-matrix.md).

## Context

`instructions.md` states 404 for someone else's record in §Every HR and CRM project item 3, and separately lists 401,
403, 404 and 409 as valid answers in §Build item 8. Both are in the same paper, so [ADR 0003](0003-ownership-scope-and-404.md)
declined to choose and [ADR 0013](0013-role-to-action-matrix.md) recorded that a role-denied call has no ruled code at
all. Bolt 001 and bolt 002 built and tested 404 for scope, so the question is now load-bearing in committed code.

Three further questions sat between the brief and bolt 003's tables: which leave states exist and who sets them, whether
an employee may check in off-shift, and with what status a roster entry is refused or a duplicate submission answered.

Two more are not HR at all but block the same code: whether an owner override exists, and how many managers there are.

## Source

- `instructions.md` §Every HR and CRM project item 3: "Each user sees only their own records, and a manager only their
  team's. Anyone else's answer 404."
- `instructions.md` §Every HR and CRM project item 5: "Only approved leave counts. Leave that is pending, refused or
  cancelled never makes a person absent."
- `instructions.md` §Build item 7: "each role allowed only its own actions, and every route checked on the server", with
  the example "a salesperson calling the owner's override endpoint gets 403."
- `instructions.md` §Build item 8: "Check every input on the server and answer with a clear error: 422 naming the bad
  fields, or 401, 403, 404 or 409."
- Brief requirement 8: the roster "refuses a person on approved leave and a person in two shifts at the same time."
- Brief requirement 10 and 11: "the sales manager gets an in-app notice" and "the manager is told".
- Brief, tech specs: roles "owner, sales manager, salesperson, operator"; `POST /leave-requests`,
  `POST /leave-requests/{id}/approve`, `POST /attendance/check-in`, `POST /attendance/check-out`, `POST /roster-entries`.
- [ADR 0003](0003-ownership-scope-and-404.md): the scope rule, and its 404-versus-403 question.
- [ADR 0012](0012-ownership-scope-owner-and-team.md): the owner sees every record; a manager's team is the `manager`
  column, which supports any number of managers.
- [ADR 0013](0013-role-to-action-matrix.md): the role-to-action matrix, and its unruled denied-call code.
- [ADR 0016](0016-time-zones-and-the-calendar.md): shifts are UTC instants; `away → out` is written by the per-minute job
  and by check-out.
- [ADR 0017](0017-the-assignment-engine.md): one shift per person per day; the eligibility query.
- Story 011, AC11.4 and AC11.5: a refused and a cancelled leave request must each leave the person counted as present.

## Decision

### GR-015 — a record outside the caller's scope answers 404

**A record that exists but belongs to another user answers 404, and so does a record that does not exist.** The two are
indistinguishable in status and body.

`instructions.md` §Every HR and CRM project item 3 states this outright for this case. §Build item 8's list of 401, 403,
404 and 409 is the set of codes a server may use, not a ruling that 403 applies here. The specific statement governs.

**This closes ADR 0003's open question, and confirms what bolt 001 and bolt 002 already built and tested.**

### The denied-call code: 403

**A role that may not call a route at all answers 403.** This is the case [ADR 0013](0013-role-to-action-matrix.md) left
unruled: the caller's role is not permitted to call the endpoint, whatever the record.

The two situations are now distinct and both are ruled:

| Situation | Code | Why |
|---|---|---|
| The role may call the route, and the record is outside the caller's scope | **404** | §Every HR and CRM project item 3, and MR-3: a response must not reveal that the record exists |
| The role may not call the route at all | **403** | §Build item 7's own example, "a salesperson calling the owner's override endpoint gets 403" |
| No credential, or an invalid one | **401** | §Build item 8; a caller with no identity has no role to deny |
| The input is bad | **422**, naming the fields | §Build item 8 |
| The submission duplicates something already stored | **409** | see GR-052 below |

403 reveals that a *route* exists, which is public — the brief's own endpoint table is in the README. It never reveals
that a *record* exists, which is what MR-3 protects.

### GR-045 and GR-052 — a refusal is 422, a duplicate is 409

**A roster entry that breaks a rule answers 422, naming the field and the code.** A person on approved leave is 422
naming the employee field with code `on_approved_leave`; a second entry for one person on one day is 422 naming the
employee field with code `already_rostered_that_day`.

**A submission that duplicates something already stored answers 409.** A second check-in when already checked in is 409;
a second identical roster entry is 409.

The two stay distinguishable: 422 means the input could never be valid, 409 means it was valid and the server already
has it. A caller can retry a 409 never, and a 422 never either — but the reason is different and the message says which.

### GR-018 — four leave states are stored; only approve has a route

**`leave_requests.status` carries `pending`, `approved`, `refused` and `cancelled`.** A request is created `pending` by
`POST /leave-requests` and becomes `approved` through `POST /leave-requests/{id}/approve`.

**No endpoint sets `refused` or `cancelled`**, because the brief names none and guard rule 2 refuses a route the brief
does not name. They are values the column allows and the rule reads: only `approved` makes a person absent.

The states exist so that `instructions.md` §Every HR and CRM project item 5 is provable rather than assumed, and so that
AC11.4 and AC11.5 have a state to construct. A two-state model would leave both criteria with nothing to test.

Rejected: two states only, which would make "refused leave never makes a person absent" an untestable claim; and adding
refuse and cancel routes, which the brief does not name.

### GR-034 — a check-in needs a roster entry for a shift that is running now

**`POST /attendance/check-in` requires a roster entry for the caller covering a shift whose UTC interval contains the
moment of the call. Without one it answers 422, naming the employee field with code `not_rostered_now`.**

A missed check-out is closed by the per-minute job at shift end, per [ADR 0016](0016-time-zones-and-the-calendar.md).
**Attendance is never corrected after the fact** — no endpoint exists for it and none is added.

This is what keeps requirement 9 honest: nobody becomes eligible for a lead by checking in at a moment they are not
rostered. The eligibility query and the check-in endpoint read the same roster rows.

### GR-032 — the client's own deadline triggers nothing

**`leads.deadline` is recorded and shown, and nothing fires when it passes.** No job, no notice, no report reads it.

The brief attaches behaviour to exactly one clock — the 2-working-hour contact clock of requirement 11. The client's
deadline is a fact about the order, not a rule. Bolt 002 already stores it as a plain `date`.

### GR-019 — there is no owner override

**No override endpoint and no override rule exist.** Requirements 9, 10 and 11 cannot be bypassed by anyone.

§Build item 7's "the owner's override endpoint" is an illustration inside a *For example* line, not a requirement, and
the brief names no override endpoint. The owner is outside the ownership scope
([ADR 0012](0012-ownership-scope-owner-and-team.md)) — they see every record — but that is a scope decision, not a
permission to break the assignment rule.

### GR-022 — one owner, and any number of sales managers

**There is exactly one `owner` role holder. There may be any number of `sales manager` role holders.**

**"The sales manager" of requirements 10 and 11 means every employee holding the `sales manager` role**, and a notice
addressed to the manager is addressed to all of them.

[ADR 0012](0012-ownership-scope-owner-and-team.md)'s nullable `manager` column already supports several managers, so
this ruling asks for no schema change. It decides the recipient: a notice has no single reader when two managers exist,
so it goes to both.

## Consequences

- **Every error path in the API now has a ruled code.** 401, 403, 404, 409 and 422 are each assigned to a named
  situation, and no endpoint has to choose.
- **Bolt 001 and bolt 002 need no change.** They built 404 for scope, which this record confirms. The 403 path is new
  and arrives with the connecting commit of [ADR 0014](0014-sign-in-connected.md), because until sign-in connects there
  is no role to deny.
- **The 401 path returns to the API tests** with the connecting commit, per `instructions.md` §Test item 3.
- **`leave_requests.status` is a four-value column with one writer.** A refused or cancelled request can only be created
  by a test fixture or a hand-written SQL insert, which is exactly what AC11.4 and AC11.5 need.
- **A notice's recipient is a role, not a person.** `notifications` must be addressed to a set, and **GR-053** — the
  notice mechanism — must say how a row addresses several recipients. This record makes that requirement sharper without
  answering it.
- **The roster's second refusal is now 422 with a code, not 409.** A person already rostered that day is a rule
  violation; a byte-identical resubmission of the same entry is a duplicate.
- **`GET /roster` scope and `POST /roster-entries` scope now differ by code.** Reading another person's entry answers 404
  ([ADR 0013](0013-role-to-action-matrix.md)); adding one for a person outside your scope answers 403 if your role may
  not call the route at all, and 404 if it may but the person is outside your team.

## Left open

- **GR-053** — the in-app notice mechanism. This record rules who is told and which code a denied call answers; it says
  nothing about how a notice is stored, delivered, surfaced or read, and GR-022's several managers make the recipient a
  set.
- **GR-009** — the scheduling mechanism for the per-minute job, which GR-034's missed-check-out rule depends on.
- **Whether a refused or cancelled leave may ever be reached through the API.** The states exist and no route sets them.
  A future ruling may add the routes, which would need guard rule 2 changed at its source; this record does not
  anticipate it.
- **Whether `POST /roster-entries` may be called for a person outside the caller's team.** ADR 0013 rules the roles that
  may call it; ADR 0012 rules what a manager may see. Which record a manager's roster write targets is not stated.
