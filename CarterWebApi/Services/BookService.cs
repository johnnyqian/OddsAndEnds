using CarterBookDemo.Data;
using CarterBookDemo.Exceptions;
using CarterBookDemo.Models;
using CarterBookDemo.Modules;

namespace CarterBookDemo.Services;

public class BookService : IBookService
{
    private readonly List<Book> _books = InMemoryData.GetBooks();
    private int _nextId = 6; // 从示例数据的下一个ID开始

    public async Task<List<Book>> GetAllBooksAsync(BookQueryParameters? query = null)
    {
        await Task.Delay(50); // 模拟异步操作

        var books = _books.AsQueryable();

        if (query != null)
        {
            if (!string.IsNullOrEmpty(query.Author))
                books = books.Where(b => b.Author.Contains(query.Author));

            if (query.MinYear.HasValue)
                books = books.Where(b => b.PublicationYear >= query.MinYear.Value);

            if (query.MaxYear.HasValue)
                books = books.Where(b => b.PublicationYear <= query.MaxYear.Value);
        }

        var result = books.ToList();

        // 简单分页
        if (query != null && query.Page > 0 && query.PageSize > 0)
        {
            result = result
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();
        }

        return result;
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        await Task.Delay(30);
        return _books.FirstOrDefault(b => b.Id == id);
    }

    public async Task<Book> CreateBookAsync(CreateBookRequest request)
    {
        await Task.Delay(100);

        var book = new Book
        {
            Id = _nextId++,
            Title = request.Title,
            Author = request.Author,
            ISBN = request.ISBN,
            PublicationYear = request.PublicationYear,
            Genre = request.Genre,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CreatedAt = DateTime.UtcNow
        };

        _books.Add(book);
        return book;
    }

    public async Task<bool> UpdateBookAsync(int id, CreateBookRequest request)
    {
        await Task.Delay(80);

        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null) return false;

        book.Title = request.Title;
        book.Author = request.Author;
        book.ISBN = request.ISBN;
        book.PublicationYear = request.PublicationYear;
        book.Genre = request.Genre;
        book.Price = request.Price;
        book.StockQuantity = request.StockQuantity;
        book.UpdatedAt = DateTime.UtcNow;

        return true;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        await Task.Delay(50);

        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null) return false;

        return _books.Remove(book);
    }

    public async Task<List<Book>> SearchBooksAsync(string keyword)
    {
        await Task.Delay(60);

        if (string.IsNullOrWhiteSpace(keyword))
            return _books;

        var lowerKeyword = keyword.ToLower();
        return _books.Where(b =>
            b.Title.ToLower().Contains(lowerKeyword) ||
            b.Author.ToLower().Contains(lowerKeyword) ||
            b.ISBN.Contains(keyword) ||
            (b.Genre?.ToLower().Contains(lowerKeyword) ?? false)
        ).ToList();
    }

    public async Task<object> GetBookStatsAsync()
    {
        await Task.Delay(40);

        if (!_books.Any())
            return new { TotalBooks = 0 };

        return new
        {
            TotalBooks = _books.Count,
            TotalValue = _books.Sum(b => b.Price * b.StockQuantity),
            AveragePrice = _books.Average(b => b.Price),
            BooksInStock = _books.Count(b => b.IsInStock()),
            BooksOutOfStock = _books.Count(b => !b.IsInStock()),
            ByGenre = _books
                .Where(b => !string.IsNullOrEmpty(b.Genre))
                .GroupBy(b => b.Genre!)
                .Select(g => new { Genre = g.Key, Count = g.Count() })
        };
    }
}