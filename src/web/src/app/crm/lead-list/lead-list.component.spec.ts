import { openAddress, refusal, settle, settleClick } from '../../shared/testing';
import { LEAD, pageOf } from '../lead-fixtures';

describe('Lead list', () => {
  // instructions.md §Build item 9
  it('asks_the_server_for_the_page_filter_and_order_the_person_chose', async () => {
    const screen = await openAddress('/app/leads?page=2&stage=quotation&sort=deadline');
    screen.server
      .expectOne('/leads?page=2&stage=quotation&sort=deadline')
      .flush(pageOf([LEAD], 2, 3));
    await settle(screen);

    const pages = [...screen.fixture.nativeElement.querySelectorAll('nav a')].map((link) =>
      link.getAttribute('href'),
    );
    expect(pages).toEqual([
      '/app/leads?page=1&stage=quotation&sort=deadline',
      '/app/leads?page=3&stage=quotation&sort=deadline',
    ]);
  });

  // MR-4
  it('searches_for_a_bangla_name_and_starts_again_from_the_first_page', async () => {
    const screen = await openAddress('/app/leads?page=2');
    screen.server.expectOne('/leads?page=2').flush(pageOf([LEAD], 2, 3));
    await settle(screen);

    screen.fill('search', 'ঢাকা');
    screen.press('Show leads');
    await settleClick(screen);

    screen.server.expectOne(`/leads?search=${encodeURIComponent('ঢাকা')}`).flush(pageOf([LEAD]));
    await settle(screen);
    expect(screen.text()).toContain('ঢাকা ট্রেডার্স');
  });

  it('says_when_there_are_no_leads_and_offers_to_create_one', async () => {
    const screen = await openAddress('/app/leads');
    screen.server.expectOne('/leads').flush(pageOf([]));
    await settle(screen);

    expect(screen.text()).toContain('No leads yet');
    expect(screen.text()).toContain('Create a lead');
  });

  // MR-3
  it('reads_a_list_outside_scope_the_same_as_one_that_does_not_exist', async () => {
    const screen = await openAddress('/app/leads');
    screen.server
      .expectOne('/leads')
      .flush(refusal('Belongs to another team'), { status: 404, statusText: 'Not Found' });
    await settle(screen);

    expect(screen.text()).toContain('This page does not exist');
    expect(screen.text()).not.toContain('another team');
  });
});
