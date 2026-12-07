using System.ComponentModel.DataAnnotations;

namespace ChefaaApi.DTOs;

public class CategorySaveDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public bool RequiresPrescription { get; set; }
}