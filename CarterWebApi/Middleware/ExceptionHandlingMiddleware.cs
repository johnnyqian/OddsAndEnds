using CarterBookDemo.Exceptions;
using CarterBookDemo.Responses;
using System.Net;
using System.Text.Json;

namespace CarterBookDemo.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "全局异常: {Message}", exception.Message);

        var response = context.Response;
        response.ContentType = "application/json";

        var apiResponse = exception switch
        {
            NotFoundException nf =>
                ApiResponse.Error(nf.Message, (int)HttpStatusCode.NotFound),
            ValidationException ve =>
                ApiResponse.Error("验证失败", (int)HttpStatusCode.BadRequest,
                    new { errors = ve.Errors }),
            _ => _env.IsDevelopment()
                ? ApiResponse.Error($"服务器错误: {exception.Message}",
                    (int)HttpStatusCode.InternalServerError,
                    new { exception.StackTrace, exception.Source })
                : ApiResponse.Error("服务器内部错误",
                    (int)HttpStatusCode.InternalServerError)
        };

        response.StatusCode = apiResponse.StatusCode ?? (int)HttpStatusCode.InternalServerError;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(apiResponse, options);
        await response.WriteAsync(json);
    }
}