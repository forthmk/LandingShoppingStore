using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface ICartRepository
    {
        Task<CartDto> GetAsync(Guid token);
        Task<CartDto> AddItemAsync(Guid token, AddCartItemRequest request);
        Task<CartDto> UpdateItemAsync(Guid token, int cartItemId, int quantity);
        Task<CartDto> RemoveItemAsync(Guid token, int cartItemId);
        Task<CartDto> ApplyPromoAsync(Guid token, string code);
        Task<CartDto> RemovePromoAsync(Guid token);
        Task<CartDto> ClearAsync(Guid token);

        /// <summary>Loads the cart with everything checkout needs (tracked, so it can be emptied).</summary>
        Task<Cart?> LoadForCheckoutAsync(Guid token);
    }

    public class CartRepository : ICartRepository
    {
        public const int MaxQuantityPerLine = 20;

        private readonly AppDbContext _db;
        private readonly IPromoRepository _promos;
        private readonly IDiscountRepository _discounts;
        public CartRepository(AppDbContext db, IPromoRepository promos, IDiscountRepository discounts)
        {
            _db = db; _promos = promos; _discounts = discounts;
        }

        private IQueryable<Cart> CartsWithItems() => _db.Carts
            .Include(c => c.PromoCode)
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .Include(c => c.Items).ThenInclude(i => i.ProductColor)
            .Include(c => c.Items).ThenInclude(i => i.ProductSize)
            .AsSplitQuery();

        private async Task<Cart> GetOrCreateAsync(Guid token)
        {
            if (token == Guid.Empty) throw new StoreException("A cart token is required.");
            var cart = await CartsWithItems().FirstOrDefaultAsync(c => c.CartToken == token);
            if (cart != null) return cart;

            cart = new Cart { CartToken = token };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();
            return cart;
        }

        private async Task<CartDto> SaveAndReturnAsync(Cart cart)
        {
            cart.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            var fresh = await CartsWithItems().AsNoTracking().FirstAsync(c => c.Id == cart.Id);
            return ToDto(fresh, await _discounts.GetLiveAsync());
        }

        public async Task<CartDto> GetAsync(Guid token)
        {
            if (token == Guid.Empty) throw new StoreException("A cart token is required.");
            var cart = await CartsWithItems().AsNoTracking().FirstOrDefaultAsync(c => c.CartToken == token);
            return cart == null ? new CartDto { CartToken = token } : ToDto(cart, await _discounts.GetLiveAsync());
        }

        // ── ADD (merges into an existing line with the same size and colour) ──
        public async Task<CartDto> AddItemAsync(Guid token, AddCartItemRequest request)
        {
            if (request.Quantity < 1) throw new StoreException("Quantity must be at least 1.");

            var product = await _db.Products
                .Include(p => p.Colors).Include(p => p.Sizes)
                .FirstOrDefaultAsync(p => p.Code == request.ProductId && p.IsActive)
                ?? throw new StoreException("Product not found.", 404);

            var color = product.Colors.FirstOrDefault(c => c.Name == request.ColorName)
                ?? throw new StoreException($"Colour '{request.ColorName}' is not available for this piece.");
            var size = product.Sizes.FirstOrDefault(s => s.Label == request.Size)
                ?? throw new StoreException($"Size '{request.Size}' is not available for this piece.");

            var cart = await GetOrCreateAsync(token);
            var line = cart.Items.FirstOrDefault(i =>
                i.ProductId == product.Id && i.ProductColorId == color.Id && i.ProductSizeId == size.Id);

            if (line != null)
                line.Quantity = Math.Min(MaxQuantityPerLine, line.Quantity + request.Quantity);
            else
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductColorId = color.Id,
                    ProductSizeId = size.Id,
                    Quantity = Math.Min(MaxQuantityPerLine, request.Quantity)
                });

            return await SaveAndReturnAsync(cart);
        }

        // ── UPDATE QUANTITY (0 removes the line) ─────────────────────────────
        public async Task<CartDto> UpdateItemAsync(Guid token, int cartItemId, int quantity)
        {
            if (quantity < 0) throw new StoreException("Quantity cannot be negative.");
            var cart = await GetOrCreateAsync(token);
            var line = cart.Items.FirstOrDefault(i => i.Id == cartItemId)
                ?? throw new StoreException("That item is no longer in your bag.", 404);

            if (quantity == 0) _db.CartItems.Remove(line);
            else line.Quantity = Math.Min(MaxQuantityPerLine, quantity);

            return await SaveAndReturnAsync(cart);
        }

        public async Task<CartDto> RemoveItemAsync(Guid token, int cartItemId) =>
            await UpdateItemAsync(token, cartItemId, 0);

        // ── PROMO ───────────────────────────────────────────────────────────
        public async Task<CartDto> ApplyPromoAsync(Guid token, string code)
        {
            var promo = await _promos.FindValidAsync(code)
                ?? throw new StoreException("Invalid code. Use AURELIA15 for 15% off.");
            var cart = await GetOrCreateAsync(token);
            cart.PromoCodeId = promo.Id;
            return await SaveAndReturnAsync(cart);
        }

        public async Task<CartDto> RemovePromoAsync(Guid token)
        {
            var cart = await GetOrCreateAsync(token);
            cart.PromoCodeId = null;
            return await SaveAndReturnAsync(cart);
        }

        public async Task<CartDto> ClearAsync(Guid token)
        {
            var cart = await GetOrCreateAsync(token);
            _db.CartItems.RemoveRange(cart.Items);
            cart.PromoCodeId = null;
            return await SaveAndReturnAsync(cart);
        }

        public async Task<Cart?> LoadForCheckoutAsync(Guid token) =>
            await CartsWithItems().FirstOrDefaultAsync(c => c.CartToken == token);

        // ── MAPPING ─────────────────────────────────────────────────────────
        /// <summary>Unit prices include any live sale discount (<paramref name="liveDiscounts"/>).</summary>
        public static CartDto ToDto(Cart cart, IEnumerable<Discount> liveDiscounts)
        {
            var live = liveDiscounts.ToList();
            var items = cart.Items
                .OrderBy(i => i.Id)
                .Select(i => (i, Unit: Pricing.SalePrice(i.Product!.Price, Pricing.BestDiscount(i.Product, live)?.Rate)))
                .Select(x => new CartItemDto
                {
                    CartItemId = x.i.Id,
                    ProductId = x.i.Product!.Code,
                    Size = x.i.ProductSize!.Label,
                    Color = ProductRepository.ToColorDto(x.i.ProductColor!),
                    Quantity = x.i.Quantity,
                    UnitPrice = x.Unit,
                    LineTotal = x.Unit * x.i.Quantity
                })
                .ToList();

            var promo = PromoRepository.IsValid(cart.PromoCode) ? cart.PromoCode : null;
            var subtotal = items.Sum(i => i.LineTotal);
            var discount = Pricing.Discount(subtotal, promo?.DiscountRate);

            return new CartDto
            {
                CartToken = cart.CartToken,
                Items = items,
                Promo = promo == null ? null : new AppliedPromoDto
                {
                    Code = promo.Code,
                    Rate = promo.DiscountRate,
                    Description = promo.Description
                },
                TotalItems = items.Sum(i => i.Quantity),
                Subtotal = subtotal,
                DiscountAmount = discount,
                NetSubtotal = Math.Max(0, subtotal - discount)
            };
        }
    }
}
