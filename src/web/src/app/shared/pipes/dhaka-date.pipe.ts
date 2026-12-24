import { Pipe, PipeTransform } from '@angular/core';

import { formatDay, formatMoment } from '../format';

/**
 * UTC instant → Asia/Dhaka display (ADR 0002; ADR 0016 GR-027), never the browser-local zone.
 * `kind: 'day'` formats a calendar date (YYYY-MM-DD) as its weekday, day and month.
 */
@Pipe({ name: 'dhakaDate' })
export class DhakaDatePipe implements PipeTransform {
  transform(value: string, kind: 'moment' | 'day' = 'moment'): string {
    return kind === 'day' ? formatDay(value) : formatMoment(value);
  }
}
