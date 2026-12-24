import { expect, test, type Page } from '@playwright/test';

import { definitionOf, uniqueSuffix } from '../support/screen';
import {
  addDays,
  createLeadThroughApi,
  dhakaToday,
  listLeads,
  signIn,
  signInThroughApi,
  type LeadItem,
  type NewLeadBody,
} from '../support/sign-in';

/**
 * Stories 005 and 006 (AC5.1–AC5.4, AC6.1–AC6.6) and the assignment checkpoints of stories 016
 * and 019, on the lead editor and on the stage form of the lead detail screen. Every scenario
 * creates its own lead, because no route deletes one and the seeded leads are the demo's rows.
 *
 * Who owns a new lead is the server's decision (ADR 0017): the lead goes to the best eligible
 * salesperson, or waits when nobody eligible is checked in. Which of the two happens depends on
 * the hour the stack was started, so a scenario that needs one outcome skips when the other is
 * true rather than assert a rule this run cannot show.
 */

const SALESPERSON_LOGIN: Record<string, string> = {
  'Karim Ahmed': 'karim@example.com',
  'Salma Akter': 'salma@example.com',
  'Rahim Uddin': 'rahim@example.com',
  'Nabila Islam': 'nabila@example.com',
  'Farhan Hossain': 'farhan@example.com',
};

const SENIOR_SALESPEOPLE = ['Karim Ahmed', 'Salma Akter'];

function aNewLead(quantity: number): NewLeadBody {
  return {
    customerName: `Editor ${uniqueSuffix()}`,
    quantity,
    sizes: 'M 100, L 200',
    colours: 'navy, white',
    deadline: addDays(dhakaToday(), 30),
  };
}

async function createThroughTheForm(page: Page, body: NewLeadBody): Promise<LeadItem> {
  await page.goto('/app/leads/new');
  await page.getByLabel('Customer name').fill(body.customerName);
  await page.getByLabel('Pieces').fill(String(body.quantity));
  await page.getByLabel('Sizes').fill(body.sizes);
  await page.getByLabel('Colours').fill(body.colours);
  await page.getByLabel('Deadline').fill(body.deadline);

  const answered = page.waitForResponse(
    (response) => response.url().endsWith('/leads') && response.request().method() === 'POST',
  );
  await page.getByRole('button', { name: 'Save the lead' }).click();

  return (await (await answered).json()) as LeadItem;
}

async function moveThroughTheForm(
  page: Page,
  stage: string,
  extra: { reason?: string; amount?: string } = {},
): Promise<number> {
  await page.getByLabel('New stage').selectOption(stage);

  if (extra.reason !== undefined) {
    await page.getByLabel('Reason it was lost').fill(extra.reason);
  }

  if (extra.amount !== undefined) {
    await page.getByLabel('Amount in taka').fill(extra.amount);
  }

  const answered = page.waitForResponse(
    (response) => response.url().includes('/stage') && response.request().method() === 'PATCH',
  );
  await page.getByRole('button', { name: 'Move the lead' }).click();

  return (await answered).status();
}

test.describe('lead editor and stage moves', () => {
  test('QA-22 stores a lead carrying its quantity, sizes, colours and deadline', async ({
    page,
  }) => {
    await signIn(page, 'owner');
    const body = aNewLead(60);
    const created = await createThroughTheForm(page, body);

    // The editor answers the stored lead and opens it (ADR 0025).
    await expect(page).toHaveURL(new RegExp(`/app/leads/${created.id}$`));
    await expect(page.getByRole('heading', { level: 2, name: body.customerName })).toBeVisible();
    await expect(definitionOf(page, 'Pieces')).toHaveText('60');
    await expect(definitionOf(page, 'Sizes')).toHaveText('M 100, L 200');
    await expect(definitionOf(page, 'Colours')).toHaveText('navy, white');
    await expect(definitionOf(page, 'Deadline')).not.toHaveText('');
    await expect(definitionOf(page, 'Stage')).toHaveText('new');
  });

  test('QA-24 refuses a lead with no quantity and names the quantity field', async ({ page }) => {
    await signIn(page, 'owner');
    await page.goto('/app/leads/new');
    await page.getByLabel('Customer name').fill(`No pieces ${uniqueSuffix()}`);
    await page.getByLabel('Sizes').fill('M');
    await page.getByLabel('Colours').fill('white');
    await page.getByLabel('Deadline').fill(addDays(dhakaToday(), 30));
    await page.getByRole('button', { name: 'Save the lead' }).click();

    // The server's 422 names the field, and the screen puts the message beside that field.
    await expect(page.locator('#quantity-error')).toHaveText('A quantity is required.');
    await expect(page).toHaveURL(/\/app\/leads\/new$/);
  });

  test('QA-25 refuses a lead with no deadline and names the deadline field', async ({ page }) => {
    await signIn(page, 'owner');
    await page.goto('/app/leads/new');
    await page.getByLabel('Customer name').fill(`No deadline ${uniqueSuffix()}`);
    await page.getByLabel('Pieces').fill('40');
    await page.getByLabel('Sizes').fill('M');
    await page.getByLabel('Colours').fill('white');
    await page.getByRole('button', { name: 'Save the lead' }).click();

    await expect(page.locator('#deadline-error')).toHaveText('A deadline is required.');
  });

  test('QA-27 moves a lead from new to contacted', async ({ page }) => {
    await signIn(page, 'owner');
    const created = await createThroughTheForm(page, aNewLead(60));

    const status = await moveThroughTheForm(page, 'contacted');

    expect(status).toBe(200);
    await expect(definitionOf(page, 'Stage')).toHaveText('contacted');
    expect(created.stage).toBe('new');
  });

  test('QA-28 moves a lead from contacted to quotation', async ({ page }) => {
    await signIn(page, 'owner');
    await createThroughTheForm(page, aNewLead(60));
    expect(await moveThroughTheForm(page, 'contacted')).toBe(200);

    const status = await moveThroughTheForm(page, 'quotation');

    expect(status).toBe(200);
    await expect(definitionOf(page, 'Stage')).toHaveText('quotation');
  });

  test('QA-29 moves a lead from quotation to won', async ({ page }) => {
    await signIn(page, 'owner');
    await createThroughTheForm(page, aNewLead(60));
    expect(await moveThroughTheForm(page, 'contacted')).toBe(200);
    expect(await moveThroughTheForm(page, 'quotation')).toBe(200);

    // GR-056 (ADR 0019): a won lead needs an amount, so the screen asks for it only for this move
    // and the server refuses the move without one.
    await page.getByLabel('New stage').selectOption('won');
    await page.getByRole('button', { name: 'Move the lead' }).click();
    await expect(page.locator('#amount-error')).toHaveText('A won lead needs an amount.');
    await expect(definitionOf(page, 'Stage')).toHaveText('quotation');

    const status = await moveThroughTheForm(page, 'won', { amount: '120000' });

    expect(status).toBe(200);
    await expect(definitionOf(page, 'Stage')).toHaveText('won');
  });

  test('QA-30 refuses a stage outside new, contacted, quotation, won and lost', async ({
    page,
  }) => {
    await signIn(page, 'owner');
    const created = await createThroughTheForm(page, aNewLead(60));

    // The select offers only the five, so the refusal is proved on the route the form calls.
    const refused = await page.request.patch(`/leads/${created.id}/stage`, {
      data: { stage: 'archived', reason: null, amount: null },
    });

    expect(refused.status()).toBe(422);
    expect(await refused.json()).toMatchObject({
      errors: [
        {
          field: 'stage',
          code: 'out_of_range',
          message: 'The stage must be new, contacted, quotation, won or lost.',
        },
      ],
    });
  });

  test('QA-33 moves a lead to lost and stores the reason with it', async ({ page }) => {
    await signIn(page, 'owner');
    await createThroughTheForm(page, aNewLead(60));

    const status = await moveThroughTheForm(page, 'lost', { reason: 'Chose a cheaper printer' });

    expect(status).toBe(200);
    await expect(definitionOf(page, 'Stage')).toHaveText('lost');
    await expect(definitionOf(page, 'Reason it was lost')).toHaveText('Chose a cheaper printer');
  });

  test('QA-34 refuses a move to lost with no reason and names the reason field', async ({
    page,
  }) => {
    await signIn(page, 'owner');
    await createThroughTheForm(page, aNewLead(60));

    await page.getByLabel('New stage').selectOption('lost');
    await page.getByRole('button', { name: 'Move the lead' }).click();

    await expect(page.locator('#reason-error')).toHaveText('A lost lead needs a reason.');
    await expect(definitionOf(page, 'Stage')).toHaveText('new');
  });

  test('QA-35 returns the reason on a lead in stage lost', async ({ page, request }) => {
    await signInThroughApi(request, 'owner@example.com');
    const created = await createLeadThroughApi(request, aNewLead(60));
    const moved = await request.patch(`/leads/${created.id}/stage`, {
      data: { stage: 'lost', reason: 'The customer went elsewhere', amount: null },
    });

    expect(moved.status()).toBe(200);

    await signIn(page, 'owner');
    await page.goto(`/app/leads/${created.id}`);

    await expect(definitionOf(page, 'Reason it was lost')).toHaveText('The customer went elsewhere');

    const read = await listLeads(page.request, { id: created.id });
    expect(read.items[0]?.lostReason).toBe('The customer went elsewhere');
  });

  test('QA-37 writes a lead_owner_history row when a lead is assigned', async ({ page }) => {
    await signIn(page, 'owner');
    const created = await createThroughTheForm(page, aNewLead(60));

    test.skip(
      created.ownerName === null,
      'nobody eligible is checked in, so the lead waits and no owner row is written',
    );

    // The detail lists every owner the lead has had; a freshly assigned lead has exactly one.
    await expect(page.getByRole('listitem')).toHaveCount(1);
    await expect(page.getByRole('listitem').first()).toContainText(created.ownerName ?? '');
    expect(created.owners).toHaveLength(1);
    expect(created.owners[0]?.ownerName).toBe(created.ownerName);
  });

  test('QA-38 keeps every owner a lead has had, not only the current one', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const everything = await listLeads(request, { size: 100 });
    const moved = everything.items.find((lead) => lead.owners.length >= 2);

    test.skip(
      !moved,
      'no lead has been reassigned yet — the per-minute job moves the overdue seeded lead',
    );

    await signIn(page, 'owner');
    await page.goto(`/app/leads/${moved?.id ?? ''}`);

    // Every owner is named, not only the current one (AC8.2).
    await expect(page.getByRole('listitem')).toHaveCount(moved?.owners.length ?? 0);
    for (const owner of moved?.owners ?? []) {
      await expect(page.getByRole('listitem').filter({ hasText: owner.ownerName })).toHaveCount(1);
    }

    await expect(definitionOf(page, 'Salesperson')).toHaveText(moved?.owners.at(-1)?.ownerName ?? '');
  });

  test('QA-39 returns a lead\'s ownership history in the order the changes happened', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const everything = await listLeads(request, { size: 100 });
    const moved = everything.items.find((lead) => lead.owners.length >= 2);

    test.skip(!moved, 'no lead has been reassigned yet — the per-minute job moves the overdue lead');

    const owners = moved?.owners ?? [];
    const moments = owners.map((owner) => Date.parse(owner.changedAt));

    // Oldest first, and never out of order (ADR 0025).
    expect(moments).toEqual([...moments].sort((left, right) => left - right));

    await signIn(page, 'owner');
    await page.goto(`/app/leads/${moved?.id ?? ''}`);

    const shown = await page.getByRole('listitem').allInnerTexts();
    expect(shown).toHaveLength(owners.length);
    owners.forEach((owner, index) => {
      expect(shown[index]).toContain(owner.ownerName);
    });
  });

  test('QA-87 lets a lead of 100 pieces or more wait rather than go to a junior salesperson', async ({
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const created = await createLeadThroughApi(request, aNewLead(150));

    // ADR 0005 / ADR 0015 GR-023: 100 pieces or more goes to a senior salesperson only, so such
    // a lead is owned by a senior or by nobody at all.
    expect(created.quantity).toBe(150);
    expect(created.ownerName === null || SENIOR_SALESPEOPLE.includes(created.ownerName)).toBe(true);
  });

  test('QA-96 lets a lead wait with no owner when nobody eligible is checked in', async ({
    page,
  }) => {
    await signIn(page, 'owner');
    const created = await createThroughTheForm(page, aNewLead(60));

    test.skip(
      created.ownerName !== null,
      'an eligible salesperson is checked in, so the lead is assigned instead of waiting',
    );

    await expect(definitionOf(page, 'Salesperson')).toHaveText(
      'Waiting for someone eligible to check in',
    );
    await expect(page.getByText('No one yet')).toBeVisible();
    expect(created.owners).toEqual([]);
  });

  test('QA-102 answers POST /leads with a permitted status when the lead must wait', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const created = await createLeadThroughApi(request, aNewLead(60));

    test.skip(
      created.ownerName !== null,
      'an eligible salesperson is checked in, so the lead is assigned instead of waiting',
    );

    // ADR 0017 GR-049: 201 whether the lead is assigned or waiting — never a 4xx for waiting.
    await signIn(page, 'owner');
    await page.goto(`/app/leads/${created.id}`);
    await expect(page.getByRole('heading', { level: 2, name: created.customerName })).toBeVisible();

    const again = await page.request.post('/leads', { data: aNewLead(60) });
    expect(again.status()).toBe(201);
    expect(((await again.json()) as LeadItem).ownerName).toBeNull();
  });

  test('a lead the editor created is on the list and opens from it', async ({ page }) => {
    await signIn(page, 'owner');
    const created = await createThroughTheForm(page, aNewLead(60));

    await page.goto('/app/leads');
    await page
      .getByRole('region', { name: 'Leads' })
      .getByRole('link', { name: created.customerName, exact: true })
      .click();

    await expect(page).toHaveURL(new RegExp(`/app/leads/${created.id}$`));
    await expect(page.getByRole('link', { name: 'Back to all leads' })).toBeVisible();
  });

  test('an operator may not create a lead', async ({ page }) => {
    await signIn(page, 'operator');
    await page.goto('/app/leads/new');
    await page.getByRole('button', { name: 'Save the lead' }).click();

    // ADR 0013: the route admits the owner, the sales manager and the salesperson, so the server
    // refuses an operator before it reads the body, and the screen states the server's message.
    await expect(
      page.getByRole('alert').filter({ hasText: 'This action is not allowed for your role.' }),
    ).toHaveCount(1);
    await expect(page).toHaveURL(/\/app\/leads\/new$/);
  });

  test('a salesperson opens the lead they hold and not a colleague\'s', async ({
    page,
    request,
  }) => {
    await signInThroughApi(request, 'owner@example.com');
    const everything = await listLeads(request, { size: 100 });
    const mine = everything.items.find((lead) => lead.ownerName && SALESPERSON_LOGIN[lead.ownerName]);
    const colleague = everything.items.find(
      (lead) => lead.ownerName && lead.ownerName !== mine?.ownerName,
    );

    test.skip(!mine || !colleague, 'no two owned leads are visible to compare');

    const login = SALESPERSON_LOGIN[mine?.ownerName ?? ''] ?? '';

    await page.goto('/app/sign-in');
    await page.getByLabel('Email address').fill(login);
    await page.getByLabel('Password').fill('Sutoli-Tees1!');
    await page.getByRole('button', { name: 'Sign in' }).click();
    await page.waitForURL(/\/app\/roster$/);

    await page.goto(`/app/leads/${mine?.id ?? ''}`);
    await expect(page.getByRole('heading', { level: 2, name: mine?.customerName ?? '' })).toBeVisible();

    await page.goto(`/app/leads/${colleague?.id ?? ''}`);
    await expect(page.getByRole('heading', { name: 'This lead does not exist' })).toBeVisible();
  });
});
