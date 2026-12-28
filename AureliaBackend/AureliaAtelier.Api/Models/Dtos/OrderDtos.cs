namespace AureliaAtelier.Api.Models.Dtos
{
    public class ShippingInfoDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = "United States";
    }

    public class CheckoutRequest
    {
        public Guid CartToken { get; set; }
        public ShippingInfoDto ShippingInfo { get; set; } = new();
        public string DeliverySpeed { get; set; } = DeliverySpeeds.Standard;
        /// <summary>paypal | card. Ignored for Cash on Delivery, which has its own endpoint. Card details are typed into PayPal's own form and never reach this API.</summary>
        public string PaymentMethod { get; set; } = PaymentMethods.PayPal;
        /// <summary>The total the shopper was shown. Only compared with the server's total, never charged.</summary>
        public decimal? ExpectedTotal { get; set; }
    }

    /// <summary>What the storefront needs to load PayPal's buttons. The client id is public; the secret is never sent.</summary>
    public class PayPalConfigDto
    {
        public bool IsAvailable { get; set; }
        public string ClientId { get; set; } = string.Empty;
        public bool IsLive { get; set; }
        public string Currency { get; set; } = string.Empty;
    }

    public class PayPalOrderDto
    {
        public string PayPalOrderId { get; set; } = string.Empty;
    }

    public class CapturePayPalOrderRequest
    {
        /// <summary>Must be the bag the payment was started from, so a PayPal order id alone cannot be used to read an order.</summary>
        public Guid CartToken { get; set; }
    }

    public class OrderItemDto
    {
        public string ProductId { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class OrderDto
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public ShippingInfoDto ShippingInfo { get; set; } = new();
        public string DeliverySpeed { get; set; } = string.Empty;
        public string DeliveryLabel { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentLabel { get; set; } = string.Empty;
        /// <summary>Paid | Confirming | Failed | Due on delivery | Not collected.</summary>
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
        public string? PromoCode { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal EstimatedTax { get; set; }
        public decimal GrandTotal { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        /// <summary>Set only on the response that placed the order or confirmed its payment: whether the confirmation email was accepted for delivery.</summary>
        public bool? ConfirmationEmailSent { get; set; }
    }

    public class OrderQuery
    {
        /// <summary>Pending | For Delivery. Empty = both.</summary>
        public string? Status { get; set; }
        /// <summary>Matches the order number, the shopper's name or their email.</summary>
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
    }

    public class OrderPageDto
    {
        public List<OrderDto> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
    }

    public class SetOrderStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }

    public class OrderStatusResultDto
    {
        public OrderDto Order { get; set; } = new();
        /// <summary>Whether the shopper's email was accepted for delivery. The status is saved either way.</summary>
        public bool EmailSent { get; set; }
    }
}
