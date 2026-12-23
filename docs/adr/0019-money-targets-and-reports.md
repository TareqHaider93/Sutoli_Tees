# ADR 0019 — Money, monthly targets and the report

**Status:** Decided

**Read when:** adding an amount column, formatting money, building the monthly target screen, or writing the report
query that attributes a lead to a month.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-029, GR-056, GR-057, GR-058, GR-060, GR-071, GR-073** and
**GR-074**. Amends the "Left open" note of [ADR 0007](0007-money-in-taka.md).

## Context

The brief asks for "a monthly target on their employee record" (L38) and names a `targets` table (L45). It supplies no
figure, no numeric type, no rounding rule and no sign. MR-6 asks for a "next follow-up date" the brief never mentions.
"Whether the target counts won leads or confirmed orders" is the brief's single `You decide` item.

## Source

- Brief requirement: "Each salesperson has a monthly target on their employee record" (L38).
- Brief, tech specs: the `targets` table (L45); "Money is in taka (BDT) and shown with its sign"
  (`instructions.md` §Every HR and CRM project item 7).
- [ADR 0007](0007-money-in-taka.md): money is in taka, shown with its sign.
- [ADR 0016](0016-time-zones-and-the-calendar.md): the judging zone is Asia/Dhaka; the calendar month is `month=`
  `yyyy-MM`.
- Bolt 002's `Lead`: `Amount` and `NextFollowUpDate` are not yet columns.

## Decision

### GR-056 — the amount is set at `won` and nowhere else

**`leads.amount` is nullable while the lead is open, and must be present before the stage becomes `won`.** A move to
`won` with no amount is refused with 422 naming `amount`. A lead that is closed as `lost` carries no amount
requirement.

The brief's field list does not make an amount mandatory at creation, and bolt 002's `Lead.Create` has no amount
parameter. Requiring it at creation would refuse a real lead whose price is not yet known.

Rejected: a non-nullable amount. It contradicts the brief's field list and the committed `Lead.Create` signature.

### GR-057 — `decimal(18,2)`, with banker's rounding

**Every money column is `decimal(18,2)`.** Aggregation and any rounding of a computed money value uses **banker's
rounding** (`MidpointRounding.ToEven`).

No float or double is used for money anywhere.

### GR-058 — the sign is the `৳` symbol

**Money is displayed with the `৳` symbol** (Bangladeshi taka sign), not with the letters `BDT`. The value is formatted
as `৳` followed by the figure with two decimals, e.g. `৳5,00,000.00`.

Rejected: `BDT` letters, and `৳ BDT` together. `instructions.md` asks for "its sign", and the symbol is the sign.

### GR-060 — a `targets` table, one row per salesperson per month

**The monthly target lives in the `targets` table**, one row per salesperson per calendar month: `employee_id`,
`month` (`yyyy-MM`), `amount` (`decimal(18,2)`). There is no target column on `employees`.

"On their employee record" describes where a manager reads it, not where it is stored; the brief names the table
itself.

### GR-073 — the seed target figure is ৳5,00,000

**Each seeded salesperson's monthly target is ৳5,00,000,** marked in the seed file as seed data. The brief supplies no
amount, and the target screen needs a figure to show.

This is seed data, not a business rule: no code reads `5,00,000` as a default.

### GR-029 and GR-071 — the report counts a lead in the month its stage last changed

**A lead is attributed to the calendar month — in Asia/Dhaka — in which its stage last changed.** A lead won on the
1st of a month counts in that month, whatever month it was created in. The month filter is [ADR 0016](0016-time-zones-and-the-calendar.md)'s `month=` `yyyy-MM`.

**"How fast each lead was first contacted" is measured from assignment to `first_contacted_at`, in working hours.**
The working-hour count is [ADR 0006](0006-two-working-hour-deadline-clock.md)'s clock — shift hours on working days.
A lead that waited before assignment starts its measure at assignment ([ADR 0017](0017-the-assignment-engine.md),
GR-036).

Rejected: measuring from creation, which would count the waiting window against the salesperson who never had the
lead.

### GR-074 — the lead list defaults to all open leads

**The lead list opens on every open lead.** "Open" is [ADR 0017](0017-the-assignment-engine.md)'s definition —
`new`, `contacted` or `quotation`.

A month filter is available ([ADR 0016](0016-time-zones-and-the-calendar.md)'s `month=`), but it is not the default:
a list that opens on a month with no leads makes the demo look empty.

## Consequences

- `leads.amount` is a nullable `decimal(18,2)`; a `won` move without one answers 422 naming `amount`.
- `leads.next_follow_up_date` is [ADR 0020](0020-notices-history-and-follow-up.md)'s subject.
- `targets` is one of the eleven tables [ADR 0015](0015-keys-seniority-and-customer-notes.md) lists; its key is a GUID
  and its `employee_id` a GUID foreign key.
- The report's month attribution is by last stage change, and a closed lead is never reopened
  ([ADR 0021](0021-the-api-surface-stage-transitions-and-language.md), GR-087), so the month a lead counts in is
  written once.
- **GR-059** (whether "confirmed orders" exist as a concept at all) is **still open**. This record rules the `targets`
  table, not what the target counts.

## Left open

- **GR-059** — whether "confirmed orders" exist as a concept. The brief's single `You decide` item; the tech specs
  name no orders table and no order endpoint.
- **GR-088** — the OKR target bands. Still open; the PRD's "set at the A3 HITL" markers remain.
- **GR-089 and GR-090** — the sign-in route path and how the browser holds the credential. Still open.
