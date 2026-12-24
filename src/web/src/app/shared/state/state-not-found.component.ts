import { ChangeDetectionStrategy, Component, input } from '@angular/core';

import { NotFoundComponent } from '../../not-found.component';
import { LABELS } from '../labels';

/**
 * The permission-denied state: the server answers 404 for a record outside scope exactly as it
 * answers a record that does not exist, so this is the same rendering for both causes and it
 * hints nothing (ADR 0003; ADR 0018 GR-015). PENDING: wording is GR-070.
 */
@Component({
  selector: 'app-state-not-found',
  imports: [NotFoundComponent],
  template: `
    <div data-testid="state-not-found">
      <app-not-found>{{ label() }}</app-not-found>
    </div>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StateNotFoundComponent {
  readonly label = input<string>(LABELS.pageNotFound);
}
