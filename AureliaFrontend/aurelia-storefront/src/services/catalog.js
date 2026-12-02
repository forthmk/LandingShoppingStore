import { apiRequest } from './api';

/** All active products. Optional filters: { department, category, search, sort }. */
export function getProducts(filters = {}) {
  const params = new URLSearchParams();
  Object.entries(filters).forEach(([key, value]) => {
    if (value) params.set(key, value);
  });
  const qs = params.toString();
  return apiRequest(`/product/getAll${qs ? `?${qs}` : ''}`);
}

export const getBestSellers = (department) =>
  apiRequest(`/product/bestSellers${department && department !== 'All' ? `?department=${encodeURIComponent(department)}` : ''}`);

export const getProduct = (code) => apiRequest(`/product/getById/${encodeURIComponent(code)}`);
