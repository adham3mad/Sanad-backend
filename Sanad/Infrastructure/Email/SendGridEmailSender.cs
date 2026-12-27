using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sanad.Application.Common.Settings;
using Sanad.Domain.Interfaces.Services;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Sanad.Infrastructure.Email;

public sealed class SendGridEmailSender : IEmailSender
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<SendGridEmailSender> _logger;

    public SendGridEmailSender(IOptions<EmailSettings> emailOptions, ILogger<SendGridEmailSender> logger)
    {
        _emailSettings = emailOptions.Value;
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(
        string toEmail,
        string subject,
        string htmlContent,
        string? plainTextContent = null,
        string? toName = null,
        CancellationToken ct = default)
    {
        try
        {
            var client = new SendGridClient(_emailSettings.ApiKey);
            var from = new EmailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName);
            var to = new EmailAddress(toEmail, toName);
            var message = MailHelper.CreateSingleEmail(
                from,
                to,
                subject,
                plainTextContent ?? string.Empty,
                htmlContent);

            var response = await client.SendEmailAsync(message, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to send email to {ToEmail}: {StatusCode}", toEmail, response.StatusCode);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {ToEmail}", toEmail);
            return false;
        }
    }
}
