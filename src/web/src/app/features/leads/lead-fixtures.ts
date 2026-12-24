import { Lead, LeadReport, Page } from './lead-contracts';

export const LEAD: Lead = {
  id: '12',
  customerName: 'ঢাকা ট্রেডার্স',
  quantity: 300,
  sizes: 'M 100, L 200',
  colours: 'Navy, white',
  deadline: '2027-01-14',
  stage: 'quotation',
  lostReason: null,
  ownerName: 'Karim',
  nextFollowUp: '2026-12-27',
  owners: [
    { ownerName: 'Salma', changedAt: '2026-12-20T04:00:00Z' },
    { ownerName: 'Karim', changedAt: '2026-12-20T06:00:00Z' },
  ],
};

export function pageOf(items: Lead[], page = 1, totalPages = 1): Page<Lead> {
  return { items, page, size: 20, total: items.length, totalPages };
}

/** The report `GET /reports/leads?month=` answers (ADR 0025), read alongside the lead page. */
export const REPORT: LeadReport = {
  month: '2026-12',
  salespeople: [
    { name: 'Karim', won: 2, open: 3, lost: 1 },
    { name: 'সালমা', won: 0, open: 0, lost: 0 },
  ],
  firstContacts: [
    { leadId: '12', customerName: 'Dhaka Traders', speed: '1 hour 20 minutes' },
    { leadId: '13', customerName: 'Meghna Mart', speed: null },
  ],
};
