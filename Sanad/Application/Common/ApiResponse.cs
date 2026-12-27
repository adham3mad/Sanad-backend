namespace Sanad.Application.Common;

public class ApiResponse
{
    public bool Success { get; init; }
    public string? Message { get; init; }
}

public sealed class ApiResponse<T> : ApiResponse
{
    public T? Data { get; init; }
}
