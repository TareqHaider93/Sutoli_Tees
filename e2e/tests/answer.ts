import { Page } from '@playwright/test';

/**
 * Answers for an endpoint the API does not serve yet. When its unit lands, remove the calls and
 * let the flow reach the real API.
 */
export async function answer(page: Page, path: string, status: number, body: unknown): Promise<void> {
  await page.route(
    (url) => url.pathname === path,
    (route) => route.fulfill({ status, json: body }),
  );
}
