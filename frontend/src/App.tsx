import { useEffect, useState } from 'react';
import { AdminLoginPage } from './pages/AdminLoginPage';
import { CatalogPage } from './pages/CatalogPage';

function getRoute(): string {
  return window.location.hash || '#/';
}

export default function App() {
  const [route, setRoute] = useState<string>(getRoute());

  useEffect(() => {
    const onHashChange = () => setRoute(getRoute());
    window.addEventListener('hashchange', onHashChange);
    return () => window.removeEventListener('hashchange', onHashChange);
  }, []);

  if (route.startsWith('#/admin')) return <AdminLoginPage />;
  return <CatalogPage />;
}
