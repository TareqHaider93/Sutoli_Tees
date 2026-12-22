---
id: 009-a-bangla-name-saves-searches-and-prints
unit: 002-leads-and-lifecycle
intent: 001-sutoli-tees-crm-hr
status: draft
priority: must
created: '2026-12-22T00:00:00Z'
assigned_bolt: 002-leads-and-lifecycle
implemented: false
---

# Story: 009-a-bangla-name-saves-searches-and-prints

## User Story

**As a** salesperson who works in Bangla
**I want** names and letters to work in Bangla as well as English, from saving to printing
**So that** a customer or colleague whose name I write in Bangla is not mangled by the system.

## Acceptance Criteria

- [ ] **AC9.1** — Given a customer name written in Bangla, when it is saved and read back, then every character is returned unchanged.
- [ ] **AC9.2** — Given a lead's lost reason written in Bangla, when it is saved and read back, then every character is returned unchanged.
- [ ] **AC9.3** — Given a customer whose name is written in Bangla, when a person within scope searches for part of that name, then the customer is found.
- [ ] **AC9.4** — Given a customer whose name is written in English, when a person within scope searches for part of that name, then the customer is found, so search is not Bangla-only.
- [ ] **AC9.5** — Given a record whose name is written in Bangla, when it is printed, then the printed output shows the name unchanged. `Blocked: SRS OQ-29` — what "printing" covers in this system, and which fields and outputs are bilingual, is not stated.

## Technical Notes

- SRS-065 (names, letters and searches work in Bangla as well as English, from saving to printing; verification manual) and MR-4. `aidlc-docs/epics.md` §E02 "Blocked on" carries `Blocked: SRS OQ-29` — how far Bangla support reaches. GR-068 tracks it.
- `aidlc-docs/inception/application-design/erd.md` marks `customers.name` and `employees.name` `~Bangla and English, both accepted`, and `leads.lost_reason` is free text with no vocabulary. No collation, encoding or column type is decided anywhere — GR-054 owns the column design.
- SRS-093 makes lists sortable or filterable and SRS-092 pages them, so AC9.3 and AC9.4's search is a filter on a paged list. The page size, default sort and default filters are unresolved — SRS OQ-30 / GR-079.
- ADR 0003 — "a person within scope" means the per-user and per-manager-team scope, applied in the data-access layer; a record outside scope answers 404, never 403, so a search cannot leak another person's customer. ADR 0011 — routes are open until auth connects, so the caller identity comes from an explicit parameter.
- SRS-096 keeps logs free of passwords, tokens and personal data, so a searched name is never written to a log line. Whether the interface itself is bilingual, and which language each persona works in, is GR-069.
- The exact wording of every label in English and in Bangla is GR-070; the bilingual surface belongs to unit 006-web-and-e2e.

## Dependencies

### Requires
- 001-access-and-reference

### Enables
- 004-lead-assignment
- 005-reports-and-targets
- 006-web-and-e2e

## Edge Cases

| Scenario | Expected Behavior |
|----------|-------------------|
| A customer name written in Bangla is saved and read back (AC9.1) | Every character is returned unchanged |
| A lost reason written in Bangla is saved and read back (AC9.2) | Every character is returned unchanged |
| A search matches part of a Bangla name (AC9.3) | The customer is found |
| A search matches part of an English name (AC9.4) | The customer is found, so search is not Bangla-only |
| A Bangla name is printed (AC9.5) | Unresolved — `SRS OQ-29` / GR-068; what printing covers in this system, and which fields and outputs are bilingual, is not stated |
| A search crosses scripts, for example a Bangla query against an English name | Unresolved — `SRS OQ-29` / GR-068; how search matches across scripts is not stated |

## Out of Scope

- The employee name round-trip in Bangla — story 001 owns it, in unit 001-access-and-reference.
- The customer record and the customer's history — story 003, in unit 001-access-and-reference.
- The lead's stages, lost reason requirement and ownership history — stories 006, 007 and 008.
- The interface's own labels and whether it is bilingual — GR-069 and GR-070; the surfaces belong to unit 006-web-and-e2e.
- The collation, encoding and column types that make the round-trip work — GR-054, the column design of the ten tables.

## Proven By

- **QA-42** — AC9.1
- **QA-43** — AC9.2
- **QA-44** — AC9.3
- **QA-45** — AC9.4
- **QA-46** — AC9.5
