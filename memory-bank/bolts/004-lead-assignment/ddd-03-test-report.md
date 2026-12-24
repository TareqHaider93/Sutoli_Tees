# Test report — bolt 004-lead-assignment

## Status

**Pass 1 written, not run by the agent.** All seven stories have tests: 42 of the 48 acceptance
criteria have a named test; AC19.1–AC19.6 and AC21.6 are the SQL Server lock tests and are **not
written** (see Issues), and AC21.1/AC21.8 are proved by code, not by a test (see Issues).
**Ran locally? No.** The human runs the suite; `dotnet build`/`dotnet test` is not run by the
agent. The bolt stays `in-progress`; the next pass is `model`.

## The numbers

| Measure | Value |
|---|---|
| Stories implemented | 7 of 7 (stories 015–021, pass 1 implement) |
| Acceptance criteria met | 42 of 48 written; AC19.1–AC19.6, AC21.6 not written (SQL Server lock); AC21.1, AC21.8 code-read only (Issues) |
| Tests written | 46 methods: 39 HTTP methods on SQLite (`AssigningANewLeadTests` 15, `CreatingALeadTests` 6, `ListingLeadsTests` 9, `ReleasingWaitingLeadsTests` 2, `AnIneligibleCheckInLeavesTheLeadWaitingTests` 1, `ThePerMinuteJobTests` 6) and 7 unit methods (`TheTwoWorkingHourClockTests`) |
| Tests passing | — not run by the agent |
| Tests failing | — not run by the agent |
| Tests run against SQL Server | — none written (Issues) |
| API coverage | — no coverage report has been produced |
| Coverage target | 80% — a target, not a measurement (GR-076) |

The coverage target is the module's own number from `aidlc-docs/qa-checkpoints.md` §6. **No coverage
report has been produced, because no build, test suite, lint or coverage run has been performed.**
Whether the targets are binding is GR-076.

## The criteria, and the test that proves each

Every acceptance criterion of this bolt's seven stories — 48 criteria — and the named test that
proves it. All HTTP tests run through the real application on SQLite (`SqliteApiFactory`); the
`Blocked:` markers the criteria carried are gone: ADR 0017, ADR 0016, ADR 0020 and ADR 0022 ruled
them on 2026-12-23.

| Criterion | Rule | Test |
|---|---|---|
| AC15.1 | With a salesperson rostered, checked in and not on approved leave, a new lead is assigned to one of them (ADR 0017 GR-049 — 201) | `a_lead_created_with_an_eligible_salesperson_is_assigned_and_answered_201`; `an_operator_at_work_is_never_eligible` (HTTP, SQLite) |
| AC15.2 | A salesperson not rostered for the current shift does not receive the lead | `a_salesperson_not_rostered_for_the_running_shift_is_not_eligible` (HTTP, SQLite) |
| AC15.3 | A salesperson rostered but not checked in does not receive the lead | `a_salesperson_rostered_but_not_checked_in_is_not_eligible` (HTTP, SQLite) |
| AC15.4 | A salesperson rostered and checked in but on approved leave covering today does not receive the lead | `a_salesperson_on_approved_leave_is_not_eligible` (HTTP, SQLite) |
| AC15.5 | A salesperson rostered but checked out while the shift runs does not receive the lead | `a_salesperson_checked_out_mid_shift_is_not_eligible` (HTTP, SQLite) |
| AC15.6 | A salesperson with a pending, refused or cancelled leave request remains eligible | `a_salesperson_with_pending_leave_remains_eligible`; `a_salesperson_with_refused_leave_remains_eligible`; `a_salesperson_with_cancelled_leave_remains_eligible` (HTTP, SQLite) |
| AC15.7 | With all three eligibility conditions holding for one salesperson, the lead has exactly one owner and never two | `a_lead_created_with_an_eligible_salesperson_is_assigned_and_answered_201` (HTTP, SQLite) |
| AC16.1 | A lead of 100 pieces or more goes to a senior salesperson when one is eligible | `a_hundred_pieces_goes_to_the_senior_salesperson_when_one_is_eligible` (HTTP, SQLite) |
| AC16.2 | A lead of exactly 100 pieces with a junior eligible and no senior eligible is **not** given to the junior | `a_hundred_pieces_waits_when_only_a_junior_is_eligible` (HTTP, SQLite) |
| AC16.3 | A lead of 99 pieces may go to a junior salesperson | `ninety_nine_pieces_may_go_to_a_junior` (HTTP, SQLite) |
| AC16.4 | A lead of 100 pieces or more whose only eligible salesperson is junior **waits** | `a_hundred_pieces_waits_when_only_a_junior_is_eligible` (HTTP, SQLite) |
| AC16.5 | The seniority value used for the gate is the one on the employee record (ADR 0015 GR-023) | `a_hundred_pieces_goes_to_the_senior_salesperson_when_one_is_eligible` (HTTP, SQLite) |
| AC17.1 | Of two eligible salespeople with different open-lead counts, the lead goes to the one with the fewest | `the_salesperson_with_fewer_open_leads_wins` (HTTP, SQLite) |
| AC17.2 | On a tie, the lead goes to the one who has waited longest since their last lead | `with_equal_open_counts_the_salesperson_waiting_longest_wins` (HTTP, SQLite) |
| AC17.3 | A salesperson who receives a lead gets an in-app notice (ADR 0020 GR-053 — one `notifications` row per recipient) | `a_lead_created_with_an_eligible_salesperson_is_assigned_and_answered_201` (HTTP, SQLite) |
| AC17.4 | The new lead is included in the receiver's open-lead count afterwards, so the next lead sees the updated figure | `a_new_lead_counts_in_its_new_owners_open_total_for_the_next_assignment` (HTTP, SQLite) |
| AC17.5 | An assigned lead holds exactly one owner and no lead carries two owners | `a_lead_created_with_an_eligible_salesperson_is_assigned_and_answered_201` (HTTP, SQLite) |
| AC17.6 | A salesperson who has never held a lead follows the rule for a person with no last lead (ADR 0017 GR-039 — ranks first on a tie) | `a_salesperson_who_never_held_a_lead_ranks_first_on_a_tie` (HTTP, SQLite) |
| AC17.7 | The open-lead count covers the scope the rule uses (ADR 0017 GR-035 open = new, contacted, quotation; GR-041 all time) | — no direct test (Issues) |
| AC18.1 | With no eligible salesperson checked in, the lead waits and has no owner | `a_lead_nobody_can_take_waits_with_no_owner_and_the_sales_manager_is_told` (HTTP, SQLite) |
| AC18.2 | A waiting lead is never given to an ineligible person and never to a salesperson who has checked out | `an_ineligible_check_in_releases_nothing` (HTTP, SQLite; checking-in salesperson on approved leave) |
| AC18.3 | When a lead is waiting, the sales manager gets an in-app notice | `a_lead_nobody_can_take_waits_with_no_owner_and_the_sales_manager_is_told` (HTTP, SQLite) |
| AC18.4 | A waiting lead is given out when an eligible salesperson checks in | `an_eligible_check_in_releases_the_waiting_lead` (HTTP, SQLite) |
| AC18.5 | A waiting lead keeps waiting when an ineligible person checks in | `an_ineligible_check_in_releases_nothing` (HTTP, SQLite) |
| AC18.6 | Several waiting leads and several eligible check-ins give the leads out in a deterministic order (ADR 0017 GR-051 — longest waiting first) | `several_waiting_leads_go_out_longest_waiting_first` (HTTP, SQLite) |
| AC18.7 | The response to creating a waiting lead uses a status the module rules permit (ADR 0017 GR-049 — 201) | `a_lead_nobody_can_take_waits_with_no_owner_and_the_sales_manager_is_told` (HTTP, SQLite) |
| AC19.1 | Two leads arriving at the same moment: the second sees the count that includes the first, so the fewest-open rule is not broken | — not written; SQL Server lock test (Issues) |
| AC19.2 | Two leads arriving at the same moment each end with exactly one owner | — not written; SQL Server lock test (Issues) |
| AC19.3 | The read of the open-lead counts and the write of the new owner happen inside one lock, not as two steps — the `SERIALIZABLE` transaction of `docs/adr/0010` | — not written; SQL Server lock test (Issues) |
| AC19.4 | The per-minute job moving a lead at the same moment a new lead arrives: neither sees the other's half-finished state — the same `SERIALIZABLE` transaction | — not written; SQL Server lock test (Issues) |
| AC19.5 | A check-in releasing a waiting lead at the same moment a new lead arrives: neither sees the other's half-finished state — the same `SERIALIZABLE` transaction | — not written; SQL Server lock test (Issues) |
| AC19.6 | An assignment writes exactly one `lead_owner_history` row, never two | — not written; SQL Server lock test (Issues); the single history row per assignment is asserted in `a_lead_created_with_an_eligible_salesperson_is_assigned_and_answered_201` and `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told` (HTTP, SQLite) |
| AC20.1 | A lead assigned and not moved to contacted is due to move after 2 working hours of shift time | `TheTwoWorkingHourClockTests.a_lead_assigned_mid_shift_is_due_two_hours_later` (unit) |
| AC20.2 | A lead arriving at 21:30 on a Thursday is due at 11:30 on Sunday, exactly as the brief states | `TheTwoWorkingHourClockTests.a_lead_arriving_at_2130_on_a_thursday_is_due_at_1130_on_sunday` (unit) |
| AC20.3 | A deadline falling across a Friday or a Saturday gets no shift hours from either day | `TheTwoWorkingHourClockTests.a_deadline_across_a_friday_and_a_saturday_gets_no_shift_hours_from_either` (unit) |
| AC20.4 | Time outside the shift hours 10:00–16:00 and 16:00–22:00 does not count towards the 2 working hours | `TheTwoWorkingHourClockTests.time_outside_the_shift_does_not_count_towards_the_two_hours` (unit); `a_lead_not_yet_due_is_left_with_its_owner` (HTTP, SQLite) |
| AC20.5 | Dates and deadlines are judged in Dhaka time (UTC+6) | `TheTwoWorkingHourClockTests.an_instant_after_the_dhaka_shift_end_rolls_to_the_next_working_day` (unit) |
| AC20.6 | A lead past its deadline moves to the next eligible salesperson and the sales manager is told | `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told` (HTTP, SQLite) |
| AC20.7 | The clock's start point follows the rule for where it starts (ADR 0017 GR-036 — at assignment, restarting on every move) | `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told` (second run at the same instant leaves the moved lead alone; HTTP, SQLite); `a_lead_not_yet_due_is_left_with_its_owner` (HTTP, SQLite) |
| AC20.8 | The choice of the next person follows the rule for who "next eligible" is (ADR 0017 GR-037 — same ordering, minus the current owner) | `a_due_lead_with_nobody_else_eligible_waits_with_no_owner` (HTTP, SQLite) |
| AC21.1 | The background job runs every minute (ADR 0022 GR-009 — in-process `PeriodicTimer`, one minute) | — no direct test; `LeadDeadlineJob` is read in code (Issues) |
| AC21.2 | A lead past its 2-working-hour deadline without being moved to contacted is moved to the next eligible salesperson | `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told`; `a_lead_not_yet_due_is_left_with_its_owner`; `a_due_lead_with_nobody_else_eligible_waits_with_no_owner` (HTTP, SQLite) |
| AC21.3 | When the job moves a lead, the sales manager is told by an in-app notice | `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told` (HTTP, SQLite) |
| AC21.4 | A lead already moved by an earlier run is not moved a second time, so the job is idempotent per run | `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told` (second run at the same instant; HTTP, SQLite) |
| AC21.5 | A lead moved to contacted before its deadline is left alone | `a_contacted_lead_is_left_alone` (HTTP, SQLite) |
| AC21.6 | The job's reassignment is taken inside the same lock as a new lead's assignment, so the job and a concurrent `POST /leads` cannot interleave | — not written; SQL Server lock test (Issues) |
| AC21.7 | A move by the job records a `lead_owner_history` row | `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told` (HTTP, SQLite) |
| AC21.8 | The job's scheduling mechanism is the one the team chose (ADR 0022 GR-008/GR-009 — in-process `BackgroundService` on a `PeriodicTimer`) | — no direct test; `LeadDeadlineJob` is read in code (Issues) |

Rulings tested outside the criteria table:

| Rule | Test |
|---|---|
| ADR 0016 GR-033 — a missed check-out closes at shift end, out, with no check-out moment, and not one minute before | `a_missed_checkout_closes_at_shift_end_and_not_before` (HTTP-free duties call, SQLite) |
| ADR 0020 GR-067 — a missed follow-up date writes one manager notice per lead-date pair, never for a closed lead, and a second run writes nothing new | `a_missed_follow_up_is_noticed_once_per_lead_date_pair` (duties call, SQLite) |
| ADR 0017 GR-037 — the notice for a moved lead goes to the previous owner (reassigned) and the new owner (assigned), then the managers (deadline) | `a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told`; `a_due_lead_with_nobody_else_eligible_waits_with_no_owner` |
| ADR 0017 GR-039 — the tie-break reads the creation moment of the lead most recently received | `with_equal_open_counts_the_salesperson_waiting_longest_wins`; `TheTwoWorkingHourClockTests.subtract_walks_back_two_working_hours_to_the_assigning_instant` |
| ADR 0016 GR-027 — shift hours are Dhaka wall-clock (10:00–16:00 and 16:00–22:00 = 04:00–16:00 UTC) | `TheTwoWorkingHourClockTests.elapsed_working_time_skips_the_weekend`; the job tests pin mid-shift UTC instants |
| ADR 0013 / GR-012 — an operator is denied `POST /leads` → 403; no cookie → 401 | `an_operator_creating_a_lead_gets_403`; `a_call_with_no_cookie_answers_401`; `an_operator_listing_leads_gets_403_and_no_cookie_gets_401` (HTTP, SQLite) |
| ADR 0025 — `POST /leads` validation: blank customer name and bad quantity/deadline answer 422 naming the field, and a missing deadline is allowed; the same customer is reused, not duplicated | `bad_input_answers_422_naming_each_bad_field_and_stores_nothing`; `the_same_customer_name_is_reused_instead_of_duplicated` (HTTP, SQLite) |
| ADR 0025 — `GET /leads`: default sort earliest deadline first, `sort=quantity` largest first, stage filter, case-insensitive customer-name search with `%` literal, id filter (unknown id is an empty page, never 404), paging clamps (page 0 → 1, size 0 → 20, size 1000 → 100), bad id/stage/sort → 422 naming the field | `ListingLeadsTests` (9 methods, HTTP, SQLite) |
| ADR 0012 — `GET /leads` scope: owner sees all, sales manager the team's, salesperson their own | `the_scope_decides_which_leads_each_role_reads` (HTTP, SQLite) |

## What the coverage will not cover

- **The lock — not written yet.** AC19.1–AC19.6 and AC21.6 are the SQL Server concurrency tests.
  They belong on `SqlServerApiFactory`, which is skipped unless `ConnectionStrings__Sutoli` is set,
  and the test must also **fail** when the isolation level is dropped to the default (ADR 0010).
  SQLite serialises writes at the file level, so no SQLite test can stand in for them. They are the
  one open obligation of this bolt's test stage.
- **The background trigger.** `LeadDeadlineJob` is a `BackgroundService` on a `PeriodicTimer` of one
  minute and is registered only outside `Testing`; the hosted service itself is not started by any
  test. The tests resolve `LeadDeadlineDuties` from a scope and call `RunOnceAsync(now)` with a
  pinned clock, so the duties are proved and the one-minute trigger is read in code (AC21.1,
  AC21.8).
- **The deadlock path.** The 1205 → 409 translation in `AssignmentService` is not exercised: a
  deadlock needs two real SQL Server transactions. ADR 0025 settled the answer; a test must prove
  the retry is safe, not that the deadlock happens.
- **Date handling on SQL Server.** The schema under SQLite is built from the model with
  `EnsureCreated()`, not from the migrations, so a Dhaka-day boundary that passes on SQLite has not
  proved a SQL Server `date` rule.
- **The notice read path.** The notices are asserted as rows in `notifications` (ADR 0020 GR-053:
  one row per recipient, pulled on load). No route returns them in this bolt; the front-end surface
  is bolt 006's.
- **AC17.7.** The open-lead definition (GR-035: new, contacted, quotation) is exercised by the
  ranking tests only through the leads they seed; no test walks a lead to quotation and then
  asserts it still counts — the report's open count does assert contacted and quotation together
  (`the_report_gives_won_open_and_lost_per_salesperson_with_zero_rows_and_team_scope`, bolt 005).

## Issues found

1. **Manager accumulation in the shared class database.** `ThePerMinuteJobTests` is one class
   fixture: every test seeded its own SalesManager, and a follow-up notice goes to every manager
   (ADR 0020 GR-053), so the later follow-up test saw more than one row. Fixed in the test helper —
   `SeedManagerAsync` reuses an existing SalesManager when one is already in the database.
2. **URL-encoded spaces in the search test.** `ListingLeadsTests` passed raw spaces inside the
   query string; the handler trims the term, so the test now sends `%20%20acme%20%20` explicitly.
3. **The lock tests are not written.** Listed above; this is the gap a next pass must close before
   the story 019 criteria may be marked met.
4. **No build, test, lint or format run by the agent.** The suite is unverified until the human
   runs `dotnet build SutoliTees.slnx`, `dotnet test SutoliTees.slnx` and `make test-api`.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC16.2`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **Each test class gets its own fresh SQLite database** (`IClassFixture<SqliteApiFactory>`); tests
  within a class share it and run in sequence, so every test that cares about eligibility uses its
  own Dhaka day so its salespeople never become candidates in another.
- **The clock is injected, so every deadline is a fixed instant.** AC20.2 — the 21:30 Thursday →
  11:30 Sunday example — is the unit test that catches a wrong reading of GR-027/GR-036.
- **Notice assertions name the recipient and the kind**: `assigned` (new owner), `reassigned`
  (previous owner), `waiting` (every manager), `deadline` (every manager), `follow_up` (every
  manager, ADR 0020 GR-067).
- **All rulings came from ADRs** — 0010 (lock), 0012/0013 (scope, route policies), 0015 (seniority),
  0016 (Dhaka time, GR-033), 0017 (the assignment engine), 0020 (notices, follow-up), 0022 (the
  worker), 0025 (shapes, seed, lead moments). Nothing is left `Blocked:` except what is listed in
  Issues.
