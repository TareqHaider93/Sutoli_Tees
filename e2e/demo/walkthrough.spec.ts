import { expect, test } from '@playwright/test';

import { banglaDigits, definitionOf } from '../support/screen';
import {
  addDays,
  dhakaToday,
  listLeads,
  mondayOf,
  readRoster,
  runningShift,
  signIn,
  signInAs,
  signInThroughApi,
  FIRST_SHIFT_ID,
  SECOND_SHIFT_ID,
  type RosterEntryItem,
} from '../support/sign-in';

/**
 * The walkthrough `node scripts/stack.mjs demo` records: one browser at desktop size, one story
 * after another, from signing in to signing out. It is not a second copy of the suites in
 * ../tests — those check one rule at a time; this one shows the business in the order a person
 * walks it, so every step is a screen a customer would see.
 *
 * It runs only under E2E_DEMO=1, because playwright.config.ts points testDir here, and it runs
 * against the seed the demo command starts from — the volume is deleted first, so today's roster,
 * leave and check-ins are the seeded ones. A step that needs a shift to be running skips itself
 * when none is, rather than assert something this hour cannot show.
 *
 * Two use cases of the design have no surface to walk: editing an existing lead's details has no
 * route, and the in-app notices have no screen (aidlc-docs/inception/application-design/
 * use-cases.md). Leave has no screen either, so its step is the route itself.
 */

/** The seeded roster entry a step needs; a missing one is a broken seed, not a skip. */
function requireEntry(entry: RosterEntryItem | undefined): RosterEntryItem {
  if (!entry) {
    throw new Error('The seeded roster entry this step needs is not in the database.');
  }

  return entry;
}

test.describe('the business, end to end', () => {
  test('the owner signs in and the shell says who they are', async ({ page }) => {
    await signIn(page, 'owner');

    const nav = page.getByRole('navigation', { name: 'Main' });
    await expect(nav.getByRole('link', { name: 'Leads' })).toBeVisible();
    await expect(nav.getByRole('link', { name: 'Roster' })).toBeVisible();
    await expect(nav.getByRole('link', { name: 'Check-in and check-out' })).toBeVisible();

    // The owner reads no target of their own, so the shell does not offer one (ADR 0013).
    await expect(nav.getByRole('link', { name: 'My target' })).toHaveCount(0);
    await expect(page.getByTestId('signed-in-as')).toHaveText('Tareq Rahman, owner');
  });

  test('the weekly roster shows the seeded week, an empty week, and one added entry', async ({
    page,
    request,
  }) => {
    await signIn(page, 'owner');

    const table = page.getByRole('table');
    await expect(page.getByRole('heading', { level: 2, name: 'Weekly roster' })).toBeVisible();

    // The day column and one column per shift (ADR 0016 GR-027).
    await expect(page.getByRole('columnheader')).toHaveCount(3);
    await expect(table.getByText('Jamal Uddin').first()).toBeVisible();

    // The week after the seeded one has nobody in it, and the screen says so.
    await page.getByRole('button', { name: 'Next week' }).click();
    await expect(page.getByTestId('state-empty')).toContainText('No one is rostered this week');
    await page.getByRole('button', { name: 'Previous week' }).click();
    await expect(table.getByText('Jamal Uddin').first()).toBeVisible();

    // A roster entry for a day nobody is rostered on: the Saturday of this week.
    const week = await readRoster(page.request);
    const someone = requireEntry(
      week.days.flatMap((day) => day.entries).find((entry) => entry.employeeName === 'Jamal Uddin'),
    );
    const saturday = addDays(mondayOf(dhakaToday()), 5);

    await page.getByLabel('Employee ID').fill(someone.employeeId);
    await page.getByLabel('Day').selectOption(saturday);
    await page.getByLabel('Shift').selectOption(SECOND_SHIFT_ID);

    const added = page.waitForResponse(
      (response) =>
        response.url().endsWith('/roster-entries') && response.request().method() === 'POST',
    );
    await page.getByRole('button', { name: 'Add to roster' }).click();

    expect((await added).status()).toBe(201);

    // The entry is in the week the screen reads, not only in the answer to the write.
    const after = await readRoster(page.request);
    const stored = after.days.find((day) => day.date === saturday)?.entries ?? [];
    expect(stored.map((entry) => entry.employeeId)).toContain(someone.employeeId);

    // The seeded senior salesperson is on approved leave today, so the same form refuses her.
    const salma = await signInThroughApi(request, 'salma@example.com');

    await page.getByLabel('Employee ID').fill(salma.employeeId);
    await page.getByLabel('Day').selectOption(dhakaToday());
    await page.getByLabel('Shift').selectOption(FIRST_SHIFT_ID);
    await page.getByRole('button', { name: 'Add to roster' }).click();

    await expect(page.locator('#employeeId-error')).toHaveText(
      'This person is on approved leave that day.',
    );
  });

  test('the lead list shows the seeded leads, the report of the month and two leads in full', async ({
    page,
  }) => {
    await signIn(page, 'owner');
    await page.goto('/app/leads');

    const leads = page.getByRole('region', { name: 'Leads' });
    await expect(leads.getByRole('link', { name: 'Gulshan Garments', exact: true })).toBeVisible();
    await expect(leads.getByRole('link', { name: 'Motijheel Textiles', exact: true })).toBeVisible();
    await expect(
      page.getByRole('status').filter({ hasText: /^Page \d+ of \d+, \d+ leads$/ }),
    ).toBeVisible();

    // The report sits under the list: this month's counts and each lead's first-contact speed.
    await expect(
      page.getByRole('heading', { level: 3, name: 'The report for the month' }),
    ).toBeVisible();
    await expect(page.getByRole('region', { name: 'Salespeople' })).toBeVisible();
    await expect(page.getByRole('region', { name: 'First-contact speed' })).toBeVisible();

    // A lead in play: its stage, who holds it, and every owner it has had.
    await leads.getByRole('link', { name: 'Gulshan Garments', exact: true }).click();

    await expect(page.getByRole('heading', { level: 2, name: 'Gulshan Garments' })).toBeVisible();
    await expect(definitionOf(page, 'Stage')).toHaveText('contacted');
    await expect(definitionOf(page, 'Salesperson')).toHaveText('Rahim Uddin');
    await expect(page.getByRole('heading', { level: 3, name: 'Who has had this lead' })).toBeVisible();

    // A closed lead: the reason it was lost is kept with it.
    await page.getByRole('link', { name: 'Back to all leads' }).click();
    await page
      .getByRole('region', { name: 'Leads' })
      .getByRole('link', { name: 'Banani Fashions', exact: true })
      .click();

    await expect(definitionOf(page, 'Stage')).toHaveText('lost');
    await expect(definitionOf(page, 'Reason it was lost')).toHaveText('Chose a cheaper printer');
  });

  test('a lead named in Bangla is created, moved to won and found by part of its name', async ({
    page,
  }) => {
    await signIn(page, 'owner');

    const customerName = `সুতলী টি-শার্ট ${banglaDigits(String(Date.now()))}`;

    await page.goto('/app/leads/new');
    await page.getByLabel('Customer name').fill(customerName);
    await page.getByLabel('Pieces').fill('60');
    await page.getByLabel('Sizes').fill('M, L');
    await page.getByLabel('Colours').fill('white');
    await page.getByLabel('Deadline').fill(addDays(dhakaToday(), 21));
    await page.getByRole('button', { name: 'Save the lead' }).click();

    // The editor answers with the stored lead and opens it.
    await expect(page.getByRole('heading', { level: 2, name: customerName })).toBeVisible();
    await expect(definitionOf(page, 'Stage')).toHaveText('new');

    // Forward only, and a won lead needs its amount (ADR 0021 GR-087; ADR 0019 GR-056).
    await page.getByLabel('New stage').selectOption('contacted');
    await page.getByRole('button', { name: 'Move the lead' }).click();
    await expect(definitionOf(page, 'Stage')).toHaveText('contacted');

    await page.getByLabel('New stage').selectOption('quotation');
    await page.getByRole('button', { name: 'Move the lead' }).click();
    await expect(definitionOf(page, 'Stage')).toHaveText('quotation');

    await page.getByLabel('New stage').selectOption('won');
    await page.getByLabel('Amount in taka').fill('120000');
    await page.getByRole('button', { name: 'Move the lead' }).click();
    await expect(definitionOf(page, 'Stage')).toHaveText('won');

    // The name is stored as it was written, and part of it finds the lead again.
    await page.goto('/app/leads');
    await page.getByLabel('Customer name').fill('টি-শার্ট');
    await page.getByRole('button', { name: 'Show leads' }).click();

    await expect(
      page.getByRole('region', { name: 'Leads' }).getByRole('link', { name: customerName }),
    ).toBeVisible();
  });

  test('a salesperson reads their own target and the revenue they have won', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'farhan@example.com');

    const answer = await request.get('/targets/me');
    expect(answer.status()).toBe(200);
    const target = (await answer.json()) as {
      month: string;
      target: string | null;
      wonRevenue: string;
    };

    await signInAs(page, 'farhan@example.com');
    await page.goto('/app/target');

    await expect(page.getByRole('heading', { level: 2, name: 'My monthly target' })).toBeVisible();

    // The screen adds the taka sign and the lakh grouping to the server's plain decimal text, so
    // the two figures are compared without the sign and the separators.
    const shown = (await page.locator('section.panel .figure').allInnerTexts()).map((text) =>
      text.replace(/[^\d.]/g, ''),
    );

    if (target.target === null) {
      await expect(page.getByTestId('state-empty')).toContainText('No target set for this month');
      expect(shown).toEqual([target.wonRevenue]);
    } else {
      expect(shown).toEqual([target.wonRevenue, target.target]);
      await expect(page.locator('label[for="reached"]')).toContainText('% of the target reached');
    }
  });

  test('leave is asked for, approved, and no lead moves with it', async ({ page, request }) => {
    await signInThroughApi(request, 'karim@example.com');

    const start = addDays(dhakaToday(), 30);
    const asked = await request.post('/leave-requests', {
      data: { start, end: addDays(start, 1) },
    });

    expect(asked.status()).toBe(201);
    const leave = (await asked.json()) as { id: string; status: string };
    expect(leave.status).toBe('pending');

    await signIn(page, 'owner');
    const before = await listLeads(page.request, { size: 100 });

    const approved = await page.request.post(`/leave-requests/${leave.id}/approve`, { data: {} });

    expect(approved.status()).toBe(200);
    expect(((await approved.json()) as { status: string }).status).toBe('approved');

    // Approving leave touches that table alone and moves no lead (ADR 0017 GR-040).
    const after = await listLeads(page.request, { size: 100 });
    expect(after.items.map((lead) => lead.id)).toEqual(before.items.map((lead) => lead.id));
  });

  test('an operator rostered for the running shift checks in and checks out', async ({ page }) => {
    const running = runningShift();

    test.skip(running === null, 'no shift is running now, so the server refuses every check-in');

    // The seed alternates the six operators over the two shifts (Data/Seed/SeedToday.cs).
    const onShift = running === 'first' ? 'operator1@example.com' : 'operator2@example.com';

    await signInAs(page, onShift);
    await page.goto('/app/attendance');

    const today = page.getByRole('region', { name: 'Today' });
    await expect(
      page.getByRole('heading', { level: 2, name: 'Check-in and check-out' }),
    ).toBeVisible();
    await expect(today.getByRole('status')).toContainText('Not checked in');

    const checkedIn = page.waitForResponse(
      (response) =>
        response.url().endsWith('/attendance/check-in') && response.request().method() === 'POST',
    );
    await page.getByRole('button', { name: 'Check in' }).click();

    expect((await checkedIn).status()).toBe(201);
    await expect(today.getByRole('status')).toContainText('Checked in:');

    const checkedOut = page.waitForResponse((response) =>
      response.url().endsWith('/attendance/check-out'),
    );
    await page.getByRole('button', { name: 'Check out' }).click();

    expect((await checkedOut).status()).toBe(200);
    await expect(today.getByRole('status')).toContainText('Checked out:');
  });

  test('an operator on the other shift is refused, and may not open the lead list', async ({
    page,
  }) => {
    const offShift = runningShift() === 'second' ? 'operator1@example.com' : 'operator2@example.com';

    await signInAs(page, offShift);
    await page.goto('/app/attendance');

    const refused = page.waitForResponse((response) =>
      response.url().endsWith('/attendance/check-in'),
    );
    await page.getByRole('button', { name: 'Check in' }).click();

    // No shift running at all answers the same refusal, so this step holds at any hour.
    expect((await refused).status()).toBe(422);
    await expect(page.getByRole('region', { name: 'Today' }).getByRole('alert')).toContainText(
      'You are not rostered for a shift that is running now.',
    );

    // A reload forgets the in-memory role, so the server answers for itself (ADR 0013).
    await page.goto('/app/leads');
    await expect(page.getByTestId('state-error')).toContainText(
      'This action is not allowed for your role.',
    );
  });

  test('signing out clears the cookie and the next call answers 401', async ({ page }) => {
    await signIn(page, 'owner');

    const nav = page.getByRole('navigation', { name: 'Main' });
    await nav.getByRole('button', { name: 'Sign out' }).click();

    await page.waitForURL(/\/app\/sign-in$/);
    await expect(nav.getByRole('link', { name: 'Sign in' })).toBeVisible();
    await expect(page.getByTestId('signed-in-as')).toHaveCount(0);

    const refused = await page.request.get('/roster');
    expect(refused.status()).toBe(401);
  });
});
