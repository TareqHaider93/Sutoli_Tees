import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { ApiClient } from './api-client.service';

describe('ApiClient', () => {
  let api: ApiClient;
  let server: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    api = TestBed.inject(ApiClient);
    server = TestBed.inject(HttpTestingController);
  });

  afterEach(() => server.verify());

  function call(method: string, url: string, body: unknown = null) {
    const request = server.expectOne({ method, url });

    expect(request.request.withCredentials).toBe(true);
    expect(request.request.headers.has('Authorization')).toBe(false);
    expect(request.request.body).toEqual(body);

    return request;
  }

  it('signs_in_through_post_auth_login_with_the_cookie_flag_and_no_authorization_header', () => {
    api.signIn({ email: 'a@example.com', password: 'secret' }).subscribe();

    call('POST', '/auth/login', { email: 'a@example.com', password: 'secret' }).flush({
      employeeId: '1',
      name: 'A',
      role: 'owner',
    });
  });

  it('reads_health', () => {
    api.health().subscribe();

    call('GET', '/health').flush({ status: 'ok' });
  });

  it('creates_a_lead', () => {
    const body = { customerName: 'Dhaka Traders', quantity: 300, sizes: '', colours: '', deadline: '2027-01-14' };

    api.createLead<{ id: string }>(body).subscribe();

    call('POST', '/leads', body).flush({ id: '12' });
  });

  it('moves_a_lead_stage_by_its_identifier', () => {
    const body = { stage: 'won', reason: null, amount: 120000 };

    api.moveStage<unknown>('12', body).subscribe();

    call('PATCH', '/leads/12/stage', body).flush({});
  });

  it('checks_in_and_checks_out', () => {
    api.checkIn<unknown>().subscribe();
    call('POST', '/attendance/check-in', {}).flush({});

    api.checkOut<unknown>().subscribe();
    call('POST', '/attendance/check-out', {}).flush({});
  });

  it('reads_the_roster_with_and_without_a_week', () => {
    api.readRoster<unknown>().subscribe();
    call('GET', '/roster').flush({});

    api.readRoster<unknown>('2026-12-21').subscribe();
    call('GET', '/roster?week=2026-12-21').flush({});
  });

  it('adds_a_roster_entry', () => {
    const body = { employeeId: '7', date: '2026-12-21', shiftId: 'evening' };

    api.addRosterEntry<unknown>(body).subscribe();

    call('POST', '/roster-entries', body).flush({});
  });

  it('reads_the_callers_own_target', () => {
    api.readOwnTarget<unknown>().subscribe();

    call('GET', '/targets/me').flush({});
  });

  it('reads_the_lead_report_with_and_without_a_month', () => {
    api.readReport<unknown>().subscribe();
    call('GET', '/reports/leads').flush({});

    api.readReport<unknown>('2026-12').subscribe();
    call('GET', '/reports/leads?month=2026-12').flush({});
  });

  it('carries_the_two_leave_paths_no_surface_calls', () => {
    const body = { from: '2026-12-24', to: '2026-12-25' };

    api.requestLeave<unknown>(body).subscribe();
    call('POST', '/leave-requests', body).flush({});

    api.approveLeave<unknown>('lr-1', { approve: true }).subscribe();
    call('POST', '/leave-requests/lr-1/approve', { approve: true }).flush({});
  });
});
