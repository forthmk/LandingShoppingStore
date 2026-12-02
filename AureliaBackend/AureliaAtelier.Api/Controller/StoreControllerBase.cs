using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AureliaAtelier.Api.Controller
{
    /// <summary>
    /// Same response shape as the Leave Management API:
    ///   success → { success: true, data }
    ///   failure → { success: false, message }
    /// </summary>
    public abstract class StoreControllerBase : ControllerBase
    {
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
