# ADR 0023 — The sign-in route and the HttpOnly cookie

**Status:** Decided

**Read when:** wiring the sign-in endpoint, adding the Angular interceptor, changing `Program.cs`'s
authentication pipeline, or updating `scripts/guard-scope.mjs` rule 2.

**Decided on:** 2026-12-23, by a human ruling. Closes **GR-089** and **GR-090**. Amends
[ADR 0014](0014-sign-in-connected.md) and the "Left open" note of [ADR 0011](0011-auth-deferred.md).

**Amended on 2026-12-24 by [ADR 0026](0026-sign-out-and-the-signed-in-identity.md):** the bullet below that says
`POST /auth/logout` "is not added" is reversed — sign-out is `POST /auth/logout` and the identity is `GET /auth/me`.
Every other part of this record stands.

## Context

[ADR 0014](0014-sign-in-connected.md) ended the sign-in deferral but named no route path and no way for the
browser to hold the credential. Guard rule 2 refuses any route the brief does not name, and the brief names no
sign-in endpoint. Unit 006's brief states that no JavaScript handles a token; nginx is single-origin with no CORS,
so a cookie is both possible and consistent with that statement.

## Source

- `instructions.md` §Build item 7: "Sign-in for every role: passwords stored hashed, each role allowed only its
  own actions, and every route checked on the server."
- `instructions.md` §Build item 8: valid errors are 422, 401, 403, 404, 409.
- [ADR 0013](0013-role-to-action-matrix.md): the role-to-action matrix over the ten endpoints.
- [ADR 0014](0014-sign-in-connected.md): sign-in is connected; the login identifier is the email address.
- [ADR 0022](0022-the-seed-the-deployment-and-the-test-tooling.md): one Linux host with nginx, no CORS.
- Unit 006's brief: no JavaScript handles a token.

## Decision

### GR-089 — the sign-in route is `POST /auth/login`

**The sign-in route is `POST /auth/login`.** It is infrastructure like `/health`: it is not one of the brief's ten
business endpoints and carries no `/v1` prefix. `scripts/guard-scope.mjs` rule 2's `ALLOWED_ROUTES` gains
`/auth/login` → `POST`, in a commit of its own with a `--selftest` case, as a source change — not an exception.

The route accepts the employee's email address and password, verifies them against ASP.NET Core Identity, and
sets the cookie described below. A wrong password or unknown email answers **401** with the same body for both,
so the route does not reveal which emails exist.

### GR-090 — the JWT is set in an HttpOnly cookie

**The token is set as an HttpOnly, SameSite=Strict cookie on sign-in and sent by the browser automatically.**

- The cookie carries the JWT the committed `JwtTokenService` already issues; the JWT bearer scheme stays and the
  authentication handler is configured to read the token from the cookie.
- `HttpOnly` — no JavaScript reads the token. The Angular app sends no `Authorization` header and holds no token.
- `SameSite=Strict`, and `Secure` on the deployed host where nginx terminates TLS.
- Signing out clears the cookie; `POST /auth/logout` is not added — the cookie is cleared client-side by expiry
  and the server treats an absent cookie as no credential.

Rejected: `localStorage` (JavaScript reads the token) and an in-memory bearer token (JavaScript still sends it,
and the token is lost on every reload).

## Consequences

- `Program.cs` calls `app.UseAuthentication()` and `app.UseAuthorization()`; guard rule 6 begins refusing a
  business route with no `.RequireAuthorization()`. That happens in the connecting commit.
- `ALLOWED_ROUTES` gains `/auth/login` → `POST`. The self-test gains a case proving `/auth/login` is accepted and
  a business route without a check is refused.
- The Angular app has no token store; it relies on the cookie. Login is `POST /auth/login` with credentials, and
  the browser sends the cookie on every subsequent request.
- Every existing `X-Employee-Id` caller header is retired in favour of the token's `employee_id` claim
  ([ADR 0014](0014-sign-in-connected.md)).
- The unit and API tests that need a signed-in caller log in through `POST /auth/login` and carry the cookie.
- GR-010's token lifetime is still unstated; the token lifetime the committed `JwtTokenService` uses is not
  changed by this record.

## Left open

- **GR-010 (in part)** — the token lifetime and the refresh behaviour.
- **GR-080** — the submission deadline and the results date.
- **GR-088** — the OKR target bands.
- **GR-084, GR-085, GR-086** — see [ADR 0024](0024-deliverables-and-paths.md).
