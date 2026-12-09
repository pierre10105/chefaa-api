using System.Security.Claims;
using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profile;

    public ProfileController(IProfileService profile)
    {
        _profile = profile;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get()
    {
        var profile = await _profile.GetAsync(CurrentUserId);
        if (profile == null)
            return NotFound(new { message = "User not found." });

        return Ok(profile);
    }

    [HttpPut]
    public async Task<ActionResult<ProfileDto>> Update([FromBody] UpdateProfileDto dto)
    {
        var result = await _profile.UpdateAsync(CurrentUserId, dto);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var result = await _profile.ChangePasswordAsync(CurrentUserId, dto);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(new { message = "Password changed." });
    }
}