import { openAddress, settle } from '../../shared/testing';

const REPORT = {
  month: '2026-12',
  salespeople: [
    { name: 'Karim', won: 2, open: 3, lost: 1 },
    { name: 'সালমা', won: 0, open: 0, lost: 0 },
  ],
  firstContacts: [
    { leadId: '12', customerName: 'Dhaka Traders', speed: '1 hour 20 minutes' },
    { leadId: '13', customerName: 'Meghna Mart', speed: null },
  ],
};

describe('Lead report', () => {
  // AC22.1, AC22.2
  it('gives_won_open_and_lost_for_every_salesperson_including_one_with_none', async () => {
    const screen = await openAddress('/app/lead-report');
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
    const screen = await openAddress('/app/lead-report');
    screen.server.expectOne('/reports/leads').flush(REPORT);
    await settle(screen);

    expect(screen.text()).toMatch(/Dhaka Traders\s*1 hour 20 minutes/);
    expect(screen.text()).toMatch(/Meghna Mart\s*Not contacted yet/);
  });

  // Brief requirement 4: a report for a month
  it('asks_for_the_month_the_person_picked', async () => {
    const screen = await openAddress('/app/lead-report');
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
