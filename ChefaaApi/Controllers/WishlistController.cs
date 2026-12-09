using System.Security.Claims;
using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/wishlist")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlist;

    public WishlistController(IWishlistService wishlist)
    {
        _wishlist = wishlist;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll()
    {
        return Ok(await _wishlist.GetProductsAsync(CurrentUserId));
    }

    [HttpGet("ids")]
    public async Task<ActionResult<List<int>>> GetIds()
    {
        return Ok(await _wishlist.GetIdsAsync(CurrentUserId));
    }

    [HttpPost("{productId:int}")]
    public async Task<IActionResult> Add(int productId)
    {
        var result = await _wishlist.AddAsync(CurrentUserId, productId);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(new { message = "Added to wishlist" });
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Remove(int productId)
    {
        await _wishlist.RemoveAsync(CurrentUserId, productId);
        return Ok(new { message = "Removed from wishlist" });
    }
}