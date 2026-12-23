using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/admin/suppliers")]
[Authorize(Roles = "Admin")]
public class AdminSuppliersController : ControllerBase
{
    private readonly ISupplierService _suppliers;

    public AdminSuppliersController(ISupplierService suppliers)
    {
        _suppliers = suppliers;
    }

    [HttpGet("top")]
    public async Task<ActionResult<List<SupplierSalesDto>>> GetTopSuppliers([FromQuery] int take = 5)
    {
        return Ok(await _suppliers.GetTopAsync(take));
    }
}
