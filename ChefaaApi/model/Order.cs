using ChefaaApi.Enums;

namespace ChefaaApi.Models;

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? PrescriptionNote { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.PendingApproval;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? Customer { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new();
}