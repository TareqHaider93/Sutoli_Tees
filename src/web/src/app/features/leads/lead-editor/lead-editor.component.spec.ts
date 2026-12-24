import { openAddress, refusal, settle } from '../../../shared/testing';

describe('Lead editor', () => {
  // AC5.1
  it('sends_the_customer_quantity_sizes_colours_and_deadline', async () => {
    const screen = await openAddress('/app/leads/new');
    const lead = {
      customerName: 'ঢাকা ট্রেডার্স',
      quantity: 300,
      sizes: 'M 100, L 200',
      colours: 'Navy, white',
      deadline: '2027-01-14',
    };

    for (const [field, value] of Object.entries(lead)) {
      screen.fill(field, String(value));
    }
    screen.press('Save the lead');

    expect(screen.server.expectOne('/leads').request.body).toEqual(lead);
  });

  // AC5.3, AC5.4
  it('shows_each_refused_field_beside_that_field_and_keeps_what_was_typed', async () => {
    const screen = await openAddress('/app/leads/new');
    screen.fill('sizes', 'M 100');
    screen.press('Save the lead');

    const request = screen.server.expectOne('/leads');
    expect(request.request.body.quantity).toBeNull();
    request.flush(
      {
        errors: [
          ...refusal('Enter the number of pieces', 'quantity').errors,
          ...refusal('Enter the deadline', 'deadline').errors,
        ],
      },
      { status: 422, statusText: 'Bad' },
    );
    await settle(screen);

    const page: HTMLElement = screen.fixture.nativeElement;
    expect(page.querySelector('#quantity-error')?.textContent.trim()).toBe(
      'Enter the number of pieces',
    );
    expect(page.querySelector('#deadline-error')?.textContent.trim()).toBe('Enter the deadline');
    expect(page.querySelector<HTMLInputElement>('#sizes')?.value).toBe('M 100');
  });
});
