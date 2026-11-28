using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembershipsController : ControllerBase
{
    private readonly IMembershipService _membershipService;

    public MembershipsController(IMembershipService membershipService) => _membershipService = membershipService;

    [HttpGet("lookup")]
    public async Task<ActionResult<ApiResponse<MemberPortalDto>>> Lookup(
        [FromQuery] string referenceNumber,
        [FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(referenceNumber) || string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new ApiResponse<MemberPortalDto>(false, "Membership reference number and email are required."));
        }

        var portal = await _membershipService.LookupMemberPortalAsync(referenceNumber, email);
        return Ok(new ApiResponse<MemberPortalDto>(true, "Membership details retrieved.", portal));
    }

    [HttpGet("confirmation/{referenceNumber}")]
    public async Task<ActionResult<ApiResponse<MembershipConfirmationDto>>> GetConfirmation(string referenceNumber)
    {
        var confirmation = await _membershipService.GetConfirmationByReferenceAsync(referenceNumber);
        return Ok(new ApiResponse<MembershipConfirmationDto>(true, "Membership confirmation retrieved.", confirmation));
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MembershipAdminDto>>>> GetAll()
    {
        var memberships = await _membershipService.GetAllMembershipsAsync();
        return Ok(new ApiResponse<List<MembershipAdminDto>>(true, "Memberships retrieved.", memberships));
    }

    [Authorize]
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<ApiResponse<MembershipAdminDto>>> UpdateStatus(int id, [FromBody] UpdateMembershipStatusRequest request)
    {
        var updated = await _membershipService.UpdateStatusAsync(id, request.Status);
        return Ok(new ApiResponse<MembershipAdminDto>(true, "Membership status updated successfully.", updated));
    }

    [Authorize]
    [HttpPost("{id:int}/renew")]
    public async Task<ActionResult<ApiResponse<MembershipAdminDto>>> Renew(int id)
    {
        var renewed = await _membershipService.RenewMembershipAsync(id);
        return Ok(new ApiResponse<MembershipAdminDto>(true, "Membership renewed successfully.", renewed));
    }
}
