# Test report — bolt 002-leads-and-lifecycle

## Status

**Pass 1 run (2026-12-23): story 005, with story 004's scope and 404.** Stories 006–009 are not
built, so their rows below stay `—`. Run on a machine with no SQL Server: the one SQL Server test
is **skipped locally and runs in CI**. Skipped is not passed.

## The numbers (pass 1)

| Measure | Value |
|---|---|
| Tests written | 8 methods (9 cases): 4 unit methods (5 cases), 4 repository |
| Unit, `SutoliTees.Tests` | **39 / 39 pass** (34 before, 5 new) |
| API, `SutoliTees.Api.Tests` | 6 pass (3 new), **5 skipped** (SQL Server, 1 new), **2 fail**: the scaffold's docs tests (B4, Swagger disabled in Testing; not this bolt's) |
| Coverage, new code | `LeadRepository`, `Caller`, `ScopeQueries`, `LeadConfiguration`: 100% of lines. `Lead`: every check has a test |
| Coverage target | API 80%, a target, not a measurement (GR-076) |

### Mutation checks

| Rule deleted | Tests that failed |
|---|---|
| The scope filter (`VisibleTo` returns every lead) | all three: AC4.1, AC4.2, AC4.4 |
| The quantity and deadline checks | AC5.3, AC5.4 |
| The customer check | `a_lead_without_a_customer_is_refused_naming_customerId` |

Both files were restored and compared byte for byte.

### Not tested separately

- **"No lead is stored" (AC5.3, AC5.4)** holds by construction: storing needs a `Lead`, and the
  factory throws before one exists.
- **The page default and maximum** are proven by the scaffold's `PageQueryTests`.

## Story 004 (bolt 001), built here

| Criterion | Rule | Test | Database | Result |
|---|---|---|---|---|
| AC4.1 | Another person's lead answers 404 | `another_salespersons_lead_answers_404` | SQLite | pass |
| AC4.2 | A missing lead and another person's lead answer identically | `a_missing_lead_and_another_salespersons_lead_answer_identically` | SQLite | pass |
| AC4.4 | A salesperson's list holds only their own leads | `a_salespersons_list_holds_only_their_own_leads` | SQLite | pass |
| AC4.3 | Outside a manager's team → 404 | — | — | `Blocked: BRD OQ-27` / GR-014 |
| AC4.5 | The owner role's scope | — | — | `Blocked: SRS OQ-26` / GR-013 |

AC4.1 and AC4.2 are proven at repository level. The HTTP 404 arrives with story 006's
`PATCH /leads/{id}/stage`.

## The criteria, and the test that proves each

Every acceptance criterion of this bolt's five stories. The Test column stays `—` until the test
exists and is named after the criterion it proves.

| Criterion | Rule | Test |
|---|---|---|
| AC5.1 | A lead submitted with a customer, quantity, sizes, colours and deadline is stored with all four — `Blocked: SRS OQ-40` / GR-016 (the creator check); OQ-34 answered by the GR-055 ruling | Storing is proven by AC5.2's test. The creator check is blocked. GR-055 ruling: `a_lead_without_sizes_or_colours_is_refused_naming_the_field`. A customer is required: `a_lead_without_a_customer_is_refused_naming_customerId` (added at the test checkpoint, 2026-12-23). Both unit, pass |
| AC5.2 | A lead read back returns quantity, sizes, colours and deadline exactly as saved | `a_leads_quantity_sizes_colours_and_deadline_read_back_exactly` (SQL Server, Bangla text; **skipped locally**) |
| AC5.3 | A lead with no quantity answers 422 naming the quantity field, and nothing is stored | `a_lead_without_a_quantity_is_refused_naming_quantity` (unit, pass) |
| AC5.4 | A lead with no deadline answers 422 naming the deadline field, and nothing is stored | `a_lead_without_a_deadline_is_refused_naming_deadline` (unit, pass) |
| AC5.5 | An open lead carries a next follow-up date — `Blocked: SRS OQ-08` | — |
| AC6.1 | A lead in `new` moved by its owner to `contacted` becomes `contacted` | — |
| AC6.2 | A lead in `contacted` moved to `quotation` becomes `quotation` | — |
| AC6.3 | A lead in `quotation` moved to `won` becomes `won` | — |
| AC6.4 | A stage outside the five answers 422 naming the stage field, and the stage is unchanged | — |
| AC6.5 | The moment a lead is first moved to `contacted` is recorded | — |
| AC6.6 | A lead in any stage holds exactly one stage and never two | — |
| AC7.1 | A lead moved to `lost` with a reason becomes `lost` and the reason is stored with it | — |
| AC7.2 | A lead moved to `lost` with no reason answers 422 naming the reason field, and the stage is unchanged | — |
| AC7.3 | A lead in stage `lost` returns its reason when read | — |
| AC7.4 | A move to a stage other than `lost` with no reason succeeds | — |
| AC8.1 | An assignment writes a `lead_owner_history` row naming the lead, the new owner and the moment of the change | — |
| AC8.2 | A move from one salesperson to another writes a further history row, so the lead keeps every owner it has had | — |
| AC8.3 | A lead that changed owner more than once returns its history rows in the order the changes happened | — |
| AC8.4 | An ownership-change moment is stored in UTC | — |
| AC8.5 | An ownership-change row carries the reason for the change — `Blocked: SRS OQ-38` | — |
| AC9.1 | A customer name written in Bangla round-trips unchanged | — |
| AC9.2 | A lead's lost reason written in Bangla round-trips unchanged | — |
| AC9.3 | Searching for part of a Bangla customer name finds the customer | — |
| AC9.4 | Searching for part of an English customer name finds the customer, so search is not Bangla-only | — |
| AC9.5 | A record whose name is written in Bangla prints unchanged — `Blocked: SRS OQ-29` / GR-069 | — |

## What the coverage will not cover

- **The assignment itself.** `POST /leads` runs the assignment of SRS-016 to SRS-021, and the
  eligibility, seniority gate, ranking, tie-break, waiting lead, 2-hour clock and per-minute job are
  bolt 004's. This bolt proves the lead and the history row, not who the owner is.
- **The lock.** The ownership change is written inside bolt 004's `SERIALIZABLE` transaction
  (ADR 0010). No concurrency test belongs here; `SqlServerApiFactory` is skipped unless
  `ConnectionStrings__Sutoli` is set, and the lock tests belong to bolt 004. `SqliteApiFactory`
  serves the CRUD, validation, 422 and 404 majority here.
- **Anything a blocked criterion leaves undecided.** A criterion carrying `Blocked:` is a real
  obligation with an unwritten body — not a criterion that may be skipped, and not one an agent
  resolves.
- **The printing path, until it is defined.** What "printing" covers in this system is SRS OQ-29 /
  GR-069, so AC9.5 has no runnable body yet.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC6.4`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **AC6.5 is the criterion bolt 005 depends on.** If the first-contacted moment is not recorded
  exactly once, the first-contact speed figure is wrong in a way no report test can see.
- **AC7.2 and AC7.4 are a pair.** Together they prove the reason is required for `lost` and for
  nothing else; either alone would still pass with the rule inverted.
