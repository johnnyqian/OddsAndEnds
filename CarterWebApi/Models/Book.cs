namespace CarterBookDemo.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public string? Genre { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // 方法：检查库存
    public bool IsInStock() => StockQuantity > 0;

    // 方法：借出图书
    public bool Borrow(int quantity = 1)
    {
        if (StockQuantity >= quantity)
        {
            StockQuantity -= quantity;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }
        return false;
    }

    // 方法：归还图书
    public void Return(int quantity = 1)
    {
        StockQuantity += quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}