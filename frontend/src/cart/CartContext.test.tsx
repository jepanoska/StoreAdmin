import { describe, expect, it } from 'vitest';
import { act, renderHook } from '@testing-library/react';
import type { ReactNode } from 'react';
import { CART_KEY, CartProvider, useCart } from './CartContext';
import type { ProductDto } from '../api/types';

const product: ProductDto = {
  id: 1,
  name: 'Ноутбук',
  description: null,
  specifications: null,
  price: 1000,
  stock: 2,
  imagePath: null,
  categoryId: 1,
  categoryName: 'Ноутбуки',
};

const other: ProductDto = { ...product, id: 2, name: 'Мышь', price: 500, stock: 10 };

const wrapper = ({ children }: { children: ReactNode }) => <CartProvider>{children}</CartProvider>;

describe('CartContext', () => {
  it('adds items, increments quantity and calculates totals', () => {
    const { result } = renderHook(() => useCart(), { wrapper });

    act(() => result.current.addItem(product));
    act(() => result.current.addItem(product));
    act(() => result.current.addItem(other));

    expect(result.current.totalItems).toBe(3);
    expect(result.current.totalPrice).toBe(2500);
    expect(result.current.getQuantity(1)).toBe(2);
  });

  it('does not exceed stock limit', () => {
    const { result } = renderHook(() => useCart(), { wrapper });

    act(() => result.current.addItem(product, 5));

    expect(result.current.getQuantity(1)).toBe(2);
  });

  it('updates quantity, removes items and clears cart', () => {
    const { result } = renderHook(() => useCart(), { wrapper });

    act(() => result.current.addItem(product));
    act(() => result.current.setQuantity(1, 0));
    expect(result.current.items).toHaveLength(0);

    act(() => result.current.addItem(product));
    act(() => result.current.setQuantity(1, 1));
    expect(result.current.getQuantity(1)).toBe(1);

    act(() => result.current.addItem(other));
    act(() => result.current.removeItem(1));
    expect(result.current.items).toHaveLength(1);

    act(() => result.current.clearCart());
    expect(result.current.items).toHaveLength(0);
  });

  it('persists cart to localStorage', () => {
    const { result } = renderHook(() => useCart(), { wrapper });

    act(() => result.current.addItem(product));

    const saved = JSON.parse(localStorage.getItem(CART_KEY) ?? '[]') as unknown[];
    expect(saved).toHaveLength(1);
  });

  it('loads cart from localStorage on init', () => {
    localStorage.setItem(CART_KEY, JSON.stringify([{ product, quantity: 2 }]));

    const { result } = renderHook(() => useCart(), { wrapper });

    expect(result.current.totalItems).toBe(2);
    expect(result.current.getQuantity(1)).toBe(2);
  });
});
