using System.Security.Claims;
using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/products/{productId:int}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Null for anonymous callers (or an invalid/expired token)
    private int? OptionalUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ProductReviewsDto>> GetAll(int productId)
    {
        var result = await _reviews.GetReviewsAsync(productId, OptionalUserId);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpGet("mine")]
    [Authorize]
    public async Task<ActionResult<ReviewStatusDto>> GetMine(int productId)
    {
        var result = await _reviews.GetMyStatusAsync(productId, CurrentUserId);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ReviewDto>> Save(int productId, [FromBody] ReviewSaveDto dto)
    {
        var result = await _reviews.SaveAsync(productId, CurrentUserId, dto);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteMine(int productId)
    {
        var result = await _reviews.DeleteMineAsync(productId, CurrentUserId);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return NoContent();
    }
}
