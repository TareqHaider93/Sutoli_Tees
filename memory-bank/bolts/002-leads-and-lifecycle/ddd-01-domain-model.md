---
id: ddd-01-domain-model
bolt: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T13:43:19Z'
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

## Pass 3: story 008, the ownership history

**Sources:** SRS-038 (`lead_owner_history` holds who owned a lead and when it changed), SRS-097
(key changes are kept in a history, `instructions.md` §Build item 11), the ERD's
`lead_owner_history.changed_at`, "stored in UTC, shown in Dhaka time", and its "one lead, many
ownership rows". ADR 0002, ADR 0003, ADR 0004, ADR 0010.

**No endpoint, as in pass 1.** The brief names no path that changes an owner or reads the history
(GR-066). Owners change through bolt 004's assignment (`POST /leads`) and the per-minute job (story
021). **This bolt writes the row; bolt 004 decides who the owner is.** The mechanism is built at
domain and repository level, as `LeadRepository.AddAsync` was in pass 1, so bolt 004 calls it
rather than writing a second one.

### Entity: Ownership change (one row of `lead_owner_history`)

| Attribute | Meaning | Source |
|---|---|---|
| Lead | The lead whose owner changed | ERD: one lead, many rows |
| **New owner** | The employee the lead went to | AC8.1 "naming … the new owner" |
| Changed at | The moment of the change, **in UTC** | AC8.4; ERD; ADR 0002 |
| Order | Breaks a tie between two changes in the same instant | AC8.3 |

**Only the new owner is recorded.** AC8.1 names the lead, the new owner and the moment. The previous
owner is the new owner of the row before, so "from" can always be read without storing it. **Whether
to record from, to or both is GR-061 and stays open.** This is the smallest reading that meets AC8.1
and AC8.2. A "from" column can be added if GR-061 is ruled that way.

**Not recorded:** the reason (AC8.5, `Blocked: SRS OQ-38` / GR-061), and who made the change (no
source names it for this table, and the job has no person).

### Lead is the aggregate root

- **The lead owns its history.** Nothing writes a history row except the lead, so the owner and the
  history can't disagree.
- **`Lead.Create(…, owner, now)`** records the first row: the first assignment (AC8.1). `Create`
  gains a `now`.
- **`Lead.AssignTo(newOwner, now)`** sets the record owner and appends a row (AC8.2).
- **Assigning to the current owner is not a change:** no row, nothing moves.
- Both are written by the same `SaveChanges`, so they sit inside whatever transaction the caller
  opens. For assignment that's bolt 004's `SERIALIZABLE` transaction (ADR 0004, ADR 0010).

### Invariants

1. Every lead has at least one history row, and the last one names its current owner.
2. Rows are only ever added, never changed or removed: "keeps every owner it has had" (AC8.2).
3. `changed_at` is stored in UTC whatever offset the time arrives in (AC8.4).
4. History reads back in the order the changes happened: by `changed_at`, then by the order written
   (AC8.3).

### Reading the history (AC8.3)

- **GetHistory(lead, caller):** the rows in order, **if the caller can see the lead**, otherwise the
  same 404 as every other lead lookup. "A person within scope" is the lead's scope (ADR 0003).
- **So a previous owner can't read the history of a lead taken from them.** That follows from bolt
  001 pass 3's ruling that scope reads the current owner.

### Open, and how this model treats each

| Question | Model, until ruled | Gap |
|---|---|---|
| From, to, or both | **To only**; from is the previous row | GR-061 |
| A reason on each row | Not stored. AC8.5 stays blocked | GR-061 / SRS OQ-38 |
| A lead with **no owner yet** (nobody eligible, AGENTS.md "the lead waits") | Not modelled. Pass 1 made the owner required; bolt 004 changes that when it builds the waiting lead | GR-049, bolt 004 |
| Which other changes keep a history, and for how long | Only ownership, kept for ever | GR-062 |

### Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Ownership change** | A lead going to a different employee | Not a stage move (story 006) |
| **Assign** | Give a lead to an employee, recording the change | Not the assignment *decision* (eligibility, fewest open): that's bolt 004 |
| **History** | A lead's ownership changes, oldest first | Not an audit of every field. GR-062 |

### Story Coverage (pass 3)

| Criterion | Covered by | Status |
|---|---|---|
| AC8.1 assignment writes a row (lead, new owner, moment) | `Create`, invariant 1 | Build |
| AC8.2 a move writes a further row | `AssignTo`, invariant 2 | Build |
| AC8.3 rows read back in order, within scope | GetHistory, invariant 4 | Build at repository level. No endpoint (GR-066) |
| AC8.4 the moment is stored in UTC | invariant 3 | Build |
| AC8.5 the reason is present | — | 🚫 `Blocked: SRS OQ-38` / GR-061 |

**Blocked on:** GR-049, GR-061, GR-062, GR-066.

## Pass 4: story 009, Bangla from saving to searching

**Sources:** SRS-065 (names, letters and searches work in Bangla as well as English, from saving to
printing), MR-4, SRS-092 and SRS-093 (search is a filter on a paged list), ADR 0003, the ERD's
`customers.name` "Bangla and English, both accepted".

**No endpoint.** The brief names no customer route (GR-066), so the search is built at repository
level, like the lead list in pass 1.

### Criterion by criterion

| Criterion | What it needs | Model |
|---|---|---|
| **AC9.1** a Bangla customer name round-trips | Already proven | **Story 003's `a_customer_name_is_read_back_exactly_as_saved` (AC3.4) is exactly this test**, on SQL Server. It gains an `// AC9.1` label. No second test (AGENTS.md: the fewest tests) |
| **AC9.2** a Bangla lost reason round-trips | `lost_reason` is `nvarchar` (pass 2) | One SQL Server test. Only SQL Server can tell `nvarchar` from `varchar` |
| **AC9.3** part of a Bangla name finds the customer | A customer search | Built, see below |
| **AC9.4** part of an English name finds the customer | The same search | Built |
| **AC9.5** a Bangla name prints unchanged | A printing path | 🚫 `Blocked: SRS OQ-29` / GR-068: what "printing" covers isn't stated |

### Customer search

- **SearchCustomers(text, caller, page):** customers whose name **contains** the text, one page at
  a time (the shared `PageQuery`).
- **"Part of that name"** is a substring, anywhere in the name.
- **Matching is exact for Bangla. For English, case is ignored** (`dhaka` finds `Dhaka Garments`).
  Proposed here: no source says whether case matters, and a person typing a client's name doesn't
  expect it to. **Confirmed at the model checkpoint (Kashfia, 2026-12-23).**
- **No cross-script matching.** A Bangla query doesn't find an English name. That's
  `SRS OQ-29` / GR-068, open.
- **A blank search text** is refused with a 422 naming the search field. A search for nothing isn't
  a search; the plain customer list is a different question (GR-066).

### The risk this story exists to catch

**SQL Server's default collation can make a Bangla search match everything.** Older SQL collations
give many Indic characters no sorting weight, so they're ignored when comparing, and
`name LIKE N'%ঢাকা%'` can match every row. The model therefore requires:

1. **AC9.3 is proven on SQL Server**, not only on SQLite, which compares by code point and would
   hide the fault.
2. **The test includes a customer that must not match.** A test that only checks "found" passes
   even when everything is found.

The fix, if the default fails, is a column collation chosen at design: a design decision, not a
model one.

### Who may search which customers

**ADR 0003 lists customers among the records that belong to a person, but `customers` has no owner
column** (raised in bolt 001 pass 2). AC9.3 and AC9.4 say "a person within scope".

**Ruled at the model checkpoint (Kashfia, 2026-12-23): option A, through leads.** The options were:

| Option | Rule | Consequence |
|---|---|---|
| **A. Through leads** | A person sees a customer when they own at least one of that customer's leads | No new column. Matches ADR 0003 and the lead scope. A customer with no lead is seen by nobody, which doesn't arise while customers come in with leads |
| B. Everyone sees every customer | No scope | Contradicts ADR 0003's list |
| C. An owner column on `customers` | Its own owner | A new column no source names, and a second owner to keep in step with the leads' |

### Invariants

1. A search result holds only customers within the caller's scope (ADR 0003).
2. A Bangla query finds only names that contain it, never every name.
3. Text is matched as stored: no trimming, normalising or transliteration.

### Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Search** | Find customers whose name contains the text | Not cross-script (GR-068). Not a list of every customer |
| **Printing** | Undefined | GR-068. Nothing in this pass prints |

### Story Coverage (pass 4)

| Criterion | Covered by | Status |
|---|---|---|
| AC9.1 | Story 003's AC3.4 test, relabelled | Proven already (SQL Server) |
| AC9.2 | A new round-trip test | Build (SQL Server) |
| AC9.3 | SearchCustomers, invariant 2 | Build |
| AC9.4 | SearchCustomers | Build |
| AC9.5 | — | 🚫 `Blocked: SRS OQ-29` |

**Blocked on:** GR-066 (no customer endpoint), GR-068
(cross-script search and printing).

## Pass 5: reconciliation of the 2026-12-23 rulings (model stage, documentation only)

**No source code was read, analysed or modified in this pass, and no story file was edited.** It
records, for the criteria that carried a `Blocked:` marker, the gap row answered on 2026-12-23 and
the ADR that closes it, and flags the statements earlier passes made that a ruling now supersedes.

### The blocked criteria, now unblocked by ruling

| Criterion | Was blocked on | Gap row answered 2026-12-23 | Closed by | What the model now states |
|---|---|---|---|---|
| **AC5.1** who may create a lead | SRS OQ-40 | **GR-016** | ADR 0013 | `POST /leads` is allowed to `owner`, `sales manager` and `salesperson`; an `operator` is denied (403, ADR 0018). Creating a lead does not make the creator its owner — the assignment decision stays bolt 004's |
| **AC5.1** shape of `sizes` and `colours` | SRS OQ-34 | **GR-055** (ruled in pass 1) | Recorded in this model, pass 1 | Free text, one required field each, `nvarchar`; the server checks presence only |
| **AC5.5** next follow-up date | SRS OQ-08 | **GR-067** | ADR 0020 | `leads.next_follow_up_date` is a nullable calendar date, set by the salesperson. Not required at creation and no default. When it passes with the lead still open, a manager notice is written (GR-053, one row per sales manager) — checked by the per-minute job, once per lead-date pair |
| **AC8.5** reason on a history row | SRS OQ-38 | **GR-061** | ADR 0020 | `lead_owner_history` stores the new owner and the moment only — no reason column and no previous-owner column. Pass 3's "to only" reading is confirmed; there is no field for AC8.5's reason |
| **AC9.5** a Bangla name prints unchanged | SRS OQ-29 | **GR-068** | ADR 0021 | Every free-text field accepts Bangla and English; search matches case-insensitively with the collation bolt 002 already uses; printing is the browser's print of a page — no server-side document is generated. GR-069: the interface is English only for now |

### Statements in earlier passes that a ruling supersedes

| Earlier statement | Ruling | Now |
|---|---|---|
| Pass 1: `value` not modelled; the money question cited as GR-018 | **GR-056** (ADR 0019). GR-018 is the leave-states row; the money question is GR-056 | `leads.amount` is nullable while the lead is open and must be present before the stage becomes `won`; a move to `won` with no amount is 422 naming `amount`. A `lost` lead carries no amount requirement. Type `decimal(18,2)` (GR-057), sign `৳` (GR-058) |
| Pass 1: base scope rule, own records only, failing closed, "until GR-013 and GR-014 are ruled" | **GR-013, GR-014** — ADR 0012 | The `owner` role sees every record; a manager's team is every employee whose `manager` column names that manager; everyone else sees their own |
| Pass 2: any of the five stages to any of the five; a lead may leave `lost` and its reason is cleared | **GR-087** — ADR 0021 | Forward only: `new → contacted → quotation → won`, and any open stage → `lost`. `won` and `lost` are terminal; a closed lead never moves again. The reason-dropping path is deleted |
| Pass 2: a sales manager moving another's lead fails closed (404) | **GR-021** — ADR 0013 | A sales manager may move a lead's stage, narrowed to their own team |
| Pass 2: "which stages count as open", GR-035 open | **GR-035** — ADR 0017 | Open is `new`, `contacted` or `quotation`; closed is `won` or `lost` |
| Pass 1: quantity "no bound", GR-046 open | **GR-046, GR-047** — ADR 0017 | Quantity is a whole number of 1 or more, with no maximum; the 100-piece seniority gate reads `leads.quantity` as a whole |
| Pass 3: a lead with no owner is not modelled | **GR-049** — ADR 0017 | A lead nobody can take is stored with no owner and `POST /leads` answers 201; a waiting lead is the one exception to "one owner per open lead" |
| Pass 4: cross-script search and printing open (GR-068) | **GR-068, GR-069, GR-066** — ADR 0021 | Bangla and English accepted in every free-text field; search follows the existing collation; printing is the browser's; the API stays ten endpoints plus `/health`, no customer endpoint |
| Pass 3: AC8.5 reason "not stored"; history retention GR-062 open | **GR-061, GR-062** — ADR 0020 | Confirmed: new owner and moment only; history is kept forever, never deleted or trimmed |

**Still open on this bolt's rows:** GR-079 (default sort; page size ruled 20/100), GR-059, GR-088.

## Later passes

- **`POST /leads`:** when bolt 004's assignment exists (ADR 0017). The rulings above close the
  model's questions; the owner-side design and code follow in the design and implement stages of
  pass 5.

**Blocked on:** nothing listed above remains open; GR-079 (default sort) is the only row still open
against a lead list.
