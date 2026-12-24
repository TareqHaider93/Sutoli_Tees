import { Injectable, computed, signal } from '@angular/core';

/**
 * What `POST /auth/login` and `GET /auth/me` answer: the signed-in employee's identifier, name and
 * role — no token (bolt 001's design, §"API: `POST /auth/login`"; ADR 0026). This is an agent
 * design decision reviewed at a checkpoint, not a human ruling; the HttpOnly cookie stays
 * unreadable and no token is ever held (ADR 0023 GR-090; ADR 0021 GR-066).
 */
export interface SignedInEmployee {
  employeeId: string;
  name: string;
  role: string;
}

/**
 * The caller state the visibility guard reads. In memory only: nothing is written to
 * localStorage or sessionStorage, no cookie is read and no token is held (ADR 0023 GR-090). A
 * reload forgets the role, so the shell asks `GET /auth/me` who the cookie names (ADR 0026); the
 * server stays the authority on every call.
 *
 * PENDING: the exact wording of the shell's identity line is GR-070 — the literals are the
 * bootstrap English label set the UI tests assert on.
 */
@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly caller = signal<SignedInEmployee | null>(null);

  readonly signedIn = computed(() => this.caller() !== null);
  readonly role = computed(() => this.caller()?.role ?? null);
  readonly employeeId = computed(() => this.caller()?.employeeId ?? null);
  readonly name = computed(() => this.caller()?.name ?? null);

  signedInAs(employee: SignedInEmployee): void {
    this.caller.set(employee);
  }

  forgotten(): void {
    this.caller.set(null);
  }
}
