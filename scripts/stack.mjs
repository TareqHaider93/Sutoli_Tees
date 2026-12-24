#!/usr/bin/env node
//
// One command for the whole stack.
//
//   node scripts/stack.mjs start      build api and web, start them with db, wait for health
//   node scripts/stack.mjs stop       stop the containers, keeping the database volume
//   node scripts/stack.mjs restart    stop, then start
//   node scripts/stack.mjs start --no-build   start from the images as they are, building nothing
//   node scripts/stack.mjs status     show the containers and probe the API's health endpoint
//   node scripts/stack.mjs logs       follow the logs, optionally of one service
//   node scripts/stack.mjs reset      stop and DELETE the database volume (asks first)
//   node scripts/stack.mjs test       run every suite through the `test` profile
//   node scripts/stack.mjs demo       fresh seed, start, then the browser flows as one recorded
//                                     walkthrough (asks before it deletes the volume)
//
// It wraps `docker compose` and adds nothing the compose file does not already say: the default
// profile is api, web and db, and the one-shot suites and SonarQube stay behind their profiles
// (docker-compose.yml:10-13). Every command runs from the repository root, so it works from any
// directory. It never swallows a failure — a compose error or a stopped Docker exits non-zero.

import { spawnSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import { createInterface } from 'node:readline/promises';
import { fileURLToPath } from 'node:url';
import { stdin, stdout } from 'node:process';

const root = fileURLToPath(new URL('..', import.meta.url));
process.chdir(root);

// The profiles that must be named to stop what `make test` and `make sonar` started
// (Makefile:55, Makefile:58).
const ALL_PROFILES = ['test', 'sonar'];

const HELP = `Usage: node scripts/stack.mjs <command> [--profile <name>] [--yes] [--no-build]

One command for the whole stack. Every command runs docker compose from the repository root.

Commands:
  start             Build api and web from the current source, start them with db, and wait
                    until the API answers
  stop              Stop the containers, keeping the database volume
  restart           stop, then start
  status            Show the containers and probe the API's health endpoint
  logs [service]    Follow the logs — api, web, db, or every service when none is named
  reset             Stop the containers and DELETE the database volume (asks first)
  test              Run every suite through the 'test' profile, exactly as 'make test' does
  demo              Delete the volume, start the stack, then record the browser flows as one
                    walkthrough at desktop size (asks first; E2E_DEMO=1 inside the container)

Options:
  --profile <name>  Add a compose profile to every command (test, sonar)
  --yes             Answer yes to the reset confirmation
  --no-build        Let 'start' use the images as they are instead of building
  --help            Show this help

Exits non-zero when Docker is not running, when compose fails, or when the API does not answer
'status'.`;

function die(message) {
  console.error(`stack: ${message}`);
  process.exit(1);
}

// ---- Arguments ---------------------------------------------------------------

const argv = process.argv.slice(2);
if (argv.includes('--help') || argv.includes('-h')) {
  console.log(HELP);
  process.exit(0);
}

const profiles = [];
const positional = [];
let assumeYes = false;
let noBuild = false;

for (let i = 0; i < argv.length; i += 1) {
  const arg = argv[i];
  if (arg === '--profile') {
    const name = argv[i + 1];
    if (!name || name.startsWith('-')) die('--profile needs a profile name.');
    profiles.push(name);
    i += 1;
  } else if (arg.startsWith('--profile=')) {
    profiles.push(arg.slice('--profile='.length));
  } else if (arg === '--yes' || arg === '-y') {
    assumeYes = true;
  } else if (arg === '--no-build') {
    noBuild = true;
  } else {
    positional.push(arg);
  }
}

const [command, ...rest] = positional;
if (!command) {
  console.error(HELP);
  die('no command given.');
}

// ---- Ports, as the compose file publishes them -------------------------------

// docker-compose.yml:27,74 — the published ports default to 8080 and 4200 and .env may move them.
function port(name, fallback) {
  if (!existsSync('.env')) return fallback;
  const match = new RegExp(`^${name}=(.*)$`, 'm').exec(readFileSync('.env', 'utf8'));
  return match && match[1].trim() ? match[1].trim() : fallback;
}

const apiPort = port('Sutoli_Api_Port', '8080');
const webPort = port('Sutoli_Web_Port', '4200');

// ---- Docker ------------------------------------------------------------------

function requireDocker() {
  const info = spawnSync('docker', ['info', '--format', '{{.ServerVersion}}'], { encoding: 'utf8' });
  if (info.error?.code === 'ENOENT') {
    die('docker is not on PATH. Install Docker Desktop, then run this again.');
  }
  if (info.status !== 0) {
    die('Docker is not running. Start Docker Desktop, then run this again.');
  }
}

// Every compose call goes through here, so a failure is never swallowed. `extra` names the
// profiles this one command needs; the ones given on the command line always apply too.
function compose(args, { extra = [] } = {}) {
  const flags = [...new Set([...extra, ...profiles])].flatMap((name) => ['--profile', name]);
  const result = spawnSync('docker', ['compose', ...flags, ...args], { stdio: 'inherit' });
  if (result.error) die(`could not run docker: ${result.error.message}`);
  // Ctrl+C out of `logs --follow` is a normal exit, not a failure.
  if (result.signal) process.exit(130);
  if (result.status !== 0) {
    die(`docker compose ${args.join(' ')} failed with exit code ${result.status}.`);
  }
}

async function confirm(question) {
  if (!stdin.isTTY) {
    die('reset deletes the database volume. Re-run with --yes to confirm without a prompt.');
  }
  const rl = createInterface({ input: stdin, output: stdout });
  const answer = (await rl.question(question)).trim().toLowerCase();
  rl.close();
  return answer === 'y' || answer === 'yes';
}

// ---- Commands ----------------------------------------------------------------

function start() {
  // The images are built from the current source on every start. A stale image is the one
  // failure this script must never produce: an edited file that never reaches the container
  // looks exactly like a fix that did not work, and the container keeps the old code while
  // `up` reports a clean start. Building is cheap when nothing changed — Docker reuses the
  // restored-package layers and re-runs only the publish step.
  if (!noBuild) {
    compose(['build', 'api', 'web']);
  }
  compose(['up', '-d', '--wait']);
  console.log(`Web       http://localhost:${webPort}`);
  console.log(`Swagger   http://localhost:${apiPort}/swagger`);
  console.log(`Health    http://localhost:${apiPort}/health`);
  console.log('Demo accounts: src/api/SutoliTees/Data/Seed/SeedEmployees.cs (the logins) and');
  console.log('               src/api/SutoliTees/Data/Seed/Seeder.cs (the shared demo password).');
  console.log('Stop the stack with: node scripts/stack.mjs stop');
}

function stop() {
  compose(['down'], { extra: ALL_PROFILES });
  console.log('Stopped. The database volume is kept.');
}

async function status() {
  compose(['ps']);

  const url = `http://localhost:${apiPort}/health`;
  let body;
  try {
    const response = await fetch(url, { signal: AbortSignal.timeout(5000) });
    body = await response.text();
  } catch {
    die(`${url} did not answer. The stack is not running, or the API is not ready yet.`);
  }
  // The compose health check waits on the same string (docker-compose.yml:56-61).
  if (!body.includes('"status":"ok"')) {
    die(`${url} answered, but its body does not carry "status":"ok".`);
  }
  console.log(`Health    ${url} answered {"status":"ok"}`);
}

function logs() {
  compose(['logs', '--follow', '--tail', '100', ...rest]);
}

async function reset() {
  if (!assumeYes) {
    const confirmed = await confirm('This deletes the database volume and every row in it. Type "yes" to continue: ');
    if (!confirmed) {
      console.log('Nothing was deleted.');
      return;
    }
  }
  compose(['down', '-v'], { extra: ALL_PROFILES });
  console.log('Stopped and the database volume is deleted.');
}

// Makefile:93-98, unchanged: the API suite, the front-end suite, then the stack and the browser
// flows against it. The one-shot services sit behind the `test` profile, so it is named here.
function test() {
  const withTest = { extra: ['test'] };
  compose(['run', '--rm', 'test'], withTest);
  compose(['run', '--rm', 'web-test'], withTest);
  console.log('Starting the stack for the browser flows...');
  compose(['up', '-d', '--wait']);
  compose(['run', '--rm', 'e2e'], withTest);
}

// The recorded walkthrough. The volume goes first, because the seed's "today" is what the
// walkthrough shows: this week's roster, the approved leave and the check-ins of the shift that is
// running. E2E_DEMO=1 is what makes e2e/playwright.config.ts run ./demo instead of ./tests — one
// worker, desktop size, a video and a screenshot for every step. The assertions are the same
// either way, so a step that fails is a failure and the command exits non-zero.
//
// The e2e image carries the specs (Dockerfile `COPY e2e/ ./`), and compose mounts only
// test-results and playwright-report back onto the host, so an edited step reaches the container
// only after a build — the same reason `start` rebuilds api and web rather than trusting the
// image. The `npm ci` layer is restored from cache, so the build costs the copy and nothing else.
async function demo() {
  if (!assumeYes) {
    const confirmed = await confirm(
      'This deletes the database volume and every row in it, then records the walkthrough. Type "yes" to continue: ',
    );
    if (!confirmed) {
      console.log('Nothing was deleted and nothing was recorded.');
      return;
    }
  }

  compose(['down', '-v'], { extra: ALL_PROFILES });

  if (!noBuild) {
    compose(['build', 'api', 'web']);
    compose(['build', 'e2e'], { extra: ['test'] });
  }

  compose(['up', '-d', '--wait']);
  compose(['run', '--rm', '-e', 'E2E_DEMO=1', 'e2e'], { extra: ['test'] });

  console.log('The walkthrough is recorded:');
  console.log('  videos and screenshots  e2e/test-results');
  console.log('  the report              e2e/playwright-report');
  console.log('Stop the stack with: node scripts/stack.mjs stop');
}

const COMMANDS = {
  start, stop, restart: () => { stop(); start(); }, status, logs, reset, test, demo,
};

if (!Object.hasOwn(COMMANDS, command)) {
  die(`unknown command "${command}". Run "node scripts/stack.mjs --help".`);
}

requireDocker();
await COMMANDS[command]();
