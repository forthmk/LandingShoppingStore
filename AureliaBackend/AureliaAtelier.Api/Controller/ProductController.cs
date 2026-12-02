using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Route("api/product")]
    public class ProductController : StoreControllerBase
    {
        private readonly IProductRepository _repo;
        public ProductController(IProductRepository repo) { _repo = repo; }

        // GET /api/product/getAll?department=Women&category=Pants%20%26%20Trousers&search=silk&sort=price-asc
        [HttpGet("getAll")]
        public Task<IActionResult> GetAll([FromQuery] ProductQuery query) => Run(() => _repo.GetAllAsync(query));

        // GET /api/product/bestSellers?department=Men
        [HttpGet("bestSellers")]
        public Task<IActionResult> BestSellers([FromQuery] string? department) => Run(() => _repo.GetBestSellersAsync(department));

        // GET /api/product/getById/aur-w-01
        [HttpGet("getById/{code}")]
        public Task<IActionResult> GetById(string code) => Run(async () =>
            await _repo.GetByCodeAsync(code) ?? throw new StoreException("Product not found.", 404));

        // GET /api/product/departments
        [HttpGet("departments")]
        public Task<IActionResult> Departments() => Run(() => _repo.GetDepartmentsAsync());

        // GET /api/product/categories
        [HttpGet("categories")]
        public Task<IActionResult> Categories() => Run(() => _repo.GetCategoriesAsync());
    }
}
