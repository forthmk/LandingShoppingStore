import { apiRequest } from './api';
import { getVisitorToken } from './visitor';

/** Returns the saved product ids, e.g. ['aur-w-01'] */
export const getWishlist = () => apiRequest(`/wishlist/${getVisitorToken()}`);

/** Adds or removes a product; returns the updated list of product ids. */
export const toggleWishlistItem = (productId) =>
  apiRequest(`/wishlist/${getVisitorToken()}/toggle/${encodeURIComponent(productId)}`, { method: 'POST' });
