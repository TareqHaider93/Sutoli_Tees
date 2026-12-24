/**
 * The response and request shapes the API serves (ADR 0025): the server's contracts in
 * src/api/SutoliTees/Contracts/ (LeadContracts.cs, ReportContracts.cs). The screens read the
 * fields from nowhere else.
 *
 * The caller's identity rides in the HttpOnly cookie set by POST /auth/login (ADR 0023); no
 * request carries an employee id or any other identity field.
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

/**
 * `PATCH /leads/{id}/stage`. The reason is read only for lost; the amount is required before a
 * move to won (GR-056, ADR 0019) — the server's MoveStageRequest.
 */
export interface StageMove {
  stage: string;
  reason: string | null;
  amount: number | null;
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
  /** Ready-made text: working time from assignment to first contact (ADR 0025). null: never contacted. */
  firstContacts: { leadId: string; customerName: string; speed: string | null }[];
}
