/**
 * The response shape the API serves (ADR 0025): the server's AttendanceResponse in
 * src/api/SutoliTees/Contracts/ (AttendanceContracts.cs). The screen reads the fields from
 * nowhere else and tolerates the extra ones the server sends.
 */

/** Both moments are UTC instants, shown in Asia/Dhaka. */
export interface AttendanceRecord {
  checkedInAt: string;
  checkedOutAt: string | null;
}
