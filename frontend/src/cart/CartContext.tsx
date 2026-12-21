import { createContext, useContext, useEffect, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import type { ProductDto } from '../api/types';

export const CART_KEY = 'storeadmin_cart';

export interface CartItem {
  product: ProductDto;
  quantity: number;
}

interface CartContextValue {
  items: CartItem[];
  totalItems: number;
  totalPrice: number;
  addItem: (product: ProductDto, quantity?: number) => void;
  removeItem: (productId: number) => void;
  setQuantity: (productId: number, quantity: number) => void;
  clearCart: () => void;
  getQuantity: (productId: number) => number;
}

const CartContext = createContext<CartContextValue | null>(null);

function loadCart(): CartItem[] {
  try {
    const raw = localStorage.getItem(CART_KEY);
    if (!raw) return [];
    const parsed: unknown = JSON.parse(raw);
    if (!Array.isArray(parsed)) return [];
    return parsed.filter(
      (item): item is CartItem =>
        !!item &&
        typeof item === 'object' &&
        'product' in item &&
        'quantity' in item &&
        typeof (item as CartItem).quantity === 'number' &&
        typeof (item as CartItem).product === 'object' &&
        (item as CartItem).product !== null &&
        typeof (item as CartItem).product.id === 'number',
    );
  } catch {
    return [];
  }
}

export function CartProvider({ children }: { children: ReactNode }) {
  const [items, setItems] = useState<CartItem[]>(loadCart);

  useEffect(() => {
    try {
      localStorage.setItem(CART_KEY, JSON.stringify(items));
    } catch {
      /* ignore */
    }
  }, [items]);

  const value = useMemo<CartContextValue>(() => {
    const maxFor = (product: ProductDto) => (product.stock > 0 ? product.stock : 1);

    const addItem = (product: ProductDto, quantity = 1) => {
      setItems((prev) => {
        const existing = prev.find((i) => i.product.id === product.id);
        const maxStock = maxFor(product);
        if (existing) {
          return prev.map((i) =>
            i.product.id === product.id
              ? { ...i, product, quantity: Math.min(i.quantity + quantity, maxStock) }
              : i,
          );
        }
        return [...prev, { product, quantity: Math.min(Math.max(quantity, 1), maxStock) }];
      });
    };

    const removeItem = (productId: number) =>
      setItems((prev) => prev.filter((i) => i.product.id !== productId));

    const setQuantity = (productId: number, quantity: number) =>
      setItems((prev) =>
        quantity <= 0
          ? prev.filter((i) => i.product.id !== productId)
          : prev.map((i) =>
              i.product.id === productId
                ? { ...i, quantity: Math.min(quantity, i.product.stock > 0 ? i.product.stock : quantity) }
                : i,
            ),
      );

    const clearCart = () => setItems([]);

    return {
      items,
      totalItems: items.reduce((sum, i) => sum + i.quantity, 0),
      totalPrice: items.reduce((sum, i) => sum + i.product.price * i.quantity, 0),
      addItem,
      removeItem,
      setQuantity,
      clearCart,
      getQuantity: (productId: number) => items.find((i) => i.product.id === productId)?.quantity ?? 0,
    };
  }, [items]);

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>;
}

export function useCart(): CartContextValue {
  const ctx = useContext(CartContext);
  if (!ctx) throw new Error('useCart must be used within CartProvider');
  return ctx;
}
