# Test cases — Sutoli Tees

**Project:** project-2, Sutoli Tees (HR and CRM module)
**Written:** 2026-12-24
**Written from:** `aidlc-docs/qa-checkpoints.md` §2 and §4, `aidlc-docs/stories/001…024`, `docs/adr/0001…0025`, the
endpoints and domain code under `src/api/SutoliTees`, the committed tests under `src/tests`, `src/web/src` and `e2e`.
**Document status:** written before any execution. Every result field reads "Not run".

---

## 0. How to read a case

Each case carries six fields:

| Field | Meaning |
|---|---|
| **Case** | The case id, `TC-nnn` for one per acceptance criterion and `EC-nn` for an edge case |
| **Proves** | The QA checkpoint and the acceptance criterion it proves, from `aidlc-docs/qa-checkpoints.md` §4 |
| **Preconditions** | What must be true before the steps run. "Shared" means the story's shared preconditions, stated once under the story heading |
| **Steps** | What the tester does |
| **Expected result** | The answer the server or the code must give, quoted from the ruling that states it |
| **Result** | What happened. Every row today reads the same sentence |

**The result sentence.** Every Result cell reads:

> Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested.

That is the whole truth: `docs/getting-started.md` §0 and §11, `docs/run-full-flow.md` §10,
`aidlc-docs/qa-checkpoints.md` §6 and `memory-bank/bolts/006-web-and-e2e/ddd-03-test-report.md` all record that no
build, test suite, lint, install, browser run, seed, migration or coverage run has been performed. No pass, no fail,
no percentage and no defect count is written anywhere in this file.

**A case whose expected answer is not ruled** cannot be recorded as a pass or a fail. It is recorded as blocked and
raised through `aidlc-docs/aidlc-state.md`. No case in this file invents a threshold, a status code, a role, an enum,
a time value or a route.

**Where the ADR and a story disagree**, the ADR is the authority and the disagreement is stated in the row and logged
in `bugs.md`.

**Seeded accounts** are in `docs/run-full-flow.md` §3; one password is shared by all of them
(`src/api/SutoliTees/Data/Seed/Seeder.cs`). Sign-in is `POST /auth/login` with `{email, password}`, and the credential
is an HttpOnly, SameSite=Strict cookie (ADR 0023 GR-089, GR-090).

**Error shape.** Every error body is `{"errors":[{"field","code","message"}]}`
(`src/api/SutoliTees/Common/ApiError.cs`).

---

## 1. Cases — one per acceptance criterion

### Story 001 — An owner keeps employee records with role, seniority and login

Shared preconditions: the stack is up, migrations are applied, the seed has landed, and the tester can reach the
database. **No employee endpoint exists** (ADR 0021 GR-066 closes the route list to the ten endpoints plus
`GET /health`), so these cases run against `Employee.Create` and `EmployeeRepository` through the real SQL Server
migration, which is what the committed tests do.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-001 | QA-01 / AC1.1 | Shared; `ConnectionStrings__Sutoli` set | Create an employee with a role, a seniority flag and a login, store it, read it back | The record is stored and carries all three values (ADR 0015: seniority is a boolean on `employees`) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-002 | QA-02 / AC1.2 | TC-001 stored | Read the employee back | Role, `isSenior` and login are returned exactly as stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-003 | QA-03 / AC1.3 | Shared | Create an employee with no role | 422 naming `role`, code `required`, message "A role is required."; nothing stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-004 | QA-04 / AC1.4 | Shared | Create an employee with a role outside owner, sales manager, salesperson and operator | 422 naming `role`, code `out_of_range`, message "The role must be owner, sales manager, salesperson or operator."; nothing stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-005 | QA-05 / AC1.5 | Shared; signed in as owner; more leads exist than one page holds | Call `GET /leads?page=1&size=2`, then `page=2&size=2` | Each page answers `{items, page, size, total, totalPages}`; the two pages never repeat an id; `total` is equal on both and `totalPages` is `ceil(total/size)`. **Path note:** the paged list is `GET /leads`, not employees; no employee list route exists | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-006 | QA-06 / AC1.6 | Shared | Store an employee whose name is written in Bangla and read it back | Every character is returned unchanged (ADR 0021 GR-068: every free-text field accepts Bangla) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 002 — Every role signs in and every route is checked on the server

Shared preconditions: the stack is up, the seed has landed, the tester holds a browser and a plain HTTP client.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-007 | QA-07 / AC2.1 | Shared | `POST /auth/login` with a seeded email and password, once per role | 200 with `{employeeId, name, role}`; the JWT is set in an HttpOnly, SameSite=Strict cookie and is **not** in the body (ADR 0023 GR-089, GR-090) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-008 | QA-08 / AC2.2 | Shared; the tester's own account | **Manual.** Read the stored login from the store and compare it with the password typed at sign-in | The password is not held in plain text. **Open:** the hashing algorithm's name is not ruled — GR-010 is partially answered (ADR 0014, ADR 0025) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-009 | QA-09 / AC2.3 | Shared | Call each of the eleven business routes with no cookie | 401 with `authorization` / `unauthenticated` / "Sign in to continue." and no data; `GET /health` stays open (ADR 0018, ADR 0021 GR-066) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-010 | QA-10 / AC2.4 | Shared; signed in as an operator | Call `POST /leads`, `GET /leads`, `PATCH /leads/{id}/stage`, `POST /roster-entries`, `GET /reports/leads`, `GET /targets/me` | 403 with `authorization` / `forbidden` / "This action is not allowed for your role.", refused before any data is read (ADR 0013, ADR 0018) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-011 | QA-11 / AC2.5 | Shared | Sign in with a wrong password, then with an email that does not exist | The same 401 body for both, so the answer does not reveal whether the email exists (ADR 0023, AC2.5) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-012 | QA-12 / AC2.6 | Shared; signed in as a salesperson in the browser | Repeat the same forbidden call from a plain HTTP client carrying only the cookie | The same refusal as in the browser: the check runs on the server, not only in the browser | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 003 — A salesperson reads a customer's history before calling

Shared preconditions: the stack is up, the seed has landed. **No customer endpoint and no customer screen exist**
(ADR 0021 GR-065, GR-066), so the storage cases run against `Customer.Create` and `CustomerRepository`.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-013 | QA-13 / AC3.1 | Shared; `ConnectionStrings__Sutoli` set | Store a customer and read it back | The record is stored and reads back with the same id | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-014 | QA-14 / AC3.2 | Shared; signed in as owner; a lead exists for the customer | Open `/app/leads/{id}` for that lead | The customer's name heads the screen and the lead's ownership history sits beside it under "Who has had this lead". **Path note:** ADR 0015 rules a contact log in `customer_notes`; the tree has no `customer_notes` table, so the history shown is leads only | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-015 | QA-15 / AC3.3 | Shared; a customer with more than one lead | Read every lead naming that customer | Every lead of the customer appears, not only the most recent one. **Path note:** no customer read route exists; the committed proof reads through the repository, and `GET /leads?search=` is the only customer-name read the API serves | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-016 | QA-16 / AC3.4 | Shared | Store a customer name in Bangla and one in English, read both back | Each name is returned exactly as saved | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 004 — A record that is not yours answers the same as one that does not exist

Shared preconditions: the stack is up, the seed has landed, the tester holds two salesperson sessions and one manager
session.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-017 | QA-17 / AC4.1 | Shared; a lead owned by salesperson A | As salesperson B, open `/app/leads/{id}` and call `PATCH /leads/{id}/stage` | 404 with `id` / `not_found` / "No such lead."; the screen shows "This lead does not exist" and names neither the customer nor the owner (ADR 0003, ADR 0018 GR-015) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-018 | QA-18 / AC4.2 | Shared; a random GUID | As salesperson B, ask for the random id the same way | 404 with a body byte-identical to TC-017's, so the answer does not reveal that a record exists | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-019 | QA-19 / AC4.3 | Shared; a lead owned by someone outside the manager's team | As the sales manager, ask for that lead | 404. The team is the `manager` column on `employees` (ADR 0012) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-020 | QA-20 / AC4.4 | Shared | As a salesperson, call `GET /leads` | The list holds only that salesperson's own leads and no colleague's | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-021 | QA-21 / AC4.5 | Shared; a lead owned by another person | As the owner, ask for that lead | The owner sees every record and receives it (ADR 0012) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 005 — A lead records the quantity, sizes, colours and deadline the client asked for

Shared preconditions: the stack is up, the seed has landed, at least one eligible salesperson is checked in (a stack
seeded outside a running shift has nobody eligible — `docs/run-full-flow.md` §7).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-022 | QA-22 / AC5.1 | Shared; signed in as owner, sales manager or salesperson | `POST /leads` with `{customerName, quantity, sizes, colours, deadline}` | 201 with the lead stored carrying all four values; the lead is assigned or waits (ADR 0025, ADR 0017 GR-049). An operator calling the same route gets 403 (ADR 0013) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-023 | QA-23 / AC5.2 | TC-022 created | Read the lead back | `quantity`, `sizes`, `colours` and `deadline` are returned exactly as saved | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-024 | QA-24 / AC5.3 | Shared | `POST /leads` with no `quantity` | 422 naming `quantity`, code `required`, message "A quantity is required."; no lead is stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-025 | QA-25 / AC5.4 | Shared | `POST /leads` with no `deadline` | 422 naming `deadline`, code `required`, message "A deadline is required."; no lead is stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-026 | QA-26 / AC5.5 | Shared | Create a lead and read its `nextFollowUp` | **The criterion and the ruling disagree.** AC5.5 says an open lead carries a next follow-up date; ADR 0020 GR-067 rules `next_follow_up_date` optional with no default, and no route writes it. Per the ADR: `nextFollowUp` is `null` on a new lead, and a manager notice is written when a past date passes with the lead still open. Logged in `bugs.md` as BUG-010 | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 006 — A lead moves through new, contacted, quotation, won and lost

Shared preconditions: the stack is up, a lead exists in the stage each case needs, and the caller may move it (owner,
the owning salesperson, or the manager of the owner's team — ADR 0013).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-027 | QA-27 / AC6.1 | A lead in `new` | `PATCH /leads/{id}/stage` with `{stage:"contacted"}` | 200 and the lead's stage is `contacted` (ADR 0021 GR-087) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-028 | QA-28 / AC6.2 | A lead in `contacted` | Move it to `quotation` | 200 and the stage is `quotation` | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-029 | QA-29 / AC6.3 | A lead in `quotation` | Move it to `won` with an amount | 200 and the stage is `won`; the amount is stored (ADR 0019 GR-056) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-030 | QA-30 / AC6.4 | A lead in any stage | Move it to a stage outside the five | 422 naming `stage`, code `out_of_range`, message "The stage must be new, contacted, quotation, won or lost."; the stage is unchanged | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-031 | QA-31 / AC6.5 | A lead in `new` | Move it to `contacted`, then read `firstContactedAt`; move it on to `quotation` and read it again | The moment is recorded on the first move to `contacted` and is never moved by a later one | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-032 | QA-32 / AC6.6 | A lead in any stage | Read it | It holds exactly one stage and never two | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 007 — A lead cannot be lost without a reason

Shared preconditions: the stack is up and a lead exists in an open stage.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-033 | QA-33 / AC7.1 | An open lead | Move it to `lost` with a reason | 200, the stage is `lost` and the reason is stored with it | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-034 | QA-34 / AC7.2 | An open lead | Move it to `lost` with no reason | 422 naming `reason`, code `required`, message "A lost lead needs a reason."; the stage is unchanged | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-035 | QA-35 / AC7.3 | A lead in `lost` | Read it | `lostReason` is returned with it | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-036 | QA-36 / AC7.4 | A lead in `new` | Move it to `contacted` with no reason | 200; a reason is required only for `lost` | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 008 — Every ownership change is kept in the lead's history

Shared preconditions: the stack is up, the seed has landed, and at least one lead has been assigned.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-037 | QA-37 / AC8.1 | A lead that was just assigned | Read `owners` on the lead | One `lead_owner_history` row naming the lead, the new owner and the moment of the change (ADR 0020 GR-061) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-038 | QA-38 / AC8.2 | A lead moved from one salesperson to another | Read `owners` | A further row is written; the lead keeps every owner it has had (ADR 0020 GR-062: no row is ever deleted or trimmed) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-039 | QA-39 / AC8.3 | A lead that has changed owner more than once | Read `owners` | The rows come back in the order the changes happened, oldest first (ADR 0015: the `int` sequence is the order) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-040 | QA-40 / AC8.4 | An ownership change written with a non-UTC offset | Read the stored moment | It is stored in UTC whatever offset it arrived in (ADR 0002, AC8.4) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-041 | QA-41 / AC8.5 | A lead with an ownership change | Read the history row | **The criterion and the ruling disagree.** AC8.5 says the reason for the change is present; ADR 0020 GR-061 rules `lead_owner_history` stores the new owner and the moment **and nothing else** — no reason column exists. Per the ADR the row carries no reason. Logged in `bugs.md` as BUG-011 | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 009 — A name written in Bangla saves, searches and prints unchanged

Shared preconditions: the stack is up, the seed has landed. **No customer search endpoint exists** (ADR 0021 GR-066);
the search cases run against `CustomerRepository.SearchAsync`, and `GET /leads?search=` is the only name search the
API serves.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-042 | QA-42 / AC9.1 | Shared; `ConnectionStrings__Sutoli` set | Store a customer name written in Bangla and read it back | Every character is returned unchanged | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-043 | QA-43 / AC9.2 | Shared | Move a lead to `lost` with a reason written in Bangla, then read it back | The reason is returned unchanged | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-044 | QA-44 / AC9.3 | Shared; a customer with a Bangla name and a lead | Search for a part of that name | The customer is found and no other (ADR 0021 GR-068: search matches case-insensitively with the database collation) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-045 | QA-45 / AC9.4 | Shared; a customer with an English name and a lead | Search for a part of that name in a different case | The customer is found; search is not Bangla-only | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-046 | QA-46 / AC9.5 | Shared; a record whose name is written in Bangla | **Manual.** Open the screen, print the page from the browser and read the printed output | The printed name is unchanged. ADR 0021 GR-068: printing is the browser's print of a page; no server-side document is generated | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 010 — An employee requests leave and an approver approves it

Shared preconditions: the stack is up, the seed has landed, and the tester holds an employee session and an approver
session.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-047 | QA-47 / AC10.1 | Signed in as any role | `POST /leave-requests` with `{start, end}` | 201 and the request is stored in the `pending` state (ADR 0018 GR-018) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-048 | QA-48 / AC10.2 | A pending request | As owner, `POST /leave-requests/{id}/approve`; repeat as the manager of the requester; repeat as a salesperson and as an operator | 200 and `approved` for owner and for the requester's manager; 403 for salesperson and operator (ADR 0013). A manager may not approve their own leave | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-049 | QA-49 / AC10.3 | A pending request | Check the person for absence on a day the request covers | The person is **not** absent; only approved leave makes a person absent | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-050 | QA-50 / AC10.4 | Shared | `POST /leave-requests` with an `end` earlier than its `start` | 422 naming `end`, code `out_of_range`, message "The end date cannot be earlier than the start date."; nothing stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-051 | QA-51 / AC10.5 | An approved request | Check the person for absence on the working days it covers | The person counts as absent on those working days | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-052 | QA-52 / AC10.6 | A request belonging to someone outside the caller's scope | Ask for it as a person outside that scope | 404, identical to the answer for a request that does not exist (ADR 0003, ADR 0018 GR-015). **Path note:** `GET /leave-requests` is named by guard rule 2's `ALLOWED_ROUTES` but no route is mapped, so the only path that can answer this is the approve route | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 011 — Leave is counted in working days, and only approved leave makes a person absent

Shared preconditions: the stack is up. The `refused` and `cancelled` states are stored but no endpoint sets them
(ADR 0018 GR-018), so those two cases need a test fixture or a hand-written insert.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-053 | QA-53 / AC11.1 | A request covering a Friday and a Saturday | Count its working days | Neither day is counted (ADR 0001) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-054 | QA-54 / AC11.2 | A request covering only working days | Count its working days | Each working day it covers is counted once | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-055 | QA-55 / AC11.3 | A `pending` request | Check the person for absence | The person counts as present | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-056 | QA-56 / AC11.4 | A `refused` request, set by a fixture or an insert | Check the person for absence | The person counts as present | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-057 | QA-57 / AC11.5 | A `cancelled` request, set by a fixture or an insert | Check the person for absence | The person counts as present | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-058 | QA-58 / AC11.6 | An `approved` request | Check the person for absence on a working day it covers | The person counts as absent | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-059 | QA-59 / AC11.7 | A person holding open leads and a pending request | Approve the request, then read the person's open leads | No lead is moved by the approval itself (ADR 0017 GR-040) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 012 — An employee checks in and checks out, and a checked-out person is away

Shared preconditions: the stack is up, the seed has landed, and the caller holds a roster entry for a shift that is
running now.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-060 | QA-60 / AC12.1 | A caller not checked in, rostered for the running shift | `POST /attendance/check-in` | 201 and an attendance record is stored with the moment of check-in | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-061 | QA-61 / AC12.2 | A caller checked in | `POST /attendance/check-out` | 200 and the check-out moment is stored on the **same** record | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-062 | QA-62 / AC12.3 | A caller who checked out while the shift is still running | Check that person for being at work | They count as away, because a checked-out salesperson is away even mid-shift | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-063 | QA-63 / AC12.4 | A caller who has not checked in | Check that person for being at work | They count as away | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-064 | QA-64 / AC12.5 | A caller already checked in | `POST /attendance/check-in` again | 409 naming `employeeId`, code `conflict`, message "You are already checked in."; no second record is stored (ADR 0018 GR-052) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-065 | QA-65 / AC12.6 | Signed in as one employee | Ask for another person's attendance record | 404. **Path note:** no attendance read route exists, so there is no path to ask; the only 404 this area answers is check-out with no open record, `attendance` / `not_found` / "No open attendance record.", and that answer is marked PENDING in the code. Recorded as a path gap, not as a pass | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-066 | QA-66 / AC12.7 | A caller with no roster entry for a shift running now | `POST /attendance/check-in` | 422 naming `employeeId`, code `not_rostered_now`, message "You are not rostered for a shift that is running now." (ADR 0018 GR-034). **Open:** the 16:00 Dhaka boundary instant is not ruled; the half-open interval is the implementation's proposal (ADR 0025, ADR 0017) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 013 — The roster refuses a person on approved leave

Shared preconditions: the stack is up, the seed has landed, and the two shifts exist.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-067 | QA-67 / AC13.1 | Shared | Read the shifts | Exactly the two shifts exist: 10:00–16:00 and 16:00–22:00 Dhaka, stored as 04:00–10:00 and 10:00–16:00 UTC (ADR 0016 GR-027) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-068 | QA-68 / AC13.2 | Shared; a roster entry exists | `GET /roster?week=` naming a Monday, and again with no `week` | `{shifts:[{id,startsAt,endsAt}], days:[{date,entries:[{employeeId,employeeName,shiftId}]}]}`; every day Monday to Sunday present in order with empty `entries` kept; `startsAt`/`endsAt` rendered in Dhaka as `HH:mm`; the week is not paged; a missing `week` means the current week in Dhaka (ADR 0016 GR-028, GR-030; ADR 0025) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-069 | QA-69 / AC13.3 | A person with approved leave covering a day | `POST /roster-entries` for that person on that day | 422 naming `employeeId`, code `on_approved_leave`, message "This person is on approved leave that day."; no entry is stored (ADR 0018 GR-045) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-070 | QA-70 / AC13.4 | A person with a **pending** leave request covering a day | `POST /roster-entries` for that person on that day | 201; pending leave never makes a person absent, so it never refuses an entry | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-071 | QA-71 / AC13.5 | A refused entry from TC-069 | Read the roster for that week | No partial entry is left behind and the roster is unchanged; a refusal is a rejection, not a warning | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-072 | QA-72 / AC13.6 | Shared | Read the roster as owner, as a sales manager, as a salesperson and as an operator | The owner sees every entry; a manager sees their team's; a salesperson and an operator see only their own (ADR 0012, ADR 0013 GR-020). **Path note:** ADR 0013 says another person's entry answers 404, but no per-entry read route exists, so the narrowed week list is the whole answer | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 014 — The roster refuses a person placed in two shifts at the same time

Shared preconditions: the stack is up, and a person already has a roster entry for a day.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-073 | QA-73 / AC14.1 | A person rostered on a day for one shift | `POST /roster-entries` for the same person, same day, the other shift | 422 naming `employeeId`, code `already_rostered_that_day`, message "This person is already rostered that day."; no second entry is stored. One shift per person per day, whatever the shift (ADR 0017 GR-044) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-074 | QA-74 / AC14.2 | The refusal of TC-073 | Read the roster for that week | The existing entry is unchanged | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-075 | QA-75 / AC14.3 | A person rostered on one day | `POST /roster-entries` for the same person on a different day | 201; the refusal applies only to the conflict and does not block the rest of the week | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-076 | QA-76 / AC14.4 | Shared | Compare the two refusals and the duplicate | A rule violation is 422 naming the field and the code; a byte-identical resubmission of a stored entry is 409 (ADR 0018 GR-045, GR-052) — both are statuses the module rules permit | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 015 — A new lead goes only to a salesperson rostered for the current shift, checked in and not on approved leave

Shared preconditions: the stack is up, the seed has landed, and a shift is running. Eligibility is rostered for the
running shift **and** checked in **and** not on approved leave (ADR 0005, ADR 0017).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-077 | QA-77 / AC15.1 | At least one eligible salesperson | `POST /leads` | 201 and `ownerName` names one of the eligible salespeople | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-078 | QA-78 / AC15.2 | A salesperson not rostered for the running shift, everyone else ineligible | `POST /leads` | That salesperson does not receive it; the lead waits with `ownerName` null | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-079 | QA-79 / AC15.3 | A salesperson rostered for the running shift who has not checked in | `POST /leads` | That salesperson does not receive it | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-080 | QA-80 / AC15.4 | A salesperson rostered and checked in with approved leave covering today | `POST /leads` | That salesperson does not receive it | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-081 | QA-81 / AC15.5 | A salesperson rostered who checked out while the shift is still running | `POST /leads` | That salesperson does not receive it; a checked-out salesperson counts as away even mid-shift | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-082 | QA-82 / AC15.6 | A salesperson with pending, refused or cancelled leave who is otherwise eligible | `POST /leads` | They remain eligible; only approved leave disqualifies | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-083 | QA-83 / AC15.7 | One eligible salesperson | `POST /leads` | The lead has exactly one owner and never two | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 016 — A lead of 100 pieces or more goes only to a senior salesperson

Shared preconditions: the stack is up, a shift is running, and the seniority gate reads `role = salesperson AND
isSenior` on the employee record (ADR 0015).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-084 | QA-84 / AC16.1 | An eligible senior salesperson | `POST /leads` with `quantity: 100` | The owner is a senior salesperson (ADR 0017 GR-047: the gate reads `leads.quantity` as a whole) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-085 | QA-85 / AC16.2 | Only a junior salesperson eligible | `POST /leads` with `quantity: 100` | The lead is not given to the junior salesperson | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-086 | QA-86 / AC16.3 | An eligible junior salesperson | `POST /leads` with `quantity: 99` | The junior salesperson may receive it; the gate applies from 100 pieces | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-087 | QA-87 / AC16.4 | Only a junior salesperson eligible | `POST /leads` with `quantity: 300` | 201 with `ownerName` null: the lead waits rather than going to an ineligible person (ADR 0017 GR-049) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-088 | QA-88 / AC16.5 | Two salespeople, one with `isSenior` true | `POST /leads` with `quantity: 100` | The seniority value used is the one held on the employee record; an operator carries `false` and is never a candidate | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 017 — The fewest open leads wins, and on a tie the longest wait since the last lead

Shared preconditions: the stack is up, a shift is running, and the eligible salespeople hold known open-lead counts.
Open means `new`, `contacted` or `quotation`, counted over all time with no date limit (ADR 0017 GR-035, GR-041).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-089 | QA-89 / AC17.1 | Two eligible salespeople holding different numbers of open leads | `POST /leads` | It goes to the one holding the fewest open leads | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-090 | QA-90 / AC17.2 | Two eligible salespeople holding the same number of open leads | `POST /leads` | It goes to the one who has waited longest since their last lead, measured from the `created_at` of the lead that salesperson most recently received (ADR 0017 GR-039) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-091 | QA-91 / AC17.3 | A lead assigned to a salesperson | **Manual.** Read the `notifications` table for that recipient | One row with kind `assigned`, body "A lead has been assigned to you.", written after the assignment transaction commits (ADR 0010, ADR 0020 GR-053). **Path note:** no notification route exists (ADR 0021 GR-066) and no notice surface exists in `src/web/src/app`, so this UI checkpoint cannot be walked in the browser | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-092 | QA-92 / AC17.4 | A salesperson who just received a lead | Count their open leads, then create another lead | The new lead is included in that person's count, so the next lead sees the updated figure | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-093 | QA-93 / AC17.5 | A lead that was assigned | Read its owner | Exactly one owner is held and no lead carries two owners | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-094 | QA-94 / AC17.6 | A salesperson who has never held a lead and one who has, tied on open leads | `POST /leads` | The never-held salesperson is treated as having waited longer than anyone and is picked first on a tie (ADR 0017 GR-039) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-095 | QA-95 / AC17.7 | Two eligible salespeople | Compare their counts | The count covers every open lead however old, with no month boundary and no time window (ADR 0017 GR-041) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 018 — With nobody eligible checked in the lead waits, the manager is told, and it is given out at the next check-in

Shared preconditions: the stack is up and no eligible salesperson is checked in.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-096 | QA-96 / AC18.1 | Nobody eligible checked in | `POST /leads` | 201; the lead waits and has no owner (`ownerName` null) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-097 | QA-97 / AC18.2 | A waiting lead | Attempt the assignment | The lead is never given to an ineligible person and never to a salesperson who has checked out | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-098 | QA-98 / AC18.3 | A waiting lead | **Manual.** Read the `notifications` table | One row per holder of the `sales manager` role, kind `waiting`, body "A lead is waiting: nobody was eligible." (ADR 0018 GR-022, ADR 0020 GR-053). **Path note:** no notification route and no notice surface exist, so this UI checkpoint cannot be walked in the browser | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-099 | QA-99 / AC18.4 | A waiting lead; an eligible salesperson not yet checked in | That salesperson checks in | The waiting lead is given out to an eligible salesperson (ADR 0017 GR-050, GR-051) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-100 | QA-100 / AC18.5 | A waiting lead | An ineligible person checks in | The lead keeps waiting; a check-in by someone ineligible does not release it | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-101 | QA-101 / AC18.6 | Several waiting leads; several eligible salespeople | They check in | The leads are given out longest-waiting first, by the order they began waiting; every waiting lead is retried on every check-in, and a second check-in finds the first lead already taken (ADR 0017 GR-051) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-102 | QA-102 / AC18.7 | A lead that must wait | `POST /leads` | 201 Created; the lead exists and the caller learns its id (ADR 0017 GR-049) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 019 — Two leads arriving at the same moment never break the fewest-open rule

Shared preconditions: the stack is up, a shift is running, and **`ConnectionStrings__Sutoli` is set** — SQLite
serialises writes at the file level, so a concurrency test on SQLite passes whether or not the isolation level is
raised (ADR 0010). **No test class in the tree uses `SqlServerApiFactory`**, so none of these six cases has a
committed test today.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-103 | QA-103 / AC19.1 | One salesperson holds the fewest open leads | Submit two leads at the same moment | The second lead sees the count that includes the first, so the two do not both go to the same salesperson on the same counts | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-104 | QA-104 / AC19.2 | As TC-103 | Read both leads | Each lead has exactly one owner | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-105 | QA-105 / AC19.3 | The assignment path is under examination | **Manual.** Read `AssignmentService.InSerializableTransactionAsync` and the transaction body, then run the assignment against SQL Server and drop the isolation level to confirm the test fails | The read of the open-lead counts and the write of the new owner happen inside one `SERIALIZABLE` transaction covering read eligibility, count, write owner, write `lead_owner_history`, commit — not as two steps (ADR 0010). A test that proves the lock must fail when the isolation level is dropped | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-106 | QA-106 / AC19.4 | A due lead and a new lead arriving together | Run the per-minute job's duties and `POST /leads` at the same moment | Neither assignment sees the other's half-finished state, because the job takes the same lock | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-107 | QA-107 / AC19.5 | A waiting lead and a new lead arriving together | Run a check-in release and `POST /leads` at the same moment | Neither assignment sees the other's half-finished state, because the check-in takes the same lock | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-108 | QA-108 / AC19.6 | An assignment that completed | Read the lead's history | Exactly one history row was written for it, not two | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 020 — The 2-working-hour clock counts only shift hours on working days

Shared preconditions: the clock counts shift hours on working days only, judged in Asia/Dhaka, with shifts stored as
UTC instants (ADR 0006, ADR 0016 GR-027).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-109 | QA-109 / AC20.1 | A lead assigned and not moved to `contacted` | Advance the clock by 2 working hours of shift time | The lead is due to move to the next eligible salesperson | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-110 | QA-110 / AC20.2 | A lead arriving at 21:30 on a Thursday | Compute its deadline | It is due at 11:30 on Sunday, exactly as the brief states | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-111 | QA-111 / AC20.3 | A deadline falling across a Friday and a Saturday | Advance the clock | Neither day contributes any shift hours (ADR 0001) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-112 | QA-112 / AC20.4 | A deadline falling outside 10:00–16:00 and 16:00–22:00 | Advance the clock | Time outside those hours does not count towards the 2 working hours | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-113 | QA-113 / AC20.5 | Any deadline computation | Read the zone it uses | Dates and deadlines are judged in Dhaka time, UTC+6 (ADR 0002) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-114 | QA-114 / AC20.6 | A lead that passed its deadline and moved | **Manual.** Read the `notifications` table | One row per sales manager, kind `deadline`, body "A lead passed its two-working-hour deadline and was moved." **Path note:** no notification route and no notice surface exist | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-115 | QA-115 / AC20.7 | A lead assigned, then reassigned | Read where the clock starts each time | It starts at assignment and restarts from zero on every reassignment; a waiting lead consumes nobody's two hours (ADR 0017 GR-036) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-116 | QA-116 / AC20.8 | A lead moved on | Read who is chosen | The same eligibility query and the same fewest-open / longest-wait ordering over every salesperson **except** the one who just lost it; if nobody else is eligible the lead waits with no owner and the manager is told; a lead may move without limit (ADR 0017 GR-037, GR-038) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 021 — The per-minute job moves a lead past its deadline and tells the manager

Shared preconditions: the job is an in-process `BackgroundService` on a `PeriodicTimer` with a one-minute period,
registered outside the Testing environment, running three idempotent duties (ADR 0022 GR-008, GR-009; ADR 0016
GR-033; ADR 0020 GR-067).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-117 | QA-117 / AC21.1 | The stack is running with the worker | **Manual.** Watch the API logs across several minutes | The job runs every minute | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-118 | QA-118 / AC21.2 | A lead past its 2-working-hour deadline, still `new` | Run the job's duties | The lead is moved to the next eligible salesperson | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-119 | QA-119 / AC21.3 | A lead the job moved | **Manual.** Read the `notifications` table | One row per sales manager, kind `deadline`, plus a `reassigned` row for the previous owner and an `assigned` row for the new owner | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-120 | QA-120 / AC21.4 | A lead already moved by an earlier run | Run the job again | The lead is not moved a second time; the job is idempotent per run | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-121 | QA-121 / AC21.5 | A lead moved to `contacted` before its deadline | Run the job | The lead is left alone; the job scans `new` leads with an owner | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-122 | QA-122 / AC21.6 | The job's reassignment path | **Manual.** Read `AssignmentService.MoveDueAsync` and confirm it runs inside `InSerializableTransactionAsync`, then run it against SQL Server and drop the isolation level to confirm the test fails | The reassignment is taken inside the same `SERIALIZABLE` transaction as a new lead's assignment, so the job and a concurrent `POST /leads` cannot interleave (ADR 0010) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-123 | QA-123 / AC21.7 | A lead the job moved | Read its history | A `lead_owner_history` row records the change, written inside the same transaction | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-124 | QA-124 / AC21.8 | The running API | **Manual.** Read `LeadDeadlineJob` and `Program.cs`'s registration | The scheduling mechanism is a .NET `PeriodicTimer` with a one-minute period, in-process inside the API, registered outside the Testing environment (ADR 0022 GR-008, GR-009) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 022 — The report gives won, open and lost leads per salesperson for a month

Shared preconditions: the stack is up, the seed has landed, and leads exist with known stages and
`stage_changed_at` moments.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-125 | QA-125 / AC22.1 | Leads exist for a month | `GET /reports/leads?month=yyyy-MM` as owner | `{month, salespeople:[{employeeId, name, won, open, lost}], firstContacts:[…]}`; a lead counts in the Dhaka month its stage last changed (ADR 0019 GR-029, GR-071); salespeople are ordered by name then id; the list is not paged | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-126 | QA-126 / AC22.2 | A salesperson with no leads in the month | Read the report | That salesperson appears with `won`, `open` and `lost` all zero rather than being missing | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-127 | QA-127 / AC22.3 | A sales manager with a team | Read the report as that manager | It covers only that manager's team, where the team is the `manager` column (ADR 0012) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-128 | QA-128 / AC22.4 | Shared | Read the report as a salesperson, then as an operator | 403 with `authorization` / `forbidden` / "This action is not allowed for your role."; no cookie is 401. The matrix denies the route to both roles (ADR 0013), so the scope rule is never reached | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-129 | QA-129 / AC22.5 | Shared | Call the report with no `month`, with `month=2026-13`, and with a well-formed month | No parameter means the current month in Dhaka; a malformed value is 422 naming `month`, code `out_of_range`, message "The month must be yyyy-MM." (ADR 0016 GR-030) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-130 | QA-130 / AC22.6 | Leads in each of the five stages | Read the report's `open` counts | The count uses the system's definition of an open lead: `new`, `contacted` or `quotation` (ADR 0017 GR-035) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 023 — The report gives how fast each lead was first contacted

Shared preconditions: the stack is up and leads exist with known assignment and `first_contacted_at` moments.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-131 | QA-131 / AC23.1 | A lead that reached `contacted` | Read `firstContacts` for its month | That lead's first-contact speed is shown, as ready-made text such as "1 hour 20 minutes" | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-132 | QA-132 / AC23.2 | A lead that was never moved to `contacted` | Read `firstContacts` | The lead appears with `speed` null and is not silently dropped; the screen reads "Not contacted yet" | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-133 | QA-133 / AC23.3 | Two leads, one contacted sooner | Read `firstContacts` | The sooner lead shows the smaller speed, so the figure orders the leads correctly | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-134 | QA-134 / AC23.4 | A lead with an assignment and a first-contact moment | Read how the speed is computed | It runs from assignment to `first_contacted_at`, in working hours on the 2-working-hour clock, rounded half-to-even to the minute (ADR 0019 GR-029, GR-071; ADR 0025) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

### Story 024 — A salesperson sees their own won revenue against their monthly target, in taka with its sign

Shared preconditions: the stack is up, the seed has landed, and `targets` holds one row per salesperson per month at
the seed figure of `500000.00` (ADR 0019 GR-060, GR-073).

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| TC-135 | QA-135 / AC24.1 | A salesperson with a target row | `GET /targets/me` | 200 with `{month, target, wonRevenue}` for the current Dhaka month; the route reads no `month` parameter (ADR 0025) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-136 | QA-136 / AC24.2 | A salesperson with won leads in the month | `GET /targets/me` | `wonRevenue` is the sum of the amounts of their won leads attributed to the Dhaka month by `stage_changed_at` (ADR 0019 GR-029, GR-072) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-137 | QA-137 / AC24.3 | A salesperson with no target row | `GET /targets/me`, then open `/app/target` | `target` is `null`, never a misleading zero; the screen reads "No target set for this month" | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-138 | QA-138 / AC24.4 | Shared | Ask for a colleague's target or revenue | 404. **Path note:** `GET /targets/me` takes no employee parameter and answers only the caller's own record, and the owner and the operator are denied the route with 403 (ADR 0013), so no path exists to ask for a colleague's. The front end's component spec asserts the screen reads a 404 as "This page does not exist" and names nobody | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-139 | QA-139 / AC24.5 | Any screen or report showing an amount | **Manual.** Read every amount the app renders | Each is in taka with the `৳` sign, e.g. `৳5,00,000.00`, and no amount is rendered without one (ADR 0019 GR-058). The server sends plain decimal text and the client's `taka` pipe adds the sign and the grouping (ADR 0025) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-140 | QA-140 / AC24.6 | A salesperson with won leads | Read how won revenue is computed | It counts **won leads**, not confirmed orders; confirmed orders do not exist in this system (ADR 0024 GR-059, GR-072) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| TC-141 | QA-141 / AC24.7 | A lead won at a Dhaka month boundary | Read which month it counts in | The month is the Dhaka calendar month in which the lead's stage last changed (ADR 0019 GR-029) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

---

## 2. Edge cases

Each edge case below is named by a committed rule: an ADR, an endpoint, a domain class or the error contract. No edge
case is invented. Where a rule is not ruled, the row says so and names who must rule it.

| Case | Proves | Preconditions | Steps | Expected result | Result |
|---|---|---|---|---|---|
| EC-01 | GR-046 / ADR 0017 | Signed in as a role allowed to create a lead | `POST /leads` with `quantity: 0` | 422 naming `quantity`, code `out_of_range`, message "A quantity must be 1 or more."; nothing stored | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-02 | GR-046 / ADR 0017 | As EC-01 | `POST /leads` with `quantity: 600` | 201; a quantity is a whole number of 1 or more with **no maximum** | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-03 | ADR 0025 | As EC-01 | `POST /leads` with a blank `customerName` | 422 naming `customerName`, code `required`, message "A customer name is required." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-04 | ADR 0025 | As EC-01 | `POST /leads` with a customer name that already exists in another case | The existing customer is reused rather than duplicated; the name is trimmed before matching and the column's `Latin1_General_100_CI_AS` collation makes the match case-insensitive | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-05 | `LeadEndpoints.ParseDeadline` | As EC-01 | `POST /leads` with `deadline: "14/01/2027"` | 422 naming `deadline`, code `out_of_range`, message "The deadline must be yyyy-MM-dd." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-06 | `Lead.Create` | As EC-01 | `POST /leads` with blank `sizes` and blank `colours` | One 422 carrying both fields: `sizes` / `required` / "The sizes are required." and `colours` / `required` / "The colours are required." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-07 | GR-056 / ADR 0019 | A lead in `quotation` with no amount | Move it to `won` with no amount | 422 naming `amount`, code `required`, message "A won lead needs an amount."; the stage is unchanged | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-08 | GR-087 / ADR 0021 | A lead in `won` and one in `lost` | Move each to any stage | 422 naming `stage`, code `not_allowed`, message "A lead moves forward only and a won or lost lead never moves again." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-09 | GR-087 / ADR 0021 | A lead in `new` | Move it to `quotation`, and separately to `contacted` then back to `new` | Both refused with the same `not_allowed` answer: a lead cannot skip a stage and cannot move back | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-10 | `Lead.MoveTo` | A lead the caller may move | `PATCH /leads/{id}/stage` with no `stage` | 422 naming `stage`, code `required`, message "A stage is required." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-11 | ADR 0025 | Signed in | `GET /leads?stage=archived` | 422 naming `stage`, code `out_of_range`, message "The stage must be new, contacted, quotation, won or lost." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-12 | ADR 0025 | Signed in | `GET /leads?sort=owner` | 422 naming `sort`, code `out_of_range`, message "The sort must be deadline or quantity." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-13 | ADR 0025 | Signed in | `GET /leads?id=not-a-guid` | 422 naming `id`, code `out_of_range`, message "The id must be a Guid." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-14 | ADR 0025 | Signed in as a salesperson | `GET /leads?id=` a colleague's lead id, and `GET /leads?id=` a random GUID | Both answer an empty page with 200, never a 404 — the read is a list filter, so it cannot reveal that a record exists | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-15 | `PageQuery.From` | Signed in | `GET /leads?page=0&size=0`, then `?size=500` | Out-of-range values are corrected, not rejected: page below 1 becomes 1, size below 1 becomes 20, size is clamped at 100; `totalPages` is `ceil(total/size)` | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-16 | `CustomerRepository.EscapeLike` | Signed in | `GET /leads?search=` a string containing `%` and `_` | The wildcards are escaped, so a literal percent sign finds only a name that contains one | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-17 | ADR 0016 GR-030 | Signed in | `GET /roster?week=2026-13-45` | 422 naming `week`, code `out_of_range`, message "The week must be yyyy-MM-dd and name a Monday." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-18 | ADR 0016 GR-030 | Signed in | `GET /roster?week=2026-12-24` (a Thursday) | 422 naming `week`, code `not_a_monday`, message "The week must name the Monday of the week." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-19 | ADR 0016 "Left open" | Signed in | `GET /roster?week=2026-12-28`, the week spanning two ISO years | The week resolves by the ISO rule itself; ADR 0016 records that a test should cover 2026-12-28 to 2027-01-03 | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-20 | AC13.1 / `RosterEndpoints` | Signed in as owner | `POST /roster-entries` with a `shiftId` that is not one of the two stored shifts | 422 naming `shiftId`, code `out_of_range`, message "The shift must be one of the two stored shifts." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-21 | `RosterEndpoints.ParseGuid` and `ParseDay` | Signed in as owner | `POST /roster-entries` with a blank `employeeId`, a non-GUID `shiftId`, a missing `date`, and a `date` that is not `yyyy-MM-dd` | Four separate 422s: `{field}` / `required` / "The {field} value is required."; `{field}` / `out_of_range` / "The {field} must be a Guid."; `date` / `required` / "The date is required."; `date` / `out_of_range` / "The date must be yyyy-MM-dd." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-22 | `RosterEndpoints.NoSuchEmployee` | Signed in as owner | `POST /roster-entries` for an employee id that does not exist | 404 naming `employeeId`, code `not_found`, message "No such employee." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-23 | ADR 0018 GR-052 | An entry already stored | Submit the byte-identical entry again | 409 naming `employeeId`, code `conflict`, message "This roster entry is already stored." — a duplicate, not the one-shift-per-day refusal | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-24 | `LeaveRequestEndpoints.ParseDate` | Signed in | `POST /leave-requests` with a missing `start`, a `start` that is not `yyyy-MM-dd`, and a missing `end` | 422 naming the field: `{field}` / `required` / "The {field} date is required." and `{field}` / `out_of_range` / "The {field} date must be yyyy-MM-dd." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-25 | `LeaveRequestRepository.NoSuchRequest` | Signed in as owner or manager | Approve a request id that does not exist | 404 naming `id`, code `not_found`, message "No such leave request." — the same body a request outside scope answers | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-26 | `LeaveRequest.Approve` | A request already `approved` | Approve it again | **Not ruled.** `Approve()` acts only when the status is `pending`, so a second approval changes nothing; the endpoint's answer for that case is marked PENDING in the code. A human ruling through `aidlc-docs/aidlc-state.md` must fix the expected answer before this row can be recorded | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-27 | `AttendanceEndpoints.CheckOutAsync` | A caller with no open attendance record | `POST /attendance/check-out` | 404 naming `attendance`, code `not_found`, message "No open attendance record." — the code marks this answer PENDING (design waiting item 6); a human ruling must confirm it before this row can be recorded | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-28 | ADR 0017 "Left open" | A caller rostered for a shift ending at 16:00 Dhaka | `POST /attendance/check-in` at exactly 16:00 Dhaka | **Not ruled.** Which shift is current at the boundary instant is unstated; the half-open interval `start <= now < end` is the implementation's proposal, not a ruling. A human ruling through `aidlc-docs/aidlc-state.md` must fix it | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-29 | ADR 0018 "Left open" | A sales manager | `POST /roster-entries` for a person outside their team | **Not ruled.** ADR 0018 records that which record a manager's roster write targets is not stated, and the endpoint applies no scope branch to the target. A human ruling through `aidlc-docs/aidlc-state.md` must fix the expected answer | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-30 | ADR 0013 "Left open" | A sales manager; a lead waiting with no owner | `GET /leads` and `PATCH /leads/{id}/stage` for that lead | **Not ruled.** ADR 0013 records that what a manager sees for a lead with no owner is not stated, and ADR 0017 makes ownerless leads a normal state. A human ruling through `aidlc-docs/aidlc-state.md` must fix the expected answer | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-31 | ADR 0010 | Two writers touching overlapping ranges under `SERIALIZABLE` | Force SQL Server error 1205 on the assignment path | 409 naming `request`, code `conflict`, message "The request conflicted with another; try again."; the transaction rolls back and nothing is written, never a 500 | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-32 | `ApiStatusCodeHandler` | Any caller | Call a path no route matches | 404 naming `path`, code `not_found`, message "No route matches this request." — the error shape, never a stack trace | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-33 | `ApiStatusCodeHandler` | Any caller | Cause an unhandled failure | 500 naming `request`, code `unexpected`, message "The request could not be served."; the log holds only the exception type and the trace id, never personal data | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-34 | `AuthEndpoints` | No cookie | `POST /auth/login` with a missing email and a missing password | One 422 carrying both fields: `email` / `required` / "The email address is required." and `password` / `required` / "The password is required." | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-35 | ADR 0023 | A token whose `employee_id` claim names no stored employee | Call any business route with it | 401; the claim is the identity and the stored record supplies the role | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-36 | ADR 0023 | A signed-in browser | Reload the page | The caller stays signed in through the HttpOnly cookie alone; no JavaScript holds a token and no `Authorization` header is sent | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-37 | ADR 0014 / GR-010 | A seeded account | Fail sign-in five times | The account locks after 5 failed attempts. **Open:** the lockout duration is not ruled and no number is set, so Identity's own default applies; GR-010 is partially answered | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-38 | ADR 0019 GR-057 | A money value with a midpoint fraction | Round it | Banker's rounding (`MidpointRounding.ToEven`); no float or double is used for money anywhere | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-39 | ADR 0019 GR-060 | Two target rows for one salesperson and one month | Insert the second | The database refuses it: `ux_targets_employee_id_month (employee_id, month)` is unique, and `ck_targets_month` refuses a month that is not `yyyy-MM` | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-40 | ADR 0017 GR-046 / the database | A lead with quantity 0, a stage outside the five, or `won` with no amount | Insert it directly | The database refuses all three: `ck_leads_quantity`, the stage constraint and the won-amount constraint are the last guard behind the domain checks | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-41 | `Lead.AssignTo` | A lead already owned by a salesperson | Assign it to the same salesperson again | No history row is written: the history is the changes of owner, not the assignments | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-42 | `Lead.WaitForOwner` | A lead whose owner passed its deadline with nobody else eligible | Let the job run | The lead waits with no owner and **no** history row: a waiting lead is not a change of owner (ADR 0017 GR-037) | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-43 | ADR 0016 GR-033 | An open attendance record whose shift has ended | Run the job's duties twice | The missed check-out is closed at shift end and the second run writes nothing; the transition is idempotent | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |
| EC-44 | ADR 0020 GR-067 | A lead with a past follow-up date, still open | Run the job's duties twice | One `follow_up` notice per lead-date pair; the second run writes none | Not run, 2026-12-24 — nothing in this repository has been built, run, linted or tested. |

---

## 3. Counts

| Kind | Count | Ids |
|---|---|---|
| Cases, one per acceptance criterion | 141 | TC-001 to TC-141 |
| Edge cases | 44 | EC-01 to EC-44 |
| Cases executed | 0 | none |

### 3.1 The rows that carry a note

Every row below is still counted in the 141 and the 44. The note changes how the row may be recorded, not whether
it exists.

| Note | Count | Ids | What it means |
|---|---|---|---|
| **Manual.** — a person performs it | 11 | TC-008, TC-046, TC-091, TC-098, TC-105, TC-114, TC-117, TC-119, TC-122, TC-124, TC-139 | The six checkpoints `aidlc-docs/qa-checkpoints.md` §5 names manual are QA-08 (TC-008), QA-46 (TC-046), QA-105 (TC-105), QA-117 (TC-117), QA-122 (TC-122) and QA-124 (TC-124). The other five are manual because the tree has no route to read what the criterion asks for |
| **Path note** — the ruled surface has no server path | 10 | TC-005, TC-014, TC-015, TC-052, TC-065, TC-072, TC-091, TC-098, TC-114, TC-138 | Recorded as a finding, not as a pass. The route list is closed by ADR 0021 GR-066 |
| **Not ruled** / **Open** — the expected answer is not fixed by any ADR | 6 | TC-008, TC-066, EC-26, EC-28, EC-29, EC-30 | Blocked. A human ruling through `aidlc-docs/aidlc-state.md` must fix the answer before the row can be recorded as a pass or a fail |
| **The criterion and the ruling disagree** | 2 | TC-026, TC-041 | The ADR is the authority; the criterion wording is stale. Logged as BUG-010 and BUG-011 in `bugs.md` |
| **Open** but with a ruled main answer | 1 | EC-37 | The lock after 5 failed attempts is ruled; the lockout duration is not (GR-010, partially answered). The row's main answer stands |

TC-008 appears under both **Manual.** and **Not ruled**: the check is manual and the hashing algorithm's name is
still open.

**No case in this file has been executed.** No pass, no fail, no percentage and no defect count is written anywhere
in it. The reason is stated in §0 and is the same reason `qa-signoff.md` records: nothing in this repository has been
built, run, linted or tested.

