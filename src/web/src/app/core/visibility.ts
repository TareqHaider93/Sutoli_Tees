/**
 * ADR 0013's role-to-surface matrix as data. The guard is visibility, not enforcement — the
 * server checks every route and the scope rule still narrows what a surface may show
 * (ADR 0013; ADR 0012).
 *
 * The four role names are spelled as the brief spells them: owner, sales manager, salesperson,
 * operator. A surface named here is a screen under /app; it never names an API path.
 */
export const VISIBLE_ON = {
  'lead-list': ['owner', 'sales manager'],
  'lead-detail': ['owner', 'sales manager', 'salesperson'],
  'lead-editor': ['owner', 'sales manager', 'salesperson'],
  roster: ['owner', 'sales manager', 'salesperson', 'operator'],
  'roster-edit': ['owner', 'sales manager'],
  attendance: ['owner', 'sales manager', 'salesperson', 'operator'],
  target: ['sales manager', 'salesperson'],
} as const;

export type Surface = keyof typeof VISIBLE_ON;

/**
 * True when the role may open the surface. A null role (before sign-in, or after a reload)
 * leaves the guard open: the browser holds no token and the server answers 401 or the
 * role-denied answer. A role outside the four is treated as denied.
 */
export function mayOpen(role: string | null, surface: Surface): boolean {
  if (role === null) {
    return true;
  }

  return (VISIBLE_ON[surface] as readonly string[]).includes(role);
}
