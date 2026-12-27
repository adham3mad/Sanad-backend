namespace Sanad.Domain.Interfaces.Services;

public sealed record EmailContent(string Subject, string PlainText, string Html);

public interface IEmailTemplateBuilder
{
    EmailContent BuildVerificationEmail(Guid userId, string token);
    EmailContent BuildPasswordResetEmail(Guid userId, string token);
    EmailContent BuildContactUsEmail(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string subject,
        string description);
}
