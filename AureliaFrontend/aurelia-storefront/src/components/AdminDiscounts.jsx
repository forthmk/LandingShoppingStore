import React, { useEffect, useMemo, useState } from 'react';
import { Gift, Pause, Play, Sparkles, Trash2 } from 'lucide-react';
import {
  createDiscount,
  deleteDiscount,
  getAdminProducts,
  getDiscounts,
  setDiscountActive
} from '../services/admin';

const year = new Date().getFullYear();

// One-click starting points; the admin can still change every field before saving.
const PRESETS = [
  {
    label: 'Christmas Holiday Sale · 20%',
    values: { name: 'Christmas Holiday Sale', percent: '20', scope: 'All', target: '', startDate: `${year}-12-20`, endDate: `${year}-12-26` }
  },
  {
    label: 'New Year Sale · 15%',
    values: { name: 'New Year Sale', percent: '15', scope: 'All', target: '', startDate: `${year}-12-31`, endDate: `${year + 1}-01-02` }
  }
];

const EMPTY_FORM = { name: '', percent: '', scope: 'All', target: '', startDate: '', endDate: '' };

const SCOPES = [
  { value: 'All', label: 'Entire store' },
  { value: 'Department', label: 'A department' },
  { value: 'Category', label: 'A category' },
  { value: 'Product', label: 'One product' }
];

const STATUS_STYLES = {
  Live: 'bg-[#141414] text-white',
  Scheduled: 'bg-[#C8A97E]/20 text-[#9B7B4F]',
  Paused: 'bg-stone-100 text-stone-500',
  Ended: 'bg-stone-100 text-stone-400'
};

const formatDay = (iso) =>
  iso
    ? new Date(`${iso.slice(0, 10)}T00:00:00`).toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' })
    : null;

const inputClass =
  'w-full border border-[#E7E2D8] bg-white px-3 py-2.5 text-sm outline-none focus:border-[#C8A97E]';
const labelClass = 'block text-[11px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1.5';

export default function AdminDiscounts({ departments, categories, notify, onError }) {
  const [discounts, setDiscounts] = useState([]);
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [form, setForm] = useState(EMPTY_FORM);
  const [saving, setSaving] = useState(false);
  const [confirmDeleteId, setConfirmDeleteId] = useState(null);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const [list, items] = await Promise.all([getDiscounts(), getAdminProducts()]);
        if (!cancelled) {
          setDiscounts(list);
          setProducts(items);
        }
      } catch (err) {
        if (!cancelled) onError(err);
      } finally {
        if (!cancelled) setLoading(false);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, [onError]);

  const targetOptions = useMemo(() => {
    if (form.scope === 'Department') return departments.map((d) => ({ value: d, label: d }));
    if (form.scope === 'Category') return categories.map((c) => ({ value: c, label: c }));
    if (form.scope === 'Product') return products.map((p) => ({ value: p.code, label: `${p.title} (${p.sku})` }));
    return [];
  }, [form.scope, departments, categories, products]);

  const update = (field, value) =>
    setForm((f) => ({ ...f, [field]: value, ...(field === 'scope' ? { target: '' } : {}) }));

  const submit = async (e) => {
    e.preventDefault();
    setSaving(true);
    try {
      const created = await createDiscount({
        name: form.name,
        percent: Number(form.percent),
        scope: form.scope,
        target: form.target || null,
        startDate: form.startDate || null,
        endDate: form.endDate || null
      });
      setDiscounts((list) => [created, ...list]);
      setForm(EMPTY_FORM);
      notify(`${created.name} saved: ${created.percent}% off ${created.target.toLowerCase() === 'entire store' ? 'the entire store' : created.target}.`);
    } catch (err) {
      onError(err);
    } finally {
      setSaving(false);
    }
  };

  const toggle = async (d) => {
    try {
      const updated = await setDiscountActive(d.id, !d.isActive);
      setDiscounts((list) => list.map((x) => (x.id === d.id ? updated : x)));
      notify(updated.isActive ? `${updated.name} is switched on.` : `${updated.name} is paused.`);
    } catch (err) {
      onError(err);
    }
  };

  const remove = async (d) => {
    try {
      await deleteDiscount(d.id);
      setDiscounts((list) => list.filter((x) => x.id !== d.id));
      notify(`${d.name} deleted.`);
    } catch (err) {
      onError(err);
    } finally {
      setConfirmDeleteId(null);
    }
  };

  return (
    <div className="grid gap-8 lg:grid-cols-[minmax(0,380px)_1fr]">
      {/* ── Create form ─────────────────────────────────────────────── */}
      <form onSubmit={submit} className="bg-white border border-[#E7E2D8] p-5 sm:p-6 space-y-4 h-fit">
        <div>
          <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">New discount</p>
          <h2 className="font-serif text-xl mt-1">Create a sale</h2>
        </div>

        <div className="flex flex-wrap gap-2">
          {PRESETS.map((p) => (
            <button
              key={p.label}
              type="button"
              onClick={() => setForm(p.values)}
              className="flex items-center gap-1.5 border border-[#C8A97E] text-[#9B7B4F] px-3 py-1.5 text-[11px] font-semibold hover:bg-[#C8A97E]/10"
            >
              <Gift className="w-3.5 h-3.5" /> {p.label}
            </button>
          ))}
        </div>

        <label className="block">
          <span className={labelClass}>Name</span>
          <input className={inputClass} value={form.name} onChange={(e) => update('name', e.target.value)} placeholder="Christmas Holiday Sale" />
        </label>

        <label className="block">
          <span className={labelClass}>Percent off</span>
          <div className="relative">
            <input
              type="number"
              min="1"
              max="90"
              step="0.5"
              className={`${inputClass} pr-8`}
              value={form.percent}
              onChange={(e) => update('percent', e.target.value)}
              placeholder="20"
            />
            <span className="absolute right-3 top-1/2 -translate-y-1/2 text-sm text-stone-400">%</span>
          </div>
        </label>

        <label className="block">
          <span className={labelClass}>Applies to</span>
          <select className={inputClass} value={form.scope} onChange={(e) => update('scope', e.target.value)}>
            {SCOPES.map((s) => (
              <option key={s.value} value={s.value}>{s.label}</option>
            ))}
          </select>
        </label>

        {form.scope !== 'All' && (
          <label className="block">
            <span className={labelClass}>{form.scope}</span>
            <select className={inputClass} value={form.target} onChange={(e) => update('target', e.target.value)}>
              <option value="">Choose…</option>
              {targetOptions.map((o) => (
                <option key={o.value} value={o.value}>{o.label}</option>
              ))}
            </select>
          </label>
        )}

        <div className="grid grid-cols-2 gap-3">
          <label className="block">
            <span className={labelClass}>Starts</span>
            <input type="date" className={inputClass} value={form.startDate} onChange={(e) => update('startDate', e.target.value)} />
          </label>
          <label className="block">
            <span className={labelClass}>Ends</span>
            <input type="date" className={inputClass} value={form.endDate} onChange={(e) => update('endDate', e.target.value)} />
          </label>
        </div>
        <p className="text-[11px] text-stone-400">Leave the dates empty to start now and run until you pause it. If two sales cover the same item, shoppers get the bigger one.</p>

        <button
          type="submit"
          disabled={saving}
          className="w-full bg-[#141414] text-white text-xs font-semibold uppercase tracking-[0.2em] py-3 hover:bg-[#9B7B4F] transition-colors disabled:opacity-60"
        >
          {saving ? 'Saving…' : 'Save discount'}
        </button>
      </form>

      {/* ── Existing discounts ──────────────────────────────────────── */}
      <section className="space-y-4">
        <div className="flex items-baseline justify-between">
          <h2 className="font-serif text-xl">Discounts</h2>
          <span className="text-xs text-stone-500">{discounts.filter((d) => d.status === 'Live').length} live now</span>
        </div>

        {loading && <p className="text-sm text-stone-500">Loading discounts…</p>}
        {!loading && discounts.length === 0 && (
          <div className="border border-dashed border-[#E7E2D8] p-8 text-center text-sm text-stone-500">
            <Sparkles className="w-5 h-5 mx-auto mb-2 text-[#C8A97E]" />
            No discounts yet. Try the Christmas Holiday Sale preset.
          </div>
        )}

        <ul className="space-y-3">
          {discounts.map((d) => (
            <li key={d.id} className="bg-white border border-[#E7E2D8] p-4 flex flex-col sm:flex-row sm:items-center gap-4">
              <div className="flex items-center justify-center w-16 h-16 shrink-0 bg-[#FAF9F6] border border-[#E7E2D8]">
                <span className="font-serif text-xl">{Number(d.percent)}%</span>
              </div>
              <div className="flex-1 min-w-0 space-y-1">
                <div className="flex flex-wrap items-center gap-2">
                  <h3 className="font-serif text-lg leading-tight">{d.name}</h3>
                  <span className={`text-[10px] font-semibold uppercase tracking-[0.2em] px-2 py-0.5 ${STATUS_STYLES[d.status] || ''}`}>
                    {d.status}
                  </span>
                </div>
                <p className="text-xs text-stone-600">
                  {d.scope === 'All' ? 'Entire store' : `${d.scope}: ${d.target}`}
                </p>
                <p className="text-[11px] text-stone-400">
                  {d.startsAt || d.endsAt
                    ? `${formatDay(d.startsAt) ?? 'Now'} – ${formatDay(d.endsAt) ?? 'no end date'}`
                    : 'Runs until paused'}
                </p>
              </div>
              <div className="flex items-center gap-2 shrink-0">
                <button
                  type="button"
                  onClick={() => toggle(d)}
                  className="flex items-center gap-1.5 border border-[#E7E2D8] px-3 py-2 text-[11px] font-semibold hover:border-[#C8A97E]"
                >
                  {d.isActive ? <Pause className="w-3.5 h-3.5" /> : <Play className="w-3.5 h-3.5" />}
                  {d.isActive ? 'Pause' : 'Resume'}
                </button>
                {confirmDeleteId === d.id ? (
                  <>
                    <button type="button" onClick={() => remove(d)} className="bg-red-700 text-white px-3 py-2 text-[11px] font-semibold">
                      Delete
                    </button>
                    <button type="button" onClick={() => setConfirmDeleteId(null)} className="px-2 py-2 text-[11px] text-stone-500">
                      Cancel
                    </button>
                  </>
                ) : (
                  <button
                    type="button"
                    onClick={() => setConfirmDeleteId(d.id)}
                    aria-label={`Delete ${d.name}`}
                    className="border border-[#E7E2D8] p-2 text-stone-500 hover:text-red-700 hover:border-red-200"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                  </button>
                )}
              </div>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}
