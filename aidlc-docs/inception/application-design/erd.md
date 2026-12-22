# Entity relationship diagram — Sutoli_Tees

BMAD agent: Architect

Source of truth: `project-2-sutoli-tees.md` (requirements 1–12 and the tech-spec table) and `instructions.md` (§Every HR and CRM project).

## Reading this diagram

- Every table below is one of the **10 main tables** the brief's tech-spec table names. No table has been added.
- Every attribute below is named by the brief or by `instructions.md`.
- **The leading token on each attribute is `pending_type`, not a type.** Mermaid's `erDiagram` grammar requires a token before every attribute name, so a placeholder is written to satisfy the parser. It carries no meaning: **no column type is decided anywhere in this document.** Every real type is an open question.
- No key, index, nullability or constraint is drawn. `PK`, `FK`, `UK`, `NOT NULL`, `UNIQUE`, `DEFAULT` and every other constraint marker are **deliberately absent**, because the brief does not state one.
- `~` marks an attribute whose **shape** the brief leaves open. Each is listed in the open-question table.

## ERD

```mermaid
erDiagram
    customers ||--o{ leads : "has"
    employees ||--o{ leads : "owns"
    leads ||--o{ lead_owner_history : "is recorded in"
    employees ||--o{ lead_owner_history : "appears in"
    shifts ||--o{ roster_entries : "is named by"
    employees ||--o{ roster_entries : "is rostered in"
    employees ||--o{ leave_requests : "requests"
    employees ||--o{ attendance : "records"
    employees ||--o{ targets : "carries"
    employees ||--o{ notifications : "receives"

    customers {
        pending_type name "~Bangla and English, both accepted"
    }

    leads {
        pending_type stage "new, contacted, quotation, won, lost"
        pending_type lost_reason "required only when stage is lost"
        pending_type quantity "pieces"
        pending_type sizes "~shape not stated in the brief"
        pending_type colours "~shape not stated in the brief"
        pending_type deadline "~date or date-time not stated"
        pending_type next_follow_up_date "instructions.md Every HR and CRM item 6"
        pending_type first_contacted_at "needed by requirement 4"
        pending_type value "~amount in BDT, not stated in the brief"
    }

    lead_owner_history {
        pending_type changed_at "~stored in UTC, shown in Dhaka time"
    }

    employees {
        pending_type name "~Bangla and English, both accepted"
        pending_type role "owner, sales manager, salesperson, operator"
        pending_type seniority "~senior or not; values not enumerated"
        pending_type login "hashed password, sign-in for every role"
    }

    shifts {
        pending_type name "~10:00-16:00 and 16:00-22:00"
    }

    roster_entries {
        pending_type day "~a date or a weekday; not stated"
    }

    leave_requests {
        pending_type status "pending, approved, refused, cancelled"
        pending_type working_days "~counted in working days"
    }

    attendance {
        pending_type checked_in_at "~stored in UTC"
        pending_type checked_out_at "~absent until check-out"
    }

    targets {
        pending_type month "~boundary not stated"
        pending_type amount "~BDT, never a float"
    }

    notifications {
        pending_type in_app_notice "in-app only, no other channel"
        pending_type read_at "~not stated in the brief"
    }
```

## Relationships and where each one comes from

| Relationship | Cardinality | Source |
|---|---|---|
| `customers` — `leads` | one customer, many leads | Req 1, "Customers, with their history" |
| `employees` — `leads` | one owner per lead | Tech spec key checks, "one owner per open lead"; req 9 |
| `leads` — `lead_owner_history` | one lead, many ownership rows | Req 9 and 11 move a lead to another person; `instructions.md` §Build item 11 keeps a history of key changes |
| `employees` — `lead_owner_history` | the person on each side of a change | Same |
| `shifts` — `roster_entries` | one shift, many entries | Req 8, two shifts |
| `employees` — `roster_entries` | one employee, many entries | Req 8, "who works which day and shift" |
| `employees` — `leave_requests` | one employee, many requests | Req 6 |
| `employees` — `attendance` | one employee, many records | Req 7 |
| `employees` — `targets` | target sits on the employee record | Req 12 |
| `employees` — `notifications` | notice goes to a person | Req 9, 10, 11 |

## Attribute sources

| Table | Attribute | Source |
|---|---|---|
| `customers` | name | Req 1; `instructions.md` §Every HR and CRM item 4 |
| `leads` | stage | Req 3 |
| `leads` | lost_reason | Req 3, "A lost one has a reason" |
| `leads` | quantity | Req 2; req 9 thresholds it at 100 pieces |
| `leads` | sizes | Req 2 |
| `leads` | colours | Req 2 |
| `leads` | deadline | Req 2 |
| `leads` | next_follow_up_date | `instructions.md` §Every HR and CRM item 6 |
| `leads` | first_contacted_at | Req 4, "how fast each lead was first contacted" |
| `leads` | value | Req 12 needs won revenue; §Every HR and CRM item 7 puts money in BDT |
| `lead_owner_history` | changed_at | `instructions.md` §Build item 11 |
| `employees` | name | Req 5 |
| `employees` | role | Req 5 and the tech-spec role list |
| `employees` | seniority | Req 5 and 9 |
| `employees` | login | Req 5, "with their role, seniority and login" |
| `shifts` | name | Req 8, the two shifts |
| `roster_entries` | day | Req 8 |
| `leave_requests` | status | Req 6 plus `instructions.md` §Every HR and CRM item 5 |
| `leave_requests` | working_days | Req 6, "counted in working days" |
| `attendance` | checked_in_at | Req 7 |
| `attendance` | checked_out_at | Req 7 and 10 |
| `targets` | month | Req 12, "monthly target" |
| `targets` | amount | Req 12; §Every HR and CRM item 7 |
| `notifications` | in_app_notice | Req 9, 10, 11, all three say "in-app notice" |
| `notifications` | read_at | Not stated — listed as an open question, not drawn |

## Open questions about the model

Each needs a human answer before the SRS is written. None is decided here.

| # | Question | Why it matters |
|---|---|---|
| 1 | What is the shape of `leads.sizes` and `leads.colours`? One free-text field each, or a list of size-colour pairs with a count per pair? | Req 2 says "mixed sizes and colours" for orders of 100–500 pieces. A single text blob cannot be validated on the server (§Build item 8). |
| 2 | Does the 2-working-hour clock (req 11) start at lead creation or at assignment? | It changes when a lead is due, so it changes what the per-minute job must store. |
| 3 | Does a lead have a **next owner** column, or is the "next eligible salesperson" computed each time? | Req 11 says the lead "goes to the next eligible salesperson"; the brief does not say whether the next person is chosen now or at the moment of the move. |
| 4 | What exactly is the "wait since last lead" timestamp (req 9 tie-break) — last assignment time, or last lead closed time? | The tie-break depends on it. |
| 5 | Is the 100-piece threshold applied to `leads.quantity` as a whole, or to a per-size total? | Req 9 says "a lead of 100 pieces or more". |
| 6 | Is `targets` one row per employee per month, or one row per employee holding the current month? | Req 12 says "monthly target"; the table shape follows from the answer. |
| 7 | What is the format and default of `GET /roster?week=` and `GET /reports/leads?month=`? | The brief gives the endpoints with a parameter but no value format. |
| 8 | Does `roster_entries` store a calendar date or a weekday plus week? | It decides whether the roster is repeatable across weeks. |
| 9 | What is the month boundary for the report and for the target — Dhaka calendar month, per §Every HR and CRM item 2? | Req 4 and 12 both depend on it. |
| 10 | What is the week boundary for the roster — does it start on Sunday, given Friday and Saturday are the weekend? | Req 8 and the roster view both depend on it. |
| 11 | Where does the won-revenue amount live — on `leads` as a value, or on a separate line? | Req 12 needs a BDT figure; the brief names no money column. |
| 12 | Does a customer record need anything beyond a name to make "their history" (req 1) useful? | Req 1 asks for history; no other customer field is named. |
| 13 | Does `notifications` need a read or seen state? | Req 9, 10, 11 name only "an in-app notice". |
| 14 | What does "open lead" mean for the fewest-open count (req 9) — every stage except won and lost? | The brief names the count but not the definition. |
| 15 | Does `lead_owner_history` also need to record the reason for a move, and which of the two parties (from, to)? | §Build item 11 says "who moved an order"; the brief does not name the columns. |
| 16 | Is there a "team" link on `employees` so a sales manager can be scoped to "their team"? | §Every HR and CRM item 3 requires manager-scoped access; no team table or column is named. |

## What this diagram does not decide

- **No stack.** No database engine, no ORM, no migration tool.
- **No column types, keys, indexes or constraints.** Every `PK`/`FK`/`NOT NULL`/`UNIQUE` is left out because the brief does not state one.
- **No status code.** Nothing here fixes 404 against 403 for an out-of-scope record; §Every HR and CRM item 3 says 404.
- **No added table.** Nothing beyond the 10 named tables appears. If the design later needs one — for example a team link, see open question 16 — that is a **proposal needing human confirmation**, to be argued in the SRS, never a decision taken here.
- **No seed data volumes.** §Build item 4 asks for invented seed data; the row counts are not set here.
