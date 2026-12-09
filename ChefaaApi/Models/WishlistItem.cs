namespace ChefaaApi.Models;

public class WishlistItem
{
    public int WishlistItemId { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public Product? Product { get; set; }
}