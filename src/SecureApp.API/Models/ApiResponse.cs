using System.Collections.Generic;

namespace SecureApp.API.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public int StatusCode { get; set; }

    public ApiResponse()
    {
    }

    public ApiResponse(bool success, string? message, T? data, List<string>? errors, int statusCode)
    {
        Success = success;
        Message = message;
        Data = data;
        Errors = errors;
        StatusCode = statusCode;
    }

    public static ApiResponse<T> CreateSuccess(T data, string message = "Operation completed successfully.", int statusCode = 200)
    {
        return new ApiResponse<T>(true, message, data, null, statusCode);
    }

    public static ApiResponse<T> CreateFailure(List<string> errors, string message = "An error occurred.", int statusCode = 400)
    {
        return new ApiResponse<T>(false, message, default, errors, statusCode);
    }

    public static ApiResponse<T> CreateFailure(string error, string message = "An error occurred.", int statusCode = 400)
    {
        return new ApiResponse<T>(false, message, default, new List<string> { error }, statusCode);
    }
}
