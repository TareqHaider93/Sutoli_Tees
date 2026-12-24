# syntax=docker/dockerfile:1
#
# Stages. `sdk` holds the restored solution and is what every .NET command runs from;
# `build`, `test` and `runtime` are the .NET side; `web-build`, `web-test` and `web` are the
# Angular side; `e2e` runs the browser tests. `docker compose up` starts the back end, the
# front end, the database and the worker with one command (instructions.md §Build item 5);
# the test stages are separate so they never ship in the product image.

# ---- sdk ---------------------------------------------------------------------
# The restored solution, and the `dotnet-ef` local tool. Every target that needs the SDK —
# migrate, seed, openapi, lint — runs in this stage, because the `runtime` stage is the
# SDK-less aspnet image and cannot run `dotnet` at all.
#
# The tool manifest is restored here so `dotnet ef` works from a fresh clone. Without it,
# `dotnet ef database update` fails with "could not execute because the specified command or
# file was not found", which reads as a broken Makefile rather than a missing tool.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS sdk
WORKDIR /src

COPY SutoliTees.slnx ./
COPY .config/dotnet-tools.json .config/dotnet-tools.json
COPY src/api/SutoliTees/SutoliTees.csproj src/api/SutoliTees/
COPY src/tests/SutoliTees.Tests/SutoliTees.Tests.csproj src/tests/SutoliTees.Tests/
COPY src/tests/SutoliTees.Api.Tests/SutoliTees.Api.Tests.csproj src/tests/SutoliTees.Api.Tests/
RUN dotnet restore SutoliTees.slnx \
    && dotnet tool restore

COPY src/ src/
COPY coverlet.runsettings coverlet.runsettings

# The committed OpenAPI document is deliberately NOT copied here. It is generated from the
# running application by `make openapi`, so on a fresh clone it does not exist yet — and a
# COPY of a missing file fails the build, which would make the very command that creates the
# file impossible to run.
#
# The compose `test` service bind-mounts ./docs into /src/docs instead. That gives the drift
# test the committed file to compare against, and lets `make openapi` write the generated
# document back to the host, which a --rm container otherwise could not do.

# ---- build -------------------------------------------------------------------
# Published from the restored `sdk` stage, so the package graph is restored once and shared.
FROM sdk AS build
RUN dotnet publish src/api/SutoliTees/SutoliTees.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---- test --------------------------------------------------------------------
# The same restored solution with an entrypoint, so `make test` needs no arguments. The
# Makefile overrides the entrypoint for every target that passes its own dotnet command —
# `compose run` APPENDS to an entrypoint, which would otherwise produce
# `dotnet test SutoliTees.slnx ... dotnet test src/tests/...`.
FROM sdk AS test

# The default runs the whole suite and writes a coverage report. The report directory is
# relative on purpose: an absolute path is rewritten by Git Bash on Windows before it ever
# reaches the container.
ENTRYPOINT ["dotnet", "test", "SutoliTees.slnx", "--collect:XPlat Code Coverage", "--settings:coverlet.runsettings", "--results-directory:coverage"]

# ---- runtime -----------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Run as a non-root user; the image ships an `app` user in the .NET 8+ base images.
USER app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

ENTRYPOINT ["dotnet", "SutoliTees.dll"]

# ---- web ---------------------------------------------------------------------
# The Angular build, served by nginx. The app is a single-origin deployment: nginx serves
# the SPA and proxies /api to the back end, so there is no CORS and no token handling in
# JavaScript. See docs/adr/0011 for why that matters once sign-in is connected.
FROM node:22-alpine AS web-build
WORKDIR /web

COPY src/web/package.json src/web/package-lock.json ./
RUN npm ci

COPY src/web/ ./
RUN npm run build -- --configuration production

FROM nginx:1.27-alpine AS web
COPY src/web/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=web-build /web/dist/sutoli-tees/browser /usr/share/nginx/html

EXPOSE 80

# ---- web-test ----------------------------------------------------------------
# instructions.md §Test item 8: the test command writes a coverage report for EACH part, so
# the front end needs its own test image and its own report. Chromium is installed here
# rather than on the developer's machine, so the report is produced the same way everywhere.
#
# Debian's `chromium` package puts the binary at a fixed path; CHROME_BIN is what
# karma-chrome-launcher reads. The --no-sandbox flags are already in karma.conf.js.
FROM node:22-bookworm-slim AS web-test
WORKDIR /web

RUN apt-get update \
    && apt-get install -y --no-install-recommends chromium \
    && rm -rf /var/lib/apt/lists/*
ENV CHROME_BIN=/usr/bin/chromium

COPY src/web/package.json src/web/package-lock.json ./
RUN npm ci

COPY src/web/ ./
ENTRYPOINT ["npm", "run", "test:coverage"]

# ---- e2e ---------------------------------------------------------------------
# instructions.md §Test item 4: UI tests live in their own folder and their config starts the
# app they test. The Playwright image carries the browsers, so nothing is downloaded at test
# time; the version is pinned to the @playwright/test version in e2e/package.json — a
# mismatched image fails with "browser executable does not exist", which looks like a broken
# test and is not one. The tag must match e2e/package.json's "@playwright/test": 1.66.1
# (ADR 0022), so this is v1.66.1-noble, not v1.49.0-noble.
FROM mcr.microsoft.com/playwright:v1.66.1-noble AS e2e
WORKDIR /e2e

COPY e2e/package.json e2e/package-lock.json ./
RUN npm ci

COPY e2e/ ./
ENTRYPOINT ["npx", "playwright", "test"]
