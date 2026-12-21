import { useCart } from '../cart/CartContext';
import { Header } from '../components/Header';
import { formatPrice } from '../utils/format';

export function CartPage() {
  const { items, totalItems, totalPrice, setQuantity, removeItem, clearCart } = useCart();

  return (
    <div className="app">
      <Header />
      <main className="container main">
        <section className="hero">
          <h1>Корзина</h1>
          <p>{totalItems > 0 ? `Товаров в корзине: ${totalItems}` : 'Ваша корзина пока пуста.'}</p>
        </section>

        {items.length === 0 ? (
          <div className="state-box">
            В корзине нет товаров. <a href="#/" className="text-link">Перейти в каталог</a>
          </div>
        ) : (
          <div className="cart-layout">
            <div className="cart-items">
              {items.map(({ product, quantity }) => (
                <div className="cart-item" key={product.id}>
                  <div className="cart-item-image">
                    {product.imagePath ? (
                      <img src={`/${product.imagePath}`} alt={product.name} />
                    ) : (
                      <div className="product-image-placeholder" aria-hidden="true">
                        {product.name.slice(0, 1).toUpperCase()}
                      </div>
                    )}
                  </div>
                  <div className="cart-item-info">
                    {product.categoryName && <span className="product-category">{product.categoryName}</span>}
                    <h3>{product.name}</h3>
                    <div className="cart-item-price">{formatPrice(product.price)}</div>
                  </div>
                  <div className="cart-item-qty">
                    <button
                      type="button"
                      className="qty-btn"
                      aria-label={`Уменьшить количество ${product.name}`}
                      onClick={() => setQuantity(product.id, quantity - 1)}
                    >
                      −
                    </button>
                    <span className="qty-value">{quantity}</span>
                    <button
                      type="button"
                      className="qty-btn"
                      aria-label={`Увеличить количество ${product.name}`}
                      onClick={() => setQuantity(product.id, quantity + 1)}
                    >
                      +
                    </button>
                  </div>
                  <div className="cart-item-sum">{formatPrice(product.price * quantity)}</div>
                  <button
                    type="button"
                    className="link-danger"
                    aria-label={`Удалить ${product.name}`}
                    onClick={() => removeItem(product.id)}
                  >
                    Удалить
                  </button>
                </div>
              ))}
            </div>

            <aside className="cart-summary">
              <h2>Итого</h2>
              <div className="cart-total-row">
                <span>Товаров</span>
                <span>{totalItems}</span>
              </div>
              <div className="cart-total-row total">
                <span>Сумма</span>
                <span>{formatPrice(totalPrice)}</span>
              </div>
              <button type="button" className="btn btn-primary btn-block" onClick={clearCart}>
                Очистить корзину
              </button>
              <a href="#/" className="btn btn-ghost btn-block cart-continue">
                Продолжить покупки
              </a>
            </aside>
          </div>
        )}
      </main>
      <footer className="site-footer">
        <div className="container">StoreAdmin — демонстрационный магазин</div>
      </footer>
    </div>
  );
}
