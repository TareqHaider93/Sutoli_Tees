import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The empty state every surface reuses: a real label and the action that fills it, no filler. */
@Component({
  selector: 'app-state-empty',
  template: '<div data-testid="state-empty"><ng-content /></div>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StateEmptyComponent {}
