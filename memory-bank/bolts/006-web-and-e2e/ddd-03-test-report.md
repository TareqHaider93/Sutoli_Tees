# Test report — bolt 006-web-and-e2e

## Status

**Not run — no build, test suite, lint or coverage run has been performed.** This bolt is `planned`
and no stage has started. The six surfaces and the browser specs are committed, but `crm.spec.ts`
and `hr.spec.ts` stub the API with `page.route(...)` through `e2e/tests/answer.ts`, so they do not
exercise a live back end; `smoke.spec.ts` reaches only the served front end and `GET /health`.
Every number below is a placeholder, and every test name is absent on purpose: a test name is
written when the test exists, not before.

**This bolt owns no stories, so it owns no acceptance criteria of its own.** Its table therefore
names the obligations a surface must prove, not `AC`-ids. The 141 checkpoints in
`aidlc-docs/qa-checkpoints.md` — one per acceptance criterion of stories 001 to 024 — belong to the
five bolts behind this one; the UI-type checkpoints among them are what the browser tests here must
ultimately exercise.

## The numbers

| Measure | Value |
|---|---|
| Surfaces implemented | — |
| Surfaces stating all four states | — |
| Acceptance criteria met | — |
| Browser tests written | — |
| Browser tests passing | — |
| Browser tests failing | — |
| `chromium` project run | — |
| `phone` project run | — |
| Web coverage | — |
| Coverage target | 65% — a target, not a measurement |

The coverage target is the module's own number from `aidlc-docs/qa-checkpoints.md` §6. **No coverage
report has been produced, because no build, test suite, lint or coverage run has been performed.**
Whether the targets are binding is GR-076.

## The criteria, and the test that proves each

Every obligation the six surfaces carry. The Test column stays `—` until the test exists and is
named after the obligation it proves.

| Criterion | Rule | Test |
|---|---|---|
| Lead list — empty | A real label such as "No leads yet" with the create action; no filler text | — |
| Lead list — loading | A visible loading state that keeps the layout stable and stays keyboard-reachable | — |
| Lead list — error | The server's own clear message, never a stack trace, with retry reachable from the keyboard | — |
| Lead list — permission-denied | Another person's lead is not shown and not revealed; the screen shows the same not-found state as a record that does not exist | — |
| Lead list — paging | The list is paged, sortable and filterable — `Blocked: GR-079` | — |
| Lead list — scope | A salesperson sees only their own leads; a manager only their team's — `Blocked: GR-014` | — |
| Lead detail — empty | "This lead does not exist" — the same text used for a record the person may not see | — |
| Lead detail — loading | A loading state for the stage, the owner and the history | — |
| Lead detail — error | The server's clear error, including a 422 naming the bad field | — |
| Lead detail — permission-denied | 404 for anyone outside the record's scope; the screen must not hint that the lead exists, nor name its owner | — |
| Lead detail — content | The stage, the owner and the ownership history are shown, plus the reason when the lead is lost | — |
| Editor — empty | Empty quantity, sizes, colours and deadline fields with real labels — `Blocked: GR-070` | — |
| Editor — loading | A disabled save control with a visible working state, focus preserved | — |
| Editor — error | Field-level errors from the server's 422, each naming the bad field, next to that field and readable by a screen reader | — |
| Editor — permission-denied | An operator, or a salesperson who does not own the lead, gets 404 — not a disabled form. The server checks the route, not only the UI | — |
| Roster — empty | "No one is rostered this week" with the week selector still usable | — |
| Roster — loading | A loading state per day and shift cell | — |
| Roster — error | A clear message; both refusals are errors, not warnings — a person on approved leave, and a person in two shifts at the same time — `Blocked: GR-045` | — |
| Roster — permission-denied | A person outside the allowed scope gets 404. Whether a salesperson or an operator may read the whole roster is PENDING; until it is decided, the server enforces the narrower reading — `Blocked: GR-012` | — |
| Check-in — empty | Before any check-in today: "Not checked in" with the check-in action | — |
| Check-in — loading | A working state on the button; focus stays on it | — |
| Check-in — error | A clear message, including the 409 case if the person is already checked in — never a crash — `Blocked: GR-052` | — |
| Check-in — permission-denied | A person can only check themselves in and out; another person's attendance record is 404 | — |
| Target — empty | "No target set for this month" — the target lives on the employee record, so it may be unset, and it must not show a misleading zero | — |
| Target — loading | A loading state for the target and for the won revenue | — |
| Target — error | A clear message; money is never rendered as a float, always in taka with its sign — `Blocked: GR-057`, `Blocked: GR-058` | — |
| Target — permission-denied | `GET /targets/me` reads only the caller's own target; another person's target is 404, and a salesperson never sees a colleague's revenue | — |
| Routing | No screen route collides with an API root path; every screen lives under `/app` | — |
| Bangla | A name written in Bangla saves, searches and prints unchanged — `Blocked: GR-069` | — |
| Phone | Every surface is readable on a phone, in the `phone` (Pixel 7) project | — |
| Keyboard | Every surface is usable by keyboard alone | — |
| No token in JavaScript | The front end handles no token — ADR 0011 | — |

## What the coverage will not cover

- **Every business rule.** Eligibility, the seniority gate, the ranking, the roster refusals, the
  working-day count, the 2-hour clock and the report arithmetic are the five bolts' rules and are
  proved there, away from the browser. A screen test that re-derives one is testing the wrong thing.
- **The assignment lock.** `SERIALIZABLE` is bolt 004's and its tests must run against real SQL
  Server through `SqlServerApiFactory`, which is skipped unless `ConnectionStrings__Sutoli` is set.
  A browser test cannot prove a lock.
- **Sign-in.** ADR 0011 keeps every route open, so no browser test can prove an authenticated
  surface. The 401 path is added back in the commit that connects auth.
- **The notice surface.** How an in-app notice is surfaced — badge, panel, toast — and whether it is
  pulled, polled or pushed is GR-053, so no surface exists to test.
- **Anything a blocked obligation leaves undecided.** A blocked row is a real obligation with an
  unwritten body — not one that may be skipped, and not one an agent resolves. The label wording in
  both languages (GR-070) is the largest of these: a test asserting a label asserts wording nobody
  has ruled.

## Notes

- **The browser tests start the app they test** — §Test item 4. `e2e/playwright.config.ts` runs
  `docker compose up -d --wait` from the repository root, so the tests exercise the nginx
  single-origin deployment that ships, and the per-minute worker is already up inside the api
  service. `E2E_SKIP_WEBSERVER=1` is the escape when the stack is already running.
- **Two projects, not one.** `chromium` is primary; `phone` (Pixel 7) exists so a layout change that
  breaks a phone is caught by a test rather than by a customer. `testIdAttribute: 'data-testid'`.
  Retries are zero locally and one on CI — a flaky UI test must not be retried into green.
- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number, and
  no test may assert behaviour that is not a business rule.
- **The permission-denied rows are the ones worth the most.** A screen that renders a 404 as
  "you may not see this" has leaked the record, and a test that only checks the status code would
  still pass with that message on screen.
