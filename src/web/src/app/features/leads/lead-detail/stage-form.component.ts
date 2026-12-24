import { ChangeDetectionStrategy, Component, inject, input, output, signal } from '@angular/core';
import { FormControl, NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';

import { ApiClient } from '../../../core/api/api-client.service';
import { Submission } from '../../../shared/submission';
import { STAGES, StageMove } from '../lead-contracts';

/**
 * Every stage is offered: the server decides which moves are legal (ADR 0021 GR-087) and refuses
 * the others with a 422 the form shows beside the field, so the browser decides no stage rule
 * (ADR 0005). The amount is asked for only when the chosen stage is won, because that is the one
 * move the server refuses without it (ADR 0019 GR-056).
 */
@Component({
  selector: 'app-stage-form',
  imports: [ReactiveFormsModule],
  templateUrl: './stage-form.component.html',
  styleUrl: '../../../shared/form.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StageFormComponent {
  private readonly api = inject(ApiClient);

  readonly leadId = input.required<string>();
  readonly moved = output();

  protected readonly form = inject(NonNullableFormBuilder).group({
    stage: '',
    reason: '',
    amount: new FormControl<number | null>(null),
  });
  protected readonly fields = Object.keys(this.form.controls);
  protected readonly submission = new Submission();
  protected readonly saved = signal(false);
  protected readonly stages = STAGES;

  protected move(): void {
    const { stage, reason, amount } = this.form.getRawValue();
    const change: StageMove = {
      stage,
      reason: stage === 'lost' ? reason : null,
      amount: stage === 'won' ? amount : null,
    };

    this.saved.set(false);
    this.submission.send(
      () => this.api.moveStage(this.leadId(), change),
      () => {
        this.saved.set(true);
        this.form.reset();
        this.moved.emit();
      },
    );
  }
}
