import { describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { CatalogPage } from './CatalogPage';
import { CartProvider } from '../cart/CartContext';

const categories = [{ id: 1, name: 'Ноутбуки', description: null, productCount: 1 }];

const product = {
  id: 1,
  name: 'Ноутбук Dell',
  description: 'Компактный ультрабук',
  specifications: 'Экран: 13.4" OLED\nПроцессор: Intel Core i7\nОЗУ: 16 ГБ',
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

function renderCatalog() {
  return render(
    <CartProvider>
      <CatalogPage />
    </CartProvider>,
  );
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
    renderCatalog();

    expect(await screen.findByText('Ноутбук Dell')).toBeInTheDocument();
    expect(screen.getAllByText('Ноутбуки').length).toBeGreaterThan(0);
    expect(screen.getByText('Компактный ультрабук')).toBeInTheDocument();
    expect(screen.getByText('Экран: 13.4" OLED')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Войти' })).toBeInTheDocument();
    expect(screen.getByText(/Найдено товаров/)).toBeInTheDocument();

    await user.click(screen.getByText('Ноутбук Dell'));

    const dialog = await screen.findByRole('dialog');
    expect(dialog).toBeInTheDocument();
    expect(within(dialog).getByText('Компактный ультрабук')).toBeInTheDocument();
    expect(within(dialog).getByText('Экран: 13.4" OLED')).toBeInTheDocument();
  });

  it('adds product to cart from product card', async () => {
    const fetchMock = vi.fn(async (input: RequestInfo | URL) => {
      const url = String(input);
      if (url.includes('/api/public/categories')) return jsonResponse(categories);
      if (url.includes('/api/public/products')) return jsonResponse(paged);
      return jsonResponse({ error: 'not found' }, 404);
    });
    vi.stubGlobal('fetch', fetchMock);

    const user = userEvent.setup();
    renderCatalog();
    await screen.findByText('Ноутбук Dell');

    await user.click(screen.getByRole('button', { name: 'В корзину' }));

    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
    expect(screen.getByText('В корзине: 1')).toBeInTheDocument();
    expect(screen.getByLabelText('Корзина')).toHaveTextContent('1');
    expect(localStorage.getItem('storeadmin_cart')).toContain('Ноутбук Dell');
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
    renderCatalog();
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
