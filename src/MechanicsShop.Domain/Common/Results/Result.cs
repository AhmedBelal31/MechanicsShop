using System.Runtime.CompilerServices;

namespace MechanicShop.Domain.Common.Results;

public static class Result
{
    public static Success Success => default;
    public static Created Created => default;
    public static Deleted Deleted => default;
    public static Updated Updated => default;
}

[Union]
public readonly struct Result<TValue> : Result<TValue>.IUnionMembers
{
    private readonly object? _case;

    public Result(TValue value) => _case = value;

    public Result(List<Error> errors) => _case = errors;

    public interface IUnionMembers : IUnion
    {
        static Result<TValue> Create(TValue value) => new(value);
        static Result<TValue> Create(List<Error> errors) => new(errors);
    }

    object? IUnion.Value => _case;

    public TValue Value => _case is not List<Error> && _case is TValue value ? value : default!;

    public bool IsSuccess => this is not List<Error> && this is TValue;
    public bool IsError => this is List<Error>;
    public List<Error> Errors => this is List<Error> errors ? errors : [];
    public Error TopError => this is List<Error> { Count: > 0 } errors ? errors[0] : default;

    public TNextValue Match<TNextValue>(Func<TValue, TNextValue> onValue, Func<List<Error>, TNextValue> onError)
        => this switch
        {
            List<Error> errors => onError(errors),
            TValue value => onValue(value),
            null => throw new InvalidOperationException("The result has no active case.")
        };

    public static implicit operator Result<TValue>(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<TValue>(value);
    }

    public static implicit operator Result<TValue>(Error error)
        => new Result<TValue>([error]);

    public static implicit operator Result<TValue>(List<Error> errors)
    {
        if (errors is null || errors.Count == 0)
        {
            throw new ArgumentException("Provide at least one error.", nameof(errors));
        }

        return new Result<TValue>(errors);
    }
}

public readonly record struct Success;
public readonly record struct Created;
public readonly record struct Deleted;
public readonly record struct Updated;
