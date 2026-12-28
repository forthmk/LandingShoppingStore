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

    /// <summary>How the shopper chose to pay. PayPal processes the online methods.</summary>
    public static class PaymentMethods
    {
        public const string Card = "card";
        public const string PayPal = "paypal";
        public const string CashOnDelivery = "cod";
        public static readonly string[] Online = { PayPal, Card };
    }

    /// <summary>Whether the money arrived. Separate from <see cref="OrderStatuses"/>, which is about delivery.</summary>
    public static class PaymentStatuses
    {
        /// <summary>The shopper has not paid. Hidden from staff and shoppers, and deleted after a few days.</summary>
        public const string Unpaid = "Unpaid";
        /// <summary>PayPal was asked for the money and has not confirmed it yet.</summary>
        public const string Confirming = "Confirming";
        public const string Paid = "Paid";
        /// <summary>PayPal did not take, or did not keep, the money for a placed order.</summary>
        public const string Failed = "Failed";
        /// <summary>Cash on Delivery: the shopper pays the courier.</summary>
        public const string DueOnDelivery = "Due on delivery";
        /// <summary>Orders placed before the store took payments.</summary>
        public const string NotCollected = "Not collected";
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

        // Payment. Only a display label is kept (such as brand + last 4 digits) and PayPal's ids.
        // Full card numbers and CVCs are never sent to or stored by the API.
        public string PaymentMethod { get; set; } = PaymentMethods.Card;
        public string PaymentLabel { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = PaymentStatuses.Unpaid;
        public string? PayPalOrderId { get; set; }
        /// <summary>PayPal's transaction id, used to find or refund the payment in the PayPal dashboard.</summary>
        public string? PayPalCaptureId { get; set; }
        public DateTime? PaidAt { get; set; }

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
