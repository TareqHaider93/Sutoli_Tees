# Use cases — Sutoli_Tees

BMAD agent: UX Designer

Source of truth: `project-2-sutoli-tees.md` (requirements 1–12 and the tech-spec table) and `instructions.md` (§Every HR and CRM project items 3, 4, 5, 6, 7; §Code and Git item 6; §Build items 7, 8, 9).

Mermaid has no use-case diagram type, so the use cases are drawn as a `flowchart` with an **actor column** on the left and a **system-boundary subgraph** on the right. A dotted edge means the brief does not say who may do it.

## Use-case diagram

```mermaid
flowchart TB
    subgraph actors["Actors"]
        direction TB
        A1["Owner"]
        A2["Sales manager"]
        A3["Salesperson<br/>5 on staff, 2 of them senior"]
        A4["Operator<br/>6 print operators"]
        A5["Customer<br/>external actor, does not touch the system"]
    end

    subgraph boundary["System boundary: the Sutoli_Tees app"]
        direction TB
        UC1["Create a lead<br/>POST /leads"]
        UC2["Assign the lead inside a lock<br/>requirement 9"]
        UC3["Move a lead stage<br/>PATCH /leads/{id}/stage"]
        UC4["Record the reason a lead was lost<br/>requirement 3"]
        UC5["Read won, open and lost per salesperson<br/>GET /reports/leads?month="]
        UC6["Read the lead list<br/>paged, sortable, filterable"]
        UC7["Edit quantity, sizes, colours and deadline<br/>requirement 2"]
        UC8["Request leave<br/>POST /leave-requests"]
        UC9["Approve leave<br/>POST /leave-requests/{id}/approve"]
        UC10["Check in<br/>POST /attendance/check-in"]
        UC11["Check out<br/>POST /attendance/check-out"]
        UC12["Read the weekly roster<br/>GET /roster?week="]
        UC13["Add a roster entry<br/>POST /roster-entries"]
        UC14["Read own won revenue against target<br/>GET /targets/me"]
        UC15["Read the in-app notices<br/>requirements 9, 10, 11"]
        UC16["Sign in<br/>hashed password, every route checked on the server"]
        UC17["Keep customer history<br/>requirement 1"]
    end

    A1 --> UC5
    A1 --> UC12
    A1 --> UC13
    A1 --> UC15
    A1 --> UC16
    A1 --> UC17
    A1 -.->|"PENDING: approver not named in the brief"| UC9
    A1 -.->|"PENDING: lead creator not named in the brief"| UC1

    A2 --> UC6
    A2 --> UC5
    A2 --> UC3
    A2 --> UC4
    A2 --> UC12
    A2 --> UC15
    A2 --> UC16
    A2 -.->|"PENDING: approver not named in the brief"| UC9

    A3 --> UC6
    A3 --> UC3
    A3 --> UC4
    A3 --> UC7
    A3 --> UC8
    A3 --> UC10
    A3 --> UC11
    A3 --> UC14
    A3 --> UC15
    A3 --> UC16
    A3 -.->|"PENDING: may a salesperson read the whole roster?"| UC12

    A4 --> UC8
    A4 --> UC10
    A4 --> UC11
    A4 --> UC15
    A4 --> UC16
    A4 -.->|"PENDING: may an operator read the roster?"| UC12

    UC1 --> UC2
    UC2 --> UC15
```

Notes on the diagram:

- **The customer has no edge.** Req 1 puts customers in the data model; no requirement gives them a screen, a login or an endpoint. They are an external actor only.
- **`UC1` and `UC9` are dotted because the brief does not name the role.** Req 6 says "Leave requests and approval" without saying who approves; req 9 says a new lead "goes only to a salesperson" without saying who creates it.
- **Operators have no sales edge at all.** Req 9 restricts lead assignment to salespeople, and the roles list separates operator from salesperson.

## Actors

| Actor | Can | Cannot |
|---|---|---|
| **Owner** | Read the per-salesperson report; read and add roster entries; read in-app notices; keep customer history; sign in. | Cannot be given a lead — req 9 sends leads only to a salesperson. Cannot see a lead's assignment bypass the lock. |
| **Sales manager** | Read the lead list and the report for **their team only**; move a lead stage and record a lost reason for their team; read the roster; read their own in-app notices (req 10 and 11 tell the manager). | Cannot see another manager's team — the answer is 404, not 403 (§Every HR and CRM item 3). Cannot receive a lead by the assignment rule. Cannot see a lead of 100+ pieces routed to a non-senior salesperson — the rule forbids it. |
| **Salesperson** (5 on staff, 2 senior) | Read and work **their own** leads only; move a lead stage; record a lost reason; edit quantity, sizes, colours and deadline; request leave; check in and check out; read own won revenue against target (`GET /targets/me`); read their own in-app notices. | Cannot see another salesperson's leads — 404. Cannot see a lead of 100 pieces or more unless senior (req 9). Cannot approve their own or anyone's leave through `POST /leave-requests/{id}/approve`. Cannot edit the roster. Cannot be assigned a lead while rostered off, checked out, or on approved leave — and a checked-out salesperson counts as away even mid-shift (req 10). |
| **Operator** (6 print operators) | Request leave; check in and check out; read their own in-app notices; sign in. | **No sales access at all** — no lead list, no lead detail, no quotation editor, no report, no target view. Cannot be assigned a lead (req 9). Cannot approve leave. Cannot edit the roster. Cannot see another operator's records — 404. |
| **Customer** (external) | Nothing in the system. Their record exists so their history can be kept (req 1). | Does not sign in, has no screen, no endpoint and no notice. No requirement gives them any access. |

## The six surfaces

Every surface must state all four states. **Permission-denied is not optional** — a user must never see another person's record (§Every HR and CRM item 3).

### 1. Lead list — req 4

| State | What the person sees |
|---|---|
| Empty | A real label such as "No leads yet" with the create action. No filler text. |
| Loading | A visible loading state that keeps the page layout stable and stays keyboard-reachable. |
| Error | A clear message naming what failed, from the server's own error — never a stack trace. Retry is available from the keyboard. |
| Permission-denied | **Another person's lead is not shown and not revealed.** The answer is 404, so the screen shows the same not-found state as a record that does not exist. A salesperson sees only their own leads; a manager sees only their team's. |

### 2. Lead detail — req 3

| State | What the person sees |
|---|---|
| Empty | "This lead does not exist" — the same text used for a record the person may not see. |
| Loading | A loading state for the stage, the owner and the history. |
| Error | The server's clear error, including a 422 naming the bad field. |
| Permission-denied | 404 for anyone outside the record's scope. The screen must not hint that the lead exists, nor name its owner. |

### 3. Quotation and lead editor — req 2

| State | What the person sees |
|---|---|
| Empty | Empty quantity, sizes, colours and deadline fields with real labels. |
| Loading | A disabled save control with a visible working state, focus preserved. |
| Error | Field-level errors from the server's 422, each naming the bad field, shown next to that field and readable by a screen reader. |
| Permission-denied | An operator, or a salesperson who does not own the lead, gets 404 — not a disabled form. The server checks the route, not only the UI. |

### 4. Roster view — req 8

| State | What the person sees |
|---|---|
| Empty | "No one is rostered this week" with the week selector still usable. |
| Loading | A loading state per day and shift cell. |
| Error | A clear message; the refusals are errors, not warnings — a person on approved leave and a person in two shifts at the same time are both refused. |
| Permission-denied | A person outside the allowed scope gets 404. Whether a salesperson or an operator may read the whole roster is **PENDING**; until it is decided, the server enforces the narrower reading. |

### 5. Check-in and check-out — req 7

| State | What the person sees |
|---|---|
| Empty | Before any check-in today: "Not checked in" with the check-in action. |
| Loading | A working state on the button; focus stays on it. |
| Error | A clear message, including the 409 case if the person is already checked in — never a crash. |
| Permission-denied | The person can only check themselves in and out. Another person's attendance record is 404. |

### 6. Target view — req 12

| State | What the person sees |
|---|---|
| Empty | "No target set for this month" — the target lives on the employee record, so it may be unset. |
| Loading | A loading state for the target and for the won revenue. |
| Error | A clear message; money is never rendered as a float, always in taka with its sign. |
| Permission-denied | `GET /targets/me` reads only the caller's own target. Another person's target is 404. A salesperson never sees a colleague's revenue. |

## Screen rules that apply to every surface

From `instructions.md` §Code and Git item 6: real labels, one style, readable on a phone, usable with the keyboard. No filler text, no random gradients, no emoji as icons. From §Every HR and CRM item 4: names, letters and searches work in Bangla as well as English, from saving to printing. From §Build item 9: lists that can grow are paged and sortable or filterable.

## What this does not decide

| Item | Status |
|---|---|
| Which role may create a lead (`POST /leads`) — the brief never says. | PENDING |
| Which role may approve leave (`POST /leave-requests/{id}/approve`) — req 6 says "approval" without naming the approver. | PENDING |
| Who may refuse or cancel a leave request, and through which endpoint. | PENDING |
| Whether a salesperson or an operator may read the whole roster, or only their own entries. | PENDING |
| Whether a sales manager may move a lead's stage, or only read it. | PENDING |
| Whether an owner sees every team or is scoped like a manager. | PENDING |
| Whether the owner may override an assignment, and through which endpoint — the brief names no override endpoint. | PENDING |
| Whether there is a separate customer screen, or customers appear only inside a lead. | PENDING |
| How the in-app notice is surfaced — a badge, a panel, a toast — and whether it is pulled, polled or pushed. | PENDING |
| Pagination sizes, default sort order and default filters for each list. | PENDING |
| Whether the lead list defaults to the current month or to all open leads. | PENDING |
| The exact wording of every label in English and Bangla. | PENDING |
| Whether a screen shows the roster week starting Sunday or another day. | PENDING |
