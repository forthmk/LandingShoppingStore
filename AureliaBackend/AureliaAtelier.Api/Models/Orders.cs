namespace AureliaAtelier.Api.Models
{
    public static class DeliverySpeeds
    {
        public const string Standard = "standard";
        public const string Express = "express";
    }

    /// <summary>Where an order is, as shown to staff and shoppers. New orders are Pending.</summary>
    public static class OrderStatuses
    {
        public const string Pending = "Pending";
        public const string ForDelivery = "For Delivery";
        public static readonly string[] Values = { Pending, ForDelivery };
    }

    public static class PaymentMethods
    {
        public const string Card = "card";
        public const string ApplePay = "applepay";
        public const string GCash = "gcash";
        public const string Klarna = "klarna";
        public static readonly string[] All = { Card, ApplePay, GCash, Klarna };
    }

    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;   // AUR-123456
        public Guid? CartToken { get; set; }

        // Shipping
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string DeliverySpeed { get; set; } = DeliverySpeeds.Standard;
        public string DeliveryLabel { get; set; } = string.Empty;

        // Payment. Only a display label is kept (brand + last 4 digits / wallet number).
        // Full card numbers and CVCs are never sent to or stored by the API.
        public string PaymentMethod { get; set; } = PaymentMethods.Card;
        public string PaymentLabel { get; set; } = string.Empty;

        // Totals
        public string? PromoCode { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Tax { get; set; }
        public decimal GrandTotal { get; set; }

        public string Status { get; set; } = OrderStatuses.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    /// <summary>Snapshot of what was bought, so later catalog edits do not change past orders.</summary>
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }
}
