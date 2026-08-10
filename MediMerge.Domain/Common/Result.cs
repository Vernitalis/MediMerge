namespace MediMerge.Domain.Common;

public sealed record ErrorContext(
    string Code,
    string Message,
    int StatusCode);

public sealed record Result<T> where T : notnull
{
    private Result(T? value, ErrorContext? error)
    {
        Value = value;
        Error = error;
    }

    public bool IsSuccess => Error is null;
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public ErrorContext? Error { get; }

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(value, null);
    }

    public static Result<T> Failure(ErrorContext error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result<T>(default, error);
    }
}
