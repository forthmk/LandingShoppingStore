using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Route("api/promo")]
    public class PromoController : StoreControllerBase
    {
        private readonly IPromoRepository _repo;
        public PromoController(IPromoRepository repo) { _repo = repo; }

        // POST /api/promo/validate   { code }
        [HttpPost("validate")]
        public Task<IActionResult> Validate([FromBody] PromoRequest request) => Run(async () =>
        {
            var promo = await _repo.FindValidAsync(request.Code)
                ?? throw new StoreException("Invalid code. Use AURELIA15 for 15% off.");
            return new AppliedPromoDto { Code = promo.Code, Rate = promo.DiscountRate, Description = promo.Description };
        });
    }
}
