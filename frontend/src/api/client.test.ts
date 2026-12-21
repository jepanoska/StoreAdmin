import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ApiError, buildProductQuery, checkout, fetchProducts, getToken, login, setToken } from './client';

function jsonResponse(body: unknown, status = 200): Response {
  return {
    ok: status >= 200 && status < 300,
    status,
    json: async () => body,
  } as Response;
}

describe('buildProductQuery', () => {
  it('builds query string from parameters', () => {
    const qs = buildProductQuery({
      search: 'ноут',
      categoryId: 2,
      page: 3,
      pageSize: 10,
      sortBy: 'price',
      descending: true,
    });
    expect(qs).toContain(`search=${encodeURIComponent('ноут')}`);
    expect(qs).toContain('categoryId=2');
    expect(qs).toContain('page=3');
    expect(qs).toContain('pageSize=10');
    expect(qs).toContain('sortBy=price');
    expect(qs).toContain('descending=true');
  });

  it('returns empty string for empty query', () => {
    expect(buildProductQuery({})).toBe('');
  });
});

describe('api client', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('adds Authorization header when token is set', async () => {
    setToken('abc.def.ghi');
    const fetchMock = vi.fn().mockResolvedValue(
      jsonResponse({ items: [], totalCount: 0, page: 1, pageSize: 8, totalPages: 0, hasNext: false, hasPrevious: false }),
    );
    vi.stubGlobal('fetch', fetchMock);

    await fetchProducts({});

    const [url, init] = fetchMock.mock.calls[0] as [string, RequestInit];
    expect(url).toContain('/api/public/products');
    const headers = init.headers as Headers;
    expect(headers.get('Authorization')).toBe('Bearer abc.def.ghi');
  });

  it('throws ApiError with server message on failure', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(jsonResponse({ error: 'Нет доступа' }, 401)));

    await expect(fetchProducts({})).rejects.toMatchObject({ status: 401, message: 'Нет доступа' });
    await expect(fetchProducts({})).rejects.toBeInstanceOf(ApiError);
  });

  it('login sends POST request with credentials', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse({ token: 'jwt-token' }));
    vi.stubGlobal('fetch', fetchMock);

    const res = await login('admin', 'admin123');

    expect(res.token).toBe('jwt-token');
    const [url, init] = fetchMock.mock.calls[0] as [string, RequestInit];
    expect(url).toBe('/api/auth/login');
    expect(init.method).toBe('POST');
    expect(init.body).toBe(JSON.stringify({ username: 'admin', password: 'admin123' }));
    expect((init.headers as Headers).get('Content-Type')).toBe('application/json');
  });

  it('stores token in localStorage', () => {
    expect(getToken()).toBeNull();
    setToken('tkn');
    expect(getToken()).toBe('tkn');
  });

  it('checkout sends POST request with items', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse({ id: 7, totalAmount: 200, status: 'Paid' }));
    vi.stubGlobal('fetch', fetchMock);

    const res = await checkout([{ productId: 1, quantity: 2 }]);

    expect(res.id).toBe(7);
    expect(res.totalAmount).toBe(200);
    const [url, init] = fetchMock.mock.calls[0] as [string, RequestInit];
    expect(url).toBe('/api/public/checkout');
    expect(init.method).toBe('POST');
    expect(init.body).toBe(JSON.stringify({ items: [{ productId: 1, quantity: 2 }] }));
  });
});
