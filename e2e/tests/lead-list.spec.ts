import { expect, test } from '@playwright/test';

import { listLeads, signIn, signInThroughApi } from '../support/sign-in';

/**
 * Story 004 (AC4.4, AC4.5) and the paging pattern of AC1.5 on the lead list, which also carries
 * the lead report (ADR 0019 GR-074). The list is read through the screen; the pager arithmetic is
 * the server's (`PageResult<T>`, ADR 0025) and the screen shows what it is sent.
 *
 * Every locator is scoped to the region it belongs to, because the report on the same screen
 * repeats a customer name as a link and a salesperson name as a row heading.
 */
test.describe('lead list', () => {
  test('QA-20 lists only the caller\'s own leads', async ({ page }) => {
    await signIn(page, 'salesperson');
    await page.goto('/app/leads');

    const leads = page.getByRole('region', { name: 'Leads' });
    await expect(leads).toBeVisible();

    // Karim is a salesperson: his own leads, and nobody else's (ADR 0012). The page is read from
    // the browser's own cookie, so the two views are the same caller's.
    const own = await listLeads(page.request, { size: 100 });

    for (const lead of own.items) {
      await expect(leads.getByRole('link', { name: lead.customerName, exact: true })).toBeVisible();
    }

    // A colleague's seeded lead is not on the screen at all.
    await expect(leads.getByRole('link', { name: 'Gulshan Garments', exact: true })).toHaveCount(0);
    await expect(leads.getByText('Rahim Uddin')).toHaveCount(0);
  });

  test('QA-21 applies the owner\'s scope when the owner asks for another person\'s record', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'karim@example.com');
    const karim = await listLeads(request, { size: 100 });
    const one = karim.items[0];

    await signIn(page, 'owner');
    await page.goto('/app/leads');

    // ADR 0012: the owner is outside the ownership scope and reads every record, so a lead that
    // belongs to a salesperson is on the owner's list and opens on the owner's screen.
    const leads = page.getByRole('region', { name: 'Leads' });
    await leads.getByRole('link', { name: one.customerName, exact: true }).first().click();

    await expect(page).toHaveURL(new RegExp(`/app/leads/${one.id}$`));
    await expect(page.getByRole('heading', { level: 2, name: one.customerName })).toBeVisible();

    // The same filter the salesperson reads answers the same record to the owner.
    const asOwner = await listLeads(page.request, { search: one.customerName });
    expect(asOwner.items.map((lead) => lead.id)).toEqual([one.id]);
  });

  test('QA-05 pages a list of employees that outgrows one page', async ({ page, request }) => {
    await signInThroughApi(request, 'owner@example.com');

    // The server pages the list: two pages of two never repeat a row and the totals add up.
    const first = await listLeads(request, { page: 1, size: 2 });
    const second = await listLeads(request, { page: 2, size: 2 });

    expect(first.size).toBe(2);
    expect(first.page).toBe(1);
    expect(second.page).toBe(2);
    expect(first.total).toBe(second.total);
    expect(first.totalPages).toBe(Math.ceil(first.total / 2));
    expect(second.items.map((lead) => lead.id)).not.toEqual(first.items.map((lead) => lead.id));

    await signIn(page, 'owner');
    await page.goto('/app/leads');

    // The screen shows the pager the server's own page states, and offers the next page exactly
    // when the server says there is one.
    const pager = page.getByRole('status').filter({ hasText: /^Page \d+ of \d+, \d+ leads$/ });
    const text = await pager.innerText();
    const stated = /^Page 1 of (\d+), (\d+) leads$/.exec(text);

    expect(stated).not.toBeNull();
    const pages = Number(stated?.[1]);
    const total = Number(stated?.[2]);

    expect(pages).toBe(Math.ceil(total / 20));
    await expect(page.getByRole('link', { name: 'Next page' })).toHaveCount(pages > 1 ? 1 : 0);
    await expect(page.getByRole('link', { name: 'Previous page' })).toHaveCount(0);
  });

  test('the stage filter narrows the list through the address and Back returns to it', async ({
    page,
  }) => {
    await signIn(page, 'owner');
    await page.goto('/app/leads');

    const leads = page.getByRole('region', { name: 'Leads' });
    await page.getByLabel('Stage').selectOption('won');
    await page.getByRole('button', { name: 'Show leads' }).click();

    await expect(page).toHaveURL(/stage=won/);
    await expect(leads.getByRole('link', { name: 'Motijheel Textiles', exact: true })).toBeVisible();
    await expect(leads.getByRole('link', { name: 'Gulshan Garments', exact: true })).toHaveCount(0);

    // The narrowed list offers the way back, and the address is the whole filter.
    await page.getByRole('link', { name: 'Clear the search' }).click();
    await expect(page).toHaveURL(/\/app\/leads$/);
    await expect(leads.getByRole('link', { name: 'Gulshan Garments', exact: true })).toBeVisible();
  });

  test('a search that matches nothing states it, with no filler text', async ({ page }) => {
    await signIn(page, 'owner');
    await page.goto('/app/leads');

    await page.getByLabel('Customer name').fill('no-such-customer-9f1c');
    await page.getByRole('button', { name: 'Show leads' }).click();

    await expect(page.getByRole('status').filter({ hasText: 'No leads match' })).toHaveText(
      'No leads match',
    );
  });

  test('the report of the month reads the server\'s counts', async ({ page, request }) => {
    await signInThroughApi(request, 'owner@example.com');
    const report = await request.get('/reports/leads');
    const body = (await report.json()) as {
      month: string;
      salespeople: { name: string; won: number; open: number; lost: number }[];
      firstContacts: { leadId: string; customerName: string; speed: string | null }[];
    };

    await signIn(page, 'owner');
    await page.goto('/app/leads');

    await expect(
      page.getByRole('heading', { level: 3, name: 'The report for the month' }),
    ).toBeVisible();

    const people = page.getByRole('region', { name: 'Salespeople' });
    for (const person of body.salespeople) {
      const row = people.getByRole('row').filter({ hasText: person.name });
      await expect(row).toContainText(String(person.won));
      await expect(row).toContainText(String(person.open));
      await expect(row).toContainText(String(person.lost));
    }

    // A lead nobody has contacted says so rather than showing a zero speed.
    const never = body.firstContacts.find((contact) => contact.speed === null);
    if (never) {
      const speeds = page.getByRole('region', { name: 'First-contact speed' });
      await expect(
        speeds.getByRole('row').filter({ hasText: never.customerName }).first(),
      ).toContainText('Not contacted yet');
    }
  });

  test('a salesperson reads the list but never the report the matrix denies', async ({ page }) => {
    await signIn(page, 'salesperson');
    await page.goto('/app/leads');

    // ADR 0013: `GET /reports/leads` admits the owner and the sales manager only, so the report
    // panel states the server's own message while the salesperson's own leads still list.
    await expect(page.getByTestId('state-error')).toContainText(
      'This action is not allowed for your role.',
    );
    await expect(page.getByRole('region', { name: 'Leads' })).toBeVisible();

    const refused = await page.request.get('/reports/leads');
    expect(refused.status()).toBe(403);
  });
});
