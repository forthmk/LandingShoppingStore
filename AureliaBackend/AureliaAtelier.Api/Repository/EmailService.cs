namespace AureliaAtelier.Api.Repository
{
    public record EmailMessage(string To, string Subject, string Html, string Text, string Tag, string OrderNumber);

    /// <summary>Delivers one email. Program.cs picks the implementation from the settings that are present.</summary>
    public interface IEmailService
    {
        bool IsConfigured { get; }
        /// <summary>Throws when the service does not accept the email.</summary>
        Task SendAsync(EmailMessage message);
    }
}
