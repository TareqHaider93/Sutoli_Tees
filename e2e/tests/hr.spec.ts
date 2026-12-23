import { expect, Page, test } from '@playwright/test';

/**
 * The HR endpoints do not exist yet, so the browser answers for them. When units 003 and 005
 * land, remove `answer` and let these flows reach the real API.
 */
async function answer(page: Page, path: string, status: number, body: unknown): Promise<void> {
  await page.route(
    (url) => url.pathname === path,
    (route) => route.fulfill({ status, json: body }),
  );
}

const ROSTER = {
  shifts: [
    { id: 'day', startsAt: '10:00', endsAt: '16:00' },
    { id: 'evening', startsAt: '16:00', endsAt: '22:00' },
  ],
  days: ['20', '21', '22', '23', '24', '25', '26'].map((day) => ({
    date: `2026-12-${day}`,
    entries: [{ employeeId: '7', employeeName: 'মোহাম্মদ রহিম উদ্দিন', shiftId: 'day' }],
  })),
};

test.describe('HR screens', () => {
  test('a roster refusal is shown as an error, using only the keyboard', async ({ page }) => {
    await answer(page, '/roster', 200, ROSTER);
    await answer(page, '/roster-entries', 422, {
      errors: [{ field: 'employeeId', code: 'on_leave', message: 'On approved leave that day' }],
    });
    await page.goto('/app/roster');

    await page.getByLabel('Employee ID').focus();
    await page.keyboard.type('7');
    await page.keyboard.press('Enter');

    await expect(page.getByLabel('Employee ID')).toHaveAccessibleDescription(
      'On approved leave that day',
    );
  });

  test('checking in keeps the keyboard focus on the button', async ({ page }) => {
    await answer(page, '/attendance/check-in', 200, {
      checkedInAt: '2026-12-23T04:02:00Z',
      checkedOutAt: null,
    });
    await page.goto('/app/attendance');

    const checkIn = page.getByRole('button', { name: 'Check in' });
    await checkIn.focus();
    await page.keyboard.press('Enter');

    await expect(page.getByText('Checked in: 23 December 2026 at 10:02')).toBeVisible();
    await expect(checkIn).toBeFocused();
  });

  test('every HR screen fits the width of the device', async ({ page }) => {
    await answer(page, '/roster', 200, ROSTER);
    await answer(page, '/targets/me', 200, {
      month: '2026-12',
      target: '500000',
      wonRevenue: '320000',
    });

    for (const [path, content] of [
      ['roster', 'মোহাম্মদ রহিম উদ্দিন'],
      ['attendance', 'Not checked in'],
      ['target', '৳5,00,000'],
    ]) {
      await page.goto(`/app/${path}`);
      await expect(page.getByText(content).first()).toBeVisible();

      const overflow = await page.evaluate(
        () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
      );
      expect(overflow, path).toBeLessThanOrEqual(0);
      await page.screenshot({ path: test.info().outputPath(`${path}.png`), fullPage: true });
    }
  });
});
