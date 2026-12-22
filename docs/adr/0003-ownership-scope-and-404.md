# ADR 0003 — Each user sees only their own records; a manager only their team's; anyone else's answer is 404

**Status:** Decided

**Read when:** writing a query that returns leads, customers, leave, attendance or targets, or writing the authorization check on any route.

## Context

The system holds five kinds of records that belong to a person: leads, customers, leave requests, attendance records
and targets. The module rules set a scope for every project in the module, and the brief's lead-assignment rule makes
scope matter for correctness: a salesperson who can read another salesperson's lead list can see how many open leads
each colleague has, which is the very number requirement 9 compares.

## Source

- `instructions.md` §Every HR and CRM project, item 3: "Each user sees only their own records, and a manager only their
  team's. Anyone else's answer 404."
- Brief requirement 9, for the eligibility comparison the scope protects.
- `instructions.md` §Build, item 7: "each role allowed only its own actions, and every route checked on the server."

## Decision

**Each user sees only their own records. A manager sees only their team's records. A request for anyone else's record is
answered 404.**

The 404 answer is a module-wide rule and is not a team choice. It applies to every route, and the check runs on the
server.

## Consequences

- Every list query and every single-record query filters by the caller.
- A manager's scope is bounded by their team; it is not global.
- An unauthorized read and a nonexistent record answer the same way, so a response does not reveal that a record exists.
- SRS-063, SRS-064 and SRS-087 depend on this record.

## Left open

**The 404-versus-403 question is not settled by this record.** The module rules state 404 for someone else's record in
§Every HR and CRM project item 3, and separately list 403 among the valid answers in §Build item 8. Both statements are
in the same paper. The brief does not reconcile them, and no human ruling exists.

Open, pending that ruling:

- Whether a record that exists but belongs to another user answers 404 or 403.
- Whether the answer differs by route, by role, or by kind of record.

Recorded in the SRS as OQ-23. This record does not choose between them.

Also open: which actions each of the four roles may take (SRS OQ-25), and whether the `owner` role is subject to this
scope or sees everything (SRS OQ-26).
