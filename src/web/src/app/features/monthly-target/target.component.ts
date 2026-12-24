import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed } from '@angular/core';

import { formatMonth, formatTaka, percentOf } from '../../shared/format';
import { LoadFailureComponent } from '../../shared/load-failure.component';
import { StateLoadingComponent } from '../../shared/state/state-loading.component';
import { MonthlyTarget } from './target-contracts';

@Component({
  selector: 'app-target',
  imports: [LoadFailureComponent, StateLoadingComponent],
  templateUrl: './target.component.html',
  styleUrl: './target.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TargetComponent {
  protected readonly target = httpResource<MonthlyTarget>(() => ({
    url: '/targets/me',
    withCredentials: true,
  }));

  /** Text, so that a month with nothing won still shows its 0%. */
  protected readonly reached = computed(() => {
    const current = this.target.hasValue() ? this.target.value() : undefined;

    return current?.target ? percentOf(current.wonRevenue, current.target) : null;
  });

  protected readonly formatMonth = formatMonth;
  protected readonly formatTaka = formatTaka;
}
