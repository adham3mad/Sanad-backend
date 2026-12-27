namespace Sanad.Application.Common.Settings;

public sealed class EmailSettings
{
    public const string SectionName = "SendGrid";

    public string ApiKey { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SupportEmail { get; set; } = "care@firmy.tech";
    public string SupportName { get; set; } = "Firmy Support";
}
