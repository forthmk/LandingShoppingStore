using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Authorize(Roles = Roles.ManageOrders)]
    [Route("api/admin/order")]
    public class AdminOrderController : StoreControllerBase
    {
        private readonly IOrderRepository _repo;
        public AdminOrderController(IOrderRepository repo) { _repo = repo; }

        // GET /api/admin/order/getAll?status=Pending&search=camille&page=1
        [HttpGet("getAll")]
        public Task<IActionResult> GetAll([FromQuery] OrderQuery query) => Run(() => _repo.GetPageAsync(query));

        // PUT /api/admin/order/AUR-123456/status   { status: "For Delivery" }
        [HttpPut("{orderNumber}/status")]
        public Task<IActionResult> SetStatus(string orderNumber, [FromBody] SetOrderStatusRequest request) =>
            Run(() => _repo.SetStatusAsync(orderNumber, request.Status));

        // POST /api/admin/order/AUR-123456/checkPayment
        [HttpPost("{orderNumber}/checkPayment")]
        public Task<IActionResult> CheckPayment(string orderNumber) => Run(() => _repo.CheckPaymentAsync(orderNumber));
    }
}
