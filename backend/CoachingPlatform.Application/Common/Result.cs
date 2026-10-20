namespace CoachingPlatform.Application.Common;

/// <summary>
/// Discriminated-union result type. Eliminates exception-driven control flow
/// for expected business failures (validation, not-found, conflict).
/// </summary>
public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public IReadOnlyList<string> Errors { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
        Errors = Array.Empty<string>();
    }

    private Result(string error)
    {
        IsSuccess = false;
        Error = error;
        Errors = [error];
    }

    private Result(IEnumerable<string> errors)
    {
        IsSuccess = false;
        Errors = errors.ToList().AsReadOnly();
        Error = Errors.FirstOrDefault();
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(string error) => new(error);
    public static Result<T> Failure(IEnumerable<string> errors) => new(errors);
}
