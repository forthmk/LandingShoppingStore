import { ApiError, apiRequest } from './api';

// Admin sign-in. The token is kept for this browser tab only and sent as a Bearer token.
// Shoppers never sign in.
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

export async function loginAdmin(email, password) {
  const result = await apiRequest('/auth/login', { method: 'POST', body: { email, password } });
  const session = { token: result.token, expiresAt: result.expiresAt, user: result.user };
  sessionStorage.setItem(SESSION_STORAGE, JSON.stringify(session));
  return session;
}

function adminRequest(path, options = {}) {
  const session = getAdminSession();
  if (!session) return Promise.reject(new ApiError('Please sign in to the admin.', 401));
  return apiRequest(path, { ...options, headers: { Authorization: `Bearer ${session.token}` } });
}

/** Confirms the stored sign-in is still valid on the server. */
export const getCurrentAdmin = () => adminRequest('/auth/me');

// ── Lookups (public) ─────────────────────────────────────────────────────────
export const getDepartments = () => apiRequest('/product/departments');
export const getCategories = () => apiRequest('/product/categories');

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
