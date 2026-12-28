import React from 'react';
import { Banknote } from 'lucide-react';

/** Places the order now; the shopper pays the courier in cash. */
export default function CashOnDelivery({ total, onPlaceOrder }) {
  return (
    <div className="space-y-2">
      <p className="text-xs font-semibold uppercase tracking-wider text-stone-600">Cash on Delivery</p>
      <div className="border border-[#E7E2D8] rounded-xl p-5 space-y-4">
        <p className="flex items-start gap-3 text-sm text-stone-600">
          <Banknote className="w-5 h-5 shrink-0 text-[#9B7B4F]" />
          <span>
            Pay the courier <strong className="text-[#141414]">${total.toFixed(2)}</strong> in cash when your order arrives.
          </span>
        </p>
        <button
          type="button"
          onClick={onPlaceOrder}
          className="w-full px-7 py-3.5 bg-[#141414] hover:bg-stone-800 text-[#FAF9F6] rounded-xl text-xs uppercase tracking-[0.16em] font-semibold"
        >
          Place order
        </button>
      </div>
    </div>
  );
}
