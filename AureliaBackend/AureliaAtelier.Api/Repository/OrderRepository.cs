using System.Security.Cryptography;
using System.Text.RegularExpressions;
using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface IOrderRepository
    {
        /// <summary>Turns the guest cart into an order and empties the cart, in one save, then emails the confirmation.</summary>
        Task<OrderDto> CheckoutAsync(CheckoutRequest request);
        /// <summary>Finds an order. The email must match, so order numbers alone cannot be used to read other people's orders.</summary>
        Task<OrderDto?> GetByNumberAsync(string orderNumber, string email);
        /// <summary>Staff only: orders, newest first.</summary>
        Task<OrderPageDto> GetPageAsync(OrderQuery query);
        /// <summary>Staff only: changes the status and emails the shopper about it.</summary>
        Task<OrderStatusResultDto> SetStatusAsync(string orderNumber, string status);
    }

    public class OrderRepository : IOrderRepository
    {
        public const int PageSize = 25;
        private static readonly string[] CardBrands = { "VISA", "MASTERCARD", "AMEX", "AURELIA PAY" };

        private readonly AppDbContext _db;
        private readonly ICartRepository _carts;
        private readonly IDiscountRepository _discounts;
        private readonly IOrderEmailSender _emails;
        private readonly IAuditRepository _audit;
        public OrderRepository(AppDbContext db, ICartRepository carts, IDiscountRepository discounts,
            IOrderEmailSender emails, IAuditRepository audit)
        {
            _db = db; _carts = carts; _discounts = discounts; _emails = emails; _audit = audit;
        }

        // ── CHECKOUT ────────────────────────────────────────────────────────
        public async Task<OrderDto> CheckoutAsync(CheckoutRequest r)
        {
            ValidateShipping(r.ShippingInfo);
            var speed = r.DeliverySpeed == DeliverySpeeds.Express ? DeliverySpeeds.Express : DeliverySpeeds.Standard;
            var paymentLabel = BuildPaymentLabel(r);

            var cart = await _carts.LoadForCheckoutAsync(r.CartToken);
            if (cart == null || cart.Items.Count == 0)
                throw new StoreException("Your bag is empty.");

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
                PaymentMethod = r.PaymentMethod,
                PaymentLabel = paymentLabel,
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

            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(cart.Items);
            cart.PromoCodeId = null;
            cart.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var placed = (await GetByNumberAsync(order.OrderNumber, order.Email))!;
            placed.ConfirmationEmailSent = await _emails.SendConfirmationAsync(placed);
            return placed;
        }

        public async Task<OrderDto?> GetByNumberAsync(string orderNumber, string email)
        {
            var cleanEmail = (email ?? string.Empty).Trim();
            if (cleanEmail.Length == 0) return null;
            var o = await OrdersWithItems().FirstOrDefaultAsync(x => x.OrderNumber == orderNumber && x.Email == cleanEmail);
            return o == null ? null : ToDto(o);
        }

        // ── STAFF ───────────────────────────────────────────────────────────
        public async Task<OrderPageDto> GetPageAsync(OrderQuery query)
        {
            var q = OrdersWithItems();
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
            var before = await OrdersWithItems().FirstOrDefaultAsync(o => o.OrderNumber == orderNumber)
                ?? throw new StoreException("Order not found.", 404);

            await using (var tx = await _db.Database.BeginTransactionAsync())
            {
                // The Where makes one winner when two people press the button together, so the shopper gets one email.
                var changed = await _db.Orders.Where(o => o.Id == before.Id && o.Status != next)
                    .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, next));
                if (changed == 0) throw new StoreException($"Order {before.OrderNumber} is already {next}.");
                await _audit.RecordAsync(AuditAreas.Orders, before.OrderNumber, $"Marked order {before.OrderNumber} as {next}.",
                    new AuditChange("Status", before.Status, next));
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }

            before.Status = next;
            var dto = ToDto(before);
            return new OrderStatusResultDto { Order = dto, EmailSent = await _emails.SendStatusAsync(dto) };
        }

        // ── HELPERS ─────────────────────────────────────────────────────────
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

        private static string BuildPaymentLabel(CheckoutRequest r)
        {
            switch (r.PaymentMethod)
            {
                case PaymentMethods.Card:
                    var brand = (r.CardBrand ?? string.Empty).Trim().ToUpperInvariant();
                    if (!CardBrands.Contains(brand)) brand = "AURELIA PAY";
                    if (r.CardLast4 == null || !Regex.IsMatch(r.CardLast4, @"^\d{4}$"))
                        throw new StoreException("Card details are incomplete.");
                    return $"{brand} •••• {r.CardLast4}";
                case PaymentMethods.ApplePay:
                    return "Apple Pay Express";
                case PaymentMethods.GCash:
                    if (string.IsNullOrWhiteSpace(r.WalletHandle))
                        throw new StoreException("Enter your registered GCash mobile number.");
                    return $"GCash ({r.WalletHandle.Trim()})";
                case PaymentMethods.Klarna:
                    return "Klarna 4x Interest-Free";
                default:
                    throw new StoreException("Unsupported payment method.");
            }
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
