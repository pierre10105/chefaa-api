using System.ComponentModel.DataAnnotations;

namespace ChefaaApi.DTOs;

public class CreateOrderDto
{
    [Required, MaxLength(300)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? PrescriptionNote { get; set; }

    [Required, MinLength(1)]
    public List<OrderItemRequestDto> Items { get; set; } = new();
}

public class OrderItemRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }
}