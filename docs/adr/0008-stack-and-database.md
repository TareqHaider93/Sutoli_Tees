# ADR 0008 — Stack and database

**Status:** Proposed — awaiting human ruling

**Read when:** choosing the back end, the front end or the database; writing `SUBMISSION.md`; or deciding where the OpenAPI file, the migrations and the worker live.

## Context

The brief states no stack. `instructions.md` requires the team to pick one from a permitted list before any code, and
requires the database choice and its reason to be written in the SRS. Nothing in the project has made that pick: there
is no decision record, no `SUBMISSION.md` answer, and no code.

This record exists so the choice is visible and its consequences are known, not to make it.

## Source

- `instructions.md` §Before you start, item 3: "Pick your stack from the permitted stack names in the SUBMISSION.md
  sample under Hand in."
- `instructions.md` §Hand in, item 2: the `stack` field — "One app at the repo root: one permitted stack name".
- `instructions.md` §Hand in, item 3: the permitted stack names table.
- `instructions.md` §Build, item 1: a back end exposes a REST API and commits its OpenAPI file.
- `instructions.md` §Build, item 3: "Use any database your stack supports well, and write why in the SRS."
- `instructions.md` §Hand in, item 3: "Back-end stacks must commit an OpenAPI document, for example
  `docs/api/openapi.yaml`."

## Permitted names

Only these names may be written in `SUBMISSION.md`. Every other accepted spelling is in `SUBMISSION-FORMAT.md`, which
is not present in this repository, so the full list of alternative spellings is unknown.

| Kind | Names |
|---|---|
| Back end | node (express, nestjs), dotnet (asp.net, c#), php (laravel, symfony), go, rust, python (django, flask, fastapi), java (spring-boot), kotlin |
| Web | react (nextjs), vue (nuxt), angular, static (html) |
| Mobile | react-native (expo), flutter, android, ios (swift) |
| QA automation | playwright, cypress |

Source: `instructions.md` §Hand in, item 3.

## Decision

**Not decided. The team has not chosen a back end, a front end, a QA automation tool or a database.**

This record recommends nothing. No permitted name is preferred over another here, and no database is named.

## What the choice unblocks

Until a human rules, none of the following can be written:

- The `stack` (or `parts`) line of the `SUBMISSION.md` YAML block.
- The OpenAPI file: its generator, its format and its path. The path must be at most four folders deep and the file must
  be named `openapi`, `swagger` or `api-docs` with extension `.yaml`, `.yml` or `.json` (§Build item 1).
- The database and the reason for it, which §Build item 3 requires **in the SRS** — SRS-078 is currently unsatisfied.
- The migration tool and the seed loader (§Build item 4).
- The Dockerfile, the compose file and the worker that `docker compose up` must build and start (§Build item 5).
- The test runner and the coverage command, and therefore the API 80% and web 65% coverage targets (§Test item 8).
- The UI test folder and its `parts` entry (§Test item 4).
- The linter and the complexity-15 / under-5%-duplication measurement (§Code and Git item 3).
- The `.env.example` settings list (§Build item 6).
- The password hashing algorithm, which depends on the stack's library (§Build item 7).

## Consequences

- SRS-078 stays unsatisfied until the database is ruled on; the SRS says so.
- Every stack-dependent clause in the SRS is written as a rule, not as an implementation, so it survives the choice.
- Recorded in the SRS as OQ-01 (back end), OQ-02 (database) and OQ-03 (front end).

## Left open

Everything above. This record is a placeholder for a human ruling, not a proposal with a preferred option.
