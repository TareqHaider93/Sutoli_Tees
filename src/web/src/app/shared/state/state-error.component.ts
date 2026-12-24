import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

import { readApiErrors } from '../../core/api/api-error';
import { LABELS } from '../labels';

/**
 * The error state every surface reuses: the server's own typed message, never a stack trace,
 * with a retry reachable from the keyboard. PENDING: wording is GR-070.
 */
@Component({
  selector: 'app-state-error',
  template: `
    <div data-testid="state-error">
      <div role="alert">
        @for (problem of problems(); track $index) {
          <p class="error">{{ problem.message }}</p>
        }
      </div>
      <button type="button" (click)="retry.emit()">{{ labels.tryAgain }}</button>
    </div>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StateErrorComponent {
  readonly error = input.required<unknown>();
  readonly retry = output();

  protected readonly labels = LABELS;
  protected readonly problems = computed(() => readApiErrors(this.error()));
}
