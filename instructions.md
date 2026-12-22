# HR and CRM module · Instructions for every project

---

## Before you start

1. Read the whole paper once. Then build one project only, the one your trainer gave you. Each team has three or four people.
2. Create a public GitHub repo from the starter folder. Keep it public until the results are out.
3. Pick your stack from the permitted stack names in the SUBMISSION.md sample under Hand in. Use one app at the repo
   root, or several apps, each in its own folder.
   *For example: a Laravel API in api/ and a Vue app in web/.*
4. Nothing exists yet: build the whole system from scratch. There is no old system to connect to or move data from.
5. Start the project with AWS AI-DLC, before any document or code. Point your AI assistant at
   .aidlc/aidlc-rules/aws-aidlc-rules/core-workflow.md (the starter has it; never edit the rules) and begin with
   "Using AI-DLC, ...". AI-DLC runs the stages and their approval gates. BMAD agents write the business documents inside
   its requirement and story stages.
   *For example: Using AI-DLC, start the Boipara Books project from the brief in this paper.*
6. Answer every AI-DLC question in its \[Answer\]: line, and keep aidlc-docs/aidlc-state.md and audit.md current from
   the first prompt.

## Plan before code

1. With BMAD agents, turn the brief into documents, in this order:
   1. requirements
   2. BRD
   3. PRD
   4. SRS
   5. personas
   6. epics
   7. user stories with acceptance criteria
   8. QA checkpoints

   *For example: Need: an open order always has an owner at work. Story: as the owner, I want a sick salesperson's
   orders moved, so that no school waits. AC: given A on approved leave with 2 open orders, when the leave is approved,
   then both move to B, who is checked in. QA: B owns 2, A owns 0.*
2. Keep the BRD, PRD, SRS, personas, epics, user stories and QA checkpoints in .md files and in Excel files in
   aidlc-docs/. The starter already has each .md file in its place. Fill them in and keep their names and folders,
   because the checker reads them there.
   *For example: aidlc-docs/inception/requirements/brd.md and aidlc-docs/brd.xlsx; at least 8 stories, each with a
   Given / When / Then criterion.*
3. Every business need traces through to a test, and the SRS shows the chain:
   business need → feature → requirement → story → acceptance criterion → test.
4. Commit BMAD's \_bmad/ folder. Each business document (requirements to stories) carries the line BMAD agent: and the
   agent's name. Leave no \<...\> template line: a blank answer counts as missing.
   *For example: BMAD agent: Analyst*
5. Put these diagrams in inception/application-design/, as Mermaid blocks or images:
   - the architecture diagram, with the back end and the front end;
   - the ERD;
   - a request-flow sequence diagram for the project's key rule, from the user's click to the database and the
     notification.

   Code starts after the plan and design are approved.
   *For example: a Mermaid sequenceDiagram: browser → API → service → database → notification.*
6. Where the paper says "You decide", choose, then write the choice and the reason in your SRS.

## Build

1. A back end (node, dotnet, php, go, rust, python, java, kotlin) exposes a REST API. It commits its OpenAPI file, named
   openapi, swagger or api-docs (.yaml, .yml or .json), at most four folders deep.
   *For example: docs/api/openapi.yaml, matching every endpoint the code has.*
2. Serve the API docs from the running app, and commit a Postman collection with one environment file each for local,
   staging and production. Use variables for the base URL and the tokens, and put no real secret in them. Explain all of
   them in the README.
   *For example: docs/api/postman/collection.json and docs/api/postman/local.postman_environment.json.*
3. Use any database your stack supports well, and write why in the SRS.
4. Create the database schema with migrations, and load invented seed data, so the app can be tried at once.
   *For example: after the first start there is an owner, a manager, two staff, five customers and three open orders.*
5. Start it with one command: docker compose up. The Dockerfile and the compose file must build and start the back end,
   the front end, the database and any worker.
6. Commit .env.example with every setting. Never commit .env, a password, a key or a token; old commits are scanned too.
7. Sign-in for every role: passwords stored hashed, each role allowed only its own actions, and every route checked on
   the server.
   *For example: a salesperson calling the owner's override endpoint gets 403.*
8. Check every input on the server and answer with a clear error: 422 naming the bad fields, or 401, 403, 404 or 409.
   Never a crash or a stack trace.
   *For example: no event date: 422, naming event\_date.*
9. Lists that can grow are paged, and can be sorted or filtered as the brief asks.
   *For example: GET /leads?page=2&stage=quotation&owner=me*
10. Store times in UTC and show them in the company's time zone.
11. Logs never hold passwords, tokens or personal data. Key changes (who moved an order, who overrode a warning) are kept
    in a history.
12. Keep the starter's .gitignore: it must cover .env and every AI tool folder. Put a .dockerignore beside each
    Dockerfile that covers .git and .env.

## Every HR and CRM project

1. Count working days only: Friday and Saturday are the weekend.
2. Judge dates and deadlines in Dhaka time (UTC+6).
3. Each user sees only their own records, and a manager only their team's. Anyone else's answer 404.
4. Names, letters and searches work in Bangla as well as English, from saving to printing.
5. Only approved leave counts. Leave that is pending, refused or cancelled never makes a person absent.
6. Every open lead or order has one owner and a next follow-up date. A lost one has a reason.
7. Money is in taka (BDT) and shown with its sign.

## Test

1. Every acceptance criterion and edge case has at least one test, named after it.
   *For example: moves open orders to a checked-in colleague when leave is approved*
2. Unit tests cover each business rule in the code, away from the database and the network.
3. API tests call each endpoint once with good input and once with bad, and check the status code and the body.
   *For example: create a lead: 201; again with no customer: 422 naming customer; as another salesperson: 404.*
4. UI tests run the main flows in a real browser. Put them in their own folder, list it as a part in SUBMISSION.md, and
   let their config start the app they test.
   *For example: sign in, add a lead, see it in My leads. Part: { path: e2e, stack: playwright }*
5. The checker runs your tests on a fresh clone: make install and make test if a Makefile at the repo root has a test
   target (the starter has Makefile.example); otherwise the stack's own command in each part's folder.
   *For example: npm test -- --coverage, pytest --cov, vendor/bin/phpunit, dotnet test, go test ./..., npx playwright
   test*
6. Your QA checkpoints become the regression suite: that one command runs every test, before each push. Every bug you
   fix gets a test that would have caught it.
7. Keep tests in their own folders, with their config, fixtures and test data committed.
   *For example: tests/unit, tests/api and e2e/, each with its test config and fixtures.*
8. The test command writes a coverage report for each part. Before you hand in, every test passes and the linter reports
   no errors.
   *For example: API 80%, web 65%.*
9. QA by hand, written in aidlc-docs/construction/qa/:
   - test-plan.md: scope, approach, entry and exit criteria;
   - test cases for each acceptance criterion and edge case;
   - exploratory testing and role-based access testing;
   - each bug with its severity, steps to reproduce and status;
   - qa-signoff.md at the end.
10. User acceptance testing, in aidlc-docs/construction/qa/uat.md: the owner's scenarios, written in the owner's words,
    with the result of each.

## Deploy

1. Write aidlc-docs/operations/deployment-plan.md. It covers:
   - the environments and the server;
   - the Docker images and where they are stored;
   - settings and secrets;
   - the first data to load at go-live;
   - a CI pipeline that runs the linter and the tests on every push;
   - release and rollback steps;
   - backup and restore;
   - monitoring and logs;
   - training the users, and support after go-live.

   *For example: a GitHub Actions workflow in .github/workflows/ci.yml that runs make test.*

## Code and Git

1. Use AI to help, and read every line before you commit. You must be able to explain it. No AI tool as co-author.
2. Commit in small steps. Start each message with its type: feat, fix, refactor, docs, test or chore.
   *For example: feat: move open orders when leave is approved*
3. Keep the code plain: short functions, one shared piece instead of copies, no dead code or debug lines, comments only
   for why.
   *For example: each function's complexity 15 or less; under 5% of the code duplicated.*
4. Never switch off a linter rule to hide a warning. Fix the code.
5. Never commit an AI tool folder, its skills or its settings. Never copy another team's repo or documents.
6. Screens look made for the job: real labels, one style, readable on a phone, usable with the keyboard. No filler text,
   random gradients or emoji for icons.
7. Use packages with no known high or critical security holes, and keep the lock file committed.
   *For example: update the library the scan marks CRITICAL.*
8. Write no documents beyond the ones this paper lists.
   *For example: no extra NOTES.md, SUMMARY.md or CHANGES.md.*

## Present

1. Present in 20 minutes. Put the slides in presentation/ as a PDF.
2. The slides sum up the whole project:
   - the problem;
   - the BRD, PRD and SRS in brief;
   - the architecture and the request flow;
   - the stories and their acceptance criteria;
   - the test, coverage, QA and UAT results;
   - the security;
   - the deployment plan.
3. Then a live demo. Start the app from a fresh clone by following the README, then replay the brief's story and its edge
   cases.

## Hand in

1. README.md has at least 150 words and three headings: Setup, Usage (or Run) and Test, each with its exact commands. It
   also names the seeded users per role and where the API docs and the Postman files are. It must work exactly as
   written on a clean machine.
2. Fill in SUBMISSION.md at the root of your repo, beside README.md (the starter has it). Replace every \<...\>. What to
   write in each field of its YAML block:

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

3. A filled-in SUBMISSION.md looks like this. Its stack table lists every name you may write; every other accepted
   spelling is in SUBMISSION-FORMAT.md.

~~~~markdown
# Submission

Fill this in, commit it, and send your repo link to the trainer. The trainer copies the YAML block below into the module's learner list.

## About you and the project

| | |
|---|---|
| Team | Team One |
| Repo | https://github.com/team-1/boipara-books (public) |
| Project | project-1 |
| Track | code |
| Stack | Laravel API in api/, Vue in web/, UI tests in e2e/ |

## For the learner list

Keep two spaces of indentation. Use `stack` for one app at the repo root, or `parts` for apps in folders.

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

## Permitted stack names (short list)

| Kind | Names |
|---|---|
| Back end | node (express, nestjs), dotnet (asp.net, c#), php (laravel, symfony), go, rust, python (django, flask, fastapi), java (spring-boot), kotlin |
| Web | react (nextjs), vue (nuxt), angular, static (html) |
| Mobile | react-native (expo), flutter, android, ios (swift) |
| QA automation | playwright, cypress |

Back-end stacks must commit an OpenAPI document, for example docs/api/openapi.yaml.

## Before you send it

- [x] The repo is public and the last commit is before the deadline.
- [x] _bmad/ is committed and every business document names its BMAD agent.
- [x] No <...> template line is left in aidlc-docs/ or README.md.
- [x] README.md explains setup, usage and tests, and works as written.
- [x] The Postman collection, its environment files, the QA files, the deployment plan and the slides are committed.
- [x] Tests pass locally; no .env or secret is committed.
~~~~

4. Keep two spaces before "- name" in the YAML block: the trainer copies it into the learner list as it is.
5. Tick the checklist, commit SUBMISSION.md, and send the repo link to your trainer.
6. Only the last commit before the deadline is checked. A push after it is not read.
