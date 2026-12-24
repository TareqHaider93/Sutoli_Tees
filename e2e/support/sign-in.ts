import { expect, type APIRequestContext, type APIResponse, type Page } from '@playwright/test';

/**
 * What every browser spec shares: the seeded demo accounts, the two ways of signing in, the
 * calendar helpers the roster and attendance screens need, and the response shapes the server
 * answers with.
 *
 * Sign-in is driven through the screen or through `POST /auth/login` — never a token, never an
 * `Authorization` header, never JavaScript storage (ADR 0023 GR-090). The server sets the HttpOnly
 * cookie and the browser sends it on every later call because nginx serves the API on the same
 * origin (ADR 0011).
 */

/** The one demo password the seed gives every account (src/api/SutoliTees/Data/Seed/Seeder.cs). */
export const DEMO_PASSWORD = 'Sutoli-Tees1!';

/** The four roles, spelled as the brief spells them (project-2-sutoli-tees.md:44). */
export type DemoRole = 'owner' | 'sales manager' | 'salesperson' | 'operator';

/** One seeded account per role (src/api/SutoliTees/Data/Seed/SeedEmployees.cs). */
export const ROLE_ACCOUNT: Record<DemoRole, string> = {
  owner: 'owner@example.com',
  'sales manager': 'manager@example.com',
  salesperson: 'karim@example.com',
  operator: 'operator1@example.com',
};

export interface SignedInEmployee {
  employeeId: string;
  name: string;
  role: string;
}

/** Signs in through the screen with one named account and waits for the roster it lands on. */
export async function signInAs(page: Page, email: string): Promise<void> {
  await page.goto('/app/sign-in');
  await page.getByLabel('Email address').fill(email);
  await page.getByLabel('Password').fill(DEMO_PASSWORD);
  await page.getByRole('button', { name: 'Sign in' }).click();
  await page.waitForURL(/\/app\/roster$/);
  await expect(page.getByRole('heading', { level: 2, name: 'Weekly roster' })).toBeVisible();
}

export async function signIn(page: Page, role: DemoRole): Promise<void> {
  await signInAs(page, ROLE_ACCOUNT[role]);
}

/**
 * Signs in without a browser, on an API context of its own, and answers who signed in. Used to
 * arrange a scenario as another person and to read what that person may see.
 */
export async function signInThroughApi(
  request: APIRequestContext,
  email: string,
): Promise<SignedInEmployee> {
  const response = await request.post('/auth/login', {
    data: { email, password: DEMO_PASSWORD },
  });

  expect(response.status()).toBe(200);

  return (await response.json()) as SignedInEmployee;
}

// ---- The calendar the roster, the leave and the attendance screens judge by ----------

const DHAKA_DATE = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'Asia/Dhaka',
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
});

/** Today's Dhaka calendar date as yyyy-MM-dd (ADR 0002; ADR 0016). */
export function dhakaToday(): string {
  const parts = DHAKA_DATE.formatToParts(new Date());
  const part = (type: 'year' | 'month' | 'day') =>
    parts.find((piece) => piece.type === type)?.value ?? '';

  return `${part('year')}-${part('month')}-${part('day')}`;
}

export function addDays(date: string, days: number): string {
  const moved = new Date(`${date}T00:00:00Z`);
  moved.setUTCDate(moved.getUTCDate() + days);

  return moved.toISOString().slice(0, 10);
}

/** The Monday of the ISO week `date` belongs to, the way RosterWeek.MondayOf reads it. */
export function mondayOf(date: string): string {
  const day = new Date(`${date}T00:00:00Z`);
  day.setUTCDate(day.getUTCDate() - ((day.getUTCDay() + 6) % 7));

  return day.toISOString().slice(0, 10);
}

/** The two shifts the seed stores (src/api/SutoliTees/Data/Seed/SeedRoster.cs). */
export const FIRST_SHIFT_ID = '11111111-1111-4111-8111-111111111111';
export const SECOND_SHIFT_ID = '22222222-2222-4222-8222-222222222222';

/**
 * Which shift is running at `at`, or null outside working time. 10:00-16:00 and 16:00-22:00 Dhaka
 * are 04:00-10:00 and 10:00-16:00 UTC, and Friday and Saturday are the weekend (ADR 0001; ADR 0016
 * GR-027), so inside those hours the UTC date is the Dhaka date.
 */
export function runningShift(at: Date = new Date()): 'first' | 'second' | null {
  const weekday = at.getUTCDay();
  if (weekday === 5 || weekday === 6) {
    return null;
  }

  const hours = at.getUTCHours() + at.getUTCMinutes() / 60;

  if (hours >= 4 && hours < 10) {
    return 'first';
  }

  return hours >= 10 && hours < 16 ? 'second' : null;
}

// ---- The response shapes the server answers with --------------------------------------

export interface ApiFieldError {
  field: string;
  code: string;
  message: string;
}

interface ApiErrorBody {
  errors: ApiFieldError[];
}

/** The messages of the typed error contract `{"errors":[{field,code,message}]}` (ADR 0018). */
export async function messagesOf(response: APIResponse): Promise<string[]> {
  const body = (await response.json()) as ApiErrorBody;

  return body.errors.map((error) => error.message);
}

export interface OwnerChangeItem {
  ownerName: string;
  changedAt: string;
}

export interface LeadItem {
  id: string;
  customerName: string;
  quantity: number;
  sizes: string;
  colours: string;
  deadline: string;
  stage: string;
  lostReason: string | null;
  ownerName: string | null;
  nextFollowUp: string | null;
  owners: OwnerChangeItem[];
}

export interface PageOf<T> {
  items: T[];
  page: number;
  size: number;
  total: number;
  totalPages: number;
}

export interface NewLeadBody {
  customerName: string;
  quantity: number;
  sizes: string;
  colours: string;
  deadline: string;
}

export async function createLeadThroughApi(
  request: APIRequestContext,
  body: NewLeadBody,
): Promise<LeadItem> {
  const response = await request.post('/leads', { data: body });

  expect(response.status()).toBe(201);

  return (await response.json()) as LeadItem;
}

export async function listLeads(
  request: APIRequestContext,
  params: Record<string, string | number> = {},
): Promise<PageOf<LeadItem>> {
  const response = await request.get('/leads', { params });

  expect(response.status()).toBe(200);

  return (await response.json()) as PageOf<LeadItem>;
}

export async function findLeadByCustomer(
  request: APIRequestContext,
  customerName: string,
): Promise<LeadItem | undefined> {
  const page = await listLeads(request, { search: customerName });

  return page.items.find((lead) => lead.customerName === customerName);
}

/** The seeded lead a scenario needs; a missing one is a broken seed, not a skip. */
export function requireLead(lead: LeadItem | undefined): LeadItem {
  if (!lead) {
    throw new Error('The seeded lead this scenario needs is not in the database.');
  }

  return lead;
}

export interface RosterEntryItem {
  employeeId: string;
  employeeName: string;
  shiftId: string;
}

export interface RosterDayItem {
  date: string;
  entries: RosterEntryItem[];
}

export interface RosterWeekItem {
  shifts: { id: string; startsAt: string; endsAt: string }[];
  days: RosterDayItem[];
}

export async function readRoster(
  request: APIRequestContext,
  week?: string,
): Promise<RosterWeekItem> {
  const response = await request.get('/roster', week ? { params: { week } } : {});

  expect(response.status()).toBe(200);

  return (await response.json()) as RosterWeekItem;
}
