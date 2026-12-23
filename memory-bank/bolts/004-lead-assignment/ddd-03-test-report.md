# Test report — bolt 004-lead-assignment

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
| Tests run against SQL Server | — |
| API coverage | — |
| Coverage target | 80% — a target, not a measurement |

The coverage target is the module's own number from `aidlc-docs/qa-checkpoints.md` §6. **No coverage
report has been produced, because no build, test suite, lint or coverage run has been performed.**
Whether the targets are binding is GR-076.

## The criteria, and the test that proves each

Every acceptance criterion of this bolt's seven stories — 48 criteria, the largest set in the
project. The Test column stays `—` until the test exists and is named after the criterion it proves.

| Criterion | Rule | Test |
|---|---|---|
| AC15.1 | With a salesperson rostered, checked in and not on approved leave, a new lead is assigned to one of them — `Blocked: SRS OQ-09` | — |
| AC15.2 | A salesperson not rostered for the current shift does not receive the lead — `Blocked: SRS OQ-09` | — |
| AC15.3 | A salesperson rostered but not checked in does not receive the lead — `Blocked: SRS OQ-32` | — |
| AC15.4 | A salesperson rostered and checked in but on approved leave covering today does not receive the lead | — |
| AC15.5 | A salesperson rostered but checked out while the shift runs does not receive the lead | — |
| AC15.6 | A salesperson with a pending, refused or cancelled leave request remains eligible | — |
| AC15.7 | With all three eligibility conditions holding for one salesperson, the lead has exactly one owner and never two | — |
| AC16.1 | A lead of 100 pieces or more goes to a senior salesperson when one is eligible | — |
| AC16.2 | A lead of exactly 100 pieces with a junior eligible and no senior eligible is **not** given to the junior | — |
| AC16.3 | A lead of 99 pieces may go to a junior salesperson | — |
| AC16.4 | A lead of 100 pieces or more whose only eligible salesperson is junior **waits** | — |
| AC16.5 | The seniority value used for the gate is the one on the employee record — `Blocked: SRS OQ-28` / GR-023 | — |
| AC17.1 | Of two eligible salespeople with different open-lead counts, the lead goes to the one with the fewest | — |
| AC17.2 | On a tie, the lead goes to the one who has waited longest since their last lead | — |
| AC17.3 | A salesperson who receives a lead gets an in-app notice — `Blocked: SRS OQ-07` / GR-053 | — |
| AC17.4 | The new lead is included in the receiver's open-lead count afterwards, so the next lead sees the updated figure | — |
| AC17.5 | An assigned lead holds exactly one owner and no lead carries two owners | — |
| AC17.6 | A salesperson who has never held a lead follows the rule for a person with no last lead — `Blocked: SRS OQ-41` / GR-039 | — |
| AC17.7 | The open-lead count covers the scope the rule uses — `Blocked: SRS OQ-37` / GR-035 | — |
| AC18.1 | With no eligible salesperson checked in, the lead waits and has no owner | — |
| AC18.2 | A waiting lead is never given to an ineligible person and never to a salesperson who has checked out | — |
| AC18.3 | When a lead is waiting, the sales manager gets an in-app notice — `Blocked: SRS OQ-07` / GR-053, `Blocked: SRS OQ-17` / GR-017 | — |
| AC18.4 | A waiting lead is given out when an eligible salesperson checks in | — |
| AC18.5 | A waiting lead keeps waiting when an ineligible person checks in | — |
| AC18.6 | Several waiting leads and several eligible check-ins give the leads out in a deterministic order — `Blocked: BRD OQ-21` | — |
| AC18.7 | The response to creating a waiting lead uses a status the module rules permit — `Blocked: SRS OQ-13` / GR-049 | — |
| AC19.1 | Two leads arriving at the same moment: the second sees the count that includes the first, so the fewest-open rule is not broken | — |
| AC19.2 | Two leads arriving at the same moment each end with exactly one owner | — |
| AC19.3 | The read of the open-lead counts and the write of the new owner happen inside one lock, not as two steps — the `SERIALIZABLE` transaction of `docs/adr/0010` | — |
| AC19.4 | The per-minute job moving a lead at the same moment a new lead arrives: neither sees the other's half-finished state — the same `SERIALIZABLE` transaction | — |
| AC19.5 | A check-in releasing a waiting lead at the same moment a new lead arrives: neither sees the other's half-finished state — the same `SERIALIZABLE` transaction | — |
| AC19.6 | An assignment writes exactly one `lead_owner_history` row, never two | — |
| AC20.1 | A lead assigned and not moved to contacted is due to move after 2 working hours of shift time | — |
| AC20.2 | A lead arriving at 21:30 on a Thursday is due at 11:30 on Sunday, exactly as the brief states | — |
| AC20.3 | A deadline falling across a Friday or a Saturday gets no shift hours from either day | — |
| AC20.4 | Time outside the shift hours 10:00–16:00 and 16:00–22:00 does not count towards the 2 working hours | — |
| AC20.5 | Dates and deadlines are judged in Dhaka time (UTC+6) | — |
| AC20.6 | A lead past its deadline moves to the next eligible salesperson and the sales manager is told — `Blocked: SRS OQ-07` / GR-053 | — |
| AC20.7 | The clock's start point follows the rule for where it starts — `Blocked: SRS OQ-15` / GR-036 | — |
| AC20.8 | The choice of the next person follows the rule for who "next eligible" is — `Blocked: SRS OQ-21` / GR-037 | — |
| AC21.1 | The background job runs every minute | — |
| AC21.2 | A lead past its 2-working-hour deadline without being moved to contacted is moved to the next eligible salesperson | — |
| AC21.3 | When the job moves a lead, the sales manager is told by an in-app notice — `Blocked: SRS OQ-07` / GR-053 | — |
| AC21.4 | A lead already moved by an earlier run is not moved a second time, so the job is idempotent per run | — |
| AC21.5 | A lead moved to contacted before its deadline is left alone | — |
| AC21.6 | The job's reassignment is taken inside the same lock as a new lead's assignment, so the job and a concurrent `POST /leads` cannot interleave | — |
| AC21.7 | A move by the job records a `lead_owner_history` row | — |
| AC21.8 | The job's scheduling mechanism is the one the team chose — `Blocked: SRS OQ-27` / GR-009 | — |

## What the coverage will not cover

- **Concurrency on SQLite proves nothing.** SQLite serialises writes at the file level, so a
  concurrency test on SQLite passes even with no lock at all. Story 019 and the per-minute job's
  tests **must** run against real SQL Server, through `SqlServerApiFactory`, which is skipped unless
  `ConnectionStrings__Sutoli` is set. `SqliteApiFactory` serves the fast CRUD, validation, 422 and
  404 majority. `make test-api` runs both inside compose.
- **A lock test that passes under both isolation levels proves nothing.** The lock test must also
  **fail** when the isolation level is dropped to the default — ADR 0010. A test written only to go
  green is a test that will not catch the drift it exists to catch.
- **The job's trigger.** AC21.1 and AC21.8 cannot assert a mechanism until GR-009 (the scheduling
  mechanism) and GR-008 (own container or second process) are answered. The intended shape is an
  in-process `BackgroundService` on a `PeriodicTimer` with one API instance in compose — intended,
  not decided.
- **The notice path, until the mechanism is chosen.** GR-053 leaves open how a notice is stored,
  delivered and read, and whether it is pulled, polled or pushed, so AC17.3, AC18.3, AC20.6 and
  AC21.3 have no runnable body yet. The notice is written **after** the commit, so a notice failure
  must never roll back an assignment that already succeeded.
- **Anything a blocked criterion leaves undecided.** A criterion carrying `Blocked:` is a real
  obligation with an unwritten body — not a criterion that may be skipped, and not one an agent
  resolves.

## Notes

- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number.
- **Every test carries the criterion id in a comment above it** (`// AC16.2`) and is named after the
  criterion it proves — `memory-bank/standards/coding-standards.md` §Testing.
- **The clock is injected, so a Dhaka-time boundary is tested at a fixed instant** rather than by
  mocking the system time. AC20.2 — the 21:30 Thursday → 11:30 Sunday example — is the test that
  catches a wrong reading of GR-027; under the wrong reading it fails in a way that looks like an
  off-by-one.
- **AC19.3, AC19.4 and AC19.5 are the lock's evidence, and they are the reason the SQL Server fixture
  exists.** All three callers — `POST /leads`, the per-minute job and the check-in that releases a
  waiting lead — must take the same lock, so each pair of concurrent callers is a separate test.
- **A deadlock victim (error 1205) answers 409** so the caller may retry, and nothing is written.
  That path needs a test that proves the retry is safe, not a test that proves the deadlock happens.
