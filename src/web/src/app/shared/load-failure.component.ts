import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

import { isNotFound } from '../core/api/api-error';
import { StateErrorComponent } from './state/state-error.component';
import { StateNotFoundComponent } from './state/state-not-found.component';

/** A 404 reads the same whether the record is missing or belongs to someone else (docs/adr/0003). */
@Component({
  selector: 'app-load-failure',
  imports: [StateErrorComponent, StateNotFoundComponent],
  template: `
    @if (notFound()) {
      <app-state-not-found [label]="'This ' + missing() + ' does not exist'" />
    } @else {
      <app-state-error [error]="error()" (retry)="retry.emit()" />
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoadFailureComponent {
  readonly error = input.required<unknown>();
  readonly missing = input('page');
  readonly retry = output();

  protected readonly notFound = computed(() => isNotFound(this.error()));
}
