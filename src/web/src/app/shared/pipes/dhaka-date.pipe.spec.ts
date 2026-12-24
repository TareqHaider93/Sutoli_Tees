import { DhakaDatePipe } from './dhaka-date.pipe';

describe('DhakaDatePipe', () => {
  const pipe = new DhakaDatePipe();

  it('shows_a_utc_instant_in_dhaka_time_and_never_the_browser_zone', () => {
    expect(pipe.transform('2026-12-23T19:30:00Z')).toBe('24 December 2026 at 01:30');
    expect(pipe.transform('2026-12-23T04:02:00Z')).toBe('23 December 2026 at 10:02');
  });

  it('shows_a_calendar_day_as_its_weekday_day_and_month', () => {
    expect(pipe.transform('2026-12-20', 'day')).toBe('Sunday 20 December');
  });
});
