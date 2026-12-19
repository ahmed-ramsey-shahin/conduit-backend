namespace Conduit.Application.Common.Results;

public interface IResult
{
    List<Error>? Errors { get; }
    bool IsSuccess { get; }
    bool IsError { get; }
    
    public interface IResult<TValue> : IResult
    {
        TValue Value { get; }
    }
}