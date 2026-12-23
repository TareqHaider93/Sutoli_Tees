---
id: ddd-01-domain-model
bolt: 001-access-and-reference
intent: 001-sutoli-tees-crm-hr
stage: model
created: '2026-12-22T00:00:00Z'
updated: '2026-12-23T07:22:38Z'
---

# Domain model — bolt 001-access-and-reference

**Pass 1 of 4: story 001 only.** This pass models the employee record. Stories 003 (customer),
004 (scope and the 404 rule) and 002 (sign-in, deferred by ADR 0011) are each modelled in their own
later pass, and their sections below stay marked *later pass*.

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
- A password is never held in plain text: story 002, pass 4.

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

## Later passes

- **Pass 2, story 003**: the `Customer` entity (`name`), and the history read model. What the
  history holds is GR-063.
- **Pass 3, story 004**: the scope domain service, the shared not-found answer, and the team
  question (GR-013, GR-014, GR-015).
- **Pass 4, story 002**: credentials and sign-in, when the connecting commit of ADR 0011 lands.
