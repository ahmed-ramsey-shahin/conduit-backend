using System.Text.Json.Serialization;

namespace Conduit.Application.Common.Results;

public readonly record struct Success;
public readonly record struct Created;
public readonly record struct Updated;
public readonly record struct Deleted;

public static class Result
{
    public static Success Success => default;
    public static Created Created => default;
    public static Updated Updated => default;
    public static Deleted Deleted => default;
}

public sealed class Result<TValue> : IResult.IResult<TValue>
{
    public bool IsSuccess { get; }
    public bool IsError => !IsSuccess;
    private readonly List<Error>? _errors;
    private readonly TValue? _value;
    [JsonPropertyName("value")]
    public TValue? Payload => _value;
    [JsonIgnore]
    public TValue Value => IsSuccess ? _value! : throw new InvalidOperationException("Result has no value.");
    public List<Error>? Errors => IsSuccess ? [] : _errors;

    [JsonConstructor]
    private Result(TValue? value, List<Error>? errors, bool isSuccess)
    {
        IsSuccess = isSuccess;

        if (isSuccess)
        {
            ArgumentNullException.ThrowIfNull(value);
            _value = value;
            _errors = [];
        }
        else
        {
            ArgumentNullException.ThrowIfNull(errors);

            if (errors.Count == 0)
            {
                throw new ArgumentException("Provide at least one error.", nameof(errors));
            }
            
            _errors = errors;
            _value = default;
        }
    }
    
    private Result(Error error)
    {
        IsSuccess = false;
        _errors = [error];
    }

    private Result(List<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        
        if (errors.Count == 0)
        {
            throw new ArgumentException("Provide at least one error.", nameof(errors));
        }
        
        IsSuccess = false;
        _errors = errors;
    }

    private Result(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        IsSuccess = true;
        _value = value;
    }

    public static implicit operator Result<TValue>(TValue value) => new(value);
    public static implicit operator Result<TValue>(Error error) => new(error);
    public static implicit operator Result<TValue>(List<Error> errors) => new(errors);

    public TNextValue Match<TNextValue>(Func<TValue, TNextValue> onValue, Func<List<Error>?, TNextValue> onError) =>
        IsSuccess ? onValue(_value!) : onError(_errors);
}