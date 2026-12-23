---
unit: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-23T14:30:00Z'
---

# Construction Log: web-and-e2e

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 006-web-and-e2e | — | ddd-construction-bolt |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | Plan recorded | No bolt was split, appended, reordered or rescoped | Construction has not started — the unit is at `stories-defined` and every bolt is `planned` | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 006-web-and-e2e | — | planned | - |

## Execution History

- **2026-12-23T14:20:00Z**: 006-web-and-e2e stage-complete — design → adr (no ADR-worthy decision; skip) → implement. Design written: `ddd-02-technical-design.md` (Angular feature folders + `core`/`shared`; `/app` routes; one `ApiClient` with `withCredentials`, the ten brief paths + `/health` + `/auth/login` and no others; cookie-only session, no JS token; ADR 0013 visibility matrix + seam guards; six screens' four states; Bangla as stored, Dhaka display, `৳` money; Playwright `chromium` + `phone`, UI login, QA-01…QA-141 traces). Waiting-on-ruling kept: unnamed lead paths, role source for guards, 403 screen state, GR-079 sort/filters, GR-070 wording, notice surface. Human checkpoint reached; stopped. No source code read, analysed or modified; no story file edited.

- **2026-12-23T14:30:00Z**: 006-web-and-e2e stage-complete — adr → implement. No ADR written: no new ADR-worthy decision (every decision traces to ADRs 0008, 0013, 0014, 0016, 0021, 0022, 0023). The design's open note "how the browser learns the caller's role" reconciled by citing bolt 001's design §"API: `POST /auth/login`" — the 200 response body carries `employeeId`, `name`, `role` (no token), an agent design decision reviewed at a checkpoint, not a human ruling. Human checkpoint reached; stopped. No source code read, analysed or modified; no story file edited.

## Notes

- **The bolt carries no story ids.** This unit owns no stories of its own; it delivers the six
  surfaces the five units' endpoints serve and the browser tests that prove them. The `stories:`
  list in `bolt.md` is an empty list, not a missing one.
- **The bolt requires all five units and enables none.** It is the last in the dependency order —
  `requires_bolts` is 001 to 005, `enables_bolts` is empty and `blocks` is `false`.
- **The unit does not wait for all five units to start.** The roster view needs only unit 003's
  read endpoints and the target view needs only `GET /targets/me`, so Minhaz starts there — see
  `docs/work-distribution.md` §4.
