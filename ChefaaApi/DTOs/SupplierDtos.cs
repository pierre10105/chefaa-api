using System.ComponentModel.DataAnnotations;

namespace ChefaaApi.DTOs;

public class SupplierDto
{
    public int SupplierId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Country { get; set; }
    public int ProductCount { get; set; }
}

public class SupplierSaveDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Country { get; set; }
}

public class SupplierSalesDto
{
    public int SupplierId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}
