using System.ComponentModel.DataAnnotations;

namespace ChefaaApi.DTOs;

public class UpdateOrderStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}