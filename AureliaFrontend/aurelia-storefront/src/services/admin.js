import { ApiError, apiRequest } from './api';

// Admin sign-in. The token is kept for this browser tab only and sent as a Bearer token.
// Shoppers never sign in.

// What each role is called and may open. The API enforces the same rules (Roles in Models/Accounts.cs);
// this only hides what would be refused.
export const ROLES = [
  { value: 'Owner', label: 'Owner', description: 'Everything, including staff accounts and activity' },
  { value: 'ProductManager', label: 'Product Manager', description: 'Add and delete products, and update orders' },
  { value: 'Marketing', label: 'Marketing', description: 'Create, pause and delete discounts' }
];
const ALLOWED = {
  viewProducts: ['Owner', 'ProductManager', 'Marketing'],
  manageProducts: ['Owner', 'ProductManager'],
  manageDiscounts: ['Owner', 'Marketing'],
  manageOrders: ['Owner', 'ProductManager'],
  manageStaff: ['Owner'],
  viewAudit: ['Owner']
};
export const canUse = (user, permission) => ALLOWED[permission].includes(user?.role);
export const roleLabel = (role) => ROLES.find((r) => r.value === role)?.label ?? role;

const SESSION_STORAGE = 'aurelia.adminSession';

export function getAdminSession() {
  try {
    const session = JSON.parse(sessionStorage.getItem(SESSION_STORAGE) || 'null');
    if (!session?.token || new Date(session.expiresAt) <= new Date()) return null;
    return session;
  } catch {
    return null;
  }
}

export const clearAdminSession = () => sessionStorage.removeItem(SESSION_STORAGE);

/** API times are UTC, sometimes without a zone suffix. Shown in the reader's own time zone. */
export const formatTime = (iso) =>
  new Date(iso.endsWith('Z') ? iso : `${iso}Z`).toLocaleString(undefined, { dateStyle: 'medium', timeStyle: 'short' });

function saveSession({ token, expiresAt, user }) {
  const session = { token, expiresAt, user };
  sessionStorage.setItem(SESSION_STORAGE, JSON.stringify(session));
  return session;
}

export const loginAdmin = async (email, password) =>
  saveSession(await apiRequest('/auth/login', { method: 'POST', body: { email, password } }));

// ── Invites (opened from the link an owner shares) ───────────────────────────
export const inviteLink = (token) => `${window.location.origin}${window.location.pathname}#/admin/invite/${token}`;
export const getInvite = (token) => apiRequest('/auth/invite/lookup', { method: 'POST', body: { token } });
export const acceptInvite = async (token, password) =>
  saveSession(await apiRequest('/auth/invite/accept', { method: 'POST', body: { token, password } }));

function adminRequest(path, options = {}) {
  const session = getAdminSession();
  if (!session) return Promise.reject(new ApiError('Please sign in to the admin.', 401));
  return apiRequest(path, { ...options, headers: { Authorization: `Bearer ${session.token}` } });
}

/** Confirms the stored sign-in is still valid, and picks up a role changed since signing in. */
export async function refreshAdminSession() {
  const user = await adminRequest('/auth/me');
  return saveSession({ ...getAdminSession(), user });
}

// ── Lookups (public) ─────────────────────────────────────────────────────────
export const getDepartments = () => apiRequest('/product/departments');
export const getCategories = () => apiRequest('/product/categories');

// ── Activity (owners only) ───────────────────────────────────────────────────
/** `fromDay` and `toDay` are yyyy-mm-dd in the reader's time zone, both included. */
export function getAuditPage({ area, search, fromDay, toDay, page }) {
  const params = new URLSearchParams({ page });
  if (area) params.set('area', area);
  if (search) params.set('search', search);
  if (fromDay) params.set('from', new Date(`${fromDay}T00:00:00`).toISOString());
  if (toDay) {
    const before = new Date(`${toDay}T00:00:00`);
    before.setDate(before.getDate() + 1);
    params.set('before', before.toISOString());
  }
  return adminRequest(`/admin/audit/getAll?${params}`);
}

// ── Products ─────────────────────────────────────────────────────────────────
export function getAdminProducts(filters = {}) {
  const params = new URLSearchParams();
  Object.entries(filters).forEach(([key, value]) => {
    if (value) params.set(key, value);
  });
  const qs = params.toString();
  return adminRequest(`/admin/product/getAll${qs ? `?${qs}` : ''}`);
}

export const createProduct = (product) => adminRequest('/admin/product', { method: 'POST', body: product });
export const deleteProduct = (code) => adminRequest(`/admin/product/${encodeURIComponent(code)}`, { method: 'DELETE' });

// ── Discounts ────────────────────────────────────────────────────────────────
export const getDiscounts = () => adminRequest('/admin/discount/getAll');
export const createDiscount = (discount) => adminRequest('/admin/discount', { method: 'POST', body: discount });
export const setDiscountActive = (id, isActive) =>
  adminRequest(`/admin/discount/${id}/active`, { method: 'PUT', body: { isActive } });
export const deleteDiscount = (id) => adminRequest(`/admin/discount/${id}`, { method: 'DELETE' });

// ── Orders ───────────────────────────────────────────────────────────────────
export function getOrdersPage({ status, search, page }) {
  const params = new URLSearchParams({ page });
  if (status) params.set('status', status);
  if (search) params.set('search', search);
  return adminRequest(`/admin/order/getAll?${params}`);
}
/** Emails the shopper too. Answers { order, emailSent }. */
export const setOrderStatus = (orderNumber, status) =>
  adminRequest(`/admin/order/${encodeURIComponent(orderNumber)}/status`, { method: 'PUT', body: { status } });

/** Asks PayPal again about a payment that is still Confirming. Answers { order, emailSent }. */
export const checkOrderPayment = (orderNumber) =>
  adminRequest(`/admin/order/${encodeURIComponent(orderNumber)}/checkPayment`, { method: 'POST' });

// ── Staff (owners only) ──────────────────────────────────────────────────────
export const getStaff = () => adminRequest('/admin/staff/getAll');
export const inviteStaff = (person) => adminRequest('/admin/staff/invite', { method: 'POST', body: person });
export const renewStaffInvite = (id) => adminRequest(`/admin/staff/${id}/invite`, { method: 'POST' });
export const setStaffRole = (id, role) => adminRequest(`/admin/staff/${id}/role`, { method: 'PUT', body: { role } });
export const setStaffActive = (id, isActive) =>
  adminRequest(`/admin/staff/${id}/active`, { method: 'PUT', body: { isActive } });
