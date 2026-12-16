namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// Store pricing rules, the same ones the storefront shows:
    /// promo % off the subtotal, free standard shipping from $150 (else $14),
    /// express always $22, and 8% estimated tax on the discounted subtotal.
    /// </summary>
    public static class Pricing
    {
        public const decimal FreeShippingThreshold = 150m;
        public const decimal StandardShipping = 14m;
        public const decimal ExpressShipping = 22m;
        public const decimal TaxRate = 0.08m;

        public static decimal Round(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

        public static decimal Discount(decimal subtotal, decimal? rate) =>
            rate is null or <= 0 ? 0m : Round(subtotal * rate.Value);

        public static decimal Shipping(decimal netSubtotal, string deliverySpeed)
        {
            if (netSubtotal <= 0) return 0m;
            if (deliverySpeed == Models.DeliverySpeeds.Express) return ExpressShipping;
            return netSubtotal >= FreeShippingThreshold ? 0m : StandardShipping;
        }

        public static decimal Tax(decimal netSubtotal) => Round(netSubtotal * TaxRate);
    }
}
