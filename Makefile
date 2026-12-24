# The checker runs `make install` and `make test` on a fresh clone (instructions.md §Test
# item 5). Every target works through Docker, so the only prerequisite is Docker.
#
# Three compose profiles keep the one-shot services out of `docker compose up`:
#
#   (default)  api, web, db  — the product. `docker compose up` starts exactly these, which
#                              is what §Build item 5 asks for.
#   test       test, web-test, e2e — one-shot suites that run and exit. `docker compose up
#                              -d --wait` treats an exited container as a failure, so they
#                              must not be part of that command. Compose also refuses to
#                              start a profiled service by name, hence --profile test below.
#   sonar      sonarqube      — a 2 GB analysis server, started on demand by `make sonar`.
#
# Two rules about how a command reaches a container, and breaking either fails confusingly:
#
#   1. `compose run <service> <args>` APPENDS <args> to the image's ENTRYPOINT. The `test`
#      image's entrypoint is already a full `dotnet test ...` command, so any target that
#      passes its own dotnet command must override it with `--entrypoint dotnet`. Without
#      that, `make test-unit` becomes `dotnet test SutoliTees.slnx ... dotnet test ...`.
#   2. Only the `test` image has the .NET SDK. `api` is built from the `runtime` stage —
#      the SDK-less aspnet image — so `dotnet restore`, `dotnet run` and `dotnet ef` cannot
#      run there. Every SDK command goes to the `test` service.
#
# `make hooks` writes core.hooksPath into the local git config — a per-machine setting, never
# committed.

COMPOSE := docker compose
TEST := $(COMPOSE) --profile test
DOTNET := $(TEST) run --rm --entrypoint dotnet test
SONAR_SCANNER := sonarsource/sonar-scanner-cli

.PHONY: help install build up down reset migrate seed test test-unit test-api test-web test-e2e coverage lint lint-api lint-web guard openapi hooks sonar sonar-up sonar-down clean stack stack-start stack-stop stack-restart stack-status stack-logs stack-reset stack-test stack-demo

help: ## Show this help
	@grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) | awk 'BEGIN {FS = ":.*?## "}; {printf "  \033[36m%-14s\033[0m %s\n", $$1, $$2}'

# The Dockerfile restores in every stage that needs packages, so building IS the install.
# There is nothing left to restore afterwards — an extra `dotnet restore` would only fail,
# because the `api` image is the SDK-less runtime stage.
install: hooks ## Build every image and activate the pre-commit hook
	$(COMPOSE) build --no-cache api web
	$(TEST) build --no-cache test web-test e2e
	@echo "Every image is built and the pre-commit hook is active."

build: ## Build the product images and the test images
	$(COMPOSE) build api web
	$(TEST) build test web-test e2e

up: ## Start the API, the front end and the database, and wait until the API answers
	$(COMPOSE) up -d --wait
	@echo "API  on http://localhost:8080 - Swagger on http://localhost:8080/swagger"
	@echo "Web  on http://localhost:4200"

down: ## Stop the containers, keeping the database volume
	$(COMPOSE) --profile test --profile sonar down

reset: ## Stop the containers and delete the database volume
	$(COMPOSE) --profile test --profile sonar down -v

# The same operations through ONE entry point, so a machine without make can start and stop the
# stack too. scripts/stack.mjs wraps compose and nothing else; the targets below only forward.
stack: stack-start ## Start the whole stack (the same as `node scripts/stack.mjs start`)

stack-start: ## Start api, web and db, wait for the API, then print the URLs
	node scripts/stack.mjs start

stack-stop: ## Stop the containers, keeping the database volume
	node scripts/stack.mjs stop

stack-restart: ## Stop, then start again
	node scripts/stack.mjs restart

stack-status: ## Show the containers and probe the API's health endpoint
	node scripts/stack.mjs status

stack-logs: ## Follow the logs — `make stack-logs SERVICE=api` for one service
	node scripts/stack.mjs logs $(SERVICE)

stack-reset: ## Stop and DELETE the database volume (asks first; `YES=1` skips the question)
	node scripts/stack.mjs reset $(if $(YES),--yes,)

stack-test: ## Run every suite through the `test` profile
	node scripts/stack.mjs test

stack-demo: ## Delete the volume, start the stack and record the walkthrough (asks first; `YES=1` skips the question)
	node scripts/stack.mjs demo $(if $(YES),--yes,)

migrate: ## Apply database migrations by hand (the app also applies them at start)
	$(DOTNET) ef database update --project src/api/SutoliTees

seed: ## Load the seed data by hand (the app also seeds at start when Seed__Enabled)
	$(DOTNET) run --project src/api/SutoliTees -- seed

# The one command the checker runs. The default entrypoint of the `test` image is the full
# suite with coverage, so this passes no arguments.
test: ## Run every test - the one command the checker runs
	$(TEST) run --rm test
	$(TEST) run --rm web-test
	@echo "Starting the stack for the browser flows..."
	$(COMPOSE) up -d --wait
	$(TEST) run --rm e2e

test-unit: ## Run the unit tests only
	$(DOTNET) test src/tests/SutoliTees.Tests

test-api: ## Run the API tests only, against real SQL Server
	$(DOTNET) test src/tests/SutoliTees.Api.Tests

test-web: ## Run the front-end tests only, with coverage
	$(TEST) run --rm web-test

test-e2e: ## Run the browser flows only, against an already-running stack
	$(TEST) run --rm e2e

coverage: ## Run the tests and write a coverage report per part
	$(TEST) run --rm test
	$(TEST) run --rm web-test
	@echo "API coverage report written to ./coverage, front-end report to ./coverage/web"

lint: lint-api lint-web ## Run every linter - the gate the pre-commit hook enforces

lint-api: ## Lint the API: format check plus a build with warnings as errors
	$(TEST) run --rm --no-deps --entrypoint dotnet test format SutoliTees.slnx --verify-no-changes
	$(TEST) run --rm --no-deps --entrypoint dotnet test build SutoliTees.slnx --warnaserror

lint-web: ## Lint the front end
	$(TEST) run --rm --entrypoint npm web-test run lint

# The scope guard. It needs only node and git, so it runs on the host and not in a container —
# a drift check that needed Docker would not be run before a commit. See docs/guard-rails.md.
guard: ## Refuse scope drift from the brief, the module rules and the human rulings
	node scripts/guard-scope.mjs --selftest
	node scripts/guard-scope.mjs --all

# --no-deps: the document is generated from the routes, with no database and no seed, so
# SQL Server is not started for a command that never touches it.
openapi: ## Regenerate the committed OpenAPI document
	$(TEST) run --rm --no-deps --entrypoint dotnet test run --project src/api/SutoliTees -- openapi

hooks: ## Point git at the committed pre-commit hook (per machine, never committed)
	git config core.hooksPath .githooks
	@echo "core.hooksPath is now .githooks - the pre-commit hook will run on every commit."

sonar-up: ## Start SonarQube on demand and wait until it answers
	$(COMPOSE) --profile sonar up -d --wait sonarqube
	@echo "SonarQube on http://localhost:9000 - first start takes a minute or two."

sonar-down: ## Stop SonarQube
	$(COMPOSE) --profile sonar stop sonarqube

sonar: sonar-up ## Analyse the code with SonarQube (needs SONAR_TOKEN from `make sonar-up`'s first login)
	$(COMPOSE) --profile sonar run --rm \
		--network sutoli_tees_default \
		-e SONAR_HOST_URL=http://sonarqube:9000 \
		-e SONAR_TOKEN=$$SONAR_TOKEN \
		-v "$$(pwd):/usr/src" \
		$(SONAR_SCANNER)

clean: ## Remove build output and containers
	$(COMPOSE) --profile test --profile sonar down -v --remove-orphans
	find . -type d \( -name bin -o -name obj -o -name TestResults -o -name dist -o -name .angular \) -prune -exec rm -rf {} +
