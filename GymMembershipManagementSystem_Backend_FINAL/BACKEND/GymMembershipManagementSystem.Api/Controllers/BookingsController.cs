using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IClassBookingService _bookingService;

    public BookingsController(IClassBookingService bookingService) => _bookingService = bookingService;

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BookedClassItemDto>>> Book([FromBody] CreateClassBookingRequest request)
    {
        var booking = await _bookingService.CreateBookingAsync(request);
        return Ok(new ApiResponse<BookedClassItemDto>(true, "Fitness class seat booked successfully.", booking));
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ClassBookingAdminDto>>>> GetAll()
    {
        var bookings = await _bookingService.GetAllBookingsAsync();
        return Ok(new ApiResponse<List<ClassBookingAdminDto>>(true, "Class bookings retrieved.", bookings));
    }

    [Authorize]
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<ApiResponse<ClassBookingAdminDto>>> UpdateStatus(int id, [FromBody] UpdateBookingStatusRequest request)
    {
        var updated = await _bookingService.UpdateBookingStatusAsync(id, request.Status);
        return Ok(new ApiResponse<ClassBookingAdminDto>(true, "Class booking status updated successfully.", updated));
    }
}
