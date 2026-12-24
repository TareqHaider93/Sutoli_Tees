# ADR 0022 — The seed, the deployment and the test tooling

**Status:** Decided

**Read when:** writing the seed data, the compose file, the deployment plan, the per-minute worker, or the e2e suite.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-005, GR-006, GR-007, GR-008, GR-009, GR-024, GR-025, GR-026,
GR-078, GR-075, GR-076** and **GR-077**. Amends the "Left open" note of
[ADR 0006](0006-two-working-hour-deadline-clock.md) (the scheduler is decided here).

## Context

No platform, host, topology, worker model or scheduler is named anywhere. The brief gives headcounts only — one owner,
"sales staff (5 of them, 2 senior)", "6 operators" — and no names, no email addresses, no shift assignment, no seed
volumes. The test rules name a coverage report, "at least 8 stories", complexity 15 and under 5% duplication without
saying whether they are gates.

## Source

- Brief requirement 8: the roster refuses a person on approved leave and a person in two shifts at the same time.
- Brief, roles: "1 owner, 1 sales manager, 5 sales staff (2 of them senior), 6 operators" (L8–L9).
- Brief, tech specs: "runs every minute" (L47).
- `instructions.md` §Build item 5: "any worker"; §Deploy item 1: the environments and the server.
- `instructions.md` §Test items 4, 8; §Hand in item 3.
- [ADR 0008](0008-stack-and-database.md): .NET 10 minimal API, EF Core, SQL Server 2022, Angular, Playwright.
- [ADR 0009](0009-repo-layout.md): `src/api`, `src/web`, `e2e`.
- [ADR 0006](0006-two-working-hour-deadline-clock.md): the per-minute job.

## Decision

### GR-005 — no mobile surface

**No mobile app is built.** The brief names no mobile surface and the front end is Angular
([ADR 0008](0008-stack-and-database.md)); no `parts` entry for mobile exists.

### GR-006 and GR-007 — one Linux host, nginx in front of Kestrel

**The deployment is a single Linux host with nginx** terminating TLS, serving the Angular static files, and proxying
`/api` to Kestrel. There is no separate reverse-proxy host, no CDN, no load balancer.

### GR-008 — the worker is in-process

**The per-minute job is a `BackgroundService` inside the API process.** It is not a second container and not a
separate service.

### GR-009 — a .NET `PeriodicTimer` with a one-minute period

**The scheduler is a `PeriodicTimer` with a one-minute period.** Everything runs under a single `docker compose up`,
which is what the module rules require.

The job has two duties — the 2-working-hour reassignment and the shift-end attendance close
([ADR 0006](0006-two-working-hour-deadline-clock.md), [ADR 0016](0016-time-zones-and-the-calendar.md)) — and both
are idempotent per run.

### GR-024, GR-025, GR-026 and GR-078 — a demo-shaped fictional seed

**The seed is fictional and shaped to replay the demo:**

- one `owner`, one `sales manager`, five salespeople (**two of them senior**), six operators;
- the two senior salespeople are the **first two salespeople by name order**;
- the six operators are split **three and three** across the two shifts (10:00–16:00 and 16:00–22:00);
- the roster covers **Sunday–Thursday**, the working days of [ADR 0001](0001-working-days-and-weekend.md);
- every address is an `example.com` address — no real personal data;
- the seeded leads, roster, leave and attendance replay the demo's story: an ineligible senior skipped by the
  eligibility query, a 300-piece lead going to the senior who is checked in, an uncontacted lead moving after 2
  working hours.

The seed target figure is ৳5,00,000 ([ADR 0019](0019-money-targets-and-reports.md), GR-073).

### GR-075 — Playwright 1.66.1

**The QA automation tool is Playwright, at version 1.66.1**, in `e2e/`.

### GR-076 and GR-077 — the coverage and size figures are illustrative, not gates

**The coverage percentages, the "at least 8 stories" count, the complexity-15 limit and the under-5%-duplication figure
are illustrative, not gates.** No CI step fails on them; the reports are produced because §Test asks for them.

A Playwright coverage report is skipped for now.

## Consequences

- `docker compose up` starts one API container (with the worker in-process) and the database; nginx is configured in
  the deployment plan.
- The seed lives in one file, marked as fictional, with the demo replay described above.
- `e2e/` pins Playwright 1.66.1.
- No mobile `parts` entry, no customer endpoint, no extra container.
- GR-088 (the OKR bands) stays open; the PRD's "set at the A3 HITL" markers remain.

## Left open

- **GR-080** — the submission deadline and the results date.
- **GR-081** — the team name and the public repo's owner/name.
- **GR-083** — who repoints BMad's `core.output_folder` and when.
- **GR-084, GR-085, GR-086** — still open.
- **GR-088** — the OKR target bands, still open.
- **GR-089, GR-090** — the sign-in route path and the browser credential.
