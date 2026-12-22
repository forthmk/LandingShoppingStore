import React, { useEffect, useState } from 'react';
import { Copy, Link2, UserPlus } from 'lucide-react';
import {
  getStaff,
  inviteLink,
  inviteStaff,
  renewStaffInvite,
  ROLES,
  roleLabel,
  setStaffActive,
  setStaffRole
} from '../services/admin';

const EMPTY_FORM = { displayName: '', email: '', role: 'ProductManager' };

const STATUS_STYLES = {
  Active: 'bg-[#141414] text-white',
  Invited: 'bg-[#C8A97E]/20 text-[#9B7B4F]',
  Deactivated: 'bg-stone-100 text-stone-500'
};

const inputClass =
  'w-full border border-[#E7E2D8] bg-white px-3 py-2.5 text-sm outline-none focus:border-[#C8A97E]';
const labelClass = 'block text-[11px] font-semibold uppercase tracking-[0.2em] text-stone-500 mb-1.5';
const buttonClass = 'border border-[#E7E2D8] px-3 py-2 text-[11px] font-semibold hover:border-[#C8A97E]';

// API times are UTC without a zone suffix.
const formatTime = (iso) =>
  new Date(iso.endsWith('Z') ? iso : `${iso}Z`).toLocaleString(undefined, { dateStyle: 'medium', timeStyle: 'short' });

function activity(person) {
  if (person.status === 'Invited') {
    return person.inviteExpiresAt ? `Invite link works until ${formatTime(person.inviteExpiresAt)}` : 'Needs a new invite link';
  }
  return person.lastLoginAt ? `Last signed in ${formatTime(person.lastLoginAt)}` : 'Never signed in';
}

export default function AdminStaff({ currentUser, notify, onError }) {
  const [staff, setStaff] = useState([]);
  const [loading, setLoading] = useState(true);
  const [form, setForm] = useState(EMPTY_FORM);
  const [saving, setSaving] = useState(false);
  const [invite, setInvite] = useState(null); // { name, link }: shown once, the API cannot return it again
  const [confirmId, setConfirmId] = useState(null);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const list = await getStaff();
        if (!cancelled) setStaff(list);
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

  const update = (field, value) => setForm((f) => ({ ...f, [field]: value }));
  const replace = (person) => setStaff((list) => list.map((x) => (x.id === person.id ? person : x)));
  const showInvite = (result) => setInvite({ name: result.staff.displayName, link: inviteLink(result.inviteToken) });

  const submit = async (e) => {
    e.preventDefault();
    setSaving(true);
    try {
      const result = await inviteStaff(form);
      setStaff((list) => [...list, result.staff]);
      showInvite(result);
      setForm(EMPTY_FORM);
    } catch (err) {
      onError(err);
    } finally {
      setSaving(false);
    }
  };

  const copyLink = async () => {
    try {
      await navigator.clipboard.writeText(invite.link);
      notify('Invite link copied.');
    } catch {
      notify('Could not copy. Select the link and copy it yourself.', true);
    }
  };

  const renew = async (person) => {
    try {
      const result = await renewStaffInvite(person.id);
      replace(result.staff);
      showInvite(result);
    } catch (err) {
      onError(err);
    }
  };

  const changeRole = async (person, role) => {
    try {
      const updated = await setStaffRole(person.id, role);
      replace(updated);
      notify(`${updated.displayName} is now ${roleLabel(updated.role)}.`);
    } catch (err) {
      onError(err);
    }
  };

  const setActive = async (person, isActive) => {
    try {
      const updated = await setStaffActive(person.id, isActive);
      replace(updated);
      setInvite(null);
      notify(isActive ? `${updated.displayName} is active again.` : `${updated.displayName} can no longer sign in.`);
    } catch (err) {
      onError(err);
    } finally {
      setConfirmId(null);
    }
  };

  return (
    <div className="grid gap-8 lg:grid-cols-[minmax(0,380px)_1fr]">
      {/* ── Invite form ─────────────────────────────────────────────── */}
      <form onSubmit={submit} className="bg-white border border-[#E7E2D8] p-5 sm:p-6 space-y-4 h-fit">
        <div>
          <p className="text-[10px] font-semibold uppercase tracking-[0.3em] text-[#9B7B4F]">New staff member</p>
          <h2 className="font-serif text-xl mt-1">Invite someone</h2>
        </div>
        <label className="block">
          <span className={labelClass}>Name</span>
          <input className={inputClass} value={form.displayName} onChange={(e) => update('displayName', e.target.value)} />
        </label>
        <label className="block">
          <span className={labelClass}>Email</span>
          <input type="email" className={inputClass} value={form.email} onChange={(e) => update('email', e.target.value)} />
        </label>
        <fieldset className="space-y-2">
          <legend className={labelClass}>Role</legend>
          {ROLES.map((r) => (
            <label
              key={r.value}
              className={`flex items-start gap-3 border p-3 cursor-pointer ${
                form.role === r.value ? 'border-[#C8A97E] bg-[#FAF9F6]' : 'border-[#E7E2D8]'
              }`}
            >
              <input type="radio" name="role" checked={form.role === r.value} onChange={() => update('role', r.value)} className="mt-0.5 accent-[#9B7B4F]" />
              <span>
                <span className="block text-sm font-semibold">{r.label}</span>
                <span className="block text-xs text-stone-500">{r.description}</span>
              </span>
            </label>
          ))}
        </fieldset>
        <button
          type="submit"
          disabled={saving}
          className="w-full flex items-center justify-center gap-2 bg-[#141414] text-white text-xs font-semibold uppercase tracking-[0.2em] py-3 hover:bg-[#9B7B4F] transition-colors disabled:opacity-60"
        >
          <UserPlus className="w-4 h-4" /> {saving ? 'Creating…' : 'Create invite link'}
        </button>
      </form>

      {/* ── Staff list ──────────────────────────────────────────────── */}
      <section className="space-y-4 min-w-0">
        <div className="flex items-baseline justify-between">
          <h2 className="font-serif text-xl">Staff</h2>
          <span className="text-xs text-stone-500">{staff.filter((p) => p.status === 'Active').length} active</span>
        </div>

        {invite && (
          <div className="bg-white border border-[#C8A97E] p-4 space-y-3">
            <p className="text-sm">
              Send this link to <strong>{invite.name}</strong>. It works once, for 3 days, and is not shown again.
            </p>
            <div className="flex flex-col sm:flex-row gap-2">
              <input
                readOnly
                aria-label="Invite link"
                value={invite.link}
                onFocus={(e) => e.target.select()}
                className={`${inputClass} text-xs text-stone-600`}
              />
              <button type="button" onClick={copyLink} className="flex items-center justify-center gap-1.5 bg-[#141414] text-white px-4 py-2.5 text-[11px] font-semibold hover:bg-[#9B7B4F]">
                <Copy className="w-3.5 h-3.5" /> Copy
              </button>
            </div>
          </div>
        )}

        {loading && <p className="text-sm text-stone-500">Loading staff…</p>}
        <ul className="space-y-3">
          {staff.map((p) => {
            const isSelf = p.id === currentUser.id;
            return (
              <li key={p.id} className="bg-white border border-[#E7E2D8] p-4 flex flex-col sm:flex-row sm:items-center gap-4">
                <div className="flex-1 min-w-0 space-y-1">
                  <div className="flex flex-wrap items-center gap-2">
                    <h3 className="font-serif text-lg leading-tight break-words min-w-0">{p.displayName}</h3>
                    <span className={`text-[10px] font-semibold uppercase tracking-[0.2em] px-2 py-0.5 ${STATUS_STYLES[p.status] || ''}`}>
                      {p.status}
                    </span>
                  </div>
                  <p className="text-xs text-stone-600 break-all">{p.email}</p>
                  <p className="text-[11px] text-stone-500">{activity(p)}</p>
                </div>
                {isSelf ? (
                  <p className="text-xs text-stone-500 shrink-0">{roleLabel(p.role)} · You</p>
                ) : (
                  <div className="flex flex-wrap items-center gap-2 shrink-0">
                    {p.status !== 'Deactivated' && (
                      <select
                        aria-label={`Role of ${p.displayName}`}
                        value={p.role}
                        onChange={(e) => changeRole(p, e.target.value)}
                        className="border border-[#E7E2D8] bg-white px-2 py-2 text-xs outline-none focus:border-[#C8A97E]"
                      >
                        {ROLES.map((r) => <option key={r.value} value={r.value}>{r.label}</option>)}
                      </select>
                    )}
                    {p.status === 'Invited' && (
                      <button type="button" onClick={() => renew(p)} className={`${buttonClass} flex items-center gap-1.5`}>
                        <Link2 className="w-3.5 h-3.5" /> New link
                      </button>
                    )}
                    {p.status === 'Deactivated' ? (
                      <button type="button" onClick={() => setActive(p, true)} className={buttonClass}>Reactivate</button>
                    ) : confirmId === p.id ? (
                      <>
                        <button type="button" onClick={() => setActive(p, false)} className="bg-red-700 text-white px-3 py-2 text-[11px] font-semibold">
                          Deactivate
                        </button>
                        <button type="button" onClick={() => setConfirmId(null)} className="px-2 py-2 text-[11px] text-stone-500">Cancel</button>
                      </>
                    ) : (
                      <button type="button" onClick={() => setConfirmId(p.id)} className={buttonClass}>Deactivate…</button>
                    )}
                  </div>
                )}
              </li>
            );
          })}
        </ul>
      </section>
    </div>
  );
}
