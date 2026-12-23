---
id: ddd-02-technical-design
bolt: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
stage: design
created: '2026-12-22T00:00:00Z'
updated: '2026-12-22T00:00:00Z'
---

# Technical design — bolt 006-web-and-e2e

**Planned, not written.** The six surfaces and the browser specs are committed. Each section states what the design stage will
produce and which open id blocks it. No endpoint shape, component, test name or number beyond the
sources is asserted here.

## Purpose

Turn the six surfaces into a design that can be implemented: which route each surface takes under
`/app`, how each of the four states is rendered and made keyboard-reachable, how a 404 becomes the
not-found state without hinting at a record, how the typed error body becomes field-level errors,
and how the browser tests start the app and drive both viewports. The stack is fixed by ADR 0008 —
Angular 22.3.4 with `strict` and `strictTemplates`, built to static files and served by nginx from the
same origin — and ADR 0011 leaves sign-in set up but not connected.

## Endpoints

The brief's ten key endpoints, mapped to the bolt that owns each. **This bolt owns none of the ten**
— it consumes all of them.

| Endpoint | Owning bolt | Surface that reads it |
|---|---|---|
| `POST /leads` | 002-leads-and-lifecycle | Quotation and lead editor |
| `PATCH /leads/{id}/stage` | 002-leads-and-lifecycle | Lead detail |
| `POST /leave-requests` | 003-shifts-roster-leave-attendance | — no surface of the six names it |
| `POST /leave-requests/{id}/approve` | 003-shifts-roster-leave-attendance | — no surface of the six names it |
| `POST /attendance/check-in` | 003-shifts-roster-leave-attendance | Check-in and check-out |
| `POST /attendance/check-out` | 003-shifts-roster-leave-attendance | Check-in and check-out |
| `GET /roster?week=` | 003-shifts-roster-leave-attendance | Roster view |
| `POST /roster-entries` | 003-shifts-roster-leave-attendance | Roster view — the refusals arrive here |
| `GET /targets/me` | 005-reports-and-targets | Target view |
| `GET /reports/leads?month=` | 005-reports-and-targets | Lead list |

No version prefix on any of them. **Three surfaces need a path the brief does not name:** a read for
the lead list (`use-cases.md` UC6), a read for a lead by identifier, and an edit for an existing
lead's quantity, sizes, colours and deadline. The design stage records each as an open question and
does not invent a path. The `week=` and `month=` formats are ERD open question 7 / GR-029, GR-030.

## Data Access

There is none. This bolt is **stateless**: no store of its own, no cache, and nothing written except
through the endpoints the five bolts own. The design stage will say this explicitly, because a
client-side cache of a scoped list is exactly how a screen ends up showing another person's record
after a scope change.

The one list-shaped decision that belongs here is paging, sorting and filtering — **whose page size
and default sort are GR-079**. The design must take the parameters from the server's contract rather
than hard-code a size nobody has ruled.

## Transactions

None. The browser opens no transaction and takes no lock; the `SERIALIZABLE` assignment transaction
is bolt 004's (ADR 0010). The design stage will state that a screen must not retry a write on its own
in a way that could double-submit, because whether a duplicate submission answers 409 or 422 is
**GR-052** and the retry rule is not this bolt's to invent.

## The Clock

The front end holds no clock of its own for any rule. Timestamps arrive stored in UTC and are shown
in the company's zone, judged in `Asia/Dhaka` — ADR 0002. The design stage will say that a screen
renders the server's value rather than computing a deadline or a working-day count in the browser —
the 2-working-hour clock is bolt 004's and the working-day count is bolt 003's.

Blocked on: GR-027 (what the display zone is, and whether shift times are wall-clock or UTC
instants). A screen that renders a timestamp in the wrong zone shows the wrong shift.

## Error Contract

The typed body bolt 001 delivers: `{"errors":[{field,code,message}]}`. The design stage will say how
each state is produced from it:

- **Error state** — the server's own message, never a stack trace, with retry reachable from the
  keyboard. A 422 names the bad field, and on the quotation and lead editor each field error is shown
  next to that field and readable by a screen reader.
- **Permission-denied state** — a 404 becomes the not-found state, identical to a record that does
  not exist. The screen must not hint that a record is there, must not name its owner, and must not
  offer a "you may not see this" message. `src/web/src/app/not-found.component.ts` already carries
  "This page does not exist" for that reason.
- **Refusals** — the roster's two refusals are errors, not warnings. With what status the roster
  refuses is **GR-045**, and the status code when nobody eligible is checked in is **GR-049**; the
  design must render whatever the server answers rather than hard-code a code nobody has ruled.
- **Duplicate check-in** — the 409 case is shown as a clear message, never a crash. Whether a
  duplicate submission answers 409 or 422 is **GR-052**.

## Open Questions Blocking This Stage

- **GR-002** — which front end. **Answered by ADR 0008** — Angular 22.3.4 on nginx, same origin.
- **GR-012 / SRS OQ-25** — which actions each role may take, so no route can be guarded. Until then
  every route is open and no route is guarded — `app.routes.ts` already records this.
- **GR-018** — where a lead's money amount comes from, so the target view can render it.
- **GR-027** — the display zone, and whether shift times are wall-clock or UTC instants.
- **GR-029 / GR-030** — the month boundary and the `month=` format the lead list passes.
- **GR-045 / BRD OQ-33** — with what status the roster refuses an entry.
- **GR-049 / SRS OQ-13** — what `POST /leads` answers when nobody eligible is checked in.
- **GR-052 / SRS OQ-12** — whether a duplicate submission answers 409 or 422.
- **GR-053 / SRS OQ-07** — the notice mechanism, so no notice surface can be designed yet.
- **GR-057 / SRS OQ-24** — the money numeric type; ADR 0007 fixes the currency and the sign and
  explicitly does not state the type.
- **GR-058 / BRD OQ-38** — which sign form is shown.
- **GR-069 / SRS OQ-29** — how far Bangla reaches, and what "printing" covers.
- **GR-070** — the exact wording of every label, in English and in Bangla. Real labels are required;
  a placeholder string is not a label.
- **GR-075** — which QA automation tool. **Answered by ADR 0008** — Playwright in `e2e/`.
- **GR-079 / SRS OQ-30** — the page size, its default and its maximum, the default sort and the
  default filters.
- **SRS OQ-09** — which day a roster week starts on, so the roster view can lay out the week.
- **BRD OQ-27 / GR-014** — what defines a team, so a manager's list scope is shown correctly.
