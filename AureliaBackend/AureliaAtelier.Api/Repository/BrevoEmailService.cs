namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// Brevo settings from the "Brevo" configuration section.
    /// The API key is a secret: set it with user-secrets or the Brevo__ApiKey environment variable, never in appsettings.
    /// </summary>
    public class BrevoSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        /// <summary>A sender verified in Brevo. A plain address, such as your-store@gmail.com.</summary>
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = "Aurelia Atelier";
        public string ApiUrl { get; set; } = "https://api.brevo.com/v3/";

        public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey) && !string.IsNullOrWhiteSpace(FromEmail);
    }

    /// <summary>
    /// Sends through Brevo's email API (https://developers.brevo.com/reference/send-transac-email). Free and needs no domain.
    /// With a sender such as a Gmail address, Brevo shows shoppers one of its own addresses, so replies are pointed back to the store.
    /// </summary>
    public class BrevoEmailService : IEmailService
    {
        private readonly HttpClient _http;
        private readonly BrevoSettings _settings;
        public BrevoEmailService(HttpClient http, BrevoSettings settings) { _http = http; _settings = settings; }

        public bool IsConfigured => _settings.IsConfigured;

        public async Task SendAsync(EmailMessage message)
        {
            var store = new { name = _settings.FromName, email = _settings.FromEmail.Trim() };
            using var request = new HttpRequestMessage(HttpMethod.Post, "smtp/email");
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("api-key", _settings.ApiKey.Trim());
            request.Content = JsonContent.Create(new
            {
                sender = store,
                replyTo = store,
                to = new[] { new { email = message.To } },
                subject = message.Subject,
                htmlContent = message.Html,
                textContent = message.Text,
                tags = new[] { message.Tag }
            });

            using var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"Brevo refused the email: HTTP {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        }
    }
}
