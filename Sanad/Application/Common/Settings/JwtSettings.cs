namespace Sanad.Application.Common.Settings;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int DefaultLifetimeDays { get; set; } = 1;
    public int RememberMeLifetimeDays { get; set; } = 10;
}
