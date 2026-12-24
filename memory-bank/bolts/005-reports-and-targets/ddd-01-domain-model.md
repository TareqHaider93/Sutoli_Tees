---
id: ddd-01-domain-model
bolt: 005-reports-and-targets
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-24T00:00:00Z'
---

# Domain model — bolt 005-reports-and-targets

**Written 2026-12-24, against the rulings of 2026-12-22 and 2026-12-23.** Every value below is a
ruling or a source; where one is missing it is named and left open. Nothing here is built.

## Why this stage may run

`bolt.md` declares `requires_bolts: [002-leads-and-lifecycle, 004-lead-assignment]`, and
`docs/work-distribution.md:58` says bolt `005` may start only when both are `complete`. Neither is:
`002` is `in-progress` and `004` has not started.

**Ruling of 2026-12-24 by Rakibul, developer: bolt `005` may start anyway.**
`docs/work-distribution.md:58` is superseded for bolt `005` by this entry, as line 56 was superseded
for bolt `003` on 2026-12-23.

What the ruling does **not** do:

- It does not close a row of `aidlc-docs/gap-register.md`.
- It does not make bolt `004`'s assignment seam exist. `src/api/SutoliTees/Domain/Assignment/` is
  absent, so no lead is assigned by the rule that is supposed to assign it.
- It does not answer the two timestamps in §"What this model cannot state" below. The report's month
  boundary and its first-contact speed both read an instant the `leads` table does not hold.

## Purpose

Two reads. `GET /reports/leads?month=` gives, per salesperson, how many leads were won, how many are
open and how many were lost in one month, and how fast each lead was first contacted.
`GET /targets/me` gives the caller their own won revenue against their own monthly target, in taka
with its sign.

The model exists to say what each of those numbers *is* — including the cases that look like a
correct answer and are not: a salesperson with no leads, a lead nobody ever contacted, and a
salesperson with no target set.

## Bounded Contexts

`erd.md` draws no bounded contexts, so they are argued from the ten tables it does draw.

| Context | Responsibility | In this bolt |
|---|---|---|
| Reporting | the per-salesperson counts and the first-contact speed for one month | reads `leads`, `employees` |
| Targets | one salesperson's target for one month, and their won revenue against it | owns `targets`; reads `leads` |
| Lead lifecycle | the five stages, the lost reason, the first move into `contacted` | nothing — bolt 002's |
| Assignment | who holds a lead, written inside the lock | nothing — bolt 004's, and the report reads what it wrote |

The last two are named because this bolt reads them and cannot repair them. A report that looks
right on data whose owners were never written by the assignment rule proves nothing about the rule.

## Entities

One of the ten tables the brief names is this bolt's own.

- **`targets`** — `Target`. `Id`, `EmployeeId`, `Month`, `Amount`. GR-060 rules the shape: one row
  per employee per month, and no target column on `employees`. "A monthly target on their employee
  record" is read as the target that belongs to that employee, held here. `Amount` is
  `decimal(18,2)` — GR-057, never a float.
- **`leads`** — read only. `Stage`, `FirstContactedAt`, `Value`, `OwnerEmployeeId`. `Value` is
  GR-056's money amount on the lead itself: optional while the lead is `new` or `contacted`, and
  required before the lead may move into `won`. **Neither the column nor the requirement is in
  `Domain/Leads/Lead.cs` or `Data/Configurations/LeadConfiguration.cs` today** — both files are
  Kashfia's, and the ruling was announced to her on 2026-12-23.
- **`employees`** — read only, from bolt 001. The people the report covers.
- **`lead_owner_history`** — read only. `ChangedAt` is the moment a lead went to an owner, and it is
  the only instant a lead row does not carry. See §"What this model cannot state".

No attribute beyond those is added. `erd.md` marks `targets.month` as "boundary not stated" and
`targets.amount` as "BDT, never a float"; GR-029 and GR-057 answer both.

## Value Objects

- **`ReportMonth`** — a month in `Asia/Dhaka`, written `YYYY-MM`, defaulting to the current Dhaka
  month when the parameter is omitted — GR-029 and GR-030. A lead belongs to the month its stage
  moved into `won`, decided in Dhaka. Both the report and the target read this one value, so the two
  screens cannot disagree about which month it is.
- **`OpenLeadCount`** — leads in `new`, `contacted` or `quotation` — GR-035. `won` and `lost` are
  closed. The same three stages are bolt 004's fewest-open ranking, so the report and the assignment
  cannot count differently.
- **`FirstContactSpeed`** — working hours from the lead's creation to the moment its stage first
  moved into `contacted` — GR-071. Shift hours on working days only, judged in Dhaka. A lead never
  moved into `contacted` has **no** speed: not a zero, and not a missing row.
- **`Money`** — `decimal(18,2)`, rounded half away from zero once, at the final figure shown or
  returned and never to an intermediate term — GR-057. Rendered `৳1,250.00 BDT` — GR-058. No amount
  is rendered without its sign and none as a float.
- **`WonRevenue`** — the plain sum of `Value` over the caller's leads in `won` for the month.
  GR-072 rules that the target counts won leads; there is no orders table and no order concept.

## Domain Services

- **The per-salesperson count.** A left join from `employees` to the month's leads, never an inner
  join: a salesperson with no leads appears with zero for all three counts rather than being
  missing.
- **The first-contact speed.** Computed per lead, from creation to `FirstContactedAt`, in working
  hours. It orders leads: the sooner-contacted lead shows the smaller figure.
- **The won-revenue sum.** The sum of `Value` over leads in `won` for the month, against the month's
  target row. A missing target row is "no target set", never a target of zero — a zero target against
  zero revenue reads as a salesperson who missed a target nobody set.

None of these takes a write transaction, and none takes bolt 004's `SERIALIZABLE` lock. A read that
took the assignment lock would contend with assignment for no reason.

## Domain Events

None. `erd.md` names no event and this bolt raises none. The in-app notice belongs to requirements
9, 10 and 11, its mechanism is GR-053, and it is not this bolt's.

## Repository Interfaces

- **`ReportRepository`** — the month's per-salesperson counts and the month's leads with their
  first-contact speed, one page of them. GR-079 rules that `GET /reports/leads` is paged: default
  20, maximum 100.
- **`TargetRepository`** — the caller's own target row for a month, or none. `GET /targets/me`
  returns one view and is **not** paged — GR-079.

Both apply bolt 001's scope in the data-access layer, never in an endpoint. `Caller` carries only
`EmployeeId` today; ADR 0011 keeps the caller in an explicit header until sign-in connects, so no
path reads an identity from a token claim.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| won revenue | the sum of `Value` over the caller's leads in `won` for the month | the value of all leads |
| no target set | no `targets` row for that employee and month | a target of zero |
| open lead | a lead in `new`, `contacted` or `quotation` | any lead that is not lost |
| first-contact speed | working hours from creation to the first move into `contacted` | the age of the lead |
| not contacted | a lead with no `FirstContactedAt` | a lead whose speed is zero |
| the month | the Dhaka month a lead was won in | the month it was created or assigned in |

## Invariants Carried Forward

- A salesperson with no leads in the month appears with zero for won, open and lost — AC22.2.
- A lead never moved to `contacted` appears with no speed and is not dropped — AC23.2.
- A sooner-contacted lead shows a smaller speed than a later one — AC23.3.
- A salesperson with no target sees a statement that none is set, never a zero — AC24.3.
- `GET /targets/me` reads only the caller's own target; a colleague's target or revenue answers 404,
  never 403 — AC24.4, ADR 0003, GR-015.
- A manager's report covers only that manager's team — AC22.3, **open: GR-014 defines no team**.
- Every amount anywhere is in taka and carries its sign; none is a float — AC24.5, GR-057, GR-058.
- Timestamps are stored in UTC and judged in `Asia/Dhaka` — ADR 0002.
- The `owner` role is unscoped; the per-user and per-manager-team scope applies to the other three
  roles — GR-013.

## What this model cannot state

Three things the design stage needs and no ruling supplies. None is resolved here.

1. **The instant a lead was created.** GR-071 measures first-contact speed from creation, and no
   column holds it. The only candidate in the schema is the first `lead_owner_history.ChangedAt`,
   and reading that as "creation" is an inference, not a ruling.
2. **The instant a lead was won.** GR-029 counts a lead in the month its stage moved into `won`, and
   `Lead.MoveTo` sets `Stage` and nothing else. Without the instant, the month boundary cannot be
   computed at all — this is not a rounding question.
3. **GR-079's default sort.** Two rulings of 2026-12-23 disagree: Rakibul rules newest first with no
   default filter, Kashfia records the sort as still open and proposes earliest deadline first for
   leads. A human chooses; no agent picks.

Items 1 and 2 are the same shape of ask on the same two files — `Domain/Leads/Lead.cs` and
`Data/Configurations/LeadConfiguration.cs`, both Kashfia's — as the `leads.value` column GR-056
already requires. They were put to the approver on 2026-12-24 and are unanswered.

## Open points carried into design

| Id | Question | Blocks |
|---|---|---|
| GR-014 | what defines a manager's team | AC22.3, every manager-scoped query |
| GR-012 | which roles may read the report | AC22.4 |
| GR-079 | the default sort, and the default filter | the report's page order and its test |
| GR-076 | whether the coverage target binds | the coverage gate, not the model |
| — | the creation instant and the won instant (§ above) | AC22.5, AC23.4, AC24.7 |

AC22.1, AC22.2, AC22.6, AC23.1, AC23.2, AC23.3, AC24.1, AC24.2, AC24.3, AC24.4, AC24.5 and AC24.6
are answerable from the rulings above. The remaining five are not.
