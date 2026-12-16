using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Route("api/wishlist/{token:guid}")]
    public class WishlistController : StoreControllerBase
    {
        private readonly IWishlistRepository _repo;
        public WishlistController(IWishlistRepository repo) { _repo = repo; }

        // GET /api/wishlist/{token}   → ["aur-w-01", ...]
        [HttpGet]
        public Task<IActionResult> Get(Guid token) => Run(() => _repo.GetAsync(token));

        // POST /api/wishlist/{token}/toggle/aur-w-01
        [HttpPost("toggle/{productCode}")]
        public Task<IActionResult> Toggle(Guid token, string productCode) => Run(() => _repo.ToggleAsync(token, productCode));
    }
}
