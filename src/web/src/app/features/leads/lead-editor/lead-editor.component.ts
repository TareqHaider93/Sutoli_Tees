import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormControl, NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { ApiClient } from '../../../core/api/api-client.service';
import { Submission } from '../../../shared/submission';
import { Lead, NewLead } from '../lead-contracts';

/**
 * Creates only: the brief names no endpoint that changes an existing lead's details (PENDING —
 * no gap row id; GR-066 closes the endpoint list). A 201 is returned whether the lead is
 * assigned or waiting (ADR 0017 GR-049); the detail screen shows the waiting state.
 */
@Component({
  selector: 'app-lead-editor',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './lead-editor.component.html',
  styleUrl: '../../../shared/form.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LeadEditorComponent {
  private readonly api = inject(ApiClient);
  private readonly router = inject(Router);

  protected readonly form = inject(NonNullableFormBuilder).group({
    customerName: '',
    quantity: new FormControl<number | null>(null),
    sizes: '',
    colours: '',
    deadline: '',
  });
  protected readonly inputs = [
    { name: 'customerName', label: 'Customer name', type: 'text', hint: '' },
    { name: 'quantity', label: 'Pieces', type: 'number', hint: '' },
    { name: 'sizes', label: 'Sizes', type: 'text', hint: 'For example: 100 M, 200 L' },
    { name: 'colours', label: 'Colours', type: 'text', hint: 'For example: navy, white' },
    { name: 'deadline', label: 'Deadline', type: 'date', hint: '' },
  ];
  protected readonly fields = Object.keys(this.form.controls);
  protected readonly submission = new Submission();

  protected save(): void {
    const lead: NewLead = this.form.getRawValue();

    this.submission.send(
      () => this.api.createLead<Lead>(lead),
      (created) => this.router.navigate(['/app/leads', created.id]),
    );
  }
}
