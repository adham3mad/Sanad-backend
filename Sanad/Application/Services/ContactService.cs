using Microsoft.Extensions.Options;
using Sanad.Application.Common;
using Sanad.Application.Common.Settings;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Domain.Interfaces.Services;

namespace Sanad.Application.Services;

public sealed class ContactService : IContactService
{
    private readonly IEmailSender _emailSender;
    private readonly IEmailTemplateBuilder _emailTemplateBuilder;
    private readonly EmailSettings _emailSettings;

    public ContactService(
        IEmailSender emailSender,
        IEmailTemplateBuilder emailTemplateBuilder,
        IOptions<EmailSettings> emailOptions)
    {
        _emailSender = emailSender;
        _emailTemplateBuilder = emailTemplateBuilder;
        _emailSettings = emailOptions.Value;
    }

    public async Task<Result> SubmitContactRequestAsync(ContactUsDto dto, CancellationToken ct = default)
    {
        var emailContent = _emailTemplateBuilder.BuildContactUsEmail(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.PhoneNumber,
            dto.Subject,
            dto.Description);

        var sent = await _emailSender.SendEmailAsync(
            _emailSettings.SupportEmail,
            emailContent.Subject,
            emailContent.Html,
            emailContent.PlainText,
            _emailSettings.SupportName,
            ct);

        return sent
            ? Result.Success("Your message has been received. We will contact you soon.")
            : Result.Failure("Failed to send email. Please try again later.", ErrorType.Failure);
    }
}
