# Test report — bolt 001-access-and-reference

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

Every acceptance criterion of this bolt's four stories. The Test column stays `—` until the test
exists and is named after the criterion it proves.

| Criterion | Rule | Test |
|---|---|---|
| AC1.1 | An employee submitted with a role, a seniority and a login is stored carrying all three | — |
| AC1.2 | An employee read back returns the role, the seniority and the login identifier exactly as stored | — |
| AC1.3 | An employee submitted with no role answers 422 naming the role field, and nothing is stored | — |
| AC1.4 | A role outside the four answers 422 naming the role field, and nothing is stored | — |
| AC1.5 | A list of employees that outgrows one page is paged — `Blocked: SRS OQ-30` / GR-079 | — |
| AC1.6 | An employee name written in Bangla round-trips unchanged | — |
| AC2.1 | A person with a login signs in and the server knows their role — `Blocked: SRS OQ-06` | — |
| AC2.2 | The stored password is not held in plain text — `Blocked: SRS OQ-06` | — |
| AC2.3 | An unsigned caller answers 401 on every route | — |
| AC2.4 | A route the caller's role does not allow is refused before reaching the data — `Blocked: SRS OQ-25` / GR-012 | — |
| AC2.5 | A wrong password does not reveal whether the login identifier exists | — |
| AC2.6 | The role check runs on the server, so the same call without the browser is refused identically — `Blocked: SRS OQ-25` | — |
| AC3.1 | A customer is stored and read back | — |
| AC3.2 | A customer's history is shown alongside the customer — `Blocked: BRD OQ-37` | — |
| AC3.3 | Every lead of a customer appears in its history, not only the most recent one | — |
| AC3.4 | A customer name is returned exactly as saved, in Bangla or in English | — |
| AC4.1 | A lead owned by salesperson A, asked for by salesperson B, answers 404 | — |
| AC4.2 | A lead identifier that does not exist answers 404 with a body indistinguishable from AC4.1's | — |
| AC4.3 | A record belonging to someone outside a manager's team answers 404 — `Blocked: BRD OQ-27` / GR-014 | — |
| AC4.4 | A salesperson's list contains only that salesperson's own leads | — |
| AC4.5 | The owner's answer follows the owner's scope — `Blocked: SRS OQ-26` / GR-013 | — |

## What the coverage will not cover

- **The connecting auth commit.** ADR 0011 keeps every route open, so AC2.3's 401 path cannot pass
  until that commit lands. It is added back there, not faked here.
- **Anything a blocked criterion leaves undecided.** A criterion carrying `Blocked:` is a real
  obligation with an unwritten body — not a criterion that may be skipped, and not one an agent
  resolves. Six of this bolt's criteria are in that state.
- **Concurrency.** This bolt holds no lock, so it needs no SQL Server fixture. `SqliteApiFactory`
  serves the CRUD, validation, 422 and 404 majority; `SqlServerApiFactory` is skipped unless
  `ConnectionStrings__Sutoli` is set and belongs to bolt 004.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC1.4`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **AC4.1 and AC4.2 must be proved together.** A test that checks only the status code would still
  pass if the two bodies differed, and a body that differs leaks that a record exists.
