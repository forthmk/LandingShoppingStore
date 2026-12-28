import React, { useEffect, useRef, useState } from 'react';
import { Lock } from 'lucide-react';
import { loadPayPal } from '../services/paypal';

/**
 * PayPal's own buttons: pay with a PayPal account, or with a card and no account.
 * Shows nothing when the store has no PayPal account set up.
 * onStart(method) starts the payment and resolves to PayPal's order id; onApprove(orderId) takes the money.
 */
export default function PayPalButtons({ onStart, onApprove, onCancel, onError }) {
  const [status, setStatus] = useState('loading'); // 'loading' | 'ready' | 'unavailable' | 'error'
  const [loadError, setLoadError] = useState('');
  const [hasPayPal, setHasPayPal] = useState(false);
  const [reload, setReload] = useState(0);
  const sessions = useRef({});
  const cardButton = useRef(null);
  // The sessions outlive a render, so they read the latest handlers from here.
  const handlers = useRef({});
  useEffect(() => {
    handlers.current = { onStart, onApprove, onCancel, onError };
  });

  useEffect(() => {
    let cancelled = false;
    let created = [];
    loadPayPal()
      .then((loaded) => {
        if (cancelled) return;
        if (!loaded) {
          setStatus('unavailable');
          return;
        }
        const { sdk, hasPayPal: eligible } = loaded;
        const options = {
          onApprove: ({ orderId }) => handlers.current.onApprove(orderId),
          onCancel: () => handlers.current.onCancel(),
          onError: (err) => {
            console.error('PayPal error', err);
            handlers.current.onError('PayPal could not complete this payment. Please try again or choose another way to pay.');
          }
        };
        sessions.current = {
          // PayPal shows a declined card inside its own form, where the shopper can try another one.
          card: sdk.createPayPalGuestOneTimePaymentSession({ ...options, onComplete: () => {}, onWarn: () => {} }),
          paypal: eligible ? sdk.createPayPalOneTimePaymentSession(options) : null
        };
        created = Object.values(sessions.current).filter(Boolean);
        setHasPayPal(eligible);
        setStatus('ready');
      })
      .catch((err) => {
        if (cancelled) return;
        console.error('Could not load PayPal', err);
        setLoadError(err?.message || 'Could not load PayPal.');
        setStatus('error');
      });
    return () => {
      cancelled = true;
      sessions.current = {};
      created.forEach((session) => session.destroy());
    };
  }, [reload]);

  const start = async (method) => {
    let startError = null;
    // Not awaited here: the browser only allows PayPal's window while it is still handling the click.
    const order = handlers.current.onStart(method).then(
      (orderId) => ({ orderId }),
      (err) => {
        startError = err;
        throw err;
      }
    );
    try {
      await sessions.current[method].start(
        { presentationMode: 'auto', ...(method === 'card' && { targetElement: cardButton.current }) },
        order
      );
    } catch (err) {
      console.error('PayPal did not start', err);
      handlers.current.onError(startError?.message || 'PayPal could not open. Please try again.');
    }
  };

  if (status === 'unavailable') return null;
  if (status === 'loading') return <p className="text-sm text-stone-500 py-6 text-center">Loading secure payment…</p>;
  if (status === 'error') {
    return (
      <div className="border border-[#E7E2D8] rounded-xl p-5 text-center space-y-3">
        <p className="text-sm text-stone-600">{loadError}</p>
        <button
          type="button"
          onClick={() => {
            setStatus('loading');
            setReload((n) => n + 1);
          }}
          className="text-xs font-semibold uppercase tracking-wider underline hover:text-[#9B7B4F]"
        >
          Try again
        </button>
      </div>
    );
  }
  return (
    <div className="space-y-5">
      {hasPayPal && (
        <div className="space-y-2">
          <p className="text-xs font-semibold uppercase tracking-wider text-stone-600">PayPal account</p>
          <paypal-button type="pay" class="block w-full" onClick={() => start('paypal')} />
        </div>
      )}
      <div className="space-y-2">
        <p className="text-xs font-semibold uppercase tracking-wider text-stone-600">Debit or credit card</p>
        <paypal-basic-card-container class="block w-full">
          <paypal-basic-card-button ref={cardButton} class="block w-full" onClick={() => start('card')} />
        </paypal-basic-card-container>
        <p className="text-xs text-stone-500">
          Visa, Mastercard, American Express and other cards PayPal accepts. No PayPal account needed.
        </p>
      </div>
      <p className="flex items-center gap-2 text-xs text-stone-500">
        <Lock className="w-3.5 h-3.5 shrink-0 text-[#9B7B4F]" />
        PayPal processes online payments. We never see or store your card details.
      </p>
    </div>
  );
}
