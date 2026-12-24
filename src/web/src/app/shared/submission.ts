import { DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';

import { ApiFieldError, readApiErrors } from '../core/api/api-error';

/** One write at a time, never retried by the screen, because GR-052 leaves duplicates undecided. */
export class Submission {
  private readonly destroyRef = inject(DestroyRef);

  readonly working = signal(false);
  readonly errors = signal<ApiFieldError[]>([]);

  send<T>(request: () => Observable<T>, onSuccess: (answer: T) => void): void {
    if (this.working()) {
      return;
    }

    this.working.set(true);
    this.errors.set([]);

    request()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (answer) => {
          this.working.set(false);
          onSuccess(answer);
        },
        error: (error: unknown) => {
          this.working.set(false);
          this.errors.set(readApiErrors(error));
        },
      });
  }

  errorFor(field: string): string | undefined {
    return this.errors().find((error) => error.field === field)?.message;
  }

  errorsOutside(fields: string[]): ApiFieldError[] {
    return this.errors().filter((error) => !fields.includes(error.field));
  }
}
