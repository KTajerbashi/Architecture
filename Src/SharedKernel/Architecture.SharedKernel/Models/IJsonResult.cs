
namespace Architecture.SharedKernel.Models;

public interface IJsonResult<out TData>
{
    TData Data { get; }
    bool IsSuccess { get; }
    string? Message { get; }
}

public class JsonResult<TData> : IJsonResult<TData>
{
    public TData Data { get; set; } = default!;
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}

public static class JsonResult
{
    public static JsonResult<TData> Success<TData>(
        TData data,
        string? message = null)
    {
        return new()
        {
            Data = data,
            IsSuccess = true,
            Message = message
        };
    }

    public static JsonResult<TData> Failed<TData>(
        TData data,
        string? message = null)
    {
        return new()
        {
            Data = data,
            IsSuccess = false,
            Message = message
        };
    }
}
