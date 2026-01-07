using FluentValidation.Results;
using System.Text.Json.Serialization;

namespace CarterBookDemo.Responses;

public class ApiResponse
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Data { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? StatusCode { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Errors { get; set; }

    public static ApiResponse Success(object? data = null, string? message = null, int? statusCode = 200)
    {
        return new ApiResponse
        {
            IsSuccess = true,
            Message = message ?? "操作成功",
            Data = data,
            StatusCode = statusCode
        };
    }

    public static ApiResponse Error(string message, int statusCode = 400, object? errors = null)
    {
        return new ApiResponse
        {
            IsSuccess = false,
            Message = message,
            Data = null,
            StatusCode = statusCode,
            Errors = errors
        };
    }

    public static ApiResponse ValidationError(IEnumerable<ValidationFailure> validationErrors)
    {
        var errorDetails = validationErrors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        return new ApiResponse
        {
            IsSuccess = false,
            Message = "请求数据验证失败",
            Data = null,
            StatusCode = 400,
            Errors = errorDetails
        };
    }
}

// 可选：创建强类型泛型版本
public class ApiResponse<T> : ApiResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public new T? Data { get; set; }

    public static ApiResponse<T> Success(T data, string? message = null, int? statusCode = 200)
    {
        return new ApiResponse<T>
        {
            IsSuccess = true,
            Message = message ?? "操作成功",
            Data = data,
            StatusCode = statusCode
        };
    }
}