# Test report — bolt 005-reports-and-targets

## Status

**Pass 1 written, not run by the agent.** All three stories have tests: 16 of the 17 acceptance
criteria have a named test; AC24.4 has no route to test (see Issues). **Ran locally? No.** The
human runs the suite; `dotnet build`/`dotnet test` is not run by the agent. The bolt stays
`in-progress`; the next pass is `model`.

## The numbers

| Measure | Value |
|---|---|
| Stories implemented | 3 of 3 (stories 022–024, pass 1 implement) |
| Acceptance criteria met | 16 of 17 written; AC24.4 has no route (Issues) |
| Tests written | 20 methods, 28 cases: 10 HTTP methods (10 cases: `TheLeadReportTests` 5, `TheMonthlyTargetTests` 5) and 10 unit methods (18 cases: `TheDhakaMonthWindowTests` 6 methods with a 3-case theory, `TheFirstContactSpeedTextTests` 4 methods with a 7-case theory) |
| Tests passing | — not run by the agent |
| Tests failing | — not run by the agent |
| API coverage | — no coverage report has been produced |
| Coverage target | 80% — a target, not a measurement (GR-076) |

The coverage target is the module's own number from `aidlc-docs/qa-checkpoints.md` §6. **No coverage
report has been produced, because no build, test suite, lint or coverage run has been performed.**
Whether the targets are binding is GR-076.

## The criteria, and the test that proves each

Every acceptance criterion of this bolt's three stories, and the named test that proves it. The
HTTP tests run through the real application on SQLite (`SqliteApiFactory`). The `Blocked:` markers
the criteria carried are gone: ADR 0017 (GR-035, GR-036), ADR 0019 (GR-072, money), ADR 0025
(shapes, money text, month window) ruled them.

| Criterion | Rule | Test |
|---|---|---|
| AC22.1 | For a month, the report gives per salesperson the count of won, open and lost leads | `the_report_gives_won_open_and_lost_per_salesperson_with_zero_rows_and_team_scope` (HTTP, SQLite) |
| AC22.2 | A salesperson with no leads in the month appears with zero for all three, rather than being missing | `the_report_gives_won_open_and_lost_per_salesperson_with_zero_rows_and_team_scope` (HTTP, SQLite) |
| AC22.3 | A manager's report covers only that manager's team (ADR 0012) | `the_report_gives_won_open_and_lost_per_salesperson_with_zero_rows_and_team_scope` (HTTP, SQLite) |
| AC22.4 | A salesperson asking for the report gets the scope rule's answer (ADR 0013 — 403) | `a_salesperson_or_operator_reading_the_report_gets_403_and_no_cookie_gets_401` (HTTP, SQLite) |
| AC22.5 | The month value is read in the format the system uses (ADR 0025 — `yyyy-MM`, default current Dhaka month; a lead counts in the month its stage last changed) | `a_lead_is_counted_in_the_month_its_stage_last_changed_not_the_month_it_was_created`; `a_missing_month_is_the_current_dhaka_month_and_a_bad_one_answers_422`; `TheDhakaMonthWindowTests.the_month_is_parsed_in_the_yyyy_mm_format` (unit) |
| AC22.6 | The open-lead count uses the system's definition of an open lead (ADR 0017 GR-035 — new, contacted, quotation) | `the_report_gives_won_open_and_lost_per_salesperson_with_zero_rows_and_team_scope` (contacted + quotation count as open; HTTP, SQLite) |
| AC23.1 | A lead moved to contacted shows its first-contact speed | `the_month_first_contacts_keep_never_contacted_leads_with_no_speed` (HTTP, SQLite) |
| AC23.2 | A lead never moved to contacted appears with no speed, and is not silently dropped | `the_month_first_contacts_keep_never_contacted_leads_with_no_speed` (HTTP, SQLite) |
| AC23.3 | Of two leads, the sooner-contacted one shows the smaller speed, so the figure orders the leads correctly | `TheFirstContactSpeedTextTests.the_sooner_contacted_lead_shows_the_smaller_speed` (unit) |
| AC23.4 | The speed's start point and unit follow the rule the team set (ADR 0006/0017 — working time from assignment to first contact, in hours and minutes) | `TheFirstContactSpeedTextTests.the_text_reads_hours_and_minutes_rounded_to_the_minute` (theory, 7 cases); `only_working_hours_count_between_assignment_and_contact`; `the_rounding_is_half_to_even`; `the_month_first_contacts_keep_never_contacted_leads_with_no_speed` (HTTP, SQLite) |
| AC24.1 | A salesperson with a monthly target reads that target for the current month | `the_caller_reads_their_own_months_target_and_won_revenue` (HTTP, SQLite) |
| AC24.2 | A salesperson with won leads reads their won revenue against the target | `the_caller_reads_their_own_months_target_and_won_revenue` (HTTP, SQLite) |
| AC24.3 | A salesperson with no target set sees a statement that none is set, not a misleading zero | `no_target_row_answers_null_and_the_won_revenue_is_zero_text` (HTTP, SQLite; `target` is `null`, never `0`) |
| AC24.4 | A salesperson asking for a colleague's target or revenue gets 404 | — no route to test (Issues) |
| AC24.5 | Any amount shown anywhere is in taka (BDT) and carries its sign, and none is rendered without one (ADR 0025 — the API sends plain decimal text; the sign is the client's) | `TheDhakaMonthWindowTests.money_is_plain_decimal_text_with_two_decimals` (theory, 3 cases, unit) |
| AC24.6 | Won revenue is the sum the team chose to count (GR-072 — won leads only; a lead counts in the Dhaka month its stage last changed) | `the_caller_reads_their_own_months_target_and_won_revenue`; `the_dhaka_month_boundary_decides_which_month_a_won_lead_counts_in` (HTTP, SQLite) |
| AC24.7 | The month for a salesperson's target follows the system's month boundary (Dhaka midnight, UTC+6) | `the_dhaka_month_boundary_decides_which_month_a_won_lead_counts_in` (HTTP, SQLite); `a_missing_month_is_the_current_dhaka_month_and_a_bad_one_answers_422` (HTTP, SQLite); `TheDhakaMonthWindowTests.the_month_window_runs_from_dhaka_midnight_to_dhaka_midnight_in_utc`; `a_missing_month_is_the_current_dhaka_month` (unit) |

Rulings tested outside the criteria table:

| Rule | Test |
|---|---|
| ADR 0013 — the owner and the operator are denied `GET /targets/me` → 403; no cookie → 401 | `the_owner_and_operator_get_403_and_no_cookie_gets_401` (HTTP, SQLite) |
| ADR 0013 / GR-012 — a salesperson and an operator are denied `GET /reports/leads` → 403; no cookie → 401 | `a_salesperson_or_operator_reading_the_report_gets_403_and_no_cookie_gets_401` (HTTP, SQLite) |
| ADR 0025 — the `targets` table refuses a second row for the same person and month (UNIQUE) and a month that is not `yyyy-MM` (CHECK) | `the_database_refuses_a_duplicate_target_and_a_month_that_is_not_yyyy_mm` (HTTP-free, SQLite) |
| ADR 0025 — a target refuses a month that is not `yyyy-MM` before it reaches the database | `TheDhakaMonthWindowTests.a_target_refuses_a_month_that_is_not_yyyy_mm` (unit) |
| ADR 0025 — the report's month is the `yyyy-MM` asked for and the Dhaka window ends at Dhaka midnight (not UTC midnight) | `TheDhakaMonthWindowTests.the_month_window_runs_from_dhaka_midnight_to_dhaka_midnight_in_utc`; `a_december_window_ends_in_the_next_year` (unit) |
| ADR 0025 — a bad `month=` answers 422 naming `month`; a missing one is the current Dhaka month | `a_missing_month_is_the_current_dhaka_month_and_a_bad_one_answers_422` (HTTP, SQLite) |

## What the coverage will not cover

- **The assignment behind the numbers.** The owner every lead carries is written by bolt 004 inside
  the `SERIALIZABLE` lock; these tests seed the owners directly. A report test cannot repair an
  owner that was never written.
- **The lock.** This bolt takes no lock, so it needs no SQL Server fixture for concurrency.
  `SqliteApiFactory` serves the HTTP, validation, 422 and 404 checks; `SqlServerApiFactory` is
  skipped unless `ConnectionStrings__Sutoli` is set and belongs to bolt 004.
- **The month boundary on SQL Server.** `date` is a first-class type in SQL Server, which the
  boundary depends on. The schema under SQLite is built from the model with `EnsureCreated()`, not
  from the migrations, so a boundary test that passes on SQLite has not proved a SQL Server date
  rule.
- **The sign on screen.** AC24.5 says no amount is rendered without its sign. ADR 0025 sends money
  as plain decimal text (no sign, no grouping) and the client renders the taka sign; this bolt
  tests the text shape only. The rendering belongs to bolt 006's surface.
- **AC24.4.** `GET /targets/me` has no parameter for another person, so no request can ask for a
  colleague's target or revenue. The guard refuses a route the brief does not name; the answer for
  a colleague is untestable through this route. The row stays `—`.

## Issues found

1. **Shared-class database and the seeded target.** The target tests live in one class fixture on
   one SQLite database; each test seeds its own employees and targets, and the clock is reset in
   each test that reads "the current month". The duplicate-target test calls `SaveChangesAsync`
   through a fresh scope on the same database and relies on the UNIQUE constraint, not on a
   captured entity.
2. **No route for AC24.4.** Listed above.
3. **No build, test, lint or format run by the agent.** The suite is unverified until the human
   runs `dotnet build SutoliTees.slnx`, `dotnet test SutoliTees.slnx` and `make test-api`.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC22.2`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **AC22.2 and AC23.2 are the same shape of rule, and both are silent failures.** A missing
  salesperson and a dropped lead both look like a correct report; only a test that asserts the row
  is present catches them.
- **AC24.3 is why "no target" is not zero.** The API answers `target: null`; a zero target against
  zero revenue reads as a salesperson who missed their target, when in fact nobody set one.
- **Money is compared as text, never as a number.** `TheDhakaMonthWindowTests` and the HTTP tests
  assert `"500000.00"`, `"120000.50"`, `"0.00"` — invariant dot, two decimals, no grouping.
- **The Dhaka month boundary is tested at the minute it matters**: `2026-12-31 18:30Z` is
  `2027-01-01 00:30` Dhaka and belongs to 2027-01; `17:30Z` (23:30 Dhaka) belongs to 2026-12.
