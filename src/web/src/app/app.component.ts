import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { SessionService } from './core/session/session.service';
import { Surface, mayOpen } from './core/visibility';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppComponent {
  private readonly session = inject(SessionService);

  protected readonly title = 'Sutoli Tees';

  /** A navigable item is hidden for a role ADR 0013's matrix denies (visibility only). */
  protected shows(surface: Surface): boolean {
    return mayOpen(this.session.role(), surface);
  }
}
