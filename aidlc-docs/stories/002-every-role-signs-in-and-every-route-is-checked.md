# Every role signs in and every route is checked on the server

BMAD agent: PO

**Story 2.** As an employee of any role, I want to sign in with my own login and be allowed only my own actions, so that nobody can reach another person's records by guessing a route.

**Epic.** E01 · **Slice.** V1 · **Requirements.** BR-5, MR-3, SRS-035, SRS-085, SRS-086, SRS-087

## Acceptance criteria

- **AC2.1** — Given an employee record with a login exists, when that person submits their credentials, then they are signed in and the server knows their role. `Blocked: SRS OQ-06` — the authentication mechanism and the shape of the session or token are not stated.
- **AC2.2** — Given an employee record exists, when the stored login is read from the store, then the password is not held in plain text. `Blocked: SRS OQ-06` — the hashing algorithm and the password policy are not stated.
- **AC2.3** — Given a caller is not signed in, when they call any route, then the server answers 401 and no data is returned.
- **AC2.4** — Given a signed-in person calls a route their role does not allow, when the server checks the route, then the request is refused without reaching the data. `Blocked: SRS OQ-25` — which actions each of the four roles may take is not enumerated anywhere, and the status code for a signed-in caller whose role is not allowed follows from that matrix.
- **AC2.5** — Given a sign-in attempt with a wrong password, when the server answers, then the answer does not reveal whether the login identifier exists.
- **AC2.6** — Given a signed-in person calls a route, when the request is processed, then the role check runs on the server and not only in the browser, so the same call made without the browser is refused identically.

## Proven by

- **QA-07** — AC2.1
- **QA-08** — AC2.2
- **QA-09** — AC2.3
- **QA-10** — AC2.4
- **QA-11** — AC2.5
- **QA-12** — AC2.6
