import { apiRequest } from './api';
import { getVisitorToken } from './visitor';

/** { isAvailable, clientId, isLive, currency } */
export const getPayPalConfig = () => apiRequest('/order/paypal/config');

/**
 * Starts the payment for the current bag. The API calculates the total itself.
 * paymentMethod is 'paypal' or 'card'.
 * expectedTotal is what the shopper sees: the API refuses (409) if prices have changed since. Answers { payPalOrderId }.
 */
export const startPayment = ({ shippingInfo, deliverySpeed, paymentMethod, expectedTotal }) =>
  apiRequest('/order/paypal', {
    method: 'POST',
    body: { cartToken: getVisitorToken(), shippingInfo, deliverySpeed, paymentMethod, expectedTotal }
  });

/** Takes the payment the shopper approved and answers the placed order. Safe to repeat. */
export const capturePayment = (payPalOrderId) =>
  apiRequest(`/order/paypal/${encodeURIComponent(payPalOrderId)}/capture`, {
    method: 'POST',
    body: { cartToken: getVisitorToken() }
  });

export const getOrder = (orderNumber, email) =>
  apiRequest(`/order/${encodeURIComponent(orderNumber)}?email=${encodeURIComponent(email)}`);
