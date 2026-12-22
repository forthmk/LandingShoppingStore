import React, { useEffect, useState } from 'react';
import { ArrowRight, Search } from 'lucide-react';
import { formatTime, getAuditPage, roleLabel } from '../services/admin';

const AREAS = [
  { value: '', label: 'All activity' },
  { value: 'Products', label: 'Products' },
  { value: 'Discounts', label: 'Discounts' },
  { value: 'Orders', label: 'Orders' },
  { value: 'Staff', label: 'Staff' },
  { value: 'SignIn', label: 'Sign-ins' }
];
const NO_FILTERS = { area: '', search: '', fromDay: '', toDay: '', page: 1 };

const inputClass = 'border border-[#E7E2D8] bg-white px-3 py-2 text-sm outline-none focus:border-[#C8A97E]';
const pageButtonClass =
  'border border-[#E7E2D8] bg-white px-4 py-2 text-[11px] font-semibold hover:border-[#C8A97E] disabled:opacity-40 disabled:hover:border-[#E7E2D8]';

function Change({ change }) {
  const show = (value) => (change.field === 'Role' ? roleLabel(value) : value);
  return (
    <span className="inline-flex flex-wrap items-center gap-1.5 bg-[#FAF9F6] border border-[#E7E2D8] px-2 py-1 text-[11px]">
      <span className="text-stone-500">{change.field}</span>
      {change.from !== null && <span className={change.to === null ? '' : 'text-stone-500 line-through'}>{show(change.from)}</span>}
      {change.from !== null && change.to !== null && <ArrowRight className="w-3 h-3 text-stone-400" aria-label="to" />}
      {change.to !== null && <span className="font-semibold">{show(change.to)}</span>}
    </span>
  );
}

// Who did what in the admin, newest first. Read only.
export default function AdminAudit({ onError }) {
  const [filters, setFilters] = useState(NO_FILTERS);
  const [result, setResult] = useState(null); // { items, total, page, pageCount }

  useEffect(() => {
    let cancelled = false;
    const timer = setTimeout(async () => {
      try {
        const page = await getAuditPage({ ...filters, search: filters.search.trim() });
        if (!cancelled) setResult(page);
      } catch (err) {
        if (!cancelled) onError(err);
      }
    }, 250); // debounce typing in the search box
    return () => {
      cancelled = true;
      clearTimeout(timer);
    };
  }, [filters, onError]);

  const update = (field, value) => setFilters((f) => ({ ...f, [field]: value, page: 1 }));
  const goTo = (page) => setFilters((f) => ({ ...f, page }));

  return (
    <div className="space-y-6">
      <div>
        <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">Audit log</p>
        <h2 className="font-serif text-2xl mt-1">Activity</h2>
      </div>

      <div className="flex flex-col md:flex-row md:items-end gap-3">
        <select aria-label="Area" className={inputClass} value={filters.area} onChange={(e) => update('area', e.target.value)}>
          {AREAS.map((a) => <option key={a.value} value={a.value}>{a.label}</option>)}
        </select>
        <div className={`${inputClass} flex items-center gap-2 flex-1`}>
          <Search className="w-4 h-4 text-stone-400" />
          <input value={filters.search} onChange={(e) => update('search', e.target.value)} placeholder="Search person, product, discount or order" className="w-full outline-none bg-transparent" />
        </div>
        <div className="grid grid-cols-2 gap-3">
          {[['fromDay', 'From'], ['toDay', 'To']].map(([field, label]) => (
            <label key={field} className="min-w-0">
              <span className="block text-[10px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1">{label}</span>
              <input type="date" className={`${inputClass} w-full`} value={filters[field]} onChange={(e) => update(field, e.target.value)} />
            </label>
          ))}
        </div>
      </div>

      {!result ? (
        <p className="text-sm text-stone-500">Loading activity…</p>
      ) : result.items.length === 0 ? (
        <div className="border border-dashed border-[#E7E2D8] p-8 text-center text-sm text-stone-500">
          No activity matches these filters.
        </div>
      ) : (
        <>
          <ul className="bg-white border border-[#E7E2D8] divide-y divide-[#E7E2D8]">
            {result.items.map((entry) => (
              <li key={entry.id} className="p-4 flex flex-col sm:flex-row gap-2 sm:gap-6">
                <div className="sm:w-52 shrink-0">
                  <p className="text-sm font-semibold break-words">{entry.actorName}</p>
                  <p className="text-[11px] text-stone-500 break-all">{entry.actorEmail}</p>
                </div>
                <div className="flex-1 min-w-0 space-y-2">
                  <p className="text-sm break-words">{entry.summary}</p>
                  {entry.changes.length > 0 && (
                    <div className="flex flex-wrap gap-1.5">
                      {entry.changes.map((c) => <Change key={c.field} change={c} />)}
                    </div>
                  )}
                </div>
                <time dateTime={entry.createdAt} className="text-xs text-stone-500 shrink-0">{formatTime(entry.createdAt)}</time>
              </li>
            ))}
          </ul>
          <div className="flex items-center justify-between gap-3 text-xs text-stone-500">
            <span>{result.total} {result.total === 1 ? 'entry' : 'entries'} · page {result.page} of {result.pageCount}</span>
            <div className="flex gap-2">
              <button type="button" disabled={result.page <= 1} onClick={() => goTo(result.page - 1)} className={pageButtonClass}>Newer</button>
              <button type="button" disabled={result.page >= result.pageCount} onClick={() => goTo(result.page + 1)} className={pageButtonClass}>Older</button>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
