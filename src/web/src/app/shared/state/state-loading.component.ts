import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The loading state every surface reuses: keeps the layout stable and stays keyboard-reachable. */
@Component({
  selector: 'app-state-loading',
  template: '<div data-testid="state-loading"><ng-content /></div>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StateLoadingComponent {}
