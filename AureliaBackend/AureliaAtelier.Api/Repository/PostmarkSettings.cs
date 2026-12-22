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
}
