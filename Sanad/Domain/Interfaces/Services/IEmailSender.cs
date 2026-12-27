namespace Sanad.Domain.Interfaces.Services;

public interface IEmailSender
{
    Task<bool> SendEmailAsync(
        string toEmail,
        string subject,
        string htmlContent,
        string? plainTextContent = null,
        string? toName = null,
        CancellationToken ct = default);
}
