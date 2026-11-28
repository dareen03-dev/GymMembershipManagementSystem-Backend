using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassesController : ControllerBase
{
    private readonly IFitnessClassService _classService;

    public ClassesController(IFitnessClassService classService) => _classService = classService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<FitnessClassDto>>>> GetAll(
        [FromQuery] string? classType,
        [FromQuery] int? trainerId,
        [FromQuery] string? scheduleDate,
        [FromQuery] bool activeOnly = true)
    {
        var classes = await _classService.GetClassesAsync(classType, trainerId, scheduleDate, activeOnly);
        return Ok(new ApiResponse<List<FitnessClassDto>>(true, "Fitness classes retrieved.", classes));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<FitnessClassDto>>> GetById(int id)
    {
        var cls = await _classService.GetClassByIdAsync(id);
        return Ok(new ApiResponse<FitnessClassDto>(true, "Fitness class retrieved.", cls));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<FitnessClassDto>>> Create([FromBody] UpsertFitnessClassRequest request)
    {
        var cls = await _classService.CreateClassAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = cls.ClassId },
            new ApiResponse<FitnessClassDto>(true, "Fitness class created successfully.", cls));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<FitnessClassDto>>> Update(int id, [FromBody] UpsertFitnessClassRequest request)
    {
        var cls = await _classService.UpdateClassAsync(id, request);
        return Ok(new ApiResponse<FitnessClassDto>(true, "Fitness class updated successfully.", cls));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _classService.DeleteClassAsync(id);
        return Ok(new ApiResponse<object>(true, "Fitness class deleted successfully."));
    }
}
