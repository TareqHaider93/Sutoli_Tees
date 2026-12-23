import { HttpClient } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';

import { ApiFieldError, readApiErrors } from '../api-error';
import { formatDay } from '../format';
import { NewRosterEntry, RosterWeek } from '../hr-contracts';

const FORM_FIELDS = ['employeeId', 'date', 'shiftId'];

@Component({
  selector: 'app-roster-entry-form',
  imports: [ReactiveFormsModule],
  templateUrl: './roster-entry-form.component.html',
  styleUrl: './roster-entry-form.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RosterEntryFormComponent {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);

  readonly week = input.required<RosterWeek>();
  readonly added = output();

  protected readonly form = inject(NonNullableFormBuilder).group({
    employeeId: '',
    date: '',
    shiftId: '',
  });

  protected readonly saving = signal(false);
  protected readonly saved = signal(false);
  protected readonly errors = signal<ApiFieldError[]>([]);
  protected readonly formErrors = computed(() =>
    this.errors().filter((error) => !FORM_FIELDS.includes(error.field)),
  );

  protected readonly formatDay = formatDay;

  protected errorFor(field: keyof NewRosterEntry): string | undefined {
    return this.errors().find((error) => error.field === field)?.message;
  }

  protected save(): void {
    if (this.saving()) {
      return;
    }

    this.saving.set(true);
    this.saved.set(false);
    this.errors.set([]);

    const entry: NewRosterEntry = this.form.getRawValue();

    this.http
      .post('/roster-entries', entry)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.saved.set(true);
          this.form.reset();
          this.added.emit();
        },
        error: (error: unknown) => {
          this.saving.set(false);
          this.errors.set(readApiErrors(error));
        },
      });
  }
}
