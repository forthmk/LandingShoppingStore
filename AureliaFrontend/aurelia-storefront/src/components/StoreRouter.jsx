import React, { useEffect, useState } from 'react';
import App from '../App.jsx';
import AdminDashboard from './AdminDashboard.jsx';

// "#/admin" opens the store admin; everything else is the storefront.
const isAdminHash = () => window.location.hash.startsWith('#/admin');

export default function StoreRouter() {
  const [isAdmin, setIsAdmin] = useState(isAdminHash);
  useEffect(() => {
    const onHashChange = () => setIsAdmin(isAdminHash());
    window.addEventListener('hashchange', onHashChange);
    return () => window.removeEventListener('hashchange', onHashChange);
  }, []);
  return isAdmin ? <AdminDashboard /> : <App />;
}
