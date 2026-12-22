using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>One-time staff invite tokens. Only the hash is stored, so a database copy cannot be used to join.</summary>
    public static class InviteTokens
    {
        public static readonly TimeSpan Lifetime = TimeSpan.FromDays(3);

        public static string Create() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));

        public static string Hash(string? token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token ?? string.Empty)));
    }
}
