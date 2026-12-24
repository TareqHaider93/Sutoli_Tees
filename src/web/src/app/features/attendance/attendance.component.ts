import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ApiClient } from '../../core/api/api-client.service';
import { ApiFieldError, readApiErrors } from '../../core/api/api-error';
import { DhakaDatePipe } from '../../shared/pipes/dhaka-date.pipe';
import { StateEmptyComponent } from '../../shared/state/state-empty.component';
import { AttendanceRecord } from './attendance-contracts';

type AttendanceAction = 'check-in' | 'check-out';

/**
 * Both actions stay available because the brief names no endpoint that reads today's record, so
 * after a reload only the server knows whether the person is checked in. It refuses the wrong one.
 */
@Component({
  selector: 'app-attendance',
  imports: [DhakaDatePipe, StateEmptyComponent],
  templateUrl: './attendance.component.html',
  styleUrl: './attendance.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AttendanceComponent {
  private readonly api = inject(ApiClient);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly record = signal<AttendanceRecord | null>(null);
  protected readonly checkedIn = computed(() => this.record()?.checkedOutAt === null);
  protected readonly working = signal<AttendanceAction | null>(null);
  protected readonly errors = signal<ApiFieldError[]>([]);

  protected send(action: AttendanceAction): void {
    if (this.working()) {
      return;
    }

    this.working.set(action);
    this.errors.set([]);

    const request =
      action === 'check-in'
        ? this.api.checkIn<AttendanceRecord>()
        : this.api.checkOut<AttendanceRecord>();

    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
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
