using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    [ApiController]
    [Authorize(Roles = Roles.ManageStaff)]
    [Route("api/admin/staff")]
    public class AdminStaffController : StoreControllerBase
    {
        private readonly IStaffRepository _repo;
        public AdminStaffController(IStaffRepository repo) { _repo = repo; }

        // GET /api/admin/staff/getAll
        [HttpGet("getAll")]
        public Task<IActionResult> GetAll() => Run(() => _repo.GetAllAsync());

        // POST /api/admin/staff/invite   { email, displayName, role: "Marketing" }
        [HttpPost("invite")]
        public Task<IActionResult> Invite([FromBody] InviteStaffRequest request) => Run(() => _repo.InviteAsync(request));

        // POST /api/admin/staff/3/invite   (new link for someone who has not joined yet)
        [HttpPost("{id:int}/invite")]
        public Task<IActionResult> RenewInvite(int id) => Run(() => _repo.RenewInviteAsync(id));

        // PUT /api/admin/staff/3/role   { role: "ProductManager" }
        [HttpPut("{id:int}/role")]
        public Task<IActionResult> SetRole(int id, [FromBody] SetStaffRoleRequest request) =>
            Run(() => _repo.SetRoleAsync(id, request.Role, CurrentAdminId));

        // PUT /api/admin/staff/3/active   { isActive: false }
        [HttpPut("{id:int}/active")]
        public Task<IActionResult> SetActive(int id, [FromBody] SetStaffActiveRequest request) =>
            Run(() => _repo.SetActiveAsync(id, request.IsActive, CurrentAdminId));
    }
}
