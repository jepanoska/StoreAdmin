import { useState } from 'react';
import type { FormEvent } from 'react';
import { login, setToken } from '../api/client';
import { redirectTo } from '../browser';
import { Header } from '../components/Header';

export function AdminLoginPage() {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!username.trim() || !password) {
      setError('Введите имя пользователя и пароль');
      return;
    }

    setLoading(true);
    try {
      const res = await login(username.trim(), password);
      setToken(res.token);
      redirectTo('/swagger');
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Не удалось выполнить вход');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="app">
      <Header admin />
      <main className="container main login-wrap">
        <form className="login-card" onSubmit={handleSubmit} noValidate>
          <h1>Войти</h1>
          <p className="login-sub">
            Авторизация администратора: после входа откроется консоль Swagger с автоматической авторизацией.
          </p>

          <label className="field">
            <span>Имя пользователя</span>
            <input
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              autoComplete="username"
              placeholder="admin"
            />
          </label>

          <label className="field">
            <span>Пароль</span>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              autoComplete="current-password"
              placeholder="••••••"
            />
          </label>

          {error && (
            <div className="form-error" role="alert">
              {error}
            </div>
          )}

          <button className="btn btn-primary btn-block" type="submit" disabled={loading}>
            {loading ? 'Выполняется вход…' : 'Войти'}
          </button>

          <div className="login-hint">
            Демо-доступ: <code>admin</code> / <code>admin123</code>
          </div>
          <a href="#/" className="back-link">
            ← Вернуться в магазин
          </a>
        </form>
      </main>
    </div>
  );
}
