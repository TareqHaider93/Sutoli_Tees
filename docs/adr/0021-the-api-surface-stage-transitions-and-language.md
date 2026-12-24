# ADR 0021 — The API surface, legal stage transitions and language

**Status:** Decided

**Read when:** adding or removing an endpoint, changing `Lead.MoveTo`, writing a screen or a label, deciding whether a
field accepts Bangla, or writing a test that asserts on label text.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-065, GR-066, GR-068, GR-069, GR-070** and **GR-087**. Amends
the "Left open" note of [ADR 0006](0006-two-working-hour-deadline-clock.md) (the `quotation` case).

## Context

The brief lists "ten key endpoints" (L46) and says the table is "a starting point" (L50). It names a `customers` table
and requirement 1 asks for "Customers, with their history", but names no customer endpoint and no customer screen. It
names five lead stages and no legal transitions between them. It requires the data to handle Bangla and never says
whether the interface is bilingual.

## Source

- Brief requirement 3: "Stages: new, contacted, quotation, won, lost."
- Brief requirement 1: "Customers, with their history" (L17).
- Brief: "Key endpoints" (L46); "a starting point" (L50).
- `instructions.md` §Build item 1: the API is fully described in the OpenAPI document.
- `instructions.md` §Code and Git item 6: "Screens look made for the job: real labels."
- [ADR 0009](0009-repo-layout.md): `src/api`, `src/web`, `e2e`.
- [ADR 0013](0013-role-to-action-matrix.md): the role-to-action matrix over the ten endpoints.
- src/tests/SutoliTees.Tests/ALeadCannotBeLostWithoutAReasonTests.cs — `a_lead_that_is_not_lost_carries_no_reason`
  moves `lost → quotation`.

## Decision

### GR-066 — ten endpoints and `/health`, nothing else

**The API is the ten endpoints the brief lists, plus `GET /health`.** No customer endpoint, no employee endpoint, no
notification endpoint.

`scripts/guard-scope.mjs` rule 2 (`ALLOWED_ROUTES`) stays as it is. The ten-endpoint list is closed by this ruling, and
the OpenAPI document must describe it exactly — §Build item 1.

### GR-065 — no customer screen

**There is no separate customer screen.** A customer's history is what [ADR 0015](0015-keys-seniority-and-customer-notes.md)'s
`customer_notes` table and the customer's leads hold, read from the lead screens. Requirement 1 is met inside the lead
screens because no customer endpoint exists (GR-066).

Rejected: a customer screen backed by invented endpoints.

### GR-087 — forward only; `won` and `lost` are terminal

**A lead may move only forward through the five stages: `new → contacted → quotation → won`, and any open stage →
`lost`. A closed lead (`won` or `lost`) never moves again. There are no exceptions.**

The committed test `a_lead_that_is_not_lost_carries_no_reason` in
`src/tests/SutoliTees.Tests/ALeadCannotBeLostWithoutAReasonTests.cs` moves `lost → quotation`, which this ruling
forbids. **That test is rewritten to assert the terminal rule** — a closed lead refuses a move — and the
"not lost carries no reason" assertion is kept for the `lost → won`-cannot-happen path by asserting reason-clearing is
unreachable.

Consequently `Lead.MoveTo`'s reason-dropping path (`LostReason` cleared on a move back to an open stage) is
**unreachable** and is deleted.

This also closes [ADR 0006](0006-two-working-hour-deadline-clock.md)'s `quotation` case: a lead can only reach
`quotation` through `contacted`, so `first_contacted_at` is always set and the per-minute job always has a measure.

Rejected: backward moves, and reopening a closed lead. Both invent a rule the brief does not supply.

### GR-068 and GR-069 — every free-text field accepts Bangla; the interface is English only for now

**Every free-text field accepts Bangla and English.** Search matches case-insensitively with the database collation
bolt 002 already uses. Printing is the browser's print of a page — no server-side document is generated.

**The interface language is English only for now; Bangla labels are a future input.** GR-069's "data in Bangla" holds
for the data; the bilingual interface is deferred, not designed.

### GR-070 — the English label set is the bootstrap

**The English labels are the exact wording every screen and UI test uses.** A bilingual layer is a later change; until
then one label set exists, and a test asserts on it.

## Consequences

- No endpoint is added to `ALLOWED_ROUTES`; guard rule 2 does not change.
- The OpenAPI document lists ten routes plus `/health`.
- `Lead.MoveTo` refuses a backward move and any move from `won` or `lost`; the reason-dropping code is deleted.
- One committed test is rewritten (the terminal rule) and must be updated before/with the `Lead.MoveTo` change.
- No Bangla label resource is created; the UI copy is English.
- `LEAD STAGES`: the transition check lives in the domain, not the endpoint.

## Left open

- **GR-089** — the path the sign-in route lives at.
- **GR-090** — how the browser holds the credential.
