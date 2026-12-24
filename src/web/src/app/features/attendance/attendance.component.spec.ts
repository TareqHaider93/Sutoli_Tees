import { openScreen, refusal, settle } from '../../shared/testing';
import { AttendanceComponent } from './attendance.component';

describe('Check-in and check-out', () => {
  it('shows_the_check_in_and_check_out_moments_in_dhaka_time', async () => {
    const screen = openScreen(AttendanceComponent);
    expect(screen.text()).toContain('Not checked in');

    screen.press('Check in');
    screen.server
      .expectOne('/attendance/check-in')
      .flush({ checkedInAt: '2026-12-23T04:02:00Z', checkedOutAt: null });
    await settle(screen);

    expect(screen.text()).toMatch(/Checked in: 23 December 2026 at 10:02/);
    expect(screen.text()).not.toContain('Checked out:');

    screen.press('Check out');
    screen.server
      .expectOne('/attendance/check-out')
      .flush({ checkedInAt: '2026-12-23T04:02:00Z', checkedOutAt: '2026-12-23T19:30:00Z' });
    await settle(screen);

    expect(screen.text()).toMatch(/Checked out: 24 December 2026 at 01:30/);
  });

  it('shows_the_refusal_when_already_checked_in', async () => {
    const screen = openScreen(AttendanceComponent);
    screen.press('Check in');
    screen.server
      .expectOne('/attendance/check-in')
      .flush(refusal('You are already checked in'), { status: 409, statusText: 'Conflict' });
    await settle(screen);

    expect(screen.alerts()).toBe('You are already checked in');
    expect(screen.text()).not.toContain('Not checked in');
  });

  it('sends_one_check_in_when_the_button_is_pressed_twice', () => {
    const screen = openScreen(AttendanceComponent);
    screen.press('Check in');
    screen.press('Checking in…');

    expect(screen.server.match('/attendance/check-in').length).toBe(1);
  });
});
