import { describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { CatalogPage } from './CatalogPage';

const categories = [{ id: 1, name: 'Ноутбуки', description: null, productCount: 1 }];

const product = {
  id: 1,
  name: 'Ноутбук Dell',
  description: 'Ультрабук',
  price: 120000,
  stock: 5,
  imagePath: null,
  categoryId: 1,
  categoryName: 'Ноутбуки',
};

const paged = {
  items: [product],
  totalCount: 1,
  page: 1,
  pageSize: 8,
  totalPages: 1,
  hasNext: false,
  hasPrevious: false,
};

function jsonResponse(body: unknown, status = 200): Response {
  return { ok: status >= 200 && status < 300, status, json: async () => body } as Response;
}

describe('CatalogPage', () => {
  it('loads categories and products and opens product modal', async () => {
    const fetchMock = vi.fn(async (input: RequestInfo | URL) => {
      const url = String(input);
      if (url.includes('/api/public/categories')) return jsonResponse(categories);
      if (/\/api\/public\/products\/\d+/.test(url)) return jsonResponse(product);
      if (url.includes('/api/public/products')) return jsonResponse(paged);
      return jsonResponse({ error: 'not found' }, 404);
    });
    vi.stubGlobal('fetch', fetchMock);

    const user = userEvent.setup();
    render(<CatalogPage />);

    expect(await screen.findByText('Ноутбук Dell')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Ноутбуки' })).toBeInTheDocument();
    expect(screen.getByText(/Найдено товаров/)).toBeInTheDocument();

    await user.click(screen.getByText('Ноутбук Dell'));

    expect(await screen.findByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText('Ультрабук')).toBeInTheDocument();
  });

  it('passes search and category filter to API', async () => {
    const fetchMock = vi.fn(async (input: RequestInfo | URL) => {
      const url = String(input);
      if (url.includes('/api/public/categories')) return jsonResponse(categories);
      if (url.includes('/api/public/products')) return jsonResponse(paged);
      return jsonResponse({ error: 'not found' }, 404);
    });
    vi.stubGlobal('fetch', fetchMock);

    const user = userEvent.setup();
    render(<CatalogPage />);
    await screen.findByText('Ноутбук Dell');

    await user.click(screen.getByRole('button', { name: 'Ноутбуки' }));
    await waitFor(() => {
      const urls = fetchMock.mock.calls.map((c) => String(c[0]));
      expect(urls.some((u) => u.includes('categoryId=1'))).toBe(true);
    });

    await user.type(screen.getByLabelText('Поиск товаров'), 'dell');
    await waitFor(() => {
      const urls = fetchMock.mock.calls.map((c) => String(c[0]));
      expect(urls.some((u) => u.includes('search=dell'))).toBe(true);
    });
  });
});
