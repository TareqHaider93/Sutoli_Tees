import { openAddress, refusal, settle, settleClick, Screen } from '../../../shared/testing';
import { Lead } from '../lead-contracts';
import { LEAD, pageOf } from '../lead-fixtures';

async function openLead(lead: Lead): Promise<Screen> {
  const screen = await openAddress('/app/leads/12');
  screen.server.expectOne('/leads?id=12').flush(pageOf([lead]));
  await settle(screen);

  return screen;
}

describe('Lead detail', () => {
  // AC5.2, AC8.3
  it('shows_the_order_as_saved_and_every_owner_in_the_order_they_changed', async () => {
    const screen = await openLead(LEAD);

    for (const saved of ['300', 'M 100, L 200', 'Navy, white', '14 January 2027']) {
      expect(screen.text()).toContain(saved);
    }

    const owners = [...screen.fixture.nativeElement.querySelectorAll('ol li')].map((item) =>
      item.textContent.trim(),
    );
    expect(owners).toEqual([
      'Salma, from 20 December 2026 at 10:00',
      'Karim, from 20 December 2026 at 12:00',
    ]);
  });

  // AC7.3
  it('shows_the_reason_with_a_lost_lead', async () => {
    const screen = await openLead({ ...LEAD, stage: 'lost', lostReason: 'Ordered elsewhere' });

    expect(screen.text()).toContain('Ordered elsewhere');
  });

  // Brief requirement 10
  it('says_a_lead_with_no_salesperson_is_waiting', async () => {
    const screen = await openLead({ ...LEAD, ownerName: null, owners: [] });

    expect(screen.text()).toContain('Waiting for someone eligible to check in');
  });

  // AC7.1
  it('sends_the_reason_when_a_lead_is_lost_and_shows_the_new_stage', async () => {
    const screen = await openLead(LEAD);
    screen.fill('stage', 'lost');
    screen.fill('reason', 'Ordered elsewhere');
    screen.press('Move the lead');

    const move = screen.server.expectOne({ method: 'PATCH', url: '/leads/12/stage' });
    expect(move.request.body).toEqual({
      stage: 'lost',
      reason: 'Ordered elsewhere',
      amount: null,
    });
    move.flush({});
    await settleClick(screen);

    screen.server
      .expectOne('/leads?id=12')
      .flush(pageOf([{ ...LEAD, stage: 'lost', lostReason: 'Ordered elsewhere' }]));
    await settle(screen);
    expect(screen.text()).toContain('Reason it was lost');
  });

  // AC7.4, AC6.3 — a move to won carries the amount and drops the reason typed for lost.
  it('sends_no_reason_and_the_amount_when_the_stage_is_won', async () => {
    const screen = await openLead(LEAD);
    screen.fill('stage', 'lost');
    screen.fill('reason', 'Changed my mind');
    screen.fill('stage', 'won');
    screen.fill('amount', '120000');
    screen.press('Move the lead');

    const move = screen.server.expectOne('/leads/12/stage');
    expect(move.request.body).toEqual({ stage: 'won', reason: null, amount: 120000 });
  });

  // AC6.3 — the server refuses a move to won with no amount, and names the field (GR-056).
  it('shows_the_refusal_beside_the_amount_and_keeps_the_stage', async () => {
    const screen = await openLead(LEAD);
    screen.fill('stage', 'won');
    screen.press('Move the lead');
    screen.server
      .expectOne('/leads/12/stage')
      .flush(refusal('A won lead needs an amount.', 'amount'), { status: 422, statusText: 'Bad' });
    await settle(screen);

    const beside = screen.fixture.nativeElement.querySelector('#amount-error').textContent.trim();
    expect(beside).toBe('A won lead needs an amount.');
    expect(screen.fixture.nativeElement.querySelector('dd').textContent).toBe('quotation');
  });

  // AC7.2
  it('shows_the_refusal_beside_the_reason_and_keeps_the_stage', async () => {
    const screen = await openLead(LEAD);
    screen.fill('stage', 'lost');
    screen.press('Move the lead');
    screen.server
      .expectOne('/leads/12/stage')
      .flush(refusal('Say why the lead was lost', 'reason'), { status: 422, statusText: 'Bad' });
    await settle(screen);

    const beside = screen.fixture.nativeElement.querySelector('#reason-error').textContent.trim();
    expect(beside).toBe('Say why the lead was lost');
    expect(screen.fixture.nativeElement.querySelector('dd').textContent).toBe('quotation');
  });

  // MR-3: a hidden lead comes back as an empty page or as a 404, and both read the same.
  for (const [answer, body, status] of [
    ['an_empty_page', pageOf([]), 200],
    ['a_404', refusal('Belongs to Karim'), 404],
  ] as const) {
    it(`reads_a_lead_outside_scope_as_one_that_does_not_exist_from_${answer}`, async () => {
      const screen = await openAddress('/app/leads/12');
      screen.server.expectOne('/leads?id=12').flush(body, { status, statusText: 'Answer' });
      await settle(screen);

      expect(screen.text()).toContain('This lead does not exist');
      expect(screen.text()).not.toContain('Karim');
    });
  }

  it('never_shows_another_lead_when_the_server_ignores_the_id', async () => {
    const screen = await openAddress('/app/leads/99');
    screen.server.expectOne('/leads?id=99').flush(pageOf([LEAD]));
    await settle(screen);

    expect(screen.text()).toContain('This lead does not exist');
    expect(screen.text()).not.toContain(LEAD.customerName);
  });
});
