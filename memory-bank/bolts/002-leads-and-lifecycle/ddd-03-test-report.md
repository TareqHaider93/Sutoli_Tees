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

## Pass 2 run (2026-12-23): stories 006 and 007

The first endpoint, `PATCH /leads/{id}/stage`. Run on a machine with no SQL Server.

| Measure | Value |
|---|---|
| Tests written | 12 methods (16 cases): 7 unit methods (11 cases), 5 HTTP and database |
| Unit, `SutoliTees.Tests` | **50 / 50 pass** (39 before, 11 new) |
| API, `SutoliTees.Api.Tests` | **11 pass** (5 new), 5 skipped (SQL Server, none new), **2 fail**: B4, the scaffold's docs tests |
| Coverage, new code | `Lead` 98.5% of lines from the unit tests alone. `Stages`, `LeadEndpoints`, `LeadResponse`, the repository: every line run by the HTTP tests |

### Mutation checks (pass 2)

| Rule deleted | Tests that failed |
|---|---|
| A lost lead needs a reason | AC7.2, both cases |
| First contacted is set once | AC6.5 |
| The stage is one of the five | AC6.4, `Contacted` and `closed` |
| A reason is stored for any stage | `a_lead_that_is_not_lost_carries_no_reason` |
| Leaving lost keeps the old reason | `a_lead_that_is_not_lost_carries_no_reason` |

**Caught by the mutation check:** the first version of the leaving-lost test moved to `quotation` with
no reason, so it still passed with the rule broken. It was rewritten before this report.

### Not tested

- **A missing or malformed `X-Employee-Id` header (422), and an unknown caller (404).** No criterion
  states them. They're the interim caller check of ADR 0011, replaced when sign-in connects. The
  unknown caller uses the same `NoSuchLead()` answer the AC4.2 test compares.
- **The order "lookup before the stage check".** Designed, not tested.

### Story 004 over HTTP

| Criterion | Test | Result |
|---|---|---|
| AC4.1 | `another_salesperson_moving_a_lead_gets_404` | pass |
| AC4.2 | `a_missing_lead_and_another_salespersons_lead_answer_with_the_same_body`: status and body bytes | pass |

## Pass 3 run (2026-12-23): story 008

The ownership history, at domain and repository level (no endpoint, GR-066). Run on a machine with
no SQL Server.

| Measure | Value |
|---|---|
| Tests written | 6 methods: 4 unit, 2 repository |
| Unit, `SutoliTees.Tests` | **54 / 54 pass** (50 before, 4 new) |
| API, `SutoliTees.Api.Tests` | **13 pass** (2 new), 5 skipped (SQL Server, none new), **2 fail**: B4, the scaffold's docs tests |
| Coverage, new code | `Lead` 98.8% of lines from the unit tests. `GetHistoryAsync` and `OwnershipChangeConfiguration`: every line run by the repository tests |
| Changed, not new | Six earlier test files: each `Lead.Create` call gains a time argument |

### Mutation checks (pass 3)

| Rule deleted | Test that failed |
|---|---|
| Assigning to the current owner adds no row | `assigning_a_lead_to_its_current_owner_adds_no_row` |
| The moment is converted to UTC | `the_moment_of_a_change_is_stored_in_utc` |
| A move adds a row | `a_move_to_another_salesperson_adds_a_row_and_keeps_the_first` |
| History reads oldest first | `a_leads_history_reads_back_in_the_order_the_changes_happened` |
| The history read is scoped | `someone_outside_scope_reading_a_leads_history_gets_404` |

### Not tested

- **The owner change and its row committing together.** That's one `SaveChanges`; bolt 004's lock
  tests prove the transaction on SQL Server (ADR 0010).

## Pass 4 run (2026-12-23): story 009

Bangla from saving to searching, at repository level (no customer endpoint, GR-066). Run on a machine
with no SQL Server, **so this story's three most important tests have not run yet.**

| Measure | Value |
|---|---|
| Tests written | 5 methods: 3 SQL Server, 2 SQLite. AC9.1 reuses story 003's test, relabelled |
| Unit, `SutoliTees.Tests` | **54 / 54 pass** (none new) |
| API, `SutoliTees.Api.Tests` | **15 pass** (2 new), **8 skipped** (SQL Server, 3 new), **2 fail**: B4, the scaffold's docs tests |
| Coverage, new code | `SearchAsync` and the customer `VisibleTo`: every line run by the SQLite tests |

### Mutation checks (pass 4)

| Rule deleted | Test that failed |
|---|---|
| Customers are scoped through the caller's leads | `a_search_finds_only_customers_of_the_callers_own_leads` |
| A blank search is refused | `a_blank_search_is_refused` |

### A throwaway check on SQLite (run, then deleted)

Because the real search tests run only on SQL Server, the search was also run once on SQLite with
three probes. `garments` found `Dhaka Garments Ltd`, a Bangla word found only the Bangla name, and
`50%` found nothing, so the escaping holds. **That proves the query, not the collation.**

### Unproven until CI

- **AC9.3 on SQL Server is the verdict on the collation** `Latin1_General_100_CI_AS`. If it fails, the
  collation in `CollateCustomerNames` changes (next candidate `Bengali_100_CI_AS`) and the test reruns.
- **AC9.2 and AC9.4** also run only there.

## Pass 5 run (2026-12-23): ruling reconciliation

Stories 005, 006, 007, 008 and 009 re-checked against the 2026-12-23 rulings (ADR 0012, 0013,
0017, 0019, 0020, 0021). Most pass 5 tests landed with the implement commit (`0101e77`); the test
stage inventoried them against the design's pass 5 test table and added the one missing test.
Run on a machine with no SQL Server: the one new SQL Server test is **skipped locally and runs in
CI**. **The agent did not run the tests** — the human runs `make test-unit` and `make test-api`.

| Measure | Value |
|---|---|
| Tests written in pass 5 | 14 methods: 6 unit (one rewritten from `a_lead_that_is_not_lost_carries_no_reason`), 7 repository/HTTP on SQLite, 1 SQL Server (skipped locally) |
| Written at implement (`0101e77`) | 13 methods: 6 unit, 7 SQLite |
| Written at this test stage | 1 method: `a_stored_lead_reads_back_with_no_follow_up_date` (SQL Server) |
| Unit, `SutoliTees.Tests` | not run by the agent; 6 pass 5 methods written |
| API, `SutoliTees.Api.Tests` | not run by the agent; 7 pass 5 SQLite methods written, 1 SQL Server method skipped locally |

### Pass 5 rules, and the test that proves each

| Rule | Test | Layer | Written |
|---|---|---|---|
| GR-087 forward only (ADR 0021) | `a_lead_cannot_skip_a_stage_or_move_back` — a theory: `new → quotation`, `quotation → contacted`, `won → quotation`, `lost → contacted`; 422 naming `stage`, code `not_allowed`, stage unchanged | unit | implement |
| GR-087 terminal (ADR 0021) | `a_closed_lead_refuses_every_move` — a theory over `won` and `lost`, each of the five stages refused; rewrites `a_lead_that_is_not_lost_carries_no_reason`; a lost lead keeps its reason | unit | implement |
| GR-056 (ADR 0019) | `a_move_to_won_without_an_amount_is_refused_naming_amount` | unit | implement |
| GR-056 (ADR 0019) | `a_move_to_won_with_an_amount_is_won` | unit | implement |
| GR-056 (ADR 0019) | `a_move_to_lost_needs_no_amount` | unit | implement |
| GR-067 (ADR 0020) | `a_new_lead_carries_no_follow_up_date_by_default` | unit | implement |
| GR-021 / ADR 0013 | `a_manager_moves_a_teams_lead_and_a_lead_outside_the_team_answers_404` | HTTP, SQLite | implement |
| ADR 0012 | `an_owner_moves_any_lead` | HTTP, SQLite | implement |
| GR-012 / ADR 0018 | `an_operator_moving_a_leads_stage_gets_403` | HTTP, SQLite | implement |
| GR-056 (ADR 0019) | `a_move_to_won_without_an_amount_answers_422_naming_amount` | HTTP, SQLite | implement |
| AC5.1 scope through the list (ADR 0012) | `a_salesperson_sees_every_lead_of_their_own_and_a_manager_sees_the_team` — the design's `a_salesperson_sees_every_lead_and_a_manager_sees_the_team`; there is no `GET /leads` route, so proved through `LeadRepository.ListVisibleAsync` | repository, SQLite | implement |
| GR-056 `ck_leads_amount` | `the_database_refuses_a_won_lead_with_no_amount` | database, SQLite | implement |
| GR-046 `ck_leads_quantity` | `the_database_refuses_a_quantity_below_one` | database, SQLite | implement |
| AC5.5 (GR-067, ADR 0020) | `a_stored_lead_reads_back_with_no_follow_up_date` — the migration's nullable `date` column reads back null | SQL Server (skipped locally) | test stage |

### Already covered, no second test

- **AC5.1's scope test is present under another name.** The design names
  `a_salesperson_sees_every_lead_and_a_manager_sees_the_team`; the committed test is
  `a_salesperson_sees_every_lead_of_their_own_and_a_manager_sees_the_team` in
  `src/tests/SutoliTees.Api.Tests/ARecordThatIsNotYoursAnswers404Tests.cs` (commit `0101e77`).
  One test, mapped, not duplicated.
- **AC5.5's default null** is the unit test `a_new_lead_carries_no_follow_up_date_by_default`;
  the database round-trip was missing and is the one method added at this stage.
- **AC8.5 — the reason on a history row — is proven by structure, not by a test.** ADR 0020
  (GR-061) ruled the row carries the new owner and the moment only, no reason column and no
  previous-owner column. `OwnershipChange` has only `Sequence`, `LeadId`, `OwnerEmployeeId`,
  `ChangedAt`, and migration `20261223102245_AddLeadOwnerHistory` creates only `id`, `lead_id`,
  `owner_id`, `changed_at`. There is no field for a reason to store.
- **AC9.5 — printing — has no server rule to test.** ADR 0021 (GR-068) ruled printing is the
  browser's print of a page; no server-side document is generated. The data side of the name is
  AC9.1's round-trip.

### Not tested

- **The `POST /leads` creator check (AC5.1, GR-016 — ADR 0013).** `POST /leads` is not in the
  merged API: only `PATCH /leads/{id}/stage` exists. The create route arrives with bolt 004's
  assignment; there is no route to test.
- **Mutation checks** were not re-run by the agent in this pass.

### Waiting on ruling — not asserted

- Ownerless (waiting) lead visibility for a manager — left open by ADR 0013.
- The `next_follow_up_date` write path — ADR 0021 closes the API at ten endpoints plus `/health`
  and none writes the column. The column exists; no route sets it.
- GR-079 default sort (the list order remains a proposal).
- GR-054 remainder beyond what the migration enforces: other column types, string lengths,
  extra indexes.
- The 16:00 Dhaka boundary, notice wording, and the notification read path — not asserted here.

## The criteria, and the test that proves each

Every acceptance criterion of this bolt's five stories. The Test column stays `—` until the test
exists and is named after the criterion it proves.

| Criterion | Rule | Test |
|---|---|---|
| AC5.1 | A lead submitted with a customer, quantity, sizes, colours and deadline is stored with all four — creator check ruled by GR-016 / ADR 0013; shape ruled by GR-055; scope ruled by GR-013 / GR-014 / ADR 0012 | Storing is proven by AC5.2's test. GR-055 ruling: `a_lead_without_sizes_or_colours_is_refused_naming_the_field`. A customer is required: `a_lead_without_a_customer_is_refused_naming_customerId`. Scope through the list: `a_salesperson_sees_every_lead_of_their_own_and_a_manager_sees_the_team` (repository, SQLite; the design's name for it). The `POST /leads` creator check has no route yet — bolt 004 |
| AC5.2 | A lead read back returns quantity, sizes, colours and deadline exactly as saved | `a_leads_quantity_sizes_colours_and_deadline_read_back_exactly` (SQL Server, Bangla text; **skipped locally**) |
| AC5.3 | A lead with no quantity answers 422 naming the quantity field, and nothing is stored | `a_lead_without_a_quantity_is_refused_naming_quantity` (unit, pass) |
| AC5.4 | A lead with no deadline answers 422 naming the deadline field, and nothing is stored | `a_lead_without_a_deadline_is_refused_naming_deadline` (unit, pass) |
| AC5.5 | An open lead carries a next follow-up date — ruled GR-067 / ADR 0020: nullable date, no default | `a_new_lead_carries_no_follow_up_date_by_default` (unit, pass) and `a_stored_lead_reads_back_with_no_follow_up_date` (SQL Server; **skipped locally**) |
| AC6.1 | A lead in `new` moved by its owner to `contacted` becomes `contacted` | `the_owner_moves_a_new_lead_to_contacted` (HTTP, pass) |
| AC6.2 | A lead in `contacted` moved to `quotation` becomes `quotation` | `a_lead_moves_forward_to_the_next_stage` (unit, pass) |
| AC6.3 | A lead in `quotation` moved to `won` becomes `won` | `a_lead_moves_forward_to_the_next_stage` (unit, pass) |
| AC6.4 | A stage outside the five answers 422 naming the stage field, and the stage is unchanged | `a_stage_outside_the_five_is_refused_and_the_lead_is_unchanged` (unit, pass) |
| AC6.5 | The moment a lead is first moved to `contacted` is recorded | `the_first_move_to_contacted_records_the_moment_and_a_later_one_keeps_it` (unit, pass) |
| AC6.6 | A lead in any stage holds exactly one stage and never two | `the_database_refuses_a_stage_outside_the_five` (database, SQLite, pass) |
| AC7.1 | A lead moved to `lost` with a reason becomes `lost` and the reason is stored with it | `a_lead_moved_to_lost_with_a_reason_is_lost_and_keeps_the_reason` (unit, pass) |
| AC7.2 | A lead moved to `lost` with no reason answers 422 naming the reason field, and the stage is unchanged | `a_move_to_lost_without_a_reason_is_refused_and_the_lead_is_unchanged` (unit, pass) |
| AC7.3 | A lead in stage `lost` returns its reason when read | `a_lead_moved_to_lost_answers_with_its_reason` (HTTP, pass) |
| AC7.4 | A move to a stage other than `lost` with no reason succeeds | `a_move_to_another_stage_needs_no_reason` (unit, pass) |
| AC8.1 | An assignment writes a `lead_owner_history` row naming the lead, the new owner and the moment of the change | `a_new_lead_records_its_first_owner_and_the_moment` (unit, pass) |
| AC8.2 | A move from one salesperson to another writes a further history row, so the lead keeps every owner it has had | `a_move_to_another_salesperson_adds_a_row_and_keeps_the_first` (unit, pass) |
| AC8.3 | A lead that changed owner more than once returns its history rows in the order the changes happened | `a_leads_history_reads_back_in_the_order_the_changes_happened` (repository, SQLite, pass) |
| AC8.4 | An ownership-change moment is stored in UTC | `the_moment_of_a_change_is_stored_in_utc` (unit, pass) |
| AC8.5 | An ownership-change row carries the reason for the change — ruled GR-061 / ADR 0020: new owner and moment only, no reason column | Proven by structure: `OwnershipChange` and migration `20261223102245_AddLeadOwnerHistory` carry no reason column — nothing to store |
| AC9.1 | A customer name written in Bangla round-trips unchanged | `a_customer_name_is_read_back_exactly_as_saved`, story 003's AC3.4 test, relabelled (SQL Server; **skipped locally**) |
| AC9.2 | A lead's lost reason written in Bangla round-trips unchanged | `a_bangla_lost_reason_is_read_back_unchanged` (SQL Server; **skipped locally**) |
| AC9.3 | Searching for part of a Bangla customer name finds the customer | `part_of_a_bangla_name_finds_the_customer_and_no_other` (SQL Server; **skipped locally**) |
| AC9.4 | Searching for part of an English customer name finds the customer, so search is not Bangla-only | `part_of_an_english_name_finds_the_customer_whatever_the_case` (SQL Server; **skipped locally**) |
| AC9.5 | A record whose name is written in Bangla prints unchanged — ruled GR-068 / ADR 0021: printing is the browser's print of a page | No server rule to test; the name itself is AC9.1's round-trip |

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
- **The printing path.** Printing is the browser's print of a page (GR-068 / ADR 0021); no server-side
  document is generated, so there is no server rule to test — covered by the browser, bolt 006.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC6.4`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **AC6.5 is the criterion bolt 005 depends on.** If the first-contacted moment is not recorded
  exactly once, the first-contact speed figure is wrong in a way no report test can see.
- **AC7.2 and AC7.4 are a pair.** Together they prove the reason is required for `lost` and for
  nothing else; either alone would still pass with the rule inverted.
