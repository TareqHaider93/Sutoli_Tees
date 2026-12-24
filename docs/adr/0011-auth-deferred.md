# ADR 0011 — Sign-in is set up but not connected

**Status:** Superseded by [ADR 0014](0014-sign-in-connected.md)

**Read when:** adding an endpoint, writing an API test, or wiring the sign-in flow.

**Decided on:** 2026-12-22, by a human ruling. This does not close GR-010 or GR-011; it records why they are not yet
blocking.

## Context

`instructions.md` §Build item 7 requires sign-in for every role: passwords stored hashed, each role allowed only its own
actions, and every route checked on the server. The brief names four roles — `owner`, `sales manager`, `salesperson`,
`operator` — and requirement 5 puts the login on the employee record.

The team has to build the whole system against a deadline, and four people are working in parallel. The sign-in
mechanism has three open questions behind it (GR-010 the mechanism and hashing, GR-011 the login identifier, GR-012 the
role-to-action matrix), and a route check cannot be written before the role matrix exists. Wiring authentication first
would therefore block every endpoint behind questions nobody has answered yet.

## Source

- `instructions.md` §Build item 7: "Sign-in for every role: passwords stored hashed, each role allowed only its own
  actions, and every route checked on the server."
- `instructions.md` §Build item 8: valid errors are 422, 401, 403, 404, 409.
- Brief, tech specs, roles: "owner, sales manager, salesperson, operator".
- Brief requirement 5: "Employees, with their role, seniority and login."
- [ADR 0003](0003-ownership-scope-and-404.md): each user sees only their own records; a manager only their team's;
  anyone else's answer 404.

## Decision

**The authentication *setup* is committed now. The authentication *wiring* is not. Every route is open until a later
commit connects it.**

### What lands now

| Lands | Where |
|---|---|
| The Identity and JWT bearer packages | `src/api/SutoliTees/SutoliTees.csproj` |
| `JwtOptions`, `JwtTokenService`, `Roles`, `TokenClaims` | `src/api/SutoliTees/Auth/` |
| The `Jwt__Key`, `Jwt__AccessTokenMinutes` settings | `.env.example` and the compose environment |
| `ApplicationUser` and `ApplicationRole` on the `DbContext` | `src/api/SutoliTees/Data/` |
| The identity tables in the migrations | `src/api/SutoliTees/Data/Migrations/` |
| This record | `docs/adr/0011-auth-deferred.md` |

### What does not land now

| Does not land | Consequence |
|---|---|
| `app.UseAuthentication()` and `app.UseAuthorization()` | The pipeline does not authenticate |
| `MapSignInEndpoints()` — no `POST /auth/login` | There is no way to obtain a token |
| `[Authorize]` or `.RequireAuthorization()` on any route | **Every route answers without a token** |
| The role-to-action checks | No route knows who is calling |

**The scheme is JWT bearer tokens**, ruled by a human on 2026-12-22. `instructions.md` §Hand in item 3 permits it and
§Build item 7 is satisfied by a bearer token carrying the user id and role. Note what the reason is *not*: the sibling
project `FleetManagement` chose bearer tokens because a mobile API must hold a token. This project has no mobile API.

## Consequences

- **All four developers can build every endpoint without waiting on GR-010, GR-011 or GR-012.** This is the point of
  the deferral.
- **No developer may rely on a caller identity.** An endpoint that needs "whose records" must take that identity from
  an explicit parameter for now, not from a token claim, and must say so in a comment. The moment auth connects, those
  parameters are replaced by claims.
- **API tests assert the status code and the body, not the 401 path.** §Test item 3 requires a good-input call and a
  bad-input call per endpoint; the unauthenticated call is added back in the commit that connects auth.
- **This is a deliberate, temporary state and it must be visible.** The banner at the top of `AGENTS.md` and the
  "Known pitfalls" entry both name it, so nobody mistakes an open route for a finished one.
- **The hand-in cannot happen in this state.** §Build item 7 is unsatisfied until auth connects. The checklist item
  is not ticked, and `SUBMISSION.md` is not written until it is.
- **The open questions stay open.** GR-010 (the mechanism's details, the password policy, the lockout rule), GR-011
  (the login identifier) and GR-012 (which actions each role may take) are all still unanswered. This record defers the
  wiring; it does not answer them.

## The commit that connects auth

One commit, in this order, when GR-010, GR-011 and GR-012 are answered:

1. Add `UseAuthentication()` and `UseAuthorization()` to the pipeline.
2. Add `MapSignInEndpoints()` — the login endpoint that issues the token.
3. Replace every explicit caller-identity parameter with the token's claims.
4. Add the role check to every route, from the answered role-to-action matrix.
5. Add the `401` and `403` cases to the API tests, and the seeded users per role to the README.
6. Delete this record's "What does not land now" table, or mark this ADR `Superseded` by the ADR that records the
   connected scheme.

## Left open

- **GR-010** — the authentication mechanism's details: the password policy, the lockout rule, the token lifetime. The
  scheme is ruled; these are not.
- **GR-011** — the login identifier: an email address, a username or something else. The seed data, the sign-in screen
  and the README's seeded-users list all depend on it.
- **GR-012** — which actions each of the four roles may take. Every route check depends on it.
- **GR-013, GR-014, GR-015** — whether the owner is inside the ownership scope, what defines a manager's team, and
  whether an out-of-scope record answers 404 or 403. [ADR 0003](0003-ownership-scope-and-404.md) decides 404; the rest
  are open.
