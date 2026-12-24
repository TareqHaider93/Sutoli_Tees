import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { ApiClient, Credentials } from '../../core/api/api-client.service';
import { SessionService } from '../../core/session/session.service';
import { Submission } from '../../shared/submission';

/**
 * Signs an employee in with their email address and password (ADR 0014 GR-011). The server sets
 * the HttpOnly cookie and the 200 body carries `employeeId`, `name`, `role` — no token (ADR 0023
 * GR-090; bolt 001's design). A wrong password and an unknown email answer the same 401, so one
 * message is shown and the form does not say which was wrong (ADR 0023 GR-089; QA-11).
 *
 * PENDING: the exact wording of every label is GR-070 — the literals are the bootstrap English
 * label set the UI tests assert on.
 */
@Component({
  selector: 'app-sign-in',
  imports: [ReactiveFormsModule],
  templateUrl: './sign-in.component.html',
  styleUrl: '../../shared/form.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInComponent {
  private readonly api = inject(ApiClient);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  protected readonly form = inject(NonNullableFormBuilder).group({ email: '', password: '' });
  protected readonly fields = Object.keys(this.form.controls);
  protected readonly submission = new Submission();

  protected signIn(): void {
    const credentials: Credentials = this.form.getRawValue();

    this.submission.send(
      () => this.api.signIn(credentials),
      (employee) => {
        this.session.signedInAs(employee);
        void this.router.navigateByUrl('/app/roster');
      },
    );
  }
}
