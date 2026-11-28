using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService) => _planService = planService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MembershipPlanDto>>>> GetAll([FromQuery] bool includeUnavailable = true)
    {
        var plans = await _planService.GetAllPlansAsync(includeUnavailable);
        return Ok(new ApiResponse<List<MembershipPlanDto>>(true, "Membership plans retrieved.", plans));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<MembershipPlanDto>>> GetById(int id)
    {
        var plan = await _planService.GetPlanByIdAsync(id);
        return Ok(new ApiResponse<MembershipPlanDto>(true, "Membership plan retrieved.", plan));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<MembershipPlanDto>>> Create([FromBody] UpsertPlanRequest request)
    {
        var plan = await _planService.CreatePlanAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = plan.PlanId },
            new ApiResponse<MembershipPlanDto>(true, "Membership plan created successfully.", plan));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<MembershipPlanDto>>> Update(int id, [FromBody] UpsertPlanRequest request)
    {
        var plan = await _planService.UpdatePlanAsync(id, request);
        return Ok(new ApiResponse<MembershipPlanDto>(true, "Membership plan updated successfully.", plan));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _planService.DeletePlanAsync(id);
        return Ok(new ApiResponse<object>(true, "Membership plan deleted successfully."));
    }
}
