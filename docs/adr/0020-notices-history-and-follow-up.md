# ADR 0020 — Notices, ownership history, the follow-up date and the roster date

**Status:** Decided

**Read when:** writing the `notifications` table, the notice on assignment or on a missed deadline, the
`lead_owner_history` row, `leads.next_follow_up_date`, or the `roster_entries` date column.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-053, GR-061, GR-062, GR-064** and **GR-067**. Amends the
"Left open" note of [ADR 0005](0005-assignment-eligibility-and-tie-break.md) and
[ADR 0006](0006-two-working-hour-deadline-clock.md).

## Context

Requirements 9, 10 and 11 each end in "an in-app notice", and the brief names a `notifications` table without saying
how a notice is stored, delivered or read. MR-6 requires a "next follow-up date" the brief never mentions. §Build item
11 requires key changes to be kept, and names only `lead_owner_history`. The roster's date representation is
unstated.

## Source

- Brief requirement 9: "The salesperson gets an in-app notice."
- Brief requirement 10: "the sales manager gets an in-app notice".
- Brief requirement 11: "the manager is told".
- Brief, tech specs: the `notifications` table (L45).
- `instructions.md` §Build item 11: keep key changes.
- [ADR 0013](0013-role-to-action-matrix.md): a manager may move a lead's stage, narrowed to their own team.
- [ADR 0017](0017-the-assignment-engine.md): GR-037 adds a notice to the salesperson who lost the lead; GR-042 needs
  no stored next owner.
- [ADR 0018](0018-status-codes-leave-and-attendance.md): GR-022 — "the sales manager" is every holder of the role.

## Decision

### GR-053 — one `notifications` row per recipient, pulled on load

**A notice is one row per recipient**: `id`, `employee_id`, `lead_id` (nullable), `kind`, `body`, `created_at`,
`read_at` (nullable). A manager notice with several managers writes one row per manager.

**The client pulls notices when it loads**; there is no push channel and no polling interval. **Marking a notice read
sets `read_at`.** There is no delete: a read notice stays in `notifications` with its `read_at` set.

`kind` is a short discriminator the code defines — the record fixes its existence, not its wording; the `body` is
written by the server at the moment of the event.

Rejected: one row per notice with a recipient list, which cannot carry a per-recipient `read_at`; and a pushed
channel, which the brief does not name.

### GR-061 — `lead_owner_history` records the new owner and the moment only

**`lead_owner_history` stores the new owner and the moment of the change, and nothing else.** That is exactly what
bolt 002's `OwnershipChange` already stores (`Sequence`, `LeadId`, `OwnerEmployeeId`, `ChangedAt`).

There is no reason column and no column naming the previous owner — the previous owner is the preceding row for that
lead. GR-037 makes a reassignment automatic, so "the reason" would always be the same sentence; and GR-043
([ADR 0017](0017-the-assignment-engine.md)) writes the lead first, which means the history is written by the same
transaction and needs no narrative.

### GR-062 — history is kept forever

**Every change is kept for the life of the database. No history row is ever deleted or trimmed.**

GR-038 ([ADR 0017](0017-the-assignment-engine.md)) lets a lead move without limit, and this ruling accepts the growth.
The deployment plan's backup window is the whole database, not a rolling subset.

Rejected: any retention window, which would be a number the brief does not supply.

### GR-067 — `next_follow_up_date` is optional, and a manager is told when it passes

**`leads.next_follow_up_date` is a nullable calendar date, set by the salesperson.** It is not required at creation
and has no default.

**When the date passes with the lead still open, a manager notice is written.** The notice follows GR-053: one row per
sales manager.

MR-6 is therefore enforceable without blocking lead creation.

### GR-064 — `roster_entries` stores a calendar date

**`roster_entries` stores a calendar date** for the rostered day, not a weekday plus a week. A weekly roster is the
rows for that week; a one-off change is a single row.

The date is judged in Asia/Dhaka ([ADR 0016](0016-time-zones-and-the-calendar.md)), and one shift per person per day
is [ADR 0017](0017-the-assignment-engine.md)'s GR-044.

## Consequences

- `notifications` is one of the eleven tables [ADR 0015](0015-keys-seniority-and-customer-notes.md) lists; its key is a
  GUID and its `employee_id` and `lead_id` are GUID foreign keys.
- `lead_owner_history` needs no schema change: bolt 002 already satisfies GR-061.
- No scheduler or push service is introduced for notices; the client reads them on load.
- The missed-follow-up check is a duty of the per-minute job ([ADR 0006](0006-two-working-hour-deadline-clock.md)),
  idempotent per lead-date pair: a lead whose follow-up date passed is noticed once.
- `leads.next_follow_up_date` is a new nullable column on a bolt 002 table.

## Left open

- **GR-009** — the scheduling mechanism. Unchanged; see [ADR 0022](0022-the-seed-deployment-and-test-tooling.md).
- **GR-053's wording.** The record fixes the row shape and the delivery model; the text of each notice body is written
  by the implementer.
