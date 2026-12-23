import { openScreen, refusal, settle } from '../../shared/testing';
import { TargetComponent } from './target.component';

describe('My monthly target', () => {
  it('shows_own_won_revenue_against_own_target_in_taka_with_its_sign', async () => {
    const screen = openScreen(TargetComponent);
    screen.server
      .expectOne('/targets/me')
      .flush({ month: '2026-12', target: '500000', wonRevenue: '90071992547409.93' });
    await settle(screen);

    expect(screen.text()).toContain('December 2026');
    expect(screen.text()).toContain('৳5,00,000');
    expect(screen.text()).toContain('৳9,00,71,99,25,47,409.93');
  });

  it('never_says_the_target_is_reached_before_it_is', async () => {
    const screen = openScreen(TargetComponent);
    screen.server
      .expectOne('/targets/me')
      .flush({ month: '2026-12', target: '500000', wonRevenue: '499999.99' });
    await settle(screen);

    expect(screen.text()).toContain('99% of the target reached');
  });

  it('states_that_no_target_is_set_rather_than_showing_a_misleading_zero', async () => {
    const screen = openScreen(TargetComponent);
    screen.server
      .expectOne('/targets/me')
      .flush({ month: '2026-12', target: null, wonRevenue: '12000' });
    await settle(screen);

    expect(screen.text()).toContain('No target set for this month');
  });

  it('reads_a_colleagues_target_the_same_as_one_that_does_not_exist', async () => {
    const screen = openScreen(TargetComponent);
    screen.server
      .expectOne('/targets/me')
      .flush(refusal('Belongs to Karim'), { status: 404, statusText: 'Not Found' });
    await settle(screen);

    expect(screen.text()).toContain('This page does not exist');
    expect(screen.text()).not.toContain('Karim');
  });
});
