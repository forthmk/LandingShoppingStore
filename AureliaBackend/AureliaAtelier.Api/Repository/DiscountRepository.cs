using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface IDiscountRepository
    {
        /// <summary>Discounts that are switched on and within their dates right now.</summary>
        Task<List<Discount>> GetLiveAsync();
        Task<IEnumerable<DiscountDto>> GetAllAsync();
        Task<DiscountDto> CreateAsync(CreateDiscountRequest request);
        Task<DiscountDto> SetActiveAsync(int id, bool isActive);
        Task<bool> DeleteAsync(int id);
    }

    public class DiscountRepository : IDiscountRepository
    {
        private readonly AppDbContext _db;
        private readonly IAuditRepository _audit;
        public DiscountRepository(AppDbContext db, IAuditRepository audit) { _db = db; _audit = audit; }

        private IQueryable<Discount> WithTargets() => _db.Discounts
            .AsNoTracking()
            .Include(d => d.Department)
            .Include(d => d.Category)
            .Include(d => d.Product);

        public async Task<List<Discount>> GetLiveAsync()
        {
            var now = DateTime.UtcNow;
            return await _db.Discounts.AsNoTracking()
                .Where(d => d.IsActive
                    && (d.StartsAt == null || d.StartsAt <= now)
                    && (d.EndsAt == null || d.EndsAt >= now))
                .ToListAsync();
        }

        public async Task<IEnumerable<DiscountDto>> GetAllAsync()
        {
            var list = await WithTargets().OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).ToListAsync();
            var now = DateTime.UtcNow;
            return list.Select(d => ToDto(d, now));
        }

        public async Task<DiscountDto> CreateAsync(CreateDiscountRequest r)
        {
            var name = (r.Name ?? string.Empty).Trim();
            if (name.Length == 0) throw new StoreException("Give the discount a name, for example \"Christmas Holiday Sale\".");
            if (name.Length > 120) throw new StoreException("The discount name must be 120 characters or fewer.");

            var rate = Pricing.Round(r.Percent) / 100m;
            if (rate < Pricing.MinDiscountRate || rate > Pricing.MaxDiscountRate)
                throw new StoreException($"The discount must be between {Pricing.MinDiscountRate * 100:0}% and {Pricing.MaxDiscountRate * 100:0}%.");

            var scope = DiscountScopes.Values.FirstOrDefault(v => string.Equals(v, r.Scope?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw new StoreException("Choose what the discount applies to: the whole store, a department, a category or one product.");

            DateTime? startsAt = r.StartDate?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            DateTime? endsAt = r.EndDate?.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
            if (startsAt != null && endsAt != null && endsAt < startsAt)
                throw new StoreException("The end date must be on or after the start date.");

            var discount = new Discount { Name = name, Rate = rate, Scope = scope, StartsAt = startsAt, EndsAt = endsAt, IsActive = true };
            var target = r.Target?.Trim() ?? string.Empty;

            switch (scope)
            {
                case DiscountScopes.Department:
                    discount.DepartmentId = await _db.Departments.Where(d => d.Name == target).Select(d => (int?)d.Id).FirstOrDefaultAsync()
                        ?? throw new StoreException("Choose a department for this discount.");
                    break;
                case DiscountScopes.Category:
                    discount.CategoryId = await _db.Categories.Where(c => c.Name == target).Select(c => (int?)c.Id).FirstOrDefaultAsync()
                        ?? throw new StoreException("Choose a category for this discount.");
                    break;
                case DiscountScopes.Product:
                    discount.ProductId = await _db.Products.Where(p => p.Code == target && p.IsActive).Select(p => (int?)p.Id).FirstOrDefaultAsync()
                        ?? throw new StoreException("Choose a product for this discount.");
                    break;
            }

            // The entry needs the new id, so both saves share one transaction.
            return await _db.InTransactionAsync(async () =>
            {
                discount.Id = 0; // a retry must insert it as new again
                _db.Discounts.Add(discount);
                await _db.SaveChangesAsync();
                var dto = await GetDtoAsync(discount.Id);
                await _audit.RecordAsync(AuditAreas.Discounts, discount.Id.ToString(), $"Created the discount {name}.",
                    new AuditChange("Percent off", null, AuditRepository.Percent(rate)),
                    new AuditChange("Applies to", null, dto.Target),
                    new AuditChange("Starts", null, AuditRepository.Day(startsAt) ?? "Now"),
                    new AuditChange("Ends", null, AuditRepository.Day(endsAt) ?? "No end date"));
                await _db.SaveChangesAsync();
                return dto;
            });
        }

        public async Task<DiscountDto> SetActiveAsync(int id, bool isActive)
        {
            var d = await _db.Discounts.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new StoreException("Discount not found.", 404);
            if (d.IsActive != isActive)
                await _audit.RecordAsync(AuditAreas.Discounts, id.ToString(), $"{(isActive ? "Resumed" : "Paused")} the discount {d.Name}.");
            d.IsActive = isActive;
            await _db.SaveChangesAsync();
            return await GetDtoAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var d = await _db.Discounts.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new StoreException("Discount not found.", 404);
            var before = await GetDtoAsync(id);
            await _audit.RecordAsync(AuditAreas.Discounts, id.ToString(), $"Deleted the discount {d.Name}.",
                new AuditChange("Percent off", AuditRepository.Percent(d.Rate), null),
                new AuditChange("Applies to", before.Target, null));
            _db.Discounts.Remove(d);
            await _db.SaveChangesAsync();
            return true;
        }

        private async Task<DiscountDto> GetDtoAsync(int id) =>
            ToDto(await WithTargets().FirstAsync(d => d.Id == id), DateTime.UtcNow);

        private static DiscountDto ToDto(Discount d, DateTime now) => new()
        {
            Id = d.Id,
            Name = d.Name,
            Percent = Pricing.Round(d.Rate * 100m),
            Scope = d.Scope,
            Target = d.Scope switch
            {
                DiscountScopes.Department => d.Department?.Name ?? string.Empty,
                DiscountScopes.Category => d.Category?.Name ?? string.Empty,
                DiscountScopes.Product => d.Product?.Title ?? string.Empty,
                _ => "Entire store"
            },
            ProductCode = d.Product?.Code,
            StartsAt = d.StartsAt,
            EndsAt = d.EndsAt,
            IsActive = d.IsActive,
            Status = !d.IsActive ? "Paused"
                : d.StartsAt != null && d.StartsAt > now ? "Scheduled"
                : d.EndsAt != null && d.EndsAt < now ? "Ended"
                : "Live"
        };
    }
}
