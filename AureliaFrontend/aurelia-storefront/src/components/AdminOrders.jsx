import React, { useEffect, useState } from 'react';
import { Clock, MapPin, RefreshCw, Search, Truck } from 'lucide-react';
import { checkOrderPayment, formatTime, getOrdersPage, setOrderStatus } from '../services/admin';

const PENDING = 'Pending';
const FOR_DELIVERY = 'For Delivery';
const NO_FILTERS = { status: '', search: '', page: 1 };

const inputClass = 'border border-[#E7E2D8] bg-white px-3 py-2 text-sm outline-none focus:border-[#C8A97E]';
const buttonClass =
  'border border-[#E7E2D8] bg-white px-4 py-2 text-[11px] font-semibold hover:border-[#C8A97E] disabled:opacity-40 disabled:hover:border-[#E7E2D8]';

const PAYMENT_NOTES = {
  Confirming: 'PayPal has not confirmed the payment yet. Do not send this order.',
  Failed: 'The payment did not go through. Do not send this order.',
  'Due on delivery': 'The courier collects the cash on delivery.',
  'Not collected': 'Placed before the store took payments.'
};

function OrderCard({ order, saving, onSetStatus, onCheckPayment }) {
  const { shippingInfo: to } = order;
  const isPending = order.status === PENDING;
  const isUnpaid = order.paymentStatus === 'Confirming' || order.paymentStatus === 'Failed';
  return (
    <li className="bg-white border border-[#E7E2D8] p-4 sm:p-5 space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-x-4 gap-y-2">
        <div className="flex flex-wrap items-center gap-2">
          <h3 className="font-serif text-lg leading-tight">{order.orderNumber}</h3>
          <span
            className={`text-[10px] font-semibold uppercase tracking-[0.2em] px-2 py-0.5 ${
              isPending ? 'bg-[#C8A97E]/20 text-[#9B7B4F]' : 'bg-[#141414] text-white'
            }`}
          >
            {order.status}
          </span>
        </div>
        <time dateTime={order.createdAt} className="text-xs text-stone-500">{formatTime(order.createdAt)}</time>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 text-sm">
        <div className="min-w-0">
          <p className="flex items-center gap-1.5 text-[10px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1">
            <MapPin className="w-3 h-3" /> Delivery address
          </p>
          <p className="break-words">
            <span className="font-semibold">{to.fullName}</span><br />
            {to.address}<br />
            {to.city}, {to.postalCode}<br />
            {to.country}
          </p>
          <p className="text-xs text-stone-500 mt-1 break-all">{to.email}</p>
        </div>
        <div className="min-w-0">
          <p className="text-[10px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1">Items</p>
          <ul className="space-y-1">
            {order.items.map((i) => (
              <li key={`${i.sku}-${i.colorName}-${i.size}`} className="break-words">
                {i.title} × {i.quantity}
                <span className="text-xs text-stone-500"> · {i.colorName} · {i.size}</span>
              </li>
            ))}
          </ul>
          <p className="text-xs text-stone-500 mt-1">{order.deliveryLabel}</p>
        </div>
      </div>

      <div className="flex flex-wrap items-center justify-between gap-3 border-t border-[#E7E2D8] pt-4">
        <div className="text-sm">
          <p>
            <span className="font-semibold">${order.grandTotal.toFixed(2)}</span>
            <span className="text-xs text-stone-500"> · {order.paymentLabel} · {order.paymentStatus}</span>
          </p>
          {PAYMENT_NOTES[order.paymentStatus] && (
            <p className={`text-xs mt-1 ${isUnpaid ? 'text-rose-600' : 'text-stone-500'}`}>{PAYMENT_NOTES[order.paymentStatus]}</p>
          )}
        </div>
        {order.paymentStatus === 'Confirming' && (
          <button type="button" disabled={saving} onClick={() => onCheckPayment(order)} className={`flex items-center gap-1.5 ${buttonClass}`}>
            <RefreshCw className="w-3.5 h-3.5" />
            {saving ? 'Checking…' : 'Check payment'}
          </button>
        )}
        {!(isUnpaid && isPending) && (
          <button
            type="button"
            disabled={saving}
            onClick={() => onSetStatus(order, isPending ? FOR_DELIVERY : PENDING)}
            className={`flex items-center gap-1.5 ${buttonClass}`}
          >
            {isPending ? <Truck className="w-3.5 h-3.5" /> : <Clock className="w-3.5 h-3.5" />}
            {saving ? 'Saving…' : isPending ? 'Mark For Delivery' : 'Move back to Pending'}
          </button>
        )}
      </div>
    </li>
  );
}

// Orders, newest first. Changing a status emails the shopper.
export default function AdminOrders({ notify, onError }) {
  const [filters, setFilters] = useState(NO_FILTERS);
  const [result, setResult] = useState(null); // { items, total, page, pageCount }
  const [reload, setReload] = useState(0);
  const [savingNumber, setSavingNumber] = useState(null);

  useEffect(() => {
    let cancelled = false;
    const timer = setTimeout(async () => {
      try {
        const page = await getOrdersPage({ ...filters, search: filters.search.trim() });
        if (!cancelled) setResult(page);
      } catch (err) {
        if (!cancelled) onError(err);
      }
    }, 250); // debounce typing in the search box
    return () => {
      cancelled = true;
      clearTimeout(timer);
    };
  }, [filters, reload, onError]);

  const update = (field, value) => setFilters((f) => ({ ...f, [field]: value, page: 1 }));
  const goTo = (page) => setFilters((f) => ({ ...f, page }));

  // Saves one order's change and shows it. describe(answer) reports the result.
  const save = async (order, request, describe) => {
    setSavingNumber(order.orderNumber);
    try {
      const answer = await request();
      const saved = answer.order;
      setResult((r) => ({ ...r, items: r.items.map((o) => (o.orderNumber === saved.orderNumber ? saved : o)) }));
      describe(answer);
    } catch (err) {
      onError(err);
    } finally {
      setSavingNumber(null);
      setReload((n) => n + 1); // it may no longer match the filter, or someone else changed it first
    }
  };

  const changeStatus = (order, status) =>
    save(order, () => setOrderStatus(order.orderNumber, status), ({ order: saved, emailSent }) => {
      if (emailSent) notify(`${saved.orderNumber} is ${saved.status}. ${saved.shippingInfo.email} was emailed.`);
      else notify(`${saved.orderNumber} is ${saved.status}, but the shopper could not be emailed.`, true);
    });

  const checkPayment = (order) =>
    save(order, () => checkOrderPayment(order.orderNumber), ({ order: saved, emailSent }) => {
      if (saved.paymentStatus === 'Confirming') notify(`PayPal is still confirming the payment for ${saved.orderNumber}. Try again later.`, true);
      else if (saved.paymentStatus === 'Failed') notify(`The payment for ${saved.orderNumber} did not go through.`, true);
      else notify(`${saved.orderNumber} is paid.${emailSent ? ` ${saved.shippingInfo.email} was emailed.` : ''}`);
    });

  return (
    <div className="space-y-6">
      <div>
        <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">Deliveries</p>
        <h2 className="font-serif text-2xl mt-1">Orders</h2>
        <p className="text-xs text-stone-500 mt-1">The shopper gets an email each time you change a status.</p>
      </div>

      <div className="flex flex-col sm:flex-row gap-3">
        <select aria-label="Status" className={inputClass} value={filters.status} onChange={(e) => update('status', e.target.value)}>
          <option value="">All orders</option>
          <option value={PENDING}>{PENDING}</option>
          <option value={FOR_DELIVERY}>{FOR_DELIVERY}</option>
        </select>
        <div className={`${inputClass} flex items-center gap-2 flex-1`}>
          <Search className="w-4 h-4 text-stone-400" />
          <input value={filters.search} onChange={(e) => update('search', e.target.value)} placeholder="Search order number, name or email" className="w-full outline-none bg-transparent" />
        </div>
      </div>

      {!result ? (
        <p className="text-sm text-stone-500">Loading orders…</p>
      ) : result.items.length === 0 ? (
        <div className="border border-dashed border-[#E7E2D8] p-8 text-center text-sm text-stone-500">No orders to show.</div>
      ) : (
        <>
          <ul className="space-y-3">
            {result.items.map((o) => (
              <OrderCard key={o.orderNumber} order={o} saving={savingNumber === o.orderNumber} onSetStatus={changeStatus} onCheckPayment={checkPayment} />
            ))}
          </ul>
          <div className="flex items-center justify-between gap-3 text-xs text-stone-500">
            <span>{result.total} {result.total === 1 ? 'order' : 'orders'} · page {result.page} of {result.pageCount}</span>
            <div className="flex gap-2">
              <button type="button" disabled={result.page <= 1} onClick={() => goTo(result.page - 1)} className={buttonClass}>Newer</button>
              <button type="button" disabled={result.page >= result.pageCount} onClick={() => goTo(result.page + 1)} className={buttonClass}>Older</button>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
