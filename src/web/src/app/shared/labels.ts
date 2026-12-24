/**
 * The one English label set every screen and UI test shares. ADR 0021 answered GR-070 with one
 * English label set as the bootstrap; Bangla labels are a future input.
 *
 * PENDING: the exact wording of every label is GR-070 — the literals below and in the screen
 * templates are the bootstrap set the UI tests assert on, not a ruling on wording.
 */
export const LABELS = {
  tryAgain: 'Try again',
  pageNotFound: 'This page does not exist',
} as const;
