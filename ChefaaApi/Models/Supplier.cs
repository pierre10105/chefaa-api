namespace ChefaaApi.Models;

public class Supplier
{
    public int SupplierId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Country { get; set; }

    public List<Product> Products { get; set; } = new();
}
