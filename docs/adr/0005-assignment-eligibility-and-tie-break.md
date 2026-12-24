# ADR 0005 — Assignment eligibility, seniority gate, tie-break, and the waiting lead

**Status:** Decided

**Read when:** writing the eligibility query, the assignee selection, the check-in handler that releases a waiting lead, or the notification on assignment.

## Context

Last month a 300-piece lead went to a salesperson who was on leave. The client waited six days and ordered elsewhere. The
brief turns that incident into rules: a lead may only go to someone who is at work, a large lead may only go to a
senior salesperson, and when nobody is at work the lead waits rather than being handed to someone unavailable.

## Source

- Brief requirement 9: "A new lead goes only to a salesperson who is rostered for the current shift, checked in and not
  on approved leave. A lead of 100 pieces or more goes only to a senior salesperson. Among those, the one with the
  fewest open leads gets it; on a tie, the one who has waited longest since their last lead. The salesperson gets an
  in-app notice."
- Brief requirement 10: "If nobody eligible is checked in, the lead waits and the sales manager gets an in-app notice;
  it is given out at the next check-in. A salesperson who has checked out counts as away, even if their shift has not
  ended."
- `instructions.md` §Every HR and CRM project, item 5: only approved leave counts; pending, refused or cancelled leave
  never makes a person absent.

## Decision

**Eligibility.** A salesperson is eligible for a new lead only when all three hold:

1. rostered for the current shift;
2. checked in;
3. not on approved leave.

**Seniority gate.** A lead of 100 pieces or more goes only to a senior salesperson.

**Selection.** Among the eligible salespeople, the one with the fewest open leads gets the lead. On a tie, the one who
has waited longest since their last lead gets it.

**Notice.** The salesperson who receives a lead gets an in-app notice.

**Nobody eligible.** If no eligible salesperson is checked in, the lead waits. The sales manager gets an in-app notice.
The lead is given out at the next check-in.

**Checked out.** A salesperson who has checked out counts as away, even if their shift has not ended. A waiting lead is
never assigned to a checked-out salesperson as a fallback.

These are the brief's own rules and are not team choices.

## Consequences

- The eligibility query joins roster, attendance and approved leave, and the seniority gate filters on top of it.
- The whole selection runs inside the lock of ADR 0004, so two concurrent leads cannot both see the same open-lead
  counts.
- Only approved leave disqualifies. Pending, refused and cancelled leave do not.
- `POST /attendance/check-in` is a trigger point: it releases waiting leads.
- A waiting lead has no owner until a check-in releases it, which is the one exception to "every open lead has one
  owner" — see the note below.
- SRS-016 to SRS-024 depend on this record.

## Left open

- **The in-app notice mechanism.** The brief says "in-app notice" and names a `notifications` table. It does not say how
  a notice is stored, delivered or read, or whether delivery is polled or pushed. Recorded in the SRS as OQ-07.
  **Still open** — GR-053, and [ADR 0018](0018-status-codes-leave-and-attendance.md) sharpens it: with several managers,
  a notice's recipient is a set.
- **Two check-ins racing for one waiting lead.** — **closed.** ADR 0010's `SERIALIZABLE` transaction serialises them:
  one runs to completion, then the other. Waiting leads are given out longest-waiting first, and every waiting lead is
  retried on every check-in. [ADR 0017](0017-the-assignment-engine.md), GR-050 and GR-051.
- **The "one owner per open lead" check and a waiting lead.** — **closed.** A waiting lead is stored with a null owner
  and `POST /leads` answers 201; the check treats a `new` lead with a null owner as waiting, not as a violation.
  [ADR 0017](0017-the-assignment-engine.md), GR-043 and GR-049.
- **"The sales manager".** — **closed.** Exactly one `owner` and any number of `sales manager` role holders; "the sales
  manager" of requirements 10 and 11 means every holder of the role, and a manager notice goes to all of them.
  [ADR 0018](0018-status-codes-leave-and-attendance.md), GR-022.
- **"Waited longest since their last lead".** — **closed.** Measured from the `created_at` of the lead that salesperson
  most recently received; a salesperson who has never held a lead is treated as having waited longest.
  [ADR 0017](0017-the-assignment-engine.md), GR-039.
- **What "open" means, and what "next eligible" means.** — **closed.** Open is `new`, `contacted` or `quotation`; the
  next eligible salesperson is the same ordering minus the person who just lost the lead, and the lead waits with no
  owner when nobody else is eligible. [ADR 0017](0017-the-assignment-engine.md), GR-035 and GR-037.
