import type {
  CategoryDto,
  CheckoutItem,
  CheckoutResponse,
  LoginResponse,
  PagedResult,
  ProductDto,
  ProductQuery,
} from './types';

export const TOKEN_KEY = 'storeadmin_token';

export function getToken(): string | null {
  try {
    return localStorage.getItem(TOKEN_KEY);
  } catch {
    return null;
  }
}

export function setToken(token: string): void {
  try {
    localStorage.setItem(TOKEN_KEY, token);
  } catch {
    /* ignore */
  }
}

export function clearToken(): void {
  try {
    localStorage.removeItem(TOKEN_KEY);
  } catch {
    /* ignore */
  }
}

export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

export async function apiFetch<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers = new Headers(options.headers);
  if (options.body && !(options.body instanceof FormData) && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json');
  }
  const token = getToken();
  if (token) headers.set('Authorization', `Bearer ${token}`);

  const response = await fetch(path, { ...options, headers });

  if (!response.ok) {
    let message = `Ошибка запроса (${response.status})`;
    try {
      const data = (await response.json()) as { error?: string; title?: string };
      if (data?.error) message = data.error;
      else if (data?.title) message = data.title;
    } catch {
      /* ignore */
    }
    throw new ApiError(response.status, message);
  }

  if (response.status === 204) return undefined as T;
  return (await response.json()) as T;
}

export function buildProductQuery(query: ProductQuery): string {
  const params = new URLSearchParams();
  if (query.search?.trim()) params.set('search', query.search.trim());
  if (query.categoryId) params.set('categoryId', String(query.categoryId));
  if (query.minPrice !== undefined) params.set('minPrice', String(query.minPrice));
  if (query.maxPrice !== undefined) params.set('maxPrice', String(query.maxPrice));
  if (query.sortBy) params.set('sortBy', query.sortBy);
  if (query.descending) params.set('descending', 'true');
  if (query.page) params.set('page', String(query.page));
  if (query.pageSize) params.set('pageSize', String(query.pageSize));
  const qs = params.toString();
  return qs ? `?${qs}` : '';
}

export function fetchProducts(query: ProductQuery): Promise<PagedResult<ProductDto>> {
  return apiFetch<PagedResult<ProductDto>>(`/api/public/products${buildProductQuery(query)}`);
}

export function fetchProduct(id: number): Promise<ProductDto> {
  return apiFetch<ProductDto>(`/api/public/products/${id}`);
}

export function fetchCategories(): Promise<CategoryDto[]> {
  return apiFetch<CategoryDto[]>('/api/public/categories');
}

export function login(username: string, password: string): Promise<LoginResponse> {
  return apiFetch<LoginResponse>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  });
}

export function checkout(items: CheckoutItem[]): Promise<CheckoutResponse> {
  return apiFetch<CheckoutResponse>('/api/public/checkout', {
    method: 'POST',
    body: JSON.stringify({ items }),
  });
}
