#!/usr/bin/env node
//
// One command for the whole stack.
//
//   node scripts/stack.mjs start      build anything missing, start api, web and db, wait for health
//   node scripts/stack.mjs stop       stop the containers, keeping the database volume
//   node scripts/stack.mjs restart    stop, then start
//   node scripts/stack.mjs status     show the containers and probe the API's health endpoint
//   node scripts/stack.mjs logs       follow the logs, optionally of one service
//   node scripts/stack.mjs reset      stop and DELETE the database volume (asks first)
//   node scripts/stack.mjs test       run every suite through the `test` profile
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

const HELP = `Usage: node scripts/stack.mjs <command> [--profile <name>] [--yes]

One command for the whole stack. Every command runs docker compose from the repository root.

Commands:
  start             Build any missing image, start api, web and db, and wait until the API answers
  stop              Stop the containers, keeping the database volume
  restart           stop, then start
  status            Show the containers and probe the API's health endpoint
  logs [service]    Follow the logs — api, web, db, or every service when none is named
  reset             Stop the containers and DELETE the database volume (asks first)
  test              Run every suite through the 'test' profile, exactly as 'make test' does

Options:
  --profile <name>  Add a compose profile to every command (test, sonar)
  --yes             Answer yes to the reset confirmation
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

// Which of `services` has no image yet, read from compose rather than assumed: a built service's
// image is named `<project>-<service>`, and both parts come from `docker compose config`. When
// the answer cannot be read, nothing is reported missing — `up` builds what it needs anyway.
function missingImages(services) {
  const named = spawnSync('docker', ['compose', 'config', '--images'], { encoding: 'utf8' });
  const config = spawnSync('docker', ['compose', 'config', '--format', 'json'], { encoding: 'utf8' });
  if (named.status !== 0 || config.status !== 0) return [];

  let project;
  try {
    project = JSON.parse(config.stdout).name;
  } catch {
    return [];
  }
  if (!project) return [];

  const images = (named.stdout ?? '').split('\n').map((line) => line.trim());
  return services.filter((service) => {
    const image = images.find((line) => line.split('/').pop() === `${project}-${service}`);
    if (!image) return false; // the service is not built from a Dockerfile
    const inspect = spawnSync('docker', ['image', 'inspect', image, '--format', '{{.Id}}'], {
      encoding: 'utf8',
    });
    return inspect.status !== 0;
  });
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
  // `up` builds a missing image anyway; building first only makes the long step visible.
  const missing = missingImages(['api', 'web']);
  if (missing.length > 0) {
    console.log(`Building the missing image(s): ${missing.join(', ')}...`);
    compose(['build', ...missing]);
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

const COMMANDS = { start, stop, restart: () => { stop(); start(); }, status, logs, reset, test };

if (!Object.hasOwn(COMMANDS, command)) {
  die(`unknown command "${command}". Run "node scripts/stack.mjs --help".`);
}

requireDocker();
await COMMANDS[command]();
