using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sanad.Application.Common.Settings;
using Sanad.Domain.Interfaces.Services;
using System.Text;
using System.Text.Json;

namespace Sanad.Infrastructure.External;

public sealed class AiApiClient : IAiClient
{
    private readonly HttpClient _httpClient;
    private readonly AiApiSettings _settings;
    private readonly ILogger<AiApiClient> _logger;

    public AiApiClient(
        HttpClient httpClient,
        IOptions<AiApiSettings> settings,
        ILogger<AiApiClient> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<AiApiResponse?> QueryAsync(string query, CancellationToken ct = default)
    {
        if (_httpClient.BaseAddress is null &&
            !Uri.TryCreate(_settings.QueryEndpoint, UriKind.Absolute, out _))
        {
            _logger.LogWarning("AI API BaseUrl is not configured.");
            return new AiApiResponse { response = "AI service is not configured." };
        }

        var payload = new { query };
        using var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync(_settings.QueryEndpoint, content, ct);
        var responseString = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("AI API returned {Status}: {Body}", response.StatusCode, responseString);
            return new AiApiResponse { response = $"AI API error: {response.StatusCode}" };
        }

        try
        {
            return JsonSerializer.Deserialize<AiApiResponse>(responseString);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deserialize AI response");
            return new AiApiResponse { response = "Invalid AI response format" };
        }
    }
}
