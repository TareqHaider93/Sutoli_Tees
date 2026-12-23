---
id: ddd-01-domain-model
bolt: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T09:42:43Z'
---

# Domain model — bolt 002-leads-and-lifecycle

The ERD names tables and attributes only, and states no type, key or constraint. GR-054 owns the
column design, so every column choice below is a proposal for this checkpoint.

## Pass 1: story 005, with story 004's scope

**Scope:** story 005 (the lead's fields), and story 004's scope rule and 404 (bolt 001 pass 3's
approved model), built into the lead's repository.

**Built at domain and repository level, with no endpoint**, as story 001 was. `POST /leads` must
run bolt 004's assignment (SRS-046), which doesn't exist yet. `PATCH /leads/{id}/stage` is story
006. The guard refuses `GET /leads/{id}`, which isn't one of the brief's ten endpoints (GR-066).

**Accepted exception:** bolt 002 requires bolt 001, which is not complete. Recorded in both units'
construction logs.

### Rulings this pass rests on (Kashfia, 2026-12-23)

| Gap | Ruling |
|---|---|
| GR-055 / SRS OQ-34: shape of sizes and colours | **Free text, one required field each.** The server checks that each is present, not what it says |
| GR-031 / SRS OQ-36: deadline type | **A calendar date, judged in Asia/Dhaka** (ADR 0002). Not a timestamp |
| GR-079 / SRS OQ-30: page size | **Default 20, maximum 100** |

### Bounded Context

**Sales (leads).** It uses **Access** (bolt 001) for `Caller` and the scope rule, and **Customers**
(bolt 001 pass 2) for the customer a lead names. Assignment, the open-lead count and its lock are
bolt 004's context, not this one's.

### Entity: Lead

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| Identity | The lead's key | A `Guid`, like the employee and the customer | Pass 1 convention |
| Customer | The customer who asked | **Required**, and must be a stored customer | AC5.1 "naming a customer"; ERD `customers ||--o{ leads` |
| Record owner | The employee the lead currently belongs to | **Required**: one owner per open lead | ERD `employees ||--o{ leads`; AGENTS.md; ADR 0003 |
| Quantity | Pieces asked for | **Required** (AC5.3). A whole number. No bound | SRS-002; GR-046 open |
| Sizes | The sizes asked for, as written | **Required**, free text, Unicode | SRS-002; GR-055 ruling |
| Colours | The colours asked for, as written | **Required**, free text, Unicode | SRS-002; GR-055 ruling |
| Deadline | The date the client wants the order by | **Required** (AC5.4). A date, judged in Dhaka | SRS-002; GR-031 ruling |

**Factory:** `Lead.Create(customer, owner, quantity, sizes, colours, deadline)` is the only way to
make a lead. It answers 422, **naming every missing field in one answer** (SRS-089: "naming the bad
fields"), and nothing is stored.

**Not in this pass:**

| Attribute | Why not |
|---|---|
| `stage`, `lost_reason`, `first_contacted_at` | Stories 006 and 007. They arrive with a migration |
| `next_follow_up_date` (AC5.5) | `Blocked: SRS OQ-08` / GR-067: meaning, setter and default not stated |
| `value` | GR-018 / GR-056 / GR-057: where the amount lives and its type |

### The scope rule, applied to leads (story 004)

From bolt 001 pass 3's approved model:

- **Caller:** built from a stored employee. The role comes from the record, never from the client.
- **The lead's record owner is what scope reads.** A lead is visible to its current owner.
- **The base rule applies to every role** until GR-013 and GR-014 are ruled: own records only,
  failing closed.
- **Missing and not yours are the same *nothing*.** One place turns that into the 404.

### Invariants

1. A lead always has a customer, an owner, a quantity, sizes, colours and a deadline (AC5.1, AC5.3,
   AC5.4).
2. A rejected lead stores nothing (AC5.3, AC5.4).
3. Sizes, colours and the deadline read back exactly as saved: no trimming, casing or normalising
   (AC5.2). Free text keeps Bangla, so it needs a Unicode column. Story 009 covers names.
4. The deadline is a date. A date is never compared with a timestamp without first converting the
   timestamp to Dhaka time (GR-031 ruling, ADR 0002).
5. Lookup and list are both filtered by the scope rule (AC4.1, AC4.2, AC4.4).
6. A list page holds at most 100 leads, and 20 when no size is asked for (GR-079 ruling).

### Repository Interface: LeadRepository

- **Add(lead):** stores a lead that passed the factory.
- **FindVisible(identity, caller):** the lead, or *nothing* if it's missing or out of scope.
- **ListVisible(caller, page, page size):** only visible leads, one page. **The order is not
  ruled** (GR-079 asks about the default sort as well). Proposed here: earliest deadline first,
  then identity, so pages are stable.

### Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Lead** | A customer's enquiry for T-shirts, owned by one employee | Not an order. The brief's "order" is a won lead's outcome, and no table is named for it |
| **Record owner** | The employee a lead currently belongs to | **Not the `owner` role** (bolt 001 pass 3) |
| **Deadline** | The client's date for the order | Not the 2-working-hour lead deadline of requirement 11. That's a time limit for first contact, owned by bolt 004 |
| **Quantity** | Pieces in the enquiry, as a whole | Not a per-size count (GR-047 is open on how the 100-piece threshold reads it) |

### Story Coverage (pass 1)

| Criterion | Covered by | Status |
|---|---|---|
| AC5.1 stored with all four | Factory, Add, invariant 1 | Built **without** the creator check: `Blocked: SRS OQ-40` / GR-016 stays open |
| AC5.2 read back exactly | Add, FindVisible, invariant 3 | Built |
| AC5.3 no quantity → 422 naming quantity | Factory, invariant 2 | Built |
| AC5.4 no deadline → 422 naming deadline | Factory, invariant 2 | Built |
| AC5.5 next follow-up date | — | 🚫 `Blocked: SRS OQ-08` |
| AC4.1 another person's lead → 404 | FindVisible, scope rule | Built at repository level. The HTTP 404 arrives with story 006's PATCH |
| AC4.2 identical answer for a missing lead | FindVisible, one not-found place | Built at repository level |
| AC4.4 a list holds only one's own leads | ListVisible | Built |
| AC4.3, AC4.5 | — | 🚫 GR-014, GR-013 |

## Later passes (stories 006–009)

These carry forward from the plan:

- **Story 006:** the five stages `new`, `contacted`, `quotation`, `won`, `lost`. A lead holds exactly
  one. The first move to `contacted` records `first_contacted_at` (requirement 4). Legal transitions
  are GR-087, and which stages count as open is GR-035.
- **Story 007:** `lost` requires a reason, and no other stage does. Without one: 422 naming the
  reason field, stage unchanged.
- **Story 008:** every ownership change appends a `lead_owner_history` row, `changed_at` in UTC, read
  back in order. Bolt 004 chooses the next owner; this bolt writes the row. Its columns are ERD open
  question 15 / SRS OQ-38.
- **Story 009:** a Bangla name round-trips through saving, searching and printing (MR-4).
- **`POST /leads`:** when bolt 004's assignment exists. GR-016 (who may create a lead) still open.

**Blocked on:** GR-013, GR-014, GR-016, GR-018, GR-035, GR-046, GR-047, GR-067, GR-087.
