using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AureliaAtelier.Api.Repository
{
    public interface IAuditRepository
    {
        /// <summary>
        /// Adds an entry for the signed-in staff member. It is saved by the caller's next <c>SaveChangesAsync</c>,
        /// so the change and its entry are stored together or not at all.
        /// </summary>
        Task RecordAsync(string area, string subject, string summary, params AuditChange[] changes);
        /// <summary>Same, when nobody is signed in yet: signing in, joining, or the system (null).</summary>
        void RecordAs(AdminUser? actor, string area, string subject, string summary);
        Task<AuditPageDto> GetPageAsync(AuditQuery query);
    }

    public class AuditRepository : IAuditRepository
    {
        public const int PageSize = 25;
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _http;
        public AuditRepository(AppDbContext db, IHttpContextAccessor http) { _db = db; _http = http; }

        public async Task RecordAsync(string area, string subject, string summary, params AuditChange[] changes)
        {
            var claim = _http.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var actor = int.TryParse(claim, out var id) ? await _db.AdminUsers.FindAsync(id) : null;
            // Refuse the change rather than store it without a name.
            if (actor == null) throw new InvalidOperationException("An audited change needs a signed-in staff member.");
            Add(actor, area, subject, summary, changes);
        }

        public void RecordAs(AdminUser? actor, string area, string subject, string summary) =>
            Add(actor, area, subject, summary, Array.Empty<AuditChange>());

        private void Add(AdminUser? actor, string area, string subject, string summary, AuditChange[] changes) =>
            _db.AuditEntries.Add(new AuditEntry
            {
                AdminUser = actor,
                ActorName = actor?.DisplayName ?? "System",
                ActorEmail = actor?.Email ?? string.Empty,
                Area = area,
                Subject = subject,
                Summary = summary,
                Changes = changes.Length == 0 ? null : JsonSerializer.Serialize(changes, Json)
            });

        public async Task<AuditPageDto> GetPageAsync(AuditQuery query)
        {
            var q = _db.AuditEntries.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(query.Area))
            {
                var area = AuditAreas.Values.FirstOrDefault(a => string.Equals(a, query.Area.Trim(), StringComparison.OrdinalIgnoreCase))
                    ?? throw new StoreException("Choose an area: Products, Discounts, Orders, Staff or SignIn.");
                q = q.Where(e => e.Area == area);
            }
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                q = q.Where(e => e.ActorName.Contains(s) || e.ActorEmail.Contains(s) || e.Summary.Contains(s) || e.Subject.Contains(s));
            }
            if (query.From is DateTimeOffset from)
            {
                var start = from.UtcDateTime;
                q = q.Where(e => e.CreatedAt >= start);
            }
            if (query.Before is DateTimeOffset before)
            {
                var end = before.UtcDateTime;
                q = q.Where(e => e.CreatedAt < end);
            }

            var total = await q.CountAsync();
            var pageCount = Math.Max(1, (total + PageSize - 1) / PageSize);
            var page = Math.Clamp(query.Page, 1, pageCount);
            var list = await q.OrderByDescending(e => e.Id).Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();
            return new AuditPageDto { Items = list.Select(ToDto).ToList(), Total = total, Page = page, PageCount = pageCount };
        }

        // ── Formatting values for Changes ───────────────────────────────────
        public static string Money(decimal value) => "$" + value.ToString("0.00", CultureInfo.InvariantCulture);
        public static string Percent(decimal rate) => (rate * 100m).ToString("0.##", CultureInfo.InvariantCulture) + "%";
        public static string? Day(DateTime? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        private static AuditEntryDto ToDto(AuditEntry e) => new()
        {
            Id = e.Id,
            CreatedAt = DateTime.SpecifyKind(e.CreatedAt, DateTimeKind.Utc),
            ActorName = e.ActorName,
            ActorEmail = e.ActorEmail,
            Area = e.Area,
            Subject = e.Subject,
            Summary = e.Summary,
            Changes = e.Changes == null ? new() : JsonSerializer.Deserialize<List<AuditChange>>(e.Changes, Json) ?? new()
        };
    }
}
