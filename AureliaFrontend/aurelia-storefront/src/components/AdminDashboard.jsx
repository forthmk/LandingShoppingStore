import React, { useCallback, useEffect, useState } from 'react';
import { ArrowLeft, Check, History, Lock, LogOut, Mail, Package, Percent, Truck, Users, X } from 'lucide-react';
import AdminAudit from './AdminAudit';
import AdminDiscounts from './AdminDiscounts';
import AdminOrders from './AdminOrders';
import AdminProducts from './AdminProducts';
import AdminStaff from './AdminStaff';
import {
  canUse,
  clearAdminSession,
  getAdminSession,
  getCategories,
  getDepartments,
  loginAdmin,
  refreshAdminSession,
  roleLabel
} from '../services/admin';

// ============================================================================
// STORE ADMIN (#/admin): sale discounts, products, orders, staff and activity. Each role sees only the tabs it can use.
// ============================================================================
const TABS = [
  { id: 'discounts', label: 'Discounts', icon: Percent, permission: 'manageDiscounts' },
  { id: 'products', label: 'Products', icon: Package, permission: 'viewProducts' },
  { id: 'orders', label: 'Orders', icon: Truck, permission: 'manageOrders' },
  { id: 'staff', label: 'Staff', icon: Users, permission: 'manageStaff' },
  { id: 'activity', label: 'Activity', icon: History, permission: 'viewAudit' }
];

export default function AdminDashboard() {
  const [session, setSession] = useState(getAdminSession);
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loginError, setLoginError] = useState('');
  const [signingIn, setSigningIn] = useState(false);

  const [tab, setTab] = useState(null); // a TABS id; null = the first tab the role can use
  const [departments, setDepartments] = useState([]);
  const [categories, setCategories] = useState([]);
  const [toast, setToast] = useState(null);

  const notify = useCallback((message, isError = false) => setToast({ message, isError, at: Date.now() }), []);

  useEffect(() => {
    if (!toast) return undefined;
    const timer = setTimeout(() => setToast(null), 3500);
    return () => clearTimeout(timer);
  }, [toast]);

  // A stored sign-in may have been revoked, or its role changed: check it once,
  // and again whenever the API refuses an action.
  const token = session?.token;
  const [accessCheck, setAccessCheck] = useState(0);
  useEffect(() => {
    if (!token) return undefined;
    let cancelled = false;
    (async () => {
      try {
        const current = await refreshAdminSession();
        if (!cancelled) setSession(current);
      } catch (err) {
        if (!cancelled && err.status === 401) {
          clearAdminSession();
          setSession(null);
          setLoginError('Your session has ended. Please sign in again.');
        }
      }
    })();
    return () => {
      cancelled = true;
    };
  }, [token, accessCheck]);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const [deps, cats] = await Promise.all([getDepartments(), getCategories()]);
        if (!cancelled) {
          setDepartments(deps);
          setCategories(cats);
        }
      } catch (err) {
        if (!cancelled) notify(err.message, true);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, [notify]);

  // An expired or revoked sign-in goes back to the login screen. A 403 only means the role is not
  // allowed to do this, so the person stays signed in and their tabs are refreshed.
  const handleAuthError = useCallback(
    (err) => {
      if (err.status === 401) {
        clearAdminSession();
        setSession(null);
        setLoginError(err.message);
        return true;
      }
      if (err.status === 403) setAccessCheck((n) => n + 1);
      notify(err.message, true);
      return false;
    },
    [notify]
  );

  const submitLogin = async (e) => {
    e.preventDefault();
    if (!email.trim() || !password) {
      setLoginError('Enter your email and password.');
      return;
    }
    setSigningIn(true);
    setLoginError('');
    try {
      setSession(await loginAdmin(email.trim(), password));
      setPassword('');
    } catch (err) {
      setLoginError(err.message);
    } finally {
      setSigningIn(false);
    }
  };

  const signOut = () => {
    clearAdminSession();
    setSession(null);
    setTab(null);
  };

  if (!session) {
    return (
      <div className="min-h-screen bg-[#FAF9F6] font-sans text-[#141414] flex items-center justify-center px-4">
        <form
          onSubmit={submitLogin}
          className="w-full max-w-sm bg-white border border-[#E7E2D8] p-6 sm:p-8 space-y-5"
        >
          <div className="space-y-1">
            <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">Aurelia Atelier</p>
            <h1 className="font-serif text-2xl">Admin sign in</h1>
            <p className="text-xs text-stone-500">For store staff only. Shoppers do not need an account.</p>
          </div>
          <label className="block space-y-1.5">
            <span className="text-[11px] font-semibold uppercase tracking-[0.2em] text-stone-500">Email</span>
            <div className="flex items-center gap-2 border border-[#E7E2D8] px-3 focus-within:border-[#C8A97E]">
              <Mail className="w-4 h-4 text-stone-400" />
              <input
                type="email"
                autoComplete="username"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                className="w-full py-2.5 text-sm outline-none bg-transparent"
                autoFocus
              />
            </div>
          </label>
          <label className="block space-y-1.5">
            <span className="text-[11px] font-semibold uppercase tracking-[0.2em] text-stone-500">Password</span>
            <div className="flex items-center gap-2 border border-[#E7E2D8] px-3 focus-within:border-[#C8A97E]">
              <Lock className="w-4 h-4 text-stone-400" />
              <input
                type="password"
                autoComplete="current-password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="w-full py-2.5 text-sm outline-none bg-transparent"
              />
            </div>
          </label>
          {loginError && <p className="text-xs text-red-700">{loginError}</p>}
          <button
            type="submit"
            disabled={signingIn}
            className="w-full bg-[#141414] text-white text-xs font-semibold uppercase tracking-[0.2em] py-3 hover:bg-[#9B7B4F] transition-colors disabled:opacity-60"
          >
            {signingIn ? 'Signing in…' : 'Sign in'}
          </button>
          <a href="#" className="flex items-center justify-center gap-1.5 text-xs text-stone-500 hover:text-[#9B7B4F]">
            <ArrowLeft className="w-3.5 h-3.5" /> Back to the store
          </a>
        </form>
      </div>
    );
  }

  const { user } = session;
  const tabs = TABS.filter((t) => canUse(user, t.permission));
  const activeTab = (tabs.find((t) => t.id === tab) ?? tabs[0])?.id;

  return (
    <div className="min-h-screen bg-[#FAF9F6] font-sans text-[#141414]">
      <header className="bg-[#141414] text-white">
        <div className="max-w-6xl mx-auto px-4 sm:px-6 py-4 flex items-center justify-between gap-4">
          <div className="flex items-baseline gap-3">
            <span className="font-serif text-xl tracking-[0.26em] font-semibold">AURELIA</span>
            <span className="text-[10px] uppercase tracking-[0.3em] text-[#C8A97E]">Admin</span>
          </div>
          <div className="flex items-center gap-4 text-xs">
            <a href="#" className="hidden sm:flex items-center gap-1.5 text-stone-300 hover:text-white">
              <ArrowLeft className="w-3.5 h-3.5" /> View store
            </a>
            <span className="hidden md:inline text-stone-400">{user.email} · {roleLabel(user.role)}</span>
            <button type="button" onClick={signOut} className="flex items-center gap-1.5 text-stone-300 hover:text-white">
              <LogOut className="w-3.5 h-3.5" /> Sign out
            </button>
          </div>
        </div>
        <nav className="max-w-6xl mx-auto px-4 sm:px-6 flex gap-1 overflow-x-auto">
          {tabs.map(({ id, label, icon: Icon }) => (
            <button
              key={id}
              type="button"
              onClick={() => setTab(id)}
              className={`flex items-center gap-2 whitespace-nowrap px-4 py-3 text-xs font-semibold uppercase tracking-[0.2em] border-b-2 transition-colors ${
                activeTab === id ? 'border-[#C8A97E] text-white' : 'border-transparent text-stone-400 hover:text-white'
              }`}
            >
              <Icon className="w-3.5 h-3.5" /> {label}
            </button>
          ))}
        </nav>
      </header>

      <main className="max-w-6xl mx-auto px-4 sm:px-6 py-8">
        {activeTab === 'discounts' && (
          <AdminDiscounts
            departments={departments}
            categories={categories}
            notify={notify}
            onError={handleAuthError}
          />
        )}
        {activeTab === 'products' && (
          <AdminProducts
            departments={departments}
            categories={categories}
            canManage={canUse(user, 'manageProducts')}
            canDiscount={canUse(user, 'manageDiscounts')}
            notify={notify}
            onError={handleAuthError}
          />
        )}
        {activeTab === 'orders' && <AdminOrders notify={notify} onError={handleAuthError} />}
        {activeTab === 'staff' && <AdminStaff currentUser={user} notify={notify} onError={handleAuthError} />}
        {activeTab === 'activity' && <AdminAudit onError={handleAuthError} />}
      </main>

      {toast && (
        <div className="fixed bottom-5 left-1/2 -translate-x-1/2 z-50 w-[calc(100%-2rem)] max-w-md">
          <div className="flex items-center gap-3 bg-[#141414] text-white px-4 py-3 shadow-xl">
            <span
              className={`w-6 h-6 flex items-center justify-center rounded-full ${
                toast.isError ? 'bg-red-700' : 'bg-[#C8A97E] text-[#141414]'
              }`}
            >
              {toast.isError ? <X className="w-3.5 h-3.5" /> : <Check className="w-3.5 h-3.5" />}
            </span>
            <p className="text-xs font-semibold">{toast.message}</p>
          </div>
        </div>
      )}
    </div>
  );
}
