import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { routes } from '../../app.routes';
import { SessionService } from '../session/session.service';

describe('surfaceGuard', () => {
  async function openAs(role: string | null, address: string): Promise<RouterTestingHarness> {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter(routes, withComponentInputBinding()),
      ],
    });

    if (role !== null) {
      TestBed.inject(SessionService).signedInAs({ employeeId: '1', name: 'Test', role });
    }

    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(address);
    harness.detectChanges();

    return harness;
  }

  function textOf(harness: RouterTestingHarness): string {
    return harness.fixture.nativeElement.textContent.replace(/\s+/g, ' ');
  }

  // PENDING: which screen state a role-denied 403 shows is not stated (ADR 0018) — the guard
  // refuses a hidden surface with the not-found state, hinting nothing (ADR 0003; GR-070 wording).

  it('refuses_a_salesperson_a_direct_url_to_the_lead_list', async () => {
    const harness = await openAs('salesperson', '/app/leads');

    expect(textOf(harness)).toContain('This page does not exist');
    expect(textOf(harness)).not.toContain('Leads');
  });

  it('refuses_an_operator_a_direct_url_to_the_lead_editor', async () => {
    const harness = await openAs('operator', '/app/leads/new');

    expect(textOf(harness)).toContain('This page does not exist');
  });

  it('refuses_the_owner_a_direct_url_to_their_target', async () => {
    const harness = await openAs('owner', '/app/target');

    expect(textOf(harness)).toContain('This page does not exist');
  });

  it('opens_a_surface_the_role_may_use', async () => {
    const harness = await openAs('operator', '/app/attendance');

    expect(textOf(harness)).toContain('Check-in and check-out');
  });

  it('lets_a_salesperson_open_their_own_target', async () => {
    const harness = await openAs('salesperson', '/app/target');

    TestBed.inject(HttpTestingController)
      .expectOne('/targets/me')
      .flush({ month: '2026-12', target: '500000', wonRevenue: '0' });
    await harness.fixture.whenStable();
    harness.detectChanges();

    expect(textOf(harness)).toContain('৳5,00,000');
  });

  it('leaves_the_guard_open_when_no_role_is_known_because_the_server_answers', async () => {
    const harness = await openAs(null, '/app/attendance');

    expect(textOf(harness)).toContain('Check-in and check-out');
  });
});
