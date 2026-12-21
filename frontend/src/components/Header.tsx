import { clearToken, getToken } from '../api/client';
import { useCart } from '../cart/CartContext';

interface HeaderProps {
  admin?: boolean;
}

export function Header({ admin = false }: HeaderProps) {
  const { totalItems } = useCart();

  return (
    <header className="site-header">
      <div className="container header-inner">
        <a href="#/" className="brand" aria-label="StoreAdmin — на главную">
          <span className="brand-mark">S</span>
          <span>StoreAdmin</span>
        </a>
        <nav className="header-nav">
          {admin ? (
            <>
              <a href="#/" className="nav-link">
                Витрина
              </a>
              {getToken() && (
                <button
                  type="button"
                  className="btn btn-ghost"
                  onClick={() => {
                    clearToken();
                    window.location.hash = '#/';
                  }}
                >
                  Выйти
                </button>
              )}
            </>
          ) : (
            <>
              <a href="#/cart" className="cart-link" aria-label="Корзина">
                Корзина
                {totalItems > 0 && <span className="cart-badge">{totalItems}</span>}
              </a>
              <a href="#/admin" className="btn btn-primary">
                Войти
              </a>
            </>
          )}
        </nav>
      </div>
    </header>
  );
}
