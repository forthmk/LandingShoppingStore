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

/** Places the current bag as a Cash on Delivery order and answers it. Safe to repeat. */
export const placeCashOnDelivery = ({ shippingInfo, deliverySpeed, expectedTotal }) =>
  apiRequest('/order/cashOnDelivery', {
    method: 'POST',
    body: { cartToken: getVisitorToken(), shippingInfo, deliverySpeed, expectedTotal }
  });

export const getOrder = (orderNumber, email) =>
  apiRequest(`/order/${encodeURIComponent(orderNumber)}?email=${encodeURIComponent(email)}`);
