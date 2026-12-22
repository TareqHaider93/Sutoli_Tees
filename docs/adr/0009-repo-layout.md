# ADR 0009 — Repository layout

**Status:** Decided

**Read when:** creating the first folder of the application, writing `SUBMISSION.md`, or deciding where the Dockerfile and the compose file sit.

**Decided on:** 2026-12-22, by a human ruling. This closes GR-004.

## Context

The module rules allow two shapes for the repository: one application at the repo root, or several applications each in
its own folder. The system here needs at least a back end, a front end, a database and a worker, so both shapes are
reachable. The brief says nothing about the shape.

## Source

- `instructions.md` §Before you start, item 3: "Use one app at the repo root, or several apps, each in its own folder.
  *For example: a Laravel API in api/ and a Vue app in web/.*"
- `instructions.md` §Hand in, item 2, field table: `stack` — "One app at the repo root: one permitted stack name";
  `parts` — "Several apps instead of stack: one line per folder"; `path` — "In a part: the folder from the repo root,
  or . for the root".
- `instructions.md` §Hand in, item 3: "Use `stack` for one app at the repo root, or `parts` for apps in folders."
- `instructions.md` §Build, item 5: "The Dockerfile and the compose file must build and start the back end, the front
  end, the database and any worker."
- `instructions.md` §Test, item 4: UI tests go "in their own folder, list it as a part in SUBMISSION.md".
- `instructions.md` §Test, item 5: the checker runs `make install` and `make test` if a Makefile at the repo root has a
  test target, otherwise the stack's own command in each part's folder.
- `instructions.md` §Build, item 1: the OpenAPI file must be "at most four folders deep".

## The two shapes

**Shape A — one app at the repo root.** One permitted stack name in `SUBMISSION.md` under `stack`. A single application
at the root; the front end, the worker and the UI tests live inside it or beside it as that stack allows.

**Shape B — several apps, each in its own folder.** One line per folder in `SUBMISSION.md` under `parts`, each line
carrying a `path` and a `stack`, for example `- { path: api, stack: <name> }`.

## Decision

**Shape B — several apps, each in its own folder.** The three parts are:

| Part | Path | Stack |
|---|---|---|
| The back end, the database access and the per-minute worker | `src/api` | `dotnet` |
| The front end | `src/web` | `angular` |
| The browser UI tests | `e2e` | `playwright` |

The two test projects live beside the API inside `src/tests/`, not as separate parts — they are the same stack as the
back end and the checker runs them with the same command.

### Why Shape B

- **The front end is a different stack from the back end.** A `dotnet` app and an `angular` app cannot be one
  application at the repo root. Shape A is therefore unavailable on the stack ruled in [ADR 0008](0008-stack-and-database.md),
  not merely less convenient.
- **§Test item 4 requires the UI tests in their own folder, listed as a part.** `e2e/` is that folder.
- **§Build item 5 requires one command to start the back end, the front end, the database and the worker.** Compose
  does that across parts; a single root application would still need the front end built and served separately.
- **`parts` is the shape the paper's own worked example uses** — an API in one folder, a web app in another, UI tests
  in a third.

### Why `src/` holds the two .NET projects

The .NET solution is `SutoliTees.slnx` at the repo root. `src/api/` and `src/tests/` sit under it because a future
part would sit at `src/<name>/`, and because the `parts` list names a folder per app. The API part's `path` is
`src/api`, which is what `SUBMISSION.md` carries.

## What the choice determines

| Item | Now |
|---|---|
| The `SUBMISSION.md` YAML block | `parts:` with three lines, and no `stack` key — the two are mutually exclusive |
| The Dockerfile and the compose file | One `Dockerfile` at the repo root with four stages (`build`, `test`, `runtime`, `web`), one `docker-compose.yml` beside it, and one `.dockerignore` beside the Dockerfile (§Build item 5, item 12) |
| The test command | `make install` and `make test` at the repo root — a `Makefile` at the root has a `test` target, so the checker uses it rather than each part's own command (§Test item 5) |
| The UI test folder | `e2e/`, listed as its own part (§Test item 4) |
| The migrations, the seed data and the worker | Inside `src/api` — the worker is an in-process `BackgroundService`, so it is part of the back end, not a part of its own |
| The OpenAPI file's relative path | `docs/api/openapi.yaml` — three folders deep, inside the four-folder limit (§Build item 1) |
| The deployment plan's image paths | `src/api` for the API image, `src/web` for the front-end image (§Deploy item 1) |

## Consequences

- The business documents in `aidlc-docs/` are unaffected by the shape: the checker reads them there regardless.
- A developer working only on the front end never has to restore or build the .NET solution, and vice versa.
- `make test` must run every part's tests, because §Test item 6 requires one command to run every test before each
  push. A part's own test command is not enough.
- The pre-commit hook has to lint two stacks — `dotnet format` for the API, `npm run lint` for the front end — and
  must not be skipped for either.

## Left open

- **GR-008** — whether the per-minute worker is its own container or a process inside the back-end container. This
  record puts it inside the back end, which §Build item 5 permits ("any worker"). If a later ruling makes it its own
  service, it becomes a fourth compose service and possibly a fourth part.
- **GR-084** — where the checker reads the business documents. §Plan before code item 2's example names
  `aidlc-docs/inception/requirements/brd.md`; the actual file is `aidlc-docs/brd.md`. This record does not move any
  business document.
