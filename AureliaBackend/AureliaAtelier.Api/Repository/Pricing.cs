namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// Store pricing rules, the same ones the storefront shows:
    /// promo % off the subtotal, free standard shipping from $150 (else $14),
    /// express always $22, and 8% estimated tax on the discounted subtotal.
    /// </summary>
    public static class Pricing
    {
        public const string Currency = "USD";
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

        // ── Admin sale discounts ────────────────────────────────────────────
        public const decimal MinDiscountRate = 0.01m;
        public const decimal MaxDiscountRate = 0.90m;

        public static bool AppliesTo(Models.Discount d, Models.Product p) => d.Scope switch
        {
            Models.DiscountScopes.All => true,
            Models.DiscountScopes.Department => d.DepartmentId == p.DepartmentId,
            Models.DiscountScopes.Category => d.CategoryId == p.CategoryId,
            Models.DiscountScopes.Product => d.ProductId == p.Id,
            _ => false
        };

        /// <summary>The best live discount for the product, or null. <paramref name="live"/> must already be filtered to live discounts.</summary>
        public static Models.Discount? BestDiscount(Models.Product p, IEnumerable<Models.Discount> live) =>
            live.Where(d => AppliesTo(d, p))
                .OrderByDescending(d => d.Rate).ThenBy(d => d.Id)
                .FirstOrDefault();

        public static decimal SalePrice(decimal price, decimal? rate) =>
            rate is null or <= 0 ? price : Round(price * (1 - rate.Value));
    }
}
