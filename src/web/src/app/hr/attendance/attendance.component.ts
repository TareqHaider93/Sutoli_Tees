import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ApiFieldError, readApiErrors } from '../../shared/api-error';
import { formatMoment } from '../../shared/format';
import { AttendanceRecord } from '../hr-contracts';

type AttendanceAction = 'check-in' | 'check-out';

/**
 * Both actions stay available because the brief names no endpoint that reads today's record, so
 * after a reload only the server knows whether the person is checked in. It refuses the wrong one.
 */
@Component({
  selector: 'app-attendance',
  templateUrl: './attendance.component.html',
  styleUrl: './attendance.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AttendanceComponent {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly record = signal<AttendanceRecord | null>(null);
  protected readonly checkedIn = computed(() => this.record()?.checkedOutAt === null);
  protected readonly working = signal<AttendanceAction | null>(null);
  protected readonly errors = signal<ApiFieldError[]>([]);

  protected readonly formatMoment = formatMoment;

  protected send(action: AttendanceAction): void {
    if (this.working()) {
      return;
    }

    this.working.set(action);
    this.errors.set([]);

    this.http
      .post<AttendanceRecord>(`/attendance/${action}`, {})
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (record) => {
          this.working.set(null);
          this.record.set(record);
        },
        error: (error: unknown) => {
          this.working.set(null);
          this.errors.set(readApiErrors(error));
        },
      });
  }
}
