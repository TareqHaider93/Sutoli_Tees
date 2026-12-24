/**
 * The response and request shapes the API serves (ADR 0025): the server's contracts in
 * src/api/SutoliTees/Contracts/ (RosterContracts.cs, AttendanceContracts.cs, TargetContracts.cs).
 * The screens read the fields from nowhere else.
 *
 * The caller's identity rides in the HttpOnly cookie set by POST /auth/login (ADR 0023);
 * no request carries an employee id or any other identity field.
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

/** Both moments are UTC instants. */
export interface AttendanceRecord {
  checkedInAt: string;
  checkedOutAt: string | null;
}

/** Amounts are decimal text, because a JSON number would become a float in the browser (GR-057). */
export interface MonthlyTarget {
  /** YYYY-MM */
  month: string;
  target: string | null;
  wonRevenue: string;
}
