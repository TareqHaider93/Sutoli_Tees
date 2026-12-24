# Test report — bolt 006-web-and-e2e

## Status

**Written, never run — no build, no Karma suite, no Playwright run, no lint and no coverage run has
been performed.** The bolt is `in-progress` with `current_stage: test`. The implement stage landed in
commit `f0733df` (2026-12-24T10:16:03+06:00); the test stage is open because nothing here has been
executed.

**This report replaces an earlier one that did not match the tree.** It claimed the bolt was
`planned`, that no stage had started, and that `crm.spec.ts` and `hr.spec.ts` stubbed the API with
`page.route(...)` through `e2e/tests/answer.ts`. Commit `f0733df` deleted all three files. There is
no `page.route` anywhere in `e2e/` or `src/web`, and the specs that exist drive the live endpoints
through the nginx single-origin deployment. Read the earlier claims as superseded, not as history.

**This bolt owns no stories, so it owns no acceptance criteria of its own.** Its table therefore
names the obligations a surface must prove, not `AC`-ids. The 141 checkpoints in
`aidlc-docs/qa-checkpoints.md` — one per acceptance criterion of stories 001 to 024 — belong to the
five bolts behind this one; the UI-type checkpoints among them are what the browser tests here must
ultimately exercise.

## What exists on disk

Read from the tree on 2026-12-24. Nothing below was executed.

| Thing | Count | Where |
|---|---|---|
| Screen routes under `/app` | 7 + the `**` catch-all | `src/web/src/app/app.routes.ts` — `sign-in`, `leads`, `leads/new`, `leads/:id`, `roster`, `attendance`, `target` |
| The six surfaces | 6 of 6 exist as components | `src/web/src/app/features/` — leads (list, detail, editor), roster, attendance, target |
| Playwright spec files | 5 | `e2e/tests/` — `sign-in`, `lead-list`, `lead-editor`, `lead-detail`, `smoke` |
| Playwright tests | 44 | 19 editor, 9 sign-in, 7 list, 6 detail, 3 smoke |
| Playwright support files | 2 | `e2e/support/screen.ts`, `e2e/support/sign-in.ts` |
| Karma spec files | 14 on disk, **13 tracked** | `src/web/src/app/**/*.spec.ts` — `features/target/target.component.spec.ts` is ignored by `.gitignore:48` and is in no commit |
| Karma tests | 65 `it()` blocks, 66 cases — **61 blocks in git** | the roster refusal block is generated over two statuses; the four target-view tests are the untracked ones |
| API stubs in the browser tests | 0 | sign-in is driven through a real `POST /auth/login` |
| Browser specs for roster, attendance, target and Bangla | **0** | the design's `roster.spec.ts`, `attendance.spec.ts`, `target.spec.ts` and `bangla.spec.ts` were never written |

## The numbers

| Measure | Value |
|---|---|
| Surfaces implemented | 6 of 6 — but the target surface is ignored by `.gitignore:48` and is in no commit |
| Surfaces stating all four states | 4 of 6 — see the table below |
| Acceptance criteria met | — not measured |
| Browser tests written | 44, in 5 spec files |
| Browser tests passing | — not run |
| Browser tests failing | — not run |
| Karma tests written | 66 cases in 14 spec files on disk; **61 cases in 13 files in git** |
| Karma tests passing | — not run |
| `chromium` project run | — not run |
| `phone` project run | — not run |
| Web coverage | — no report exists |
| Coverage target | 65% — illustrative, not a gate (GR-076, ADR 0022) |

## The four states, surface by surface

Read from the templates. A surface that does not use the shared state components is recorded as
such; it is an unmet obligation, not a design choice.

| Surface | Empty | Loading | Error | Permission-denied |
|---|---|---|---|---|
| Lead list | `app-state-empty` — "No leads yet" / "No leads match" | `app-state-loading` | `app-load-failure` → `app-state-error` with retry | a 404 becomes `app-state-not-found` |
| Lead detail | `app-state-not-found` — "This lead does not exist" | `app-state-loading` | `app-load-failure` → `app-state-error` with retry | the same not-found state; nothing hints at the record or its owner |
| Roster | `app-state-empty` — "No one is rostered this week" | `app-state-loading` with a placeholder table | `app-load-failure` → `app-state-error` with retry | a 404 becomes `app-state-not-found` |
| Target | `app-state-empty` — "No target set for this month" | `app-state-loading` | `app-load-failure` → `app-state-error` with retry | a 404 becomes `app-state-not-found` |
| Lead editor | the blank form with real labels | **no state component** — `Submission.working()` shows "Saving…" and sets `aria-disabled` | per-field messages from the server's 422, each beside its field with `role="alert"` | **no not-found state** — the surface reads nothing, so the server's 403 is the whole answer |
| Check-in and check-out | `app-state-empty` — "Not checked in" | **no state component** — the pressed button shows "Checking in…" / "Checking out…" | an inline `role="alert"` list from `readApiErrors` | **no not-found state** — the surface reads nothing |

`app-load-failure` is the one place the 404 rule is rendered: it branches on `isNotFound(error)` and
shows `app-state-not-found` for a missing record and for a record outside scope alike
(ADR 0003; ADR 0018 GR-015).

## The criteria, and the test that proves each

The Test column names a test that exists on disk. `—` means no test exists yet. **No test named here
has been run.**

| Criterion | Rule | Test |
|---|---|---|
| Lead list — empty | A real label with the create action; no filler text | Karma `says_when_there_are_no_leads_and_offers_to_create_one`; Playwright `a search that matches nothing states it, with no filler text` |
| Lead list — loading | A visible loading state that keeps the layout stable and stays keyboard-reachable | — |
| Lead list — error | The server's own message, never a stack trace, with retry reachable from the keyboard | — |
| Lead list — permission-denied | Another person's lead is not shown and not revealed | Karma `reads_a_list_outside_scope_the_same_as_one_that_does_not_exist`; Playwright `QA-20 lists only the caller's own leads`, `QA-21 applies the owner's scope when the owner asks for another person's record` |
| Lead list — paging, sorting, filtering | Paged, sortable and filterable — page size default 20, maximum 100, clamped (GR-079); default sort earliest deadline first | Karma `asks_the_server_for_the_page_filter_and_order_the_person_chose`; Playwright `QA-05 pages a list of employees that outgrows one page`, `the stage filter narrows the list through the address and Back returns to it` |
| Lead list — scope | A salesperson sees only their own leads; a manager only their team's (GR-014, ADR 0012) | Playwright `QA-20`, `QA-21`, `a salesperson reads the list but never the report the matrix denies` |
| Lead detail — empty | "This lead does not exist" — the same text for a record the person may not see | Playwright `QA-18 answers an out-of-scope record exactly as it answers a nonexistent one` |
| Lead detail — loading | A loading state for the stage, the owner and the history | — |
| Lead detail — error | The server's clear error, including a 422 naming the bad field | Karma `shows_the_refusal_beside_the_amount_and_keeps_the_stage`, `shows_the_refusal_beside_the_reason_and_keeps_the_stage` |
| Lead detail — permission-denied | 404 for anyone outside scope; the screen must not hint that the lead exists, nor name its owner | Playwright `QA-17 answers 404 when a salesperson asks for a colleague's lead`, `QA-18`, `QA-19 answers 404 when a manager asks for a record outside their team`; Karma `never_shows_another_lead_when_the_server_ignores_the_id` |
| Lead detail — content | Stage, owner and ownership history, plus the reason when the lead is lost | Karma `shows_the_order_as_saved_and_every_owner_in_the_order_they_changed`, `shows_the_reason_with_a_lost_lead`, `says_a_lead_with_no_salesperson_is_waiting`; Playwright `QA-35 returns the reason on a lead in stage lost`, `QA-37`, `QA-38`, `QA-39`, `a lost lead states its reason and a lead with no follow-up says so`, `a lead that waits names no salesperson and no history` |
| Editor — empty | Empty quantity, sizes, colours and deadline fields with real labels (GR-070: one English bootstrap set, ADR 0021) | Karma `sends_the_customer_quantity_sizes_colours_and_deadline` |
| Editor — loading | A disabled save control with a visible working state, focus preserved | — |
| Editor — error | Field-level errors from the server's 422, each beside its field, readable by a screen reader | Karma `shows_each_refused_field_beside_that_field_and_keeps_what_was_typed`; Playwright `QA-24 refuses a lead with no quantity and names the quantity field`, `QA-25 refuses a lead with no deadline and names the deadline field`, `QA-30`, `QA-34 refuses a move to lost with no reason and names the reason field` |
| Editor — permission-denied | An operator is refused by the server, not by a disabled form | Playwright `an operator may not create a lead`, `a direct URL to a surface the role may not open is refused by the server` |
| Roster — empty | "No one is rostered this week" with the week selector still usable | Karma `says_no_one_is_rostered_and_keeps_the_week_selector_usable` |
| Roster — loading | A loading state per day and shift cell | — |
| Roster — error | Both refusals are errors, not warnings — 422 for approved leave and for a second entry the same day (GR-045, GR-044, ADR 0018 and ADR 0017) | Karma `shows_a_422_refusal_as_an_error_and_leaves_the_roster_unchanged`, `shows_a_409_refusal_as_an_error_and_leaves_the_roster_unchanged` |
| Roster — permission-denied | A roster outside scope reads the same as one that does not exist | Karma `reads_a_roster_outside_scope_the_same_as_one_that_does_not_exist` |
| Check-in — empty | Before any check-in today: "Not checked in" with the check-in action | — |
| Check-in — loading | A working state on the button; focus stays on it | Karma `sends_one_check_in_when_the_button_is_pressed_twice` |
| Check-in — error | A clear message, including the 409 when already checked in (GR-052, ADR 0018) — never a crash | Karma `shows_the_refusal_when_already_checked_in` |
| Check-in — permission-denied | A person can only check themselves in and out | — |
| Target — empty | "No target set for this month" — never a misleading zero | Karma `states_that_no_target_is_set_rather_than_showing_a_misleading_zero` |
| Target — loading | A loading state for the target and the won revenue | — |
| Target — error | A clear message; money is never a float and always carries its sign (GR-057, GR-058, ADR 0019) | Karma `shows_own_won_revenue_against_own_target_in_taka_with_its_sign`, `never_says_the_target_is_reached_before_it_is`, `renders_an_amount_in_taka_with_its_sign`, `groups_digits_by_lakh_and_keeps_the_decimals_as_text` |
| Target — permission-denied | `GET /targets/me` reads only the caller's own target; a colleague's is 404 | Karma `reads_a_colleagues_target_the_same_as_one_that_does_not_exist` |
| Routing | No screen route collides with an API root path; every screen lives under `/app` | Playwright `an unknown screen route reads the same as an unknown record`, `the front end is served on the same origin as the API` |
| Sign-in | The cookie is set by the server and no JavaScript holds a token (ADR 0023 GR-090; ADR 0026) | Playwright `QA-07`, `QA-09`, `QA-10`, `QA-11`, `QA-12`, `a signed-in caller stays signed in on a reload, and the shell says who they are`, `signing out clears the cookie and the next call answers 401`; Karma `signs_in_through_post_auth_login_with_the_cookie_flag_and_no_authorization_header` |
| Bangla | A name written in Bangla saves, searches and prints unchanged (GR-068, GR-069, ADR 0021) | Karma `searches_for_a_bangla_name_and_starts_again_from_the_first_page` — **no browser spec; the print check is manual and unrecorded** |
| Phone | Every surface is readable on a phone, in the `phone` (Pixel 7) project | — the project is configured and has never run |
| Keyboard | Every surface is usable by keyboard alone | Karma `offers a keyboard route past the shell` — one row of it |
| No token in JavaScript | The front end handles no token — ADR 0023 GR-090 | Karma `signs_in_through_post_auth_login_with_the_cookie_flag_and_no_authorization_header`; Playwright `the API answers through nginx with no token` |

## What the coverage will not cover

- **Every business rule.** Eligibility, the seniority gate, the ranking, the roster refusals, the
  working-day count, the 2-hour clock and the report arithmetic are the five bolts' rules and are
  proved there, away from the browser. A screen test that re-derives one is testing the wrong thing.
- **The assignment lock.** `SERIALIZABLE` is bolt 004's and its tests must run against real SQL
  Server through `SqlServerApiFactory`, which is skipped unless `ConnectionStrings__Sutoli` is set.
  A browser test cannot prove a lock.
- **The notice surface.** GR-053 rules one `notifications` row per recipient, pulled on load
  (ADR 0020), but GR-066 closes the route list at the brief's ten endpoints plus `/health`, so no
  endpoint reads the table and no screen shows a notice. QA-91 and QA-98 have nothing to drive.
- **Anything a blocked obligation leaves undecided.** A blocked row is a real obligation with an
  unwritten body — not one that may be skipped, and not one an agent resolves. The `Blocked:`
  markers in the story files stay until a human lifts one.
- **The lead editor's edit path.** The brief names no endpoint that changes an existing lead's
  quantity, sizes, colours or deadline (GR-066), so the editor creates only and no test may assert
  an edit.

## Notes

- **The browser tests start the app they test** — §Test item 4. `e2e/playwright.config.ts` runs
  `docker compose up -d --wait` from the repository root, so the tests exercise the nginx
  single-origin deployment that ships, and the per-minute worker is already up inside the api
  service. `E2E_SKIP_WEBSERVER=1` is the escape when the stack is already running. `E2E_DEMO=1`
  records a walkthrough with one worker and the `chromium` project only; the assertions are
  unchanged.
- **Two projects, not one.** `chromium` is primary; `phone` (Pixel 7) exists so a layout change that
  breaks a phone is caught by a test rather than by a customer. `testIdAttribute: 'data-testid'`.
  Retries are zero locally and one on CI — a flaky UI test must not be retried into green.
- **Sign-in is connected, so 401 and 403 are in scope.** ADR 0014 ended ADR 0011's deferral; ADR
  0026 added `POST /auth/logout` and `GET /auth/me`, and the shell reads `/auth/me` after a reload.
  The earlier report's claim that no browser test could prove an authenticated surface no longer
  holds.
- **A test that would still pass with the business rule deleted is a test to delete.** `AGENTS.md`:
  "Write the fewest tests that prove the business rules." Nothing is written to raise a number, and
  no test may assert behaviour that is not a business rule.
- **The permission-denied rows are the ones worth the most.** A screen that renders a 404 as
  "you may not see this" has leaked the record, and a test that only checks the status code would
  still pass with that message on screen.
- **The target surface and its spec are not in git.** `.gitignore:48` ignores any directory named
  `target/` — a build-output rule that also matches `src/web/src/app/features/target/`. All five files
  in it are ignored: `target.component.ts`, `.html`, `.css`, `.spec.ts` and `target-contracts.ts`.
  `src/web/src/app/app.routes.ts:80` lazy-loads `./features/target/target.component`, so a clean
  checkout cannot build the front end, and the four target-view Karma tests named in the table above
  are in no commit. Correcting it is a `.gitignore` change, which is a human call.
- **Some source comments still call answered rows open.** `shared/submission.ts` says "GR-052 leaves
  duplicates undecided", `shared/pipes/taka.pipe.ts` says "GR-058 leaves the sign form open", and
  `shared/state/state-error.component.ts`, `state-not-found.component.ts` and `shared/labels.ts`
  say the wording is PENDING on GR-070. All three rows are answered. The comments are stale prose,
  not live blockers; whether to reword them is a code change, not a bookkeeping one.
