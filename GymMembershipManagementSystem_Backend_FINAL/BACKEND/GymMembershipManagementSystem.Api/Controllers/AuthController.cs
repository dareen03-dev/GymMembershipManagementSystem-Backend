using System.Security.Claims;
using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AdminLoginResponse>>> Login([FromBody] AdminLoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return Ok(new ApiResponse<AdminLoginResponse>(true, "Administrator authenticated successfully.", result));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<AdminProfileDto>>> Me()
    {
        var subClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!int.TryParse(subClaim, out var adminId))
        {
            return Unauthorized(new ApiResponse<AdminProfileDto>(false, "Invalid administrator token."));
        }

        var profile = await _authService.GetProfileAsync(adminId);
        return Ok(new ApiResponse<AdminProfileDto>(true, "Administrator profile loaded.", profile));
    }
}
