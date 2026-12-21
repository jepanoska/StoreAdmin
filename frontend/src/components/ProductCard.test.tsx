import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { ProductCard } from './ProductCard';
import type { ProductDto } from '../api/types';

const product: ProductDto = {
  id: 1,
  name: 'Ноутбук',
  description: 'Описание',
  price: 120000,
  stock: 5,
  imagePath: null,
  categoryId: 1,
  categoryName: 'Ноутбуки',
};

describe('ProductCard', () => {
  it('renders product info', () => {
    render(<ProductCard product={product} onOpen={vi.fn()} />);

    expect(screen.getByText('Ноутбук')).toBeInTheDocument();
    expect(screen.getByText('Ноутбуки')).toBeInTheDocument();
    expect(screen.getByText(/120/)).toBeInTheDocument();
    expect(screen.getByText('В наличии: 5 шт.')).toBeInTheDocument();
  });

  it('renders image when imagePath is set', () => {
    render(<ProductCard product={{ ...product, imagePath: 'images/pic.png' }} onOpen={vi.fn()} />);

    const img = screen.getByRole('img', { name: 'Ноутбук' });
    expect(img).toHaveAttribute('src', '/images/pic.png');
  });
});
