import { Pipe, PipeTransform } from '@angular/core';

import { formatTaka } from '../format';

/**
 * Money in taka with its sign (MR-7; ADR 0019 GR-057/GR-058): `৳5,00,000.00`, string-based,
 * never a float. The sign and grouping are provisional — GR-058 leaves the sign form open, and
 * formatTaka is the one place it is set.
 */
@Pipe({ name: 'taka' })
export class TakaPipe implements PipeTransform {
  transform(amount: string): string {
    return formatTaka(amount);
  }
}
