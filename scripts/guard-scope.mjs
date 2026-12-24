#!/usr/bin/env node
//
// Sutoli_Tees scope guard.
//
// Stops an agent or a developer drifting from the brief, the module rules and the human
// rulings. It refuses a commit whose staged lines contradict a source. It never decides
// anything: every rule below quotes the file that states it.
//
//   node scripts/guard-scope.mjs            check what is staged
//   node scripts/guard-scope.mjs --all      check every tracked file
//
// It has no skip flag. instructions.md §Code and Git item 4: "Never switch off a linter rule to
// hide a warning. Fix the code." A guard with an off switch is not a guard.

import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';

const CHECK_ALL = process.argv.includes('--all');

const repo = execFileSync('git', ['rev-parse', '--show-toplevel'], { encoding: 'utf8' }).trim();
process.chdir(repo);

const violations = [];
const notes = [];

function fail(rule, file, line, text, why) {
  violations.push({ rule, file, line, text, why });
}

// ---- What is being checked ----------------------------------------------------

function isSource(f) {
  return /\.(cs|csproj|slnx|ts|html|scss|json|ya?ml|props|runsettings|md)$/.test(f)
    && !f.startsWith('docs/api/bruno/')
    && !f.startsWith('coverage')
    && !f.includes('package-lock.json')
    && !f.startsWith('.specsmd/')
    && !f.startsWith('scripts/');
}

function trackedFiles() {
  return execFileSync('git', ['ls-files'], { encoding: 'utf8' })
    .split('\n').filter(Boolean).filter(isSource);
}

function stagedFiles() {
  return execFileSync(
    'git', ['diff', '--cached', '--name-only', '--diff-filter=ACMR'], { encoding: 'utf8' },
  ).split('\n').filter(Boolean).filter(isSource);
}

// Added lines only in staged mode, so a pre-existing line is never re-flagged.
function addedLines(file) {
  let diff;
  try {
    diff = execFileSync(
      'git', ['diff', '--cached', '-U0', '--no-color', '--', file],
      { encoding: 'utf8', maxBuffer: 64e6 },
    );
  } catch {
    return [];
  }
  const out = [];
  let n = 0;
  for (const raw of diff.split('\n')) {
    const hunk = /^@@ -\d+(?:,\d+)? \+(\d+)(?:,\d+)? @@/.exec(raw);
    if (hunk) { n = Number(hunk[1]); continue; }
    if (raw.startsWith('+++') || raw.startsWith('---')) continue;
    if (raw.startsWith('+')) out.push({ n: n++, text: raw.slice(1) });
    else if (!raw.startsWith('-')) n++;
  }
  return out;
}

function everyLine(file) {
  try {
    return readFileSync(file, 'utf8').split('\n').map((text, i) => ({ n: i + 1, text }));
  } catch {
    return [];
  }
}

const fileLines = new Map();
function linesOf(file) {
  if (!fileLines.has(file)) fileLines.set(file, CHECK_ALL ? everyLine(file) : addedLines(file));
  return fileLines.get(file);
}

function contentOf(file) {
  if (CHECK_ALL) {
    try { return readFileSync(file, 'utf8'); } catch { return ''; }
  }
  try {
    return execFileSync('git', ['show', `:${file}`], { encoding: 'utf8', maxBuffer: 64e6 });
  } catch {
    return '';
  }
}

// `#` opens a comment in YAML and shell, but `#pragma warning disable` is C# and is exactly what
// rule 7 must catch, so it is excluded here.
const isComment = (text) => /^\s*(\/\/|\*|\/\*|<!--|#(?!pragma))/.test(text);

// ---- Rule 1 — the ten tables, no eleventh -------------------------------------
// project-2-sutoli-tees.md:45 — "Main tables | customers, leads, lead_owner_history,
// employees, shifts, roster_entries, leave_requests, attendance, targets, notifications".
// ADR 0015 amends the brief's ten-table list to eleven by adding `customer_notes`, so the guard
// carries the amended list. There is no orders table: the 2026-12-22 ruling counts won leads for
// the monthly target, because the brief names no order concept and puts point of sale out of
// scope.

const TEN_TABLES = new Set([
  'customers', 'leads', 'lead_owner_history', 'employees', 'shifts',
  'roster_entries', 'leave_requests', 'attendance', 'targets', 'notifications',
  'customer_notes',
]);

// Identity's own tables come from the framework, not from a developer.
const IDENTITY_TABLES = new Set([
  'AspNetUsers', 'AspNetRoles', 'AspNetUserRoles', 'AspNetUserClaims',
  'AspNetUserLogins', 'AspNetUserTokens', 'AspNetRoleClaims',
]);

// An entity name is singular and its table is plural: Lead -> leads, LeadOwnerHistory ->
// lead_owner_history, RosterEntry -> roster_entries. The brief's own list is the authority, so
// both the plural and the singular of each are accepted.
const snake = (s) => s.replace(/([a-z0-9])([A-Z])/g, '$1_$2').toLowerCase();

const TABLE_NAMES = new Set([...TEN_TABLES]);
for (const table of TEN_TABLES) {
  if (table.endsWith('ies')) TABLE_NAMES.add(`${table.slice(0, -3)}y`);
  else if (table.endsWith('s')) TABLE_NAMES.add(table.slice(0, -1));
}

function ruleTables(file, line, text) {
  if (!/\.cs$/.test(file)) return;

  const dbset = /DbSet<\s*(\w+)\s*>/.exec(text);
  if (dbset) {
    const entity = dbset[1];
    if (!TABLE_NAMES.has(snake(entity)) && !IDENTITY_TABLES.has(entity)
      && entity !== 'ApplicationUser' && entity !== 'ApplicationRole') {
      fail('tables', file, line.n, text.trim(),
        `"${entity}" is not one of the ten tables the brief names (project-2-sutoli-tees.md:45). `
        + 'Add it to the brief first, or drop it. There is no orders table — the monthly target '
        + 'counts won leads.');
    }
  }

  const toTable = /\.ToTable\(\s*"([A-Za-z_]+)"/.exec(text);
  if (toTable && !TEN_TABLES.has(toTable[1]) && !IDENTITY_TABLES.has(toTable[1])) {
    fail('tables', file, line.n, text.trim(),
      `"${toTable[1]}" is not one of the ten tables the brief names (project-2-sutoli-tees.md:45).`);
  }
}

// ---- Rule 2 — the ten endpoints, and no version prefix -------------------------
// project-2-sutoli-tees.md:46 lists exactly ten. memory-bank/project/conventions.md:87 —
// "no version prefix". /health and /swagger are infrastructure, not business routes.
// `GET /leads` and `GET /leave-requests` are the paged reads the brief's own example implies
// (AGENTS.md: "GET /leads?page=2&stage=quotation&owner=me"); everything else is refused.

const ALLOWED_ROUTES = new Map([
  ['/leads', new Set(['POST', 'GET'])],
  ['/leads/{id}/stage', new Set(['PATCH'])],
  ['/leave-requests', new Set(['POST', 'GET'])],
  ['/leave-requests/{id}/approve', new Set(['POST'])],
  ['/attendance/check-in', new Set(['POST'])],
  ['/attendance/check-out', new Set(['POST'])],
  ['/roster', new Set(['GET'])],
  ['/roster-entries', new Set(['POST'])],
  ['/targets/me', new Set(['GET'])],
  ['/reports/leads', new Set(['GET'])],
  ['/health', new Set(['GET'])],
  // ADR 0023: the sign-in route is infrastructure like /health — the brief names no sign-in
  // endpoint, and `instructions.md` §Build item 7 requires sign-in for every role.
  ['/auth/login', new Set(['POST'])],
  // ADR 0026: sign-out and "who am I" are the same infrastructure as the sign-in route, added at
  // source with their self-test cases — never as an exception.
  ['/auth/logout', new Set(['POST'])],
  ['/auth/me', new Set(['GET'])],
]);

const ROUTE_VERBS = /Map(Get|Post|Put|Patch|Delete)\s*\(\s*\$?"([^"]+)"/;
const shapeOf = (t) => t.replace(/\{[^}]+\}/g, '{}');

function ruleEndpoints(file, line, text) {
  if (!/\.cs$/.test(file) || isComment(text)) return;

  if (/Map(Get|Post|Put|Patch|Delete)|MapGroup/.test(text) && /["']\/v\d+/.test(text)) {
    fail('endpoints', file, line.n, text.trim(),
      'the API carries no version prefix (memory-bank/project/conventions.md:87, ADR 0008).');
  }

  const m = ROUTE_VERBS.exec(text);
  if (!m) return;
  const method = m[1].toUpperCase();
  const template = m[2];

  for (const [known, methods] of ALLOWED_ROUTES) {
    if (shapeOf(known) !== shapeOf(template)) continue;
    if (!methods.has(method)) {
      fail('endpoints', file, line.n, text.trim(),
        `${method} ${template} is not in the brief's endpoint list (project-2-sutoli-tees.md:46). `
        + `That route is ${[...methods].join(' or ')} only.`);
    }
    return;
  }

  fail('endpoints', file, line.n, text.trim(),
    `"${template}" is not one of the ten endpoints the brief names (project-2-sutoli-tees.md:46). `
    + 'A new route is a change to the brief, and the brief is read-only.');
}

// ---- Rule 3 — the four roles, spelled as the brief spells them -----------------
// project-2-sutoli-tees.md:44 — "Roles | owner, sales manager, salesperson, operator".
// src/api/SutoliTees/Auth/Roles.cs carries them. GR-012 leaves what each role may do open,
// so this guards the vocabulary only and never a permission matrix. It fires only on a line
// that is about a role, so an ordinary string is not mistaken for one.

const FOUR_ROLES = new Set(['owner', 'sales manager', 'salesperson', 'operator']);

// src/api/SutoliTees/Auth/TokenClaims.cs names the claims a token carries. A claim name is not
// a role value, and "role" is the claim that will carry one.
const CLAIM_NAMES = new Set(['role', 'employee_id']);

// The names a developer reaches for when they invent a fifth role. "owner" and "operator" are
// absent because they are correct; "user" is absent because it appears in ordinary code far more
// often than it appears as a role, and a guard that cries wolf gets switched off.
const INVENTED_ROLES = /^(administrator|admin|supervisor|superuser|staff|viewer|editor|sales)$/;

// ADR 0012 (GR-014) names the self-referencing column on `employees` `manager`. That is a
// column name a human ruled, not a fifth role: the line that maps that column names no role.
const MANAGER_COLUMN = /(?:HasColumnName\(\s*"manager"\s*\)|\b(?:name|column):\s*"manager")/;

function ruleRoles(file, line, text) {
  if (!/\.(cs|ts)$/.test(file) || isComment(text)) return;

  const namesManagerColumn = MANAGER_COLUMN.test(text);

  for (const m of text.matchAll(/["'`]([^"'`]{2,24})["'`]/g)) {
    const value = m[1].toLowerCase().replace(/[_-]/g, ' ').trim();
    if (FOUR_ROLES.has(value) || CLAIM_NAMES.has(value)) continue;
    if (value === 'manager') {
      if (namesManagerColumn) continue;
      fail('roles', file, line.n, text.trim(),
        'the brief names "sales manager", not "manager" (project-2-sutoli-tees.md:44).');
      continue;
    }
    if (INVENTED_ROLES.test(value)) {
      fail('roles', file, line.n, text.trim(),
        `"${m[1]}" is not one of the four roles the brief names `
        + '(owner, sales manager, salesperson, operator — project-2-sutoli-tees.md:44). '
        + 'What each role may do is GR-012 and is not ruled.');
    }
  }
}

// ---- Rule 4 — the five lead stages ---------------------------------------------
// aidlc-docs/srs.md:60 — "A lead has exactly one stage at a time, from: new, contacted,
// quotation, won, lost." The spelling is the SRS's, not a synonym. Whether a lead may move
// backwards is GR-087 and is not ruled.

const FIVE_STAGES = new Set(['new', 'contacted', 'quotation', 'won', 'lost']);

// A member of a stage enum, or a string assigned where a stage is expected.
const STAGE_MEMBER = /\b(?:LeadStage|Stage)\.([A-Za-z]+)/;
const STAGE_STRING = /\b(?:LeadStage|Stage|stage)\b[^\n=]{0,24}?=\s*"([A-Za-z]+)"/;
// src/api/SutoliTees/Auth/Roles.cs spells the roles as `public const string`, and a stage file
// will be written the same way. In a file whose path names a stage, a single-word string
// constant is a stage value.
const STAGE_CONST = /const\s+string\s+\w+\s*=\s*"([a-z]+)"/;
const STAGE_FILE = /stage/i;

const NOT_A_STAGE_VALUE = new Set([
  'leadstage', 'stage', 'status', 'type', 'id', 'name', 'value', 'of', 'the', 'and',
]);

function ruleStages(file, line, text) {
  if (!/\.(cs|ts)$/.test(file) || isComment(text)) return;

  const m = STAGE_MEMBER.exec(text)
    ?? STAGE_STRING.exec(text)
    ?? (STAGE_FILE.test(file) ? STAGE_CONST.exec(text) : null);
  if (!m) return;
  const value = m[1].toLowerCase();
  if (FIVE_STAGES.has(value) || NOT_A_STAGE_VALUE.has(value)) return;
  fail('stages', file, line.n, text.trim(),
    `"${m[1]}" is not one of the five stages the SRS fixes `
    + '(new, contacted, quotation, won, lost — aidlc-docs/srs.md:60). '
    + 'Whether a lead may move backwards is GR-087 and is not ruled.');
}

// ---- Rule 5 — the clock --------------------------------------------------------
// AGENTS.md: "Judge dates and deadlines in Dhaka time (UTC+6). Store times in UTC."
// ADR 0002 — a target month is a Dhaka-time month. src/api/SutoliTees/Common/Clock.cs is the
// injected seam, so a test can move time. Scoped to the server: a browser test may read the
// wall clock to measure how long something took.

function ruleClocks(file, line, text) {
  if (!/\.cs$/.test(file) || isComment(text)) return;

  if (/\b(?:DateTime|DateTimeOffset)\.Now\b/.test(text)) {
    fail('clocks', file, line.n, text.trim(),
      'wall-clock now is not the clock. Store UTC and display Asia/Dhaka (AGENTS.md, ADR 0002). '
      + 'Use the injected IClock in src/api/SutoliTees/Common/Clock.cs so a test can move time.');
  }
  if (/TimeZoneInfo\.FindSystemTimeZoneById\(\s*"(?!Asia\/Dhaka)/.test(text)) {
    fail('clocks', file, line.n, text.trim(),
      'the only company zone is Asia/Dhaka (UTC+6). See ADR 0002.');
  }
}

// ---- Rule 6 — sign-in is connected, and every business route carries its check ---------
// ADR 0014 supersedes ADR 0011: UseAuthentication/UseAuthorization are called and every
// business route carries a check from ADR 0013's matrix. instructions.md §Build item 7:
// "every route checked on the server". /health is infrastructure, not a business route.
//
// The deferral ends when the connecting commit lands; GR-089 and GR-090 (the sign-in route path
// and the HttpOnly cookie) are ruled by ADR 0023, so that commit is now unblocked. Until
// Program.cs calls `app.UseAuthentication()` the rule notes a missing check rather than refusing
// it — a guard that blocks the build over a question no human has answered is a guard the team
// stops trusting.
//
// ADR 0023: `/auth/login` is infrastructure like `/health` — the sign-in route cannot carry a
// check, because it is how a caller gets a credential. Both are open; every other route is not.

function authConnected() {
  try {
    const program = readFileSync('src/api/SutoliTees/Program.cs', 'utf8').split('\n');
    return program.some((l) => !isComment(l) && /app\.UseAuthentication\(\)/.test(l));
  } catch {
    return false;
  }
}

function ruleAuthConnected(file, linesOrLine, connected = authConnected()) {
  if (!/^src\/api\/SutoliTees\/Endpoints\/.*\.cs$/.test(file)) return;
  const lines = Array.isArray(linesOrLine) ? linesOrLine : [linesOrLine];
  const routes = lines
    .map((line) => ({ line, route: ROUTE_VERBS.exec(line.text) }))
    .filter((r) => r.route && r.route[2] !== '/health' && r.route[2] !== '/auth/login'
      && r.route[2] !== '/auth/logout' && !isComment(r.line.text));
  if (routes.length === 0) return;

  const checks = lines.filter((l) => !isComment(l.text) && /\.RequireAuthorization\(/.test(l.text)).length;
  if (checks >= routes.length) return;

  if (!connected) {
    notes.push(`${file} maps a business route with no .RequireAuthorization(). ADR 0014 requires `
      + 'every business route checked (instructions.md §Build item 7); only /health is open. '
      + 'GR-089 and GR-090 are ruled (ADR 0023), so the connecting commit may land.');
    return;
  }

  for (const { line } of routes) {
    fail('auth', file, line.n, line.text.trim(),
      'this business route carries no .RequireAuthorization() (docs/adr/0014-sign-in-connected.md, '
      + 'docs/adr/0013-role-to-action-matrix.md). §Build item 7: "every route checked on the server". '
      + 'Only /health is open.');
  }
}

// ---- Rule 7 — never switch a rule off ------------------------------------------
// instructions.md §Code and Git item 4: "Never switch off a linter rule to hide a warning.
// Fix the code." Applies to .NET, the front end and SonarQube alike.
//
// Each pattern is gated to the files where it can actually silence a tool. Without the gate this
// rule also fires on prose: docs/guard-rails.md names every suppression in its own rule table, so
// the full-tree run refused the document that documents the guard. A suppression can only bite in
// the file type its tool reads, so the gate is what makes the rule mean what it says.

const SUPPRESSIONS = [
  { re: /#pragma\s+warning\s+disable/, files: /\.cs$/, what: 'a C# warning suppression' },
  { re: /<NoWarn>/, files: /\.(csproj|props|targets|slnx)$/, what: 'a csproj NoWarn' },
  { re: /\[SuppressMessage\(/, files: /\.cs$/, what: 'a SuppressMessage attribute' },
  { re: /eslint-disable/, files: /\.(js|jsx|mjs|cjs|ts|tsx|html)$/, what: 'an ESLint suppression' },
  { re: /@ts-ignore|@ts-nocheck|@ts-expect-error/, files: /\.(js|jsx|mjs|cjs|ts|tsx)$/, what: 'a TypeScript suppression' },
  { re: /sonar\.issue\.ignore|sonar\.exclusions/, files: /\.(properties|ya?ml|json)$/, what: 'a SonarQube exclusion' },
  { re: /dotnet_diagnostic\.[A-Za-z0-9]+\.severity\s*=\s*none/, files: /\.editorconfig$/, what: 'a .editorconfig severity downgrade' },
];

function ruleNoSuppression(file, line, text) {
  // Not skipped for comments: `// @ts-ignore` and `// eslint-disable-next-line` are comments,
  // and a comment that silences a linter is exactly what this rule exists to refuse. Skipping
  // comments is what the first draft did wrong — the self-test caught it.
  for (const { re, files, what } of SUPPRESSIONS) {
    if (!files.test(file)) continue;
    if (re.test(text)) {
      fail('suppression', file, line.n, text.trim(),
        `${what}. instructions.md §Code and Git item 4: "Never switch off a linter rule to hide a `
        + 'warning. Fix the code." If the rule itself is wrong, change it in a commit of its own.');
    }
  }
}

// ---- Rule 8 — a closed gap row needs a human and a record ----------------------
// AGENTS.md: "Never invent a threshold, status code, role, enum or time value the brief does
// not supply." A row of aidlc-docs/gap-register.md moves to `answered` only with the date of
// the ruling and the document that carries it. 7 rows are answered; 81 are open and stay open.

function ruleGapRegister(file, lines) {
  if (file !== 'aidlc-docs/gap-register.md') return;
  const known = new Set(
    [...contentOf(file).matchAll(/^\|\s*(GR-\d{3})\s*\|/gm)].map((m) => m[1]),
  );

  for (const line of lines) {
    const row = /^\|\s*(GR-\d{3})\s*\|/.exec(line.text);
    if (row && !known.has(row[1])) {
      fail('gaps', file, line.n, line.text.trim(),
        `${row[1]} is not a row of this register. A question enters the register through its own `
        + 'sections, not through a commit that needs the answer.');
    }
    if (/\|\s*answered\b/.test(line.text) && !/\d{4}-\d{2}-\d{2}/.test(line.text)) {
      fail('gaps', file, line.n, line.text.trim(),
        'an `answered` row carries the date of the ruling and the document that holds it. A row '
        + 'without one was closed by guess, which is what the register exists to prevent.');
    }
  }
}

// ---- Rule 9 — an open question stays marked open in code -----------------------
// A line that answers a GR-nnn without a ruling is the failure this guard exists for. It is a
// note, not a block: a line may legitimately name the id while waiting for the answer.

function rulePendingAnswers(file, lines) {
  if (!/^(src|e2e)\//.test(file)) return;
  for (const line of lines) {
    // A comment naming an open question is the correct way to wait for one — Seeder.cs and
    // SutoliTeesDbContext.cs both say "GR-078 is open". Only a code line can answer a question.
    if (isComment(line.text)) continue;
    const m = /\b(GR-\d{3})\b/.exec(line.text);
    if (!m) continue;
    if (/Blocked:|PENDING|open|not ruled|unanswered|undecided|TODO/i.test(line.text)) continue;
    notes.push(`${file}:${line.n} names ${m[1]} in code without marking it PENDING or Blocked. If `
      + 'that line answers the question, it is a decision no human has made.');
  }
}

// ---- Rule 10 — the OpenAPI document must match the routes ----------------------
// instructions.md:58-60 — the document must be "matching every endpoint the code has".

function ruleOpenApi(file, lines) {
  if (!/^src\/api\/.*\.cs$/.test(file)) return;
  // /health is infrastructure and needs no entry of its own; a business route does.
  const business = lines.some((l) => {
    const m = ROUTE_VERBS.exec(l.text);
    return m && !/^\/health$/.test(m[2]);
  });
  if (!business) return;
  notes.push(`${file} maps a route. Regenerate the document with \`make openapi\` and commit `
    + 'docs/api/openapi.yaml with the route (instructions.md:58-60).');
}

// ---- Self-test -----------------------------------------------------------------
// A guard that never fires is worse than no guard: it teaches the team that drift is safe. Each
// case below is a line that must be refused, and each is followed by the nearest legal line that
// must not be. `node scripts/guard-scope.mjs --selftest` proves the rules still bite.

const SELF_TEST = [
  ['tables', 'src/api/SutoliTees/Data/SutoliTeesDbContext.cs',
    'public DbSet<Order> Orders => Set<Order>();',
    'public DbSet<Lead> Leads => Set<Lead>();'],
  ['tables', 'src/api/SutoliTees/Data/Configurations/OrderConfiguration.cs',
    'builder.ToTable("orders");',
    'builder.ToTable("leads");'],
  ['endpoints', 'src/api/SutoliTees/Endpoints/LeadEndpoints.cs',
    'app.MapDelete("/leads/{id}", (int id) => Results.NoContent());',
    'app.MapPost("/leads", (CreateLeadRequest r) => Results.Created());'],
  ['endpoints', 'src/api/SutoliTees/Endpoints/LeadEndpoints.cs',
    'app.MapGet("/v1/leads", () => Results.Ok());',
    'app.MapGet("/leads", () => Results.Ok());'],
  ['endpoints', 'src/api/SutoliTees/Endpoints/AdminEndpoints.cs',
    'app.MapPost("/admin/reset", () => Results.Ok());',
    'app.MapPost("/attendance/check-in", () => Results.Ok());'],
  ['endpoints', 'src/api/SutoliTees/Endpoints/AuthEndpoints.cs',
    'app.MapGet("/auth/login", () => Results.Ok());',
    'app.MapPost("/auth/login", () => Results.Ok());'],
  ['endpoints', 'src/api/SutoliTees/Endpoints/AuthEndpoints.cs',
    'app.MapDelete("/auth/logout", () => Results.NoContent());',
    'app.MapPost("/auth/logout", () => Results.NoContent());'],
  ['endpoints', 'src/api/SutoliTees/Endpoints/AuthEndpoints.cs',
    'app.MapPost("/auth/me", () => Results.Ok());',
    'app.MapGet("/auth/me", () => Results.Ok());'],
  ['roles', 'src/api/SutoliTees/Auth/Roles.cs',
    'public const string Admin = "administrator";',
    'public const string SalesManager = "sales manager";'],
  ['roles', 'src/api/SutoliTees/Auth/Roles.cs',
    'public const string Manager = "manager";',
    'public const string Owner = "owner";'],
  ['roles', 'src/api/SutoliTees/Data/Configurations/EmployeeConfiguration.cs',
    'builder.Property(e => e.ManagerEmployeeId).HasMaxLength("manager");',
    'builder.Property(e => e.ManagerEmployeeId).HasColumnName("manager");'],
  ['stages', 'src/api/SutoliTees/Domain/Leads/LeadStage.cs',
    'public const string Negotiating = "negotiating";',
    'public const string Quotation = "quotation";'],
  ['clocks', 'src/api/SutoliTees/Domain/Assignment/LeadDeadlineJob.cs',
    'var now = DateTimeOffset.Now;',
    'var now = clock.UtcNow;'],
  ['clocks', 'src/api/SutoliTees/Common/Clock.cs',
    'TimeZoneInfo.FindSystemTimeZoneById("Europe/London");',
    'TimeZoneInfo.FindSystemTimeZoneById("Asia/Dhaka");'],
  ['suppression', 'src/api/SutoliTees/Domain/Leads/Lead.cs',
    '#pragma warning disable CS8618',
    'public string Stage { get; set; } = string.Empty;'],
  ['suppression', 'src/web/src/app/lead-list.component.ts',
    '// eslint-disable-next-line @typescript-eslint/no-explicit-any',
    'const leads: Lead[] = [];'],
  ['suppression', 'src/web/src/app/lead-list.component.ts',
    '// @ts-ignore',
    'const leads: Lead[] = [];'],
];

function selftest() {
  const broken = [];
  for (const [rule, file, bad, good] of SELF_TEST) {
    violations.length = 0;
    for (const r of RULES) r(file, { n: 1, text: bad }, bad);
    const fired = violations.some((v) => v.rule === rule);
    if (!fired) {
      broken.push(`${rule} did NOT refuse: ${bad}`);
      continue;
    }
    violations.length = 0;
    for (const r of RULES) r(file, { n: 1, text: good }, good);
    if (violations.length > 0) {
      broken.push(`${rule} refused a legal line: ${good} — ${violations[0].why}`);
    }
  }

  // Rule 7's file gate, proved in both directions. The first full-tree run refused
  // docs/guard-rails.md because the document's own rule table names every suppression, so the
  // same text must be refused where it bites and accepted where it is only prose.
  const GATE = [
    ['src/api/SutoliTees/Domain/Leads/Lead.cs', true],
    ['docs/guard-rails.md', false],
  ];
  for (const [file, mustFire] of GATE) {
    const text = '#pragma warning disable CS8618';
    violations.length = 0;
    ruleNoSuppression(file, { n: 1, text }, text);
    const fired = violations.some((v) => v.rule === 'suppression');
    if (fired !== mustFire) {
      broken.push(mustFire
        ? `suppression did NOT refuse it in ${file}`
        : `suppression refused prose in ${file} — a suppression cannot bite in a markdown file`);
    }
  }
  violations.length = 0;

  // Rule 6 after ADR 0014: once Program.cs calls UseAuthentication, a business route with no
  // .RequireAuthorization() must be refused, and a route that carries one must pass.
  const authFile = 'src/api/SutoliTees/Endpoints/LeadEndpoints.cs';
  violations.length = 0;
  ruleAuthConnected(authFile,
    [{ n: 1, text: 'app.MapGet("/leads", () => Results.Ok());' }], true);
  if (!violations.some((v) => v.rule === 'auth')) {
    broken.push('auth did NOT refuse a business route with no .RequireAuthorization()');
  }
  violations.length = 0;
  ruleAuthConnected(authFile,
    [{ n: 1, text: 'app.MapGet("/leads", () => Results.Ok()).RequireAuthorization();' }], true);
  if (violations.length > 0) {
    broken.push('auth refused a legal line: app.MapGet("/leads", …).RequireAuthorization();');
  }
  violations.length = 0;
  ruleAuthConnected('src/api/SutoliTees/Endpoints/HealthEndpoints.cs',
    [{ n: 1, text: 'app.MapGet("/health", () => Results.Ok());' }], true);
  if (violations.length > 0) {
    broken.push('auth refused /health — infrastructure is not a business route');
  }
  violations.length = 0;
  ruleAuthConnected('src/api/SutoliTees/Endpoints/AuthEndpoints.cs',
    [{ n: 1, text: 'app.MapPost("/auth/login", () => Results.Ok());' }], true);
  if (violations.length > 0) {
    broken.push('auth refused /auth/login — the sign-in route is infrastructure (ADR 0023)');
  }
  violations.length = 0;
  ruleAuthConnected('src/api/SutoliTees/Endpoints/AuthEndpoints.cs',
    [{ n: 1, text: 'app.MapPost("/auth/logout", () => Results.NoContent());' }], true);
  if (violations.length > 0) {
    broken.push('auth refused /auth/logout — the sign-out route is infrastructure (ADR 0026)');
  }
  violations.length = 0;
  ruleAuthConnected('src/api/SutoliTees/Endpoints/AuthEndpoints.cs',
    [{ n: 1, text: 'app.MapGet("/auth/me", () => Results.Ok());' }], true);
  if (violations.length === 0) {
    broken.push('auth did NOT refuse /auth/me with no .RequireAuthorization() — it is a business route');
  }
  violations.length = 0;
  ruleAuthConnected('src/api/SutoliTees/Endpoints/AuthEndpoints.cs',
    [{ n: 1, text: 'app.MapGet("/auth/me", () => Results.Ok()).RequireAuthorization(RoutePolicies.AllRoles);' }], true);
  if (violations.length > 0) {
    broken.push('auth refused a legal line: app.MapGet("/auth/me", …).RequireAuthorization(…);');
  }
  violations.length = 0;

  if (broken.length > 0) {
    console.error(`\n\x1b[31mguard-scope --selftest: ${broken.length} rule(s) are broken\x1b[0m\n`);
    for (const b of broken) console.error(`  - ${b}`);
    console.error('\nA rule that does not fire is a rule the team stops trusting.\n');
    process.exit(1);
  }
  const total = SELF_TEST.length + GATE.length + 7;
  console.log(`\x1b[36mguard-scope --selftest:\x1b[0m ${total} cases — ${SELF_TEST.length} rule cases, `
    + `${GATE.length} file-gate cases and 7 auth cases — every rule refuses drift and accepts the legal line.`);
  process.exit(0);
}

// ---- Run -----------------------------------------------------------------------

const RULES = [
  ruleTables, ruleEndpoints, ruleRoles, ruleStages,
  ruleClocks, ruleNoSuppression,
];

const RULE_NAMES = {
  tables: 'The eleven tables — no twelfth',
  endpoints: 'The ten endpoints — no new route, no version prefix',
  roles: 'The four roles — spelled as the brief spells them',
  stages: 'The five lead stages — spelled as the SRS spells them',
  clocks: 'Dhaka time — UTC stored, never wall-clock now',
  auth: 'Sign-in is connected — every business route is checked',
  suppression: 'Never switch a rule off',
  gaps: 'A gap row closes only with a ruling and a date',
};

const files = CHECK_ALL ? trackedFiles() : stagedFiles();

if (process.argv.includes('--selftest')) selftest();

if (files.length === 0) {
  console.log('guard-scope: nothing staged, nothing to check.');
  process.exit(0);
}

for (const file of files) {
  const lines = linesOf(file);
  for (const line of lines) {
    for (const rule of RULES) rule(file, line, line.text);
  }
  ruleGapRegister(file, lines);
  rulePendingAnswers(file, lines);
  ruleOpenApi(file, lines);
  ruleAuthConnected(file, lines);
}

if (notes.length > 0) {
  console.log('\n\x1b[33mguard-scope: read these before you commit\x1b[0m');
  for (const n of notes) console.log(`  - ${n}`);
}

if (violations.length === 0) {
  console.log(`\x1b[36mguard-scope:\x1b[0m ${files.length} file(s) checked, no drift from the brief.`);
  process.exit(0);
}

console.error(`\n\x1b[31mguard-scope: ${violations.length} drift(s) from the brief and the rulings\x1b[0m\n`);
for (const v of violations) {
  console.error(`\x1b[31m[${RULE_NAMES[v.rule]}]\x1b[0m ${v.file}:${v.line}`);
  console.error(`    ${v.text}`);
  console.error(`    Why: ${v.why}\n`);
}
console.error('A guard rail is not a suggestion and has no off switch. Fix the code, or change the');
console.error('source that states the rule in a commit of its own.\n');
process.exit(1);
