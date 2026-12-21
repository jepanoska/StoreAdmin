import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { ProductCard } from './ProductCard';
import type { ProductDto } from '../api/types';

const product: ProductDto = {
  id: 1,
  name: 'Ноутбук',
  description: 'Компактный ультрабук для работы.',
  specifications: 'Экран: 13.4" OLED\nПроцессор: Intel Core i7\nОЗУ: 16 ГБ\nSSD: 512 ГБ',
  price: 120000,
  stock: 5,
  imagePath: null,
  categoryId: 1,
  categoryName: 'Ноутбуки',
};

describe('ProductCard', () => {
  it('renders description, characteristics and add-to-cart button', () => {
    render(<ProductCard product={product} onOpen={vi.fn()} onAdd={vi.fn()} />);

    expect(screen.getByText('Ноутбук')).toBeInTheDocument();
    expect(screen.getByText('Ноутбуки')).toBeInTheDocument();
    expect(screen.getByText('Компактный ультрабук для работы.')).toBeInTheDocument();
    expect(screen.getByText('Экран: 13.4" OLED')).toBeInTheDocument();
    expect(screen.getByText('Процессор: Intel Core i7')).toBeInTheDocument();
    expect(screen.queryByText('ОЗУ: 16 ГБ')).not.toBeInTheDocument();
    expect(screen.getByText(/и ещё 2/)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'В корзину' })).toBeInTheDocument();
    expect(screen.getByText(/120/)).toBeInTheDocument();
    expect(screen.getByText('В наличии: 5 шт.')).toBeInTheDocument();
  });

  it('calls onAdd without opening product when clicking add-to-cart', async () => {
    const onOpen = vi.fn();
    const onAdd = vi.fn();
    const user = userEvent.setup();
    render(<ProductCard product={product} onOpen={onOpen} onAdd={onAdd} />);

    await user.click(screen.getByRole('button', { name: 'В корзину' }));

    expect(onAdd).toHaveBeenCalledWith(product);
    expect(onOpen).not.toHaveBeenCalled();
  });

  it('shows quantity already in cart', () => {
    render(<ProductCard product={product} onOpen={vi.fn()} onAdd={vi.fn()} cartQuantity={2} />);
    expect(screen.getByText('В корзине: 2')).toBeInTheDocument();
  });

  it('renders image when imagePath is set', () => {
    render(
      <ProductCard product={{ ...product, imagePath: 'images/pic.png' }} onOpen={vi.fn()} onAdd={vi.fn()} />,
    );

    const img = screen.getByRole('img', { name: 'Ноутбук' });
    expect(img).toHaveAttribute('src', '/images/pic.png');
  });

  it('shows out-of-stock overlay over photo and disables add-to-cart button', () => {
    render(
      <ProductCard
        product={{ ...product, stock: 0, imagePath: 'images/pic.png' }}
        onOpen={vi.fn()}
        onAdd={vi.fn()}
      />,
    );

    expect(screen.getByRole('img', { name: 'Ноутбук' })).toBeInTheDocument();
    expect(screen.getByText('Нет в наличии', { selector: '.out-of-stock-overlay' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Нет в наличии' })).toBeDisabled();
  });
});
