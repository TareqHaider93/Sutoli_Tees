# Request flow — the lead assignment sequence — Sutoli_Tees

BMAD agent: Architect

Source of truth: `project-2-sutoli-tees.md` (requirements 9, 10 and 11, and the tech-spec key checks),
`instructions.md` (§Plan before code item 5, §Build items 8 and 10, §Every HR and CRM project items 1, 2, 3, 5, 6),
`docs/adr/0004-lead-assignment-inside-a-lock.md` and `docs/adr/0010-serializable-assignment-lock.md`.

## Why this file exists

`instructions.md` §Plan before code item 5 requires three diagrams in `inception/application-design/`: the architecture
diagram, the ERD, and **"a request-flow sequence diagram for the project's key rule, from the user's click to the
database and the notification."** `architecture.md`, `erd.md` and `uml.md` were written first; `uml.md` draws the
assignment rule as a `flowchart TD` decision, which is not a request flow. This file is that third diagram, and the
project's key rule is requirement 9: **a new lead is assigned inside a lock, so two leads at the same moment never
break the fewest-open rule and every open lead has exactly one owner.**

`uml.md` §4 remains the decision flowchart. This file shows the same rule as a **sequence over time**, with the
`SERIALIZABLE` boundary that [ADR 0010](../../../docs/adr/0010-serializable-assignment-lock.md) ruled.

## The sequence

Participants are named by role, as in `architecture.md` — the technology is in the ADRs, not in the diagram. The
notations are fixed by the ADRs and are therefore **not** `PENDING`: `SERIALIZABLE` (ADR 0010), `404` rather than `403`
for a record outside scope (ADR 0003), `409` on deadlock (ADR 0010), UTC storage with Dhaka judging (ADR 0002).

```mermaid
sequenceDiagram
    autonumber
    actor Staff as Staff member<br/>(role PENDING, GR-016)
    participant Browser as Browser<br/>(front end)
    participant API as API<br/>POST /leads
    participant Service as Assignment service
    participant DB as Database<br/>SERIALIZABLE transaction
    participant Notice as In-app notice<br/>(mechanism PENDING, GR-053)

    Staff->>Browser: Enter the lead — customer, quantity, sizes, colours, deadline
    Browser->>API: POST /leads (no token — sign-in is not connected, ADR 0011)

    alt The input is invalid
        API-->>Browser: 422 naming the bad fields (§Build item 8)
        Browser-->>Staff: Show the error next to each named field
    else The lead is for another person's scope
        API-->>Browser: 404 — never 403 (§Every HR and CRM item 3)
        Browser-->>Staff: "This lead does not exist"
    end

    API->>Service: Assign the new lead
    Note over Service,DB: BEGIN TRANSACTION at SERIALIZABLE (ADR 0010).<br/>One unit of work: read eligibility, count, rank, write owner, write history.

    Service->>DB: Read eligibility — rostered for the current shift,<br/>checked in, not on approved leave (req 9, req 10)
    DB-->>Service: The candidates, and each one's open-lead count

    alt Quantity is 100 pieces or more
        Service->>Service: Keep only senior salespeople (req 9 — 2 of the 5 are senior)
    else Quantity is under 100
        Service->>Service: Keep every eligible salesperson
    end

    alt At least one candidate remains
        Service->>Service: Fewest open leads wins;<br/>on a tie, the longest wait since the last lead (req 9)
        Service->>DB: Write the owner on the lead
        Service->>DB: Write a lead_owner_history row (§Build item 11)
        Note over Service,DB: COMMIT — releases the locks
        Service->>Notice: Tell the salesperson they have a new lead (req 9)
        Notice-->>Browser: Notice — mechanism PENDING (GR-053)
        Browser-->>Staff: The lead shows its owner and its next follow-up date
    else Nobody eligible is checked in
        Service->>DB: Leave the lead with no owner, waiting (req 10)
        Note over Service,DB: COMMIT — releases the locks
        Service->>Notice: Tell the sales manager the lead is waiting (req 10)
        Notice-->>Browser: Notice — mechanism PENDING (GR-053)
        Browser-->>Staff: The lead shows as waiting, with no owner
        Note over Staff,Notice: Released at the next check-in, POST /attendance/check-in (req 10),<br/>through this same assignment path and the same lock.
    end

    opt SQL Server chooses this transaction as a deadlock victim (error 1205)
        Service-->>API: Rolled back — nothing was written
        API-->>Browser: 409 — the caller may retry (ADR 0010, §Build item 8)
    end
```

## Why the transaction boundary sits where it does

[ADR 0010](../../../docs/adr/0010-serializable-assignment-lock.md) rules that the transaction covers the whole decision
as one unit of work — read eligibility, count open leads, rank, write the owner, write the history row — and **nothing
else**. The diagram draws that boundary deliberately:

- **The notice is written after the commit, not inside the transaction.** An in-app notice that fails must never roll
  back an assignment that has already succeeded. A lead with an owner and no notice is recoverable; a notice with no lead
  is not.
- **No HTTP call and no unrelated query happens inside it.** SQL Server's range locks can escalate and deadlock when two
  writers touch overlapping ranges, so the body stays short and touches only the rows it ranks.
- **The three callers use this one path.** `POST /leads` (req 9), the per-minute job moving a lead past its 2-working-hour
  deadline (req 11), and the check-in that releases a waiting lead (req 10) all take the same lock and run the same
  ranking. There is no second implementation of the fewest-open rule to drift.

## The second caller — the per-minute job

Requirement 11 needs the same assignment path from a background job rather than a request. It is drawn separately
because it starts at the clock, not at a click, and because its trigger is still a ruling.

```mermaid
sequenceDiagram
    autonumber
    participant Job as Per-minute job<br/>(trigger PENDING, GR-009)
    participant Service as Assignment service
    participant DB as Database<br/>SERIALIZABLE transaction
    participant Notice as In-app notice<br/>(mechanism PENDING, GR-053)
    actor Manager as Sales manager

    Job->>DB: Find leads past their deadline — 2 working hours,<br/>counting only shift hours on working days, judged in Dhaka (req 11, ADR 0001, ADR 0002)
    DB-->>Job: The stale leads

    loop For each stale lead
        Job->>Service: Reassign this lead to the next eligible salesperson
        Note over Service,DB: BEGIN TRANSACTION at SERIALIZABLE — the same lock, the same path as POST /leads.
        Service->>DB: Read eligibility, count open leads, rank — excluding the current owner
        DB-->>Service: The candidates
        Service->>DB: Write the new owner on the lead
        Service->>DB: Write a lead_owner_history row
        Note over Service,DB: COMMIT
        Service->>Notice: Tell the manager the lead moved (req 11)
        Notice-->>Manager: Notice — mechanism PENDING (GR-053)
    end
```

The worked example from requirement 11 is the clock's test: a lead arriving **21:30 Thursday is due 11:30 Sunday**,
because Friday and Saturday are the weekend and only shift hours on working days count.

## What this diagram does not decide

Every row below is a value no source supplies, so it is marked `PENDING` on the diagram rather than drawn as if it were
known. The ids are the ones already used in `uml.md` §"What these diagrams do not decide" and in
`aidlc-docs/gap-register.md`.

| Item | Status | Where it bites in this sequence |
|---|---|---|
| Which role may create a lead — the brief never says. | PENDING (GR-016) | The first arrow. Every route is open while sign-in is not connected ([ADR 0011](../../../docs/adr/0011-auth-deferred.md)), so nothing is enforced yet. |
| The notice mechanism — storage, delivery, read state, whether it is pulled, polled or pushed. | PENDING (GR-053) | Both `Notice` arrows. Requirements 9, 10 and 11 all end in a notice, so this blocks the tail of every path. |
| What "next eligible salesperson" means when the next candidate is also unavailable — skip forward, or return the lead to the waiting pool. | PENDING (GR-037) | The per-minute job's ranking step. |
| Whether the 2-working-hour clock starts at lead creation or at assignment. | PENDING (GR-036) | The job's first query — what "past its deadline" means. |
| Whether the 2-hour reassignment repeats indefinitely or stops after some number of moves. | PENDING (GR-038) | The `loop` above has no exit condition, because none is stated. |
| Which status code when nobody eligible is checked in. | PENDING (GR-049) | The `else` branch's HTTP answer. The diagram shows the lead waiting and the manager told; it does not show a status code. |
| What "open lead" means for the fewest-open count — every stage except won and lost, or a narrower set. | PENDING | The count that the whole ranking depends on. |
| The tie-break's exact timestamp — last assignment, or last lead closed. | PENDING | The tie-break step. |
| Whether the whole assignment runs before or after the lead row is written. | PENDING | The order of the first `INSERT` against the transaction. |
| Whether the shift times are Dhaka wall-clock or UTC instants. | PENDING (GR-027) | Every timestamp in both diagrams, including the 21:30 Thursday → 11:30 Sunday example. |
| Whether a waiting lead is retried on every check-in or only on the next one that produces an eligible candidate. | PENDING | The check-in release note. |
| The per-minute job's scheduling mechanism, and whether the worker is its own container. | PENDING (GR-009, GR-008) | The second diagram's first participant. [ADR 0010](../../../docs/adr/0010-serializable-assignment-lock.md) fixes the job's transaction, not what triggers it. |

## Traceability

| This file's step | Requirement | Story | QA checkpoints |
|---|---|---|---|
| A new lead is assigned to an eligible salesperson | brief req 9 | `aidlc-docs/stories/015-a-new-lead-goes-only-to-an-eligible-salesperson.md` | QA-77 … QA-83 |
| A lead of 100 pieces or more goes only to a senior salesperson | brief req 9 | `016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson.md` | QA-84 … QA-88 |
| Fewest open leads wins; the longest wait breaks the tie | brief req 9 | `017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie.md` | QA-89 … QA-95 |
| The lead waits, the manager is told, and it is given out | brief req 10 | `018-the-lead-waits-the-manager-is-told-and-it-is-given-out.md` | QA-96 … QA-102 |
| Two leads at the same moment never break the fewest-open rule | brief tech specs, key checks | `019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule.md` | QA-103 … QA-108 — **must run against SQL Server**, see below |
| The 2-working-hour clock counts shift hours on working days | brief req 11 | `020-the-two-working-hour-clock-counts-shift-hours-on-working-days.md` | QA-109 … QA-116 |
| The per-minute job moves a lead past its deadline | brief req 11 | `021-the-per-minute-job-moves-a-lead-past-its-deadline.md` | QA-117 … QA-124 |
| Every ownership change is kept in history | `instructions.md` §Build item 11 | `008-every-ownership-change-is-kept-in-history.md` | QA-37 … QA-41 |

**Story 019 cannot be proved on SQLite.** SQLite serialises writes at the file level, so a concurrency test on SQLite
passes whether or not the isolation level is raised — it would pass with no lock at all. The test must run against real
SQL Server, and it must fail when the isolation level is dropped.
[ADR 0010](../../../docs/adr/0010-serializable-assignment-lock.md) records this; `src/tests/SutoliTees.Api.Tests/`
carries a `SqlServerApiFactory` for exactly these tests and a `SqliteApiFactory` for the fast CRUD majority.
