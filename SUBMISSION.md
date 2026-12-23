# Submission

Fill this in, commit it, and send your repo link to the trainer. The trainer copies the YAML block below into the
module's learner list.

## About you and the project

| | |
|---|---|
| Team | Sutoli Tees |
| Repo | https://github.com/TareqHaider93/Sutoli_Tees (public) |
| Project | project-2 |
| Track | code |
| Stack | .NET 10 minimal API in api/, Angular in web/, UI tests in e2e/ |

## For the learner list

Keep two spaces of indentation. Use `stack` for one app at the repo root, or `parts` for apps in folders.

```yaml
  - name: Sutoli Tees
    repo: TareqHaider93/Sutoli_Tees
    project: project-2
    track: code
    parts:
      - { path: src/api, stack: dotnet }
      - { path: src/web, stack: angular }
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

- [ ] The repo is public and the last commit is before the deadline.
- [ ] _bmad/ is committed and every business document names its BMAD agent.
- [ ] No <...> template line is left in aidlc-docs/ or README.md.
- [ ] README.md explains setup, usage and tests, and works as written.
- [ ] The Postman collection, its environment files, the QA files, the deployment plan and the slides are committed.
- [ ] Tests pass locally; no .env or secret is committed.
