/**
 * ASSUMED response and request shapes. The brief names these endpoints but no source states
 * their fields (GR-054), and the API does not serve them yet. The owner of units 003 and 005
 * confirms or corrects them here; the screens read the fields from nowhere else.
 *
 * No request carries the caller's identity: sign-in is not connected (docs/adr/0011), and how
 * the server knows the caller until then is not decided.
 */

export interface Shift {
  id: string;
  /** Wall-clock text such as "10:00", shown as sent — GR-027 leaves its zone open. */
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
