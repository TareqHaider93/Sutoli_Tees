# ADR 0014 — Sign-in is connected

**Status:** Decided

**Read when:** adding an endpoint, writing a route check, writing an API test, changing the sign-in screen, or
touching `Program.cs`'s pipeline.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-011**. **Supersedes
[ADR 0011](0011-auth-deferred.md).**

## Context

[ADR 0011](0011-auth-deferred.md) deferred the sign-in *wiring* so four developers could build every endpoint in
parallel, and recorded that the connecting commit lands "when GR-010, GR-011 and GR-012 are answered".

Two of the three are now answered: **GR-011** (the login identifier) by this record, and **GR-012** (the role-to-action
matrix) by [ADR 0013](0013-role-to-action-matrix.md). **GR-010** is answered in part — see below.

The deferral has also run out of road for a second reason. The committed front end sends **no caller identity at all**:
no interceptor, no header, no cookie. `GET /targets/me` cannot know who "me" is, and no scope filter can be written,
so every endpoint that needs to know whose records to return is blocked behind the deferral.

## Source

- `instructions.md` §Build item 7: "Sign-in for every role: passwords stored hashed, each role allowed only its own
  actions, and every route checked on the server."
- `instructions.md` §Build item 8: valid errors are 422, 401, 403, 404, 409.
- Brief requirement 5: "Employees, with their role, seniority and login."
- `src/api/SutoliTees/Program.cs`: the Identity registration, the JWT bearer scheme and the pipeline, with
  `UseAuthentication` and `UseAuthorization` deliberately not called.
- `src/api/SutoliTees/Auth/JwtOptions.cs`, `JwtTokenService.cs`, `Roles.cs`, `TokenClaims.cs`: committed, unused by
  any route.

## Decision

**The deferral ends. Sign-in is connected.**

### The login identifier is an email address

**GR-011 — the login identifier is the employee's email address, unique across employees.** ASP.NET Core Identity
already sets `RequireUniqueEmail = true` in `Program.cs`, so this needs no new column and no new uniqueness rule.

Rejected: a separate username, which would need its own unique column and a rule for what a valid handle is, and which
the brief gives no basis for.

### The password policy already in `Program.cs` is ratified

**GR-010, in part — the password policy and the failed-attempt count already committed are ruled.** They are:

| Setting | Value | Where it is today |
|---|---|---|
| Minimum length | 10 | `Program.cs` |
| Upper case required | yes | `Program.cs` |
| Lower case required | yes | `Program.cs` |
| Digit required | yes | `Program.cs` |
| Non-alphanumeric required | yes | `Program.cs` |
| Unique email | yes | `Program.cs` |
| Failed attempts before lockout | 5 | `Program.cs` |
| Confirmed account required | no | `Program.cs` |

`Program.cs` carries a comment saying these are GR-010 and await a ruling. **That comment is now wrong and must go**
in the connecting commit.

### The scheme stays JWT bearer

Ruled by ADR 0011 on 2026-12-22 and unchanged. `instructions.md` §Hand in item 3 permits it and §Build item 7 is
satisfied by a bearer token carrying the user id and role.

## Consequences

- **`Program.cs` changes shape.** `app.UseAuthentication()` and `app.UseAuthorization()` are called, and every business
  route carries a check from [ADR 0013](0013-role-to-action-matrix.md)'s matrix.
- **Every explicit caller-identity parameter is replaced by a token claim.** ADR 0011 told developers to take the
  caller from a parameter and say so in a comment; those parameters and comments are removed in the connecting commit.
- **The 401 path returns to the API tests.** ADR 0011 recorded that the unauthenticated call was dropped while every
  route was open; the connecting commit adds it back, per §Test item 3.
- **`scripts/guard-scope.mjs` rule 6 is now wrong.** It refuses `UseAuthentication()`, `UseAuthorization()`,
  `.RequireAuthorization()`, `[Authorize]` and `MapSignInEndpoints` because ADR 0011 deferred them. **This record
  reverses that ruling, so rule 6 must be changed at its source — in a commit of its own, with a `--selftest` case.**
  It must not be given an exception or a path exclusion.
- **`docs/guard-rails.md` row 6 must change with it**, for the same reason and in the same commit.
- **§Build item 7 becomes satisfiable.** It was unsatisfied for the whole deferral and recorded as such.

## Left open

- **The sign-in route's path is not ruled.** ADR 0011 named the method `MapSignInEndpoints()` and no path.
  `guard-scope.mjs` rule 2 refuses any route the brief does not name, and the brief names no sign-in endpoint — so
  **the connecting commit cannot land until a human names the path**, or rules that the sign-in route is
  infrastructure like `/health`. This record does not choose either.
- **How the browser holds and sends the credential.** ADR 0011 and unit 006's brief both state that no JavaScript
  handles a token, and the deployment is single-origin nginx with no CORS. A bearer token held in JavaScript
  contradicts that; a cookie would satisfy it. **No source states which.** This is a new question created by
  connecting sign-in, and it has no gap row yet.
- **GR-010, the rest** — the lockout *duration*, the hashing algorithm's name, and the token lifetime. `JwtOptions`
  carries a 60-minute default and `Program.cs` carries Identity's own hasher, but no ruling names either. The
  committed defaults apply; they are not ruled values.
- **GR-013, GR-014** — closed by [ADR 0012](0012-ownership-scope-owner-and-team.md) the same day.
