using System.ComponentModel.DataAnnotations;

namespace GymMembershipManagementSystem.Api.DTOs;

public record ApiResponse<T>(bool Success, string Message, T? Data = default);

public class AdminLoginRequest
{
    [Required]
    public string Identifier { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AdminLoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public AdminProfileDto Admin { get; set; } = new();
}

public class AdminProfileDto
{
    public int AdminId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class MembershipPlanDto
{
    public int PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string PlanCode { get; set; } = string.Empty;
    public string BillingCycle { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "JOD";
    public string Description { get; set; } = string.Empty;
    public List<string> Benefits { get; set; } = new();
    public List<string> FacilitiesIncluded { get; set; } = new();
    public string TermsConditions { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public List<string> AvailableStartDates { get; set; } = new();
}

public class UpsertPlanRequest
{
    [Required, MaxLength(100)]
    public string PlanName { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string PlanCode { get; set; } = string.Empty;

    [Required, RegularExpression("^(Monthly|Quarterly|Annual)$")]
    public string BillingCycle { get; set; } = "Monthly";

    [Range(1, 3650)]
    public int DurationDays { get; set; }

    [Range(1, 100000)]
    public decimal Price { get; set; }

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Benefits { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string FacilitiesIncluded { get; set; } = string.Empty;

    [Required, MaxLength(1500)]
    public string TermsConditions { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
}

public class MemberRegistrationRequest
{
    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\+962[\s-]?(7[789][\s-]?\d{3}[\s-]?\d{4}|6[\s-]?\d{3}[\s-]?\d{4})$", ErrorMessage = "Phone number must be a valid Jordanian number starting with +962 (e.g. +962 79 123 4567)."), MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required, RegularExpression("^(Male|Female|Other|Prefer not to say)$")]
    public string Gender { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int PlanId { get; set; }

    [Required]
    public DateTime PreferredStartDate { get; set; }
}

public class MembershipConfirmationDto
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string BillingCycle { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "JOD";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class MemberPortalDto
{
    public MembershipConfirmationDto Membership { get; set; } = new();
    public List<BookedClassItemDto> BookedClasses { get; set; } = new();
}

public class BookedClassItemDto
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string ClassType { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public DateTime ClassDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string StudioRoom { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
}

public class MemberSummaryDto
{
    public int MemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? ActiveReferenceNumber { get; set; }
    public string? CurrentPlanName { get; set; }
    public string? MembershipStatus { get; set; }
}

public class UpdateMemberRequest
{
    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\+962[\s-]?(7[789][\s-]?\d{3}[\s-]?\d{4}|6[\s-]?\d{3}[\s-]?\d{4})$", ErrorMessage = "Phone number must be a valid Jordanian number starting with +962 (e.g. +962 79 123 4567)."), MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required, RegularExpression("^(Male|Female|Other|Prefer not to say)$")]
    public string Gender { get; set; } = string.Empty;
}

public class MembershipAdminDto
{
    public int MembershipId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal PricePaid { get; set; }
    public string Currency { get; set; } = "JOD";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int DaysRemaining { get; set; }
}

public class UpdateMembershipStatusRequest
{
    [Required, RegularExpression("^(Active|Pending|Expired|Cancelled)$")]
    public string Status { get; set; } = string.Empty;
}

public class TrainerDto
{
    public int TrainerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Certification { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public string Bio { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class UpsertTrainerRequest
{
    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\+962[\s-]?(7[789][\s-]?\d{3}[\s-]?\d{4}|6[\s-]?\d{3}[\s-]?\d{4})$", ErrorMessage = "Phone number must be a valid Jordanian number starting with +962 (e.g. +962 79 123 4567)."), MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string Specialty { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Certification { get; set; } = string.Empty;

    [Range(0, 60)]
    public int ExperienceYears { get; set; }

    [Required, MaxLength(600)]
    public string Bio { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class FitnessClassDto
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string ClassType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TrainerId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public DateTime ClassDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string StudioRoom { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int BookedSeats { get; set; }
    public int AvailableSeats { get; set; }
    public bool IsActive { get; set; }
}

public class UpsertFitnessClassRequest
{
    [Required, MaxLength(120)]
    public string ClassName { get; set; } = string.Empty;

    [Required, RegularExpression("^(Yoga|Cardio|Strength Training|Spinning)$")]
    public string ClassType { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int TrainerId { get; set; }

    [Required]
    public DateTime ClassDate { get; set; }

    [Required, RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "StartTime must use 24-hour HH:mm format (e.g. 07:30).")]
    public string StartTime { get; set; } = string.Empty;

    [Required, RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "EndTime must use 24-hour HH:mm format (e.g. 08:30).")]
    public string EndTime { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string StudioRoom { get; set; } = string.Empty;

    [Range(1, 500)]
    public int Capacity { get; set; }

    public bool IsActive { get; set; } = true;
}

public class CreateClassBookingRequest
{
    [Range(1, int.MaxValue)]
    public int ClassId { get; set; }

    [Required, MaxLength(30)]
    public string ReferenceNumber { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public class ClassBookingAdminDto
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string ClassType { get; set; } = string.Empty;
    public DateTime ClassDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class UpdateBookingStatusRequest
{
    [Required, RegularExpression("^(Confirmed|Attended|Cancelled)$")]
    public string Status { get; set; } = string.Empty;
}

public class DashboardStatsDto
{
    public int TotalMembers { get; set; }
    public int TotalMembershipPlans { get; set; }
    public int ActiveMemberships { get; set; }
    public int TotalFitnessClasses { get; set; }
    public int ExpiredMemberships { get; set; }
    public int ExpiringSoonMemberships { get; set; }
    public List<PlanChartItemDto> ActiveMembershipsByPlan { get; set; } = new();
    public List<PopularClassItemDto> MostPopularClasses { get; set; } = new();
}

public class PlanChartItemDto
{
    public string PlanName { get; set; } = string.Empty;
    public int ActiveCount { get; set; }
}

public class PopularClassItemDto
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string ClassType { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public int BookingsCount { get; set; }
    public int Capacity { get; set; }
}
