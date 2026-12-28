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

        // GET /api/order/paypal/config
        [HttpGet("paypal/config")]
        public Task<IActionResult> PayPalConfig() => Run(() => Task.FromResult(_repo.GetPayPalConfig()));

        // POST /api/order/paypal   { cartToken, shippingInfo, deliverySpeed, paymentMethod: "paypal" | "card" }
        [HttpPost("paypal")]
        public Task<IActionResult> StartPayPal([FromBody] CheckoutRequest request) => Run(() => _repo.StartPaymentAsync(request));

        // POST /api/order/paypal/5O190127TN364715T/capture   { cartToken }
        [HttpPost("paypal/{payPalOrderId}/capture")]
        public Task<IActionResult> CapturePayPal(string payPalOrderId, [FromBody] CapturePayPalOrderRequest request) =>
            Run(() => _repo.CapturePaymentAsync(payPalOrderId, request.CartToken));

        // POST /api/order/cashOnDelivery   { cartToken, shippingInfo, deliverySpeed, expectedTotal }
        [HttpPost("cashOnDelivery")]
        public Task<IActionResult> PlaceCashOnDelivery([FromBody] CheckoutRequest request) =>
            Run(() => _repo.PlaceCashOnDeliveryAsync(request));

        // GET /api/order/AUR-123456?email=camille@example.com
        [HttpGet("{orderNumber}")]
        public Task<IActionResult> Get(string orderNumber, [FromQuery] string email) => Run(async () =>
            await _repo.GetByNumberAsync(orderNumber, email) ?? throw new StoreException("Order not found.", 404));
    }
}
