# ADR 0017 — The assignment engine: what counts, who is next, and how a lead moves

**Status:** Decided

**Read when:** writing the eligibility query, the fewest-open count, the tie-break, `POST /leads`, the per-minute
reassignment job, or the check-in that releases a waiting lead.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-035, GR-036, GR-037, GR-038, GR-039, GR-040, GR-041, GR-042,
GR-043, GR-044, GR-046, GR-047, GR-049, GR-050** and **GR-051**. Amends the "Left open" sections of
[ADR 0004](0004-lead-assignment-inside-a-lock.md), [ADR 0005](0005-assignment-eligibility-and-tie-break.md) and
[ADR 0006](0006-two-working-hour-deadline-clock.md).

## Context

[ADR 0005](0005-assignment-eligibility-and-tie-break.md) transcribed the brief's rule — eligible, fewest open, longest
wait, seniority gate, notice, and the lead waits when nobody is eligible — and left every word of it undefined.
"Open" is not defined. "Waited longest since their last lead" does not say what it measures. "Next eligible salesperson"
does not say what happens when the next candidate is also unavailable, or how many times a lead may move.

[ADR 0006](0006-two-working-hour-deadline-clock.md) fixed what two working hours means and left open where the clock
starts. [ADR 0010](0010-serializable-assignment-lock.md) fixed the lock and left the write order unstated.

Fifteen questions sat between those records and a single line of assignment code.

## Source

- Brief requirement 3: "Stages: new, contacted, quotation, won, lost."
- Brief requirement 8: the roster "refuses a person on approved leave and a person in two shifts at the same time."
- Brief requirement 9: "A new lead goes only to a salesperson who is rostered for the current shift, checked in and not
  on approved leave. A lead of 100 pieces or more goes only to a senior salesperson. Among those, the one with the fewest
  open leads gets it; on a tie, the one who has waited longest since their last lead."
- Brief requirement 10: "If nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice; it
  is given out at the next check-in."
- Brief requirement 11: "A lead not moved to 'contacted' within 2 working hours goes to the next eligible salesperson,
  and the manager is told."
- Brief, tech specs: "a lead is assigned inside a lock … one owner per open lead."
- [ADR 0005](0005-assignment-eligibility-and-tie-break.md): the rule, and its five open questions.
- [ADR 0006](0006-two-working-hour-deadline-clock.md): the clock, and where it starts.
- [ADR 0010](0010-serializable-assignment-lock.md): the `SERIALIZABLE` transaction.
- [ADR 0015](0015-keys-seniority-and-customer-notes.md): the seniority flag reads `role = salesperson AND isSenior`.
- [ADR 0016](0016-time-zones-and-the-calendar.md): the roster week, and that shifts are UTC instants.
- GR-055, ruled at bolt 002's checkpoint: `leads.sizes` and `leads.colours` are free text with no per-pair count.

## Decision

### GR-035 — an open lead is `new`, `contacted` or `quotation`

**A lead is open while its stage is `new`, `contacted` or `quotation`, and closed once it is `won` or `lost`.** The
five stages the brief names have exactly two terminal values, and "open" is their complement.

The fewest-open count and the "one owner per open lead" check both read this one definition.

**The per-minute job's scan does not read it.** The job's test is the brief's own — "not moved to 'contacted' within 2
working hours" — so a lead already at `contacted` is out of its scope, and `quotation` is the case
[ADR 0006](0006-two-working-hour-deadline-clock.md) leaves open pending GR-087. The job scans open leads *minus those
already contacted*, which is not the same set as the count.

### GR-041 — the fewest-open count is every open lead, with no date limit

**A salesperson's open-lead count is every lead currently in `new`, `contacted` or `quotation`, however old.** No month
boundary, no time window.

A count bounded by a month would drop leads at the boundary while the salesperson still holds them, so the load would
read lighter than it is on the first of the month. All-time is also the reading the brief's own words give — "fewest
open leads", not "fewest open leads this month".

Rejected: all leads ever received, open or closed. That count never falls, so a salesperson who won a hundred leads
would be permanently last in line, and the brief says *open*.

### GR-036 — the two-hour clock starts at assignment and restarts on every move

**The 2-working-hour clock starts when a lead is assigned to a salesperson, and a reassignment starts it again from
zero for the new owner.** A lead waiting with no owner consumes nobody's two hours.

A lead that waited an hour for an eligible salesperson therefore arrives with its full two hours, not with one. The
deadline is a property of the assignment, not of the lead.

### GR-037 — the next eligible salesperson is the same ordering, minus the person who just lost it

**A reassignment re-runs the same eligibility query and the same fewest-open / longest-wait ordering over every
salesperson except the one who just lost the lead.** That person gets a notice. The lead does not count against them
after the move, because it is no longer theirs.

**If nobody else is eligible, the lead waits with no owner and the manager is told**, exactly as requirement 10 already
does for a new lead. The lead is never handed to an ineligible person as a fallback, and it does not bounce back to the
person who just lost it.

Rejected: keeping the lead with its current owner when nobody else is eligible. That would leave a lead with an owner who
is provably not eligible — the exact failure the brief opens with.

### GR-038 — a lead may move without limit

**A lead moves every 2 working hours for as long as it stays uncontacted. There is no cap.**

Every move writes a `lead_owner_history` row and a notice, so an uncontacted lead produces unbounded rows. That is the
cost of the ruling and is accepted: the brief's guarantee is that an uncontacted lead never sits still, and a cap would
make it sit still.

Rejected: a cap of any size, which invents a number the brief does not supply and creates a state — "a lead nobody will
take" — with no rule behind it.

### GR-039 — the tie-break reads the creation moment of the lead that salesperson most recently received

**"Waited longest since their last lead" is measured from the `created_at` of the lead that salesperson most recently
received**, whether or not they still hold it. **A salesperson who has never held a lead is treated as having waited
longer than anyone**, so a new salesperson is picked first on a tie.

The ordering is therefore: fewest open leads, then the earliest `created_at` among their received leads, then never-held
first.

Rejected: reading the assignment moment, which differs from creation only for a lead that waited before it was given
out — a window GR-036 has already made short; and reading the closing moment, which would let a salesperson holding one
open lead forever keep being picked.

### GR-040 — approving leave moves nothing

**Approving a leave request does not reassign that person's open leads.** They keep their leads and keep working them.
The eligibility query simply stops picking them for new leads while the approved leave covers the current shift.

Approval therefore touches `leave_requests` alone and needs no transaction against `leads`.

### GR-042 — the next owner is computed at the moment of the move

**There is no stored "next owner" column.** The per-minute job re-runs eligibility at the moment it moves the lead, so
the choice uses the roster, attendance and leave as they are then.

A stored next owner would be stale the moment it was written — the person could be on leave, checked out, or holding
five new leads by the time the lead moved. The demo's whole point is that the ineligible person is skipped.

### GR-043 — the lead row is written first, then assignment runs

**Inside the one `SERIALIZABLE` transaction of [ADR 0010](0010-serializable-assignment-lock.md), the lead row is written
first, then eligibility and selection run and set the owner.** A failure anywhere rolls the whole transaction back.

Writing the row first is what makes a waiting lead representable: GR-049 needs a stored lead with no owner, and that
state cannot exist if the owner is chosen before the insert.

### GR-049 — `POST /leads` answers 201 when nobody is eligible

**A lead that cannot be assigned because nobody is eligible is stored with no owner, and `POST /leads` answers
201 Created.** The response body says the lead is waiting. The manager's notice is written in the same transaction.

The lead exists and the caller learns its id, which is what requirement 10 describes — the lead waits. A 4xx would mean
the lead was never created, and then there is nothing to give out at the next check-in.

### GR-050 and GR-051 — the lock serialises the check-ins, and the longest-waiting lead goes first

**Two check-ins racing for one waiting lead are serialised by ADR 0010's transaction**: one runs to completion, then the
other. There is no separate rule for the race.

**When several leads are waiting, they are given out longest-waiting first**, by the order they began waiting.
**Every waiting lead is retried on every check-in**, and a check-in releases as many leads as it has eligible
salespeople for — a second check-in finds the first lead already taken and moves to the next.

### GR-044 — one shift per person per day

**The roster refuses a second roster entry for the same person on the same day, whatever the shift.** A person may work
one shift a day and no more.

The brief says the roster "refuses … a person in two shifts at the same time", and the two defined shifts — 10:00–16:00
and 16:00–22:00 — do not overlap, so a literal instant-overlap test could never fire and the requirement would be
unprovable. One shift per person per day is the reading that makes requirement 8 testable, and it is the rule a manager
would recognise: a double shift is a 12-hour day.

Rejected: a pure instant-overlap test, which is unreachable with the two shifts the brief defines and would silently
leave requirement 8 with nothing to refuse.

### GR-046 — quantity is a positive whole number with no maximum

**`leads.quantity` must be a whole number of 1 or more. There is no maximum.**

The brief gives 100 to 500 as the *typical* order and 100 as the seniority threshold. A threshold is not a bound, and a
typical range is not a limit — a 600-piece order is a real order. Bolt 002 already stores it as a plain `int` with no
constraint, so this ruling confirms what exists.

### GR-047 — the 100-piece gate reads `leads.quantity` as a whole

**The seniority gate reads `leads.quantity` as a single number.** There is no per-size or per-colour total.

GR-055 ruled `sizes` and `colours` free text with no per-pair count, so no per-size total exists to compute. This is the
only reading the ruled data model supports.

## Consequences

- **One definition of "open" is read by three things**: the fewest-open count, the one-owner-per-open-lead check, and the
  per-minute job's scan. They cannot drift apart.
- **A waiting lead has no owner, and that is the one exception to "one owner per open lead".** GR-049 stores it that way,
  and the check must treat a lead in `new` with a null owner as waiting rather than as a violation. This was already
  noted by ADR 0005 as OQ-37.
- **A lead that nobody contacts moves forever.** `lead_owner_history` and `notifications` grow without bound for an
  abandoned lead. Retention is **GR-062**, still open, and the backup window in the deployment plan depends on it.
- **The per-minute job re-runs the whole eligibility query per due lead.** With GR-038's unlimited moves and GR-042's
  no-stored-next-owner, cost scales with the number of overdue leads, not with a precomputed queue.
- **GR-041's count and GR-039's tie-break read different tables.** The count reads `leads` by owner and stage; the
  tie-break reads the most recent received lead's `created_at`. An index on `(owner_id, stage)` and one on
  `(owner_id, created_at)` serve them; bolt 002's `ix_leads_owner_id_deadline` serves neither and a new one is needed.
- **The demo replays.** A senior salesperson on approved leave is skipped by the eligibility query (GR-040 moves nothing,
  so their leads stay put); the 300-piece lead goes to the senior who is checked in; an uncontacted lead moves on after
  2 working hours from its assignment.
- **One shift per person per day is a roster rule, not a schedule rule.** It constrains `POST /roster-entries` only. It
  says nothing about which shift a person works or on which days — that is **GR-026**, still open.

## Left open

- **GR-053** — the in-app notice mechanism. This record decides *who* is told and *when*; it says nothing about how a
  notice is stored, delivered, surfaced or read. Requirements 9, 10 and 11 each end in a notice.
- **GR-061** — whether `lead_owner_history` records the reason for a change, and which parties it records. GR-037 makes a
  reassignment automatic, so "the reason" is always "2 working hours passed"; whether that is stored is unstated.
- **GR-062** — which changes are kept and for how long. GR-038's unlimited moves make this load-bearing.
- **GR-026** — which shift each operator works and on which days. One shift per day is ruled; the assignment is not.
- **GR-009** — the scheduling mechanism for the per-minute job.
- **The eligibility query's read of "the current shift".** GR-044 makes it one shift per person per day, so "the current
  shift" is the shift whose UTC interval contains now. At a boundary instant — 16:00 exactly, when one shift ends and the
  next begins — which shift is current is not stated.
