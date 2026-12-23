import { ChangeDetectionStrategy, Component } from '@angular/core';

/**
 * The one state every surface must be able to show (use-cases.md §The six surfaces):
 * a record that does not exist, or that the person may not see, reads the same. The server
 * answers 404 for both, so this text must never hint that a record exists.
 */
@Component({
  selector: 'app-not-found',
  template: '<h2><ng-content>This page does not exist</ng-content></h2>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotFoundComponent {}
