import { expect, test } from '@playwright/test';

import { messagesOf, signIn, signInAs, signInThroughApi } from '../support/sign-in';

/**
 * Story 002 (AC2.1–AC2.6) on the sign-in screen and the route gate. Every scenario signs in
 * through the screen with a seeded account; no token is read and no `Authorization` header is
 * set, because the credential is the HttpOnly cookie that nginx's same origin carries (ADR 0023
 * GR-090; ADR 0011).
 */
test.describe('sign-in', () => {
  test('QA-07 signs in an employee with their own credentials and knows their role', async ({
    page,
  }) => {
    await signIn(page, 'sales manager');

    // ADR 0013: the shell shows the lead list to the owner and the sales manager, and "My target"
    // to the sales manager and the salesperson. The session is in memory, so this is read before
    // any reload.
    const nav = page.getByRole('navigation', { name: 'Main' });
    await expect(nav.getByRole('link', { name: 'Leads' })).toBeVisible();
    await expect(nav.getByRole('link', { name: 'My target' })).toBeVisible();
    await expect(nav.getByRole('link', { name: 'Roster' })).toBeVisible();

    // The shell states no role, so the role is proved by the surface the server lets this caller
    // open: `GET /targets/me` admits the sales manager and refuses the owner and the operator.
    await page.goto('/app/target');
    await expect(page.getByRole('heading', { level: 2, name: 'My monthly target' })).toBeVisible();
  });

  test('QA-09 answers 401 to an unsigned caller on every route', async ({ request }) => {
    const reads = ['/leads', '/roster', '/targets/me', '/reports/leads'];
    const writes = [
      '/leads',
      '/roster-entries',
      '/attendance/check-in',
      '/attendance/check-out',
      '/leave-requests',
    ];

    for (const path of reads) {
      const response = await request.get(path);

      expect(response.status(), `GET ${path}`).toBe(401);
      expect(await messagesOf(response)).toEqual(['Sign in to continue.']);
    }

    for (const path of writes) {
      const response = await request.post(path, { data: {} });

      expect(response.status(), `POST ${path}`).toBe(401);
      expect(await messagesOf(response)).toEqual(['Sign in to continue.']);
    }
  });

  test('QA-10 refuses a route the caller\'s role does not allow', async ({ page }) => {
    await signIn(page, 'operator');

    // ADR 0013: an operator may read the roster and check in, and never opens the lead list or
    // the target, so the shell hides both links.
    const nav = page.getByRole('navigation', { name: 'Main' });
    await expect(nav.getByRole('link', { name: 'Leads' })).toHaveCount(0);
    await expect(nav.getByRole('link', { name: 'My target' })).toHaveCount(0);

    // The server refuses the write the matrix denies, with the cookie the browser holds.
    const refused = await page.request.post('/roster-entries', {
      data: {
        employeeId: '11111111-1111-4111-8111-111111111111',
        date: '2027-06-07',
        shiftId: '11111111-1111-4111-8111-111111111111',
      },
    });

    expect(refused.status()).toBe(403);
    expect(await messagesOf(refused)).toEqual(['This action is not allowed for your role.']);
  });

  test('QA-11 does not reveal whether a login identifier exists on a wrong password', async ({
    page,
  }) => {
    const show = async (email: string): Promise<string[]> => {
      await page.goto('/app/sign-in');
      await page.getByLabel('Email address').fill(email);
      await page.getByLabel('Password').fill('Not-The-Password-1!');
      await page.getByRole('button', { name: 'Sign in' }).click();

      const alerts = page.getByRole('alert');
      await expect(alerts.filter({ hasText: 'Sign in to continue.' })).toHaveCount(1);

      return (await alerts.allInnerTexts()).map((text) => text.trim()).filter((text) => text !== '');
    };

    const known = await show('karim@example.com');
    const unknown = await show('nobody@example.com');

    // ADR 0023: a wrong password and an unknown email answer the same 401, so the screen says the
    // same one thing and names neither the email nor the password as the cause.
    expect(known).toEqual(['Sign in to continue.']);
    expect(unknown).toEqual(known);
  });

  test('QA-12 refuses a role-forbidden route when called without the browser', async ({
    request,
  }) => {
    await signInThroughApi(request, 'operator1@example.com');

    const refused = await request.post('/roster-entries', {
      data: {
        employeeId: '11111111-1111-4111-8111-111111111111',
        date: '2027-06-07',
        shiftId: '11111111-1111-4111-8111-111111111111',
      },
    });

    expect(refused.status()).toBe(403);
    expect(await messagesOf(refused)).toEqual(['This action is not allowed for your role.']);
  });

  test('a missing email and password are refused per field, not with a 401', async ({ page }) => {
    await page.goto('/app/sign-in');
    await page.getByRole('button', { name: 'Sign in' }).click();

    // The server answers 422 naming both fields; the screen puts each message beside its own.
    await expect(page.locator('#email-error')).toHaveText('The email address is required.');
    await expect(page.locator('#password-error')).toHaveText('The password is required.');
  });

  test('a signed-in caller stays signed in on a reload, and the shell says who they are', async ({
    page,
  }) => {
    await signInAs(page, 'owner@example.com');

    // The session is in memory only (ADR 0023 GR-090), so a reload forgets the role; the cookie
    // still authenticates, and `GET /auth/me` tells the shell who holds it (ADR 0026).
    await page.goto('/app/leads');
    await expect(page.getByRole('heading', { level: 2, name: 'Leads' })).toBeVisible();
    await expect(page.getByRole('columnheader', { name: 'Customer' })).toBeVisible();
    await expect(page.getByTestId('signed-in-as')).toHaveText('Tareq Rahman, owner');
  });

  test('signing out clears the cookie and the next call answers 401', async ({ page }) => {
    await signIn(page, 'sales manager');

    const nav = page.getByRole('navigation', { name: 'Main' });
    await expect(nav.getByRole('button', { name: 'Sign out' })).toBeVisible();
    await nav.getByRole('button', { name: 'Sign out' }).click();

    await page.waitForURL(/\/app\/sign-in$/);
    await expect(nav.getByRole('link', { name: 'Sign in' })).toBeVisible();
    await expect(page.getByTestId('signed-in-as')).toHaveCount(0);

    // The cookie is gone, so the browser carries no credential (ADR 0026).
    const refused = await page.request.get('/roster');
    expect(refused.status()).toBe(401);
    expect(await messagesOf(refused)).toEqual(['Sign in to continue.']);

    const me = await page.request.get('/auth/me');
    expect(me.status()).toBe(401);
  });

  test('a direct URL to a surface the role may not open is refused by the server', async ({
    page,
  }) => {
    await signIn(page, 'operator');

    // A reload forgets the in-memory role, so the visibility guard no longer hides the screen;
    // the server refuses the read and the screen shows the server's own message, never a crash.
    await page.goto('/app/leads');
    await expect(page.getByTestId('state-error')).toContainText(
      'This action is not allowed for your role.',
    );
  });
});
