import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component } from '@angular/core';

import { formatMonth, formatTaka } from '../format';
import { MonthlyTarget } from '../hr-contracts';
import { LoadFailureComponent } from '../load-failure.component';

@Component({
  selector: 'app-target',
  imports: [LoadFailureComponent],
  templateUrl: './target.component.html',
  styleUrl: './target.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TargetComponent {
  protected readonly target = httpResource<MonthlyTarget>(() => '/targets/me');

  protected readonly formatMonth = formatMonth;
  protected readonly formatTaka = formatTaka;
}
