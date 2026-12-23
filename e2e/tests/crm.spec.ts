import { expect, test } from '@playwright/test';

import { answer } from './answer';

const LEAD = {
  id: '12',
  customerName: 'ঢাকা ট্রেডার্স লিমিটেড',
  quantity: 300,
  sizes: 'M 100, L 200',
  colours: 'Navy, white',
  deadline: '2027-01-14',
  stage: 'quotation',
  lostReason: null,
  ownerName: 'Karim Chowdhury',
  nextFollowUp: '2026-12-27',
  owners: [{ ownerName: 'Karim Chowdhury', changedAt: '2026-12-20T04:00:00Z' }],
};
const PAGE = { items: [LEAD], page: 1, size: 20, total: 45, totalPages: 3 };

test.describe('CRM screens', () => {
  test('a lead is created using only the keyboard and then opened', async ({ page }) => {
    await page.route(
      (url) => url.pathname === '/leads',
      (route) => route.fulfill({ json: route.request().method() === 'POST' ? LEAD : PAGE }),
    );
    await page.goto('/app/leads/new');

    await page.getByLabel('Customer name').focus();
    await page.keyboard.type(LEAD.customerName);
    await page.keyboard.press('Tab');
    await page.keyboard.type('300');
    await page.keyboard.press('Enter');

    await expect(page).toHaveURL(/\/app\/leads\/12$/);
    await expect(page.getByRole('heading', { name: LEAD.customerName })).toBeVisible();
  });

  test('Back returns to the same page of the same filtered list', async ({ page }) => {
    await answer(page, '/leads', 200, PAGE);
    await page.goto('/app/leads');

    await page.getByLabel('Stage').selectOption('quotation');
    await page.getByRole('button', { name: 'Show leads' }).click();
    await page.getByRole('link', { name: 'Next page' }).click();
    await expect(page).toHaveURL(/stage=quotation&page=2$/);

    await page.getByRole('link', { name: LEAD.customerName }).click();
    await expect(page.getByRole('heading', { name: LEAD.customerName })).toBeVisible();
    await page.goBack();

    await expect(page).toHaveURL(/stage=quotation&page=2$/);
    await expect(page.getByLabel('Stage')).toHaveValue('quotation');
  });

  test('every CRM screen fits the width of the device', async ({ page }) => {
    await answer(page, '/leads', 200, PAGE);
    await answer(page, '/reports/leads', 200, {
      month: '2026-12',
      salespeople: [{ name: 'Karim Chowdhury', won: 2, open: 3, lost: 1 }],
      firstContacts: [{ leadId: '12', customerName: LEAD.customerName, speed: null }],
    });

    for (const [path, content] of [
      ['leads', LEAD.customerName],
      ['leads/new', 'Save the lead'],
      ['leads/12', 'Who has had this lead'],
      ['lead-report', 'Not contacted yet'],
    ]) {
      await page.goto(`/app/${path}`);
      await expect(page.getByText(content).first()).toBeVisible();

      const overflow = await page.evaluate(
        () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
      );
      expect(overflow, path).toBeLessThanOrEqual(0);
    }
  });
});
