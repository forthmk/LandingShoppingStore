using System.Security.Claims;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AureliaAtelier.Api.Controller
{
    /// <summary>
    /// Same response shape as the Leave Management API:
    ///   success → { success: true, data }
    ///   failure → { success: false, message }
    /// </summary>
    public abstract class StoreControllerBase : ControllerBase
    {
        /// <summary>Id of the signed-in staff member, or 0 when nobody is signed in.</summary>
        protected int CurrentAdminId =>
            int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

        protected async Task<IActionResult> Run<T>(Func<Task<T>> action)
        {
            try
            {
                var data = await action();
                return Ok(new { success = true, data });
            }
            catch (StoreException ex)
            {
                return StatusCode(ex.StatusCode, new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<StoreControllerBase>>();
                logger.LogError(ex, "Unhandled store API error");
                return StatusCode(500, new { success = false, message = "Something went wrong. Please try again." });
            }
        }
    }
}
