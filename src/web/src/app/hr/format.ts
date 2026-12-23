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

export function formatMonth(month: string): string {
  return CALENDAR_MONTH.format(new Date(`${month}-01T00:00:00Z`));
}

export function addDays(date: string, days: number): string {
  const moved = new Date(`${date}T00:00:00Z`);
  moved.setUTCDate(moved.getUTCDate() + days);

  return moved.toISOString().slice(0, 10);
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
