/**
 * The response and request shapes the API serves (ADR 0025): the server's contracts in
 * src/api/SutoliTees/Contracts/ (RosterContracts.cs). The screens read the fields from nowhere
 * else.
 *
 * The caller's identity rides in the HttpOnly cookie set by POST /auth/login (ADR 0023).
 */

export interface Shift {
  id: string;
  /** Dhaka wall-clock text such as "10:00" (ADR 0016 GR-027), shown as sent. */
  startsAt: string;
  endsAt: string;
}

export interface RosterEntry {
  employeeId: string;
  employeeName: string;
  shiftId: string;
}

export interface RosterDay {
  /** YYYY-MM-DD */
  date: string;
  entries: RosterEntry[];
}

/** The server sends every day of the week in order, so no screen decides where a week starts (GR-028). */
export interface RosterWeek {
  shifts: Shift[];
  days: RosterDay[];
}

export interface NewRosterEntry {
  employeeId: string;
  date: string;
  shiftId: string;
}
