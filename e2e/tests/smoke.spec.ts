import { expect, test } from '@playwright/test';

/**
 * The smoke test that proves the whole stack is one origin: nginx serves the Angular build,
 * proxies the API, and the API answers without a token because sign-in is set up but not
 * connected (docs/adr/0011).
 *
 * If this test ever needs a sign-in, the auth deferral has been broken by accident — the
 * connecting commit is a deliberate change, and this test is where it becomes visible.
 */
test.describe('stack smoke', () => {
  test('the front end is served on the same origin as the API', async ({ page, request }) => {
    const response = await page.goto('/');

    expect(response?.status()).toBe(200);
    await expect(page).toHaveTitle(/Sutoli Tees/);
    await expect(page.getByRole('heading', { level: 1, name: 'Sutoli Tees' })).toBeVisible();
  });

  test('the API answers through nginx with no token', async ({ request }) => {
    const response = await request.get('/health');

    expect(response.status()).toBe(200);
    expect(await response.json()).toMatchObject({ status: 'ok' });
  });

  test('an unknown screen route reads the same as an unknown record', async ({ page }) => {
    const response = await page.goto('/app/there-is-no-such-screen');

    expect(response?.status()).toBe(200);
    await expect(page.getByRole('heading', { name: 'This page does not exist' })).toBeVisible();
  });
});
