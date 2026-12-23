import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, input, output, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';

import { Submission } from '../../shared/submission';
import { STAGES, StageMove } from '../crm-contracts';

/** Every stage is offered: which moves are legal is GR-087, and the server refuses the others. */
@Component({
  selector: 'app-stage-form',
  imports: [ReactiveFormsModule],
  templateUrl: './stage-form.component.html',
  styleUrl: '../../shared/form.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StageFormComponent {
  private readonly http = inject(HttpClient);

  readonly leadId = input.required<string>();
  readonly moved = output();

  protected readonly form = inject(NonNullableFormBuilder).group({ stage: '', reason: '' });
  protected readonly fields = Object.keys(this.form.controls);
  protected readonly submission = new Submission();
  protected readonly saved = signal(false);
  protected readonly stages = STAGES;

  protected move(): void {
    const { stage, reason } = this.form.getRawValue();
    const change: StageMove = { stage, reason: stage === 'lost' ? reason : null };

    this.saved.set(false);
    this.submission.send(
      () => this.http.patch(`/leads/${encodeURIComponent(this.leadId())}/stage`, change),
      () => {
        this.saved.set(true);
        this.form.reset();
        this.moved.emit();
      },
    );
  }
}
