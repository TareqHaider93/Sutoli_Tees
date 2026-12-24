---
created: 2026-12-22T00:00:00Z
updated: 2026-12-24T00:00:00Z
---

# Story Index

The 24 user stories, traced from the business requirement to the acceptance criterion to the
vertical slice that delivers it, the test that proves it, and **the developer who owns it**.

**The stories themselves live in `aidlc-docs/stories/`** — one file per story, written by the
Product Owner, each with its Given/When/Then acceptance criteria and the QA checkpoint that
proves it. Those files are the source. This index is the cross-reference.

Each story's memory-bank file lives under
`memory-bank/intents/001-sutoli-tees-crm-hr/units/{unit}/stories/{id}.md` and is elaborated
from its `aidlc-docs/stories/` counterpart. Where the two differ, **`aidlc-docs/` wins**.

**No story carries a status in `aidlc-docs/`.** Status lives only here, and every story still reads
`draft` — not because the API has no business code, but because **no bolt has been completed**.
`src/api` holds code for all five units; the reason the status has not moved is that the tests were
written and not run, and only `bolt-complete.cjs` may set a story's `status` and `implemented`. The
front end and its browser tests are committed and drive the live API.

---

## The stories

| # | Story | Epic | Unit | Slice | Requirements | Criteria | QA | Status | Owner | BMAD story file |
|---|---|---|---|---|---|---|---|---|---|---|
| 001 | An owner keeps employee records with role, seniority and login | E01 | 001 | V1 | BR-5, MR-3, MR-4 | 6 | QA-01…06 | draft | Kashfia | `aidlc-docs/stories/001-employee-records-with-role-seniority-and-login.md` |
| 002 | Every role signs in and every route is checked on the server | E01 | 001 | V1 | BR-5, MR-3 | 6 | QA-07…12 | draft | Kashfia | `aidlc-docs/stories/002-every-role-signs-in-and-every-route-is-checked.md` |
| 003 | A salesperson reads a customer's history before calling | E01 | 001 | V1 | BR-1, MR-3, MR-4 | 4 | QA-13…16 | draft | Kashfia | `aidlc-docs/stories/003-a-salesperson-reads-a-customers-history.md` |
| 004 | A record that is not yours answers the same as one that does not exist | E01 | 001 | V1 | BR-1, BR-5, MR-3 | 5 | QA-17…21 | draft | Kashfia | `aidlc-docs/stories/004-a-record-that-is-not-yours-answers-404.md` |
| 005 | A lead records the quantity, sizes, colours and deadline the client asked for | E02 | 002 | V1 | BR-2, MR-6 | 5 | QA-22…26 | draft | Kashfia | `aidlc-docs/stories/005-a-lead-records-quantity-sizes-colours-and-deadline.md` |
| 006 | A lead moves through new, contacted, quotation, won and lost | E02 | 002 | V1 | BR-3 | 6 | QA-27…32 | draft | Kashfia | `aidlc-docs/stories/006-a-lead-moves-through-the-five-stages.md` |
| 007 | A lead cannot be lost without a reason | E02 | 002 | V1 | BR-3, MR-6 | 4 | QA-33…36 | draft | Kashfia | `aidlc-docs/stories/007-a-lead-cannot-be-lost-without-a-reason.md` |
| 008 | Every ownership change is kept in the lead's history | E02 | 002 | V1 | BR-3 | 5 | QA-37…41 | draft | Kashfia | `aidlc-docs/stories/008-every-ownership-change-is-kept-in-history.md` |
| 009 | A name written in Bangla saves, searches and prints unchanged | E02 | 002 | V1 | BR-2, BR-3, MR-4 | 5 | QA-42…46 | draft | Kashfia | `aidlc-docs/stories/009-a-bangla-name-saves-searches-and-prints.md` |
| 010 | An employee requests leave and an approver approves it | E03 | 003 | V1 | BR-6, MR-5 | 6 | QA-47…52 | draft | Rakibul | `aidlc-docs/stories/010-an-employee-requests-leave-and-it-is-approved.md` |
| 011 | Leave is counted in working days, and only approved leave makes a person absent | E03 | 003 | V1 | BR-6, MR-1, MR-5 | 7 | QA-53…59 | draft | Rakibul | `aidlc-docs/stories/011-leave-is-counted-in-working-days.md` |
| 012 | An employee checks in and checks out, and a checked-out person is away | E03 | 003 | V1 | BR-7, MR-5 | 7 | QA-60…66 | draft | Rakibul | `aidlc-docs/stories/012-check-in-and-check-out-and-away-after-check-out.md` |
| 013 | The roster refuses a person on approved leave | E03 | 003 | V1 | BR-8, MR-5 | 6 | QA-67…72 | draft | Rakibul | `aidlc-docs/stories/013-the-roster-refuses-a-person-on-approved-leave.md` |
| 014 | The roster refuses a person placed in two shifts at the same time | E03 | 003 | V1 | BR-8 | 4 | QA-73…76 | draft | Rakibul | `aidlc-docs/stories/014-the-roster-refuses-two-shifts-at-the-same-time.md` |
| 015 | A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave | E04 | 004 | V2 | BR-9, MR-5 | 7 | QA-77…83 | draft | Tareq | `aidlc-docs/stories/015-a-new-lead-goes-only-to-an-eligible-salesperson.md` |
| 016 | A lead of 100 pieces or more goes only to a senior salesperson | E04 | 004 | V2 | BR-9 | 5 | QA-84…88 | draft | Tareq | `aidlc-docs/stories/016-a-lead-of-100-pieces-or-more-goes-only-to-a-senior-salesperson.md` |
| 017 | The fewest open leads wins, and on a tie the longest wait since the last lead | E04 | 004 | V2 | BR-9, MR-6 | 7 | QA-89…95 | draft | Tareq | `aidlc-docs/stories/017-fewest-open-leads-wins-and-the-longest-wait-breaks-the-tie.md` |
| 018 | With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in | E04 | 004 | V2 | BR-10, MR-5 | 7 | QA-96…102 | draft | Tareq | `aidlc-docs/stories/018-the-lead-waits-the-manager-is-told-and-it-is-given-out.md` |
| 019 | Two leads arriving at the same moment never break the fewest-open rule | E04 | 004 | V2 | BR-9, MR-6 | 6 | QA-103…108 | draft | Tareq | `aidlc-docs/stories/019-two-leads-at-the-same-moment-never-break-the-fewest-open-rule.md` |
| 020 | The 2-working-hour clock counts only shift hours on working days | E04 | 004 | V2 | BR-11, MR-1, MR-2 | 8 | QA-109…116 | draft | Tareq | `aidlc-docs/stories/020-the-two-working-hour-clock-counts-shift-hours-on-working-days.md` |
| 021 | The per-minute job moves a lead past its deadline and tells the manager | E04 | 004 | V2 | BR-11, MR-1, MR-2 | 8 | QA-117…124 | draft | Tareq | `aidlc-docs/stories/021-the-per-minute-job-moves-a-lead-past-its-deadline.md` |
| 022 | The report gives won, open and lost leads per salesperson for a month | E05 | 005 | V2 | BR-4, MR-3 | 6 | QA-125…130 | draft | Rakibul | `aidlc-docs/stories/022-the-report-gives-won-open-and-lost-per-salesperson.md` |
| 023 | The report gives how fast each lead was first contacted | E05 | 005 | V2 | BR-4 | 4 | QA-131…134 | draft | Rakibul | `aidlc-docs/stories/023-the-report-gives-how-fast-each-lead-was-first-contacted.md` |
| 024 | A salesperson sees their own won revenue against their monthly target, in taka with its sign | E05 | 005 | V2 | BR-12, MR-3, MR-7 | 7 | QA-135…141 | draft | Rakibul | `aidlc-docs/stories/024-won-revenue-against-the-monthly-target-in-taka.md` |

**24 stories · 5 epics · 6 units · 141 acceptance criteria · 141 QA checkpoints · QA-01…QA-141 contiguous.**

---

## The work queue

The `Owner` column is what makes this usable as a queue. Each person opens one file and sees
their work.

| Developer | Stories | Units | Bolt |
|---|---|---|---|
| **Kashfia** | 001–009 | 001, 002 | `001-access-and-reference`, `002-leads-and-lifecycle` |
| **Rakibul** | 010–014, 022–024 | 003, 005 | `003-shifts-roster-leave-attendance`, `005-reports-and-targets` |
| **Tareq** | 015–021 + the shared `common/` layer | 004 | `004-lead-assignment` |
| **Minhaz** | the six surfaces + the `e2e/` tests | 006 | `006-web-and-e2e` |

**Ownership is by source subtree, not by story.** Nobody edits a file another person owns; a
needed change goes in `aidlc-docs/aidlc-state.md` and is asked for. The reasoning is in
`docs/work-distribution.md` §2.

---

## The order

```
001-access-and-reference (E01) ──┐
003-shifts-roster-leave-attendance (E03) ┴─► 002-leads-and-lifecycle (E02)
                                                 └─► 004-lead-assignment (E04) ─► 005-reports-and-targets (E05)
006-web-and-e2e — requires 001–005; Minhaz starts on the roster view and the target view in parallel
```

**Unit 004 is the critical path.** It cannot start until 002 **and** 003 land — requirement 9
reads three things at once: rostered for the current shift (003), checked in (003), not on
approved leave (003), and how many open leads they hold (002).

**The six rulings unit 004 used to wait on are answered** — GR-027 (ADR 0016), GR-036, GR-037,
GR-038 and GR-049 (ADR 0017) and GR-053 (ADR 0020), all on 2026-12-23. No developer resolved one.
The `Blocked:` markers those rows left on the criteria stay until a human lifts them.

---

## The MVP cut line

If the deadline lands before everything is done, cut in this order — and say out loud what was
dropped.

| Keep | Cut first |
|---|---|
| 001, 002, 003, **004** | 005 — but **story 024 is the target screen** the brief's req 12 asks for, so it is not free to drop |
| The per-minute job (021) — without it requirement 11 never fires and the demo's second half does not replay | surface polish, not the surface |

**The brief's demo is the acceptance test, and it needs unit 004 in full.** A senior salesperson
on leave, the other checks in, the 300-piece lead goes to the one at work, then a lead left
uncontacted moves on after 2 working hours — that single scenario exercises stories 010, 012, 013,
015, 016, 018 and 021 together. **If 004 is cut, the demo does not replay and the project fails
its own acceptance.**

---

## Status vocabulary

The specsmd validator enforces this vocabulary; the memory-bank artifacts use it exactly.

| Artifact | Values | This project's value today |
|---|---|---|
| Story | `draft → ready → in-progress → implemented → tested → **complete**` (terminal) | `draft` — all 24, because no bolt is `complete` |
| Bolt | `planned \| in-progress \| complete \| blocked` | `in-progress` — all six |
| Unit | `ready \| stories-defined \| in-progress \| complete` | `in-progress` — all six, as the cascade requires of a unit with an in-progress bolt |
| Intent | `draft \| context-defined \| units-decomposed \| units-defined \| construction \| complete` | `construction` — `requirements.md` reads `construction`; `inception-log.md` still reads `in-progress`, which is not in the intent vocabulary |

**The terminal story status is `complete`, and it must carry `implemented: true`.** This is not a
preference — it is what the framework's own scripts enforce:

- `bolt-complete.cjs:346` skips a story only when `status === 'complete' && implemented === true`;
  line 356–357 writes exactly that pair when a bolt finishes.
- `status-integrity.cjs:170` flags a story as inconsistent when its bolt is `complete` and the story
  is anything else, and names the expected value `complete, implemented: true`.

**The framework contradicts itself here, and this project follows the scripts.** The inception
template `.specsmd/aidlc/templates/inception/story-template.md:86` documents the terminal value as
`done`. A story written to `done` is reported inconsistent by `status-integrity.cjs` the moment its
bolt completes. **Write `complete`, never `done`.** `FleetManagement`'s shipped `story-index.md`
shows `complete` on every finished story, which is the behaviour, not the template's prose.

**Do not hand-edit a story's `status` or `implemented`.** The last stage of a bolt ends by running
`node .specsmd/aidlc/scripts/bolt-complete.cjs {bolt-id}`, which sets both on every story the bolt
lists. A hand-edited value is the one thing the cascade cannot repair.

**A `Blocked: GR-nnn` marker on an acceptance criterion is the correct outcome, not a defect.**
It says "no human ruling behind this value". No agent resolves one.

---

## Reading one story

1. `aidlc-docs/stories/NNN-*.md` — the acceptance criteria and the QA ids that prove them
2. `memory-bank/intents/001-sutoli-tees-crm-hr/units/{unit}/stories/NNN-*.md` — the elaborated
   story: technical notes, dependencies, edge cases, out of scope
3. The unit's `unit-brief.md` — the entities, operations and constraints
4. `memory-bank/bolts/{bolt}/bolt.md` — the stage checklist
5. `memory-bank/standards/decision-index.md` — the ADRs whose `Read when:` line names your area
6. `aidlc-docs/aidlc-state.md` — anything raised overnight

**If a criterion carries `Blocked: GR-nnn`, stop on that criterion.** Record it and ask.
