using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AureliaAtelier.Api.Controller
{
    /// <summary>
    /// Guards admin endpoints until the store has real staff logins.
    /// The caller must send the <c>X-Admin-Key</c> header matching <c>Admin:ApiKey</c> in configuration
    /// (in production, the <c>Admin__ApiKey</c> environment variable). With no key configured,
    /// admin endpoints stay closed.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AdminKeyAttribute : Attribute, IAsyncActionFilter
    {
        public const string HeaderName = "X-Admin-Key";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var config = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var expected = config["Admin:ApiKey"];

            if (string.IsNullOrWhiteSpace(expected))
            {
                context.Result = new ObjectResult(new { success = false, message = "Admin access is not set up on this server. Set Admin:ApiKey first." })
                { StatusCode = StatusCodes.Status503ServiceUnavailable };
                return;
            }

            var given = context.HttpContext.Request.Headers[HeaderName].ToString();
            if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given), Encoding.UTF8.GetBytes(expected)))
            {
                context.Result = new ObjectResult(new { success = false, message = "The admin key is missing or incorrect." })
                { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            await next();
        }
    }
}
