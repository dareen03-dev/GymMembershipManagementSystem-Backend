using GymMembershipManagementSystem.Api.DTOs;

namespace GymMembershipManagementSystem.Api.Services;

public interface IAuthService
{
    Task<AdminLoginResponse> LoginAsync(AdminLoginRequest request);
    Task<AdminProfileDto> GetProfileAsync(int adminId);
}

public interface IPlanService
{
    Task<List<MembershipPlanDto>> GetAllPlansAsync(bool includeUnavailable = true);
    Task<MembershipPlanDto> GetPlanByIdAsync(int planId);
    Task<MembershipPlanDto> CreatePlanAsync(UpsertPlanRequest request);
    Task<MembershipPlanDto> UpdatePlanAsync(int planId, UpsertPlanRequest request);
    Task DeletePlanAsync(int planId);
}

public interface IMemberService
{
    Task<MembershipConfirmationDto> RegisterMemberAsync(MemberRegistrationRequest request);
    Task<List<MemberSummaryDto>> GetAllMembersAsync();
    Task<MemberSummaryDto> UpdateMemberAsync(int memberId, UpdateMemberRequest request);
}

public interface IMembershipService
{
    Task<MemberPortalDto> LookupMemberPortalAsync(string referenceNumber, string email);
    Task<MembershipConfirmationDto> GetConfirmationByReferenceAsync(string referenceNumber);
    Task<List<MembershipAdminDto>> GetAllMembershipsAsync();
    Task<MembershipAdminDto> UpdateStatusAsync(int membershipId, string status);
    Task<MembershipAdminDto> RenewMembershipAsync(int membershipId);
}

public interface ITrainerService
{
    Task<List<TrainerDto>> GetAllTrainersAsync(bool activeOnly = false);
    Task<TrainerDto> CreateTrainerAsync(UpsertTrainerRequest request);
    Task<TrainerDto> UpdateTrainerAsync(int trainerId, UpsertTrainerRequest request);
    Task DeleteTrainerAsync(int trainerId);
}

public interface IFitnessClassService
{
    Task<List<FitnessClassDto>> GetClassesAsync(string? classType, int? trainerId, string? scheduleDate, bool activeOnly = true);
    Task<FitnessClassDto> GetClassByIdAsync(int classId);
    Task<FitnessClassDto> CreateClassAsync(UpsertFitnessClassRequest request);
    Task<FitnessClassDto> UpdateClassAsync(int classId, UpsertFitnessClassRequest request);
    Task DeleteClassAsync(int classId);
}

public interface IClassBookingService
{
    Task<BookedClassItemDto> CreateBookingAsync(CreateClassBookingRequest request);
    Task<List<ClassBookingAdminDto>> GetAllBookingsAsync();
    Task<ClassBookingAdminDto> UpdateBookingStatusAsync(int bookingId, string status);
}

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync();
}
