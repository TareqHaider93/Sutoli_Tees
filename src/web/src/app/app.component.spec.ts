import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { AppComponent } from './app.component';
import { routes } from './app.routes';
import { SessionService } from './core/session/session.service';

const OWNER = { employeeId: '1', name: 'Tareq Rahman', role: 'owner' };

describe('AppComponent', () => {
  let server: HttpTestingController;
  let fixture: ComponentFixture<AppComponent>;

  /** The shell, opened the way the browser opens it: it asks `GET /auth/me` who is signed in. */
  function open(): HTMLElement {
    fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();

    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideRouter(routes), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    server = TestBed.inject(HttpTestingController);
  });

  afterEach(() => server.verify());

  it('renders the application title', () => {
    const page = open();
    server.expectOne('/auth/me').flush(OWNER);
    fixture.detectChanges();

    const heading: HTMLElement = page.querySelector('h1')!;

    expect(heading.textContent).toContain('Sutoli Tees');
  });

  it('offers a keyboard route past the shell', () => {
    const page = open();
    server.expectOne('/auth/me').flush(OWNER);
    fixture.detectChanges();

    const skipLink: HTMLAnchorElement = page.querySelector('.skip-link')!;

    expect(skipLink.getAttribute('href')).toBe('#main');
    expect(page.querySelector('#main')).not.toBeNull();
  });

  it('names who is signed in, from the server, after a reload', () => {
    const page = open();
    server.expectOne('/auth/me').flush(OWNER);
    fixture.detectChanges();

    expect(TestBed.inject(SessionService).name()).toBe('Tareq Rahman');
    expect(TestBed.inject(SessionService).role()).toBe('owner');
    expect(page.querySelector('[data-testid=signed-in-as]')?.textContent).toContain(
      'Tareq Rahman, owner',
    );
    expect([...page.querySelectorAll('button')].map((button) => button.textContent?.trim())).toContain(
      'Sign out',
    );
  });

  it('offers sign-in and no sign-out when nobody is signed in', () => {
    const page = open();
    server.expectOne('/auth/me').flush(
      {
        errors: [
          { field: 'authorization', code: 'unauthenticated', message: 'Sign in to continue.' },
        ],
      },
      { status: 401, statusText: 'Unauthorized' },
    );
    fixture.detectChanges();

    expect(page.querySelector('[data-testid=signed-in-as]')).toBeNull();
    expect([...page.querySelectorAll('button')].map((button) => button.textContent?.trim())).not.toContain(
      'Sign out',
    );
    expect(page.querySelector('a[href="/app/sign-in"]')).not.toBeNull();
  });

  it('signs out through the server and forgets the caller', () => {
    const page = open();
    server.expectOne('/auth/me').flush(OWNER);
    fixture.detectChanges();

    const signOut = [...page.querySelectorAll('button')].find(
      (button) => button.textContent?.trim() === 'Sign out',
    )!;
    signOut.click();

    const request = server.expectOne('/auth/logout');
    expect(request.request.method).toBe('POST');
    expect(request.request.withCredentials).toBe(true);
    request.flush(null, { status: 204, statusText: 'No Content' });
    fixture.detectChanges();

    expect(TestBed.inject(SessionService).signedIn()).toBe(false);
    expect(page.querySelector('[data-testid=signed-in-as]')).toBeNull();
  });
});
