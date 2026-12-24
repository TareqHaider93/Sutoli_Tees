import { TakaPipe } from './taka.pipe';

describe('TakaPipe', () => {
  const pipe = new TakaPipe();

  it('renders_an_amount_in_taka_with_its_sign', () => {
    expect(pipe.transform('500000')).toBe('৳5,00,000');
  });

  it('groups_digits_by_lakh_and_keeps_the_decimals_as_text', () => {
    expect(pipe.transform('90071992547409.93')).toBe('৳9,00,71,99,25,47,409.93');
    expect(pipe.transform('12000.50')).toBe('৳12,000.50');
    expect(pipe.transform('0.05')).toBe('৳0.05');
  });

  // PENDING: two decimals are ruled (ADR 0019 GR-058) but the literal shape the server sends
  // should always carry them; the trailing-zero rule is left to the server's decimal text.
});
