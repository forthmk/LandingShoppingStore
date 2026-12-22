using AureliaAtelier.Api.Models;
using Microsoft.AspNetCore.Authorization;
using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Authorize(Roles = Roles.ManageDiscounts)]
    [Route("api/admin/discount")]
    public class AdminDiscountController : StoreControllerBase
    {
        private readonly IDiscountRepository _repo;
        public AdminDiscountController(IDiscountRepository repo) { _repo = repo; }

        // GET /api/admin/discount/getAll
        [HttpGet("getAll")]
        public Task<IActionResult> GetAll() => Run(() => _repo.GetAllAsync());

        // POST /api/admin/discount   { name: "Christmas Holiday Sale", percent: 20, scope: "All", target, startDate: "2026-12-20", endDate: "2026-12-26" }
        [HttpPost]
        public Task<IActionResult> Create([FromBody] CreateDiscountRequest request) => Run(() => _repo.CreateAsync(request));

        // PUT /api/admin/discount/3/active   { isActive: false }
        [HttpPut("{id:int}/active")]
        public Task<IActionResult> SetActive(int id, [FromBody] SetDiscountActiveRequest request) =>
            Run(() => _repo.SetActiveAsync(id, request.IsActive));

        // DELETE /api/admin/discount/3
        [HttpDelete("{id:int}")]
        public Task<IActionResult> Delete(int id) => Run(() => _repo.DeleteAsync(id));
    }
}
