import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { SessionService } from '../session/session.service';
import { Surface, mayOpen } from '../visibility';

/**
 * Refuses a direct URL to a surface the caller's role may not open, without a word about the
 * surface: it lands on the not-found screen. Visibility only — the server checks every route
 * (ADR 0013).
 *
 * PENDING: which screen state a role-denied 403 shows is not stated by any source (ADR 0018);
 * the guard answers before any call, so no 403 wording is invented here (GR-070 wording).
 */
export const surfaceGuard: CanActivateFn = (route) => {
  const session = inject(SessionService);
  const router = inject(Router);
  const surface = route.data['surface'] as Surface | undefined;

  if (!surface || mayOpen(session.role(), surface)) {
    return true;
  }

  return router.parseUrl('/app/not-found');
};
