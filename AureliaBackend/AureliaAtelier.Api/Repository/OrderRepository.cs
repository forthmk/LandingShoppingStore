using System.Security.Cryptography;
using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface IOrderRepository
    {
        PayPalConfigDto GetPayPalConfig();
        /// <summary>Saves the guest cart as an unpaid order and starts its payment. The cart keeps its items until the shopper pays.</summary>
        Task<PayPalOrderDto> StartPaymentAsync(CheckoutRequest request);
        /// <summary>Takes the payment the shopper approved, empties the cart and emails the confirmation. Safe to repeat.</summary>
        Task<OrderDto> CapturePaymentAsync(string payPalOrderId, Guid cartToken);
        /// <summary>Places the guest cart as a Cash on Delivery order, empties the cart and emails the confirmation. Safe to repeat.</summary>
        Task<OrderDto> PlaceCashOnDeliveryAsync(CheckoutRequest request);
        /// <summary>Finds an order. The email must match, so order numbers alone cannot be used to read other people's orders.</summary>
        Task<OrderDto?> GetByNumberAsync(string orderNumber, string email);
        /// <summary>Staff only: orders, newest first.</summary>
        Task<OrderPageDto> GetPageAsync(OrderQuery query);
        /// <summary>Staff only: changes the status and emails the shopper about it.</summary>
        Task<OrderStatusResultDto> SetStatusAsync(string orderNumber, string status);
        /// <summary>Staff only: asks PayPal again about a payment that is still Confirming.</summary>
        Task<OrderStatusResultDto> CheckPaymentAsync(string orderNumber);
    }

    public class OrderRepository : IOrderRepository
    {
        public const int PageSize = 25;
        private static readonly TimeSpan KeepUnpaidOrders = TimeSpan.FromDays(3);
        private static readonly TimeSpan RepeatWindow = TimeSpan.FromMinutes(10);

        private readonly AppDbContext _db;
        private readonly ICartRepository _carts;
        private readonly IDiscountRepository _discounts;
        private readonly IOrderEmailSender _emails;
        private readonly IAuditRepository _audit;
        private readonly IPayPalClient _payPal;
        private readonly PayPalSettings _payPalSettings;
        private readonly ILogger<OrderRepository> _logger;
        public OrderRepository(AppDbContext db, ICartRepository carts, IDiscountRepository discounts,
            IOrderEmailSender emails, IAuditRepository audit, IPayPalClient payPal, PayPalSettings payPalSettings,
            ILogger<OrderRepository> logger)
        {
            _db = db; _carts = carts; _discounts = discounts; _emails = emails; _audit = audit;
            _payPal = payPal; _payPalSettings = payPalSettings; _logger = logger;
        }

        // ── CHECKOUT ────────────────────────────────────────────────────────
        public PayPalConfigDto GetPayPalConfig() => new()
        {
            IsAvailable = _payPalSettings.IsConfigured,
            ClientId = _payPalSettings.ClientId,
            IsLive = _payPalSettings.IsLive,
            Currency = Pricing.Currency
        };

        public async Task<PayPalOrderDto> StartPaymentAsync(CheckoutRequest r)
        {
            ValidateShipping(r.ShippingInfo);
            if (!PaymentMethods.Online.Contains(r.PaymentMethod)) throw new StoreException("Choose PayPal or card.");

            var cart = await _carts.LoadForCheckoutAsync(r.CartToken);
            if (cart == null || cart.Items.Count == 0)
                throw new StoreException("Your bag is empty.");

            var order = await NewOrderAsync(r, cart, r.PaymentMethod, PaymentStatuses.Unpaid);
            order.PayPalOrderId = await _payPal.CreateOrderAsync(order.OrderNumber, order.GrandTotal);
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // Checkouts nobody paid for hold a name and address, so they are not kept.
            var cutoff = DateTime.UtcNow - KeepUnpaidOrders;
            await _db.Orders.Where(o => o.PaymentStatus == PaymentStatuses.Unpaid && o.CreatedAt < cutoff).ExecuteDeleteAsync();

            return new PayPalOrderDto { PayPalOrderId = order.PayPalOrderId };
        }

        public async Task<OrderDto> PlaceCashOnDeliveryAsync(CheckoutRequest r)
        {
            ValidateShipping(r.ShippingInfo);

            var orderId = await _db.InTransactionAsync(async () =>
            {
                var cart = await _carts.LoadForCheckoutAsync(r.CartToken);
                if (cart == null || cart.Items.Count == 0) return (int?)null;
                var order = await NewOrderAsync(r, cart, PaymentMethods.CashOnDelivery, PaymentStatuses.DueOnDelivery);

                // Emptying the bag first makes one winner when the same bag is sent twice, so it becomes one order.
                var emptied = await EmptyCartAsync(r.CartToken);
                if (emptied == 0) return null;
                if (emptied != cart.Items.Count) throw new StoreException("Your bag has changed. Please check it and order again.", 409);

                // A PayPal payment started from this bag can no longer be approved, so the shopper cannot pay twice.
                await _db.Orders.Where(o => o.CartToken == r.CartToken && o.PaymentStatus == PaymentStatuses.Unpaid).ExecuteDeleteAsync();

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();
                return order.Id;
            });
            if (orderId == null) return await FindRepeatedOrderAsync(r) ?? throw new StoreException("Your bag is empty.");

            var dto = ToDto(await OrdersWithItems().FirstAsync(o => o.Id == orderId));
            dto.ConfirmationEmailSent = await _emails.SendConfirmationAsync(dto);
            return dto;
        }

        /// <summary>The order this bag just became, for a shopper whose first answer was lost on the way.</summary>
        private async Task<OrderDto?> FindRepeatedOrderAsync(CheckoutRequest r)
        {
            var since = DateTime.UtcNow - RepeatWindow;
            var email = r.ShippingInfo.Email.Trim();
            var order = await PlacedOrders().OrderByDescending(o => o.Id).FirstOrDefaultAsync(o =>
                o.CartToken == r.CartToken && o.Email == email && o.CreatedAt >= since
                && o.PaymentMethod == PaymentMethods.CashOnDelivery);
            return order == null ? null : ToDto(order);
        }

        /// <summary>Builds the order for a cart. Nothing is saved here.</summary>
        private async Task<Order> NewOrderAsync(CheckoutRequest r, Cart cart, string paymentMethod, string paymentStatus)
        {
            var speed = r.DeliverySpeed == DeliverySpeeds.Express ? DeliverySpeeds.Express : DeliverySpeeds.Standard;

            // Totals are always recalculated here from catalog prices, never taken from the browser.
            // Unit prices include any live sale discount.
            var summary = CartRepository.ToDto(cart, await _discounts.GetLiveAsync());
            var unitPrices = summary.Items.ToDictionary(x => x.CartItemId, x => x.UnitPrice);
            var shipping = Pricing.Shipping(summary.NetSubtotal, speed);
            var tax = Pricing.Tax(summary.NetSubtotal);

            var order = new Order
            {
                OrderNumber = await NewOrderNumberAsync(),
                CartToken = cart.CartToken,
                FullName = r.ShippingInfo.FullName.Trim(),
                Email = r.ShippingInfo.Email.Trim(),
                Address = r.ShippingInfo.Address.Trim(),
                City = r.ShippingInfo.City.Trim(),
                PostalCode = r.ShippingInfo.PostalCode.Trim(),
                Country = string.IsNullOrWhiteSpace(r.ShippingInfo.Country) ? "United States" : r.ShippingInfo.Country.Trim(),
                DeliverySpeed = speed,
                DeliveryLabel = speed == DeliverySpeeds.Express
                    ? "Priority Express Courier (1–2 Business Days)"
                    : shipping == 0
                        ? "Complimentary Standard Insured (3–4 Business Days)"
                        : "Standard Insured (3–4 Business Days)",
                PaymentMethod = paymentMethod,
                PaymentLabel = PaymentLabel(paymentMethod, null),
                PaymentStatus = paymentStatus,
                PromoCode = summary.Promo?.Code,
                Subtotal = summary.Subtotal,
                DiscountAmount = summary.DiscountAmount,
                ShippingCost = shipping,
                Tax = tax,
                GrandTotal = Pricing.Round(summary.NetSubtotal + shipping + tax),
                Status = OrderStatuses.Pending,
                Items = cart.Items.OrderBy(i => i.Id).Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Sku = i.Product!.Sku,
                    Title = i.Product.Title,
                    ColorName = i.ProductColor!.Name,
                    Size = i.ProductSize!.Label,
                    UnitPrice = unitPrices[i.Id],
                    Quantity = i.Quantity,
                    LineTotal = unitPrices[i.Id] * i.Quantity
                }).ToList()
            };

            // The browser can round half a cent differently. Anything more means a price or promo changed.
            if (r.ExpectedTotal is { } shown && Math.Abs(shown - order.GrandTotal) > 0.02m)
                throw new StoreException($"Prices have changed, and your total is now ${order.GrandTotal:0.00}. Please check it and try again.", 409);

            return order;
        }

        public async Task<OrderDto> CapturePaymentAsync(string payPalOrderId, Guid cartToken)
        {
            var order = await OrdersWithItems().FirstOrDefaultAsync(o => o.PayPalOrderId == payPalOrderId && o.CartToken == cartToken)
                ?? throw new StoreException("This payment has expired. You have not been charged. Please try again.", 404);
            if (order.PaymentStatus is PaymentStatuses.Paid or PaymentStatuses.Failed) return ToDto(order);

            // Saved before asking for the money, so an order that may have been charged is never hidden or deleted.
            var claimed = await _db.Orders.Where(o => o.Id == order.Id && o.PaymentStatus == PaymentStatuses.Unpaid)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.PaymentStatus, PaymentStatuses.Confirming)) == 1;

            PayPalPayment? payment;
            try
            {
                payment = await _payPal.CaptureAsync(payPalOrderId);
                if (PaymentResult(order, payment) == PaymentStatuses.Failed)
                    throw new StoreException("Your payment was declined. You have not been charged. Please try another way to pay.", 402);
            }
            catch (StoreException) when (claimed)
            {
                // Nothing was charged, so this is an unpaid checkout again and the bag still has its items.
                await _db.Orders.Where(o => o.Id == order.Id && o.PaymentStatus == PaymentStatuses.Confirming)
                    .ExecuteUpdateAsync(s => s.SetProperty(o => o.PaymentStatus, PaymentStatuses.Unpaid));
                throw;
            }

            if (claimed) await EmptyCartAsync(cartToken);
            return (await SavePaymentAsync(order, payment)).Order;
        }

        public async Task<OrderDto?> GetByNumberAsync(string orderNumber, string email)
        {
            var cleanEmail = (email ?? string.Empty).Trim();
            if (cleanEmail.Length == 0) return null;
            var o = await PlacedOrders().FirstOrDefaultAsync(x => x.OrderNumber == orderNumber && x.Email == cleanEmail);
            return o == null ? null : ToDto(o);
        }

        // ── STAFF ───────────────────────────────────────────────────────────
        public async Task<OrderPageDto> GetPageAsync(OrderQuery query)
        {
            var q = PlacedOrders();
            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var status = ParseStatus(query.Status);
                q = q.Where(o => o.Status == status);
            }
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                q = q.Where(o => o.OrderNumber.Contains(s) || o.FullName.Contains(s) || o.Email.Contains(s));
            }

            var total = await q.CountAsync();
            var pageCount = Math.Max(1, (total + PageSize - 1) / PageSize);
            var page = Math.Clamp(query.Page, 1, pageCount);
            var list = await q.OrderByDescending(o => o.Id).Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();
            return new OrderPageDto { Items = list.Select(ToDto).ToList(), Total = total, Page = page, PageCount = pageCount };
        }

        public async Task<OrderStatusResultDto> SetStatusAsync(string orderNumber, string status)
        {
            var next = ParseStatus(status);
            var before = await PlacedOrders().FirstOrDefaultAsync(o => o.OrderNumber == orderNumber)
                ?? throw new StoreException("Order not found.", 404);
            if (next == OrderStatuses.ForDelivery && before.PaymentStatus is PaymentStatuses.Confirming or PaymentStatuses.Failed)
                throw new StoreException($"Order {before.OrderNumber} has not been paid, so it cannot go out for delivery.");

            await _db.InTransactionAsync(async () =>
            {
                // The Where makes one winner when two people press the button together, so the shopper gets one email.
                var changed = await _db.Orders.Where(o => o.Id == before.Id && o.Status != next)
                    .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, next));
                if (changed == 0) throw new StoreException($"Order {before.OrderNumber} is already {next}.");
                await _audit.RecordAsync(AuditAreas.Orders, before.OrderNumber, $"Marked order {before.OrderNumber} as {next}.",
                    new AuditChange("Status", before.Status, next));
                return await _db.SaveChangesAsync();
            });

            before.Status = next;
            var dto = ToDto(before);
            return new OrderStatusResultDto { Order = dto, EmailSent = await _emails.SendStatusAsync(dto) };
        }

        public async Task<OrderStatusResultDto> CheckPaymentAsync(string orderNumber)
        {
            var order = await PlacedOrders().FirstOrDefaultAsync(o => o.OrderNumber == orderNumber)
                ?? throw new StoreException("Order not found.", 404);
            if (order.PaymentStatus != PaymentStatuses.Confirming || order.PayPalOrderId == null)
                return new OrderStatusResultDto { Order = ToDto(order) };

            PayPalPayment? payment;
            // PayPal refused outright: the shopper was not charged and the approval cannot be used any more.
            try { payment = await _payPal.CaptureAsync(order.PayPalOrderId); }
            catch (StoreException) { payment = new PayPalPayment(null, "DECLINED", null, 0, string.Empty, null, null); }

            var (dto, emailSent) = await SavePaymentAsync(order, payment, recordAudit: true);
            return new OrderStatusResultDto { Order = dto, EmailSent = emailSent };
        }

        // ── PAYMENTS ────────────────────────────────────────────────────────
        private string PaymentResult(Order order, PayPalPayment? payment)
        {
            switch (payment?.CaptureStatus)
            {
                case "COMPLETED" when payment.Amount == order.GrandTotal && payment.Currency == Pricing.Currency:
                    return PaymentStatuses.Paid;
                case "COMPLETED":
                    _logger.LogError("PayPal took {Amount} {Currency} for order {OrderNumber}, which costs {GrandTotal}.",
                        payment.Amount, payment.Currency, order.OrderNumber, order.GrandTotal);
                    return PaymentStatuses.Confirming;
                case null or "PENDING":
                    return PaymentStatuses.Confirming;
                default: // DECLINED, FAILED, REFUNDED or PARTIALLY_REFUNDED
                    return PaymentStatuses.Failed;
            }
        }

        /// <summary>Saves what PayPal answered. The confirmation email goes out once, when the order becomes Paid.</summary>
        private async Task<(OrderDto Order, bool EmailSent)> SavePaymentAsync(Order order, PayPalPayment? payment, bool recordAudit = false)
        {
            var result = PaymentResult(order, payment);
            var label = PaymentLabel(order.PaymentMethod, payment);
            var captureId = payment?.CaptureId ?? order.PayPalCaptureId;
            DateTime? paidAt = result == PaymentStatuses.Paid ? payment!.CapturedAt ?? DateTime.UtcNow : null;

            var saved = await _db.InTransactionAsync(async () =>
            {
                // The Where makes one winner when two requests finish together, so the shopper gets one email.
                var changed = await _db.Orders.Where(o => o.Id == order.Id && o.PaymentStatus == PaymentStatuses.Confirming)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(o => o.PaymentStatus, result)
                        .SetProperty(o => o.PaymentLabel, label)
                        .SetProperty(o => o.PayPalCaptureId, captureId)
                        .SetProperty(o => o.PaidAt, paidAt));
                if (recordAudit && changed == 1 && result != PaymentStatuses.Confirming)
                {
                    await _audit.RecordAsync(AuditAreas.Orders, order.OrderNumber,
                        $"Checked the payment for order {order.OrderNumber} with PayPal.",
                        new AuditChange("Payment", PaymentStatuses.Confirming, result));
                    await _db.SaveChangesAsync();
                }
                return changed == 1;
            });
            if (!saved) return (ToDto(await OrdersWithItems().FirstAsync(o => o.Id == order.Id)), false);

            order.PaymentStatus = result;
            order.PaymentLabel = label;
            order.PaidAt = paidAt;
            var dto = ToDto(order);
            if (result == PaymentStatuses.Paid) dto.ConfirmationEmailSent = await _emails.SendConfirmationAsync(dto);
            return (dto, dto.ConfirmationEmailSent == true);
        }

        /// <summary>Answers how many lines were in the bag.</summary>
        private async Task<int> EmptyCartAsync(Guid cartToken)
        {
            var removed = await _db.CartItems.Where(i => i.Cart!.CartToken == cartToken).ExecuteDeleteAsync();
            await _db.Carts.Where(c => c.CartToken == cartToken).ExecuteUpdateAsync(s => s
                .SetProperty(c => c.PromoCodeId, (int?)null)
                .SetProperty(c => c.UpdatedAt, DateTime.UtcNow));
            return removed;
        }

        /// <summary>PayPal does not always say which card was used, so the label falls back to the chosen method.</summary>
        private static string PaymentLabel(string method, PayPalPayment? payment) =>
            payment is { CardBrand: not null, CardLast4: not null } ? $"{payment.CardBrand} •••• {payment.CardLast4}"
            : method == PaymentMethods.Card ? "Debit or credit card via PayPal"
            : method == PaymentMethods.CashOnDelivery ? "Cash on Delivery"
            : "PayPal";

        // ── HELPERS ─────────────────────────────────────────────────────────
        /// <summary>Orders the shopper has paid for, tried to, or will pay for on delivery. Checkouts still waiting for payment are not orders yet.</summary>
        private IQueryable<Order> PlacedOrders() => OrdersWithItems().Where(o => o.PaymentStatus != PaymentStatuses.Unpaid);

        private IQueryable<Order> OrdersWithItems() => _db.Orders.AsNoTracking()
            .Include(x => x.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Colors)
            .AsSplitQuery();

        private static string ParseStatus(string? status) =>
            OrderStatuses.Values.FirstOrDefault(v => string.Equals(v, status?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw new StoreException("Choose a status: Pending or For Delivery.");

        private static void ValidateShipping(ShippingInfoDto s)
        {
            if (string.IsNullOrWhiteSpace(s.FullName)) throw new StoreException("Full name is required.");
            if (string.IsNullOrWhiteSpace(s.Email) || !s.Email.Contains('@')) throw new StoreException("A valid email address is required.");
            if (string.IsNullOrWhiteSpace(s.Address)) throw new StoreException("Street address is required.");
            if (string.IsNullOrWhiteSpace(s.City)) throw new StoreException("City is required.");
            if (string.IsNullOrWhiteSpace(s.PostalCode)) throw new StoreException("Postal code is required.");
        }

        private async Task<string> NewOrderNumberAsync()
        {
            for (var attempt = 0; attempt < 10; attempt++)
            {
                var number = $"AUR-{RandomNumberGenerator.GetInt32(100000, 1000000)}";
                if (!await _db.Orders.AnyAsync(o => o.OrderNumber == number)) return number;
            }
            throw new StoreException("Could not generate an order number. Please try again.", 500);
        }

        private static OrderDto ToDto(Order o) => new()
        {
            OrderNumber = o.OrderNumber,
            Status = o.Status,
            CreatedAt = o.CreatedAt,
            ShippingInfo = new ShippingInfoDto
            {
                FullName = o.FullName,
                Email = o.Email,
                Address = o.Address,
                City = o.City,
                PostalCode = o.PostalCode,
                Country = o.Country
            },
            DeliverySpeed = o.DeliverySpeed,
            DeliveryLabel = o.DeliveryLabel,
            PaymentMethod = o.PaymentMethod,
            PaymentLabel = o.PaymentLabel,
            PaymentStatus = o.PaymentStatus,
            PaidAt = o.PaidAt,
            PromoCode = o.PromoCode,
            Subtotal = o.Subtotal,
            DiscountAmount = o.DiscountAmount,
            ShippingCost = o.ShippingCost,
            EstimatedTax = o.Tax,
            GrandTotal = o.GrandTotal,
            Items = o.Items.OrderBy(i => i.Id).Select(i => new OrderItemDto
            {
                ProductId = i.Product?.Code ?? string.Empty,
                Sku = i.Sku,
                Title = i.Title,
                // The photo of the colour that was bought, when the product has one.
                Image = i.Product?.Colors.FirstOrDefault(c => c.Name == i.ColorName)?.ImageUrl ?? i.Product?.ImageUrl ?? string.Empty,
                ColorName = i.ColorName,
                Size = i.Size,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                LineTotal = i.LineTotal
            }).ToList()
        };
    }
}
