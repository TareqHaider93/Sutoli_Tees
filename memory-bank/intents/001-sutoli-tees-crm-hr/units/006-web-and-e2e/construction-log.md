---
unit: 006-web-and-e2e
intent: 001-sutoli-tees-crm-hr
created: '2026-12-22T00:00:00Z'
last_updated: '2026-12-24T00:00:00Z'
---

# Construction Log: web-and-e2e

## Original Plan

| Bolt ID | Stories | Type |
|---|---|---|
| 006-web-and-e2e | — | ddd-construction-bolt |

## Replanning History

| Date | Action | Change | Reason | Approved |
|---|---|---|---|---|
| 2026-12-22 | Plan recorded | No bolt was split, appended, reordered or rescoped | The plan is the inception decomposition and no evidence has contradicted it | — |

## Current Bolt Structure

| Bolt ID | Stories | Status | Changed |
|---|---|---|---|
| 006-web-and-e2e | — | in-progress | 2026-12-23 |

## Execution History

- **2026-12-23T14:20:00Z**: 006-web-and-e2e stage-complete — design → adr (no ADR-worthy decision; skip) → implement. Design written: `ddd-02-technical-design.md` (Angular feature folders + `core`/`shared`; `/app` routes; one `ApiClient` with `withCredentials`, the ten brief paths + `/health` + `/auth/login` and no others; cookie-only session, no JS token; ADR 0013 visibility matrix + seam guards; six screens' four states; Bangla as stored, Dhaka display, `৳` money; Playwright `chromium` + `phone`, UI login, QA-01…QA-141 traces). Waiting-on-ruling kept: unnamed lead paths, role source for guards, 403 screen state, GR-079 sort/filters, GR-070 wording, notice surface. Human checkpoint reached; stopped. No source code read, analysed or modified; no story file edited.

- **2026-12-23T14:30:00Z**: 006-web-and-e2e stage-complete — adr → implement. No ADR written: no new ADR-worthy decision (every decision traces to ADRs 0008, 0013, 0014, 0016, 0021, 0022, 0023). The design's open note "how the browser learns the caller's role" reconciled by citing bolt 001's design §"API: `POST /auth/login`" — the 200 response body carries `employeeId`, `name`, `role` (no token), an agent design decision reviewed at a checkpoint, not a human ruling. Human checkpoint reached; stopped. No source code read, analysed or modified; no story file edited.

- **2026-12-24T10:16:03+06:00**: 006-web-and-e2e implement stage landed in commit `f0733df` —
  `feat(006): restructure the web app on the live API and drive it with browser specs`. 74 files
  changed, +2425 / −614; 64 under `src/web/` and 10 under `e2e/`, **zero under `memory-bank/`**, so
  no bolt file was updated by the commit that wrote the code. The web app now calls the live API
  through `core/api/api-client.service.ts` with `withCredentials`, and the browser specs are
  `sign-in`, `lead-list`, `lead-editor`, `lead-detail` and `smoke` under `e2e/tests/` with
  `e2e/support/screen.ts` and `e2e/support/sign-in.ts`. The design's `crm.spec.ts`, `hr.spec.ts`,
  `answer.ts`, `bangla.spec.ts`, `roster.spec.ts`, `attendance.spec.ts` and `target.spec.ts` do not
  exist and were not created. **No test was run** for this entry; the suite is written, not proven.
  Recorded here from the commit, not from a run.

## Notes

- **The bolt carries no story ids.** This unit owns no stories of its own; it delivers the six
  surfaces the five units' endpoints serve and the browser tests that prove them. The `stories:`
  list in `bolt.md` is an empty list, not a missing one.
- **The bolt requires all five units and enables none.** It is the last in the dependency order —
  `requires_bolts` is 001 to 005, `enables_bolts` is empty and `blocks` is `false`.
- **The unit does not wait for all five units to start.** The roster view needs only unit 003's
  read endpoints and the target view needs only `GET /targets/me`, so Minhaz starts there — see
  `docs/work-distribution.md` §4.
