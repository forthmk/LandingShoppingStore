using System.Data;
using System.Net.Mail;
using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Repository
{
    public interface IStaffRepository
    {
        Task<IEnumerable<StaffDto>> GetAllAsync();
        /// <summary>Adds an account without a password and returns the one-time token for its invite link.</summary>
        Task<StaffInviteDto> InviteAsync(InviteStaffRequest request);
        /// <summary>Replaces the invite of someone who has not joined yet. The old link stops working.</summary>
        Task<StaffInviteDto> RenewInviteAsync(int id);
        Task<StaffDto> SetRoleAsync(int id, string role, int currentAdminId);
        Task<StaffDto> SetActiveAsync(int id, bool isActive, int currentAdminId);
    }

    public class StaffRepository : IStaffRepository
    {
        private readonly AppDbContext _db;
        private readonly IAuditRepository _audit;
        public StaffRepository(AppDbContext db, IAuditRepository audit) { _db = db; _audit = audit; }

        public async Task<IEnumerable<StaffDto>> GetAllAsync()
        {
            var list = await _db.AdminUsers.AsNoTracking()
                .OrderByDescending(u => u.IsActive).ThenBy(u => u.DisplayName).ThenBy(u => u.Id).ToListAsync();
            return list.Select(ToDto);
        }

        public async Task<StaffInviteDto> InviteAsync(InviteStaffRequest r)
        {
            var name = (r.DisplayName ?? string.Empty).Trim();
            if (name.Length == 0) throw new StoreException("Enter the person's name.");
            if (name.Length > 100) throw new StoreException("Keep the name to 100 characters or fewer.");

            var email = AdminAuthRepository.NormalizeEmail(r.Email);
            if (email.Length > 200 || !MailAddress.TryCreate(email, out var parsed) || parsed.Address != email)
                throw new StoreException("Enter a valid email address.");
            var role = ValidRole(r.Role);
            if (await _db.AdminUsers.AnyAsync(u => u.Email == email))
                throw new StoreException("Someone with this email is already on the staff list.");

            var user = new AdminUser { Email = email, DisplayName = name, Role = role };
            var token = StartInvite(user);
            _db.AdminUsers.Add(user);
            await _audit.RecordAsync(AuditAreas.Staff, email, $"Invited {name}.", new AuditChange("Role", null, role));
            await _db.SaveChangesAsync();
            return new StaffInviteDto { Staff = ToDto(user), InviteToken = token };
        }

        public async Task<StaffInviteDto> RenewInviteAsync(int id)
        {
            var user = await FindAsync(id);
            if (Status(user) != StaffStatuses.Invited)
                throw new StoreException("Only someone who has not joined yet can get a new invite link.");

            var token = StartInvite(user);
            await _audit.RecordAsync(AuditAreas.Staff, user.Email, $"Made a new invite link for {user.DisplayName}.");
            await _db.SaveChangesAsync();
            return new StaffInviteDto { Staff = ToDto(user), InviteToken = token };
        }

        public async Task<StaffDto> SetRoleAsync(int id, string role, int currentAdminId)
        {
            var newRole = ValidRole(role);
            if (id == currentAdminId) throw new StoreException("You cannot change your own role. Ask another owner.");

            return await _db.InTransactionAsync(async () =>
            {
                var user = await FindAsync(id);
                if (newRole != Roles.Owner) await RequireAnotherOwnerAsync(user);
                if (user.Role != newRole)
                    await _audit.RecordAsync(AuditAreas.Staff, user.Email, $"Changed the role of {user.DisplayName}.",
                        new AuditChange("Role", user.Role, newRole));
                user.Role = newRole;
                await _db.SaveChangesAsync();
                return ToDto(user);
            }, IsolationLevel.Serializable);
        }

        public async Task<StaffDto> SetActiveAsync(int id, bool isActive, int currentAdminId)
        {
            if (id == currentAdminId) throw new StoreException("You cannot deactivate your own account. Ask another owner.");

            return await _db.InTransactionAsync(async () =>
            {
                var user = await FindAsync(id);
                if (!isActive)
                {
                    await RequireAnotherOwnerAsync(user);
                    // Ends open sessions and any unused invite, and keeps both dead if the account is switched back on.
                    user.SecurityStamp = Guid.NewGuid();
                    user.InviteTokenHash = null;
                    user.InviteExpiresAt = null;
                }
                if (user.IsActive != isActive)
                    await _audit.RecordAsync(AuditAreas.Staff, user.Email,
                        $"{(isActive ? "Reactivated" : "Deactivated")} the account of {user.DisplayName}.");
                user.IsActive = isActive;
                await _db.SaveChangesAsync();
                return ToDto(user);
            }, IsolationLevel.Serializable);
        }

        /// <summary>
        /// The store must always keep one owner who can sign in. Runs in a serializable transaction, so two
        /// owners removing each other at the same moment cannot both succeed.
        /// </summary>
        private async Task RequireAnotherOwnerAsync(AdminUser user)
        {
            if (user.Role != Roles.Owner) return;
            var another = await _db.AdminUsers.AnyAsync(u =>
                u.Id != user.Id && u.Role == Roles.Owner && u.IsActive && u.PasswordHash != "");
            if (!another) throw new StoreException("The store needs at least one active owner.");
        }

        private async Task<AdminUser> FindAsync(int id) =>
            await _db.AdminUsers.FirstOrDefaultAsync(u => u.Id == id)
                ?? throw new StoreException("Staff member not found.", 404);

        private static string StartInvite(AdminUser user)
        {
            var token = InviteTokens.Create();
            user.InviteTokenHash = InviteTokens.Hash(token);
            user.InviteExpiresAt = DateTime.UtcNow.Add(InviteTokens.Lifetime);
            return token;
        }

        private static string ValidRole(string? role) =>
            Roles.Values.FirstOrDefault(v => string.Equals(v, role?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw new StoreException("Choose a role: Owner, Product Manager or Marketing.");

        private static string Status(AdminUser u) =>
            !u.IsActive ? StaffStatuses.Deactivated
            : u.PasswordHash.Length == 0 ? StaffStatuses.Invited
            : StaffStatuses.Active;

        private static StaffDto ToDto(AdminUser u) => new()
        {
            Id = u.Id,
            Email = u.Email,
            DisplayName = u.DisplayName,
            Role = u.Role,
            Status = Status(u),
            CreatedAt = u.CreatedAt,
            LastLoginAt = u.LastLoginAt,
            InviteExpiresAt = u.InviteExpiresAt
        };
    }
}
