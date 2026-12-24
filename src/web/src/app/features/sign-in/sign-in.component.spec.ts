import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';

import { SessionService } from '../../core/session/session.service';
import { openAddress, refusal, settle, settleClick, settleNavigation } from '../../shared/testing';

describe('Sign in', () => {
  // PENDING: the exact wording of every label is GR-070 — the literals are the bootstrap label
  // set the UI tests assert on; the seeded credentials are GR-024, GR-025, GR-078.

  // QA-07
  it('signs_in_with_email_and_password_and_keeps_the_role_from_the_answer', async () => {
    const screen = await openAddress('/app/sign-in');
    screen.fill('email', 'owner@example.com');
    screen.fill('password', 'Secret123!');
    screen.press('Sign in');

    const request = screen.server.expectOne('/auth/login');
    expect(request.request.method).toBe('POST');
    expect(request.request.withCredentials).toBe(true);
    expect(request.request.headers.has('Authorization')).toBe(false);
    expect(request.request.body).toEqual({ email: 'owner@example.com', password: 'Secret123!' });

    request.flush({ employeeId: '1', name: 'Owner', role: 'owner' });
    await settleClick(screen);
    await settleNavigation(screen, '/app/sign-in');

    expect(TestBed.inject(SessionService).role()).toBe('owner');
    expect(TestBed.inject(SessionService).signedIn()).toBe(true);
    expect(TestBed.inject(Router).url).toBe('/app/roster');

    screen.server.expectOne('/roster').flush({ shifts: [], days: [] });
    await settle(screen);
  });

  // QA-11
  it('shows_one_message_for_a_wrong_password_and_for_an_unknown_email', async () => {
    const screen = await openAddress('/app/sign-in');
    screen.fill('email', 'someone@example.com');
    screen.fill('password', 'Wrong1!');
    screen.press('Sign in');
    screen.server
      .expectOne('/auth/login')
      .flush(refusal('Sign in to continue.', 'authorization'), {
        status: 401,
        statusText: 'Unauthorized',
      });
    await settle(screen);

    expect(screen.alerts()).toBe('Sign in to continue.');
    expect(TestBed.inject(SessionService).signedIn()).toBe(false);
  });

  it('shows_a_422_refusal_beside_the_field_the_server_names', async () => {
    const screen = await openAddress('/app/sign-in');
    screen.press('Sign in');
    screen.server.expectOne('/auth/login').flush(
      {
        errors: [
          { field: 'email', code: 'required', message: 'The email address is required.' },
          { field: 'password', code: 'required', message: 'The password is required.' },
        ],
      },
      { status: 422, statusText: 'Unprocessable' },
    );
    await settle(screen);

    const page: HTMLElement = screen.fixture.nativeElement;
    expect(page.querySelector('#email-error')?.textContent?.trim()).toBe(
      'The email address is required.',
    );
    expect(page.querySelector('#password-error')?.textContent?.trim()).toBe(
      'The password is required.',
    );
  });

  it('shows_the_working_state_and_sends_one_request_when_pressed_twice', async () => {
    const screen = await openAddress('/app/sign-in');
    screen.fill('email', 'sales@example.com');
    screen.fill('password', 'Secret123!');
    screen.press('Sign in');

    expect(screen.text()).toContain('Signing in…');
    screen.press('Signing in…');

    expect(screen.server.match('/auth/login').length).toBe(1);
  });
});
