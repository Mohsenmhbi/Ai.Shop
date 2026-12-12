namespace Shop.BuildingBlocks.Results;

public class Result
{
    private readonly Error? _error;

    protected Result(Error? error)
    {
        _error = error;
    }

    public bool IsSuccess => _error is null;

    public bool IsFailure => !IsSuccess;

    public Error Error => _error ?? throw new InvalidOperationException("A successful result has no error.");

    public static Result Success()
    {
        return new Result(null);
    }

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result(error);
    }

    public static Result<T> Success<T>(T value)
    {
        return new Result<T>(value, null);
    }

    public static Result<T> Failure<T>(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result<T>(default, error);
    }
}

public sealed class Result<T> : Result
{
    internal Result(T? value, Error? error)
        : base(error)
    {
        Value = value!;
    }

    public T Value
    {
        get => IsSuccess ? field : throw new InvalidOperationException("A failed result has no value.");
        private init;
    }
}
