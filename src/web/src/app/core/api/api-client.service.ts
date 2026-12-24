import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { SignedInEmployee } from '../session/session.service';

/** `POST /auth/login` body: the employee's email address and password (ADR 0014 GR-011). */
export interface Credentials {
  email: string;
  password: string;
}

/**
 * The one HTTP seam of the front end. It carries the brief's ten paths plus `/health`,
 * `/auth/login`, `/auth/me` and `/auth/logout` and nothing else (ADR 0021 GR-066; ADR 0023 GR-089;
 * ADR 0026). Every call sets `withCredentials: true` so the browser attaches the HttpOnly cookie on
 * the same origin; no `Authorization` header is sent and no token is held (ADR 0023 GR-090;
 * ADR 0014).
 *
 * The lead list and the lead read by identifier are the one paged read `GET /leads` with its
 * `id` filter (ADR 0025); editing an existing lead's fields has no route, so no screen offers it.
 */
@Injectable({ providedIn: 'root' })
export class ApiClient {
  private readonly http = inject(HttpClient);

  private readonly json = { withCredentials: true } as const;

  signIn(credentials: Credentials): Observable<SignedInEmployee> {
    return this.http.post<SignedInEmployee>('/auth/login', credentials, this.json);
  }

  /** `GET /auth/me` — who the cookie names, so the shell survives a reload (ADR 0026). */
  readMe(): Observable<SignedInEmployee> {
    return this.http.get<SignedInEmployee>('/auth/me', this.json);
  }

  /** `POST /auth/logout` — the server clears the cookie and answers 204 (ADR 0026). */
  signOut(): Observable<void> {
    return this.http.post<void>('/auth/logout', {}, this.json);
  }

  health(): Observable<{ status: string }> {
    return this.http.get<{ status: string }>('/health', this.json);
  }

  createLead<T>(body: unknown): Observable<T> {
    return this.http.post<T>('/leads', body, this.json);
  }

  moveStage<T>(id: string, body: unknown): Observable<T> {
    return this.http.patch<T>(`/leads/${encodeURIComponent(id)}/stage`, body, this.json);
  }

  checkIn<T>(): Observable<T> {
    return this.http.post<T>('/attendance/check-in', {}, this.json);
  }

  checkOut<T>(): Observable<T> {
    return this.http.post<T>('/attendance/check-out', {}, this.json);
  }

  readRoster<T>(week?: string): Observable<T> {
    return this.http.get<T>('/roster', week ? { ...this.json, params: { week } } : this.json);
  }

  addRosterEntry<T>(body: unknown): Observable<T> {
    return this.http.post<T>('/roster-entries', body, this.json);
  }

  readOwnTarget<T>(): Observable<T> {
    return this.http.get<T>('/targets/me', this.json);
  }

  readReport<T>(month?: string): Observable<T> {
    return this.http.get<T>('/reports/leads', month ? { ...this.json, params: { month } } : this.json);
  }

  /** `POST /leave-requests` is one of the ten; no surface of the six calls it. */
  requestLeave<T>(body: unknown): Observable<T> {
    return this.http.post<T>('/leave-requests', body, this.json);
  }

  /** `POST /leave-requests/{id}/approve` is one of the ten; no surface of the six calls it. */
  approveLeave<T>(id: string, body: unknown): Observable<T> {
    return this.http.post<T>(`/leave-requests/${encodeURIComponent(id)}/approve`, body, this.json);
  }
}
