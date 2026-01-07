# Carter Demo Project

这是一个使用Carter框架构建的ASP.NET Core模块化Web应用示例。

## 项目结构

```
CarterBookDemo/
├── CarterBookDemo.csproj
├── Program.cs
├── appsettings.json
├── Properties/
│   └── launchSettings.json
├── Modules/
│   ├── BookModule.cs
│   └── HealthModule.cs
├── Models/
│   ├── Book.cs
│   └── CreateBookRequest.cs
├── Services/
│   ├── IBookService.cs
│   └── BookService.cs
├── Validators/
│   └── CreateBookRequestValidator.cs
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Responses/
│   └── ApiResponse.cs
├── Exceptions/
│   └── NotFoundException.cs
└── Data/
    └── InMemoryData.cs
```
