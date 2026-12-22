using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    /// <summary>Read only. Entries are written by the repositories that make the changes.</summary>
    [ApiController]
    [Authorize(Roles = Roles.ViewAudit)]
    [Route("api/admin/audit")]
    public class AdminAuditController : StoreControllerBase
    {
        private readonly IAuditRepository _repo;
        public AdminAuditController(IAuditRepository repo) { _repo = repo; }

        // GET /api/admin/audit/getAll?area=Discounts&search=paula&from=2026-12-01T00:00:00Z&before=2026-12-08T00:00:00Z&page=1
        [HttpGet("getAll")]
        public Task<IActionResult> GetAll([FromQuery] AuditQuery query) => Run(() => _repo.GetPageAsync(query));
    }
}
