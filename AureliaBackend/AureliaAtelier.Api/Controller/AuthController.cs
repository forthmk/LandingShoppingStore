using System.Security.Claims;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;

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
        [Authorize(Roles = Roles.Admin)]
        public Task<IActionResult> Me() => Run(() =>
            _repo.GetByIdAsync(int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0));
    }
}
