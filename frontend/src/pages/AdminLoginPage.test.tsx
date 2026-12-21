import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { AdminLoginPage } from './AdminLoginPage';
import { redirectTo } from '../browser';
import { TOKEN_KEY } from '../api/client';
import { CartProvider } from '../cart/CartContext';

vi.mock('../browser', () => ({ redirectTo: vi.fn() }));

function renderPage() {
  return render(
    <CartProvider>
      <AdminLoginPage />
    </CartProvider>,
  );
}

describe('AdminLoginPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  it('shows validation error for empty fields', async () => {
    const user = userEvent.setup();
    renderPage();

    await user.click(screen.getByRole('button', { name: 'Войти' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Введите имя пользователя и пароль');
    expect(redirectTo).not.toHaveBeenCalled();
  });

  it('logs in, stores token and redirects to swagger', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({ ok: true, status: 200, json: async () => ({ token: 'jwt-token' }) }),
    );

    const user = userEvent.setup();
    renderPage();

    await user.type(screen.getByPlaceholderText('admin'), 'admin');
    await user.type(screen.getByPlaceholderText('••••••'), 'admin123');
    await user.click(screen.getByRole('button', { name: 'Войти' }));

    await waitFor(() => expect(redirectTo).toHaveBeenCalledWith('/swagger'));
    expect(localStorage.getItem(TOKEN_KEY)).toBe('jwt-token');
  });

  it('shows server error when login fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 401,
        json: async () => ({ error: 'Неверное имя пользователя или пароль' }),
      }),
    );

    const user = userEvent.setup();
    renderPage();

    await user.type(screen.getByPlaceholderText('admin'), 'admin');
    await user.type(screen.getByPlaceholderText('••••••'), 'wrong');
    await user.click(screen.getByRole('button', { name: 'Войти' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Неверное имя пользователя или пароль');
    expect(redirectTo).not.toHaveBeenCalled();
  });
});
