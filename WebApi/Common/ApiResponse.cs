namespace WebApi.Common;

/// <summary>Non-generic marker so the response filter can detect an already-wrapped result regardless of its <c>Data</c> type.</summary>
public interface IApiResponse
{
    int Code { get; }
    string Message { get; }
}

/// <summary>Standard envelope for successful API responses.</summary>
public sealed class ApiResponse<T> : IApiResponse
{
    public int Code { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }

    public static ApiResponse<T> Success(T? data, string message = "success", int code = 0) =>
        new() { Code = code, Message = message, Data = data };
}
