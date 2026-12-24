import { ChangeDetectionStrategy, Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { ApiClient } from './core/api/api-client.service';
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
  private readonly api = inject(ApiClient);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly session = inject(SessionService);

  protected readonly title = 'Sutoli Tees';

  constructor() {
    // The session is in memory, so a reload forgets it (ADR 0023 GR-090). The shell asks the
    // server who the cookie names, which is the only authority (ADR 0026). A 401 means nobody is
    // signed in, which is this screen's ordinary state before sign-in.
    this.api
      .readMe()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (employee) => this.session.signedInAs(employee),
        error: () => this.session.forgotten(),
      });
  }

  /** A navigable item is hidden for a role ADR 0013's matrix denies (visibility only). */
  protected shows(surface: Surface): boolean {
    return mayOpen(this.session.role(), surface);
  }

  /** ADR 0026: the server clears the cookie, the shell forgets the caller, and sign-in is next. */
  protected signOut(): void {
    this.api
      .signOut()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.session.forgotten();
        void this.router.navigateByUrl('/app/sign-in');
      });
  }
}
