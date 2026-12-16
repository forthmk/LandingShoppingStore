using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    /// <summary>Guest shopping bag, identified by the token the storefront keeps in localStorage.</summary>
    [ApiController]
    [Route("api/cart/{token:guid}")]
    public class CartController : StoreControllerBase
    {
        private readonly ICartRepository _repo;
        public CartController(ICartRepository repo) { _repo = repo; }

        // GET /api/cart/{token}
        [HttpGet]
        public Task<IActionResult> Get(Guid token) => Run(() => _repo.GetAsync(token));

        // POST /api/cart/{token}/items   { productId, size, colorName, quantity }
        [HttpPost("items")]
        public Task<IActionResult> AddItem(Guid token, [FromBody] AddCartItemRequest request) =>
            Run(() => _repo.AddItemAsync(token, request));

        // PUT /api/cart/{token}/items/{cartItemId}   { quantity }   (0 removes)
        [HttpPut("items/{cartItemId:int}")]
        public Task<IActionResult> UpdateItem(Guid token, int cartItemId, [FromBody] UpdateCartItemRequest request) =>
            Run(() => _repo.UpdateItemAsync(token, cartItemId, request.Quantity));

        // DELETE /api/cart/{token}/items/{cartItemId}
        [HttpDelete("items/{cartItemId:int}")]
        public Task<IActionResult> RemoveItem(Guid token, int cartItemId) =>
            Run(() => _repo.RemoveItemAsync(token, cartItemId));

        // POST /api/cart/{token}/promo   { code }
        [HttpPost("promo")]
        public Task<IActionResult> ApplyPromo(Guid token, [FromBody] PromoRequest request) =>
            Run(() => _repo.ApplyPromoAsync(token, request.Code));

        // DELETE /api/cart/{token}/promo
        [HttpDelete("promo")]
        public Task<IActionResult> RemovePromo(Guid token) => Run(() => _repo.RemovePromoAsync(token));

        // DELETE /api/cart/{token}
        [HttpDelete]
        public Task<IActionResult> Clear(Guid token) => Run(() => _repo.ClearAsync(token));
    }
}
