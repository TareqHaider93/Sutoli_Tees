import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { formatDate } from '../../../shared/format';
import { LoadFailureComponent } from '../../../shared/load-failure.component';
import { StateEmptyComponent } from '../../../shared/state/state-empty.component';
import { StateLoadingComponent } from '../../../shared/state/state-loading.component';
import { Lead, Page, STAGES } from '../lead-contracts';
import { LeadReportComponent } from './lead-report.component';

/** The page, filter, search and sort live in the address, so Back returns to the same list. */
@Component({
  selector: 'app-lead-list',
  imports: [
    LeadReportComponent,
    LoadFailureComponent,
    RouterLink,
    StateEmptyComponent,
    StateLoadingComponent,
  ],
  templateUrl: './lead-list.component.html',
  styleUrl: './lead-list.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LeadListComponent {
  private readonly router = inject(Router);

  readonly page = input<string>();
  readonly stage = input<string>();
  readonly search = input<string>();
  readonly sort = input<string>();

  /**
   * `GET /leads` takes `page`, `size`, `stage`, `search`, `sort` and `id`, all optional, and
   * answers the server's own page (ADR 0025). Only what the person chose is sent: the page size
   * and the default sort are the server's (GR-079, closed by ADR 0025).
   */
  protected readonly leads = httpResource<Page<Lead>>(() => ({
    url: '/leads',
    params: this.query(),
    withCredentials: true,
  }));

  protected readonly narrowed = computed(() => !!this.stage() || !!this.search());

  protected readonly stages = STAGES;
  protected readonly formatDate = formatDate;

  /** Only what the person chose is sent: the page size and the defaults are the server's. */
  private query(): Record<string, string> {
    const chosen = {
      page: this.page(),
      stage: this.stage(),
      search: this.search(),
      sort: this.sort(),
    };

    return Object.fromEntries(
      Object.entries(chosen).filter((entry): entry is [string, string] => !!entry[1]),
    );
  }

  protected narrow(event: Event, form: HTMLFormElement): void {
    event.preventDefault();

    const chosen = Object.fromEntries(
      [...new FormData(form)].map(([name, value]) => [name, value || null]),
    );

    this.router.navigate([], { queryParams: chosen });
  }
}
