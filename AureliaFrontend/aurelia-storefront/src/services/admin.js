import { apiRequest } from './api';

// Admin endpoints need the X-Admin-Key header (Admin:ApiKey on the server).
// The key is kept for this browser tab only.
const KEY_STORAGE = 'aurelia.adminKey';

export const getAdminKey = () => sessionStorage.getItem(KEY_STORAGE) || '';
export const setAdminKey = (key) => sessionStorage.setItem(KEY_STORAGE, key);
export const clearAdminKey = () => sessionStorage.removeItem(KEY_STORAGE);

const adminRequest = (path, options = {}) =>
  apiRequest(`/admin${path}`, { ...options, headers: { 'X-Admin-Key': getAdminKey() } });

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
  return adminRequest(`/product/getAll${qs ? `?${qs}` : ''}`);
}

export const createProduct = (product) => adminRequest('/product', { method: 'POST', body: product });
export const deleteProduct = (code) => adminRequest(`/product/${encodeURIComponent(code)}`, { method: 'DELETE' });

// ── Discounts ────────────────────────────────────────────────────────────────
export const getDiscounts = () => adminRequest('/discount/getAll');
export const createDiscount = (discount) => adminRequest('/discount', { method: 'POST', body: discount });
export const setDiscountActive = (id, isActive) =>
  adminRequest(`/discount/${id}/active`, { method: 'PUT', body: { isActive } });
export const deleteDiscount = (id) => adminRequest(`/discount/${id}`, { method: 'DELETE' });
