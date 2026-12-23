namespace ChefaaApi.DTOs;

public class ProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ActiveIngredient { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool RequiresPrescription { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int UnitsSold { get; set; }
}