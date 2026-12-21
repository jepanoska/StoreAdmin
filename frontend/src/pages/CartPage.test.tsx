import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/react';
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
});
