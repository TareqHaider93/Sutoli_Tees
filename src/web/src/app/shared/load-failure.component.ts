import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

import { NotFoundComponent } from '../not-found.component';
import { isNotFound, readApiErrors } from './api-error';

/** A 404 reads the same whether the record is missing or belongs to someone else (docs/adr/0003). */
@Component({
  selector: 'app-load-failure',
  imports: [NotFoundComponent],
  template: `
    @if (notFound()) {
      <app-not-found>This {{ missing() }} does not exist</app-not-found>
    } @else {
      <div role="alert">
        @for (problem of problems(); track $index) {
          <p class="error">{{ problem.message }}</p>
        }
      </div>
      <button type="button" (click)="retry.emit()">Try again</button>
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoadFailureComponent {
  readonly error = input.required<unknown>();
  readonly missing = input('page');
  readonly retry = output();

  protected readonly notFound = computed(() => isNotFound(this.error()));
  protected readonly problems = computed(() => readApiErrors(this.error()));
}
