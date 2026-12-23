# Test report — bolt 002-leads-and-lifecycle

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
| AC5.1 | A lead submitted with a customer, quantity, sizes, colours and deadline is stored with all four — `Blocked: SRS OQ-40` / GR-016, `Blocked: SRS OQ-34` | — |
| AC5.2 | A lead read back returns quantity, sizes, colours and deadline exactly as saved | — |
| AC5.3 | A lead with no quantity answers 422 naming the quantity field, and nothing is stored | — |
| AC5.4 | A lead with no deadline answers 422 naming the deadline field, and nothing is stored | — |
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
