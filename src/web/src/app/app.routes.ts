import { Routes } from '@angular/router';

import { surfaceGuard } from './core/guards/surface.guard';

/**
 * The API owns the root paths — /leads, /leave-requests, /attendance, /roster,
 * /roster-entries, /targets, /reports, /health, /swagger and /auth/login. They are served by
 * the back end and are proxied untouched by nginx and by proxy.conf.json.
 *
 * Every screen of this front end therefore lives under /app. A screen route must never
 * collide with an API path, because both are served from the same origin
 * (docs/adr/0011 — single-origin deployment, no CORS, no token handling in JavaScript;
 * docs/adr/0023 — the sign-in cookie).
 *
 * The surface names come from aidlc-docs/inception/application-design/use-cases.md. Each route
 * states the surface it opens; `surfaceGuard` applies ADR 0013's visibility matrix and is
 * visibility only — the server checks every route.
 */
export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'app',
  },
  {
    path: 'app',
    pathMatch: 'full',
    redirectTo: 'app/roster',
  },
  {
    path: 'app/sign-in',
    title: 'Sign in | Sutoli Tees',
    loadComponent: () =>
      import('./features/sign-in/sign-in.component').then((m) => m.SignInComponent),
  },
  {
    path: 'app/leads',
    title: 'Leads | Sutoli Tees',
    canActivate: [surfaceGuard],
    data: { surface: 'lead-list' },
    loadComponent: () =>
      import('./features/leads/lead-list/lead-list.component').then((m) => m.LeadListComponent),
  },
  {
    path: 'app/leads/new',
    title: 'Create a lead | Sutoli Tees',
    canActivate: [surfaceGuard],
    data: { surface: 'lead-editor' },
    loadComponent: () =>
      import('./features/leads/lead-editor/lead-editor.component').then((m) => m.LeadEditorComponent),
  },
  {
    path: 'app/leads/:id',
    title: 'Lead | Sutoli Tees',
    canActivate: [surfaceGuard],
    data: { surface: 'lead-detail' },
    loadComponent: () =>
      import('./features/leads/lead-detail/lead-detail.component').then((m) => m.LeadDetailComponent),
  },
  {
    path: 'app/roster',
    title: 'Weekly roster | Sutoli Tees',
    canActivate: [surfaceGuard],
    data: { surface: 'roster' },
    loadComponent: () => import('./features/roster/roster.component').then((m) => m.RosterComponent),
  },
  {
    path: 'app/attendance',
    title: 'Check-in and check-out | Sutoli Tees',
    canActivate: [surfaceGuard],
    data: { surface: 'attendance' },
    loadComponent: () =>
      import('./features/attendance/attendance.component').then((m) => m.AttendanceComponent),
  },
  {
    path: 'app/target',
    title: 'My monthly target | Sutoli Tees',
    canActivate: [surfaceGuard],
    data: { surface: 'target' },
    // The folder is not named `target`: the .gitignore build-output rule `target/` matches any
    // directory of that name, so a screen under `features/target/` is never committed.
    loadComponent: () =>
      import('./features/monthly-target/target.component').then((m) => m.TargetComponent),
  },
  {
    path: '**',
    loadComponent: () => import('./not-found.component').then((m) => m.NotFoundComponent),
  },
];
