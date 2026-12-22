using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AureliaAtelier.Api.Controller
{
    /// <summary>Admin sign-in. Shoppers do not sign in.</summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : StoreControllerBase
    {
        public const string LoginRateLimit = "admin-login";

        private readonly IAdminAuthRepository _repo;
        public AuthController(IAdminAuthRepository repo) { _repo = repo; }

        // POST /api/auth/login   { email, password }
        [HttpPost("login")]
        [EnableRateLimiting(LoginRateLimit)]
        public Task<IActionResult> Login([FromBody] LoginRequest request) => Run(() => _repo.LoginAsync(request));

        // GET /api/auth/me   (Authorization: Bearer <token>)
        [HttpGet("me")]
        [Authorize]
        public Task<IActionResult> Me() => Run(() => _repo.GetByIdAsync(CurrentAdminId));

        // POST /api/auth/invite/lookup   { token }   (a POST so the token stays out of URLs and server logs)
        [HttpPost("invite/lookup")]
        public Task<IActionResult> LookupInvite([FromBody] InviteLookupRequest request) => Run(() => _repo.GetInviteAsync(request.Token));

        // POST /api/auth/invite/accept   { token, password }
        [HttpPost("invite/accept")]
        public Task<IActionResult> AcceptInvite([FromBody] AcceptInviteRequest request) => Run(() => _repo.AcceptInviteAsync(request));
    }
}
