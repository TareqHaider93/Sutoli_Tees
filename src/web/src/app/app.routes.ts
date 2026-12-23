import { Routes } from '@angular/router';

/**
 * The API owns the root paths — /leads, /leave-requests, /attendance, /roster,
 * /roster-entries, /targets, /reports, /health and /swagger. They are served by the back
 * end and are proxied untouched by nginx and by proxy.conf.json.
 *
 * Every screen of this front end therefore lives under /app. A screen route must never
 * collide with an API path, because both are served from the same origin
 * (docs/adr/0011 — single-origin deployment, no CORS, no token handling in JavaScript).
 *
 * Each unit adds its own routes here as its surfaces are built. The surface names come from
 * aidlc-docs/inception/application-design/use-cases.md; which role may open which surface is
 * still PENDING there, so no route is guarded yet.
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
    path: 'app/leads',
    title: 'Leads | Sutoli Tees',
    loadComponent: () =>
      import('./crm/lead-list/lead-list.component').then((m) => m.LeadListComponent),
  },
  {
    path: 'app/leads/new',
    title: 'Create a lead | Sutoli Tees',
    loadComponent: () =>
      import('./crm/lead-editor/lead-editor.component').then((m) => m.LeadEditorComponent),
  },
  {
    path: 'app/leads/:id',
    title: 'Lead | Sutoli Tees',
    loadComponent: () =>
      import('./crm/lead-detail/lead-detail.component').then((m) => m.LeadDetailComponent),
  },
  {
    path: 'app/lead-report',
    title: 'Lead report | Sutoli Tees',
    loadComponent: () =>
      import('./crm/lead-report/lead-report.component').then((m) => m.LeadReportComponent),
  },
  {
    path: 'app/roster',
    title: 'Weekly roster | Sutoli Tees',
    loadComponent: () => import('./hr/roster/roster.component').then((m) => m.RosterComponent),
  },
  {
    path: 'app/attendance',
    title: 'Check-in and check-out | Sutoli Tees',
    loadComponent: () =>
      import('./hr/attendance/attendance.component').then((m) => m.AttendanceComponent),
  },
  {
    path: 'app/target',
    title: 'My monthly target | Sutoli Tees',
    loadComponent: () => import('./hr/monthly-target/target.component').then((m) => m.TargetComponent),
  },
  {
    path: '**',
    loadComponent: () => import('./not-found.component').then((m) => m.NotFoundComponent),
  },
];
