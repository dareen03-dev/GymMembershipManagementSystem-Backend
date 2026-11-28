using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainersController : ControllerBase
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService) => _trainerService = trainerService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TrainerDto>>>> GetAll([FromQuery] bool activeOnly = false)
    {
        var trainers = await _trainerService.GetAllTrainersAsync(activeOnly);
        return Ok(new ApiResponse<List<TrainerDto>>(true, "Trainers retrieved.", trainers));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TrainerDto>>> Create([FromBody] UpsertTrainerRequest request)
    {
        var trainer = await _trainerService.CreateTrainerAsync(request);
        return Ok(new ApiResponse<TrainerDto>(true, "Trainer added successfully.", trainer));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<TrainerDto>>> Update(int id, [FromBody] UpsertTrainerRequest request)
    {
        var trainer = await _trainerService.UpdateTrainerAsync(id, request);
        return Ok(new ApiResponse<TrainerDto>(true, "Trainer updated successfully.", trainer));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _trainerService.DeleteTrainerAsync(id);
        return Ok(new ApiResponse<object>(true, "Trainer deleted successfully."));
    }
}
