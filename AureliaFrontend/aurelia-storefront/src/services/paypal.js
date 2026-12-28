import { loadCoreSdkScript } from '@paypal/paypal-js/sdk-v6';
import { getPayPalConfig } from './order';

/**
 * Loads PayPal's JavaScript SDK (v6) with the store's account. Card details are typed into PayPal's own form,
 * so they never pass through this site. Answers null when the store has no PayPal account set up.
 */
export async function loadPayPal() {
  const config = await getPayPalConfig();
  if (!config.isAvailable) return null;

  const paypal = await loadCoreSdkScript({ environment: config.isLive ? 'production' : 'sandbox' });
  const sdk = await paypal.createInstance({
    clientId: config.clientId,
    components: ['paypal-payments', 'paypal-guest-payments'],
    pageType: 'checkout'
  });
  const methods = await sdk.findEligibleMethods({ currencyCode: config.currency });
  return { sdk, hasPayPal: methods.isEligible('paypal') };
}
