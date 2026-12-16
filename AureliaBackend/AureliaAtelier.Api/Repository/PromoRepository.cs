using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface IPromoRepository
    {
        /// <summary>Returns the promo when the code exists, is active and is within its dates; otherwise null.</summary>
        Task<PromoCode?> FindValidAsync(string code);
    }

    public class PromoRepository : IPromoRepository
    {
        private readonly AppDbContext _db;
        public PromoRepository(AppDbContext db) { _db = db; }

        public async Task<PromoCode?> FindValidAsync(string code)
        {
            var clean = (code ?? string.Empty).Trim().ToUpperInvariant();
            if (clean.Length == 0) return null;

            var now = DateTime.UtcNow;
            return await _db.PromoCodes.FirstOrDefaultAsync(p =>
                p.Code == clean && p.IsActive &&
                (p.ValidFrom == null || p.ValidFrom <= now) &&
                (p.ValidUntil == null || p.ValidUntil >= now));
        }

        public static bool IsValid(PromoCode? p)
        {
            if (p == null || !p.IsActive) return false;
            var now = DateTime.UtcNow;
            return (p.ValidFrom == null || p.ValidFrom <= now) && (p.ValidUntil == null || p.ValidUntil >= now);
        }
    }
}
