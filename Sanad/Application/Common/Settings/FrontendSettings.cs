namespace Sanad.Application.Common.Settings;

public sealed class FrontendSettings
{
    public const string SectionName = "Frontend";

    public string BaseUrl { get; set; } = "https://sanad-legal-ai.netlify.app";
}
