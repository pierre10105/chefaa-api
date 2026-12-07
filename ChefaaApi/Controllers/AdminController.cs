using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminOrderService _admin;

    public AdminController(IAdminOrderService admin)
    {
        _admin = admin;
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderDto>>> GetOrders([FromQuery] string? status)
    {
        return Ok(await _admin.GetAllOrdersAsync(status));
    }

    [HttpPut("orders/{id:int}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var result = await _admin.UpdateStatusAsync(id, dto.Status);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpGet("stats")]
    public async Task<ActionResult<StatsDto>> GetStats()
    {
        return Ok(await _admin.GetStatsAsync());
    }
}