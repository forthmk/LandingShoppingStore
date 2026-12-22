using AureliaAtelier.Api.Models;
using Microsoft.AspNetCore.Authorization;
using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Authorize(Roles = Roles.ViewProducts)]
    [Route("api/admin/product")]
    public class AdminProductController : StoreControllerBase
    {
        private readonly IProductRepository _repo;
        public AdminProductController(IProductRepository repo) { _repo = repo; }

        // GET /api/admin/product/getAll?department=Women&category=Tops%20%26%20Shirts&search=silk
        [HttpGet("getAll")]
        public Task<IActionResult> GetAll([FromQuery] AdminProductQuery query) => Run(() => _repo.GetAllForAdminAsync(query));

        // POST /api/admin/product   { title, department, category, price, imageUrl, sizes: [], colors: [{ name, hex }], ... }
        [HttpPost]
        [Authorize(Roles = Roles.ManageProducts)]
        public Task<IActionResult> Create([FromBody] CreateProductRequest request) => Run(() => _repo.CreateAsync(request));

        // DELETE /api/admin/product/aur-w-05
        [HttpDelete("{code}")]
        [Authorize(Roles = Roles.ManageProducts)]
        public Task<IActionResult> Delete(string code) => Run(() => _repo.DeleteAsync(code));
    }
}
