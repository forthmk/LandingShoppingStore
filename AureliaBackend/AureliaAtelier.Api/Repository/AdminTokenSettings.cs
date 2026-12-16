using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// Signing settings for admin sign-in tokens, read once at startup from <c>Jwt:*</c>.
    /// In production set <c>Jwt__SigningKey</c> (32+ characters). Without it a random key is made
    /// for this process only, so admins must sign in again after every restart.
    /// </summary>
    public class AdminTokenSettings
    {
        public const int MinKeyLength = 32;

        public string Issuer { get; init; } = "AureliaAtelier.Api";
        public string Audience { get; init; } = "aurelia-admin";
        public TimeSpan Lifetime { get; init; } = TimeSpan.FromHours(8);
        public SymmetricSecurityKey SigningKey { get; init; } = null!;
        public bool IsEphemeralKey { get; init; }

        public static AdminTokenSettings FromConfiguration(IConfiguration config)
        {
            var configured = config["Jwt:SigningKey"];
            var ephemeral = string.IsNullOrWhiteSpace(configured);
            if (!ephemeral && configured!.Length < MinKeyLength)
                throw new InvalidOperationException($"Jwt:SigningKey must be at least {MinKeyLength} characters.");

            var keyBytes = ephemeral ? RandomNumberGenerator.GetBytes(64) : Encoding.UTF8.GetBytes(configured!);
            var hours = config.GetValue<double?>("Jwt:LifetimeHours") ?? 8;

            return new AdminTokenSettings
            {
                Issuer = config["Jwt:Issuer"] ?? "AureliaAtelier.Api",
                Audience = config["Jwt:Audience"] ?? "aurelia-admin",
                Lifetime = TimeSpan.FromHours(Math.Clamp(hours, 0.25, 24)),
                SigningKey = new SymmetricSecurityKey(keyBytes),
                IsEphemeralKey = ephemeral
            };
        }

        public TokenValidationParameters ValidationParameters() => new()
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = true,
            ValidAudience = Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = SigningKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    }
}
