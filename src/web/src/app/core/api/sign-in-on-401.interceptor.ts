import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Injector, inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

/**
 * A 401 from any request means no valid credential (ADR 0018 GR-015): the app shows the
 * sign-in screen. The 401 from `POST /auth/login` itself stays on the sign-in screen as its
 * own message, and the 401 from `GET /auth/me` means nobody is signed in, which is the shell's
 * normal state before sign-in — neither is redirected (ADR 0026). No token is read, written or
 * refreshed here — the browser holds an HttpOnly cookie (ADR 0023 GR-090).
 */
export const signInOn401Interceptor: HttpInterceptorFn = (request, next) => {
  const injector = inject(Injector);

  return next(request).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        request.url !== '/auth/login' &&
        request.url !== '/auth/me'
      ) {
        const router = injector.get(Router, null);

        if (router) {
          void router.navigateByUrl('/app/sign-in');
        }
      }

      return throwError(() => error);
    }),
  );
};
