import { clearToken, getToken } from '../api/client';

interface HeaderProps {
  admin?: boolean;
}

export function Header({ admin = false }: HeaderProps) {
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
            <a href="#/admin" className="btn btn-primary">
              Вход в админку
            </a>
          )}
        </nav>
      </div>
    </header>
  );
}
