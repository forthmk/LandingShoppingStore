import React, { useState } from 'react';
import { Plus, X } from 'lucide-react';
import EditorialImage from './EditorialImage';

const inputClass =
  'w-full border border-[#E7E2D8] bg-white px-3 py-2.5 text-sm outline-none focus:border-[#C8A97E]';
const labelClass = 'block text-[11px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1.5';

const DEFAULT_SIZES = { Children: '4Y, 6Y, 8Y, 10Y, 12Y' };

// Form for a new catalog item. Validation messages come back from the API.
export default function AdminProductForm({ departments, categories, initialDepartment, initialCategory, saving, onSave, onCancel }) {
  const department = initialDepartment || departments[0] || '';
  const [form, setForm] = useState({
    title: '',
    sku: '',
    department,
    category: initialCategory || categories[0] || '',
    price: '',
    description: '',
    fabric: '',
    care: '',
    fitNote: '',
    imageUrl: '',
    hoverImageUrl: '',
    sizes: DEFAULT_SIZES[department] || 'XS, S, M, L, XL'
  });
  const [colors, setColors] = useState([{ name: '', hex: '#141414' }]);

  const update = (field, value) => setForm((f) => ({ ...f, [field]: value }));
  const updateColor = (i, field, value) =>
    setColors((list) => list.map((c, idx) => (idx === i ? { ...c, [field]: value } : c)));

  const submit = (e) => {
    e.preventDefault();
    onSave({
      ...form,
      price: Number(form.price),
      sku: form.sku || null,
      hoverImageUrl: form.hoverImageUrl || null,
      sizes: form.sizes.split(',').map((s) => s.trim()).filter(Boolean),
      colors: colors.filter((c) => c.name.trim())
    });
  };

  return (
    <form onSubmit={submit} className="bg-white border border-[#E7E2D8] p-5 sm:p-6 space-y-5">
      <div className="flex items-start justify-between gap-4">
        <div>
          <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">New item</p>
          <h2 className="font-serif text-xl mt-1">Add a product</h2>
        </div>
        <button type="button" onClick={onCancel} aria-label="Close" className="p-1 text-stone-400 hover:text-[#141414]">
          <X className="w-5 h-5" />
        </button>
      </div>

      <div className="grid gap-5 md:grid-cols-[1fr_200px]">
        <div className="grid gap-4 sm:grid-cols-2">
          <label className="block sm:col-span-2">
            <span className={labelClass}>Product name</span>
            <input className={inputClass} value={form.title} onChange={(e) => update('title', e.target.value)} placeholder="Cashmere Wrap Cardigan" />
          </label>
          <label className="block">
            <span className={labelClass}>Department</span>
            <select className={inputClass} value={form.department} onChange={(e) => update('department', e.target.value)}>
              {departments.map((d) => <option key={d} value={d}>{d}</option>)}
            </select>
          </label>
          <label className="block">
            <span className={labelClass}>Category</span>
            <select className={inputClass} value={form.category} onChange={(e) => update('category', e.target.value)}>
              {categories.map((c) => <option key={c} value={c}>{c}</option>)}
            </select>
          </label>
          <label className="block">
            <span className={labelClass}>Price (USD)</span>
            <input type="number" min="0.01" step="0.01" className={inputClass} value={form.price} onChange={(e) => update('price', e.target.value)} placeholder="240" />
          </label>
          <label className="block">
            <span className={labelClass}>SKU (optional)</span>
            <input className={inputClass} value={form.sku} onChange={(e) => update('sku', e.target.value)} placeholder="Generated if empty" />
          </label>
          <label className="block sm:col-span-2">
            <span className={labelClass}>Image URL</span>
            <input className={inputClass} value={form.imageUrl} onChange={(e) => update('imageUrl', e.target.value)} placeholder="https://…" />
          </label>
          <label className="block sm:col-span-2">
            <span className={labelClass}>Hover image URL (optional)</span>
            <input className={inputClass} value={form.hoverImageUrl} onChange={(e) => update('hoverImageUrl', e.target.value)} placeholder="Uses the main image if empty" />
          </label>
        </div>
        <div className="hidden md:block">
          <span className={labelClass}>Preview</span>
          <EditorialImage src={form.imageUrl} alt={form.title || 'New product'} className="w-full aspect-[3/4] object-cover" />
        </div>
      </div>

      <label className="block">
        <span className={labelClass}>Description</span>
        <textarea rows={3} className={inputClass} value={form.description} onChange={(e) => update('description', e.target.value)} />
      </label>

      <div className="grid gap-4 sm:grid-cols-3">
        <label className="block">
          <span className={labelClass}>Fabric</span>
          <input className={inputClass} value={form.fabric} onChange={(e) => update('fabric', e.target.value)} />
        </label>
        <label className="block">
          <span className={labelClass}>Care</span>
          <input className={inputClass} value={form.care} onChange={(e) => update('care', e.target.value)} />
        </label>
        <label className="block">
          <span className={labelClass}>Fit note</span>
          <input className={inputClass} value={form.fitNote} onChange={(e) => update('fitNote', e.target.value)} />
        </label>
      </div>

      <label className="block">
        <span className={labelClass}>Sizes (comma separated)</span>
        <input className={inputClass} value={form.sizes} onChange={(e) => update('sizes', e.target.value)} />
      </label>

      <div className="space-y-2">
        <span className={labelClass}>Colours</span>
        {colors.map((c, i) => (
          <div key={i} className="flex items-center gap-2">
            <input
              type="color"
              value={c.hex}
              onChange={(e) => updateColor(i, 'hex', e.target.value)}
              className="w-11 h-11 border border-[#E7E2D8] bg-white p-1 cursor-pointer"
              aria-label="Colour swatch"
            />
            <input className={inputClass} value={c.name} onChange={(e) => updateColor(i, 'name', e.target.value)} placeholder="Colour name, e.g. Oat" />
            {colors.length > 1 && (
              <button type="button" onClick={() => setColors((list) => list.filter((_, idx) => idx !== i))} aria-label="Remove colour" className="p-2 text-stone-400 hover:text-red-700">
                <X className="w-4 h-4" />
              </button>
            )}
          </div>
        ))}
        <button
          type="button"
          onClick={() => setColors((list) => [...list, { name: '', hex: '#C8A97E' }])}
          className="flex items-center gap-1.5 text-xs font-semibold text-[#9B7B4F] hover:text-[#141414]"
        >
          <Plus className="w-3.5 h-3.5" /> Add colour
        </button>
      </div>

      <div className="flex flex-col-reverse sm:flex-row sm:justify-end gap-3 pt-2">
        <button type="button" onClick={onCancel} className="px-5 py-3 text-xs font-semibold uppercase tracking-[0.2em] text-stone-500 hover:text-[#141414]">
          Cancel
        </button>
        <button
          type="submit"
          disabled={saving}
          className="bg-[#141414] text-white px-6 py-3 text-xs font-semibold uppercase tracking-[0.2em] hover:bg-[#9B7B4F] transition-colors disabled:opacity-60"
        >
          {saving ? 'Saving…' : 'Add to catalog'}
        </button>
      </div>
    </form>
  );
}
