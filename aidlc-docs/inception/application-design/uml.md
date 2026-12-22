# UML — state and decision diagrams — Sutoli_Tees

BMAD agent: Architect

Source of truth: `project-2-sutoli-tees.md` (requirements 3, 6, 7, 9, 10, 11 and the tech-spec table) and `instructions.md` (§Every HR and CRM project items 1, 2, 5, 6).

Four diagrams: lead lifecycle, leave request lifecycle, attendance, and the lead assignment decision. Each uses only names the brief supplies. Where a transition depends on something the brief leaves open, the label says `PENDING` and the item is listed at the end.

## 1. Lead lifecycle

Stages are exactly the five req 3 names: new, contacted, quotation, won, lost. `new` is the start state and `won` / `lost` are terminal.

```mermaid
stateDiagram-v2
    direction LR

    state "new" as new
    state "contacted" as contacted
    state "quotation" as quotation
    state "won" as won
    state "lost" as lost
    state "Waiting for an eligible salesperson" as waiting

    [*] --> new : POST /leads
    new --> contacted : PATCH /leads/{id}/stage
    contacted --> quotation : PATCH /leads/{id}/stage
    quotation --> won : PATCH /leads/{id}/stage
    new --> lost : PATCH /leads/{id}/stage, reason required
    contacted --> lost : PATCH /leads/{id}/stage, reason required
    quotation --> lost : PATCH /leads/{id}/stage, reason required
    won --> [*]
    lost --> [*]

    new --> waiting : nobody eligible is checked in, requirement 10
    waiting --> new : given out at the next check-in, POST /attendance/check-in
```

Two annotations on the diagram above, stated here because they are rules rather than states:

- **Req 11 reassignment is a transition on the owner, not on the stage.** When a lead is not moved to `contacted` within 2 working hours, the **per-minute background job** moves it to the next eligible salesperson and tells the manager. The stage stays `new` the whole time — the diagram below draws the owner, not the stage. The clock counts only shift hours on working days, judged in Dhaka time (UTC+6): a lead arriving 21:30 on a Thursday is due 11:30 on Sunday.

```mermaid
stateDiagram-v2
    direction LR

    state "Owned by salesperson A" as ownA
    state "Owned by salesperson B, next eligible" as ownB
    state "PENDING — what happens on a second expiry is undecided" as ownNext

    [*] --> ownA : assigned by the rule in diagram 4
    ownA --> ownB : 2 working hours pass with no move to contacted, triggered by the per-minute job, requirement 11, manager is told
    ownB --> ownNext : PENDING — see the open-items table below
```

- **The second transition names a state that does not exist yet, on purpose.** Requirement 11 says a stale lead moves to the next eligible salesperson. It does not say whether that repeats indefinitely or stops after some number of moves, and no human decision record settles it — the open-items table below lists it as PENDING. `ownNext` is deliberately undefined: it is the placeholder for whichever answer lands, not a ruling.

- **A lost lead carries a reason** (req 3). Every transition into `lost` requires one. `instructions.md` §Every HR and CRM item 6 repeats it, and adds that every open lead has one owner and a next follow-up date.

## 2. Leave request lifecycle

`instructions.md` §Every HR and CRM item 5 is the governing rule: **only approved leave makes a person absent; pending, refused and cancelled never do.** The diagram annotates that on every state.

```mermaid
stateDiagram-v2
    direction LR

    state "pending, person is NOT absent" as pending
    state "approved, person IS absent" as approved
    state "refused, person is NOT absent" as refused
    state "cancelled, person is NOT absent" as cancelled

    [*] --> pending : POST /leave-requests
    pending --> approved : POST /leave-requests/{id}/approve
    pending --> refused : PENDING, no endpoint named in the brief
    pending --> cancelled : PENDING, who may cancel and by which endpoint is not stated
    approved --> [*]
    refused --> [*]
    cancelled --> [*]
```

- Leave is **counted in working days** (req 6); Friday and Saturday are the weekend (§Every HR and CRM item 1).
- A person on approved leave is refused a roster entry (req 8). A person with pending, refused or cancelled leave is not.
- `POST /leave-requests/{id}/approve` is the only leave endpoint the brief names. The refuse and cancel transitions are therefore drawn but marked **PENDING** — the endpoints are not invented here.

## 3. Attendance

Req 7 gives check-in and check-out. Req 10 adds the rule that makes this diagram matter: **a salesperson who has checked out counts as away, even if their shift has not ended.**

```mermaid
stateDiagram-v2
    direction LR

    state "Not checked in, not eligible for a lead" as notin
    state "Checked in, eligible for a lead if rostered, not on approved leave, and senior enough" as checkedin
    state "Checked out, away even if the shift has not ended" as away

    [*] --> notin
    notin --> checkedin : POST /attendance/check-in
    checkedin --> away : POST /attendance/check-out
    away --> notin : shift ends
    checkedin --> notin : shift ends
```

- Only the `checked in` state can receive a lead, and only if the other two eligibility conditions also hold (rostered for the current shift, not on approved leave) — see diagram 4.
- Req 10 also says a waiting lead **is given out at the next check-in**. The `notin --> checkedin` transition is therefore the trigger that releases a waiting lead.
- Whether `away --> out` happens automatically at shift end or is a derived state is **PENDING**; no endpoint is named for it.

## 4. Lead assignment decision — the project's key rule

Req 9 and 10. **The whole decision runs inside a lock** (tech-spec key checks: "a lead is assigned inside a lock, so two leads at the same moment never break the fewest-open rule; one owner per open lead").

```mermaid
flowchart TD
    start(["POST /leads<br/>the lead arrives"]) --> lock{"Take the assignment lock<br/>tech spec key checks"}
    lock -->|"lock taken"| qty{"Is quantity 100 pieces or more?"}
    lock -.->|"lock already held by another lead, PENDING: wait or reject"| busy["Second lead waits for the lock"]

    qty -->|"yes, senior only"| senior{"Any salesperson who is rostered for the current shift, checked in, not on approved leave, AND senior?"}
    qty -->|"no, any salesperson"| any{"Any salesperson who is rostered for the current shift, checked in, and not on approved leave?"}

    senior -->|"none"| wait
    any -->|"none"| wait
    senior -->|"one or more"| fewest
    any -->|"one or more"| fewest

    fewest{"Among the candidates, who has the fewest open leads?"} -->|"one person"| chosen
    fewest -->|"tie"| tiebreak{"Who has waited longest since their last lead?"}
    tiebreak --> chosen

    chosen["Owner is set on the lead<br/>a lead_owner_history row is written"] --> notice["In-app notice to the salesperson<br/>requirement 9"]
    notice --> release(["Release the lock"])
    release --> done(["Lead has one owner"])

    wait["Lead waits, no owner yet"] --> mgr["In-app notice to the sales manager<br/>requirement 10"]
    mgr --> release2(["Release the lock"])
    release2 --> hold(["Lead is given out at the next check-in<br/>POST /attendance/check-in"])
```

Annotations that belong to this rule and cannot be drawn as nodes:

- **Eligibility is three conditions together** (req 9): rostered for the current shift, checked in, not on approved leave. A checked-out salesperson is away even mid-shift (req 10) and is never a fallback.
- **Seniority is a filter, not a preference**: 100 pieces or more goes *only* to a senior salesperson (req 9). Two of the five sales staff are senior.
- **Order of the two ranking rules** (req 9): fewest open leads first; on a tie, longest wait since last lead.
- **The lock wraps the whole decision**, so two leads arriving at the same moment cannot both pick the same fewest-open salesperson. "One owner per open lead" is the invariant it protects.
- **The per-minute job reuses this same rule** when it moves a lead past its 2-hour deadline (req 11), including the lock.

## What these diagrams do not decide

| Item | Status |
|---|---|
| The concurrency-token shape for the lock — database row lock, advisory lock, application mutex or queue. | PENDING |
| The notice mechanism — how an in-app notice reaches the browser: pull on load, poll, or a pushed channel. | PENDING |
| The status code when assignment fails, and when a record is out of scope. §Every HR and CRM item 3 fixes 404 for another person's record; nothing else is fixed. | PENDING |
| The roster week boundary — which day the week starts on, given Friday and Saturday are the weekend. | PENDING |
| The month boundary for `GET /reports/leads?month=` and for the monthly target. | PENDING |
| What "next eligible" means when the next candidate is also unavailable — skip forward, or return the lead to the waiting pool. | PENDING |
| Whether the 2-working-hour clock starts at lead creation or at assignment (req 11). | PENDING |
| Whether the 2-hour reassignment repeats indefinitely, or the lead stops after some number of moves. | PENDING |
| Who may refuse or cancel a leave request, and through which endpoint — the brief names only `POST /leave-requests/{id}/approve`. | PENDING |
| Whether `away --> out` at shift end is an automatic transition or a derived state. | PENDING |
| What "open lead" means for the fewest-open count — every stage except won and lost, or a narrower set. | PENDING |
| Whether a waiting lead is retried on every check-in or only on the next one that produces an eligible candidate. | PENDING |
| The tie-break's exact timestamp — last assignment or last lead closed. | PENDING |
| Whether the whole assignment runs before or after the lead row is written. | PENDING |
