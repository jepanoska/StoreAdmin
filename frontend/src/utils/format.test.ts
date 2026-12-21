import { describe, expect, it } from 'vitest';
import { formatPrice, stockLabel } from './format';

describe('formatPrice', () => {
  it('formats rubles', () => {
    const result = formatPrice(120000);
    expect(result).toContain('120');
    expect(result).toContain('₽');
  });
});

describe('stockLabel', () => {
  it('reports out of stock', () => {
    expect(stockLabel(0)).toBe('Нет в наличии');
  });

  it('reports low stock', () => {
    expect(stockLabel(2)).toBe('Осталось 2 шт.');
  });

  it('reports in stock', () => {
    expect(stockLabel(10)).toBe('В наличии: 10 шт.');
  });
});
