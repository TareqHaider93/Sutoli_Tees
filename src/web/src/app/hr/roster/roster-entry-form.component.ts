import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';

import { formatDay } from '../../shared/format';
import { Submission } from '../../shared/submission';
import { NewRosterEntry, RosterWeek } from '../hr-contracts';

@Component({
  selector: 'app-roster-entry-form',
  imports: [ReactiveFormsModule],
  templateUrl: './roster-entry-form.component.html',
  styleUrl: '../../shared/form.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RosterEntryFormComponent {
  private readonly http = inject(HttpClient);

  readonly week = input.required<RosterWeek>();
  readonly added = output();

  /** Suggestions come from the week on screen: the brief names no endpoint that lists employees. */
  protected readonly people = computed(() => [
    ...new Map(
      this.week().days.flatMap((day) =>
        day.entries.map((entry) => [entry.employeeId, entry.employeeName] as const),
      ),
    ),
  ]);

  protected readonly form = inject(NonNullableFormBuilder).group({
    employeeId: '',
    date: '',
    shiftId: '',
  });
  protected readonly fields = Object.keys(this.form.controls);
  protected readonly submission = new Submission();
  protected readonly saved = signal(false);

  protected readonly formatDay = formatDay;

  protected save(): void {
    const entry: NewRosterEntry = this.form.getRawValue();

    this.saved.set(false);
    this.submission.send(
      () => this.http.post('/roster-entries', entry),
      () => {
        this.saved.set(true);
        this.form.reset();
        this.added.emit();
      },
    );
  }
}
