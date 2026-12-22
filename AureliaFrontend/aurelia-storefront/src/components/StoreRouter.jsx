import React, { useEffect, useState } from 'react';
import App from '../App.jsx';
import AdminDashboard from './AdminDashboard.jsx';
import AdminInvite from './AdminInvite.jsx';

// "#/admin" opens the store admin, "#/admin/invite/<token>" a staff invite; everything else is the storefront.
const INVITE_HASH = '#/admin/invite/';
const currentHash = () => window.location.hash;

export default function StoreRouter() {
  const [hash, setHash] = useState(currentHash);
  useEffect(() => {
    const onHashChange = () => setHash(currentHash());
    window.addEventListener('hashchange', onHashChange);
    return () => window.removeEventListener('hashchange', onHashChange);
  }, []);

  if (hash.startsWith(INVITE_HASH)) {
    const token = hash.slice(INVITE_HASH.length);
    // replace() drops the used link from the browser history.
    return <AdminInvite key={token} token={token} onJoined={() => window.location.replace('#/admin')} />;
  }
  return hash.startsWith('#/admin') ? <AdminDashboard /> : <App />;
}
