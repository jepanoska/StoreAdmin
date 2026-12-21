import { useEffect, useMemo, useState } from 'react';
import { fetchCategories, fetchProduct, fetchProducts } from '../api/client';
import type { CategoryDto, ProductDto } from '../api/types';
import { useCart } from '../cart/CartContext';
import { Header } from '../components/Header';
import { Pagination } from '../components/Pagination';
import { ProductCard } from '../components/ProductCard';
import { ProductModal } from '../components/ProductModal';

const PAGE_SIZE = 8;

export function CatalogPage() {
  const { addItem, getQuantity } = useCart();
  const [categories, setCategories] = useState<CategoryDto[]>([]);
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState('');
  const [categoryId, setCategoryId] = useState<number | undefined>(undefined);
  const [sort, setSort] = useState('id');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [selected, setSelected] = useState<ProductDto | null>(null);

  useEffect(() => {
    fetchCategories()
      .then(setCategories)
      .catch(() => {
        /* категории не критичны для отображения каталога */
      });
  }, []);

  const sortParams = useMemo(() => {
    switch (sort) {
      case 'price-asc':
        return { sortBy: 'price', descending: false };
      case 'price-desc':
        return { sortBy: 'price', descending: true };
      case 'name':
        return { sortBy: 'name', descending: false };
      case 'stock':
        return { sortBy: 'stock', descending: true };
      default:
        return { sortBy: 'id', descending: false };
    }
  }, [sort]);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError(null);

    fetchProducts({ search, categoryId, page, pageSize: PAGE_SIZE, ...sortParams })
      .then((res) => {
        if (cancelled) return;
        setProducts(res.items);
        setTotalCount(res.totalCount);
        setTotalPages(res.totalPages);
      })
      .catch((e: unknown) => {
        if (cancelled) return;
        setError(e instanceof Error ? e.message : 'Не удалось загрузить товары');
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [search, categoryId, page, sortParams]);

  const handleOpenProduct = (product: ProductDto) => {
    setSelected(product);
    fetchProduct(product.id)
      .then(setSelected)
      .catch(() => {
        /* оставляем данные из списка */
      });
  };

  return (
    <div className="app">
      <Header />
      <main className="container main">
        <section className="hero">
          <h1>Каталог товаров</h1>
          <p>Электроника и аксессуары — выберите категорию или воспользуйтесь поиском.</p>
        </section>

        <section className="filters">
          <input
            className="search-input"
            type="search"
            placeholder="Поиск по названию и описанию..."
            value={search}
            onChange={(e) => {
              setSearch(e.target.value);
              setPage(1);
            }}
            aria-label="Поиск товаров"
          />
          <select
            className="sort-select"
            value={sort}
            onChange={(e) => {
              setSort(e.target.value);
              setPage(1);
            }}
            aria-label="Сортировка"
          >
            <option value="id">По умолчанию</option>
            <option value="price-asc">Сначала дешевле</option>
            <option value="price-desc">Сначала дороже</option>
            <option value="name">По названию</option>
            <option value="stock">По остатку</option>
          </select>
        </section>

        <div className="category-chips" role="group" aria-label="Категории">
          <button
            type="button"
            className={`chip ${categoryId === undefined ? 'active' : ''}`}
            onClick={() => {
              setCategoryId(undefined);
              setPage(1);
            }}
          >
            Все
          </button>
          {categories.map((c) => (
            <button
              type="button"
              key={c.id}
              className={`chip ${categoryId === c.id ? 'active' : ''}`}
              onClick={() => {
                setCategoryId(c.id);
                setPage(1);
              }}
            >
              {c.name}
            </button>
          ))}
        </div>

        <div className="catalog-meta">
          Найдено товаров: <strong>{totalCount}</strong>
        </div>

        {loading && <div className="state-box">Загрузка товаров…</div>}
        {error && !loading && <div className="state-box error">{error}</div>}
        {!loading && !error && products.length === 0 && (
          <div className="state-box">Товары не найдены. Попробуйте изменить условия поиска.</div>
        )}

        {!loading && !error && products.length > 0 && (
          <div className="product-grid">
            {products.map((p) => (
              <ProductCard
                key={p.id}
                product={p}
                onOpen={handleOpenProduct}
                onAdd={addItem}
                cartQuantity={getQuantity(p.id)}
              />
            ))}
          </div>
        )}

        <Pagination page={page} totalPages={totalPages} onPageChange={setPage} />
      </main>

      {selected && (
        <ProductModal
          product={selected}
          onClose={() => setSelected(null)}
          onAdd={addItem}
          cartQuantity={getQuantity(selected.id)}
        />
      )}

      <footer className="site-footer">
        <div className="container">StoreAdmin — демонстрационный магазин</div>
      </footer>
    </div>
  );
}
