export interface ProductDto {
  id: number;
  name: string;
  description?: string | null;
  specifications?: string | null;
  price: number;
  stock: number;
  imagePath?: string | null;
  categoryId: number;
  categoryName?: string | null;
}

export interface CategoryDto {
  id: number;
  name: string;
  description?: string | null;
  productCount: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNext: boolean;
  hasPrevious: boolean;
}

export interface ProductQuery {
  search?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: string;
  descending?: boolean;
  page?: number;
  pageSize?: number;
}

export interface LoginResponse {
  token: string;
}

export interface CheckoutItem {
  productId: number;
  quantity: number;
}

export interface CheckoutResponse {
  id: number;
  totalAmount: number;
  status: string;
}
