using System.ComponentModel.DataAnnotations;

namespace ChefaaApi.DTOs;

public class AddStockDto
{
    [Range(1, 100000)]
    public int Quantity { get; set; }
}