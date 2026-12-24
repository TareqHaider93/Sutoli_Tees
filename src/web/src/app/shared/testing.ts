import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { routes } from '../app.routes';

export interface Screen {
  server: HttpTestingController;
  fixture: ComponentFixture<unknown>;
  text(): string;
  alerts(): string;
  press(label: string): void;
  fill(id: string, value: string): void;
}

export function openScreen(component: Type<unknown>): Screen {
  TestBed.configureTestingModule({
    providers: [provideHttpClient(), provideHttpClientTesting()],
  });

  const fixture = TestBed.createComponent<unknown>(component);
  fixture.detectChanges();

  return readScreen(fixture);
}

/** Opens a screen by its address, for the ones that read their state from it. */
export async function openAddress(address: string): Promise<Screen> {
  TestBed.configureTestingModule({
    providers: [
      provideHttpClient(),
      provideHttpClientTesting(),
      provideRouter(routes, withComponentInputBinding()),
    ],
  });

  const harness = await RouterTestingHarness.create();
  await harness.navigateByUrl(address);
  harness.detectChanges();

  return readScreen(harness.fixture);
}

function readScreen(fixture: ComponentFixture<unknown>): Screen {
  const root: HTMLElement = fixture.nativeElement;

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
    fill: (id, value) => {
      const field = root.querySelector<HTMLInputElement>(`#${id}`);

      if (!field) {
        throw new Error(`No field has the id "${id}"`);
      }

      field.value = value;
      field.dispatchEvent(new Event('input'));
      field.dispatchEvent(new Event('change'));
      fixture.detectChanges();
    },
  };
}

export async function settle(screen: Screen): Promise<void> {
  await screen.fixture.whenStable();
  screen.fixture.detectChanges();
}

/** For a click that navigates or reloads: `settle` would wait for the request it starts. */
export async function settleClick(screen: Screen): Promise<void> {
  await macrotask();
  screen.fixture.detectChanges();
}

/**
 * Waits for a lazily loaded route to activate. `whenStable` cannot tell that a dynamic import is
 * still resolving, and waiting on it would hang on a screen whose own request is still open.
 */
export async function settleNavigation(screen: Screen, leaving: string): Promise<void> {
  const router = TestBed.inject(Router);

  for (let tick = 0; tick < NAVIGATION_TICKS && router.url === leaving; tick++) {
    await macrotask();
  }

  screen.fixture.detectChanges();
}

const NAVIGATION_TICKS = 50;

function macrotask(): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve));
}

export function refusal(message: string, field = '') {
  return { errors: [{ field, code: 'refused', message }] };
}
