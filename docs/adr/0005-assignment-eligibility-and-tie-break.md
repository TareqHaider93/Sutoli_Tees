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
- **Two check-ins racing for one waiting lead.** Requirement 10 says a waiting lead "is given out at the next check-in"
  and is silent on two check-ins arriving together. The lock of ADR 0004 serialises them, but which salesperson wins
  under requirement 9's ordering — or whether the lead goes to the first check-in — is not stated. Recorded in the SRS
  as OQ-22.
- **The "one owner per open lead" check and a waiting lead.** The brief's key checks say one owner per open lead, and
  requirement 10 says a lead waits with nobody eligible. Whether a waiting lead is "open" for the purposes of that
  check, and how it is represented before it has an owner, is not stated. Recorded in the SRS as OQ-37.
- **"The sales manager".** Whether the sales manager of requirements 10 and 11 is the `sales manager` role in the
  tech-spec role list, and whether there is exactly one such person. Recorded in the SRS as OQ-17.
- **"Waited longest since their last lead".** What the wait is measured from when a salesperson has never held a lead,
  and whether the tie-break reads the lead's arrival time or its assignment time. Recorded in the SRS as OQ-41.
