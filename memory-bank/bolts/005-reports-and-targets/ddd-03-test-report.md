# Test report — bolt 005-reports-and-targets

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

Every acceptance criterion of this bolt's three stories. The Test column stays `—` until the test
exists and is named after the criterion it proves.

| Criterion | Rule | Test |
|---|---|---|
| AC22.1 | For a month, the report gives per salesperson the count of won, open and lost leads | — |
| AC22.2 | A salesperson with no leads in the month appears with zero for all three, rather than being missing | — |
| AC22.3 | A manager's report covers only that manager's team — `Blocked: BRD OQ-27` / GR-014 | — |
| AC22.4 | A salesperson asking for the report gets the scope rule's answer — `Blocked: SRS OQ-25` / GR-012 | — |
| AC22.5 | The month value is read in the format the system uses — `Blocked: SRS OQ-10` / GR-029, GR-030 | — |
| AC22.6 | The open-lead count uses the system's definition of an open lead — `Blocked: SRS OQ-37` / GR-035 | — |
| AC23.1 | A lead moved to contacted shows its first-contact speed | — |
| AC23.2 | A lead never moved to contacted appears with no speed, and is not silently dropped | — |
| AC23.3 | Of two leads, the sooner-contacted one shows the smaller speed, so the figure orders the leads correctly | — |
| AC23.4 | The speed's start point and unit follow the rule the team set — `Blocked: SRS OQ-33` / GR-071 | — |
| AC24.1 | A salesperson with a monthly target reads that target for the current month — `Blocked: SRS OQ-20` | — |
| AC24.2 | A salesperson with won leads reads their won revenue against the target | — |
| AC24.3 | A salesperson with no target set sees a statement that none is set, not a misleading zero | — |
| AC24.4 | A salesperson asking for a colleague's target or revenue gets 404 | — |
| AC24.5 | Any amount shown anywhere is in taka (BDT) and carries its sign, and none is rendered without one — `Blocked: BRD OQ-38` / GR-058 | — |
| AC24.6 | Won revenue is the sum the team chose to count — `Blocked: SRS OQ-18` / GR-018 | — |
| AC24.7 | The month for a salesperson's target follows the system's month boundary — `Blocked: SRS OQ-10` / GR-029 | — |

## What the coverage will not cover

- **The assignment behind the numbers.** The owner every lead carries is written by bolt 004 inside
  the `SERIALIZABLE` lock. A report test cannot repair an owner that was never written, and a report
  that looks right on seeded data proves nothing about the assignment path.
- **The lock.** This bolt takes no lock, so it needs no SQL Server fixture for concurrency.
  `SqliteApiFactory` serves the CRUD, validation, 422 and 404 majority; `SqlServerApiFactory` is
  skipped unless `ConnectionStrings__Sutoli` is set and belongs to bolt 004.
- **The month boundary on SQLite.** `date` is a first-class type in SQL Server, which the boundary
  depends on. The schema under SQLite is built from the model with `EnsureCreated()`, not from the
  migrations, so a boundary test that passes on SQLite has not proved a SQL Server date rule.
- **GR-072, the brief's single "You decide" item.** Whether won revenue counts won leads or confirmed
  orders is answered by a human, with its reason written in the SRS. **Do not build against either
  reading**, so AC24.6 has no runnable body until it lands.
- **Anything a blocked criterion leaves undecided.** A criterion carrying `Blocked:` is a real
  obligation with an unwritten body — not a criterion that may be skipped, and not one an agent
  resolves. Seven of this bolt's seventeen criteria are in that state.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC22.2`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **AC22.2 and AC23.2 are the same shape of rule, and both are silent failures.** A missing
  salesperson and a dropped lead both look like a correct report; only a test that asserts the row
  is present catches them.
- **AC24.3 is why "no target" is not zero.** A zero target against zero revenue reads as a
  salesperson who missed their target, when in fact nobody set one.
- **AC24.5 covers the whole app, not only this bolt.** The rule is that no amount anywhere is
  rendered without its sign and none as a float, so the front end's rendering belongs to bolt 006's
  surface while the amount's type belongs here — GR-057.
