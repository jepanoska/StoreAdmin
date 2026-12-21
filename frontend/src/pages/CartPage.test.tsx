import { describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { CartPage } from './CartPage';
import { CART_KEY, CartProvider } from '../cart/CartContext';
import type { ProductDto } from '../api/types';

const product: ProductDto = {
  id: 1,
  name: 'Ноутбук Dell',
  description: null,
  specifications: null,
  price: 120000,
  stock: 5,
  imagePath: null,
  categoryId: 1,
  categoryName: 'Ноутбуки',
};

function renderCart(items: { product: ProductDto; quantity: number }[]) {
  localStorage.setItem(CART_KEY, JSON.stringify(items));
  return render(
    <CartProvider>
      <CartPage />
    </CartProvider>,
  );
}

describe('CartPage', () => {
  it('shows empty cart message', () => {
    render(
      <CartProvider>
        <CartPage />
      </CartProvider>,
    );

    expect(screen.getByText(/В корзине нет товаров/)).toBeInTheDocument();
  });

  it('renders items, changes quantity and removes item', async () => {
    const user = userEvent.setup();
    renderCart([{ product, quantity: 2 }]);

    expect(screen.getByText('Ноутбук Dell')).toBeInTheDocument();
    expect(screen.getByText('Товаров в корзине: 2')).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'Увеличить количество Ноутбук Dell' }));

    expect(screen.getByText('Товаров в корзине: 3')).toBeInTheDocument();
    expect(screen.getAllByText('3').length).toBeGreaterThan(0);

    await user.click(screen.getByRole('button', { name: 'Удалить Ноутбук Dell' }));

    expect(screen.getByText(/В корзине нет товаров/)).toBeInTheDocument();
  });

  it('clears cart', async () => {
    const user = userEvent.setup();
    renderCart([{ product, quantity: 1 }]);

    await user.click(screen.getByRole('button', { name: 'Очистить корзину' }));

    expect(screen.getByText(/В корзине нет товаров/)).toBeInTheDocument();
  });

  it('places order, clears cart and shows success', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      status: 200,
      json: async () => ({ id: 7, totalAmount: 240000, status: 'Paid' }),
    });
    vi.stubGlobal('fetch', fetchMock);

    const user = userEvent.setup();
    renderCart([{ product, quantity: 2 }]);

    await user.click(screen.getByRole('button', { name: 'Оформить заказ' }));

    expect(await screen.findByRole('status')).toHaveTextContent('Заказ №7');
    expect(screen.getByRole('status')).toHaveTextContent('Покупка оформлена');

    const [url, init] = fetchMock.mock.calls[0] as [string, RequestInit];
    expect(url).toBe('/api/public/checkout');
    expect(init.method).toBe('POST');
    expect(init.body).toBe(JSON.stringify({ items: [{ productId: 1, quantity: 2 }] }));

    expect(screen.queryByText('Ноутбук Dell')).not.toBeInTheDocument();
    await waitFor(() => {
      expect(JSON.parse(localStorage.getItem(CART_KEY) ?? '[]')).toEqual([]);
    });
  });

  it('shows server error and keeps cart when checkout fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 400,
        json: async () => ({ error: 'Недостаточно товара «Ноутбук Dell» на складе: доступно 1 шт.' }),
      }),
    );

    const user = userEvent.setup();
    renderCart([{ product, quantity: 2 }]);

    await user.click(screen.getByRole('button', { name: 'Оформить заказ' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Недостаточно товара');
    expect(screen.getByText('Ноутбук Dell')).toBeInTheDocument();
    expect(screen.getByText('Товаров в корзине: 2')).toBeInTheDocument();
  });
});
