using Carter;
using CarterBookDemo.Middleware;
using CarterBookDemo.Services;
using CarterBookDemo.Validators;
using FluentValidation;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 配置Serilog日志
Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

builder.Host.UseSerilog();

// 添加服务
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Book API with Carter", Version = "v1" });
});

// 添加Carter
builder.Services.AddCarter();

// 注册业务服务
builder.Services.AddSingleton<IBookService, BookService>();

// 注册FluentValidation验证器（自动发现程序集内所有验证器）
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookRequestValidator>();

// 配置CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// 中间件管道配置
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseCors("AllowAll");
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 映射Carter模块
app.MapCarter();

app.Run();