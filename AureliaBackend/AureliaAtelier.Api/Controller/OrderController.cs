using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Route("api/order")]
    public class OrderController : StoreControllerBase
    {
        private readonly IOrderRepository _repo;
        public OrderController(IOrderRepository repo) { _repo = repo; }

        // POST /api/order/checkout
        [HttpPost("checkout")]
        public Task<IActionResult> Checkout([FromBody] CheckoutRequest request) => Run(() => _repo.CheckoutAsync(request));

        // GET /api/order/AUR-123456?email=camille@example.com
        [HttpGet("{orderNumber}")]
        public Task<IActionResult> Get(string orderNumber, [FromQuery] string email) => Run(async () =>
            await _repo.GetByNumberAsync(orderNumber, email) ?? throw new StoreException("Order not found.", 404));
    }
}
