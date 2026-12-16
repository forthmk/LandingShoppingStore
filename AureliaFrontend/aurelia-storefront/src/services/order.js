import { apiRequest } from './api';
import { getVisitorToken } from './visitor';

/**
 * Places the order for the current bag. The API recalculates every total itself.
 * Card payments send only the brand and the last 4 digits: never the full number or CVC.
 */
export const checkout = ({ shippingInfo, deliverySpeed, paymentMethod, cardBrand, cardLast4, walletHandle }) =>
  apiRequest('/order/checkout', {
    method: 'POST',
    body: {
      cartToken: getVisitorToken(),
      shippingInfo,
      deliverySpeed,
      paymentMethod,
      cardBrand,
      cardLast4,
      walletHandle
    }
  });

export const getOrder = (orderNumber, email) =>
  apiRequest(`/order/${encodeURIComponent(orderNumber)}?email=${encodeURIComponent(email)}`);
