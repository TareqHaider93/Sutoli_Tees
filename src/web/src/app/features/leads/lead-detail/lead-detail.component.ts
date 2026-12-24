import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';

import { formatDate } from '../../../shared/format';
import { LoadFailureComponent } from '../../../shared/load-failure.component';
import { DhakaDatePipe } from '../../../shared/pipes/dhaka-date.pipe';
import { StateLoadingComponent } from '../../../shared/state/state-loading.component';
import { StateNotFoundComponent } from '../../../shared/state/state-not-found.component';
import { Lead, Page } from '../lead-contracts';
import { StageFormComponent } from './stage-form.component';

@Component({
  selector: 'app-lead-detail',
  imports: [
    DhakaDatePipe,
    LoadFailureComponent,
    RouterLink,
    StageFormComponent,
    StateLoadingComponent,
    StateNotFoundComponent,
  ],
  templateUrl: './lead-detail.component.html',
  styleUrl: './lead-detail.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LeadDetailComponent {
  readonly id = input.required<string>();

  /**
   * `GET /leads?id=` narrows the visible set to one lead (ADR 0025): a GUID that is missing or
   * outside scope is an empty page, never a 404, so the screen reads both as the same not-found
   * state (ADR 0003).
   */
  protected readonly found = httpResource<Page<Lead>>(() => ({
    url: '/leads',
    params: { id: this.id() },
    withCredentials: true,
  }));

  protected readonly lead = computed(() =>
    this.found.hasValue() ? this.found.value().items.find((lead) => lead.id === this.id()) : undefined,
  );

  protected readonly formatDate = formatDate;
}
