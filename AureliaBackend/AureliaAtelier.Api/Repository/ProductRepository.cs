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
    }

    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) { _db = db; }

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

            return (await q.ToListAsync()).Select(ToDto);
        }

        // ── BEST SELLERS (ranked) ───────────────────────────────────────────
        public async Task<IEnumerable<ProductDto>> GetBestSellersAsync(string? department)
        {
            var q = ActiveProducts().Where(p => p.IsBestSeller);
            if (!string.IsNullOrWhiteSpace(department) && department != "All")
                q = q.Where(p => p.Department!.Name == department);

            var list = await q.OrderBy(p => p.BestSellerRank ?? 99).ThenBy(p => p.Id).ToListAsync();
            return list.Select(ToDto);
        }

        // ── READ ONE ────────────────────────────────────────────────────────
        public async Task<ProductDto?> GetByCodeAsync(string code)
        {
            var p = await ActiveProducts().FirstOrDefaultAsync(x => x.Code == code);
            return p == null ? null : ToDto(p);
        }

        public async Task<IEnumerable<string>> GetDepartmentsAsync() =>
            await _db.Departments.AsNoTracking().OrderBy(d => d.SortOrder).Select(d => d.Name).ToListAsync();

        public async Task<IEnumerable<string>> GetCategoriesAsync() =>
            await _db.Categories.AsNoTracking().OrderBy(c => c.SortOrder).Select(c => c.Name).ToListAsync();

        public static ProductDto ToDto(Product p) => new()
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
