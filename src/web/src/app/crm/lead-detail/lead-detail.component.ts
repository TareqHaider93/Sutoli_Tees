import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';

import { NotFoundComponent } from '../../not-found.component';
import { formatDate, formatMoment } from '../../shared/format';
import { LoadFailureComponent } from '../../shared/load-failure.component';
import { Lead, Page } from '../crm-contracts';
import { StageFormComponent } from './stage-form.component';

@Component({
  selector: 'app-lead-detail',
  imports: [LoadFailureComponent, NotFoundComponent, RouterLink, StageFormComponent],
  templateUrl: './lead-detail.component.html',
  styleUrl: './lead-detail.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LeadDetailComponent {
  readonly id = input.required<string>();

  /**
   * The brief names no endpoint that reads one lead, so the list is asked for this id alone
   * rather than adding an eleventh endpoint. The `id` filter is assumed.
   */
  protected readonly found = httpResource<Page<Lead>>(() => ({
    url: '/leads',
    params: { id: this.id() },
  }));

  protected readonly lead = computed(() =>
    this.found.hasValue() ? this.found.value().items.find((lead) => lead.id === this.id()) : undefined,
  );

  protected readonly formatDate = formatDate;
  protected readonly formatMoment = formatMoment;
}
