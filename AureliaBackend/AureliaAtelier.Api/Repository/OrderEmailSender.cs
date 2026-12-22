using System.Net.Mail;
using AureliaAtelier.Api.Models.Dtos;

namespace AureliaAtelier.Api.Repository
{
    public interface IOrderEmailSender
    {
        /// <summary>
        /// Emails the order confirmation to the shopper. Returns whether the email was accepted for delivery.
        /// Never throws: the order is already saved, so an email problem must not fail the checkout.
        /// </summary>
        Task<bool> SendConfirmationAsync(OrderDto order);
        /// <summary>Tells the shopper their order's current status. Same rules as the confirmation.</summary>
        Task<bool> SendStatusAsync(OrderDto order);
    }

    /// <summary>Sends through Postmark's email API (https://postmarkapp.com/developer/api/email-api).</summary>
    public class PostmarkOrderEmailSender : IOrderEmailSender
    {
        private readonly HttpClient _http;
        private readonly PostmarkSettings _settings;
        private readonly ILogger<PostmarkOrderEmailSender> _logger;
        public PostmarkOrderEmailSender(HttpClient http, PostmarkSettings settings, ILogger<PostmarkOrderEmailSender> logger)
        {
            _http = http; _settings = settings; _logger = logger;
        }

        public Task<bool> SendConfirmationAsync(OrderDto order) => SendAsync(order, "order-confirmation",
            OrderConfirmationEmail.Subject(order), OrderConfirmationEmail.Html(order), OrderConfirmationEmail.Text(order));

        public Task<bool> SendStatusAsync(OrderDto order) => SendAsync(order, "order-status",
            OrderStatusEmail.Subject(order), OrderStatusEmail.Html(order), OrderStatusEmail.Text(order));

        private async Task<bool> SendAsync(OrderDto order, string tag, string subject, string html, string text)
        {
            if (!_settings.IsConfigured)
            {
                _logger.LogWarning("No {Tag} email for order {OrderNumber}: Postmark is not configured.", tag, order.OrderNumber);
                return false;
            }
            if (!IsSingleAddress(order.ShippingInfo.Email))
            {
                _logger.LogWarning("No {Tag} email for order {OrderNumber}: the email address is not valid.", tag, order.OrderNumber);
                return false;
            }

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, "email");
                request.Headers.Add("Accept", "application/json");
                request.Headers.Add("X-Postmark-Server-Token", _settings.ServerToken);
                request.Content = JsonContent.Create(new
                {
                    _settings.From,
                    To = order.ShippingInfo.Email,
                    Subject = subject,
                    HtmlBody = html,
                    TextBody = text,
                    Tag = tag,
                    Metadata = new Dictionary<string, string> { ["orderNumber"] = order.OrderNumber },
                    _settings.MessageStream
                }, options: PostmarkJson);

                using var response = await _http.SendAsync(request);
                if (response.IsSuccessStatusCode) return true;

                _logger.LogError("Postmark refused the {Tag} email for order {OrderNumber}: HTTP {Status} {Body}",
                    tag, order.OrderNumber, (int)response.StatusCode, await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send the {Tag} email for order {OrderNumber}.", tag, order.OrderNumber);
            }
            return false;
        }

        // Postmark's field names are PascalCase, so the web default (camelCase) is not used.
        private static readonly System.Text.Json.JsonSerializerOptions PostmarkJson = new();

        /// <summary>Postmark reads commas in To as several recipients, so only one plain address may pass.</summary>
        private static bool IsSingleAddress(string email) =>
            email.IndexOfAny(new[] { ',', ';', '<', '>', '"', ' ', '\r', '\n' }) < 0
            && MailAddress.TryCreate(email, out var parsed) && parsed.Address == email;
    }
}
