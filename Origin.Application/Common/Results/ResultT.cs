using System;
using System.Collections.Generic;
using System.Text;

namespace Origin.Application.Common.Results;

public class Result<T> : Result
{
    private readonly T? _value;

    protected Result(T value) : base(true, Error.None)
    {
        _value = value;
    }

    protected Result(Error error) : base(false, error)
    {
        _value = default;
    }

    public T Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException("No value for failure.");

    public static Result<T> Success(T value) => new(value);

    public static new Result<T> Failure(Error error) => new(error);
}
