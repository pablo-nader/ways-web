import { describe, expect, it } from 'vitest';
import { roundUpToMultiple } from '@/features/catalog/api/catalogApi';

describe('roundUpToMultiple', () => {
  it.each([
    [99.5, 1, 100],
    [101, 5, 105],
    [100, 5, 100],
    [123.45, 0.5, 123.5],
    [123.4, 10, 130],
  ])('roundUp(%s, %s) = %s', (price, step, expected) => {
    expect(roundUpToMultiple(price, step)).toBeCloseTo(expected, 6);
  });

  it('returns price unchanged when rounding is null', () => {
    expect(roundUpToMultiple(123.45, null)).toBe(123.45);
  });

  it('returns price unchanged when rounding is zero or negative', () => {
    expect(roundUpToMultiple(123.45, 0)).toBe(123.45);
    expect(roundUpToMultiple(123.45, -1)).toBe(123.45);
  });
});
