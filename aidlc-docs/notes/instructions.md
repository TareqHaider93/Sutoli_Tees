---
title: "HR and CRM module · Instructions for every project"
description: "The trainer's module ruleset for the HR/CRM project: how to plan, build, test, deploy, present and hand in. Read this before any work on Sutoli_Tees."
template: document
ingested: 2026-12-22
source: "../../instructions.md"
---

# HR and CRM module · Instructions for every project

## Summary

The module's standing instructions for every HR and CRM project, in nine sections: *Before you start*, *Plan before code*, *Build*, *Every HR and CRM project*, *Test*, *Deploy*, *Code and Git*, *Present*, *Hand in*. No author and no date are stated in the document. It binds its reader to a fixed method: start with AWS AI-DLC, plan with BMAD agents, write the business documents to fixed paths, build and test to fixed rules, then hand in a public repo by a deadline. The document closes with a "Before you send it" checklist (§Hand in) listing what must be true at submission.

This document names no project. `project-2-sutoli-tees.md` — the Sutoli_Tees brief — says "Follow instructions.md for everything about how to plan, build, test, deploy, present and hand in."

## Key points

**Before you start (§Before you start, items 1–6).** Read the whole paper once, then build one project only — the one the trainer gave you. Each team has three or four people. Create a public GitHub repo from the starter folder and keep it public until the results are out. Pick the stack from the permitted stack names in the SUBMISSION.md sample under *Hand in*, using one app at the repo root or several apps, each in its own folder. Nothing exists yet — build the whole system from scratch; there is no old system to connect to or move data from. Start the project with AWS AI-DLC, before any document or code, pointing the AI assistant at `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md` (the starter has it; never edit the rules) and beginning with "Using AI-DLC, ...". AI-DLC runs the stages and their approval gates; BMAD agents write the business documents inside its requirement and story stages. Answer every AI-DLC question in its `[Answer]:` line, and keep `aidlc-docs/aidlc-state.md` and `audit.md` current from the first prompt.

**Planning order (§Plan before code, item 1).** With BMAD agents, turn the brief into documents in this order: requirements, BRD, PRD, SRS, personas, epics, user stories with acceptance criteria, QA checkpoints. The document gives a worked example: need — "an open order always has an owner at work"; story — "as the owner, I want a sick salesperson's orders moved, so that no school waits"; AC — "given A on approved leave with 2 open orders, when the leave is approved, then both move to B, who is checked in"; QA — "B owns 2, A owns 0".

**Where the documents live (§Plan before code, item 2).** Keep the BRD, PRD, SRS, personas, epics, user stories and QA checkpoints in `.md` files *and* in Excel files in `aidlc-docs/`. The starter already has each `.md` file in its place — fill them in and keep their names and folders, because the checker reads them there. Example paths: `aidlc-docs/inception/requirements/brd.md` and `aidlc-docs/brd.xlsx`; at least 8 stories, each with a Given / When / Then criterion.

**Traceability (§Plan before code, item 3).** Every business need traces through to a test, and the SRS shows the chain: business need → feature → requirement → story → acceptance criterion → test.

**Agent attribution (§Plan before code, item 4).** Commit BMAD's `_bmad/` folder. Each business document (requirements to stories) carries the line `BMAD agent:` and the agent's name. Leave no `<...>` template line — a blank answer counts as missing. Example: `BMAD agent: Analyst`.

**Diagrams (§Plan before code, item 5).** Put these diagrams in `inception/application-design/`, as Mermaid blocks or images: the architecture diagram with back end and front end; the ERD; a request-flow sequence diagram for the project's key rule, from the user's click to the database and the notification. Example: a Mermaid `sequenceDiagram: browser → API → service → database → notification`. **Code starts after the plan and design are approved.**

**Where you decide (§Plan before code, item 6).** Where the paper says "You decide", choose, then write the choice and the reason in the SRS.

**Build (§Build, items 1–12).** A back end (node, dotnet, php, go, rust, python, java, kotlin) exposes a REST API and commits its OpenAPI file, named openapi, swagger or api-docs (`.yaml`, `.yml` or `.json`), at most four folders deep — example `docs/api/openapi.yaml`, matching every endpoint the code has. Serve the API docs from the running app, and commit a Postman collection with one environment file each for local, staging and production, using variables for the base URL and the tokens, with no real secret in them, all explained in the README — example `docs/api/postman/collection.json` and `docs/api/postman/local.postman_environment.json`. Use any database the stack supports well, and write why in the SRS. Create the schema with migrations and load invented seed data so the app can be tried at once — example: after the first start there is an owner, a manager, two staff, five customers and three open orders. Start it with one command: `docker compose up`; the Dockerfile and the compose file must build and start the back end, the front end, the database and any worker. Commit `.env.example` with every setting; never commit `.env`, a password, a key or a token, and old commits are scanned too. Sign-in for every role: passwords hashed, each role allowed only its own actions, every route checked on the server — example: a salesperson calling the owner's override endpoint gets 403. Check every input on the server and answer with a clear error: 422 naming the bad fields, or 401, 403, 404 or 409 — never a crash or a stack trace; example: no event date → 422 naming `event_date`. Lists that can grow are paged and can be sorted or filtered as the brief asks — example `GET /leads?page=2&stage=quotation&owner=me`. Store times in UTC and show them in the company's time zone. Logs never hold passwords, tokens or personal data; key changes (who moved an order, who overrode a warning) are kept in a history. Keep the starter's `.gitignore`: it must cover `.env` and every AI tool folder; put a `.dockerignore` beside each Dockerfile covering `.git` and `.env`.

**Domain rules that hold in every project (§Every HR and CRM project, items 1–7).** Count working days only: Friday and Saturday are the weekend. Judge dates and deadlines in Dhaka time (UTC+6). Each user sees only their own records, and a manager only their team's; anyone else's answer 404. Names, letters and searches work in Bangla as well as English, from saving to printing. Only approved leave counts; leave that is pending, refused or cancelled never makes a person absent. Every open lead or order has one owner and a next follow-up date; a lost one has a reason. Money is in taka (BDT) and shown with its sign.

**Test (§Test, items 1–10).** Every acceptance criterion and edge case has at least one test, named after it — example: *moves open orders to a checked-in colleague when leave is approved*. Unit tests cover each business rule in the code, away from the database and the network. API tests call each endpoint once with good input and once with bad, checking status code and body — example: create a lead → 201; again with no customer → 422 naming customer; as another salesperson → 404. UI tests run the main flows in a real browser; put them in their own folder, list it as a part in SUBMISSION.md, and let their config start the app they test — example part: `{ path: e2e, stack: playwright }`. **The checker runs your tests on a fresh clone:** `make install` and `make test` if a Makefile at the repo root has a test target (the starter has `Makefile.example`); otherwise the stack's own command in each part's folder — example: `npm test -- --coverage`, `pytest --cov`, `vendor/bin/phpunit`, `dotnet test`, `go test ./...`, `npx playwright test`. The QA checkpoints become the regression suite: that one command runs every test, before each push; every bug fixed gets a test that would have caught it. Keep tests in their own folders, with their config, fixtures and test data committed — example: `tests/unit`, `tests/api` and `e2e/`. The test command writes a coverage report for each part; before hand-in, every test passes and the linter reports no errors — example: API 80%, web 65%. QA by hand is written in `aidlc-docs/construction/qa/`: `test-plan.md` (scope, approach, entry and exit criteria); test cases for each acceptance criterion and edge case; exploratory testing and role-based access testing; each bug with severity, steps to reproduce and status; and `qa-signoff.md` at the end. User acceptance testing is in `aidlc-docs/construction/qa/uat.md`: the owner's scenarios, written in the owner's words, with the result of each.

**Deploy (§Deploy, item 1).** Write `aidlc-docs/operations/deployment-plan.md`, covering the environments and the server; the Docker images and where they are stored; settings and secrets; the first data to load at go-live; a CI pipeline that runs the linter and the tests on every push; release and rollback steps; backup and restore; monitoring and logs; training the users and support after go-live. Example: a GitHub Actions workflow in `.github/workflows/ci.yml` that runs `make test`.

**Code and Git (§Code and Git, items 1–8).** Use AI to help, and read every line before you commit — you must be able to explain it; no AI tool as co-author. Commit in small steps, each message starting with its type: feat, fix, refactor, docs, test or chore — example `feat: move open orders when leave is approved`. Keep the code plain: short functions, one shared piece instead of copies, no dead code or debug lines, comments only for why — example: each function's complexity 15 or less, under 5% of the code duplicated. Never switch off a linter rule to hide a warning; fix the code. Never commit an AI tool folder, its skills or its settings; never copy another team's repo or documents. Screens look made for the job: real labels, one style, readable on a phone, usable with the keyboard; no filler text, random gradients or emoji for icons. Use packages with no known high or critical security holes, and keep the lock file committed — example: update the library the scan marks CRITICAL. Write no documents beyond the ones this paper lists — example: no extra NOTES.md, SUMMARY.md or CHANGES.md.

**Present (§Present, items 1–3).** Present in 20 minutes, with the slides in `presentation/` as a PDF. The slides sum up the whole project: the problem; the BRD, PRD and SRS in brief; the architecture and the request flow; the stories and their acceptance criteria; the test, coverage, QA and UAT results; the security; the deployment plan. Then a live demo: start the app from a fresh clone by following the README, then replay the brief's story and its edge cases.

**Submission (§Hand in, items 1–6).** README.md has at least 150 words and three headings — Setup, Usage (or Run) and Test — each with its exact commands; it also names the seeded users per role and where the API docs and the Postman files are, and it must work exactly as written on a clean machine. Fill in SUBMISSION.md at the root of the repo, beside README.md (the starter has it), replacing every `<...>`. The document gives a field table:

| Field | What to write | Example |
|---|---|---|
| name | Your team's name, as it should appear on the scoreboard | Team One |
| repo | owner/name of your public repo, or its github.com link | team-1/boipara-books |
| project | project-1, project-2 or project-3: the one your trainer gave you | project-1 |
| track | code | code |
| stack | One app at the repo root: one permitted stack name | node |
| parts | Several apps instead of stack: one line per folder | - { path: api, stack: laravel } |
| path | In a part: the folder from the repo root, or . for the root | api |
| ref | Optional: a branch or tag, if not the default branch | submission |
| install / test | Optional: your own commands; they replace the Makefile and the stack's commands | test: cd api && npm run test:coverage |

Keep two spaces of indentation in the YAML block. Use `stack` for one app at the repo root, or `parts` for apps in folders. The permitted stack names are listed in full in the SUBMISSION.md sample: back end — node (express, nestjs), dotnet (asp.net, c#), php (laravel, symfony), go, rust, python (django, flask, fastapi), java (spring-boot), kotlin; web — react (nextjs), vue (nuxt), angular, static (html); mobile — react-native (expo), flutter, android, ios (swift); QA automation — playwright, cypress. Back-end stacks must commit an OpenAPI document, for example `docs/api/openapi.yaml`. The sample YAML block reads:

```yaml
  - name: Team One
    repo: team-1/boipara-books
    project: project-1
    track: code
    parts:
      - { path: api, stack: laravel }
      - { path: web, stack: vue }
      - { path: e2e, stack: playwright }
```

Keep two spaces before "- name" in the YAML block: the trainer copies it into the learner list as it is. Tick the checklist, commit SUBMISSION.md, and send the repo link to your trainer. Only the last commit before the deadline is checked; a push after it is not read.

The document's own closing checklist, "Before you send it":

- [x] The repo is public and the last commit is before the deadline.
- [x] `_bmad/` is committed and every business document names its BMAD agent.
- [x] No `<...>` template line is left in `aidlc-docs/` or README.md.
- [x] README.md explains setup, usage and tests, and works as written.
- [x] The Postman collection, its environment files, the QA files, the deployment plan and the slides are committed.
- [x] Tests pass locally; no `.env` or secret is committed.

## Asks and obligations

**Deadlines.** "Only the last commit before the deadline is checked. A push after it is not read" (§Hand in, item 6). The deadline date is not stated in the document. "Keep it public until the results are out" (§Before you start, item 2) — the results date is not stated either.

**Do this first, before any document or code.** Start the project with AWS AI-DLC, pointing the assistant at `.aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md`, and begin with "Using AI-DLC, ..." (§Before you start, item 5).

**Answer every AI-DLC question** in its `[Answer]:` line, and keep `aidlc-docs/aidlc-state.md` and `audit.md` current from the first prompt (§Before you start, item 6).

**Never edit the AI-DLC rules** — the starter provides them and they are read, not modified (§Before you start, item 5).

**Do not write code before the plan and design are approved** (§Plan before code, item 5, closing sentence).

**Leave no `<...>` template line** in `aidlc-docs/` or README.md; a blank answer counts as missing (§Plan before code, item 4).

**Commit BMAD's `_bmad/` folder**, and each business document from requirements to stories carries a `BMAD agent:` line with the agent's name (§Plan before code, item 4; repeated in the closing checklist).

**Keep the starter's file names and folders** for the `.md` and Excel business documents — the checker reads them there (§Plan before code, item 2).

**Never commit** `.env`, a password, a key or a token; old commits are scanned too (§Build, item 6).

**Never commit an AI tool folder, its skills or its settings**, and never copy another team's repo or documents (§Code and Git, item 5). Note that §Plan before code item 4 separately requires BMAD's `_bmad/` folder to be committed, and the closing checklist requires `_bmad/` committed — the document states both rules without reconciling them.

**Never name an AI tool as commit co-author**, and read every line before committing (§Code and Git, item 1).

**Never switch off a linter rule to hide a warning** (§Code and Git, item 4).

**Write no documents beyond the ones this paper lists** (§Code and Git, item 8).

**Before hand-in:** every test passes and the linter reports no errors; the test command writes a coverage report per part (§Test, item 8).

**At submission:** tick the checklist, commit SUBMISSION.md, send the repo link to the trainer (§Hand in, item 5).

## Terms

- **Working days** — counted excluding Friday and Saturday, which are the weekend (§Every HR and CRM project, item 1).
- **Dhaka time (UTC+6)** — the zone in which dates and deadlines are judged (§Every HR and CRM project, item 2).
- **Approved leave** — the only leave that makes a person absent; pending, refused or cancelled leave does not (§Every HR and CRM project, item 5).
- **Part** — one app in its own folder, listed in the SUBMISSION.md YAML `parts` block (§Hand in, item 2).
- **Stack** — the permitted back-end, web, mobile or QA-automation name from the short list (§Before you start, item 3; §Hand in, item 2).
- **AI-DLC** — AWS AI-Driven Development Lifecycle; runs the stages and their approval gates, and BMAD agents write the business documents inside its requirement and story stages (§Before you start, item 5).
- **BMAD agent** — the agent named in the `BMAD agent:` line on each business document (§Plan before code, item 4).
- **QA checkpoints** — the output of the planning order that later becomes the regression suite (§Plan before code, item 1; §Test, item 6).
- **Given / When / Then** — the form of an acceptance criterion; at least 8 stories, each with one (§Plan before code, item 2).

## Unclear in the source

- The deadline date and the "results are out" date are referred to but never given.
- The starter folder's actual contents are never listed in full; the document names `Makefile.example`, `SUBMISSION.md`, the `.md` business documents, `.gitignore` and the AI-DLC rules file, but says nothing about the Excel files' exact names beyond `aidlc-docs/brd.xlsx`.
- `SUBMISSION-FORMAT.md` is referenced as holding "every other accepted spelling" of the stack names, but is not included, and the full list of accepted alternative spellings is therefore unknown.
- No author, version or revision date for the module instructions is stated.
