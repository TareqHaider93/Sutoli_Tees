---
id: ddd-01-domain-model
bolt: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T14:06:08Z'
---

# Domain model — bolt 005-reports-and-targets

**Stage 1 of 5: model.** Documentation only. No source code was read, analysed or modified, and no
story file was edited. Every value below is transcribed from a cited source — never invented.
Where a source is silent the gap is marked **WAITING** (waiting-on-gap-row / waiting-on-ruling).
The gap register records 85 of 90 rows answered, 3 partially answered and only **GR-080**
(submission deadline) and **GR-088** (OKR target bands) open — neither touches this unit's code
(`aidlc-docs/gap-register.md` lines 10–13, 284, 302).

**Sources:** `aidlc-docs/stories/` 022–024; `memory-bank/intents/001-sutoli-tees-crm-hr/units/005-reports-and-targets/unit-brief.md`;
`memory-bank/bolts/005-reports-and-targets/bolt.md`; `docs/adr/0019-money-targets-and-reports.md`
(this unit's ruling); `docs/adr/0012`, `0013`, `0014`, `0015`, `0016`, `0017`, `0018`, `0020`,
`0021`, `0024`; `memory-bank/standards/decision-index.md`; bolt 002's and bolt 004's models and
designs; `aidlc-docs/inception/application-design/erd.md`; `aidlc-docs/gap-register.md`.

## Purpose

The two reads the whole system exists to answer, as a model: the per-salesperson report of won,
open and lost leads for a month with each lead's first-contact speed (story 022, 023), and a
salesperson's own won revenue against their own monthly target in taka with its sign (story 024) —
including the three cases where the answer is nothing: a salesperson with no leads (zero row, not
missing), a lead never contacted (no speed figure, not dropped), and no target set ("no target set",
not a misleading zero).

## Bounded Contexts

Argued from `erd.md`'s eleven tables (ten named by the brief plus `customer_notes`, ADR 0015); the
ERD draws no contexts of its own.

| Context | Responsibility | In this bolt |
|---|---|---|
| **People** (bolt 001) | `employees`, `role`, `isSenior`, `manager` team column | Read only |
| **Access** (bolt 001; ADR 0003, 0012, 0013, 0018) | Scope filter and role-to-action check | Read only — scope applied in the data-access layer, never in an endpoint |
| **Sales** (bolt 002) | `leads`, its five stages, `first_contacted_at`, `amount`, `lead_owner_history` | Read only |
| **Assignment** (bolt 004) | Who owns each lead; writes the owner; the 2-working-hour clock (ADRs 0006, 0017) | Read only — the report counts what assignment produced and cannot repair an owner never written (`bolt.md` Dependencies) |
| **Reports & Targets** (this bolt) | Per-salesperson counts, first-contact speed, won revenue against the `targets` row | **Owned here** — the `targets` table is this bolt's only table |

**This bolt adds no table beyond `targets`.** `targets` is one of the ten the brief names
(`erd.md`; `bolt.md` Overview). No orders context, no orders table, no order endpoint (GR-059 — ADR
0024).

## Entities

### `targets` — the one table this bolt owns

Shape fixed by **GR-060** (ADR 0019): **one row per salesperson per calendar month**, columns
`employee_id`, `month` (`yyyy-MM`), `amount` (`decimal(18,2)`). **No target column on `employees`.**
"On their employee record" describes where a manager reads it, not where it is stored (ADR 0019).

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| `id` | Primary key | **GUID** (the one exception is `lead_owner_history`'s `int`) | ADR 0015; ADR 0019 Consequences |
| `employee_id` | The salesperson the target belongs to | GUID foreign key to `employees`; one row per employee per month | GR-060 — ADR 0019; ADR 0015 |
| `month` | The target's calendar month | `yyyy-MM` — the calendar month, Dhaka | GR-060, GR-030 — ADR 0019; ADR 0016 |
| `amount` | The target figure in taka | `decimal(18,2)`; **never a float**; seed figure **৳5,00,000** (GR-073) | GR-057, GR-058, GR-073 — ADR 0019; ADR 0007 |

**Seed figure: ৳5,00,000 per seeded salesperson, marked in the seed file as seed data** (GR-073 —
ADR 0019). Seed data, not a business rule: no code reads `5,00,000` as a default. Seed goes in
`Data/Seed/SeedTargets.cs` (`docs/work-distribution.md` §2a).

**Column types, indexes and constraints of `targets` beyond the above** are GR-054 (partially
answered: GUIDs, ADR 0015) — the design stage's, not this stage's. Uniqueness of
`(employee_id, month)` follows from "one row per salesperson per calendar month" (GR-060); the
exact index shape is design.

### `leads` — read only (bolt 002 owns the table)

Attributes the report and the target read, all already ruled:

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| owner | Who the lead belongs to | The report counts by owner; owner is written by bolt 004 inside the `SERIALIZABLE` lock | `bolt.md` Dependencies; ADR 0004; ADR 0010 |
| `stage` | `new`, `contacted`, `quotation`, `won`, `lost` | **Open** = `new`, `contacted` or `quotation`; closed = `won` or `lost`; forward only, closed is terminal | GR-035 — ADR 0017; GR-087 — ADR 0021 |
| stage last-change moment | Moment the stage last changed | **WAITING** — the month a lead counts in is the Dhaka calendar month its stage last changed (GR-029 — ADR 0019), and no bolt 002 design column records that moment. See "Waiting on a ruling" item 1 | GR-029 — ADR 0019 |
| `first_contacted_at` | Moment of first move to `contacted` | Set on the first move to `contacted`, never overwritten; UTC instant | AC6.5; bolt 002 pass 2; ADR 0002 |
| `amount` | The lead's won amount in taka | **Nullable while open; must be present before the stage becomes `won`** — a `won` move without one is 422 naming `amount`; a `lost` lead carries no amount requirement; `decimal(18,2)` | GR-056, GR-057 — ADR 0019 |
| `quantity`, `deadline` | The lead's pieces and client date | Not read by this bolt's figures (the client `deadline` triggers nothing, GR-032 — ADR 0018) | ADR 0018 GR-032 |

**`leads.amount` is where the money amount lives** — decided by GR-056 (ADR 0019), closing ERD
open question 11 / GR-018. No float. No second amount column.

### `lead_owner_history` — read only (bolt 002/004)

Holds the moment of each ownership change (`changed_at`, UTC instant; ADR 0020 GR-061). **The
assignment moment a first-contact speed starts from** is the `changed_at` of the row that made the
current owner the owner — the lead's assignment (ADR 0019 GR-071: "measured from assignment to
`first_contacted_at`"; GR-036 — ADR 0017: the clock starts at assignment). New owner and moment
only; kept forever (ADR 0020 GR-061, GR-062).

### `employees` — read only (bolt 001)

| Attribute | Meaning | Rule | Source |
|---|---|---|---|
| `role` | `owner`, `sales manager`, `salesperson`, `operator` | The report's rows are salespeople (ADR 0013; unit brief "per salesperson") | ADR 0013; ADR 0015 |
| `manager` | The manager's team column | **A manager's team is every employee whose `manager` column names that manager**; nullable | GR-014 — ADR 0012 |
| `name` | The employee's name | Shown on the report row | `erd.md` |

## Value Objects

- **Month (`month=`)** — `yyyy-MM` (GR-030 — ADR 0016); optional on the query string; **a missing
  `month=` means the current month, judged in `Asia/Dhaka`** (ADR 0016; ADR 0002). A malformed
  value is **422 naming the field** (`ApiErrorField`), per ADR 0016. The same boundary is read by
  the report and the target so the two agree (`bolt.md` Notes).
- **Report month attribution** — **a lead counts in the Dhaka calendar month in which its stage
  last changed** (GR-029 — ADR 0019). "A lead won on the 1st of a month counts in that month,
  whatever month it was created in." Closed leads never reopen (GR-087 — ADR 0021), so the month is
  written once (ADR 0019 Consequences). *Its storage column is WAITING — item 1 below.*
- **Open lead** — a lead in `new`, `contacted` or `quotation` (GR-035 — ADR 0017). One definition,
  the same one bolt 004's ranking reads.
- **Won / lost** — `won` and `lost` are terminal stages (GR-087 — ADR 0021).
- **First-contact speed** — **from assignment to `first_contacted_at`, in working hours** (GR-071 —
  ADR 0019). The working-hour count is **ADR 0006's clock**: shift hours on working days only
  (10:00–16:00 and 16:00–22:00 Dhaka; Friday and Saturday are the weekend), judged in `Asia/Dhaka`
  (ADRs 0006, 0001, 0002, 0016). A lead that waited before assignment starts its measure at
  assignment (ADR 0017 GR-036; ADR 0019). **A lead never moved to `contacted` has no speed figure
  and stays in the report** (AC23.2). The sooner-contacted lead has the smaller speed (AC23.3).
- **Money amount** — **`decimal(18,2)`**; **banker's rounding** (`MidpointRounding.ToEven`) for any
  rounding of a computed money value; **no float or double anywhere** (GR-057 — ADR 0019).
- **Money sign** — the `৳` symbol, formatted as `৳` followed by the figure with two decimals, e.g.
  `৳5,00,000.00`; **no amount is rendered without its sign** (GR-058 — ADR 0019; MR-7; ADR 0007).
- **Won revenue** — the **sum of `leads.amount` of the salesperson's `won` leads**, for the Dhaka
  month their stage last changed (GR-072 — the target counts **won leads**, not confirmed orders;
  GR-059 — ADR 0024: confirmed orders do not exist). Sum in `decimal(18,2)`; rounding banker's
  (GR-057 — ADR 0019).
- **Monthly target** — one `targets` row for the salesperson for the Dhaka calendar month (GR-060 —
  ADR 0019). **No row for the month means "no target set" — a stated absence, never a zero**
  (AC24.3).
- **UtcInstant** — every timestamp stored in UTC, every date decision judged in `Asia/Dhaka`; the
  clock is injected, nothing calls wall-clock now (ADR 0002; ADR 0016; unit brief Non-Functional).

## Aggregates

This bolt owns one aggregate and reads the others.

### Target (aggregate root — `targets`, this bolt's)

- **Invariant T-A1:** one row per salesperson per calendar month (GR-060 — ADR 0019); a
  salesperson's target for a month is that row or none.
- **Invariant T-A2:** `amount` is `decimal(18,2)`, never a float (GR-057 — ADR 0019).
- **Invariant T-A3:** the target is read only for the caller's own identity on `GET /targets/me`;
  there is no route to read another person's target (ADR 0013 — owner, operator and salesperson
  denied `GET /targets/me`; only sales manager and salesperson allowed, `own record`).

### Lead (bolt 002's aggregate; read only here)

- **Invariant L-R1:** a `won` lead always carries an `amount` (`ck_leads_amount`, GR-056 — ADR 0019);
  a `lost` lead carries none required.
- **Invariant L-R2:** `first_contacted_at` is set on the first move to `contacted` and never
  overwritten; a lead that never moved to `contacted` has none (bolt 002 pass 2; AC23.2).
- **Invariant L-R3:** a closed lead (`won`, `lost`) never moves again, so the month its stage last
  changed is fixed (GR-087 — ADR 0021; ADR 0019 Consequences).
- **Invariant L-R4:** the owner every lead carries was written by bolt 004; a lead with no owner (a
  waiting lead, GR-049 — ADR 0017) has no salesperson to count under — see waiting item 2.

## Domain Services

Proposed names; the sources fix the rules, not the class names.

- **LeadReportService** — for a Dhaka month (ADRs 0016, 0019): per salesperson in the caller's
  scope, the **count** of won, open (`new`/`contacted`/`quotation`) and lost leads attributed to
  that month by stage last change; a salesperson with no leads in the month appears with **zero**
  for all three (AC22.1, AC22.2, AC22.6). Per lead: the first-contact speed or none (AC23.1–23.3).
  A **left join** from salespeople to leads, never an inner join (`bolt.md` Notes; AC22.2, AC23.2).
  Roles (ADR 0013): `owner` allow (every record); `sales manager` allow, **own team only** — the
  `manager` column (ADR 0012; AC22.3); `salesperson` **deny → 403** (ADR 0018); `operator` deny.
  Scope in the data-access layer (ADR 0003).
- **FirstContactSpeed** — (assignment moment → `first_contacted_at`) counted in ADR 0006's working
  hours (shift hours on working days, Dhaka); the assignment moment is the `changed_at` of the
  `lead_owner_history` row that gave the lead to its current owner (GR-071 — ADR 0019; GR-036 —
  ADR 0017). Returns **no figure** when `first_contacted_at` is null (AC23.2). Orders leads: sooner
  contacted ⇒ smaller speed (AC23.3).
- **WonRevenue** — sum of `leads.amount` for the caller's `won` leads in the Dhaka month their
  stage last changed, `decimal(18,2)` (GR-072 — won leads; GR-056, GR-057 — ADR 0019; GR-029).
- **TargetService** — `GET /targets/me`: the caller's `targets` row for the current Dhaka month
  (`month` defaults to now in Dhaka, ADR 0016) and the caller's won revenue against it, each amount
  in taka with the `৳` sign, two decimals (AC24.1, AC24.2, AC24.5, AC24.7). **No row → a statement
  that no target is set**, never a zero (AC24.3). **Caller identity comes from the token claim** —
  sign-in is connected (ADR 0014, superseding ADR 0011). Roles: `sales manager` allow (own record),
  `salesperson` allow (own record), `owner` deny, `operator` deny (ADR 0013). A request for a
  colleague's target or revenue answers **404, never 403** (ADR 0003; ADR 0018 GR-015; AC24.4).
- **MoneyFormatter** — renders every amount as `৳` + figure with two decimals, e.g.
  `৳5,00,000.00`; no amount without its sign, none as a float (GR-058 — ADR 0019; ADR 0007; AC24.5).
- **MonthParser** — parses `month=` as `yyyy-MM`; missing → current Dhaka month; malformed → 422
  naming the field (GR-030 — ADR 0016).

## Domain Events

None. `erd.md` and `architecture.md` name no event; this bolt is two reads and raises none. The
in-app notices belong to requirements 9–11 and `notifications` (ADR 0020) — not this bolt's.

## Repository Interfaces

Named by behaviour; scope is applied in the data-access layer, never in an endpoint (ADR 0003,
ADR 0012). All keys GUID (ADR 0015) except `lead_owner_history`.

- **LeadReportReader** — for a Dhaka month and the caller's scope: each salesperson in scope
  (salespeople of the manager's team, or all for the owner, or the caller themselves — ADR 0012)
  with counts of won, open, lost and the per-lead first-contact inputs (`first_contacted_at`,
  assignment `changed_at`). **Left join so a person with no leads still returns a zero row**
  (AC22.2); a lead with null `first_contacted_at` returns with no speed (AC23.2).
- **WonRevenueReader** — the caller's `won` leads in the Dhaka month, summed by `amount` in
  `decimal(18,2)` with banker's rounding (GR-057; GR-072).
- **TargetReader** — the caller's `targets` row for the Dhaka month, or none (GR-060; AC24.1,
  AC24.3). Read only the caller's own; a colleague's answers 404 (ADR 0013; AC24.4).
- **MonthParser** — `month=` `yyyy-MM`, optional, default now in Dhaka, malformed → 422 (ADR 0016).

The two routes this bolt owns (ADR 0021 GR-066 — ten endpoints plus `/health`; these two are among
the ten, owned here): `GET /reports/leads?month=` and `GET /targets/me`.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Won / open / lost** | The three report buckets: `won`; `new`/`contacted`/`quotation`; `lost` (ADRs 0017, 0021) | Not an order status; not a lead's entire history |
| **Open lead** | `new`, `contacted` or `quotation` (GR-035 — ADR 0017) | Not "this month's lead"; not closed |
| **Report month** | The Dhaka calendar month a lead's stage last changed in (GR-029 — ADR 0019) | Not the creation month; not the deadline month |
| **`month=`** | `yyyy-MM`, optional, default now in Dhaka (GR-030 — ADR 0016) | Not an ISO week (`week=`); not a date |
| **First-contact speed** | Assignment → `first_contacted_at`, in working hours (GR-071 — ADR 0019; ADR 0006 clock) | Not from creation; not wall-clock hours; not the client's `deadline` |
| **Never contacted** | A lead never moved to `contacted` — no speed figure, still in the report (AC23.2) | Not a dropped row; not a zero speed |
| **Won revenue** | Sum of `leads.amount` of a salesperson's `won` leads for the report month (GR-072; GR-056) | Not confirmed orders (GR-059 — none exist); not the value of all leads |
| **Monthly target** | One `targets` row per salesperson per calendar month (GR-060 — ADR 0019) | Not a column on `employees`; not a shared default |
| **No target set** | No `targets` row for the salesperson and month — a stated absence (AC24.3) | Not a target of zero |
| **Seed target** | ৳5,00,000 per seeded salesperson — seed data only (GR-073 — ADR 0019) | Not a business default in code |
| **`৳` sign** | The taka symbol, `৳5,00,000.00` (GR-058 — ADR 0019; ADR 0007) | Not the letters `BDT`; not `৳ BDT`; never omitted |
| **decimal(18,2)** | The money type, banker's rounding (GR-057 — ADR 0019) | Not float or double |
| **Team** | Every employee whose `manager` column names that manager (GR-014 — ADR 0012) | Not a `teams` table; not all salespeople |

## Invariants Carried Forward

1. Per salesperson, three counts — won, open, lost — for the Dhaka month the lead's stage last
   changed (AC22.1, AC22.6; GR-029, GR-035 — ADR 0019, ADR 0017).
2. A salesperson with no leads in the month appears **with zero** for all three, never missing
   (AC22.2) — a left join, not an inner join.
3. A manager's report covers only that manager's team — the `manager` column (AC22.3; GR-014 —
   ADR 0012). A salesperson is denied `GET /reports/leads` → **403** (ADR 0013; ADR 0018).
4. `month=` is `yyyy-MM`, optional, default now in Dhaka; malformed → **422 naming the field**
   (AC22.5; GR-030 — ADR 0016).
5. A lead moved to `contacted` shows its speed; one never moved to `contacted` shows **no speed
   and is not dropped** (AC23.1, AC23.2).
6. The sooner-contacted lead shows the smaller speed (AC23.3).
7. First-contact speed is assignment → `first_contacted_at` in working hours (ADR 0006 clock,
   determined in Dhaka) — never from creation (AC23.4; GR-071 — ADR 0019).
8. Won revenue is the sum of `leads.amount` of `won` leads — the target counts won leads, no
   orders concept (AC24.2, AC24.6; GR-072, GR-059 — ADR 0024; GR-056 — ADR 0019).
9. A salesperson with no target set sees a statement that none is set, never a zero (AC24.3).
10. `GET /targets/me` reads only the caller's own target; a colleague's target or revenue answers
    **404, never 403** (AC24.4; ADR 0003; ADR 0018 GR-015; ADR 0013).
11. Every amount anywhere is in taka (BDT), `decimal(18,2)`, banker's rounding, rendered with the
    `৳` sign and two decimals — never a float, never without a sign (AC24.5; GR-057, GR-058 —
    ADR 0019; MR-7).
12. The target's month and the report's month read the same boundary — the Dhaka calendar month,
    `month=` `yyyy-MM`, default now in Dhaka (AC24.7, AC22.5; ADR 0016, ADR 0019).
13. Timestamps stored in UTC, judged in `Asia/Dhaka`; the clock is injected (ADR 0002; ADR 0016).
14. Scope is applied in the data-access layer, never in an endpoint; caller identity comes from the
    token claim — sign-in is connected (ADR 0014; ADR 0003).
15. Report and target queries are bounded, so a growing month cannot return an unbounded list (unit
    brief Non-Functional).

## Story Coverage (model stage)

Every `Blocked:` marker on stories 022–024 is **covered by a ruling**:

| Criterion | Marker in story | Covered by |
|---|---|---|
| AC22.3 manager's team | `Blocked: BRD OQ-27` | GR-014 — ADR 0012 (`manager` column) |
| AC22.4 which roles may read the report | `Blocked: SRS OQ-25` | GR-012 — ADR 0013 (owner allow, manager allow own team, salesperson deny, operator deny; denied → 403, ADR 0018) |
| AC22.5 month boundary + `month=` format | `Blocked: SRS OQ-10`, `Blocked: SRS OQ-16` | GR-029 — ADR 0019 (month stage last changed, Dhaka); GR-030 — ADR 0016 (`yyyy-MM`, optional, default now in Dhaka, 422 malformed) |
| AC22.6 which stages are open | `Blocked: SRS OQ-37` | GR-035 — ADR 0017 (`new`, `contacted`, `quotation`) |
| AC23.4 speed's start and unit | `Blocked: SRS OQ-33` | GR-071 — ADR 0019 (assignment → `first_contacted_at`, working hours, ADR 0006 clock) |
| AC24.1 target and employee record reconcile | `Blocked: SRS OQ-20` | GR-060 — ADR 0019 (`targets` table, one row per salesperson per month) |
| AC24.5 sign and numeric type | `Blocked: BRD OQ-38`, `Blocked: SRS OQ-24` | GR-058 — ADR 0019 (`৳` symbol); GR-057 — ADR 0019 (`decimal(18,2)`, banker's rounding) |
| AC24.6 where the amount lives + what is counted | `Blocked: SRS OQ-18` | GR-056 — ADR 0019 (`leads.amount`); GR-072 (won leads, 2026-12-22); GR-059 — ADR 0024 (no orders) |
| AC24.7 target's month boundary | `Blocked: SRS OQ-10` | GR-029 — ADR 0019 (Dhaka calendar month of last stage change) |

**Still open against the gap register (neither touches this unit):** GR-080 (submission deadline
and results date) and GR-088 (OKR target bands) (`aidlc-docs/gap-register.md` lines 12, 284, 302).
GR-079 is partially open — the page size (20/100) is ruled, the default sort and which lists are
paged remain open (gap register line 276); see waiting item 3.

## Waiting on a ruling / left to a later stage

1. **The stage-last-changed moment has no column in the designed `leads` table.** ADR 0019 (GR-029)
   attributes a lead to the Dhaka month its stage last changed, but bolt 002's approved design
   (`memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md`) lists no
   `stage_changed_at` column and `lead_owner_history` records ownership changes, not stage changes.
   **WAITING** — no column or derivation is invented here; the design stage must record this and
   seek a ruling (or confirm a reading from a source).
2. **A lead with no owner (a waiting lead, GR-049 — ADR 0017).** It belongs to no salesperson, so
   the per-salesperson report has no row to count it under. No source states how the report treats
   a waiting lead. Recorded, not chosen.
3. **GR-079 remainder — default sort and paging of the report.** The page size (default 20, maximum
   100) is ruled (bolt 002 design); the default sort, the default filters and whether the report's
   per-salesperson rows are paged remain open (gap register line 276). Also `GET /targets/me`'s
   response shape beyond the fields named here is design's.
4. **GR-054 remainder — column design of `targets`** beyond GUID keys (ADR 0015) and the three
   columns ADR 0019 names: index/constraint shapes are the design stage's.
5. **GR-088 (OKR target bands)** — still open; out of this unit's code (the PRD's §8 band markers).

The model stage stops here at the human checkpoint.
