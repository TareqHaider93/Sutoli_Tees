/**
 * ASSUMED response and request shapes. The brief names these endpoints but no source states
 * their fields (GR-054), and the API does not serve them yet. The owners of units 002, 004 and
 * 005 confirm or correct them here; the screens read the fields from nowhere else.
 */

export const STAGES = ['new', 'contacted', 'quotation', 'won', 'lost'] as const;
export type Stage = (typeof STAGES)[number];

export interface OwnerChange {
  ownerName: string;
  /** UTC instant */
  changedAt: string;
}

export interface Lead {
  id: string;
  customerName: string;
  quantity: number;
  /** Free text until GR-055 decides between text and size-colour pairs. */
  sizes: string;
  colours: string;
  /** YYYY-MM-DD (GR-031) */
  deadline: string;
  stage: Stage;
  lostReason: string | null;
  /** null while the lead waits for somebody eligible to check in. */
  ownerName: string | null;
  /** YYYY-MM-DD */
  nextFollowUp: string | null;
  /** Oldest first */
  owners: OwnerChange[];
}

export interface NewLead {
  customerName: string;
  quantity: number | null;
  sizes: string;
  colours: string;
  deadline: string;
}

export interface StageMove {
  stage: string;
  reason: string | null;
}

/** The server's own PageResult<T>, src/api/SutoliTees/Common/PageResult.cs. */
export interface Page<T> {
  items: T[];
  page: number;
  size: number;
  total: number;
  totalPages: number;
}

export interface LeadReport {
  /** YYYY-MM */
  month: string;
  salespeople: { name: string; won: number; open: number; lost: number }[];
  /** Ready-made text, because GR-036 leaves its start point and unit open. null: never contacted. */
  firstContacts: { leadId: string; customerName: string; speed: string | null }[];
}
