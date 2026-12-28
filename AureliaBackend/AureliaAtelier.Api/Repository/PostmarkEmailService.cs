using System.Text.Json;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// Postmark settings from the "Postmark" configuration section.
    /// The server token is a secret: set it with user-secrets or the Postmark__ServerToken environment variable, never in appsettings.
    /// </summary>
    public class PostmarkSettings
    {
        public string ServerToken { get; set; } = string.Empty;
        /// <summary>A sender confirmed in Postmark, such as "Aurelia Atelier &lt;orders@example.com&gt;".</summary>
        public string From { get; set; } = string.Empty;
        public string MessageStream { get; set; } = "outbound";
        public string ApiUrl { get; set; } = "https://api.postmarkapp.com/";

        public bool IsConfigured => !string.IsNullOrWhiteSpace(ServerToken) && !string.IsNullOrWhiteSpace(From);
    }

    /// <summary>Sends through Postmark's email API (https://postmarkapp.com/developer/api/email-api). Needs a domain you own.</summary>
    public class PostmarkEmailService : IEmailService
    {
        // Postmark's field names are PascalCase, so the web default (camelCase) is not used.
        private static readonly JsonSerializerOptions PostmarkJson = new();

        private readonly HttpClient _http;
        private readonly PostmarkSettings _settings;
        public PostmarkEmailService(HttpClient http, PostmarkSettings settings) { _http = http; _settings = settings; }

        public bool IsConfigured => _settings.IsConfigured;

        public async Task SendAsync(EmailMessage message)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "email");
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("X-Postmark-Server-Token", _settings.ServerToken);
            request.Content = JsonContent.Create(new
            {
                _settings.From,
                message.To,
                message.Subject,
                HtmlBody = message.Html,
                TextBody = message.Text,
                message.Tag,
                Metadata = new Dictionary<string, string> { ["orderNumber"] = message.OrderNumber },
                _settings.MessageStream
            }, options: PostmarkJson);

            using var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"Postmark refused the email: HTTP {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        }
    }
}
