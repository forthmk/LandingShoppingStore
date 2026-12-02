import { apiRequest } from './api';
import { getVisitorToken } from './visitor';

const base = () => `/cart/${getVisitorToken()}`;

export const getCart = () => apiRequest(base());

export const addCartItem = (productId, size, colorName, quantity = 1) =>
  apiRequest(`${base()}/items`, { method: 'POST', body: { productId, size, colorName, quantity } });

/** quantity 0 removes the line */
export const updateCartItem = (cartItemId, quantity) =>
  apiRequest(`${base()}/items/${cartItemId}`, { method: 'PUT', body: { quantity } });

export const removeCartItem = (cartItemId) =>
  apiRequest(`${base()}/items/${cartItemId}`, { method: 'DELETE' });

export const applyPromo = (code) => apiRequest(`${base()}/promo`, { method: 'POST', body: { code } });

export const removePromo = () => apiRequest(`${base()}/promo`, { method: 'DELETE' });

/**
 * Turns the API cart into the shape the UI already uses:
 * { cartItemId, product, size, color, quantity }
 */
export function toUiCart(cartDto, productsById) {
  if (!cartDto) return [];
  return cartDto.items
    .map((item) => ({
      cartItemId: item.cartItemId,
      product: productsById[item.productId],
      size: item.size,
      color: item.color,
      quantity: item.quantity
    }))
    .filter((item) => item.product);
}

export const toUiPromo = (cartDto) =>
  cartDto?.promo ? { code: cartDto.promo.code, rate: cartDto.promo.rate } : null;
