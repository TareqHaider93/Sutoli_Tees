import { openAddress, refusal, settle, settleClick } from '../../../shared/testing';
import { LEAD, pageOf, REPORT } from '../lead-fixtures';

describe('Lead list', () => {
  // instructions.md §Build item 9
  it('asks_the_server_for_the_page_filter_and_order_the_person_chose', async () => {
    const screen = await openAddress('/app/leads?page=2&stage=quotation&sort=deadline');
    screen.server
      .expectOne('/leads?page=2&stage=quotation&sort=deadline')
      .flush(pageOf([LEAD], 2, 3));
    screen.server.expectOne('/reports/leads').flush(REPORT);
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
    screen.server.expectOne('/reports/leads').flush(REPORT);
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
    screen.server.expectOne('/reports/leads').flush(REPORT);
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
    screen.server.expectOne('/reports/leads').flush(REPORT);
    await settle(screen);

    expect(screen.text()).toContain('This page does not exist');
    expect(screen.text()).not.toContain('another team');
  });
});

describe('Lead report', () => {
  // AC22.1, AC22.2 — the report is read on the lead list, not a route of its own (ADR 0019)
  it('gives_won_open_and_lost_for_every_salesperson_including_one_with_none', async () => {
    const screen = await openAddress('/app/leads');
    screen.server.expectOne('/leads').flush(pageOf([]));
    screen.server.expectOne('/reports/leads').flush(REPORT);
    await settle(screen);

    const rows = [...screen.fixture.nativeElement.querySelectorAll('table')[0].rows].map((row) =>
      [...row.cells].map((cell) => cell.textContent.trim()),
    );
    expect(rows).toEqual([
      ['Salesperson', 'Won', 'Open', 'Lost'],
      ['Karim', '2', '3', '1'],
      ['সালমা', '0', '0', '0'],
    ]);
  });

  // AC23.1, AC23.2
  it('keeps_a_lead_that_was_never_contacted_in_the_report', async () => {
    const screen = await openAddress('/app/leads');
    screen.server.expectOne('/leads').flush(pageOf([]));
    screen.server.expectOne('/reports/leads').flush(REPORT);
    await settle(screen);

    expect(screen.text()).toMatch(/Dhaka Traders\s*1 hour 20 minutes/);
    expect(screen.text()).toMatch(/Meghna Mart\s*Not contacted yet/);
  });

  // Brief requirement 4: a report for a month
  it('asks_for_the_month_the_person_picked', async () => {
    const screen = await openAddress('/app/leads');
    screen.server.expectOne('/leads').flush(pageOf([]));
    screen.server.expectOne('/reports/leads').flush(REPORT);
    await settle(screen);

    screen.fill('month', '2026-11');
    screen.server
      .expectOne('/reports/leads?month=2026-11')
      .flush({ ...REPORT, month: '2026-11', salespeople: [] });
    await settle(screen);

    expect(screen.text()).toContain('November 2026');
  });
});
