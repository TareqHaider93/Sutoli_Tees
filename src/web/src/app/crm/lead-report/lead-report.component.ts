import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import { formatMonth } from '../../shared/format';
import { LoadFailureComponent } from '../../shared/load-failure.component';
import { LeadReport } from '../crm-contracts';

@Component({
  selector: 'app-lead-report',
  imports: [LoadFailureComponent, RouterLink],
  templateUrl: './lead-report.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LeadReportComponent {
  /** Empty until the person picks one, so the server chooses the default month (GR-030). */
  protected readonly month = signal('');

  protected readonly report = httpResource<LeadReport>(() => {
    const month = this.month();

    return month ? { url: '/reports/leads', params: { month } } : { url: '/reports/leads' };
  });

  protected readonly totals = computed(() => {
    const people = this.report.hasValue() ? this.report.value().salespeople : [];
    const sum = (count: 'won' | 'open' | 'lost') =>
      people.reduce((total, person) => total + person[count], 0);

    return [
      { label: 'Won', count: sum('won') },
      { label: 'Open', count: sum('open') },
      { label: 'Lost', count: sum('lost') },
    ];
  });

  protected readonly formatMonth = formatMonth;

  protected pickMonth(event: Event): void {
    this.month.set((event.target as HTMLInputElement).value);
  }
}
