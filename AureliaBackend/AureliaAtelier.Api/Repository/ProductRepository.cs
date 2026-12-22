using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductDto>> GetAllAsync(ProductQuery query);
        Task<IEnumerable<ProductDto>> GetBestSellersAsync(string? department);
        Task<ProductDto?> GetByCodeAsync(string code);
        Task<IEnumerable<string>> GetDepartmentsAsync();
        Task<IEnumerable<string>> GetCategoriesAsync();

        // ── Admin ───────────────────────────────────────────────────────────
        Task<IEnumerable<AdminProductDto>> GetAllForAdminAsync(AdminProductQuery query);
        Task<AdminProductDto> CreateAsync(CreateProductRequest request);
        /// <summary>Removes the product from the store (soft delete, so past orders keep their history).</summary>
        Task<bool> DeleteAsync(string code);
    }

    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        private readonly IDiscountRepository _discounts;
        private readonly IAuditRepository _audit;
        public ProductRepository(AppDbContext db, IDiscountRepository discounts, IAuditRepository audit) { _db = db; _discounts = discounts; _audit = audit; }

        private IQueryable<Product> ActiveProducts() => _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.Department)
            .Include(p => p.Category)
            .Include(p => p.Colors)
            .Include(p => p.Sizes)
            .AsSplitQuery();

        // ── LIST (filter + search + sort) ───────────────────────────────────
        public async Task<IEnumerable<ProductDto>> GetAllAsync(ProductQuery query)
        {
            var q = ActiveProducts();

            if (!string.IsNullOrWhiteSpace(query.Department) && query.Department != "All")
                q = q.Where(p => p.Department!.Name == query.Department);

            if (!string.IsNullOrWhiteSpace(query.Category) && query.Category != "All Items")
                q = q.Where(p => p.Category!.Name == query.Category);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                q = q.Where(p => p.Title.Contains(s) || p.Sku.Contains(s) || p.Description.Contains(s)
                              || p.Department!.Name.Contains(s) || p.Category!.Name.Contains(s));
            }

            q = query.Sort switch
            {
                "price-asc" => q.OrderBy(p => p.Price).ThenBy(p => p.Id),
                "price-desc" => q.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                "rating" => q.OrderByDescending(p => p.Rating).ThenBy(p => p.Id),
                _ => q.OrderBy(p => p.Id) // featured = catalog order
            };

            var list = await q.ToListAsync();
            var live = await _discounts.GetLiveAsync();
            return list.Select(p => ToDto(p, live));
        }

        // ── BEST SELLERS (ranked) ───────────────────────────────────────────
        public async Task<IEnumerable<ProductDto>> GetBestSellersAsync(string? department)
        {
            var q = ActiveProducts().Where(p => p.IsBestSeller);
            if (!string.IsNullOrWhiteSpace(department) && department != "All")
                q = q.Where(p => p.Department!.Name == department);

            var list = await q.OrderBy(p => p.BestSellerRank ?? 99).ThenBy(p => p.Id).ToListAsync();
            var live = await _discounts.GetLiveAsync();
            return list.Select(p => ToDto(p, live));
        }

        // ── READ ONE ────────────────────────────────────────────────────────
        public async Task<ProductDto?> GetByCodeAsync(string code)
        {
            var p = await ActiveProducts().FirstOrDefaultAsync(x => x.Code == code);
            return p == null ? null : ToDto(p, await _discounts.GetLiveAsync());
        }

        public async Task<IEnumerable<string>> GetDepartmentsAsync() =>
            await _db.Departments.AsNoTracking().OrderBy(d => d.SortOrder).Select(d => d.Name).ToListAsync();

        public async Task<IEnumerable<string>> GetCategoriesAsync() =>
            await _db.Categories.AsNoTracking().OrderBy(c => c.SortOrder).Select(c => c.Name).ToListAsync();

        // ── ADMIN: list, add, delete ────────────────────────────────────────
        public async Task<IEnumerable<AdminProductDto>> GetAllForAdminAsync(AdminProductQuery query)
        {
            var q = ActiveProducts();
            if (!string.IsNullOrWhiteSpace(query.Department) && query.Department != "All")
                q = q.Where(p => p.Department!.Name == query.Department);
            if (!string.IsNullOrWhiteSpace(query.Category) && query.Category != "All Items")
                q = q.Where(p => p.Category!.Name == query.Category);
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                q = q.Where(p => p.Title.Contains(s) || p.Sku.Contains(s) || p.Code.Contains(s));
            }

            var list = await q.OrderBy(p => p.Department!.SortOrder).ThenBy(p => p.Category!.SortOrder).ThenBy(p => p.Id).ToListAsync();
            var live = await _discounts.GetLiveAsync();
            return list.Select(p => ToAdminDto(p, live));
        }

        public async Task<AdminProductDto> CreateAsync(CreateProductRequest r)
        {
            var title = Required(r.Title, "a product name", 200);
            var department = await _db.Departments.FirstOrDefaultAsync(d => d.Name == r.Department)
                ?? throw new StoreException("Choose a department (Women, Men or Children).");
            var category = await _db.Categories.FirstOrDefaultAsync(c => c.Name == r.Category)
                ?? throw new StoreException("Choose a category for the product.");
            if (r.Price <= 0 || r.Price > 100000m) throw new StoreException("Enter a price between $0.01 and $100,000.");

            var imageUrl = Required(r.ImageUrl, "an image URL", 500);
            if (!IsHttpUrl(imageUrl)) throw new StoreException("The image URL must start with http:// or https://.");
            var hoverUrl = string.IsNullOrWhiteSpace(r.HoverImageUrl) ? imageUrl : r.HoverImageUrl.Trim();
            if (hoverUrl.Length > 500 || !IsHttpUrl(hoverUrl)) throw new StoreException("The hover image URL must be a valid http(s) link.");

            var sizes = (r.Sizes ?? new()).Select(x => (x ?? string.Empty).Trim()).Where(x => x.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (sizes.Count == 0) throw new StoreException("Add at least one size.");
            if (sizes.Count > 12 || sizes.Any(x => x.Length > 10)) throw new StoreException("Use up to 12 sizes of 10 characters or fewer.");

            var colors = (r.Colors ?? new()).Where(c => !string.IsNullOrWhiteSpace(c.Name)).ToList();
            if (colors.Count == 0) throw new StoreException("Add at least one colour.");
            if (colors.Count > 12) throw new StoreException("Use up to 12 colours.");
            if (colors.Any(c => c.Name.Trim().Length > 80 || !IsHex(c.Hex)))
                throw new StoreException("Each colour needs a name (80 characters or fewer) and a hex value such as #1F2A44.");
            if (colors.Select(c => c.Name.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != colors.Count)
                throw new StoreException("Each colour name must be different.");

            // Code "aur-w-05" and SKU "AUR-W26-005" follow the seeded catalog's pattern.
            var letter = char.ToLowerInvariant(department.Name[0]);
            var prefix = $"aur-{letter}-";
            var codes = await _db.Products.Where(p => p.Code.StartsWith(prefix)).Select(p => p.Code).ToListAsync();
            var next = codes.Select(c => int.TryParse(c[prefix.Length..], out var n) ? n : 0).DefaultIfEmpty(0).Max() + 1;
            var code = $"{prefix}{next:00}";

            var sku = string.IsNullOrWhiteSpace(r.Sku)
                ? $"AUR-{char.ToUpperInvariant(letter)}{DateTime.UtcNow:yy}-{next:000}"
                : r.Sku.Trim().ToUpperInvariant();
            if (sku.Length > 40) throw new StoreException("The SKU must be 40 characters or fewer.");
            if (await _db.Products.AnyAsync(p => p.Sku == sku))
                throw new StoreException($"SKU {sku} is already used by another product.");

            var now = DateTime.UtcNow;
            var product = new Product
            {
                Code = code,
                Sku = sku,
                Title = title,
                DepartmentId = department.Id,
                CategoryId = category.Id,
                Price = Pricing.Round(r.Price),
                Description = Optional(r.Description, "description", 2000),
                Fabric = Optional(r.Fabric, "fabric", 300),
                Care = Optional(r.Care, "care", 300),
                FitNote = Optional(r.FitNote, "fit note", 300),
                ImageUrl = imageUrl,
                HoverImageUrl = hoverUrl,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now,
                Sizes = sizes.Select((label, i) => new ProductSize { Label = label, SortOrder = i + 1 }).ToList(),
                Colors = colors.Select((c, i) => new ProductColor { Name = c.Name.Trim(), Hex = c.Hex.Trim().ToUpperInvariant(), SortOrder = i + 1 }).ToList()
            };

            _db.Products.Add(product);
            await _audit.RecordAsync(AuditAreas.Products, code, $"Added the product {title}.",
                new AuditChange("Price", null, AuditRepository.Money(product.Price)),
                new AuditChange("Department", null, department.Name),
                new AuditChange("Category", null, category.Name));
            await _db.SaveChangesAsync();

            var saved = await ActiveProducts().FirstAsync(p => p.Id == product.Id);
            return ToAdminDto(saved, await _discounts.GetLiveAsync());
        }

        public async Task<bool> DeleteAsync(string code)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Code == code && p.IsActive)
                ?? throw new StoreException("Product not found.", 404);

            // Orders keep pointing at the row, so it is hidden rather than removed.
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            // Take it out of shoppers' bags so it cannot be checked out any more.
            _db.CartItems.RemoveRange(_db.CartItems.Where(i => i.ProductId == product.Id));
            // A product-only discount has nothing left to discount.
            var productDiscounts = await _db.Discounts.Where(d => d.ProductId == product.Id && d.IsActive).ToListAsync();
            foreach (var d in productDiscounts)
            {
                d.IsActive = false;
                await _audit.RecordAsync(AuditAreas.Discounts, d.Id.ToString(), $"Paused the discount {d.Name}, because its product was deleted.");
            }
            await _audit.RecordAsync(AuditAreas.Products, code, $"Deleted the product {product.Title}.",
                new AuditChange("Price", AuditRepository.Money(product.Price), null));

            await _db.SaveChangesAsync();
            return true;
        }

        private static string Required(string? value, string label, int max)
        {
            var v = (value ?? string.Empty).Trim();
            if (v.Length == 0) throw new StoreException($"Enter {label}.");
            if (v.Length > max) throw new StoreException($"Keep {label} to {max} characters or fewer.");
            return v;
        }

        private static string Optional(string? value, string label, int max)
        {
            var v = (value ?? string.Empty).Trim();
            if (v.Length > max) throw new StoreException($"Keep the {label} to {max} characters or fewer.");
            return v;
        }

        private static bool IsHttpUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);

        private static bool IsHex(string? hex) =>
            hex != null && System.Text.RegularExpressions.Regex.IsMatch(hex.Trim(), "^#[0-9A-Fa-f]{6}$");

        // ── MAPPING ─────────────────────────────────────────────────────────
        public static AdminProductDto ToAdminDto(Product p, IEnumerable<Discount> live)
        {
            var sale = Pricing.BestDiscount(p, live);
            return new AdminProductDto
            {
                Code = p.Code,
                Sku = p.Sku,
                Title = p.Title,
                Department = p.Department?.Name ?? string.Empty,
                Category = p.Category?.Name ?? string.Empty,
                Price = p.Price,
                SalePrice = Pricing.SalePrice(p.Price, sale?.Rate),
                SaleName = sale?.Name,
                SaleRate = sale?.Rate,
                Image = p.ImageUrl,
                Sizes = p.Sizes.OrderBy(s => s.SortOrder).Select(s => s.Label).ToList(),
                Colors = p.Colors.OrderBy(c => c.SortOrder).Select(ToColorDto).ToList(),
                CreatedAt = p.CreatedAt
            };
        }

        /// <summary>Storefront shape. A live sale lowers Price and shows the catalog price as OriginalPrice.</summary>
        public static ProductDto ToDto(Product p, IEnumerable<Discount> live)
        {
            var sale = Pricing.BestDiscount(p, live);
            var dto = ToDto(p);
            if (sale != null)
            {
                dto.Price = Pricing.SalePrice(p.Price, sale.Rate);
                dto.OriginalPrice = p.OriginalPrice is decimal o && o > p.Price ? o : p.Price;
                dto.SaleName = sale.Name;
                dto.SaleRate = sale.Rate;
            }
            return dto;
        }

        private static ProductDto ToDto(Product p) => new()
        {
            Id = p.Code,
            Sku = p.Sku,
            Title = p.Title,
            Department = p.Department?.Name ?? string.Empty,
            Category = p.Category?.Name ?? string.Empty,
            Price = p.Price,
            OriginalPrice = p.OriginalPrice,
            IsBestSeller = p.IsBestSeller,
            BestSellerRank = p.BestSellerRank,
            Rating = p.Rating,
            Reviews = p.ReviewCount,
            Description = p.Description,
            Fabric = p.Fabric,
            Care = p.Care,
            FitNote = p.FitNote,
            Sizes = p.Sizes.OrderBy(s => s.SortOrder).Select(s => s.Label).ToList(),
            Colors = p.Colors.OrderBy(c => c.SortOrder).Select(ToColorDto).ToList(),
            Image = p.ImageUrl,
            HoverImage = p.HoverImageUrl
        };

        public static ColorDto ToColorDto(ProductColor c) => new() { Name = c.Name, Hex = c.Hex, Image = c.ImageUrl };
    }
}
