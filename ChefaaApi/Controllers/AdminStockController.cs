using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/admin/stock")]
[Authorize(Roles = "Admin")]
public class AdminStockController : ControllerBase
{
    private readonly IAdminStockService _stock;

    public AdminStockController(IAdminStockService stock)
    {
        _stock = stock;
    }

    [HttpGet("low")]
    public async Task<ActionResult<List<ProductDto>>> GetLowStock([FromQuery] int threshold = 10)
    {
        return Ok(await _stock.GetLowStockAsync(threshold));
    }

    [HttpPost("{productId:int}/add")]
    public async Task<ActionResult<ProductDto>> AddStock(int productId, [FromBody] AddStockDto dto)
    {
        var result = await _stock.AddStockAsync(productId, dto.Quantity);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(result.Data);
    }
}