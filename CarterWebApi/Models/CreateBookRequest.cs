namespace CarterBookDemo.Models;

public class CreateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public string? Genre { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}