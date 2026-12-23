---
id: ddd-01-domain-model
bolt: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T09:59:41Z'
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

## Pass 2: stories 006 and 007, the five stages and the lost reason

**Sources:** SRS-003 (exactly one stage at a time, from the five), SRS-047
(`PATCH /leads/{id}/stage`), brief requirement 3, the ERD's `leads.stage` and
`leads.first_contacted_at`, ADR 0002, ADR 0003, ADR 0011.

**This is the first pass with an HTTP endpoint.** `PATCH /leads/{id}/stage` is one of the brief's
ten, so story 004's 404 can be proved over HTTP for the first time.

### Value Object: Stage

- **Exactly five values**, spelled as the brief spells them: `new`, `contacted`, `quotation`, `won`,
  `lost`. Compared exactly, so `Contacted` is not a stage. That's the same rule as roles.
- Anything else → 422 naming `stage`, and the lead is unchanged (AC6.4).
- No epic adds a sixth (`epics.md` §1), and the guard refuses one.

### Changes to the Lead entity

| Attribute | Rule | Source |
|---|---|---|
| **Stage** | Required, one of the five. **A new lead starts at `new`** | SRS-003; ERD; the brief lists `new` first |
| **First contacted at** | A UTC instant. **Set by the first move to `contacted`, never overwritten** | AC6.5; ERD "needed by requirement 4"; ADR 0002 |

### Behaviour: MoveTo(stage, now)

1. Check the stage is one of the five (AC6.4).
2. Set the stage.
3. If the new stage is `contacted` and *first contacted at* is empty, record `now` (AC6.5).
4. The time comes from the injected clock, never wall-clock now (ADR 0002; the guard).

### Who may move a lead

- **The lead's owner, through the scope rule** (pass 1). "Its owner" in AC6.1–AC6.3 is exactly
  `VisibleTo`. Anyone else gets the identical 404 (AC4.1, AC4.2), now over HTTP.
- **A sales manager moving another person's lead:** GR-021. Fails closed under the base rule, as in
  pass 1.

### Invariants

1. A lead holds **exactly one** stage, always one of the five (AC6.6, SRS-003). That's one
   non-null column with a check constraint, so two stages can't be represented at all.
2. A refused move changes nothing: not the stage, not *first contacted at* (AC6.4).
3. *First contacted at* is written once. A later return to `contacted` doesn't move it.

### Open, and how this model treats each

| Question | Model, until ruled | Gap |
|---|---|---|
| **Which moves are legal?** Backwards (quotation → contacted), out of `won` or `lost`, skipping `contacted` | **Any of the five to any of the five.** Restricting would invent a rule. AC6.1–AC6.3 only show forward moves | GR-087 |
| A lead moved new → quotation, **skipping `contacted`** | *First contacted at* stays empty, and the speed report has no figure for that lead | GR-087, GR-071 |
| A move to the stage it already has | Succeeds, changes nothing | GR-087 |
| Which stages count as **open** | Not needed by this story; unit 004 reads it | GR-035 |
| A sales manager moving another's lead | Fails closed: 404 | GR-021 |

### Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Stage** | One of the five | Not a status. No "status" word for leads in code |
| **Move** | Changing a lead's stage | Not a reassignment. Changing the owner is story 008 and bolt 004 |
| **First contacted at** | The moment of the first move to `contacted` | Not when the lead was created or assigned. GR-071 owns how the speed is measured |

### Story 007, added at the model checkpoint (Kashfia, 2026-12-23)

Built in this pass so that no commit lets a lead become `lost` without a reason.

**Sources:** SRS-004, SRS-069 (`instructions.md` §Every HR and CRM project item 6), the ERD's
`leads.lost_reason`, "required only when stage is lost".

- **Lost reason:** free text, Unicode. No vocabulary, list or length is named anywhere, so none is
  invented. Blank or whitespace counts as missing.
- **MoveTo(stage, reason, now)** gains one check: a move to `lost` with no reason → 422 naming
  `reason`, nothing changed (AC7.2). A move to any other stage needs no reason (AC7.4).
- **Invariant 4:** a lead in `lost` always carries a reason (SRS-004).
- **Reading a lost lead returns its reason** (AC7.3).

| Question | Model, until ruled | Why |
|---|---|---|
| A lead **leaves** `lost` (allowed while GR-087 is open) | **The reason is cleared** | A lead that isn't lost shouldn't show a lost reason. No history of stage changes is named, so the old reason isn't kept |
| A reason is sent with a move to another stage | **Ignored, not stored**, and the move succeeds | AC7.4 says the move succeeds. Refusing would invent a rule; storing would give a non-lost lead a reason |
| A lost lead is moved to `lost` again with a new reason | The reason is replaced | The latest reason is the one in force |

### Story Coverage (pass 2)

| Criterion | Covered by | Status |
|---|---|---|
| AC6.1 new → contacted | MoveTo, scope | Build |
| AC6.2 contacted → quotation | MoveTo | Build |
| AC6.3 quotation → won | MoveTo | Build |
| AC6.4 a stage outside the five → 422, unchanged | Stage, invariant 2 | Build |
| AC6.5 first contacted moment recorded | MoveTo step 3, invariant 3 | Build |
| AC6.6 exactly one stage | Invariant 1 | Build |
| AC7.1 lost with a reason | MoveTo | Build |
| AC7.2 lost without a reason → 422, unchanged | MoveTo, invariant 2 | Build |
| AC7.3 a lost lead returns its reason | Read | Build |
| AC7.4 another stage needs no reason | MoveTo | Build |
| AC4.1, AC4.2 over HTTP | The endpoint, through `GetVisibleAsync` | Build |

**Blocked on:** GR-021, GR-035, GR-071, GR-087. None of them blocks a criterion of story 006 or 007.

## Later passes (stories 008–009)

These carry forward from the plan:

- **Story 008:** every ownership change appends a `lead_owner_history` row, `changed_at` in UTC, read
  back in order. Bolt 004 chooses the next owner; this bolt writes the row. Its columns are ERD open
  question 15 / SRS OQ-38.
- **Story 009:** a Bangla name round-trips through saving, searching and printing (MR-4).
- **`POST /leads`:** when bolt 004's assignment exists. GR-016 (who may create a lead) still open.

**Blocked on:** GR-013, GR-014, GR-016, GR-018, GR-035, GR-046, GR-047, GR-067, GR-087.
