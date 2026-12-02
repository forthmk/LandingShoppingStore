namespace AureliaAtelier.Api.Models
{
    /// <summary>
    /// A guest shopping bag. The storefront keeps a random token in localStorage
    /// and sends it with every cart call, so no login is needed.
    /// </summary>
    public class Cart
    {
        public int Id { get; set; }
        public Guid CartToken { get; set; }
        public int? PromoCodeId { get; set; }
        public PromoCode? PromoCode { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }

    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public Cart? Cart { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int ProductColorId { get; set; }
        public ProductColor? ProductColor { get; set; }
        public int ProductSizeId { get; set; }
        public ProductSize? ProductSize { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }

    public class WishlistItem
    {
        public int Id { get; set; }
        /// <summary>Same guest token the storefront uses for its cart.</summary>
        public Guid VisitorToken { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class PromoCode
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        /// <summary>0.15 = 15% off the subtotal.</summary>
        public decimal DiscountRate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidUntil { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
