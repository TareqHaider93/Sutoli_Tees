# Test report — bolt 003-shifts-roster-leave-attendance

## Status

**Pass 1 written, not run by the agent.** All five stories have tests: 29 of the 30 acceptance
criteria have a named test; AC12.6 has no route to test (see Issues). **Ran locally? No.** The
human runs the suite; `dotnet build`/`dotnet test` is not run by the agent. The bolt stays
`in-progress`; the next pass is `model`.

## The numbers

| Measure | Value |
|---|---|
| Stories implemented | 5 of 5 (stories 010–014, pass 1 implement) |
| Acceptance criteria met | 29 of 30 written; AC12.6 has no route (Issues) |
| Tests written | 19 methods, 23 cases: 3 unit methods (4 cases), 3 repository methods (6 cases), 13 HTTP methods (13 cases) |
| Tests passing | — not run by the agent |
| Tests failing | — not run by the agent |
| API coverage | — no coverage report has been produced |
| Coverage target | 80% — a target, not a measurement (GR-076) |

The coverage target is the module's own number from `aidlc-docs/qa-checkpoints.md` §6. **No coverage
report has been produced, because no build, test suite, lint or coverage run has been performed.**
Whether the targets are binding is GR-076.

## The criteria, and the test that proves each

Every acceptance criterion of this bolt's five stories, and the named test that proves it.

| Criterion | Rule | Test |
|---|---|---|
| AC10.1 | A leave request naming its start and end is stored in the pending state | `an_employee_requests_leave_and_an_approver_approves_it` (HTTP, SQLite) |
| AC10.2 | A pending leave request approved by an approver becomes approved | `an_employee_requests_leave_and_an_approver_approves_it` (HTTP, SQLite) |
| AC10.3 | A pending leave request does **not** make its person absent, because only approved leave does | `only_approved_leave_makes_a_person_absent` (theory over the four statuses; repository, SQLite) |
| AC10.4 | A leave request whose end is earlier than its start answers 422 naming the end field, and nothing is stored | `a_leave_request_ending_before_it_starts_is_refused_naming_end` (unit). The code word is waiting on a ruling and is not asserted |
| AC10.5 | An approved leave request makes its person absent for the working days it covers | `only_approved_leave_makes_a_person_absent` (approved case; repository, SQLite) |
| AC10.6 | A leave request asked for by someone outside that employee's scope answers 404 | `a_leave_request_outside_scope_answers_404` (HTTP, SQLite) |
| AC11.1 | A leave request covering a Friday and a Saturday counts neither day, because they are the weekend | `a_leave_request_covering_a_friday_and_a_saturday_counts_neither` (unit) |
| AC11.2 | A leave request covering only working days counts each working day once | `a_leave_request_covering_only_working_days_counts_each_once` (unit) |
| AC11.3 | A pending leave request leaves the person present | `only_approved_leave_makes_a_person_absent` (pending case; repository, SQLite) |
| AC11.4 | A refused leave request leaves the person present | `only_approved_leave_makes_a_person_absent` (refused case; repository, SQLite) |
| AC11.5 | A cancelled leave request leaves the person present | `only_approved_leave_makes_a_person_absent` (cancelled case; repository, SQLite) |
| AC11.6 | An approved leave request makes the person absent on a working day it covers | `only_approved_leave_makes_a_person_absent` (approved case; repository, SQLite) |
| AC11.7 | Approving leave moves none of that person's open leads | `approving_leave_moves_none_of_that_persons_open_leads` (HTTP, SQLite) |
| AC12.1 | An employee who is not checked in stores an attendance record with the moment of check-in | `an_employee_checks_in_and_checks_out_on_the_same_record` (HTTP, SQLite) |
| AC12.2 | A checked-in employee stores the moment of check-out on the same attendance record | `an_employee_checks_in_and_checks_out_on_the_same_record` (HTTP, SQLite) |
| AC12.3 | An employee who has checked out while the shift is still running counts as away | `a_checked_out_or_not_checked_in_person_is_away_mid_shift` (repository, SQLite; the `AtWorkRule`) |
| AC12.4 | An employee who has not checked in counts as away | `a_checked_out_or_not_checked_in_person_is_away_mid_shift` (repository, SQLite) |
| AC12.5 | A second check-in while already checked in is refused and no second record is stored | `a_second_check_in_answers_409_and_stores_no_second_record` (HTTP, SQLite; 409, ADR 0018 GR-052) |
| AC12.6 | An employee asking for another person's attendance record gets 404 | — no route exists in the brief's ten endpoints (Issues) |
| AC12.7 | An employee not rostered for a shift running now checks in under the roster rule | `a_check_in_without_a_roster_entry_for_a_running_shift_answers_not_rostered_now` (HTTP, SQLite; 422 `not_rostered_now`, ADR 0018 GR-034) |
| AC13.1 | Exactly the two shifts exist: 10:00–16:00 and 16:00–22:00 | `the_seed_stores_exactly_the_two_shifts` (HTTP fixture, SQLite) |
| AC13.2 | Reading the roster for a week states who works which day and which shift | `the_roster_for_a_week_lists_who_works_which_day_and_shift`; `a_non_monday_week_answers_not_a_monday` (HTTP, SQLite) |
| AC13.3 | A roster entry for a person with approved leave covering that day is refused and nothing is stored | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` (HTTP, SQLite; 422 `on_approved_leave`) |
| AC13.4 | A roster entry for a person with a **pending** leave request covering that day is accepted | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` (HTTP, SQLite) |
| AC13.5 | A refused roster entry is a rejection, not a warning: no partial entry, and the roster is unchanged | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` (HTTP, SQLite) |
| AC13.6 | A person outside the allowed scope asking for the roster gets the scope rule's answer | `a_salesperson_reads_only_their_own_roster_entries` (HTTP, SQLite) |
| AC14.1 | A second entry conflicting with an existing one for the same person is refused and no second entry is stored | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` (HTTP, SQLite; 422 `already_rostered_that_day`) |
| AC14.2 | A refusal for a conflict is a rejection, not a warning, and the existing entry is unchanged | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` (HTTP, SQLite) |
| AC14.3 | An entry on a different day is accepted, so the refusal covers only the conflict | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` (HTTP, SQLite) |
| AC14.4 | A refused roster entry answers with a status the module rules permit | `the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field` (HTTP, SQLite; 422, ADR 0018 GR-045) |

Rulings tested outside the criteria table:

| Rule | Test |
|---|---|
| ADR 0013 — salesperson denied `POST /leave-requests/{id}/approve` → 403 | `a_salesperson_may_not_approve_leave` (HTTP, SQLite) |
| ADR 0013 — salesperson denied `POST /roster-entries` → 403 | `a_salesperson_may_not_add_a_roster_entry` (HTTP, SQLite) |
| ADR 0016 GR-033 — the repository write the per-minute job calls is idempotent | `closing_a_missed_check_out_at_shift_end_is_idempotent` (repository, SQLite) |

## What the coverage will not cover

- **The lock.** The check-in that releases a waiting lead takes bolt 004's `SERIALIZABLE` lock
  (ADR 0010), so the release's concurrency test belongs to bolt 004. `SqlServerApiFactory` is
  skipped unless `ConnectionStrings__Sutoli` is set; `SqliteApiFactory` serves the CRUD, validation,
  422 and 404 majority here.
- **SQLite's date handling.** `date` is a first-class type in SQL Server, which the roster and the
  leave counting depend on. The schema under SQLite is built from the model with `EnsureCreated()`,
  not from the migrations, so a date-boundary test that passes on SQLite has not proved a SQL Server
  date rule.
- **The per-minute job itself.** The design's SQL Server test
  `the_per_minute_job_closes_a_missed_check_out_idempotently` is not written: the job is bolt 004's
  `LeadDeadlineJob`, absent from this worktree. Only the repository write it calls
  (`AttendanceRepository.CloseAtShiftEndAsync`) is tested.
- **AC12.6.** No route reads an attendance record; the brief names none and guard rule 2 refuses a
  route the brief does not name. The row stays `—`.
- **Anything waiting on a ruling.** The waiting-on-ruling values are left unasserted (see Notes).

## Issues found

1. **`FixedClock` had no `Set` method** the `SqliteApiFactory` doc comment pointed at — a CS1574
   warning, which fails the build under `TreatWarningsAsErrors`. Added
   `public void Set(DateTimeOffset now) => UtcNow = now;`.
2. **Shift instants and "running now".** The seeded shifts are stored as single UTC instants on
   2026-01-01 (04:00–10:00Z and 10:00–16:00Z), and `HasEntryForRunningShiftAsync` compares full UTC
   instants (`start_at <= now < end_at`). The attendance tests pin the clock to mid-shift,
   `2026-01-01T05:00:00Z` (11:00 Dhaka), with roster day `2026-01-01`. Whether a shift repeats
   daily is not ruled; flagged, not invented.
3. **Test placement.** The design planned DB-backed "unit" tests in `SutoliTees.Tests`, which has no
   EF SQLite reference. `only_approved_leave_makes_a_person_absent`,
   `a_checked_out_or_not_checked_in_person_is_away_mid_shift` and the seed test live in
   `SutoliTees.Api.Tests` on SQLite; the roster refusals are proved over HTTP in one test.
4. **Checked-in state literal.** Never asserted; `out` is asserted (ADR 0016 GR-033).

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC11.1`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **AC11.3, AC11.4 and AC11.5 are a set, not three tests of one thing.** Together they prove that
  only the approved state makes a person absent; any one of them alone would still pass with the
  rule inverted to "any leave request makes a person absent". They are the four cases of the one
  theory `only_approved_leave_makes_a_person_absent`.
- **AC12.3 is the criterion bolt 004 reads.** A checked-out salesperson counts as away mid-shift, so
  a test that only checks the end of the shift would pass with the mid-shift rule deleted.
- **Waiting on ruling — not asserted:** the 16:00 Dhaka / 10:00 UTC shift boundary (tests use a
  mid-shift instant); check-out with no open record; approving a non-pending request; the literal
  spelling of the checked-in state; a manager's roster write for a person outside their team; the
  code word for leave `end` earlier than `start` (field `end` is ruled, the code is not); GR-054
  remainder.
