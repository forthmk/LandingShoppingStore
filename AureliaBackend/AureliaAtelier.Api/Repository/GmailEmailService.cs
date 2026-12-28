using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// Gmail settings from the "Gmail" configuration section.
    /// The app password is a secret: set it with user-secrets or the Gmail__AppPassword environment variable, never in appsettings.
    /// </summary>
    public class GmailSettings
    {
        /// <summary>The Gmail address that sends the emails, and that shoppers see and reply to.</summary>
        public string Address { get; set; } = string.Empty;
        /// <summary>A 16-letter app password from myaccount.google.com/apppasswords, not the account's own password.</summary>
        public string AppPassword { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Aurelia Atelier";
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;

        public bool IsConfigured => !string.IsNullOrWhiteSpace(Address) && !string.IsNullOrWhiteSpace(AppPassword);
    }

    /// <summary>Sends from a Gmail account over SMTP. Free and needs no domain, for a demo or a small store.</summary>
    public class GmailEmailService : IEmailService
    {
        // The shopper is waiting for the checkout response.
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

        private readonly GmailSettings _settings;
        private readonly ILogger<GmailEmailService> _logger;
        public GmailEmailService(GmailSettings settings, ILogger<GmailEmailService> logger) { _settings = settings; _logger = logger; }

        public bool IsConfigured => _settings.IsConfigured;

        public async Task SendAsync(EmailMessage message)
        {
            var address = _settings.Address.Trim();
            using var mail = new MimeMessage();
            mail.From.Add(new MailboxAddress(_settings.DisplayName, address));
            mail.To.Add(new MailboxAddress(null, message.To));
            mail.Subject = message.Subject;
            mail.Body = new BodyBuilder { HtmlBody = message.Html, TextBody = message.Text }.ToMessageBody();

            using var timeout = new CancellationTokenSource(Timeout);
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, timeout.Token);
            // Google shows the app password in four groups, and the spaces are often copied with it.
            var password = string.Concat(_settings.AppPassword.Where(c => !char.IsWhiteSpace(c)));
            await smtp.AuthenticateAsync(address, password, timeout.Token);
            await smtp.SendAsync(new SendRequest(mail), timeout.Token);

            // Gmail has accepted the email by now, so a failed goodbye must not report it as unsent.
            try { await smtp.DisconnectAsync(true, timeout.Token); }
            catch (Exception ex) { _logger.LogDebug(ex, "Gmail did not close the connection cleanly."); }
        }
    }
}
