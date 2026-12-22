import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { AppComponent } from './app.component';
import { routes } from './app.routes';

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideRouter(routes)],
    }).compileComponents();
  });

  it('renders the application title', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();

    const heading: HTMLElement = fixture.nativeElement.querySelector('h1');

    expect(heading.textContent).toContain('Sutoli Tees');
  });

  it('offers a keyboard route past the shell', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();

    const skipLink: HTMLAnchorElement = fixture.nativeElement.querySelector('.skip-link');

    expect(skipLink.getAttribute('href')).toBe('#main');
    expect(fixture.nativeElement.querySelector('#main')).not.toBeNull();
  });
});
