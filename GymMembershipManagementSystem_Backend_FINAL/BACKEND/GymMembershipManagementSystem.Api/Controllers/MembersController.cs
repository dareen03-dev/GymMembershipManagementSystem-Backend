using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService) => _memberService = memberService;

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<MembershipConfirmationDto>>> Register([FromBody] MemberRegistrationRequest request)
    {
        var confirmation = await _memberService.RegisterMemberAsync(request);
        return CreatedAtAction(nameof(Register), new ApiResponse<MembershipConfirmationDto>(true, "Member registration and membership creation succeeded.", confirmation));
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MemberSummaryDto>>>> GetAll()
    {
        var members = await _memberService.GetAllMembersAsync();
        return Ok(new ApiResponse<List<MemberSummaryDto>>(true, "Members retrieved.", members));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<MemberSummaryDto>>> Update(int id, [FromBody] UpdateMemberRequest request)
    {
        var member = await _memberService.UpdateMemberAsync(id, request);
        return Ok(new ApiResponse<MemberSummaryDto>(true, "Member record updated successfully.", member));
    }
}
