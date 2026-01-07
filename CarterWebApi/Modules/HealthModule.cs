using Carter;
using CarterBookDemo.Responses;

namespace CarterBookDemo.Modules;

public class HealthModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // 手动定义路由前缀
        var group = app.MapGroup("/api");

        // 配置组的通用属性
        group.WithTags("Health");
        group.WithDescription("健康检查和系统信息API");

        // 健康检查端点
        group.MapGet("/health", () =>
        {
            var healthStatus = new
            {
                status = "Healthy",
                timestamp = DateTime.UtcNow,
                service = "Book API",
                version = "1.0.0"
            };

            return Results.Ok(ApiResponse.Success(healthStatus));
        });

        // 系统信息
        group.MapGet("/system/info", () =>
        {
            var info = new
            {
                environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                machine = Environment.MachineName,
                os = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
                framework = Environment.Version.ToString()
            };

            return Results.Ok(ApiResponse.Success(info));
        });
    }
}