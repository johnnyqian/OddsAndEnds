using Carter;
using CarterBookDemo.Models;
using CarterBookDemo.Responses;
using CarterBookDemo.Services;
using FluentValidation;

namespace CarterBookDemo.Modules;

public class BookModule : CarterModule
{
    public BookModule() : base("/api/books")
    {
        // 统一配置模块
        WithTags("Books");
        IncludeInOpenApi();
        WithDescription("图书管理API");
        WithSummary("提供图书的CRUD操作");

        // 配置速率限制（需要安装Microsoft.AspNetCore.RateLimiting）
        // RequireRateLimiting("fixed");
    }

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // 1. 获取所有图书
        app.MapGet("/", async (IBookService bookService,
            [AsParameters] BookQueryParameters query) =>
        {
            var books = await bookService.GetAllBooksAsync(query);
            return Results.Ok(ApiResponse.Success(books));
        })
        .WithName("GetAllBooks")
        .Produces<ApiResponse<List<Book>>>(200)
        .WithDescription("获取图书列表，支持分页和搜索");

        // 2. 根据ID获取图书
        app.MapGet("/{id:int}", async (int id, IBookService bookService) =>
        {
            var book = await bookService.GetBookByIdAsync(id);
            return book is not null
                ? Results.Ok(ApiResponse.Success(book))
                : Results.NotFound(ApiResponse.Error("图书不存在", 404));
        })
        .WithName("GetBookById")
        .Produces<ApiResponse<Book>>(200)
        .Produces<ApiResponse>(404)
        .WithDescription("根据ID获取图书详情");

        // 3. 创建图书（使用验证）
        app.MapPost("/", async (CreateBookRequest request,
            IValidator<CreateBookRequest> validator,
            IBookService bookService) =>
        {
            // 手动验证（Carter自动验证也可用）
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(
                    ApiResponse.ValidationError(validationResult.Errors));
            }

            var createdBook = await bookService.CreateBookAsync(request);
            return Results.CreatedAtRoute(
                "GetBookById",
                new { id = createdBook.Id },
                ApiResponse.Success(createdBook, "图书创建成功", 201));
        })
        .Accepts<CreateBookRequest>("application/json")
        .WithName("CreateBook")
        .Produces<ApiResponse<Book>>(201)
        .Produces<ApiResponse>(400)
        .WithDescription("创建新图书");

        // 4. 更新图书
        app.MapPut("/{id:int}", async (int id,
            CreateBookRequest request,
            IValidator<CreateBookRequest> validator,
            IBookService bookService) =>
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(
                    ApiResponse.ValidationError(validationResult.Errors));
            }

            var updated = await bookService.UpdateBookAsync(id, request);
            return updated
                ? Results.Ok(ApiResponse.Success(null, "图书更新成功"))
                : Results.NotFound(ApiResponse.Error("图书不存在", 404));
        })
        .WithName("UpdateBook")
        .Produces<ApiResponse>(200)
        .Produces<ApiResponse>(404)
        .WithDescription("更新图书信息");

        // 5. 删除图书
        app.MapDelete("/{id:int}", async (int id, IBookService bookService) =>
        {
            var deleted = await bookService.DeleteBookAsync(id);
            return deleted
                ? Results.Ok(ApiResponse.Success(null, "图书删除成功"))
                : Results.NotFound(ApiResponse.Error("图书不存在", 404));
        })
        .WithName("DeleteBook")
        .Produces<ApiResponse>(200)
        .Produces<ApiResponse>(404)
        .WithDescription("删除图书");

        // 6. 搜索图书
        app.MapGet("/search", async (string keyword, IBookService bookService) =>
        {
            var books = await bookService.SearchBooksAsync(keyword);
            return Results.Ok(ApiResponse.Success(books));
        })
        .WithName("SearchBooks")
        .Produces<ApiResponse<List<Book>>>(200)
        .WithDescription("搜索图书");

        // 7. 获取图书统计
        app.MapGet("/stats", async (IBookService bookService) =>
        {
            var stats = await bookService.GetBookStatsAsync();
            return Results.Ok(ApiResponse.Success(stats));
        })
        .WithName("GetBookStats")
        .Produces<ApiResponse<object>>(200)
        .WithDescription("获取图书统计信息");
    }
}

// 查询参数模型
public class BookQueryParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Author { get; set; }
    public int? MinYear { get; set; }
    public int? MaxYear { get; set; }
}