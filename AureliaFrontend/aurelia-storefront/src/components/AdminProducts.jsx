import React, { useCallback, useEffect, useState } from 'react';
import { Plus, Search, Tag, Trash2 } from 'lucide-react';
import EditorialImage from './EditorialImage';
import AdminProductForm from './AdminProductForm';
import { createDiscount, createProduct, deleteProduct, getAdminProducts } from '../services/admin';

const money = (v) => `$${Number(v).toFixed(2)}`;
const inputClass = 'border border-[#E7E2D8] bg-white px-3 py-2 text-sm outline-none focus:border-[#C8A97E]';

export default function AdminProducts({ departments, categories, canManage, canDiscount, notify, onError }) {
  const [department, setDepartment] = useState('All');
  const [category, setCategory] = useState('All Items');
  const [search, setSearch] = useState('');
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  const [showForm, setShowForm] = useState(false);
  const [savingProduct, setSavingProduct] = useState(false);
  const [confirmDelete, setConfirmDelete] = useState(null); // product code
  const [discountFor, setDiscountFor] = useState(null); // product code
  const [discountForm, setDiscountForm] = useState({ name: '', percent: '', endDate: '' });

  const reload = useCallback(() => setReloadKey((k) => k + 1), []);

  useEffect(() => {
    let cancelled = false;
    const timer = setTimeout(async () => {
      try {
        const list = await getAdminProducts({ department, category, search: search.trim() });
        if (!cancelled) setProducts(list);
      } catch (err) {
        if (!cancelled) onError(err);
      } finally {
        if (!cancelled) setLoading(false);
      }
    }, 250); // debounce typing in the search box
    return () => {
      cancelled = true;
      clearTimeout(timer);
    };
  }, [department, category, search, reloadKey, onError]);

  const saveProduct = async (payload) => {
    setSavingProduct(true);
    try {
      const created = await createProduct(payload);
      setShowForm(false);
      notify(`${created.title} added to ${created.category} (${created.code}).`);
      reload();
    } catch (err) {
      onError(err);
    } finally {
      setSavingProduct(false);
    }
  };

  const remove = async (p) => {
    try {
      await deleteProduct(p.code);
      setProducts((list) => list.filter((x) => x.code !== p.code));
      notify(`${p.title} was removed from the store.`);
    } catch (err) {
      onError(err);
    } finally {
      setConfirmDelete(null);
    }
  };

  const openDiscount = (p) => {
    setDiscountFor(p.code);
    setDiscountForm({ name: `${p.title} markdown`, percent: '', endDate: '' });
  };

  const saveDiscount = async (e, p) => {
    e.preventDefault();
    try {
      const created = await createDiscount({
        name: discountForm.name,
        percent: Number(discountForm.percent),
        scope: 'Product',
        target: p.code,
        endDate: discountForm.endDate || null
      });
      setDiscountFor(null);
      notify(`${created.percent}% off ${p.title} is live.`);
      reload();
    } catch (err) {
      onError(err);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-end sm:justify-between gap-4">
        <div>
          <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">Catalog</p>
          <h2 className="font-serif text-2xl mt-1">Products</h2>
        </div>
        {canManage && !showForm && (
          <button
            type="button"
            onClick={() => setShowForm(true)}
            className="flex items-center justify-center gap-2 bg-[#141414] text-white px-5 py-3 text-xs font-semibold uppercase tracking-[0.2em] hover:bg-[#9B7B4F] transition-colors"
          >
            <Plus className="w-4 h-4" /> Add product
          </button>
        )}
      </div>

      {canManage && showForm && (
        <AdminProductForm
          departments={departments}
          categories={categories}
          initialDepartment={department !== 'All' ? department : undefined}
          initialCategory={category !== 'All Items' ? category : undefined}
          saving={savingProduct}
          onSave={saveProduct}
          onCancel={() => setShowForm(false)}
        />
      )}

      {/* ── Filters ─────────────────────────────────────────────────── */}
      <div className="space-y-3">
        <div className="flex flex-wrap gap-2">
          {['All Items', ...categories].map((c) => (
            <button
              key={c}
              type="button"
              onClick={() => setCategory(c)}
              className={`px-4 py-2 text-[11px] font-semibold uppercase tracking-[0.15em] border transition-colors ${
                category === c ? 'bg-[#141414] text-white border-[#141414]' : 'bg-white border-[#E7E2D8] text-stone-600 hover:border-[#C8A97E]'
              }`}
            >
              {c}
            </button>
          ))}
        </div>
        <div className="flex flex-col sm:flex-row gap-3">
          <select className={inputClass} value={department} onChange={(e) => setDepartment(e.target.value)}>
            <option value="All">All departments</option>
            {departments.map((d) => <option key={d} value={d}>{d}</option>)}
          </select>
          <div className={`${inputClass} flex items-center gap-2 flex-1`}>
            <Search className="w-4 h-4 text-stone-400" />
            <input value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Search name, SKU or code" className="w-full outline-none bg-transparent" />
          </div>
        </div>
      </div>

      {/* ── Product list ────────────────────────────────────────────── */}
      {loading ? (
        <p className="text-sm text-stone-500">Loading products…</p>
      ) : products.length === 0 ? (
        <div className="border border-dashed border-[#E7E2D8] p-8 text-center text-sm text-stone-500">
          No products in this view.{canManage && ' Use “Add product” to create one.'}
        </div>
      ) : (
        <ul className="bg-white border border-[#E7E2D8] divide-y divide-[#E7E2D8]">
          {products.map((p) => (
            <li key={p.code} className="p-4 space-y-3">
              <div className="flex flex-col sm:flex-row sm:items-center gap-4">
                <div className="flex items-center gap-4 flex-1 min-w-0">
                  <EditorialImage src={p.image} alt={p.title} className="w-16 h-20 object-cover shrink-0" />
                  <div className="min-w-0 space-y-0.5">
                    <h3 className="font-serif text-base leading-snug truncate">{p.title}</h3>
                    <p className="text-[11px] text-stone-500">{p.sku} · {p.code}</p>
                    <p className="text-[11px] text-stone-500">{p.department} · {p.category}</p>
                  </div>
                </div>
                <div className="sm:text-right sm:w-40 shrink-0">
                  {p.saleRate ? (
                    <>
                      <div className="flex sm:justify-end items-baseline gap-2">
                        <span className="font-bold">{money(p.salePrice)}</span>
                        <span className="text-xs text-stone-400 line-through">{money(p.price)}</span>
                      </div>
                      <p className="text-[10px] font-semibold uppercase tracking-[0.2em] text-[#9B7B4F]">
                        {Math.round(p.saleRate * 100)}% · {p.saleName}
                      </p>
                    </>
                  ) : (
                    <span className="font-bold">{money(p.price)}</span>
                  )}
                </div>
                <div className="flex items-center gap-2 shrink-0">
                  {canDiscount && (
                    <button
                      type="button"
                      onClick={() => (discountFor === p.code ? setDiscountFor(null) : openDiscount(p))}
                      className="flex items-center gap-1.5 border border-[#E7E2D8] px-3 py-2 text-[11px] font-semibold hover:border-[#C8A97E]"
                    >
                      <Tag className="w-3.5 h-3.5" /> Discount
                    </button>
                  )}
                  {!canManage ? null : confirmDelete === p.code ? (
                    <>
                      <button type="button" onClick={() => remove(p)} className="bg-red-700 text-white px-3 py-2 text-[11px] font-semibold">
                        Delete
                      </button>
                      <button type="button" onClick={() => setConfirmDelete(null)} className="px-2 py-2 text-[11px] text-stone-500">
                        Cancel
                      </button>
                    </>
                  ) : (
                    <button
                      type="button"
                      onClick={() => setConfirmDelete(p.code)}
                      aria-label={`Delete ${p.title}`}
                      className="border border-[#E7E2D8] p-2 text-stone-500 hover:text-red-700 hover:border-red-200"
                    >
                      <Trash2 className="w-3.5 h-3.5" />
                    </button>
                  )}
                </div>
              </div>

              {canDiscount && discountFor === p.code && (
                <form onSubmit={(e) => saveDiscount(e, p)} className="flex flex-col md:flex-row md:items-end gap-3 bg-[#FAF9F6] border border-[#E7E2D8] p-3">
                  <label className="flex-1">
                    <span className="block text-[10px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1">Name</span>
                    <input className={`${inputClass} w-full`} value={discountForm.name} onChange={(e) => setDiscountForm((f) => ({ ...f, name: e.target.value }))} />
                  </label>
                  <label className="md:w-28">
                    <span className="block text-[10px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1">% off</span>
                    <input type="number" min="1" max="90" step="0.5" className={`${inputClass} w-full`} value={discountForm.percent} onChange={(e) => setDiscountForm((f) => ({ ...f, percent: e.target.value }))} placeholder="10" />
                  </label>
                  <label className="md:w-44">
                    <span className="block text-[10px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1">Ends (optional)</span>
                    <input type="date" className={`${inputClass} w-full`} value={discountForm.endDate} onChange={(e) => setDiscountForm((f) => ({ ...f, endDate: e.target.value }))} />
                  </label>
                  <button type="submit" className="bg-[#141414] text-white px-5 py-2.5 text-[11px] font-semibold uppercase tracking-[0.2em] hover:bg-[#9B7B4F]">
                    Apply
                  </button>
                </form>
              )}
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
