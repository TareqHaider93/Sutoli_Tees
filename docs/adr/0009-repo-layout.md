# ADR 0009 — Repository layout

**Status:** Proposed — awaiting human ruling

**Read when:** creating the first folder of the application, writing `SUBMISSION.md`, or deciding where the Dockerfile and the compose file sit.

## Context

The module rules allow two shapes for the repository: one application at the repo root, or several applications each in
its own folder. The system here needs at least a back end, a front end, a database and a worker, so both shapes are
reachable. The shape is not decided, and the brief says nothing about it.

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

## The two shapes

**Shape A — one app at the repo root.** One permitted stack name in `SUBMISSION.md` under `stack`. A single application
at the root; the front end, the worker and the UI tests live inside it or beside it as that stack allows.

**Shape B — several apps, each in its own folder.** One line per folder in `SUBMISSION.md` under `parts`, each line
carrying a `path` and a `stack`, for example `- { path: api, stack: <name> }`. The worked example in the paper is an
API in `api/`, a web app in `web/`, and UI tests in `e2e/`.

## Decision

**Not decided. The team has not chosen a shape.**

This record recommends neither shape. Both are permitted by the module rules.

## What the choice determines

The shape decides the `SUBMISSION.md` YAML block, and the two are mutually exclusive:

- Shape A writes `stack: <one permitted name>` and no `parts` key.
- Shape B writes `parts:` with one line per folder, and no `stack` key.

It also decides:

- Where the Dockerfile and the compose file sit, and therefore where the `.dockerignore` beside each Dockerfile goes
  (§Build item 5, item 12).
- Whether the test command is `make install` and `make test` at the repo root, or each part's own command in its own
  folder (§Test item 5).
- Where the UI test folder lives, which must be listed as a part if it is separate (§Test item 4).
- Where the migrations, the seed data and the worker live, and whether the worker is its own part or part of the back
  end.
- The relative path of the OpenAPI file, which must stay at most four folders deep from the repo root (§Build item 1).
- The paths the deployment plan names for the images (§Deploy item 1).

## Consequences

- Until a human rules, `SUBMISSION.md` cannot be filled in, and the ADRs 0001 to 0007 stand on their own because none of
  them depends on the layout.
- The business documents in `aidlc-docs/` are unaffected by the shape: the checker reads them there regardless.
- Recorded in the SRS as OQ-04.

## Left open

The shape itself, and — dependent on it — the number of parts and their folder names. The folder names in the paper's
worked example (`api`, `web`, `e2e`) are an illustration, not a requirement.
