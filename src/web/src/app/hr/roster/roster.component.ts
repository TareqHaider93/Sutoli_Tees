import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';

import { addDays, formatDay } from '../../shared/format';
import { RosterDay, RosterWeek } from '../hr-contracts';
import { LoadFailureComponent } from '../../shared/load-failure.component';
import { RosterEntryFormComponent } from './roster-entry-form.component';

const DAYS_IN_WEEK = 7;

@Component({
  selector: 'app-roster',
  imports: [LoadFailureComponent, RosterEntryFormComponent],
  templateUrl: './roster.component.html',
  styleUrl: './roster.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RosterComponent {
  /**
   * Any date inside the wanted week. Empty until the person picks one, so the server chooses
   * the default week — GR-030 leaves both the default and the format of `week=` open.
   */
  protected readonly week = signal('');

  protected readonly roster = httpResource<RosterWeek>(() => {
    const week = this.week();

    return week ? { url: '/roster', params: { week } } : { url: '/roster' };
  });

  protected readonly firstDay = computed(() =>
    this.roster.hasValue() ? this.roster.value().days.at(0)?.date : undefined,
  );
  protected readonly isEmpty = computed(
    () => this.roster.hasValue() && this.roster.value().days.every((day) => !day.entries.length),
  );

  protected readonly formatDay = formatDay;
  protected readonly loadingDays = Array.from({ length: DAYS_IN_WEEK }, (_, index) => index);

  protected pickWeek(event: Event): void {
    this.week.set((event.target as HTMLInputElement).value);
  }

  protected moveWeek(direction: 1 | -1): void {
    const from = this.firstDay() ?? this.week();

    if (from) {
      this.week.set(addDays(from, direction * DAYS_IN_WEEK));
    }
  }

  protected entriesFor(day: RosterDay, shiftId: string) {
    return day.entries.filter((entry) => entry.shiftId === shiftId);
  }
}
