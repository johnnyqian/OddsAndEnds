using CarterBookDemo.Models;
using CarterBookDemo.Modules;

namespace CarterBookDemo.Services;

public interface IBookService
{
    Task<List<Book>> GetAllBooksAsync(BookQueryParameters? query = null);
    Task<Book?> GetBookByIdAsync(int id);
    Task<Book> CreateBookAsync(CreateBookRequest request);
    Task<bool> UpdateBookAsync(int id, CreateBookRequest request);
    Task<bool> DeleteBookAsync(int id);
    Task<List<Book>> SearchBooksAsync(string keyword);
    Task<object> GetBookStatsAsync();
}