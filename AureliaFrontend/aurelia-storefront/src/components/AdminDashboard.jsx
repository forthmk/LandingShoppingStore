import React, { useCallback, useEffect, useState } from 'react';
import { ArrowLeft, Check, KeyRound, LogOut, Package, Percent, X } from 'lucide-react';
import AdminDiscounts from './AdminDiscounts';
import AdminProducts from './AdminProducts';
import {
  clearAdminKey,
  getAdminKey,
  getCategories,
  getDepartments,
  getDiscounts,
  setAdminKey
} from '../services/admin';

// ============================================================================
// STORE ADMIN (#/admin): sale discounts and product management
// ============================================================================
export default function AdminDashboard() {
  const [hasKey, setHasKey] = useState(() => Boolean(getAdminKey()));
  const [keyInput, setKeyInput] = useState('');
  const [keyError, setKeyError] = useState('');
  const [checkingKey, setCheckingKey] = useState(false);

  const [tab, setTab] = useState('discounts'); // 'discounts' | 'products'
  const [departments, setDepartments] = useState([]);
  const [categories, setCategories] = useState([]);
  const [toast, setToast] = useState(null);

  const notify = useCallback((message, isError = false) => setToast({ message, isError, at: Date.now() }), []);

  useEffect(() => {
    if (!toast) return undefined;
    const timer = setTimeout(() => setToast(null), 3500);
    return () => clearTimeout(timer);
  }, [toast]);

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

  // A wrong key shows up on the first admin call: send the admin back to the key screen.
  const handleAuthError = useCallback(
    (err) => {
      if (err.status === 401 || err.status === 503) {
        clearAdminKey();
        setHasKey(false);
        setKeyError(err.message);
        return true;
      }
      notify(err.message, true);
      return false;
    },
    [notify]
  );

  const submitKey = async (e) => {
    e.preventDefault();
    if (!keyInput.trim()) {
      setKeyError('Enter the admin key.');
      return;
    }
    setCheckingKey(true);
    setKeyError('');
    setAdminKey(keyInput.trim());
    try {
      await getDiscounts(); // verifies the key
      setHasKey(true);
      setKeyInput('');
    } catch (err) {
      clearAdminKey();
      setKeyError(err.message);
    } finally {
      setCheckingKey(false);
    }
  };

  const signOut = () => {
    clearAdminKey();
    setHasKey(false);
  };

  if (!hasKey) {
    return (
      <div className="min-h-screen bg-[#FAF9F6] font-sans text-[#141414] flex items-center justify-center px-4">
        <form
          onSubmit={submitKey}
          className="w-full max-w-sm bg-white border border-[#E7E2D8] p-6 sm:p-8 space-y-5"
        >
          <div className="space-y-1">
            <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">Aurelia Atelier</p>
            <h1 className="font-serif text-2xl">Store admin</h1>
            <p className="text-xs text-stone-500">Enter the admin key to manage sales and products.</p>
          </div>
          <label className="block space-y-1.5">
            <span className="text-[11px] font-semibold uppercase tracking-[0.2em] text-stone-500">Admin key</span>
            <div className="flex items-center gap-2 border border-[#E7E2D8] px-3 focus-within:border-[#C8A97E]">
              <KeyRound className="w-4 h-4 text-stone-400" />
              <input
                type="password"
                value={keyInput}
                onChange={(e) => setKeyInput(e.target.value)}
                className="w-full py-2.5 text-sm outline-none bg-transparent"
                autoFocus
              />
            </div>
          </label>
          {keyError && <p className="text-xs text-red-700">{keyError}</p>}
          <button
            type="submit"
            disabled={checkingKey}
            className="w-full bg-[#141414] text-white text-xs font-semibold uppercase tracking-[0.2em] py-3 hover:bg-[#9B7B4F] transition-colors disabled:opacity-60"
          >
            {checkingKey ? 'Checking…' : 'Open admin'}
          </button>
          <a href="#" className="flex items-center justify-center gap-1.5 text-xs text-stone-500 hover:text-[#9B7B4F]">
            <ArrowLeft className="w-3.5 h-3.5" /> Back to the store
          </a>
        </form>
      </div>
    );
  }

  const tabs = [
    { id: 'discounts', label: 'Discounts', icon: Percent },
    { id: 'products', label: 'Products', icon: Package }
  ];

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
            <button type="button" onClick={signOut} className="flex items-center gap-1.5 text-stone-300 hover:text-white">
              <LogOut className="w-3.5 h-3.5" /> Lock
            </button>
          </div>
        </div>
        <nav className="max-w-6xl mx-auto px-4 sm:px-6 flex gap-1">
          {tabs.map(({ id, label, icon: Icon }) => (
            <button
              key={id}
              type="button"
              onClick={() => setTab(id)}
              className={`flex items-center gap-2 whitespace-nowrap px-4 py-3 text-xs font-semibold uppercase tracking-[0.2em] border-b-2 transition-colors ${
                tab === id ? 'border-[#C8A97E] text-white' : 'border-transparent text-stone-400 hover:text-white'
              }`}
            >
              <Icon className="w-3.5 h-3.5" /> {label}
            </button>
          ))}
        </nav>
      </header>

      <main className="max-w-6xl mx-auto px-4 sm:px-6 py-8">
        {tab === 'discounts' ? (
          <AdminDiscounts
            departments={departments}
            categories={categories}
            notify={notify}
            onError={handleAuthError}
          />
        ) : (
          <AdminProducts
            departments={departments}
            categories={categories}
            notify={notify}
            onError={handleAuthError}
          />
        )}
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
