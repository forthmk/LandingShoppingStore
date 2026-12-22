namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// PayPal settings from the "PayPal" configuration section.
    /// The client secret is a secret: set it with user-secrets or the PayPal__ClientSecret environment variable, never in appsettings.
    /// </summary>
    public class PayPalSettings
    {
        public const string Sandbox = "sandbox";
        public const string Live = "live";

        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        /// <summary>"sandbox" takes test payments only. "live" takes real money.</summary>
        public string Environment { get; set; } = Sandbox;
        /// <summary>Only for tests. Empty uses PayPal's address for the environment.</summary>
        public string ApiUrl { get; set; } = string.Empty;

        public bool IsLive => string.Equals(Environment, Live, StringComparison.OrdinalIgnoreCase);
        public bool IsConfigured => !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);
        public string BaseUrl => !string.IsNullOrWhiteSpace(ApiUrl) ? ApiUrl
            : IsLive ? "https://api-m.paypal.com/" : "https://api-m.sandbox.paypal.com/";
    }
}
