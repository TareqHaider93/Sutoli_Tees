import { expect, test } from '@playwright/test';

import { definitionOf } from '../support/screen';
import {
  addDays,
  findLeadByCustomer,
  listLeads,
  requireLead,
  signIn,
  signInThroughApi,
} from '../support/sign-in';

/**
 * Story 004 (AC4.1–AC4.3) and the UI checkpoint AC3.2 on the lead detail screen. The scope rule
 * is the server's (ADR 0003; ADR 0012): a record outside scope answers exactly as a record that
 * does not exist, so the screen shows one not-found state for both and names nothing (ADR 0018
 * GR-015).
 */
test.describe('lead detail', () => {
  test('QA-14 shows a customer\'s history alongside the customer', async ({ page, request }) => {
    await signInThroughApi(request, 'owner@example.com');
    const lead = requireLead(await findLeadByCustomer(request, 'Gulshan Garments'));

    await signIn(page, 'owner');
    await page.goto(`/app/leads/${lead.id}`);

    // The customer's own order and the history of who has held the lead are on the one screen.
    await expect(page.getByRole('heading', { level: 2, name: 'Gulshan Garments' })).toBeVisible();
    await expect(definitionOf(page, 'Stage')).toHaveText('contacted');
    await expect(definitionOf(page, 'Salesperson')).toHaveText('Rahim Uddin');
    await expect(definitionOf(page, 'Pieces')).toHaveText('120');

    await expect(page.getByRole('heading', { level: 3, name: 'Who has had this lead' })).toBeVisible();
    await expect(page.getByRole('listitem').filter({ hasText: 'Rahim Uddin, from' })).toHaveCount(1);
  });

  test('QA-17 answers 404 when a salesperson asks for a colleague\'s lead', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const colleagueLead = requireLead(await findLeadByCustomer(request, 'Gulshan Garments'));

    await signIn(page, 'salesperson');
    await page.goto(`/app/leads/${colleagueLead.id}`);

    // The screen reads the same not-found state and names neither the customer nor its owner.
    await expect(page.getByRole('heading', { name: 'This lead does not exist' })).toBeVisible();
    await expect(page.getByText('Gulshan Garments')).toHaveCount(0);
    await expect(page.getByText('Rahim Uddin')).toHaveCount(0);

    // The move route answers 404 for the same id, on the caller's own cookie.
    const moved = await page.request.patch(`/leads/${colleagueLead.id}/stage`, {
      data: { stage: 'quotation', reason: null, amount: null },
    });

    expect(moved.status()).toBe(404);
    expect(await moved.json()).toMatchObject({
      errors: [{ field: 'id', code: 'not_found', message: 'No such lead.' }],
    });
  });

  test('QA-18 answers an out-of-scope record exactly as it answers a nonexistent one', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const colleagueLead = requireLead(await findLeadByCustomer(request, 'Dhanmondi Knitwear'));

    await signIn(page, 'salesperson');
    const missingId = '9f1c2d3e-4b5a-4c6d-8e7f-0a1b2c3d4e5f';

    await page.goto(`/app/leads/${colleagueLead.id}`);
    const outsideScope = await page.getByTestId('state-not-found').innerText();

    await page.goto(`/app/leads/${missingId}`);
    const missing = await page.getByTestId('state-not-found').innerText();

    expect(outsideScope).toBe('This lead does not exist');
    expect(missing).toBe(outsideScope);

    // The two writes answer the same body, so neither reveals that one of the two exists.
    const data = { stage: 'won', reason: null, amount: 1000 };
    const refused = await page.request.patch(`/leads/${colleagueLead.id}/stage`, { data });
    const absent = await page.request.patch(`/leads/${missingId}/stage`, { data });

    expect(refused.status()).toBe(404);
    expect(absent.status()).toBe(404);
    expect(await absent.text()).toBe(await refused.text());
  });

  test('QA-19 answers 404 when a manager asks for a record outside their team', async ({
    page,
    request,
  }) => {
    // No seeded lead belongs to a team other than the one sales manager's, so the record outside
    // the team is an operator's leave request: an operator names no manager (ADR 0012). The
    // screens have no leave surface, so the checkpoint is proved through the browser's own
    // authenticated context — the same cookie, no token.
    await signInThroughApi(request, 'operator1@example.com');
    const day = test.info().project.name === 'phone' ? '2027-06-08' : '2027-06-07';
    const created = await request.post('/leave-requests', {
      data: { start: day, end: addDays(day, 1) },
    });

    expect(created.status()).toBe(201);
    const outsideTeam = (await created.json()) as { id: string };

    await signIn(page, 'sales manager');
    const refused = await page.request.post(`/leave-requests/${outsideTeam.id}/approve`, {
      data: {},
    });
    const absent = await page.request.post(
      '/leave-requests/9f1c2d3e-4b5a-4c6d-8e7f-0a1b2c3d4e5f/approve',
      { data: {} },
    );

    expect(refused.status()).toBe(404);
    expect(absent.status()).toBe(404);
    expect(await absent.text()).toBe(await refused.text());
  });

  test('a lost lead states its reason and a lead with no follow-up says so', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const lead = requireLead(await findLeadByCustomer(request, 'Banani Fashions'));

    await signIn(page, 'owner');
    await page.goto(`/app/leads/${lead.id}`);

    await expect(definitionOf(page, 'Stage')).toHaveText('lost');
    await expect(definitionOf(page, 'Reason it was lost')).toHaveText('Chose a cheaper printer');
    await expect(definitionOf(page, 'Next follow-up')).toHaveText('Not set');
    await expect(definitionOf(page, 'Deadline')).toHaveText(
      new Intl.DateTimeFormat('en-GB', { timeZone: 'UTC', dateStyle: 'long' }).format(
        new Date(`${lead.deadline}T00:00:00Z`),
      ),
    );
  });

  test('a lead that waits names no salesperson and no history', async ({ page, request }) => {
    // QA-96's screen half: a lead nobody eligible could take waits with no owner (ADR 0017
    // GR-049), and the detail says so instead of showing an empty owner. Whether one waits
    // depends on who is checked in when the stack started, so the scenario skips when none does.
    await signInThroughApi(request, 'owner@example.com');
    const page1 = await listLeads(request, { page: 1, size: 100 });
    const waiting = page1.items.find((lead) => lead.ownerName === null);

    test.skip(!waiting, 'an eligible salesperson was checked in, so no lead waits in this run');

    await signIn(page, 'owner');
    await page.goto(`/app/leads/${waiting?.id ?? ''}`);

    await expect(definitionOf(page, 'Salesperson')).toHaveText(
      'Waiting for someone eligible to check in',
    );
    await expect(page.getByText('No one yet')).toBeVisible();
  });
});
