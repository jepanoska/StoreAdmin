export function formatPrice(value: number): string {
  return new Intl.NumberFormat('ru-RU', {
    style: 'currency',
    currency: 'RUB',
    maximumFractionDigits: 0,
  }).format(value);
}

export function formatNumber(value: number): string {
  return new Intl.NumberFormat('ru-RU').format(value);
}

export function stockLabel(stock: number): string {
  if (stock <= 0) return 'Нет в наличии';
  if (stock <= 3) return `Осталось ${stock} шт.`;
  return `В наличии: ${stock} шт.`;
}
