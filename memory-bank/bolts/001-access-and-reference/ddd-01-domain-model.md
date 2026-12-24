---
id: ddd-01-domain-model
bolt: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T13:48:13Z'
---

# Domain model — bolt 001-access-and-reference

**All four passes modelled.** Pass 1 models the employee record (story 001). Pass 2 models the
customer (story 003). Pass 3 models scope and the 404 rule (story 004). Pass 4 models sign-in and
the role-to-action check (story 002), now that ADR 0014 connects sign-in and ADR 0013 and ADR 0023
rule the matrix, the route and the cookie.

No column type, key, index or nullability is decided here. The ERD names attributes only, and
GR-054 owns the column design. Every open value is named by its `GR-nnn`.

**Sources:** `aidlc-docs/inception/application-design/erd.md`. In `aidlc-docs/srs.md`: SRS-007,
SRS-031 to SRS-034, SRS-039, SRS-065, SRS-088, SRS-089 and SRS-096. ADR 0002, ADR 0011. Story
`001-employee-records-with-role-seniority-and-login`.

## Bounded Contexts

| Context | Responsibility | In this bolt |
|---|---|---|
| **People** | Who works here: name, role, seniority, login identifier | Yes, pass 1 (story 001) |
| **Customers** | The company a lead hangs on, and its history | Yes, pass 2 (story 003) |
| **Access** | Whose records a caller may see (scope, 404) and sign-in | Yes, passes 3 and 4 (stories 004 and 002) |

Every later unit reads the People context, and none of them writes to it.

## Entities

### Employee (aggregate root) — story 001

| Attribute | Source | Rule | Open |
|---|---|---|---|
| `name` | erd.md; SRS-065 | Bangla and English both accepted. Every character is returned exactly as stored (AC1.6) | Which fields Bangla covers, and how search matches across scripts: SRS OQ-29. That isn't needed for a round-trip |
| `role` | SRS-031 to SRS-034 | Required (AC1.3). Exactly one of the four roles (AC1.4) | — |
| `seniority` | SRS-007; erd.md: "senior or not"; **ruling 2026-12-23** | A yes/no senior flag, required on every employee. Stored and returned exactly as submitted (AC1.1, AC1.2) | **GR-023 first half is ruled: a yes/no flag** (Kashfia, 2026-12-23). Still open: whether seniority means anything for operators, and which 2 salespeople are senior (GR-024) |
| `login` | SRS-007; erd.md | The **login identifier** is stored and returned exactly as submitted (AC1.2) | **Its format is GR-011**: email, username or something else. The password side (hashing, policy) is SRS OQ-06 and belongs to story 002 |
| identity | — | The record has its own identity, separate from `name` and `login` | Key design: GR-054 |

No other attribute is added. A team link is GR-014 (pass 3), and the monthly target is unit 005's.

## Value Objects

- **Role**: exactly `owner`, `sales manager`, `salesperson` or `operator`, spelled as the brief
  spells them. A missing role and a value outside the four are both refused. That refusal is a
  validation failure naming the `role` field, which the server answers with 422 (SRS-089, AC1.3,
  AC1.4). **Equality is exact.** Normalising case or spacing would accept a spelling the brief doesn't
  use, so it isn't done.
- **Seniority**: a yes/no senior flag, ruled 2026-12-23 (GR-023, first half). Every employee carries
  it, and the 100-piece gate in unit 004 reads it. Whether it means anything for an operator is still
  open, and nothing in this bolt reads it for operators.
- **LoginIdentifier**: format is GR-011. **No format check is applied**, because any check would
  decide GR-011. Whether two employees may share one identifier is also not stated. Sign-in needs
  it to identify one person, so it's carried to story 002 as an open question, not invented here.
- **PersonName**: opaque Unicode text, never normalised, transliterated or trimmed of internal
  characters (AC1.6, SRS-065).

## Aggregates

- **Employee**: root `Employee`, members `Role`, the senior flag, `LoginIdentifier`, `PersonName`.
  - **Invariant 1:** an employee always carries exactly one of the four roles. An employee without a
    valid role is never stored, not even partly (AC1.3 and AC1.4: "no employee record is stored").
  - **Invariant 2:** what is stored is what is returned. Role, seniority, login identifier and name
    are read back unchanged (AC1.2, AC1.6).

## Domain Events

None. Story 001 raises no event. The in-app notice belongs to requirements 9–11 (GR-053), and the
history of key changes covers leads, not employee records.

## Domain Services

None in pass 1. The role rule belongs to the `Role` value object.
- **The scope decision** (who may read which record) is pass 3.
- **The per-role permission check** (only an owner creates employees?) is GR-012 and story 002. So
  storing an employee checks **no** caller role in this pass. AC1.1's "the owner is signed in" is a
  precondition, not a rule this story enforces.

## Repository Interfaces

Named by behaviour, not by path. There's no HTTP route: GR-066 is open, and option 1 was chosen on
2026-12-23.

- **EmployeeRepository**
  - **Add(employee)**: stores a valid employee. An invalid one never reaches it.
  - **Find(identity)**: returns the employee, or *none*.
  - **List(page)**: `Blocked: SRS OQ-30` / GR-079. The page size, default and maximum aren't
    stated, so AC1.5 isn't built in this pass.

## Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Employee** | Anyone who works at Sutoli Tees and holds one of the four roles | Not a customer. Customers never touch the system |
| **Role** | One of `owner`, `sales manager`, `salesperson`, `operator` | Not "manager", "admin" or "staff". The guard refuses those |
| **owner** (role) | The business owner's role | **Not a lead's owner.** "Owner" of a lead means the salesperson who holds it (unit 002). Code must say `Roles.Owner` or `lead owner`, never a bare "owner" |
| **Senior** | An employee whose senior flag is yes. The 100-piece gate reads it (unit 004) | Not a level and not a role. Ruled 2026-12-23 |
| **Login identifier** | What a person types to identify themselves at sign-in | Not the password. Not yet an email or a username: GR-011 |
| **Team** | — | Not defined: GR-014. Not used in pass 1 |

## Invariants Carried Forward

From pass 1:
- A role is exactly one of the four. A missing or unknown role is refused with 422 naming `role`,
  and nothing is stored.
- What is stored is returned unchanged, Bangla included.
- Logs never hold a name, login identifier or password (SRS-096). An employee's name is personal
  data.
- Times are stored in UTC and judged in Dhaka (ADR 0002). Pass 1 adds no time attribute.

For later passes:
- A record outside the caller's scope answers 404, never 403, with a body indistinguishable from a
  missing record: ADR 0003, pass 3.
- A password is never held in plain text: story 002, pass 4 (see below; SRS-086).

## Story Coverage (pass 1)

| Criterion | Covered by | Status |
|---|---|---|
| AC1.1 store role, seniority, login | Employee, EmployeeRepository.Add | Modelled |
| AC1.2 read back exactly | EmployeeRepository.Find, Invariant 2 | Modelled |
| AC1.3 no role → 422 naming `role` | Role, Invariant 1 | Modelled |
| AC1.4 unknown role → 422 naming `role` | Role, Invariant 1 | Modelled |
| AC1.5 paged list | EmployeeRepository.List | `Blocked: SRS OQ-30` / GR-079 |
| AC1.6 Bangla round-trip | PersonName, Invariant 2 | Modelled |

**Blocked on:** GR-011 (login identifier format), GR-079 (paging),
GR-054 (column design), GR-066 (no employee endpoint).

## Pass 2: story 003, the customer and its history

**Sources:** brief requirement 1 ("Customers, with their history"). In `aidlc-docs/srs.md`: SRS-001,
SRS-036 and SRS-065. `erd.md` (`customers` has `name` only; one customer, many leads). ADR 0003,
ADR 0011. Story `003-a-salesperson-reads-a-customers-history`.

### Entities

**Customer (aggregate root)**

| Attribute | Source | Rule | Open |
|---|---|---|---|
| `name` | erd.md; SRS-065 | Bangla and English both accepted. Returned exactly as saved (AC3.4) | Whether a customer needs anything beyond a name: GR-063, second half |
| identity | — | Its own identity, separate from the name. Two customers may share a name: no source makes names unique | Key design: GR-054 |

Nothing else is added: no contact details, phone, address, owner or notes.

### Value Objects

- **CustomerName**: opaque Unicode text, never normalised or transliterated. This is the same rule as
  the employee's name (AC3.4, SRS-065). It's one rule in two places, so the design should share it,
  not copy it.

### Aggregates

- **Customer**: root `Customer`, member `CustomerName`.
  - **Invariant:** what is stored is what is returned (AC3.1, AC3.4).
  - **Invariant (ruling, Kashfia, 2026-12-23):** a customer always has a name. A missing or blank
    name is refused with 422 naming `name`, and nothing is stored. No criterion states this; it was
    ruled at the pass 2 model checkpoint.

### The history: a read model, not part of the customer

A customer's history isn't stored on the customer. It's **read from the leads that name the
customer** (erd.md: one customer, many leads). So:
- The `Customer` aggregate holds no list of leads. A lead points at its customer; the customer
  doesn't own its leads. Leads are unit 002's aggregate.
- **CustomerHistory**: a read model of a customer plus **every** lead that names it, not only the
  most recent one (AC3.3). What each history entry shows is `Blocked: BRD OQ-37` / GR-063 (AC3.2).

**Consequence:** AC3.3 can't be built or tested until the `leads` table exists. That's bolt 002,
also yours. So AC3.3's code and test land with bolt 002. AC3.2 is blocked anyway.

### Domain Events and Services

None. Creating a customer raises no event (requirements 9–11 notify about leads, not customers).
Who may create a customer is GR-012. AC3.1's "the owner is signed in" is a precondition, not a
rule enforced here, as in pass 1.

### Repository Interfaces

- **CustomerRepository**
  - **Add(customer)**: stores a customer.
  - **Find(identity)**: returns the customer, or *none*.
- **CustomerHistoryReader** (bolt 002): **Read(customer identity)** returns the customer and all
  its leads. Scoped by pass 3's rule.

### Scope: a question for pass 3

ADR 0003 lists customers among the "records that belong to a person". But `erd.md` gives
`customers` **no link to any employee**, and the unit brief calls a customer reference data "held
once and read by many leads". A customer has no owner of its own, so "a person within scope"
(AC3.2) can only mean scope derived from the customer's leads, or no scope at all. Neither is
stated. This doesn't block pass 2 (AC3.1, AC3.4), and it's carried to pass 3 (story 004) as a
question for a human. It's not decided here.

### Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Customer** | A company that orders 100–500 tees. It never signs in or touches the system | Not a user, and not an employee |
| **Customer history** | Every lead that names the customer, read alongside the customer | Not a stored list. Not yet defined beyond leads: GR-063 |

### Story Coverage (pass 2)

| Criterion | Covered by | Status |
|---|---|---|
| AC3.1 a customer is stored and read back | Customer, CustomerRepository | Modelled |
| AC3.2 history shown alongside the customer | CustomerHistory | 🚫 `Blocked: BRD OQ-37` / GR-063 |
| AC3.3 every lead appears, not only the latest | CustomerHistory | Modelled. Built and tested in **bolt 002**, when `leads` exists |
| AC3.4 a Bangla or English name returns exactly as saved | CustomerName, Invariant | Modelled |

**Blocked on:** GR-063 (history contents, extra fields), GR-066 (no customer endpoint), GR-054
(column design), GR-012 (who may create a customer). Customer scope goes to pass 3.

## Pass 3: story 004, scope and the 404 rule

**Model only, for now.** Every criterion needs leads (bolt 002) or a ruling, so this pass is
designed now and implemented alongside bolt 002's leads.

**Sources:** `instructions.md` §Every HR and CRM project item 3. In `aidlc-docs/srs.md`: SRS-063 and
SRS-064. ADR 0003, ADR 0011. Brief requirement 9, for why scope matters. Story
`004-a-record-that-is-not-yours-answers-404`.

### What is decided, and what is not

| Rule | Status | Source |
|---|---|---|
| Every user sees the records they own | **Decided** | ADR 0003: "Each user sees only their own records" |
| A record outside the caller's scope answers 404, with a body indistinguishable from a record that doesn't exist | **Decided** | ADR 0003; SRS-064; AC4.2 |
| The check runs on the server, in the data-access layer | **Decided** | ADR 0003; `coding-standards.md` |
| A sales manager also sees their team's records | Decided in principle; **"team" is undefined** | GR-014 |
| The owner role sees every record | **Open** | GR-013 |
| 404 or 403 for an out-of-scope record | **Open.** ADR 0003 states 404, but its own "Left open" says the question is not settled; `instructions.md` lists 404 in one place and 403 as valid in another. Built as 404, following the module rule and `coding-standards.md` | GR-015, SRS OQ-23 |
| Whose customers a person sees | **Open.** `customers` has no owner | Raised in pass 2 |

### Value Objects

- **Caller**: who is asking. It holds the caller's employee identity and role.
  - **Source of truth:** under ADR 0011 it's passed in as an **explicit parameter, never read from a
    token claim**. When sign-in connects, the token's claims fill it, and nothing that uses `Caller`
    changes.
  - **Role:** one of the four (pass 1's rule).

### Domain Services

- **Scope**: decides which records a caller may see.
  - **The base rule, decided, for every role:** a record is visible to the employee who owns it.
  - **Extensions, not yet built:**
    - *Sales manager + team* waits on GR-014.
    - *Owner sees everything* waits on GR-013.
  - **Until those rulings, every role, including sales manager and owner, sees only its own
    records.** This is the narrow reading of a decided rule, not a guess at an open one. A missing
    ruling hides records rather than exposing them. It means the owner's and the manager's wider
    views don't work yet. That's visible in the demo, and correct until ruled.
  - **Applied inside the query, never after it.** Scope is part of the same lookup as the identity,
    so "missing" and "not yours" are the same result: *nothing*.

### Invariants

1. **Indistinguishable 404 (AC4.1, AC4.2).** "No such record" and "not yours" produce the same
   status and the same body, because both come out of the lookup as the same *nothing*. **Exactly
   one place** turns *nothing* into the 404. No caller writes its own not-found answer.
2. **Lists hold only visible records (AC4.4).** A list is filtered by the same Scope rule as a single
   read. There is no second implementation.
3. **The current owner only.** For a lead, "owns" means the lead's **current** owner. After a
   reassignment (requirements 9 and 11), the previous owner no longer sees it. That follows from
   "one owner per open lead". The earlier owner appears in `lead_owner_history`, but history doesn't
   grant visibility. **Raised at this checkpoint:** no source says it directly.

### Repository Interfaces (for scoped records)

- **FindVisible(identity, caller)**: returns the record, or *nothing*, whether it's missing or
  outside scope.
- **ListVisible(caller, page)**: only visible records. Paging is `Blocked: SRS OQ-30` / GR-079.

These are written for leads in bolt 002 (`LeadRepository`). Units 003 and 005 reuse the same Scope
rule for leave, attendance and targets.

### What pass 3 does not cover

- **Employees:** not in ADR 0003's list of person-owned records. Who may read an employee record is a
  role question (GR-012, story 002).
- **Customers:** no owner, so no scope can be applied until a human rules.
- **The role-to-action check:** for example, may an operator read leads at all? That's GR-012 and
  story 002. Scope answers *which* records, not *whether the action is allowed*.

### Ubiquitous Language

| Term | Meaning | Not |
|---|---|---|
| **Caller** | The employee making the request, with their role | Not read from a token until sign-in connects (ADR 0011) |
| **Scope** | The records a caller may see | Not the role-to-action check (GR-012) |
| **Owns / owner of a record** | The employee a record currently belongs to | **Not the `owner` role.** "The owner owns no lead" is a true sentence. Code says `record owner` or `Roles.Owner`, never a bare "owner" |
| **Team** | — | Undefined (GR-014). Not used in code until ruled |

### Story Coverage (pass 3)

| Criterion | Covered by | Status |
|---|---|---|
| AC4.1 B asks for A's lead → 404 | Scope base rule, FindVisible, Invariant 1 | Modelled. Built with **bolt 002** (needs leads) |
| AC4.2 a missing lead → an identical 404 | Invariant 1 | Modelled. Built with **bolt 002** |
| AC4.3 outside the manager's team → 404 | Scope extension | 🚫 `Blocked: BRD OQ-27` / GR-014 |
| AC4.4 a salesperson's list holds only their own leads | ListVisible, Invariant 2 | Modelled. Built with **bolt 002** |
| AC4.5 the owner's scope | Scope extension | 🚫 `Blocked: SRS OQ-26` / GR-013 |

**Blocked on:** GR-013, GR-014, GR-015 (still recorded), GR-079 (list paging), and customer scope.

## Pass 4: story 002, sign-in and the role-to-action check

**Model only.** Pass 4 models sign-in, the credential, the four roles, the role-to-action matrix and
the 401/403/404 rules. The connecting commit (ADR 0014) implements them.

**Sources:** `instructions.md` §Build item 7 and §Build item 8. In `aidlc-docs/srs.md`: SRS-035,
SRS-085, SRS-086, SRS-087, SRS-088, SRS-090, SRS-096. ADR 0011 (superseded by ADR 0014),
ADR 0012, ADR 0013, ADR 0014, ADR 0018, ADR 0023. `aidlc-docs/gap-register.md` rows GR-010,
GR-011, GR-012, GR-016, GR-017, GR-089, GR-090. Story
`002-every-role-signs-in-and-every-route-is-checked`.

### What the rulings close

| Gap row | Question | Ruling | ADR |
|---|---|---|---|
| GR-011 | Is the login identifier an email, a username, something else? | **Email address, unique across employees** (ASP.NET Core Identity `RequireUniqueEmail = true`) | ADR 0014 |
| GR-010 (part) | Password policy and failed-attempt count | Ratified: minimum length 10, upper case required, lower case required, digit required, non-alphanumeric required, unique email, 5 failed attempts before lockout, confirmed account not required | ADR 0014 |
| GR-012 | Which actions each role may take | The ten-endpoint role-to-action matrix | ADR 0013 |
| GR-016 | Who may create a lead | owner, sales manager, salesperson may; operator may not. The creator does not become the lead's owner | ADR 0013 |
| GR-017 | Who approves leave, and may they approve their own | owner; sales manager for their own team and not their own request | ADR 0013 |
| GR-089 | Path of the sign-in route | `POST /auth/login`, infrastructure like `/health`, no `/v1` prefix | ADR 0023 |
| GR-090 | How the browser holds the credential | JWT in an HttpOnly, SameSite=Strict cookie; the JWT bearer scheme stays and reads the token from the cookie | ADR 0023 |
| GR-015 | Out-of-scope record: 404 or 403 | Out of scope → 404; role may not call the route → 403; no or invalid credential → 401 | ADR 0018 |

**Still open (GR-010, in part):** the lockout duration, the hashing algorithm's name, and the token
lifetime. ADR 0014 records that `JwtOptions` carries a 60-minute default and `Program.cs` carries
Identity's own hasher, and that those committed defaults apply as unruled values. ADR 0023 repeats
that the token lifetime is still unstated and that the committed `JwtTokenService` value is not
changed. Refresh behaviour is not stated.

### The sign-in route (GR-089, ADR 0023)

| Item | Value | Source |
|---|---|---|
| Path and method | `POST /auth/login` | ADR 0023; GR-089 |
| Kind | Infrastructure like `/health` — not one of the ten business endpoints, no `/v1` prefix | ADR 0023 |
| Input | The employee's **email address and password** | ADR 0014 (GR-011); ADR 0023 |
| Verification | Against ASP.NET Core Identity | ADR 0023 |
| Success | Signed in; the server knows the employee's role; the token is set in the cookie below | ADR 0014; AC2.1 |
| Wrong password or unknown email | **401**, the same body for both — the route does not reveal which emails exist | ADR 0023; AC2.5 |
| Signing out | The cookie is cleared client-side by expiry; **`POST /auth/logout` is not added**; the server treats an absent cookie as no credential | ADR 0023 |
| Guard rule 2 | `ALLOWED_ROUTES` gains `/auth/login` → `POST` at its source, with a self-test case | ADR 0023 |

### The credential: email, password, and the policy (GR-011, GR-010, ADR 0014)

- **Login identifier**: the employee's email address, unique across employees. The `employees.login`
  column from pass 1 now carries an email address; GR-011 is closed, so the open question carried
  from pass 1 is answered. No new column is added — Identity already enforces unique email.
- **Password policy (GR-010, ratified).** Every value below is transcribed from ADR 0014's table for
  `Program.cs`, not chosen here:

  | Setting | Value |
  |---|---|
  | Minimum length | 10 |
  | Upper case required | yes |
  | Lower case required | yes |
  | Digit required | yes |
  | Non-alphanumeric required | yes |
  | Unique email | yes |
  | Failed attempts before lockout | 5 |
  | Confirmed account required | no |

- **Password storage (AC2.2, SRS-086).** Passwords are stored hashed; a password is never held in
  plain text. The **hashing algorithm's name is not ruled** (ADR 0014, "Left open"); Identity's own
  hasher in `Program.cs` applies as an unruled committed default. **The lockout duration is not
  ruled** either.
- **Password policy and the shape of the token**: GR-010 in part is ratified (the table above); the
  remainder (lockout duration, hashing algorithm name, token lifetime) stays **waiting on GR-010**.

### The scheme and the cookie (GR-090, ADR 0011, ADR 0014, ADR 0023)

| Item | Value | Source |
|---|---|---|
| Scheme | JWT bearer, ASP.NET Core Identity; the JWT bearer scheme stays | ADR 0011; ADR 0014; ADR 0023 |
| Where the token rides | An **HttpOnly** cookie, set on sign-in and sent by the browser automatically | ADR 0023 (GR-090) |
| SameSite | **SameSite=Strict** | ADR 0023 |
| Secure | **Secure** on the deployed host where nginx terminates TLS | ADR 0023 |
| JavaScript | Reads no token; the Angular app sends no `Authorization` header and holds no token | ADR 0023 |
| Absent cookie | Treated as no credential | ADR 0023 |
| Cookie claims content | The JWT the committed `JwtTokenService` issues; the authentication handler reads the token from the cookie | ADR 0023 |

**The token's claims.** ADR 0011 states the token carries **the user id and the role**; ADR 0023
names the token's **`employee_id`** claim, and retires every `X-Employee-Id` caller header in its
favour. ADR 0014 says every explicit caller-identity parameter is replaced by the token's claim.
No document read for this pass names the key of the role claim; that naming is left to the design
stage, not decided here.

**Token lifetime — waiting on GR-010.** ADR 0014 and ADR 0023 both record the token lifetime as
unstated; the committed 60-minute default is a committed default, not a ruled value. No time value
is invented here.

### The four roles

Exactly `owner`, `sales manager`, `salesperson`, `operator`, as pass 1 fixed them (SRS-031 to
SRS-034; ADR 0011; ADR 0013). No fifth role exists. ADR 0018 closes GR-022: **exactly one `owner`
role holder, any number of `sales manager` role holders**; "the sales manager" of requirements 10
and 11 means every employee holding the `sales manager` role.

### The role-to-action matrix (ADR 0013, closing GR-012, GR-016, GR-017, GR-020)

Transcribed verbatim from ADR 0013. **`allow`** — the role may call the endpoint; the scope rule
still applies (ADR 0003, ADR 0012). **`allow (own …)`** — may call, and the scope filter narrows it
to the records named. **`deny`** — may not call the endpoint at all.

| Endpoint | owner | sales manager | salesperson | operator |
|---|---|---|---|---|
| `POST /leads` | allow | allow | allow | deny |
| `PATCH /leads/{id}/stage` | allow | allow (own team) | allow (own leads) | deny |
| `POST /leave-requests` | allow | allow | allow | allow |
| `POST /leave-requests/{id}/approve` | allow | allow (own team, not their own) | deny | deny |
| `POST /attendance/check-in` | allow | allow | allow | allow |
| `POST /attendance/check-out` | allow | allow | allow | allow |
| `GET /roster` | allow | allow | allow (own entries) | allow (own entries) |
| `POST /roster-entries` | allow | allow | deny | deny |
| `GET /targets/me` | deny | allow (own record) | allow (own record) | deny |
| `GET /reports/leads` | allow | allow (own team) | deny | deny |

The matrix covers the ten endpoints the brief names; it does not cover `POST /auth/login`. The
cells that carry a reason (operator denied every lead, report and target path; salesperson and
operator read only their own roster entries; owner denied `GET /targets/me`; salesperson denied
`GET /reports/leads`; a sales manager may not approve their own leave; creating a lead does not
make the creator its owner) are recorded in ADR 0013.

### The 401, 403 and 404 rules (ADR 0018)

| Situation | Code | Source |
|---|---|---|
| No credential, or an invalid one | **401** (no data returned) | ADR 0018; AC2.3; SRS-090 |
| A role that may not call a route at all | **403** | ADR 0018; ADR 0013 |
| The role may call the route, and the record is outside the caller's scope | **404**, indistinguishable from a record that does not exist | ADR 0018; ADR 0003; pass 3 |
| The input is bad | **422**, naming the fields | ADR 0018; SRS-089 |

403 reveals a route exists (public, in the brief's endpoint table); it never reveals a record.
404 protects whether a record exists (MR-3). The 401 and 403 paths arrive with the connecting
commit: until sign-in connects there is no role to deny and no credential to answer.

**AC2.6 — the check is on the server.** Every business route carries `.RequireAuthorization()`
with its check from ADR 0013's matrix; `app.UseAuthentication()` and `app.UseAuthorization()` are
called (ADR 0014, ADR 0023). The same call made without a browser is refused identically.

### Value Objects

- **Credential**: email address plus password. Email is the unique login identifier (GR-011,
  ADR 0014); the password is checked against the ratified policy and stored hashed (GR-010 in part,
  ADR 0014). The hashing algorithm name and lockout duration are waiting on GR-010.
- **Token**: the JWT issued by the committed `JwtTokenService`, carried in the HttpOnly,
  SameSite=Strict cookie (ADR 0023), with the `employee_id` claim (ADR 0023) and the role claim
  (ADR 0011: "the user id and role"). Lifetime waiting on GR-010.
- **Role** and **Caller**: as pass 1 and pass 3 defined them. With sign-in connected, the Caller's
  employee identity and role come from the token's claims instead of an explicit parameter
  (ADR 0014, ADR 0023) — nothing that consumes `Caller` changes.

### Invariants

1. **No invalid credential, no access (AC2.3).** A call with no cookie or an invalid token answers
   401 and returns no data.
2. **No information leak at sign-in (AC2.5).** A wrong password and an unknown email produce the
   same 401 and the same body.
3. **Role check on the server, before the data (AC2.4, AC2.6).** A role not allowed the route is
   refused with 403 before any query runs, on the server, identically with or without the browser.
4. **Passwords are never held in plain text (AC2.2, SRS-086).** The stored login is the hashed
   password, never the plain password.
5. **The token is unreadable by JavaScript (ADR 0023).** The cookie is HttpOnly and SameSite=Strict;
   the app holds no token.

### Story Coverage (pass 4, story 002)

| Criterion | `Blocked:` marker in the story | Closed by | Covered by | Status |
|---|---|---|---|---|
| AC2.1 sign in, server knows the role | `SRS OQ-06` | **ADR 0014** (sign-in connected, email identifier); route and cookie by **ADR 0023** | `POST /auth/login`, Credential, Token | Modelled |
| AC2.2 password not held in plain text | `SRS OQ-06` | **ADR 0014** (password policy ratified; hashing algorithm still GR-010 remainder) | Credential, Invariant 4 | Modelled; hashing algorithm waiting on GR-010 |
| AC2.3 no credential → 401, no data | — | ADR 0018 | 401 rule, Invariant 1 | Modelled |
| AC2.4 role not allowed → refused before the data | `SRS OQ-25` | **ADR 0013** (role-to-action matrix); 403 by **ADR 0018** | Role-to-action matrix, Invariant 3 | Modelled |
| AC2.5 wrong password does not reveal whether the identifier exists | — | ADR 0023 | 401 rule, Invariant 2 | Modelled |
| AC2.6 role check on the server, not only in the browser | — | ADR 0013, ADR 0014, ADR 0023 | Invariant 3 | Modelled |

**Blocked on:** GR-010 remainder (lockout duration, hashing algorithm name, token lifetime). The
story's `Blocked:` markers on AC2.1, AC2.2 and AC2.4 are closed by the ADRs named above; the story
file itself is not edited here.

## Pass 4 is the last pass

All four stories of bolt 001 are modelled. The open values carried forward are GR-010 (in part),
GR-054 (column design), GR-079 (paging), GR-024 (which 2 salespeople are senior), GR-063's remaining
parts (customer extras), and the role claim's key name (design stage).

