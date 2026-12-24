# The seed data

Transcribed from `src/api/SutoliTees/Data/Seed/` and the domain it exercises. The values are ruled
by [ADR 0022](adr/0022-the-seed-the-deployment-and-the-test-tooling.md) GR-024/GR-078 and
[ADR 0025](adr/0025-demo-happy-path-and-web-aligned-shapes.md). **Nothing here has been run** — see §11.

---

## 1. When it runs

| Fact | Source |
|---|---|
| Runs at container start, after the migrations | `Program.cs:241-263` |
| Skipped when `Seed:Enabled` is false; the default is "on in Development only" | `Program.cs:257` |
| Compose passes `Seed__Enabled` from `.env` (`true`) | `docker-compose.yml:41`, `.env:23` |
| The `test` service runs `ASPNETCORE_ENVIRONMENT=Testing` and sets no `Seed__Enabled`, so **the API test container does not seed** | `docker-compose.yml:118-122` |
| The order is `EnsureCreatedAsync` → shifts → employees → today → leads → targets | `Seeder.cs:23-35` |
| Every step checks before inserting, so a repeated run adds nothing | `Seeder.cs:11`, each `Ensure…Async` |

`make seed` runs `dotnet run --project src/api/SutoliTees -- seed`, but `Program.cs:26` reads only the
`openapi` argument — so that command starts the API (which migrates and seeds at start) rather than
loading the data and exiting.

Only the **shift ids** are fixed. Every employee, customer, lead, roster entry and target id is a GUID
generated at insert, so a test resolves a record by name, never by id.

Four API test classes call `Seeder.SeedAsync` by hand on their own database
(`TwoShiftsSeedTests`, `CheckingInAndOutTests`, `RosterWeekAndRefusalsTests`, `SigningInAndRouteChecksTests`);
the rest build their rows through `ApiTestOffice`, which never runs the seeder.

---

## 2. Accounts

One password for every account: **`Sutoli-Tees1!`** (`Seeder.cs:21`). It meets the committed policy —
10+ characters, upper, lower, digit, non-alphanumeric (`Program.cs:79-83`). Five failed attempts lock
the account (`Program.cs:86`).

| Name | Login | Role | Senior | Manager |
|---|---|---|---|---|
| Tareq Rahman | `owner@example.com` | owner | no | — |
| Rina Akter | `manager@example.com` | sales manager | no | — |
| Karim Ahmed | `karim@example.com` | salesperson | **yes** | Rina Akter |
| Salma Akter | `salma@example.com` | salesperson | **yes** | Rina Akter |
| Rahim Uddin | `rahim@example.com` | salesperson | no | Rina Akter |
| Nabila Islam | `nabila@example.com` | salesperson | no | Rina Akter |
| Farhan Hossain | `farhan@example.com` | salesperson | no | Rina Akter |
| Jamal Uddin | `operator1@example.com` | operator | no | — |
| Kamal Hossain | `operator2@example.com` | operator | no | — |
| Sohel Rana | `operator3@example.com` | operator | no | — |
| Rubel Mia | `operator4@example.com` | operator | no | — |
| Hasan Mahmud | `operator5@example.com` | operator | no | — |
| Imran Khan | `operator6@example.com` | operator | no | — |

- 13 employees: 1 owner, 1 sales manager, 5 salespeople (2 senior), 6 operators (`SeedEmployees.cs:26-43`).
- The role strings are exactly `owner`, `sales manager`, `salesperson`, `operator` — ordinal, so
  `Sales Manager` is not `sales manager` (`Auth/Roles.cs`, `Employee.cs:38-45`).
- The five salespeople name Rina in the `manager` column, so they are her team (ADR 0012 GR-014).
  The owner and the six operators name no manager, so they are in nobody's team.
- Each employee gets an ASP.NET Identity user with the same email, linked through
  `ApplicationUser.EmployeeId` (`SeedEmployees.cs:66-74`).
- A person is created once, keyed by `login`; the Identity user is created once, keyed by email.

---

## 3. Shifts

Seeded only when the `shifts` table is empty (`SeedRoster.cs:21`). Exactly two rows, no third (AC13.1).

| Name | Id | Stored UTC | Dhaka |
|---|---|---|---|
| `10:00-16:00` | `11111111-1111-4111-8111-111111111111` | 04:00–10:00 | 10:00–16:00 |
| `16:00-22:00` | `22222222-2222-4222-8222-222222222222` | 10:00–16:00 | 16:00–22:00 |

The stored instants are a time of day; `Shift.IntervalOn` places them on whichever Dhaka date is asked
for. "Running now" is half-open — `start <= now < end` — and the 16:00 Dhaka boundary is an unruled
proposal (`Shift.cs:41-47`).

---

## 4. The current week: roster, leave, check-ins

`SeedToday.cs` reads `clock.UtcNow`, converts it to the Dhaka date, and takes the Monday of that ISO
week. Working days are Sunday–Thursday; Friday and Saturday are the weekend (ADR 0001,
`WorkingDayCalendar.cs:13`).

**Roster entries** — one row per person per day; the unique index `(employee_id, day)` allows one
shift per person per day:

| People | Days | Shift |
|---|---|---|
| The 6 operators, ordered by login, **even** index (operator1, 3, 5) | every working day of the week | first |
| The 6 operators, **odd** index (operator2, 4, 6) | every working day of the week | second |
| The 4 salespeople other than Salma, ordered by login | every working day of the week | the shift running at seed time, else the first shift |

So the week holds 10 people × 5 working days = 50 entries, each person on the same shift all week.

**Leave** — one row: Salma Akter, `start = end =` today in Dhaka, status `approved`
(`SeedToday.cs:44-57`). It is inserted only when no approved leave already covers today. This is the
"ineligible senior skipped" replay: she is senior, rostered, and never eligible.

**Attendance** — open check-in rows, one per salesperson other than Salma, **only when today is a
working day and a shift is running at seed time** (`SeedToday.cs:61-93`). The state literal for a
checked-in record is still PENDING (`AttendanceStates.cs:11-14`); the predicate reads
`checked_out_at IS NULL AND state <> 'out'`. No operator is ever checked in by the seed.

---

## 5. Leads

`SeedLeads.cs`. The deadline base is **today in Dhaka + 14 days**. Every lead arrives `new` with its
owner already set, so `Lead.Create` writes one `lead_owner_history` row at the same instant as
`created_at`. Stage rows then move at the seed's instant, so `stage_changed_at` falls in the current
Dhaka month. Each lead is seeded once, keyed by its customer name.

| # | Customer | Pieces | Sizes | Colours | Deadline | Owner | Stage | Extra |
|---|---|---|---|---|---|---|---|---|
| 1 | Uttara Apparels | 60 | `M, L` | `white, navy` | +14 | Karim | new | `created_at` = 2 working hours + 1 minute before seed time |
| 2 | Mirpur Prints | 300 | `M, L, XL` | `white, black` | +21 | Karim | new | the seniority gate's example |
| 3 | Gulshan Garments | 120 | `S, M, L` | `grey` | +17 | Rahim | contacted | `first_contacted_at` = seed instant |
| 4 | Dhanmondi Knitwear | 80 | `M, L, XL` | `blue` | +19 | Nabila | quotation | `first_contacted_at` = seed instant |
| 5 | Motijheel Textiles | 150 | `M, L` | `white` | +24 | Farhan | won | `amount` = `120000.00` |
| 6 | Banani Fashions | 40 | `S, M` | `black` | +15 | Rahim | lost | `lost_reason` = `Chose a cheaper printer` |

- Six customers are created with these names, one per lead (`SeedLeads.cs:128-134`).
- Lead 1 is the one the per-minute job moves: its assignment instant (the last history row naming its
  owner) is 2 working hours + 1 minute of working time before seed time, so `WorkClock.DueAt` has
  already passed (`WorkClock.cs:12`, `WorkingHours.Subtract`).
- Leads 1 and 2 are both `new` and owned by Karim; 100 pieces or more is the seniority threshold, so
  lead 2 (300) is what the gate is written for (`EligibilityQuery.cs:17,37`).
- Only lead 5 carries an amount and only lead 6 a lost reason — the two check constraints
  `ck_leads_amount` and `ck_leads_lost_reason` (`LeadConfiguration.cs:19-29`).
- Lead 6 went `new → lost` directly, so it has no `first_contacted_at`. No lead has a
  `next_follow_up_date`.
- Sizes and colours are free text, stored `nvarchar` so a Bangla value survives (SRS-065).

---

## 6. Targets

`SeedTargets.cs`: one row per salesperson for the **current Dhaka month** (`yyyy-MM`, from
`MonthParser.Current`), amount **`500000.00`** taka.

| Employee | Month | Amount |
|---|---|---|
| Karim, Salma, Rahim, Nabila, Farhan | the current Dhaka month | `500000.00` |

Five rows, keyed by `(employee_id, month)`; `month` carries the check `ck_targets_month`. The owner,
the manager and the operators get no target row.

---

## 7. Tables written, and tables left empty

| Table | Seeded |
|---|---|
| `shifts` | 2 rows |
| `employees` | 13 rows |
| `AspNetUsers` (Identity) | 13 rows, linked by `EmployeeId` |
| `roster_entries` | 50 rows (10 people × 5 working days) |
| `leave_requests` | 1 row (Salma, approved, today) |
| `attendance` | 0 or 4 rows — only when a shift is running at seed time |
| `customers` | 6 rows |
| `leads` | 6 rows |
| `lead_owner_history` | 6 rows, one per lead |
| `targets` | 5 rows |
| `notifications` | **none** — written only at runtime by `NoticeWriter` and the per-minute job |

`customer_notes` is named in the brief's table list and in ADR 0015, but **no entity or table exists
in the model** (`SutoliTeesDbContext.cs:45-61`).

---

## 8. What the seed sets up at runtime

- **Eligibility** — salespeople only, never an operator; 100 pieces or more needs a senior; at work
  means a roster entry for a shift running now, an open attendance record, and no approved leave
  (`EligibilityQuery.cs`, `AtWorkRule.cs`).
- **Ranking** — fewest open leads all-time, then the earliest `created_at` of the lead most recently
  received, a salesperson who never held a lead first, employee id last (`Ranking.cs:56-62`).
- **The per-minute job** — moves a due `new` lead that has an owner, closes a missed check-out at
  shift end, writes a missed follow-up notice once per lead-date pair. With the seed as it stands the
  first duty fires on lead 1, the second fires once the seeded shift has ended, and the third never
  fires because no lead has a follow-up date (`LeadDeadlineJob.cs:61-173`).
- **Notices** — written after the transaction commits: `assigned` and `reassigned` to the salesperson,
  `waiting`, `deadline` and `follow_up` to every sales manager, which here is Rina alone
  (`NoticeWriter.cs`).
- **The report** — counts a lead in the Dhaka month of its `stage_changed_at`. Leads 2–6 move at the
  seed's instant, so they are in the current month; lead 1 keeps `stage_changed_at = created_at`,
  which is two working hours earlier and can fall in the previous month at a month boundary. The
  usual counts: Karim 2 open, Rahim 1 open + 1 lost, Nabila 1 open, Farhan 1 won, Salma 0
  (`LeadReportReader.cs:32-62`).
- **First-contact speed** — leads 3, 4 and 5 were assigned and first contacted at the same instant, so
  the text is `0 minutes`; leads 1, 2 and 6 were never contacted, so the screen says
  `Not contacted yet` (`FirstContactSpeed.cs`).
- **My target** — Farhan reads `120000.00` won against `500000.00`; the other four read `0.00`
  (`TargetReader.cs:29-41`).

---

## 9. Time-of-day dependence

- The seed's "today" is the Dhaka date of the moment it runs. Restarting on another day does not
  rebuild it — the steps find their rows and skip. Delete the volume (`node scripts/stack.mjs reset`)
  to seed a fresh today.
- **Seed inside a shift on a working day** (04:00–16:00 UTC, Sunday–Thursday) or no salesperson is
  checked in: a newly created lead waits with no owner, and a check-in is refused.
- Seeded ownership does not depend on this — the six leads are given owners directly, never through
  the assignment engine.
- Deadline and month figures shift with the run date: deadlines are relative (+14 … +24), and the
  target month and the report month are whatever `yyyy-MM` the seed ran in.

---

## 10. Where the seed shows on screen

| Screen | What the seed gives it |
|---|---|
| `/app/leads` | six rows; as owner all six, as a salesperson only their own; the stage filter has a row for every stage |
| `/app/leads/{id}` | every seeded lead has an owner, so the waiting state appears only for a lead created while nobody was eligible; "Who has had this lead" has exactly one row per seeded lead |
| `/app/leads/new` | 100+ pieces has two seniors to go to, and Salma is on leave |
| `/app/roster` | both shifts as columns, 10 people across the working days, Salma absent from the roster |
| `/app/attendance` | four open check-ins when seeded inside a shift, none otherwise |
| `/app/target` | `৳5,00,000.00` for each salesperson; Farhan at 24% |

---

## 11. What has not been run

No seed was executed while writing this file. Every value, status and row count is transcribed from
the source named beside it; the row counts in §7 are arithmetic on the code's loops, not a query
against a seeded database. Docker was not running on the machine at the time of writing.
