namespace AureliaAtelier.Api.Models.Dtos
{
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AdminUserDto
    {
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
}
