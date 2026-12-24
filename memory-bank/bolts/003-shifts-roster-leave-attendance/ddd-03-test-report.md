# Test report — bolt 003-shifts-roster-leave-attendance

## Status

**Run 2026-12-24 on the host, at `ff84113`.** Every number below is a measurement taken with
.NET SDK 10.0.405 on this machine against the committed tree — the two compile fixes are now in
`HEAD` (`08772a4`), so no throwaway copy was needed.

| Measure | Value |
|---|---|
| Stories implemented | 5 of 5 — code written and running; the bolt is not closed |
| Acceptance criteria with a test | 29 of 30; AC11.7 is not provable, and AC12.6 is proved only as far as the existing routes reach |
| Tests written | 25 in this bolt's five unit files, 39 in its three API files |
| Unit suite | 79 passed, 0 failed, 0 skipped (the whole project, not this bolt alone) |
| This bolt's API classes | 39 passed, 0 failed, 0 skipped |
| Full API suite | 54 passed, 8 skipped, 2 failed — 64 total |
| Build, warnings as errors | 0 warnings, 0 errors, all three projects |
| `dotnet format --verify-no-changes` | clean, all three projects |
| `dotnet ef migrations has-pending-model-changes` | no changes — tool restored from `.config/dotnet-tools.json`, EF Core 10.0.16, process-local design-time connection string |
| `node scripts/guard-scope.mjs --all` | 305 files, no drift |
| `node scripts/guard-scope.mjs --selftest` | 17 cases, every rule bites |
| API coverage, this bolt's own files | 100% — every line of the four entities, four configurations, the contracts, the three endpoint files and the three repositories is hit by a test |
| API coverage, whole API | 84.25% of lines across both suites, 88.03% once the exclusions in `coverlet.runsettings` are applied; the 80% target is GR-076's open question, so this is a measurement and not a verdict |

The 8 skips need `ConnectionStrings__Sutoli` and belong to bolts 001 and 002. The 2 failures are both
in `OpenApiDocumentTests`, which is not this bolt's test:

- `the_running_app_serves_its_api_docs` — `appsettings.Testing.json` sets `Swagger:Enabled` to
  `false`, so the running app answers 404.
- `the_committed_document_matches_the_generated_one` — `docs/api/openapi.yaml` does not exist.

Both files are Tareq's. This bolt cannot close while they fail.

## The criteria, and the test that proves each

A test exists only where a rule or a criterion states the behaviour. A test that would still pass
with the rule deleted is not written.

| Criterion | Rule | Test |
|---|---|---|
| AC10.1 | A leave request naming its start and end is stored pending | `a_request_is_stored_in_the_pending_state` (API); `a_new_request_is_pending_and_carries_its_working_day_count` (unit) |
| AC10.2 | A pending request approved by an approver becomes approved | `a_sales_manager_approves_a_pending_request`, `the_owner_approves_a_pending_request`, `an_owner_approving_their_own_request_is_refused` (API) |
| AC10.3 | A pending request does not make its person absent | `the_owner_lists_their_own_pending_request` (API); `a_pending_request_does_not_make_the_person_absent` (unit) |
| AC10.4 | An end earlier than its start answers 422 naming the end field, and nothing is stored | `an_end_earlier_than_the_start_answers_422_naming_the_end_field` (API); `an_end_earlier_than_the_start_is_refused_naming_the_end_field`, `a_missing_start_and_end_are_both_named_in_one_answer`, `an_end_on_the_start_day_is_accepted` (unit) |
| AC10.5 | An approved request makes its person absent for the working days it covers | `an_entry_on_a_day_the_approved_leave_does_not_cover_is_accepted` (API); `an_approved_request_makes_the_person_absent` (unit) |
| AC10.6 | A request asked for from outside that employee's scope answers 404 | `a_salesperson_approving_someone_elses_request_gets_404`, `a_missing_request_and_a_request_the_caller_may_not_see_answer_with_the_same_body`, `a_person_lists_only_their_own_requests` (API) |
| AC11.1 | A request covering a Friday and a Saturday counts neither | `a_request_covering_friday_and_saturday_counts_neither`, `a_request_spanning_the_weekend_counts_only_the_working_days` (unit) |
| AC11.2 | A request covering only working days counts each once | `a_request_covering_only_working_days_counts_each_once`, `a_request_for_one_working_day_counts_one` (unit) |
| AC11.3 | A pending request leaves the person present | `a_person_with_pending_leave_that_day_is_accepted` (API); `a_pending_request_does_not_make_the_person_absent` (unit) |
| AC11.4 | A refused request leaves the person present | `a_leave_state_other_than_approved_does_not_make_the_person_absent` (API, `refused`) |
| AC11.5 | A cancelled request leaves the person present | `a_leave_state_other_than_approved_does_not_make_the_person_absent` (API, `cancelled`) |
| AC11.6 | An approved request makes the person absent on a working day it covers | `an_approved_request_makes_the_person_absent` (unit) |
| AC11.7 | Approving leave moves none of that person's open leads | **not provable** — GR-040 says it reassigns them and is blocked on GR-037 and GR-053; no assignment seam exists |
| AC12.1 | A person who is not checked in stores an attendance record | `a_check_in_stores_an_attendance_record` (API); `a_check_in_stores_the_moment_in_utc_whatever_offset_it_arrives_in`, `a_person_who_has_not_checked_out_is_still_at_work` (unit) |
| AC12.2 | The check-out is stored on the same record | `a_check_out_is_stored_on_the_same_record` (API); `the_check_out_is_stored_on_the_same_record_as_the_check_in` (unit) |
| AC12.3 | A person who has checked out while the shift runs counts as away | `a_person_who_has_checked_out_is_away_even_while_the_shift_runs` (unit); `a_person_who_has_checked_out_can_check_in_again` (API) |
| AC12.4 | A person who has not checked in counts as away | `a_check_out_with_no_open_check_in_is_refused` (API) |
| AC12.5 | A second check-in is refused and no second record is stored | `a_second_check_in_while_checked_in_answers_409_and_stores_nothing` (API) |
| AC12.6 | Asking for another person's attendance record answers 404 | `a_caller_we_do_not_know_answers_404_rather_than_creating_a_record` (API) — **partial.** The brief names no path that reads one attendance record, so the rule is reachable only through the two routes that exist: an unknown caller, and a check-out that finds no open record |
| AC12.7 | A person not rostered for a running shift checks in | `a_check_in_stores_an_attendance_record` (API) — GR-034 rules that no roster entry is required, and the person in that test has none |
| AC13.1 | Exactly the two shifts exist | `the_week_read_returns_exactly_the_two_shifts` (API) |
| AC13.2 | The week read states who works which day and which shift | `the_week_read_states_who_works_which_day_and_which_shift`, `a_missing_week_reads_the_current_dhaka_week` (API); `TheRosterWeekRunsSundayToThursdayTests` (unit, 5 cases) |
| AC13.3 | An entry for a person on approved leave that day is refused and nothing is stored | `a_person_on_approved_leave_that_day_is_refused_with_409_and_nothing_is_stored` (API) |
| AC13.4 | An entry for a person with pending leave that day is accepted | `a_person_with_pending_leave_that_day_is_accepted` (API) |
| AC13.5 | A refusal is a rejection: no partial entry, roster unchanged | `a_refusal_names_the_field_and_writes_no_partial_entry` (API) |
| AC13.6 | A person outside the allowed scope asking for the roster gets the scope rule's answer | `an_operator_reads_the_whole_roster` (API) — GR-020 rules that every employee reads the whole roster |
| AC14.1 | A second entry conflicting with an existing one is refused and none is stored | `the_same_person_in_both_shifts_on_one_date_is_refused_with_422`, `a_second_identical_entry_is_refused_with_422` (API) |
| AC14.2 | A conflict refusal leaves the existing entry unchanged | `a_refused_second_shift_leaves_the_first_entry_unchanged` (API) |
| AC14.3 | An entry on a different day is accepted | `the_same_person_on_a_different_day_is_accepted` (API) |
| AC14.4 | A refused entry answers with a status the module rules permit | asserted in AC13.3 and AC14.1 — 409 and 422, both ruled by GR-045 |

Ten further API tests prove rules the criteria do not carry: `a_week_written_in_another_format_answers_422_naming_the_week_field`
(GR-030), `the_week_read_returns_one_page_of_entries` and `the_leave_list_returns_one_page_of_requests`
(GR-079), `an_entry_for_an_employee_that_does_not_exist_answers_422_naming_the_field`
(§Build item 8), and — added on 2026-12-24, because no test proved them —
`an_entry_on_a_weekend_day_is_refused_with_422_naming_the_date_field` (GR-028),
`an_entry_without_an_employee_answers_422_naming_the_employee_field`,
`an_entry_without_a_shift_answers_422_naming_the_shift_field`,
`an_entry_for_a_shift_that_does_not_exist_answers_422_naming_the_shift_field` and
`an_entry_without_a_date_answers_422_naming_the_date_field` (§Build item 8).

Without the four field checks a malformed body reaches the database and the foreign key fails, which
is a 500 rather than a 422 naming the field. The same pass deleted
`LeaveRequestRepository.GetVisibleForUpdateAsync`: no caller used it, and the approval path reads
through `GetForApprovalAsync`.

## What was not run

- **The SQL Server fixtures.** `SqlServerApiFactory` skips unless `ConnectionStrings__Sutoli` is set,
  and it was not. The E03 tests ran on SQLite only.
- **The 8 skipped tests.** They belong to bolts 001 and 002 and need the same connection string. A
  green run with skips is not evidence that they pass.
- **The `scope` CI job.** It has not run — nothing has been pushed. The pre-commit hook's scope,
  secret, format and warning-as-error gates did run on every commit in this bolt.

## What the coverage will not cover

- **The lock.** The check-in that releases a waiting lead takes bolt 004's `SERIALIZABLE` lock
  (ADR 0010), so the release's concurrency test belongs to bolt 004. SQLite serialises writes, so a
  concurrency test here would pass with no lock at all.
- **SQLite's date handling.** The schema under SQLite is built from the model with `EnsureCreated()`,
  not from the migration, so a date-boundary test that passes on SQLite has not proved a SQL Server
  `date` rule. The migration itself is checked only by `has-pending-model-changes`.
- **The `refused` and `cancelled` writers.** No endpoint writes those two states, because the scope
  guard refuses `/refuse` and `/cancel` and has no skip flag. AC11.4 and AC11.5 are proved by storing
  the state directly, which proves the absence rule and not a writer.
- **The two proposed statuses.** Self-approval answers 403 and a check-out with no open check-in
  answers 409; both are asserted, and both are proposals rather than rulings.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing here exists to raise a number.
- **Every test carries the criterion id in a comment above it** and is named after what it proves —
  `memory-bank/standards/coding-standards.md` §Testing.
- **AC11.3, AC11.4 and AC11.5 are a set, not three tests of one thing.** Together they prove that
  only the approved state makes a person absent; any one alone would still pass with the rule
  inverted to "any leave request makes a person absent".
- **AC12.3 is the criterion bolt 004 reads.** A checked-out salesperson counts as away mid-shift, so a
  test that only checked the end of the shift would pass with the mid-shift rule deleted.
- **The leave-list page test asserts the count and not the order.** GR-079's two rulings of
  2026-12-23 disagree on the default sort, and no agent picks between them.
