# ADR 0026 — Sign-out and the signed-in identity

**Status:** Decided

**Read when:** changing the sign-in routes, the shell's account area, `SessionService`, the 401 interceptor, or
`scripts/guard-scope.mjs` rule 2.

**Decided on:** 2026-12-24, **decided by the agent under user authorisation 2026-12-23** (urgent demo). The user
asked on 2026-12-24 for a sign-out control and for the shell to show who is signed in. Amends
[ADR 0023](0023-sign-in-route-and-cookie.md) §GR-090's "signing out clears the cookie … `POST /auth/logout` is not
added" and the "no `/me` route" note in `src/web/src/app/core/session/session.service.ts`.

## Context

The running app had no way to end a session and no way to see who was signed in: the shell showed a `Sign in` link
on every screen, signed in or not, and the session lived only in an in-memory signal that a reload threw away. A
demo therefore could not switch accounts, and after a reload the shell hid the nav items ADR 0013's matrix allows
the current role — the visibility guard read `null` and, by design, left the guard open while the server answered
401 or 403.

[ADR 0023](0023-sign-in-route-and-cookie.md) ruled that "signing out clears the cookie; `POST /auth/logout` is not
added — the cookie is cleared client-side by expiry and the server treats an absent cookie as no credential". That
is sound for a 60-minute token but it gives a user no control, and an HttpOnly cookie **cannot** be cleared from
JavaScript: only the server can expire it. The 2026-12-24 request overrides that part of the record.

## Source

- The user's instruction of 2026-12-24: "there is no logut option or anything regarding who is logged in make
  changes in the UI and backend if necessary".
- The user's standing authorisation of 2026-12-23: the agent decides the remaining blockers itself and records each
  decision as an ADR — never silently.
- `instructions.md` §Build item 7: "Sign-in for every role: passwords stored hashed, each role allowed only its own
  actions, and every route checked on the server."
- [ADR 0013](0013-role-to-action-matrix.md): the role-to-surface matrix the shell's visibility guard reads.
- [ADR 0014](0014-sign-in-connected.md), [ADR 0023](0023-sign-in-route-and-cookie.md): sign-in is connected; the
  JWT rides in an HttpOnly, SameSite=Strict cookie; no JavaScript reads a token.
- [ADR 0021](0021-the-api-surface-stage-transitions-and-language.md): the ten endpoints and `/health`; English UI.
- [ADR 0025](0025-demo-happy-path-and-web-aligned-shapes.md): the same agent-decided shape for a demo blocker.

## Decision

### `POST /auth/logout` — the server clears the cookie

**Sign-out is `POST /auth/logout`.** It is infrastructure like `/health` and `POST /auth/login`: anonymous, because
a caller with an expired cookie must still be able to clear it, and it **answers 204 whether or not anyone was
signed in** — a sign-out that fails when there was no session is not a sign-out.

The response deletes `sutoli_tees_auth` with `AuthCookie.Options(...)`, so the delete carries the same `HttpOnly`,
`SameSite=Strict`, `Secure` and `Path=/` flags the cookie was set with; a delete naming another path or another
SameSite leaves the original cookie in place. No token is revoked server-side: the JWT is stateless and expires by
itself, so clearing the cookie is what ends the session (ADR 0023's "the server treats an absent cookie as no
credential" still holds).

### `GET /auth/me` — who the cookie names

**The identity is `GET /auth/me`**, answering the same body `POST /auth/login` already returns:
`{ employeeId, name, role }` — **no token, no email, no password** (ADR 0023; SRS-096).

- It carries `.RequireAuthorization(RoutePolicies.AllRoles)`, because it is a read of a business fact about the
  caller and every business route is checked on the server (§Build item 7). No credential answers **401** with the
  same body as every other route.
- The token's `employee_id` claim names the employee and the **stored** record supplies the name and the role,
  exactly as sign-in does — the role never comes from the claim alone (ADR 0014, `CallerResolver`).

### The shell shows who is signed in and offers sign-out

- `AppComponent` calls `GET /auth/me` once at start-up, so a reload no longer forgets the caller. A 401 means
  nobody is signed in, which is the shell's ordinary state before sign-in: the shell forgets the caller and the
  `signInOn401Interceptor` does **not** redirect `/auth/me` to the sign-in screen.
- While signed in, the Account group shows `{{ name }}, {{ role }}` and a **Sign out** button; while not, it shows
  the `Sign in` link it showed before. `signOut()` calls `POST /auth/logout`, forgets the caller and navigates to
  `/app/sign-in`.
- The nav items the matrix denies are now hidden after a reload too, because the role is known again.

### Guard rule 2 gains both routes at source

`scripts/guard-scope.mjs` rule 2's `ALLOWED_ROUTES` gains `/auth/logout` → `POST` and `/auth/me` → `GET`, with two
`--selftest` cases (each refuses the wrong method and accepts the right one). Rule 6's infrastructure list gains
`/auth/logout`; `/auth/me` is a business route and is refused without a `.RequireAuthorization()`, with its own
self-test pair. No exception and no path exclusion is added.

## Options considered

- **Clear the cookie from JavaScript.** Impossible: the cookie is `HttpOnly`, which is the point of ADR 0023.
- **Expire the token server-side on sign-out.** The JWT is stateless; a revocation list is a new store and a new
  rule no source asks for. Clearing the cookie ends the session for the browser, which is what sign-out is.
- **Read the identity from a token in JavaScript.** Rejected by ADR 0023 — no JavaScript reads a token.
- **Keep the identity only in memory and show it only until the next reload.** That is the defect this record
  fixes: after a reload the shell could not say who was signed in.
- **A `signOut` route that requires a credential.** A caller whose 60-minute token has already expired would get a
  401 and could never clear the stale cookie.

## Consequences

- `docs/api/openapi.yaml` gains `/auth/logout` and `/auth/me`; it is regenerated with `make openapi`, never
  hand-edited, and `OpenApiDocumentTests` fails the build when the two differ.
- `docs/api/bruno/` gains a **Sign out** and a **Who am I** request in the `Auth` folder; the collection's own docs
  list the routes it covers.
- `README.md`, `AGENTS.md`, `docs/getting-started.md`, `docs/system-design.md`, `docs/run-full-flow.md` and
  `docs/guard-rails.md` row 2 no longer say there is no logout route.
- `SigningOutAndReadingTheCallerTests` proves the cookie is cleared, that the next call without it answers 401,
  that `/auth/me` answers the caller's identity for all four roles and nothing else, and that both routes answer
  401 identically without a credential.
- The e2e `sign-in.spec.ts` gains the shell's identity line and the sign-out round trip.

## Left open

- **GR-010 (in part)** — the token lifetime (the committed 60 minutes), the lockout duration and the hashing
  algorithm's name are unchanged; sign-out does not shorten the token's own lifetime.
- **GR-070** — the exact wording of the shell's identity line (`"Tareq Rahman, owner"`) and of the `Sign out` label
  is the bootstrap English label set, not a ruling on wording.
- **The notification read path** — still no route (GR-066; ADR 0021).
- **GR-080, GR-088** — unchanged and still open.
