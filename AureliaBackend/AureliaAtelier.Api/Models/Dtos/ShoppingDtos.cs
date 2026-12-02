namespace AureliaAtelier.Api.Models.Dtos
{
    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public string ProductId { get; set; } = string.Empty;   // product code
        public string Size { get; set; } = string.Empty;
        public ColorDto Color { get; set; } = new();
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class AppliedPromoDto
    {
        public string Code { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class CartDto
    {
        public Guid CartToken { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public AppliedPromoDto? Promo { get; set; }
        public int TotalItems { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetSubtotal { get; set; }
    }

    public class AddCartItemRequest
    {
        public string ProductId { get; set; } = string.Empty;   // product code
        public string Size { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartItemRequest
    {
        /// <summary>New quantity. 0 removes the line.</summary>
        public int Quantity { get; set; }
    }

    public class PromoRequest
    {
        public string Code { get; set; } = string.Empty;
    }
}
