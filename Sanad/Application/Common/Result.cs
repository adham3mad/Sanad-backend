namespace Sanad.Application.Common;

public enum ErrorType
{
    None,
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden,
    Failure
}

public class Result
{
    public bool IsSuccess { get; }
    public string? Message { get; }
    public ErrorType ErrorType { get; }

    protected Result(bool isSuccess, string? message, ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Message = message;
        ErrorType = errorType;
    }

    public static Result Success(string? message = null) =>
        new(true, message, ErrorType.None);

    public static Result Failure(string message, ErrorType errorType = ErrorType.Failure) =>
        new(false, message, errorType);
}

public class Result<T> : Result
{
    public T? Data { get; }

    private Result(bool isSuccess, T? data, string? message, ErrorType errorType)
        : base(isSuccess, message, errorType)
    {
        Data = data;
    }

    public static Result<T> Success(T data, string? message = null) =>
        new(true, data, message, ErrorType.None);

    public static new Result<T> Failure(string message, ErrorType errorType = ErrorType.Failure) =>
        new(false, default, message, errorType);
}
