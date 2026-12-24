const DHAKA_MOMENT = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'Asia/Dhaka',
  dateStyle: 'long',
  timeStyle: 'short',
});

// A calendar date has no zone, so it is read and written in UTC to keep the day from shifting.
const CALENDAR_DAY = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'UTC',
  weekday: 'long',
  day: 'numeric',
  month: 'long',
});
const CALENDAR_DATE = new Intl.DateTimeFormat('en-GB', { timeZone: 'UTC', dateStyle: 'long' });
const CALENDAR_MONTH = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'UTC',
  month: 'long',
  year: 'numeric',
});

export function formatMoment(utcInstant: string): string {
  return DHAKA_MOMENT.format(new Date(utcInstant));
}

export function formatDay(date: string): string {
  return CALENDAR_DAY.format(new Date(`${date}T00:00:00Z`));
}

export function formatDate(date: string): string {
  return CALENDAR_DATE.format(new Date(`${date}T00:00:00Z`));
}

export function formatMonth(month: string): string {
  return CALENDAR_MONTH.format(new Date(`${month}-01T00:00:00Z`));
}

export function addDays(date: string, days: number): string {
  const moved = new Date(`${date}T00:00:00Z`);
  moved.setUTCDate(moved.getUTCDate() + days);

  return moved.toISOString().slice(0, 10);
}

/**
 * The Monday of the ISO week holding a calendar date — the only value `week=` accepts
 * (ADR 0016 GR-028/GR-030). A picker that sent the raw date would be refused with 422.
 */
export function mondayOf(date: string): string {
  const day = new Date(`${date}T00:00:00Z`);
  day.setUTCDate(day.getUTCDate() - ((day.getUTCDay() + 6) % 7));

  return day.toISOString().slice(0, 10);
}

const PAISA_DIGITS = 2;

function toPaisa(amount: string): bigint {
  const [whole, fraction = ''] = amount.split('.');

  return BigInt(whole + fraction.slice(0, PAISA_DIGITS).padEnd(PAISA_DIGITS, '0'));
}

/** Whole percent as text, rounded down so 100 never shows before the target is met. */
export function percentOf(part: string, whole: string): string | null {
  const total = toPaisa(whole);

  return total > 0n ? String((toPaisa(part) * 100n) / total) : null;
}

/**
 * Works on the text itself so an amount never passes through a float. The ৳ sign and the lakh
 * grouping are provisional: GR-058 leaves the sign form open, and this is the one place it is set.
 */
export function formatTaka(amount: string): string {
  const [whole, fraction] = amount.split('.');
  const grouped = whole.replace(/(\d)(?=(\d\d)+\d$)/g, '$1,');

  return `৳${grouped}${fraction ? `.${fraction}` : ''}`;
}
