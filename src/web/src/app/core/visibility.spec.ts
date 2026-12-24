import { Surface, mayOpen } from './visibility';

describe('Role visibility', () => {
  // ADR 0013's matrix, as transcribed in ddd-02-technical-design.md §"Role-Based Visibility".
  const allowed: [Surface, string[]][] = [
    ['lead-list', ['owner', 'sales manager']],
    ['lead-detail', ['owner', 'sales manager', 'salesperson']],
    ['lead-editor', ['owner', 'sales manager', 'salesperson']],
    ['roster', ['owner', 'sales manager', 'salesperson', 'operator']],
    ['roster-edit', ['owner', 'sales manager']],
    ['attendance', ['owner', 'sales manager', 'salesperson', 'operator']],
    ['target', ['sales manager', 'salesperson']],
  ];
  const roles = ['owner', 'sales manager', 'salesperson', 'operator'];

  for (const [surface, allowedRoles] of allowed) {
    for (const role of roles) {
      const expected = allowedRoles.includes(role);

      it(`${expected ? 'opens' : 'hides'}_${surface.replace('-', '_')}_for_the_${role.replace(' ', '_')}`, () => {
        expect(mayOpen(role, surface)).toBe(expected);
      });
    }
  }

  it('leaves_the_guard_open_before_sign_in_because_the_server_is_the_authority', () => {
    expect(mayOpen(null, 'target')).toBe(true);
    expect(mayOpen(null, 'lead-list')).toBe(true);
  });

  it('denies_a_role_outside_the_four', () => {
    expect(mayOpen('visitor', 'attendance')).toBe(false);
  });
});
