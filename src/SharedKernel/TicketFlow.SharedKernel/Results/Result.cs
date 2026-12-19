using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.SharedKernel.Results;

public abstract class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public ResultType ResultType { get; }
    public Error? Error { get; }

    protected Result(bool isSuccess, ResultType resultType, Error? error = null)
    {
        if (isSuccess && error is not null)
            throw new InvalidOperationException("you can't read the error value of a failed result");

        if (!isSuccess && error is null)
            throw new InvalidOperationException("you must have an error value of a failed result");

        IsSuccess = isSuccess;
        ResultType = resultType;
        Error = error;
    }

    public static Result Ok() => new SuccessResult(ResultType.Ok);
    public static Result Created() => new SuccessResult(ResultType.Created);
    public static Result NoContent() => new SuccessResult(ResultType.NoContent);
    public static Result BadRequest(Error error) => new FailureResult(error, ResultType.BadRequest);
    public static Result NotFound(Error error) => new FailureResult(error, ResultType.NotFound);
    public static Result Conflict(Error error) => new FailureResult(error, ResultType.Conflict);
    public static Result Authentication(Error error) => new FailureResult(error, ResultType.Authentication);
    public static Result Authorization(Error error) => new FailureResult(error, ResultType.Authorization);
    public static Result Forbidden(Error error) => new FailureResult(error, ResultType.Forbidden);

    public static implicit operator Result(Error error) =>
        error.Type switch
        {
            ErrorType.Validation => BadRequest(error),
            ErrorType.NotFound => NotFound(error),
            ErrorType.Conflict => Conflict(error),
            ErrorType.Authentication => Authentication(error),
            ErrorType.Authorization => Authorization(error),
            ErrorType.Forbidden => Forbidden(error),
            _ => BadRequest(error)
        };
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T? value, bool isSuccess, ResultType resultType, Error? error = null) : base(isSuccess, resultType, error)
    {
        _value = value;
    }

    public T Value => IsSuccess ? _value! : throw new InvalidOperationException("Result is successful and cannot have value");

    public static Result<T> Ok(T value) => new (value, true, ResultType.Ok);
    public static Result<T> Created(T value) => new(value, true, ResultType.Created);
    public new static Result<T> NoContent() => new(default, true, ResultType.NoContent);
    public new static Result<T> BadRequest(Error error) => new(default, false, ResultType.BadRequest, error);
    public new static Result<T> NotFound(Error error) => new(default, false, ResultType.NotFound, error);
    public new static Result<T> Conflict(Error error) => new(default, false, ResultType.Conflict, error);
    public new static Result<T> Authentication(Error error) => new(default, false, ResultType.Authentication, error);
    public new static Result<T> Authorization(Error error) => new(default, false, ResultType.Authorization, error);
    public new static Result<T> Forbidden(Error error) => new(default, false, ResultType.Forbidden, error);

    public static implicit operator Result<T>(T value) => Ok(value);

    public static implicit operator Result<T>(Error error) =>
        error.Type switch
        {
            ErrorType.Validation => BadRequest(error),
            ErrorType.NotFound => NotFound(error),
            ErrorType.Conflict => Conflict(error),
            ErrorType.Authentication => Authentication(error),
            ErrorType.Authorization => Authorization(error),
            ErrorType.Forbidden => Forbidden(error),
            _ => BadRequest(error)
        };
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int PageNumber, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => PageNumber < TotalPages;
}

public sealed class SuccessResult(ResultType type) : Result(true, type)
{
}

public sealed class FailureResult(Error error, ResultType type) : Result(false, type, error)
{
}
