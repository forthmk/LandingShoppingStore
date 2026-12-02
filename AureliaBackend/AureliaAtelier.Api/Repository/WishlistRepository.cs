using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface IWishlistRepository
    {
        /// <summary>Product codes the visitor has saved, oldest first.</summary>
        Task<IEnumerable<string>> GetAsync(Guid token);
        /// <summary>Adds the product if missing, removes it if present. Returns the updated list.</summary>
        Task<IEnumerable<string>> ToggleAsync(Guid token, string productCode);
    }

    public class WishlistRepository : IWishlistRepository
    {
        private readonly AppDbContext _db;
        public WishlistRepository(AppDbContext db) { _db = db; }

        public async Task<IEnumerable<string>> GetAsync(Guid token)
        {
            if (token == Guid.Empty) throw new StoreException("A visitor token is required.");
            return await _db.WishlistItems.AsNoTracking()
                .Where(w => w.VisitorToken == token && w.Product!.IsActive)
                .OrderBy(w => w.CreatedAt).ThenBy(w => w.Id)
                .Select(w => w.Product!.Code)
                .ToListAsync();
        }

        public async Task<IEnumerable<string>> ToggleAsync(Guid token, string productCode)
        {
            if (token == Guid.Empty) throw new StoreException("A visitor token is required.");
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Code == productCode && p.IsActive)
                ?? throw new StoreException("Product not found.", 404);

            var existing = await _db.WishlistItems
                .FirstOrDefaultAsync(w => w.VisitorToken == token && w.ProductId == product.Id);

            if (existing != null) _db.WishlistItems.Remove(existing);
            else _db.WishlistItems.Add(new WishlistItem { VisitorToken = token, ProductId = product.Id });

            await _db.SaveChangesAsync();
            return await GetAsync(token);
        }
    }
}
