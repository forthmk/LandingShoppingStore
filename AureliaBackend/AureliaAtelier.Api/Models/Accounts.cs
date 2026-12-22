namespace AureliaAtelier.Api.Models
{
    /// <summary>
    /// Role names stored in <see cref="AdminUser.Role"/> and used in <c>[Authorize(Roles = ...)]</c>.
    /// The combined constants say which roles may use an area. Owners can use everything.
    /// </summary>
    public static class Roles
    {
        public const string Owner = "Owner";
        public const string ProductManager = "ProductManager";
        public const string Marketing = "Marketing";

        public static readonly string[] Values = { Owner, ProductManager, Marketing };

        // ── Who can do what ─────────────────────────────────────────────────
        public const string ManageStaff = Owner;
        public const string ViewAudit = Owner;
        public const string ManageProducts = Owner + "," + ProductManager;
        public const string ManageDiscounts = Owner + "," + Marketing;
        /// <summary>Orders hold shoppers' names, emails and addresses, so Marketing is left out.</summary>
        public const string ManageOrders = Owner + "," + ProductManager;
        /// <summary>Marketing sees the product list so a sale can target one product.</summary>
        public const string ViewProducts = Owner + "," + ProductManager + "," + Marketing;
    }

    /// <summary>Where a staff account is in its life cycle. Derived, not stored.</summary>
    public static class StaffStatuses
    {
        public const string Active = "Active";
        public const string Invited = "Invited";
        public const string Deactivated = "Deactivated";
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
        /// <summary>
        /// ASP.NET Core Identity PasswordHasher (PBKDF2) output. Never the password itself.
        /// Empty until the person accepts their invite, and an empty hash can never sign in.
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        /// <summary>Copied into sign-in tokens. Changing it ends every session the account has open.</summary>
        public Guid SecurityStamp { get; set; } = Guid.NewGuid();
        /// <summary>SHA-256 of the one-time invite token. The token itself is only in the invite link.</summary>
        public string? InviteTokenHash { get; set; }
        public DateTime? InviteExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
    }
}
