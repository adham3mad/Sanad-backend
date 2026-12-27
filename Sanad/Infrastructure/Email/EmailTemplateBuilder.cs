using Microsoft.Extensions.Options;
using Sanad.Application.Common.Settings;
using Sanad.Domain.Interfaces.Services;
using System.Net;

namespace Sanad.Infrastructure.Email;

public sealed class EmailTemplateBuilder : IEmailTemplateBuilder
{
    private readonly FrontendSettings _frontendSettings;

    public EmailTemplateBuilder(IOptions<FrontendSettings> frontendOptions)
    {
        _frontendSettings = frontendOptions.Value;
    }

    public EmailContent BuildVerificationEmail(Guid userId, string token)
    {
        var baseUrl = _frontendSettings.BaseUrl.TrimEnd('/');
        var link = $"{baseUrl}/#/verify_email?userId={userId}&token={Uri.EscapeDataString(token)}";
        var html = $"Please verify your email by clicking <a href='{link}'>here</a>. This link expires in 24 hours.";
        var plain = $"Please verify your email by visiting {link}. This link expires in 24 hours.";

        return new EmailContent("Verify your Fermy account", plain, html);
    }

    public EmailContent BuildPasswordResetEmail(Guid userId, string token)
    {
        var baseUrl = _frontendSettings.BaseUrl.TrimEnd('/');
        var link = $"{baseUrl}/#/reset_password?userId={userId}&token={Uri.EscapeDataString(token)}";
        var html = $"Click <a href='{link}'>here</a> to reset your password. This link expires in 30 minutes.";
        var plain = $"Visit {link} to reset your password. This link expires in 30 minutes.";

        return new EmailContent("Reset your password", plain, html);
    }

    public EmailContent BuildContactUsEmail(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string subject,
        string description)
    {
        var safeFirst = WebUtility.HtmlEncode(firstName);
        var safeLast = WebUtility.HtmlEncode(lastName);
        var safeEmail = WebUtility.HtmlEncode(email);
        var safePhone = WebUtility.HtmlEncode(phoneNumber);
        var safeSubject = WebUtility.HtmlEncode(subject);
        var safeDesc = WebUtility.HtmlEncode(description);

        var html = $"""
            <h3>New Contact Request</h3>
            <p><strong>Name:</strong> {safeFirst} {safeLast}</p>
            <p><strong>Email:</strong> {safeEmail}</p>
            <p><strong>Phone:</strong> {safePhone}</p>
            <p><strong>Subject:</strong> {safeSubject}</p>
            <p><strong>Description:</strong><br />{safeDesc}</p>
            """;

        return new EmailContent(subject, description, html);
    }
}
