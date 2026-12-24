import { openScreen, refusal, settle } from '../../shared/testing';
import { RosterWeek } from './roster-contracts';
import { RosterComponent } from './roster.component';

const week = (entries: RosterWeek['days'][number]['entries']): RosterWeek => ({
  shifts: [
    { id: 'day', startsAt: '10:00', endsAt: '16:00' },
    { id: 'evening', startsAt: '16:00', endsAt: '22:00' },
  ],
  days: [
    { date: '2026-12-20', entries },
    { date: '2026-12-21', entries: [] },
  ],
});
const RAHIM = { employeeId: '7', employeeName: 'রহিম উদ্দিন', shiftId: 'evening' };

describe('Weekly roster', () => {
  it('states_who_works_which_day_and_which_shift', async () => {
    const screen = openScreen(RosterComponent);
    screen.server.expectOne('/roster').flush(week([RAHIM]));
    await settle(screen);

    const sunday: HTMLElement = screen.fixture.nativeElement.querySelector('tbody tr');
    const cells = [...sunday.children].map((cell) => cell.textContent?.trim());

    expect(cells).toEqual(['Sunday 20 December', 'No one', 'রহিম উদ্দিন']);
  });

  it('says_no_one_is_rostered_and_keeps_the_week_selector_usable', async () => {
    const screen = openScreen(RosterComponent);
    screen.server.expectOne('/roster').flush(week([]));
    await settle(screen);

    expect(screen.text()).toContain('No one is rostered this week');

    screen.press('Next week');
    screen.server.expectOne('/roster?week=2026-12-27');
  });

  for (const [status, message] of [
    [422, 'This person is on approved leave that day'],
    [409, 'This person is already in a shift at that time'],
  ] as const) {
    it(`shows_a_${status}_refusal_as_an_error_and_leaves_the_roster_unchanged`, async () => {
      const screen = openScreen(RosterComponent);
      screen.server.expectOne('/roster').flush(week([RAHIM]));
      await settle(screen);

      screen.press('Add to roster');
      screen.server
        .expectOne('/roster-entries')
        .flush(refusal(message, 'employeeId'), { status, statusText: 'Refused' });
      await settle(screen);

      expect(screen.alerts()).toBe(message);
      expect(screen.text()).not.toContain('Added to the roster');
      screen.server.expectNone('/roster');
    });
  }

  it('reads_a_roster_outside_scope_the_same_as_one_that_does_not_exist', async () => {
    const screen = openScreen(RosterComponent);
    screen.server
      .expectOne('/roster')
      .flush(refusal('Belongs to another team'), { status: 404, statusText: 'Not Found' });
    await settle(screen);

    expect(screen.text()).toContain('This page does not exist');
    expect(screen.text()).not.toContain('another team');
  });

  it('shows_a_clear_error_without_a_stack_trace_and_can_be_retried', async () => {
    const screen = openScreen(RosterComponent);
    screen.server
      .expectOne('/roster')
      .flush('System.Exception at Roster.cs', { status: 500, statusText: 'Server Error' });
    await settle(screen);

    expect(screen.alerts()).toBe('The server did not answer as expected. Try again.');

    screen.press('Try again');
    screen.server.expectOne('/roster').flush(week([RAHIM]));
    await settle(screen);

    expect(screen.text()).toContain('রহিম উদ্দিন');
  });
});
