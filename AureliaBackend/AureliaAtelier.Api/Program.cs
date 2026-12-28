using System.Security.Claims;
using System.Threading.RateLimiting;
using AureliaAtelier.Api.Controller;
using AureliaAtelier.Api.Data;
using AureliaAtelier.Api.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

var builder = WebApplication.CreateBuilder(args);

// ── Database (EF Core code-first, SQL Server) ───────────────────────────────
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");
// Hosted databases drop connections now and then, so retry.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

builder.Services.AddControllers();

// ── CORS for the React storefront (Vite dev server) ─────────────────────────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173" };
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowStorefront", policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod());
});

// ── Admin sign-in (JWT bearer). Shoppers never sign in. ─────────────────────
var tokenSettings = AdminTokenSettings.FromConfiguration(builder.Configuration);
builder.Services.AddSingleton(tokenSettings);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = tokenSettings.ValidationParameters();
        options.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;
        // Same { success: false, message } shape as every other response.
        options.Events = new JwtBearerEvents
        {
            // The role comes from the database, not the token, so a role change or deactivation applies at once.
            OnTokenValidated = async ctx =>
            {
                var auth = ctx.HttpContext.RequestServices.GetRequiredService<IAdminAuthRepository>();
                int.TryParse(ctx.Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id);
                var role = await auth.GetSessionRoleAsync(id, ctx.Principal?.FindFirstValue(AdminAuthRepository.StampClaim));
                if (role == null) ctx.Fail("This sign-in is no longer valid.");
                else ((ClaimsIdentity)ctx.Principal!.Identity!).AddClaim(new Claim(ClaimTypes.Role, role));
            },
            OnChallenge = async ctx =>
            {
                ctx.HandleResponse();
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await ctx.Response.WriteAsJsonAsync(new { success = false, message = "Please sign in to the admin." });
            },
            OnForbidden = async ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                await ctx.Response.WriteAsJsonAsync(new { success = false, message = "Your role does not allow this. Ask a store owner if you need access." });
            }
        };
    });
builder.Services.AddAuthorization();

// Slows down password guessing: 5 sign-in attempts per minute per IP address.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (ctx, token) =>
        await ctx.HttpContext.Response.WriteAsJsonAsync(
            new { success = false, message = "Too many sign-in attempts. Wait a minute and try again." }, token);
    options.AddPolicy(AuthController.LoginRateLimit, http =>
        RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

// ── Repositories ────────────────────────────────────────────────────────────
builder.Services.AddScoped<IAdminAuthRepository, AdminAuthRepository>();
builder.Services.AddHttpContextAccessor(); // AuditRepository reads who is signed in
builder.Services.AddScoped<IAuditRepository, AuditRepository>();
builder.Services.AddScoped<IStaffRepository, StaffRepository>();
builder.Services.AddScoped<IDiscountRepository, DiscountRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IPromoRepository, PromoRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// ── Order emails ────────────────────────────────────────────────────────────
// Postmark when it is set up (needs a domain), otherwise Brevo (free, no domain).
var postmark = builder.Configuration.GetSection("Postmark").Get<PostmarkSettings>() ?? new PostmarkSettings();
var brevo = builder.Configuration.GetSection("Brevo").Get<BrevoSettings>() ?? new BrevoSettings();
builder.Services.AddSingleton(postmark);
builder.Services.AddSingleton(brevo);
var emailTimeout = TimeSpan.FromSeconds(8); // the shopper is waiting for the checkout response
if (postmark.IsConfigured)
    builder.Services.AddHttpClient<IEmailService, PostmarkEmailService>(http =>
    {
        http.BaseAddress = new Uri(postmark.ApiUrl);
        http.Timeout = emailTimeout;
    });
else
    builder.Services.AddHttpClient<IEmailService, BrevoEmailService>(http =>
    {
        http.BaseAddress = new Uri(brevo.ApiUrl);
        http.Timeout = emailTimeout;
    });
builder.Services.AddScoped<IOrderEmailSender, OrderEmailSender>();

// ── Payments (PayPal: PayPal accounts and cards) ────────────────────────────
var payPal = builder.Configuration.GetSection("PayPal").Get<PayPalSettings>() ?? new PayPalSettings();
builder.Services.AddSingleton(payPal);
builder.Services.AddMemoryCache(); // PayPalClient keeps its access token here
builder.Services.AddHttpClient<IPayPalClient, PayPalClient>(http =>
{
    http.BaseAddress = new Uri(payPal.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(20);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (!postmark.IsConfigured && !brevo.IsConfigured)
    app.Logger.LogWarning("Neither Brevo nor Postmark is set up. Order emails will not be sent.");
if (!payPal.IsConfigured)
    app.Logger.LogWarning("PayPal:ClientId or PayPal:ClientSecret is not set. Shoppers can only choose Cash on Delivery.");
if (tokenSettings.IsEphemeralKey)
    app.Logger.LogWarning("Jwt:SigningKey is not set. Admin sign-ins will end when the API restarts.");

// Creates the first admin from AdminSeed:* when the AdminUsers table is empty.
using (var scope = app.Services.CreateScope())
{
    try
    {
        await scope.ServiceProvider.GetRequiredService<IAdminAuthRepository>()
            .EnsureFirstAdminAsync(app.Configuration, app.Logger);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Could not check for the first admin account. Has `dotnet ef database update` been run?");
    }
}
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseCors("AllowStorefront");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
