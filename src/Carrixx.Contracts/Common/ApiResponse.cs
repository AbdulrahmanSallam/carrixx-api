namespace Carrixx.Contracts.Common;

public sealed class ApiResponse<T>
{
    public bool Success { get; }
    public T? Data { get; }
    public string? Message { get; }
    public IEnumerable<string>? Errors { get; }

    private ApiResponse(bool success, T? data, string? message, IEnumerable<string>? errors)
    {
        Success = success;
        Data = data;
        Message = message;
        Errors = errors;
    }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new(true, data, message, null);

    public static ApiResponse<T> Fail(string message, IEnumerable<string>? errors = null) =>
        new(false, default, message, errors);
}