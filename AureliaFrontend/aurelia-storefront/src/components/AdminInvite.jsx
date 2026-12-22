import React, { useEffect, useState } from 'react';
import { ArrowLeft, Lock } from 'lucide-react';
import { acceptInvite, getInvite, roleLabel } from '../services/admin';

const inputClass = 'w-full py-2.5 text-sm outline-none bg-transparent';

// Opened from a staff invite link: the new person chooses a password and is signed in.
export default function AdminInvite({ token, onJoined }) {
  const [invite, setInvite] = useState(null);
  const [linkError, setLinkError] = useState('');
  const [password, setPassword] = useState('');
  const [repeat, setRepeat] = useState('');
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const found = await getInvite(token);
        if (!cancelled) setInvite(found);
      } catch (err) {
        if (!cancelled) setLinkError(err.message);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, [token]);

  const submit = async (e) => {
    e.preventDefault();
    if (password !== repeat) {
      setError('The two passwords do not match.');
      return;
    }
    setSaving(true);
    setError('');
    try {
      await acceptInvite(token, password);
      onJoined();
    } catch (err) {
      setError(err.message);
      setSaving(false);
    }
  };

  return (
    <div className="min-h-screen bg-[#FAF9F6] font-sans text-[#141414] flex items-center justify-center px-4">
      <form onSubmit={submit} className="w-full max-w-sm bg-white border border-[#E7E2D8] p-6 sm:p-8 space-y-5">
        <div className="space-y-1">
          <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">Aurelia Atelier</p>
          <h1 className="font-serif text-2xl">{invite ? `Welcome, ${invite.displayName}` : 'Staff invite'}</h1>
          {invite && (
            <p className="text-xs text-stone-500">
              You are joining as {roleLabel(invite.role)}. Choose a password for {invite.email}.
            </p>
          )}
          {!invite && !linkError && <p className="text-xs text-stone-500">Checking your invite…</p>}
          {linkError && <p className="text-xs text-red-700">{linkError}</p>}
        </div>

        {invite && (
          <>
            {/* Lets password managers save the right account. */}
            <input type="email" autoComplete="username" value={invite.email} readOnly hidden />
            {[
              { label: 'Password', value: password, set: setPassword },
              { label: 'Repeat password', value: repeat, set: setRepeat }
            ].map(({ label, value, set }) => (
              <label key={label} className="block space-y-1.5">
                <span className="text-[11px] font-semibold uppercase tracking-[0.2em] text-stone-500">{label}</span>
                <div className="flex items-center gap-2 border border-[#E7E2D8] px-3 focus-within:border-[#C8A97E]">
                  <Lock className="w-4 h-4 text-stone-400" />
                  <input type="password" autoComplete="new-password" value={value} onChange={(e) => set(e.target.value)} className={inputClass} />
                </div>
              </label>
            ))}
            <p className="text-[11px] text-stone-400">Use at least 10 characters.</p>
            {error && <p className="text-xs text-red-700">{error}</p>}
            <button
              type="submit"
              disabled={saving}
              className="w-full bg-[#141414] text-white text-xs font-semibold uppercase tracking-[0.2em] py-3 hover:bg-[#9B7B4F] transition-colors disabled:opacity-60"
            >
              {saving ? 'Joining…' : 'Join the team'}
            </button>
          </>
        )}
        <a href="#" className="flex items-center justify-center gap-1.5 text-xs text-stone-500 hover:text-[#9B7B4F]">
          <ArrowLeft className="w-3.5 h-3.5" /> Back to the store
        </a>
      </form>
    </div>
  );
}
