namespace AureliaAtelier.Api.Models.Dtos
{
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AdminUserDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class LoginResultDto
    {
        /// <summary>Bearer token for the Authorization header.</summary>
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public AdminUserDto User { get; set; } = new();
    }

    // ── Invites ─────────────────────────────────────────────────────────────
    public class InviteLookupRequest
    {
        /// <summary>The one-time token from the invite link.</summary>
        public string Token { get; set; } = string.Empty;
    }

    public class AcceptInviteRequest
    {
        public string Token { get; set; } = string.Empty;
        /// <summary>The password the new staff member chooses (10+ characters).</summary>
        public string Password { get; set; } = string.Empty;
    }

    // ── Staff (owner only) ──────────────────────────────────────────────────
    public class StaffDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        /// <summary>Active | Invited | Deactivated</summary>
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime? InviteExpiresAt { get; set; }
    }

    public class InviteStaffRequest
    {
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        /// <summary>Owner | ProductManager | Marketing</summary>
        public string Role { get; set; } = string.Empty;
    }

    public class StaffInviteDto
    {
        public StaffDto Staff { get; set; } = new();
        /// <summary>Goes into the invite link. Returned once and never stored in readable form.</summary>
        public string InviteToken { get; set; } = string.Empty;
    }

    public class SetStaffRoleRequest
    {
        public string Role { get; set; } = string.Empty;
    }

    public class SetStaffActiveRequest
    {
        public bool IsActive { get; set; }
    }
}
