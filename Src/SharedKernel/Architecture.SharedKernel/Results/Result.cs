namespace Architecture.SharedKernel.Results;

public class Result<T> : Result
{
    private readonly T? _value;

    protected internal Result(T? value, bool isSuccess, ErrorModel error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failed result cannot be accessed.");

    public static implicit operator Result<T>(T value) =>
        value is not null ? Success(value) : Failure<T>(ErrorModel.NullValue);

    public static implicit operator Result<T>(ErrorModel error) => Failure<T>(error);
}
public class Result
{
    protected internal Result(bool isSuccess, ErrorModel error)
    {
        if (isSuccess && error != ErrorModel.None)
        { throw new InvalidOperationException("A successful result cannot carry an error."); }

        if (!isSuccess && error == ErrorModel.None)
        { throw new InvalidOperationException("A failed result must carry an error."); }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public ErrorModel Error { get; }

    public static Result Success() => new(true, ErrorModel.None);

    public static Result Failure(ErrorModel error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(value, true, ErrorModel.None);

    public static Result<T> Failure<T>(ErrorModel error) => new(default, false, error);
}
