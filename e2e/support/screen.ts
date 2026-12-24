import type { Locator, Page } from '@playwright/test';

/**
 * The screen-reading helpers the specs share. A screen states an order as a definition list, so
 * one helper reads a term's value; the Bangla digits keep a generated customer name in Bangla.
 */

const BANGLA_DIGITS = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];

/** The value the screen shows for a term of a definition list (`<dt>` then its `<dd>`). */
export function definitionOf(page: Page, term: string): Locator {
  const exact = new RegExp(`^\\s*${term}\\s*$`);

  return page.locator('dt').filter({ hasText: exact }).locator('xpath=following-sibling::dd[1]');
}

/** ASCII digits as Bangla digits, so a unique suffix does not put Latin text in a Bangla name. */
export function banglaDigits(value: string): string {
  return [...value].map((digit) => BANGLA_DIGITS[Number(digit)] ?? digit).join('');
}

/**
 * A suffix no other parallel test can produce. The two projects and the workers inside them all
 * write to the one database, and no route deletes a lead or a roster entry, so a record's name
 * has to be unique per run rather than per suite.
 */
export function uniqueSuffix(): string {
  return `${Date.now().toString(36)}${Math.random().toString(36).slice(2, 8)}`;
}
