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
        /// Creates the first admin from <c>AdminSeed:Email</c> / <c>AdminSeed:Password</c> when there are no admins yet.
        /// Does nothing once any admin exists.
        /// </summary>
        Task EnsureFirstAdminAsync(IConfiguration config, ILogger logger);
    }

    public class AdminAuthRepository : IAdminAuthRepository
    {
        public const int MinPasswordLength = 10;
        private const string SignInFailed = "The email or password is incorrect.";

        private static readonly PasswordHasher<AdminUser> Hasher = new();
        // Verified when the email is unknown, so a wrong email takes as long as a wrong password.
        private static readonly string DummyHash = Hasher.HashPassword(new AdminUser(), "not-a-real-password");

        private readonly AppDbContext _db;
        private readonly AdminTokenSettings _tokens;
        public AdminAuthRepository(AppDbContext db, AdminTokenSettings tokens) { _db = db; _tokens = tokens; }

        public async Task<LoginResultDto> LoginAsync(LoginRequest r)
        {
            var email = NormalizeEmail(r.Email);
            if (email.Length == 0 || string.IsNullOrEmpty(r.Password))
                throw new StoreException("Enter your email and password.");

            var user = await _db.AdminUsers.FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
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
                    new Claim(ClaimTypes.Role, user.Role)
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
                Role = Roles.Admin
            };
            user.PasswordHash = Hasher.HashPassword(user, password);
            _db.AdminUsers.Add(user);
            await _db.SaveChangesAsync();
            logger.LogInformation("Created the first admin account {Email}.", email);
        }

        private static string NormalizeEmail(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

        private static AdminUserDto ToDto(AdminUser u) => new() { Email = u.Email, DisplayName = u.DisplayName, Role = u.Role };
    }
}
