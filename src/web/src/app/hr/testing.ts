import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';

export interface Screen {
  server: HttpTestingController;
  fixture: ComponentFixture<unknown>;
  text(): string;
  alerts(): string;
  press(label: string): void;
}

export function openScreen(component: Type<unknown>): Screen {
  TestBed.configureTestingModule({
    providers: [provideHttpClient(), provideHttpClientTesting()],
  });

  const fixture = TestBed.createComponent<unknown>(component);
  const root: HTMLElement = fixture.nativeElement;
  fixture.detectChanges();

  return {
    server: TestBed.inject(HttpTestingController),
    fixture,
    text: () => root.textContent.replace(/\s+/g, ' '),
    alerts: () =>
      [...root.querySelectorAll('[role=alert]')].map((alert) => alert.textContent.trim()).join(''),
    press: (label) => {
      const button = [...root.querySelectorAll('button')].find(
        (candidate) => candidate.textContent.trim() === label,
      );

      if (!button) {
        throw new Error(`No button reads "${label}"`);
      }

      button.click();
      fixture.detectChanges();
    },
  };
}

export async function settle(screen: Screen): Promise<void> {
  await screen.fixture.whenStable();
  screen.fixture.detectChanges();
}

export function refusal(message: string, field = '') {
  return { errors: [{ field, code: 'refused', message }] };
}
