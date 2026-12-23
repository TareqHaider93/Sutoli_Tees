# ADR 0025 — The demo happy path: lead moments, web-aligned shapes, notices and seed values

**Status:** Decided

**Read when:** adding the lead's two moment columns, writing `POST /leads` or `GET /leads`, reconciling the
API's response and request shapes with unit 006's contracts, creating the `notifications` and `targets`
tables, or writing the seed.

**Decided on:** 2026-12-23, **decided by the agent under user authorisation 2026-12-23** (urgent demo).
Answers the remainder of **GR-054** (lead moments, `notifications`, `targets` columns) and **GR-079**
(default sort and filters); amends the "Left open" notes of [ADR 0019](0019-money-targets-and-reports.md),
[ADR 0020](0020-notices-history-and-follow-up.md) and [ADR 0022](0022-the-seed-the-deployment-and-the-test-tooling.md).

## Context

The demo needs the happy path running end to end: unit 006's Angular screens were built against
`ASSUMED` contracts (its own words) because the API did not serve them, and units 004 and 005 recorded
blocking "waiting" items — no `leads` column holds the stage-last-changed moment GR-029 attributes a
lead to a month by, no column or index design exists for the two new `notifications` rows and the two
new `leads` indexes (GR-054 remainder), and no default sort or filters are ruled (GR-079 remainder).

The user's instruction of 2026-12-23 authorises the agent to decide these remaining blockers itself and
record each as an ADR — never silently. This record is that record.

## Source

- [ADR 0016](0016-time-zones-and-the-calendar.md) GR-030: `week=` and `month=` shapes.
- [ADR 0017](0017-the-assignment-engine.md) Consequences: indexes `(owner_id, stage)` and `(owner_id, created_at)`.
- [ADR 0019](0019-money-targets-and-reports.md) GR-029, GR-057, GR-058: month attribution, `decimal(18,2)`, `৳`.
- [ADR 0020](0020-notices-history-and-follow-up.md) GR-053, GR-067: the notice row shape, the follow-up date.
- [ADR 0022](0022-the-seed-the-deployment-and-the-test-tooling.md) GR-024, GR-078: the demo-shaped seed.
- Unit 006's contracts in `src/web/src/app/features/` — the shapes the screens read (`lead-contracts.ts`,
  `target-contracts.ts`, `roster-contracts.ts`, `attendance-contracts.ts`).
- `memory-bank/bolts/004-lead-assignment/ddd-02-technical-design.md` §Waiting on ruling; `005-reports-and-targets`
  §Waiting on ruling; `006-web-and-e2e` §Waiting on ruling (seed credentials).

## Decision

### The lead's two moment columns (closes the blocking item of GR-029 / GR-054)

**`leads.created_at` and `leads.stage_changed_at` are UTC `datetimeoffset` columns, not null.**

- `created_at` is set in `Lead.Create` to `now.ToUniversalTime()`; `stage_changed_at` starts equal to it and is
  set in `Lead.MoveTo` whenever the move is accepted (same UTC instant).
- Migration `AddLeadMoments`: two `datetimeoffset` columns added with a backfill — existing rows get
  `created_at = stage_changed_at = first_contacted_at` when present, else `1970-01-01T00:00:00+00:00` (no row in
  any seeded or test database predates the change), then no further default: every new row is written in code.
- Indexes per ADR 0017 Consequences: `ix_leads_owner_id_stage (owner_id, stage)` and
  `ix_leads_owner_id_created_at (owner_id, created_at)`; the existing `ix_leads_owner_id_deadline` stays.
- GR-029 attribution reads `stage_changed_at`; GR-039's tie-break reads `created_at`.

### The web-aligned response and request shapes (amends ADR 0021's shape proposals, not its route list)

The ten routes and `/health` stay closed (GR-066). Where unit 006 assumed a field name, the API adopts the
screen's name, because the screen is the contract the demo shows. All shapes are camelCase JSON.

**The lead item** — returned by `POST /leads` (201), `PATCH /leads/{id}/stage` (200) and as `items[]` of
`GET /leads`:

```json
{
  "id": "<guid>", "customerName": "…", "quantity": 300, "sizes": "…", "colours": "…",
  "deadline": "2027-01-14", "stage": "quotation", "lostReason": null,
  "ownerName": null, "nextFollowUp": null,
  "owners": [{ "ownerName": "…", "changedAt": "2026-12-20T04:00:00+00:00" }]
}
```

`ownerName` is `null` while the lead waits (GR-049). `owners` is `lead_owner_history` oldest first, with the
owner's name resolved. `nextFollowUp` is `yyyy-MM-dd` or `null` — the name the screen reads; the server's
`nextFollowUpDate` JSON name goes. `customerId`, `firstContactedAt` and `amount` stay on the shape as extra
fields (the screens ignore them; the tests and the API's own callers read them).

**`POST /leads`** takes the screen's `NewLead`: `{ customerName, quantity, sizes, colours, deadline }`. No
`customerId` is sent: the server **finds the customer by exact name** (the column's existing
`Latin1_General_100_CI_AS` collation makes it case-insensitive) and creates one when none exists — a trim of
surrounding whitespace is applied before matching. A missing/blank `customerName` answers 422 naming
`customerName` with code `required`; a `quantity` below 1 answers 422 naming `quantity` with code
`out_of_range` (`Lead.Create` gains that check — the `ck_leads_quantity` constraint stays as the last guard).
The lead is stored with no owner and 201 answers whether it was assigned or is waiting (GR-049); a deadlock
answers 409 (ADR 0010).

**`GET /leads`** (policy OwnerManagerSalesperson) takes `page`, `size`, `stage`, `search`, `sort` and `id`,
all optional, and answers `PageResult<LeadResponse>` (`items, page, size, total, totalPages`):

- `stage` must be one of the five (`Stages.All`) else 422 naming `stage` / `out_of_range`;
- `search` narrows by customer name, `LIKE %text%` with the existing escape, case-insensitive by collation;
- `sort` = `deadline` (the default — earliest deadline first, then `id`) or `quantity` (largest first, then
  `id`); any other value answers 422 naming `sort` / `out_of_range`;
- `id` narrows the visible set to that one lead; a non-GUID answers 422 naming `id` / `out_of_range`; a
  GUID that is missing or outside scope is an empty page (200), never 404 — the read is a list filter
  (GR-079 closes the "default filters": none, until chosen). The scope filter is the existing `VisibleTo`.

**`GET /reports/leads?month=`** answers the screen's `LeadReport`:

```json
{
  "month": "2026-12",
  "salespeople": [{ "employeeId": "<guid>", "name": "…", "won": 2, "open": 5, "lost": 1 }],
  "firstContacts": [{ "leadId": "<guid>", "customerName": "…", "speed": "1 hour 20 minutes" }]
}
```

`firstContacts` is the whole month's list, **not paged** (the screen renders it whole; a month's leads are
bounded — GR-079 remainder decided here); `speed` is ready-made text: working time to the minute from
assignment to `first_contacted_at`, rounded half-to-even — `"45 minutes"`, `"1 hour 20 minutes"`, `"2 hours"`,
null when never contacted. The per-lead `ownerEmployeeId` and numeric `firstContactSpeedHours` of the 005
design proposal are replaced by this shape; `salespeople` rows keep `employeeId` as an extra field.

**`GET /targets/me`** answers the screen's `MonthlyTarget`: `{ "month": "2026-12", "target": "500000.00",
"wonRevenue": "0.00" }` — **plain decimal text** with the invariant dot and two decimals, no `৳`, no grouping;
the client's `taka` pipe adds the sign and the grouping (GR-058). `target` is `null` when no row exists (AC24.3).

**Roster** — `GET /roster` answers the screen's `RosterWeek`: `{ "shifts": [{ "id", "startsAt": "10:00",
"endsAt": "16:00" }], "days": [{ "date": "yyyy-MM-dd", "entries": [{ "employeeId", "employeeName",
"shiftId" }] }] }`. Every day of the requested Monday–Sunday week is present in order (empty `entries` kept);
`startsAt`/`endsAt` are the shift's UTC instants rendered in Dhaka as `HH:mm`. **The week is not paged**
(bounded by seven days — GR-079 remainder decided here); `page` and `size` are no longer read. `POST
/roster-entries` takes the screen's `NewRosterEntry`: `{ employeeId, date, shiftId }` — the field is `date`,
not `day`. `RosterWeekAndRefusalsTests` is updated to the new shape.

**Attendance** — unchanged: the screen reads `checkedInAt` and `checkedOutAt` and tolerates the extra fields.

### The `notifications` and `targets` column design (closes the GR-054 remainder)

**`notifications`** (row shape fixed by GR-053; SQL design decided here):

| Column | SQL | Rule |
|---|---|---|
| `id` | `uniqueidentifier` PK | GUID |
| `employee_id` | `uniqueidentifier` FK → `employees.id`, Restrict | one row per recipient |
| `lead_id` | nullable `uniqueidentifier` FK → `leads.id`, Restrict | the lead the notice is about |
| `kind` | `nvarchar(64)` not null, unicode | short discriminator (`assigned`, `reassigned`, `waiting`, `deadline`, `follow_up`) |
| `body` | `nvarchar(max)` not null, unicode | written by the server at the event |
| `created_at` | `datetimeoffset` not null | UTC |
| `read_at` | nullable `datetimeoffset` | set on marking read; no delete |

Indexes: `ix_notifications_employee_id_created_at (employee_id, created_at)` and `ix_notifications_lead_id
(lead_id)`. No notification route exists (GR-066; ADR 0021) — the table is written, the read path stays a
waiting item.

**`targets`** (GR-060 one row per salesperson per month): `id uniqueidentifier` PK, `employee_id` FK →
`employees.id` Restrict, `month nvarchar(7)` not null, `amount decimal(18,2)` not null, unique index
`ux_targets_employee_id_month (employee_id, month)`, check `ck_targets_month` (`month LIKE
'[0-9][0-9][0-9][0-9]-[0-9][0-9]'`). Migration `AddTargets`.

### The seed's values (amends ADR 0022's open details)

- **Accounts**: every seeded employee signs in with `firstname@sutolitees.example`-style `example.com`
  addresses (`owner@example.com`, `manager@example.com`, one per named salesperson and operator —
  `karim@example.com` …), all sharing the demo password **`Sutoli-Tees1!`** (meets the committed policy:
  10+ chars, upper, lower, digit, non-alphanumeric) and the Identity user linked to the employee through
  `EmployeeId`. The names are fictional (ADR 0022 GR-024).
- **Roster**: Sunday–Thursday of the current Dhaka week for the six operators (three per shift) and the
  salespeople who are checked in; **leave**: one approved leave row for a senior salesperson who is not
  checked in (the "ineligible senior skipped" replay); **attendance**: open check-ins for the at-work
  salespeople at seed time.
- **Leads**: one uncontacted `new` lead owned by a checked-in salesperson whose `created_at` is more than
  two working hours before seed time (the per-minute job moves it), one 300-piece lead (the seniority gate),
  and one lead per remaining stage (`contacted`, `quotation`, `won` with an amount, `lost` with a reason) so
  the report, the target screen and the list show real rows. The stage rows carry `stage_changed_at` in the
  current Dhaka month.
- **Targets**: one row per salesperson (5) for the **current Dhaka month** at `500000.00`, marked in the
  seed file as seed data (GR-073).
- **Idempotence**: every seed step checks before inserting, so a repeated `SeedAsync` adds nothing
  (`TwoShiftsSeedTests` calls it twice). The seeder logs which parts ran.

## Consequences

- The `leads` table gains `created_at` and `stage_changed_at` and two indexes; the notification and target
  tables exist with the SQL design above.
- Unit 006's `ASSUMED` contract comments are confirmed by this record where they match the shapes above; the
  screens need no field renames. `RosterWeekAndRefusalsTests` and any test asserting the old roster or
  `LeadResponse` shape are updated.
- `GET /leads` exists with paging, scope, filters and sort; `POST /leads`, `GET /reports/leads?month=` and
  `GET /targets/me` answer the shapes above.
- The guard rules are unchanged: every new route is one `ALLOWED_ROUTES` already names, and each carries
  `.RequireAuthorization(...)`.

## Left open

- **GR-010 (in part)** — the token lifetime stays the committed 60 minutes; the lockout duration and the
  hashing algorithm's name are unchanged.
- **GR-054 (in part)** — the columns of `customer_notes` are named (ADR 0015); nothing else is open in code.
- **GR-079** — now answered in full by this record (page size in bolt 002; default sort and filters, the
  report's and the roster's paging here).
- **GR-080** — the submission deadline and the results date; still open, blocks no code.
- **GR-088** — the OKR target bands; still open.
- **The notification read path** — still no route (GR-066); the table is written, the pull-on-load screen is
  a waiting item.
- **The 16:00 Dhaka shift boundary** — the half-open interval `start_at <= t < end_at` remains the
  implementation's proposal.
