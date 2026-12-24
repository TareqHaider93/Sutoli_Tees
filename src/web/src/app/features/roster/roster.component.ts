import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';

import { SessionService } from '../../core/session/session.service';
import { mayOpen } from '../../core/visibility';
import { addDays, formatDay, mondayOf } from '../../shared/format';
import { LoadFailureComponent } from '../../shared/load-failure.component';
import { StateEmptyComponent } from '../../shared/state/state-empty.component';
import { StateLoadingComponent } from '../../shared/state/state-loading.component';
import { RosterDay, RosterWeek } from './roster-contracts';
import { RosterEntryFormComponent } from './roster-entry-form.component';

const DAYS_IN_WEEK = 7;

@Component({
  selector: 'app-roster',
  imports: [LoadFailureComponent, RosterEntryFormComponent, StateEmptyComponent, StateLoadingComponent],
  templateUrl: './roster.component.html',
  styleUrl: './roster.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RosterComponent {
  private readonly session = inject(SessionService);

  /** ADR 0013: the roster is read by everyone, edited only by the owner and the sales manager. */
  protected readonly mayEdit = computed(() => mayOpen(this.session.role(), 'roster-edit'));

  /**
   * The Monday of the wanted week. Empty until the person picks one, so the server chooses the
   * current Dhaka week; `week=` is the Monday `yyyy-MM-dd` (ADR 0016 GR-030).
   */
  protected readonly week = signal('');

  protected readonly roster = httpResource<RosterWeek>(() => {
    const week = this.week();

    return week
      ? { url: '/roster', params: { week }, withCredentials: true }
      : { url: '/roster', withCredentials: true };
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
    const picked = (event.target as HTMLInputElement).value;
    this.week.set(picked ? mondayOf(picked) : '');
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
