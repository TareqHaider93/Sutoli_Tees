/**
 * The response shape the API serves (ADR 0025): the server's MonthlyTargetResponse in
 * src/api/SutoliTees/Contracts/ (TargetContracts.cs). The screen reads the fields from nowhere
 * else and tolerates the extra ones the server sends.
 */

/** Amounts are decimal text, because a JSON number would become a float in the browser (GR-057). */
export interface MonthlyTarget {
  /** YYYY-MM, the caller's current Dhaka month */
  month: string;
  /** null when no target is set for the month */
  target: string | null;
  wonRevenue: string;
}
