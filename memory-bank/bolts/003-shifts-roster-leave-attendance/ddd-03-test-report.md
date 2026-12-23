# Test report — bolt 003-shifts-roster-leave-attendance

## Status

**Not run — the API has no business code.** This bolt is `planned` and no stage has started;
`SutoliTeesDbContext` declares no `DbSet` and `src/api` maps only `GET /health`, so no rule this
bolt owns is implemented. Every number below
is a placeholder, and every test name is absent on purpose: a test name is written when the test
exists, not before. `aidlc-docs/qa-checkpoints.md` carries 141 checkpoints, one per acceptance
criterion, and every checkpoint must end up as a named test — the name of that test is the
checkpoint's name.

## The numbers

| Measure | Value |
|---|---|
| Stories implemented | — |
| Acceptance criteria met | — |
| Tests written | — |
| Tests passing | — |
| Tests failing | — |
| API coverage | — |
| Coverage target | 80% — a target, not a measurement |

The coverage target is the module's own number from `aidlc-docs/qa-checkpoints.md` §6. **No coverage
report has been produced, because no build, test suite, lint or coverage run has been performed.**
Whether the targets are binding is GR-076.

## The criteria, and the test that proves each

Every acceptance criterion of this bolt's five stories. The Test column stays `—` until the test
exists and is named after the criterion it proves.

| Criterion | Rule | Test |
|---|---|---|
| AC10.1 | A leave request naming its start and end is stored in the pending state | — |
| AC10.2 | A pending leave request approved by an approver becomes approved — `Blocked: BRD OQ-30` | — |
| AC10.3 | A pending leave request does **not** make its person absent, because only approved leave does | — |
| AC10.4 | A leave request whose end is earlier than its start answers 422 naming the end field, and nothing is stored | — |
| AC10.5 | An approved leave request makes its person absent for the working days it covers | — |
| AC10.6 | A leave request asked for by someone outside that employee's scope answers 404 | — |
| AC11.1 | A leave request covering a Friday and a Saturday counts neither day, because they are the weekend | — |
| AC11.2 | A leave request covering only working days counts each working day once | — |
| AC11.3 | A pending leave request leaves the person present | — |
| AC11.4 | A refused leave request leaves the person present | — |
| AC11.5 | A cancelled leave request leaves the person present — `Blocked: BRD OQ-31` | — |
| AC11.6 | An approved leave request makes the person absent on a working day it covers | — |
| AC11.7 | Approving leave moves none of that person's open leads — `Blocked: SRS OQ-31` | — |
| AC12.1 | An employee who is not checked in stores an attendance record with the moment of check-in | — |
| AC12.2 | A checked-in employee stores the moment of check-out on the same attendance record | — |
| AC12.3 | An employee who has checked out while the shift is still running counts as away | — |
| AC12.4 | An employee who has not checked in counts as away | — |
| AC12.5 | A second check-in while already checked in is refused and no second record is stored — `Blocked: SRS OQ-12` / GR-052 | — |
| AC12.6 | An employee asking for another person's attendance record gets 404 | — |
| AC12.7 | An employee not rostered for a shift running now checks in under the roster rule — `Blocked: BRD OQ-32` | — |
| AC13.1 | Exactly the two shifts exist: 10:00–16:00 and 16:00–22:00 | — |
| AC13.2 | Reading the roster for a week states who works which day and which shift — `Blocked: SRS OQ-09` | — |
| AC13.3 | A roster entry for a person with approved leave covering that day is refused and nothing is stored — `Blocked: BRD OQ-33` / GR-045 | — |
| AC13.4 | A roster entry for a person with a **pending** leave request covering that day is accepted | — |
| AC13.5 | A refused roster entry is a rejection, not a warning: no partial entry, and the roster is unchanged | — |
| AC13.6 | A person outside the allowed scope asking for the roster gets the scope rule's answer — `Blocked: SRS OQ-25` / GR-012 | — |
| AC14.1 | A second entry conflicting with an existing one for the same person is refused and no second entry is stored — `Blocked: SRS OQ-11` / GR-044 | — |
| AC14.2 | A refusal for a conflict is a rejection, not a warning, and the existing entry is unchanged | — |
| AC14.3 | An entry on a different day is accepted, so the refusal covers only the conflict | — |
| AC14.4 | A refused roster entry answers with a status the module rules permit — `Blocked: BRD OQ-33` / GR-045 | — |

## What the coverage will not cover

- **The lock.** The check-in that releases a waiting lead takes bolt 004's `SERIALIZABLE` lock
  (ADR 0010), so the release's concurrency test belongs to bolt 004. `SqlServerApiFactory` is
  skipped unless `ConnectionStrings__Sutoli` is set; `SqliteApiFactory` serves the CRUD, validation,
  422 and 404 majority here.
- **SQLite's date handling.** `date` is a first-class type in SQL Server, which the roster and the
  leave counting depend on. The schema under SQLite is built from the model with `EnsureCreated()`,
  not from the migrations, so a date-boundary test that passes on SQLite has not proved a SQL Server
  date rule.
- **Anything a blocked criterion leaves undecided.** A criterion carrying `Blocked:` is a real
  obligation with an unwritten body — not a criterion that may be skipped, and not one an agent
  resolves.
- **The refusal status codes.** AC13.3, AC14.1 and AC14.4 cannot assert a status code until GR-045
  and GR-052 are answered; asserting one would be inventing a ruling.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC11.1`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **AC11.3, AC11.4 and AC11.5 are a set, not three tests of one thing.** Together they prove that
  only the approved state makes a person absent; any one of them alone would still pass with the
  rule inverted to "any leave request makes a person absent".
- **AC12.3 is the criterion bolt 004 reads.** A checked-out salesperson counts as away mid-shift, so
  a test that only checks the end of the shift would pass with the mid-shift rule deleted.
