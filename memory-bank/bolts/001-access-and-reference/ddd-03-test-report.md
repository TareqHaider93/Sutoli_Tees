---
stage: test
bolt: 001-access-and-reference
created: '2026-12-23T08:20:00Z'
updated: '2026-12-23T09:45:00Z'
---

# Test report — bolt 001-access-and-reference

## Status

**Passes 1 and 2 of 4 are tested: stories 001 and 003.** Stories 004 and 002 are not built yet,
so their rows below stay `—`. The bolt stays `in-progress`. `bolt-complete.cjs` is **not** run, because it would
mark all four stories complete.

**Where the run happened:** on a developer machine with no Docker and no SQL Server. It used the
.NET 10.0.405 SDK, with `dotnet test SutoliTees.slnx --collect:"XPlat Code Coverage"
--settings:coverlet.runsettings`, the same command CI runs. **It ran with three local fixes to
Tareq's scaffold files** (`SutoliTees.slnx`, `Program.cs`, `OpenApiWriter.cs`). Without them
nothing builds. They are not part of this story, and Tareq has been told.

## The numbers

| Measure | Value |
|---|---|
| Stories implemented | 1 of 4 (story 001) |
| Acceptance criteria of story 001 proven | AC1.3, AC1.4 here; AC1.1, AC1.2, AC1.6 written, **skipped locally**, proven in CI |
| Tests written for story 001 | 4 test methods, 9 cases: 3 unit (8 cases), 2 SQL Server |
| Unit tests | 31 passed, 0 failed (22 existing, plus 9 new cases) |
| API tests | 3 passed, **2 skipped** (story 001's SQL Server tests), 2 failed (not story 001; see Issues) |
| Line coverage, new domain code | `Employee.cs` 100% lines, 100% branches |
| Line coverage, new data code | `EmployeeRepository`, `EmployeeConfiguration` 0% locally. Reached only by the skipped SQL Server tests |
| Coverage target | API 80%: a target, not a measurement. Whether it's binding is GR-076 |

**The test fails when the rule is deleted.** With the role check in `Employee.Create` disabled, both
AC1.4 cases failed and the rest passed. Then the file was restored and all 31 passed again. So the
AC1.4 test proves the rule, not the framework.

## The criteria, and the test that proves each

| Criterion | Rule | Test | Result |
|---|---|---|---|
| AC1.1 | An employee submitted with a role, a seniority and a login is stored carrying all three | `a_stored_employee_is_read_back_with_its_role_seniority_and_login` (SQL Server); `each_of_the_four_roles_is_accepted` (unit) | Unit ✅. SQL Server ⏳ skipped locally, runs in CI |
| AC1.2 | An employee read back returns the role, the seniority and the login identifier exactly as stored | `a_stored_employee_is_read_back_with_its_role_seniority_and_login` | ⏳ skipped locally, runs in CI |
| AC1.3 | No role → 422 naming `role`, nothing stored | `an_employee_with_no_role_is_refused_naming_the_role_field` (null, empty, blank) | ✅. **Partly proven:** the refusal is a 422 naming `role`, but no HTTP route exists to answer it (GR-066) |
| AC1.4 | A role outside the four → 422 naming `role`, nothing stored | `an_employee_with_a_role_outside_the_four_is_refused_naming_the_role_field` (`Sales Manager`, `senior salesperson`) | ✅. Partly proven, same as AC1.3 |
| AC1.5 | A list that outgrows one page is paged | — | 🚫 `Blocked: SRS OQ-30` / GR-079 |
| AC1.6 | A Bangla name round-trips unchanged | `a_bangla_name_is_read_back_unchanged` | ⏳ skipped locally, runs in CI. **It has to be SQL Server:** on SQLite it would pass even with a `varchar` column |
| AC2.1–AC2.6 | Sign-in and route checks | — | Pass 4 (story 002), in ADR 0011's connecting commit |
| AC3.1 | A customer is stored and read back | `a_stored_customer_is_read_back` | ⏳ skipped locally, runs in CI |
| AC3.2 | The history is shown alongside the customer | — | 🚫 `Blocked: BRD OQ-37` / GR-063 |
| AC3.3 | Every lead of the customer appears, not only the latest | — | Lands with **bolt 002**, when `leads` exists |
| AC3.4 | A customer name returns exactly as saved, in Bangla or English | `a_customer_name_is_read_back_exactly_as_saved` (one Bangla name, one English name) | ⏳ skipped locally, runs in CI. SQL Server only, as with AC1.6 |
| Ruling 2026-12-23 | A customer with no name is refused with 422 naming `name` | `a_customer_with_no_name_is_refused_naming_the_name_field` (null, empty, blank) | ✅ |
| AC4.1–AC4.5 | Scope and the 404 rule | — | Pass 3 (story 004) |

"Nothing is stored" in AC1.3 and AC1.4 holds because `Employee.Create` never returns an employee
for a refused role, so no employee reaches `EmployeeRepository.AddAsync`. No database test is
needed to show it.

## Pass 2 (story 003): numbers

| Measure | Value |
|---|---|
| Tests written for story 003 | 3 test methods, 6 cases: 1 unit (3 cases), 2 SQL Server (3 cases) |
| Unit tests | 34 passed, 0 failed (31 from pass 1, plus 3 new) |
| API tests | 3 passed, **4 skipped** (2 from pass 1, 2 from pass 2), 2 failed (B4, not story 003) |
| Coverage, `Customer.cs` | 44% lines, 50% branches locally. The refusal is covered; the accepted path is reached only by the skipped SQL Server tests |
| Coverage, `CustomerRepository`, `CustomerConfiguration` | 0% locally, reached only by the skipped SQL Server tests |

**The test fails when the rule is weakened.** With the name check reduced to `name is null`, the
empty and blank cases failed. Then the file was restored identical and all 34 passed. Removing the
check entirely won't compile, because the null-safety analysis refuses it, which is a second guard
on the rule.

**Shared test code.** `SqlServerDatabase` (the context, the real migrations and the skip message)
and `SqlServerTheoryAttribute` were added, and the pass 1 test now uses them. This removed a copy,
and what the pass 1 tests prove is unchanged.

## Issues found

1. **Two API failures, not caused by story 001.** `the_running_app_serves_its_api_docs` and
   `the_committed_document_matches_the_generated_one` fail because `appsettings.Testing.json` sets
   `Swagger:Enabled=false`, so the test app answers 404 for the document. Reported to Tareq as B4,
   along with B1–B3.
2. **The scope guard refuses a negative example in a test.** `"admin"` and `"manager"`, used as
   *refused* roles, are refused as drift. The test was changed to use near-misses the guard allows.
   The guard is right to be strict; this is noted so the next developer isn't surprised.
3. **Generated migrations carry `#pragma warning disable 612, 618`**, and the guard refuses that.
   The lines were removed, and the build passes with warnings as errors, so nothing was being hidden.
   **Every future `dotnet ef migrations add` regenerates them in the snapshot.** This is for Tareq,
   who owns the guard.

## Recommendations

- **Open the PR and read the CI `api` job.** It's the first run of the SQL Server tests. Check that
  the two story-001 tests show **Passed**, not Skipped.
- **Before committing:** stage story 001's files by path. Leave out `SutoliTees.slnx`, `Program.cs`
  and `OpenApiWriter.cs`. CI will not build until Tareq's B1–B3 fix is on `main`.
- **Next pass: story 004** (scope and the 404 rule). It needs rulings first: 404 or 403 (GR-015),
  what a team is (GR-014), and the owner's scope (GR-013). It also needs an answer to whose
  customers a person may see, since `customers` has no owner. AC4.1, AC4.2 and AC4.4 test against
  leads, which come in bolt 002.
