# Two leads arriving at the same moment never break the fewest-open rule

BMAD agent: PO

**Story 19.** As the owner, I want lead assignment to run inside a lock, so that two leads arriving together never both land on the same salesperson and no open lead ever has two owners.

**Epic.** E04 · **Slice.** V2 · **Requirements.** BR-9, MR-6, SRS-058, SRS-059, SRS-060

## Acceptance criteria

- **AC19.1** — Given two leads arrive at the same moment and one salesperson holds the fewest open leads, when both are assigned, then the second lead sees the count that includes the first lead, so the two do not both go to the same salesperson on the same counts.
- **AC19.2** — Given two leads arrive at the same moment, when both assignments complete, then each lead has exactly one owner.
- **AC19.3** — Given an assignment is running, when the read of the open-lead counts and the write of the new owner are examined, then they happen inside one lock and not as two separate steps. The lock is a `SERIALIZABLE` transaction covering the whole decision — `docs/adr/0010-serializable-assignment-lock.md`, ruled by a human on 2026-12-22, closing SRS OQ-14 and GR-048.
- **AC19.4** — Given the per-minute job moves a lead at the same moment a new lead arrives, when both complete, then neither assignment sees the other's half-finished state, because the job takes the same lock. The lock is the `SERIALIZABLE` transaction of `docs/adr/0010`.
- **AC19.5** — Given a check-in releases a waiting lead at the same moment a new lead arrives, when both complete, then neither assignment sees the other's half-finished state, because the check-in takes the same lock. The lock is the `SERIALIZABLE` transaction of `docs/adr/0010`.
- **AC19.6** — Given an assignment completes, when the ownership change is read from history, then exactly one history row was written for it and not two.

## Proven by

- **QA-103** — AC19.1
- **QA-104** — AC19.2
- **QA-105** — AC19.3
- **QA-106** — AC19.4
- **QA-107** — AC19.5
- **QA-108** — AC19.6
