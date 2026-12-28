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

    /// <summary>Fills in the templates and hands them to the email service that is set up (Gmail or Postmark).</summary>
    public class OrderEmailSender : IOrderEmailSender
    {
        private readonly IEmailService _service;
        private readonly ILogger<OrderEmailSender> _logger;
        public OrderEmailSender(IEmailService service, ILogger<OrderEmailSender> logger) { _service = service; _logger = logger; }

        public Task<bool> SendConfirmationAsync(OrderDto order) => SendAsync(order, "order-confirmation",
            OrderConfirmationEmail.Subject(order), OrderConfirmationEmail.Html(order), OrderConfirmationEmail.Text(order));

        public Task<bool> SendStatusAsync(OrderDto order) => SendAsync(order, "order-status",
            OrderStatusEmail.Subject(order), OrderStatusEmail.Html(order), OrderStatusEmail.Text(order));

        private async Task<bool> SendAsync(OrderDto order, string tag, string subject, string html, string text)
        {
            if (!_service.IsConfigured)
            {
                _logger.LogWarning("No {Tag} email for order {OrderNumber}: no email service is set up.", tag, order.OrderNumber);
                return false;
            }
            if (!IsSingleAddress(order.ShippingInfo.Email))
            {
                _logger.LogWarning("No {Tag} email for order {OrderNumber}: the email address is not valid.", tag, order.OrderNumber);
                return false;
            }

            try
            {
                await _service.SendAsync(new EmailMessage(order.ShippingInfo.Email, subject, html, text, tag, order.OrderNumber));
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send the {Tag} email for order {OrderNumber}.", tag, order.OrderNumber);
                return false;
            }
        }

        /// <summary>Email services read commas as several recipients, so only one plain address may pass.</summary>
        private static bool IsSingleAddress(string email) =>
            email.IndexOfAny(new[] { ',', ';', '<', '>', '"', ' ', '\r', '\n' }) < 0
            && MailAddress.TryCreate(email, out var parsed) && parsed.Address == email;
    }
}
