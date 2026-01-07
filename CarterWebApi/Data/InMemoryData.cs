using CarterBookDemo.Models;

namespace CarterBookDemo.Data;

public static class InMemoryData
{
    public static List<Book> GetBooks()
    {
        return new List<Book>
        {
            new()
            {
                Id = 1,
                Title = "C#高级编程",
                Author = "张三",
                ISBN = "9787121000001",
                PublicationYear = 2022,
                Genre = "编程",
                Price = 89.90m,
                StockQuantity = 10
            },
            new()
            {
                Id = 2,
                Title = "ASP.NET Core入门",
                Author = "李四",
                ISBN = "9787121000002",
                PublicationYear = 2021,
                Genre = "编程",
                Price = 69.90m,
                StockQuantity = 5
            },
            new()
            {
                Id = 3,
                Title = "设计模式之美",
                Author = "王五",
                ISBN = "9787121000003",
                PublicationYear = 2020,
                Genre = "软件工程",
                Price = 99.00m,
                StockQuantity = 8
            },
            new()
            {
                Id = 4,
                Title = "微服务架构实践",
                Author = "赵六",
                ISBN = "9787121000004",
                PublicationYear = 2023,
                Genre = "架构",
                Price = 119.00m,
                StockQuantity = 3
            },
            new()
            {
                Id = 5,
                Title = "Carter框架详解",
                Author = "钱七",
                ISBN = "9787121000005",
                PublicationYear = 2024,
                Genre = "编程",
                Price = 79.90m,
                StockQuantity = 15
            }
        };
    }
}