import { defineConfig, devices } from '@playwright/test';

/**
 * instructions.md §Test item 4 requires browser UI tests, and this config starts the app
 * itself, so `npm --prefix e2e test` needs no separate terminal — the checker's fresh clone
 * runs the same command the developer does.
 *
 * The web server is `docker compose up`, not `ng serve`: the UI tests must exercise the
 * nginx single-origin deployment that ships (docs/adr/0011 — the browser never sees a
 * token because nginx proxies the API on the same origin), and the per-minute worker runs
 * in-process inside the api service, so it is already up.
 *
 * Set E2E_SKIP_WEBSERVER=1 when the stack is already running, so a developer iterating on a
 * test does not pay for a restart every run.
 */
const baseURL = process.env['E2E_BASE_URL'] ?? 'http://localhost:4200';
const skipWebServer = process.env['E2E_SKIP_WEBSERVER'] === '1';

export default defineConfig({
  testDir: './tests',
  fullyParallel: true,
  // A test that fails twice in a row is a real failure; a flaky UI test must not be
  // retried into green. Retries are only allowed on CI, where a shared runner is the
  // likelier cause.
  forbidOnly: !!process.env['CI'],
  retries: process.env['CI'] ? 1 : 0,
  workers: process.env['CI'] ? 2 : undefined,
  reporter: process.env['CI'] ? [['html', { open: 'never' }], ['list']] : [['list']],
  outputDir: 'test-results',

  use: {
    baseURL,
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
    // instruction.md §Code and Git item 6: every screen is readable on a phone. The
    // desktop project below is the primary one; the phone project exists so a layout
    // change that breaks a phone is caught by a test, not by a customer.
    testIdAttribute: 'data-testid',
  },

  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
    {
      name: 'phone',
      use: { ...devices['Pixel 7'] },
    },
  ],

  webServer: skipWebServer
    ? undefined
    : {
        command: 'docker compose up -d --wait',
        // Run from the repository root, not from e2e/ — that is where docker-compose.yml is.
        cwd: '..',
        url: baseURL,
        reuseExistingServer: !process.env['CI'],
        timeout: 180_000,
        stdout: 'pipe',
        stderr: 'pipe',
      },
});
