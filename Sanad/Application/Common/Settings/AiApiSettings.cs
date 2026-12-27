namespace Sanad.Application.Common.Settings;

public sealed class AiApiSettings
{
    public const string SectionName = "AiApi";

    public string BaseUrl { get; set; } = string.Empty;
    public string QueryEndpoint { get; set; } = "/api/v1/data/query/1";
}
