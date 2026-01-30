namespace LogoAdapter.Api.Application.DTOs;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public string? ErrorCode { get; set; }

    public static ApiResponse<T> SuccessResult(T data, string? message = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    public static ApiResponse<T> ErrorResult(string errorCode, string message)
    {
        return new ApiResponse<T>
        {
            Success = false,
            ErrorCode = errorCode,
            Message = message
        };
    }
}

public class ApiResponse : ApiResponse<object>
{
    public static ApiResponse CreateSuccess(string? message = null)
    {
        return new ApiResponse
        {
            Success = true,
            Message = message
        };
    }

    public static ApiResponse CreateError(string errorCode, string message)
    {
        return new ApiResponse
        {
            Success = false,
            ErrorCode = errorCode,
            Message = message
        };
    }
}
