namespace AureliaAtelier.Api.Models
{
    /// <summary>Role names used in tokens and <c>[Authorize(Roles = ...)]</c>.</summary>
    public static class Roles
    {
        public const string Admin = "Admin";
    }

    /// <summary>
    /// A staff account that can sign in to the store admin. Shoppers never have accounts:
    /// they browse, use the bag and check out as guests.
    /// </summary>
    public class AdminUser
    {
        public int Id { get; set; }
        /// <summary>Stored lower-case.</summary>
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        /// <summary>ASP.NET Core Identity PasswordHasher (PBKDF2) output. Never the password itself.</summary>
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = Roles.Admin;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
    }
}
