import { expect, test } from '@playwright/test';

/**
 * The smoke test that proves the whole stack is one origin: nginx serves the Angular build and
 * proxies the API (docs/adr/0011). `/health` stays anonymous while every business route answers
 * 401 to a caller with no cookie (ADR 0014, ADR 0023) — `sign-in.spec.ts` proves that.
 */
test.describe('stack smoke', () => {
  test('the front end is served on the same origin as the API', async ({ page }) => {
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
