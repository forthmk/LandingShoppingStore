using System.Security.Claims;
using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AureliaAtelier.Api.Repository
{
    public interface IAdminAuthRepository
    {
        Task<LoginResultDto> LoginAsync(LoginRequest request);
        Task<AdminUserDto> GetByIdAsync(int id);
        /// <summary>
        /// The account's current role, or null when the sign-in is no longer valid (deactivated, or signed out by a
        /// new security stamp). Checked on every admin request, so staff changes apply at once.
        /// </summary>
        Task<string?> GetSessionRoleAsync(int id, string? securityStamp);
        /// <summary>Who an invite link is for, so the page can greet them before they choose a password.</summary>
        Task<AdminUserDto> GetInviteAsync(string token);
        /// <summary>Sets the invited person's password, uses up the invite and signs them in.</summary>
        Task<LoginResultDto> AcceptInviteAsync(AcceptInviteRequest request);
        /// <summary>
        /// Creates the first admin from <c>AdminSeed:Email</c> / <c>AdminSeed:Password</c> when there are no admins yet.
        /// Does nothing once any admin exists.
        /// </summary>
        Task EnsureFirstAdminAsync(IConfiguration config, ILogger logger);
    }

    public class AdminAuthRepository : IAdminAuthRepository
    {
        public const int MinPasswordLength = 10;
        public const int MaxPasswordLength = 128;
        /// <summary>Token claim that carries <see cref="AdminUser.SecurityStamp"/>.</summary>
        public const string StampClaim = "stamp";
        private const string SignInFailed = "The email or password is incorrect.";

        private static readonly PasswordHasher<AdminUser> Hasher = new();
        // Verified when the email is unknown, so a wrong email takes as long as a wrong password.
        private static readonly string DummyHash = Hasher.HashPassword(new AdminUser(), "not-a-real-password");

        private readonly AppDbContext _db;
        private readonly AdminTokenSettings _tokens;
        private readonly IAuditRepository _audit;
        public AdminAuthRepository(AppDbContext db, AdminTokenSettings tokens, IAuditRepository audit) { _db = db; _tokens = tokens; _audit = audit; }

        public async Task<LoginResultDto> LoginAsync(LoginRequest r)
        {
            var email = NormalizeEmail(r.Email);
            if (email.Length == 0 || string.IsNullOrEmpty(r.Password))
                throw new StoreException("Enter your email and password.");

            var user = await _db.AdminUsers.FirstOrDefaultAsync(u => u.Email == email && u.IsActive && u.PasswordHash != "");
            if (user == null)
            {
                Hasher.VerifyHashedPassword(new AdminUser(), DummyHash, r.Password);
                throw new StoreException(SignInFailed, 401);
            }

            var result = Hasher.VerifyHashedPassword(user, user.PasswordHash, r.Password);
            if (result == PasswordVerificationResult.Failed)
                throw new StoreException(SignInFailed, 401);
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
                user.PasswordHash = Hasher.HashPassword(user, r.Password);

            _audit.RecordAs(user, AuditAreas.SignIn, user.Email, "Signed in.");
            return await SignInAsync(user);
        }

        private async Task<LoginResultDto> SignInAsync(AdminUser user)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var expires = DateTime.UtcNow.Add(_tokens.Lifetime);
            var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = _tokens.Issuer,
                Audience = _tokens.Audience,
                Expires = expires,
                SigningCredentials = new SigningCredentials(_tokens.SigningKey, SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim(StampClaim, user.SecurityStamp.ToString())
                })
            });

            return new LoginResultDto { Token = token, ExpiresAt = expires, User = ToDto(user) };
        }

        public async Task<AdminUserDto> GetByIdAsync(int id)
        {
            var user = await _db.AdminUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id && u.IsActive)
                ?? throw new StoreException("Your admin account is no longer active.", 401);
            return ToDto(user);
        }

        public async Task<string?> GetSessionRoleAsync(int id, string? securityStamp)
        {
            if (!Guid.TryParse(securityStamp, out var stamp)) return null;
            return await _db.AdminUsers.AsNoTracking()
                .Where(u => u.Id == id && u.IsActive && u.SecurityStamp == stamp)
                .Select(u => u.Role)
                .FirstOrDefaultAsync();
        }

        public async Task<AdminUserDto> GetInviteAsync(string token) => ToDto(await FindInviteAsync(token));

        public async Task<LoginResultDto> AcceptInviteAsync(AcceptInviteRequest r)
        {
            var user = await FindInviteAsync(r.Token);
            var password = r.Password ?? string.Empty;
            if (password.Length < MinPasswordLength || password.Length > MaxPasswordLength)
                throw new StoreException($"Choose a password of {MinPasswordLength} to {MaxPasswordLength} characters.");

            user.PasswordHash = Hasher.HashPassword(user, password);
            user.SecurityStamp = Guid.NewGuid();
            user.InviteTokenHash = null;
            user.InviteExpiresAt = null;
            _audit.RecordAs(user, AuditAreas.Staff, user.Email, "Accepted the invite and set a password.");
            return await SignInAsync(user);
        }

        private async Task<AdminUser> FindInviteAsync(string? token)
        {
            var hash = InviteTokens.Hash(token);
            var now = DateTime.UtcNow;
            return await _db.AdminUsers.FirstOrDefaultAsync(u => u.InviteTokenHash == hash && u.InviteExpiresAt > now && u.IsActive)
                ?? throw new StoreException("This invite link has expired or was already used. Ask a store owner for a new one.");
        }

        public async Task EnsureFirstAdminAsync(IConfiguration config, ILogger logger)
        {
            if (await _db.AdminUsers.AnyAsync()) return;

            var email = NormalizeEmail(config["AdminSeed:Email"]);
            var password = config["AdminSeed:Password"] ?? string.Empty;
            if (email.Length == 0 || password.Length == 0)
            {
                logger.LogWarning("No admin accounts exist. Set AdminSeed:Email and AdminSeed:Password to create the first one.");
                return;
            }
            if (password.Length < MinPasswordLength)
            {
                logger.LogWarning("AdminSeed:Password must be at least {Min} characters. No admin was created.", MinPasswordLength);
                return;
            }

            var user = new AdminUser
            {
                Email = email,
                DisplayName = config["AdminSeed:DisplayName"] ?? "Store Admin",
                Role = Roles.Owner
            };
            user.PasswordHash = Hasher.HashPassword(user, password);
            _db.AdminUsers.Add(user);
            _audit.RecordAs(null, AuditAreas.Staff, email, $"Created the first owner, {user.DisplayName}.");
            await _db.SaveChangesAsync();
            logger.LogInformation("Created the first admin account {Email}.", email);
        }

        internal static string NormalizeEmail(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

        private static AdminUserDto ToDto(AdminUser u) => new() { Id = u.Id, Email = u.Email, DisplayName = u.DisplayName, Role = u.Role };
    }
}
